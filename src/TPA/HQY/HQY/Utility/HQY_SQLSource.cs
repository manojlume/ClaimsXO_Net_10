using CXCCore; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CXCCore.Utility;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;
using CXC.PayFlex;

namespace CXC.HQY.Utility
{
    public class HQY_SQLSource : CXC.PayFlex.Utility.PayFlex_SQLSource
    {
        public static new SqlWithParameters GenSelectSqlForSubstantiatedTransactionsNotes(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select TPATransactionId, CarrierId +';'+ SourceClaimNumber +';'+ Channel +';'+ convert( varchar(14), ServiceFrom, 112) +';' + convert(varchar(14), TotalClaimAmount) +';'+ convert(varchar(14), Amt) + ';' + PatientFirstName +';'+ PatientLastName+';'  Notes, Amt ");
            sql.Append("from ( ");
                    sql.Append("select s.TPATransactionId, s.CarrierId, c.SourceClaimNumber, c.Channel, c.ServiceFrom,s.Amt,c.Copay + c.Deductible +c.Coins + c.OtherPR TotalClaimAmount , ");
                    sql.Append("dbo.DecryptValue(c.PatientFirstName) PatientFirstName, dbo.DecryptValue(c.PatientLastName) PatientLastName  ");
                    sql.Append("from SubstantiatedTransaction s ");
                    sql.Append("left join ConsolidatedClaim c ");                         
                        sql.Append("on s.ConsolidatedClaimId = c.Id ");                    
                    sql.Append("where s.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    sql.Append("and s.Status='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_TOBEDONE).Append("' ");                     
            sql.Append(") a order by a.TPATransactionId  ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static new SqlWithParameters GenSelectSqlForEmployeeClaimBalAmount(string tpaId, string reportRunDate)
        {
            // Benefit Term Date: for the scenario where different service lines (with different service dates) for a claim 
            // had crossed over on diff dates (hence diff records in consolidatedclaim table) and the employee 
            // has overlapping plans, and if the first service line was not in the overlapping period while the second was
            // then for the same claim there will be 2 different benefit effective date. In order to take one out of those 2 (or more),
            // we have used a max benefit term date. However this does not always guarantee max in the claim balance file because we pick
            // the first BenefitTermDate when we consolidate it at employee channel level as part of massaging
            // but using the max() in this query increases the probability of benefit term date being the max in claim balance file. 



            // TPA Employer ID: there can be 1 to many mapping between Carrier EmployerID (EIN) and TPA Employer ID (GroupId).
            //So we end up picking the TPA Employer ID associated with the max ID in Eligibility. 
            //For the scenario where this query may return diff GroupIds for diff Claims for the same employer, employee, channel combo,
            //during massaging we end up picking the first TPA Employer ID. However probability of this scenario is very low
            //since based on the data we have seen so far, we notice that PlanPeriods are the same for those employees with multiple TPA Employer IDs 
            //and so for a given max(benefittermdate), the TPA EmployerID is almost always going to same in this query result set.


            StringBuilder sql = new StringBuilder();

            sql.Append("select c.EIN, c.ParticipantSSN,max(e.GracePeriodEndDate) as GracePeriodEndDate,e.GroupId, ");
            sql.Append("c.CarrierId, c.SourceClaimNumber as ClaimNumber, c.Channel, sum(BalanceAmt) as BalanceAmt ");
            sql.Append("from ConsolidatedClaim c ");
            sql.Append("left join Eligibility e  ");
            sql.Append("on ( ");
            sql.Append("     e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            sql.Append("     and e.TPAId = c.TPAId ");
            sql.Append("     and e.EIN = c.EIN ");
            sql.Append("     and e.SubscriberSSN = c.ParticipantSSN ");
            sql.Append("     and e.BenefitEffectiveDate <= c.ServiceFrom ");
            sql.Append("     and e.GracePeriodEndDate >= c.ServiceFrom ");
            sql.Append("     and e.Id = ");
            sql.Append("     (  ");
            sql.Append("         select max(Id) ");
            sql.Append("         from Eligibility e2 ");
            sql.Append("         where e2.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            sql.Append("         and e2.TPAId = c.TPAId ");
            sql.Append("         and e2.EIN = c.EIN ");
            sql.Append("         and e2.SubscriberSSN = c.ParticipantSSN ");
            sql.Append("         and e2.BenefitEffectiveDate <= c.ServiceFrom ");
            sql.Append("         and e2.GracePeriodEndDate >= c.ServiceFrom ");
            sql.Append("      ) ");
            sql.Append("   ) ");
            sql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and c.Status in ('").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_TO_BE_MATCHED).Append("', '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_MATCHED).Append("') ");
            sql.Append("and c.BalanceAmt > 0 ");

            if (!String.IsNullOrEmpty(reportRunDate))
                sql.Append("and convert(varchar(10), c.LastUpdatedDate, 126)").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
            else
                sql.Append("and convert(varchar(10), c.LastUpdatedDate, 126) ='").Append(String.Format("{0:yyyy-MM-dd}", DateTime.Today)).Append("' ");
            sql.Append("group by c.EIN, c.ParticipantSSN,  c.Channel, c.CarrierId, c.SourceClaimNumber,e.GroupId ");
            sql.Append("order by e.groupid, c.ParticipantSSN,  c.Channel, c.CarrierId, c.SourceClaimNumber ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(reportRunDate))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, reportRunDate, CXCDataAccess.Constants.DBTYPE_DATE));
            }
            return sqlWithParameters;
        }

    }
}

