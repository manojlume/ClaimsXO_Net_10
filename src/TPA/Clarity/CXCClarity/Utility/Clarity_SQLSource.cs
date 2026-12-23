using CXC.PayFlex;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;
using System.Text;

namespace CXC.Clarity.Utility
{
    public class Clarity_SQLSource : CXCCore.Utility.SQLSource
    {
        public static SqlWithParameters GenUpdateEINforTransactions(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set ein = ( ");
            updateSql.Append("select distinct ein from Client c ");
            updateSql.Append("where c.TPAId = DebitCardTransaction.TPAId ");
            updateSql.Append("and c.Name = DebitCardTransaction.EmployerName ");
            updateSql.Append(") ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ein = 'NOEIN' ");
            updateSql.Append("and exists ( ");
            updateSql.Append("select 1 from Client c ");
            updateSql.Append("where c.TPAId = DebitCardTransaction.TPAId ");
            updateSql.Append("and c.Name = DebitCardTransaction.EmployerName ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters() { Sql = updateSql.ToString() };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));


            return sqlWithParameters;
        }

        public static SqlWithParameters GenUpdateOrgGracePeriodEndDateFromEmployerData(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Eligibility ");
            updateSql.Append("set OrgGracePeriodEndDate = (select  max(GracePeriodEndDate) from Client c ");
                                        updateSql.Append("where c.TPAId=Eligibility.TPAId ");
                                        updateSql.Append("and c.EIN=Eligibility.EIN ");
                                        updateSql.Append("and c.PlanID=Eligibility.BenefitId ");
                                        updateSql.Append("and c.Account=Eligibility.PlanId ");
                                        updateSql.Append("and c.StartDate <= Eligibility.BenefitTermDate ");
                                        updateSql.Append("and c.EndDate >= Eligibility.BenefitTermDate ");
            updateSql.Append(") ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and exists ( select 1 from Client c ");
                            updateSql.Append("where c.TPAId=Eligibility.TPAId ");
                            updateSql.Append("and c.EIN=Eligibility.EIN ");
                            updateSql.Append("and c.PlanID=Eligibility.BenefitId ");
                            updateSql.Append("and c.Account=Eligibility.PlanId ");
                            updateSql.Append("and c.StartDate <= Eligibility.BenefitTermDate ");
                            updateSql.Append("and c.EndDate >= Eligibility.BenefitTermDate ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters() { Sql = updateSql.ToString() };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateGracePeriodEndDate(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Eligibility ");
            updateSql.Append("set GracePeriodEndDate = (case when OrgGracePeriodEndDate > BenefitTermDate then OrgGracePeriodEndDate ");
                                        updateSql.Append("else BenefitTermDate ");
                                        updateSql.Append("end), ");
                                        updateSql.Append("LastUpdatedDate=getdate() ");
                                        updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));


            SqlWithParameters sqlWithParameters = new SqlWithParameters() { Sql = updateSql.ToString() };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenSelectSqlForSubstantiatedTransactionsState(string tpaId)
        {
            StringBuilder selectSql = new StringBuilder();

            selectSql.Append("select st.TPATransactionId, convert(varchar(14), max(dt.SettlementDate), 112) as SettlementDate, sum(st.Amt) Amt  ");
            selectSql.Append("from SubstantiatedTransaction st ");
            selectSql.Append("left join DebitCardTransaction dt on ( ");
            selectSql.Append("st.TPATransactionId = dt.TPATransactionId ");
            selectSql.Append(") ");
            selectSql.Append("where st.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and st.Status='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_TOBEDONE).Append("' ");
            selectSql.Append("group by st.TPATransactionId  ");
            selectSql.Append("order by st.TPATransactionId ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters() { Sql = selectSql.ToString() };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenSelectSqlForAdditionalMetricData(string tpaId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select '").Append(Clarity_Constants.METRIC_NAME_MONTHLY_VALID_PARTICIPANTS_WITH_CLAIMS).Append("' Name, count(distinct ParticipantSSN) Value, year(getdate()) Year ");
            selectSql.Append("from ConsolidatedClaim ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and Status").Append(GetInClauseForEligibleConsolidatedClaims());
            selectSql.Append("and datepart(year, CrossoverDate)= datepart(year, getdate()) and datepart(month, CrossoverDate)= datepart(month, getdate()) ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters() { Sql = selectSql.ToString() };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        private static string GetInClauseForEligibleConsolidatedClaims()
        {

            StringBuilder sql = new StringBuilder(" in ( ");
            sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED).Append("', ");
            sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append("', ");
            sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_MATCHED).Append("', ");
            sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_TO_BE_MATCHED).Append("' ");
            sql.Append(") ");

            return sql.ToString();
        }
    }
}
