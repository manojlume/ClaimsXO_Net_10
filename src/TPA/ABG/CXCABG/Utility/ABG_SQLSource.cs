using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.ABG.Utility
{
    class ABG_SQLSource : CXCCore.Utility.SQLSource
    {
        public static SqlWithParameters GenSelectSqlForGenerateALGClaimReport(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT DISTINCT cl.EmployerCode,  c.SubscriberId, c.PatientSSN, c.ServiceFrom, ");
            sql.Append("c.ServiceTo, c.CoIns, c.Copay, c.Deductible, c.PayTheProvider, ");
            sql.Append("c.Provider, c.CarrierId, ");
            sql.Append("CASE ");
                    sql.Append("WHEN ISNULL(c.HasDummyClaimLineNumber, '0') = '1' ");
                        sql.Append("THEN c.ClaimNumber ");
                        sql.Append("ELSE c.ClaimNumber + c.ClaimRecordNum ");
                    sql.Append("END AS ClaimNumber, ");
            sql.Append("c.Id, c.ProviderName, c.ServiceType, ");
            sql.Append("c.EIN, c.EmployeeFirstName, c.EmployeeLastName, c.PatientFirstName, c.PatientLastName, c.ClaimRecordNum, c.CrossOverDate, c.InNetwork, ");
            sql.Append("c.ProviderFirstName, c.ProviderLastName ");
            sql.Append("FROM Claim AS c ");
            sql.Append("LEFT JOIN Client AS cl ON (cl.TPAId = '").Append(tpaId).Append("' AND cl.EIN = c.EIN ) ");
            sql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("AND c.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("AND (c.ServiceFrom >= cl.StartDate  AND c.ServiceFrom <= cl.RunOutDate) ");
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


         public static SqlWithParameters GenUpdateProcessedSqlForInvalidGroup(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVGRP).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL  ");
            updateSql.Append("and NOT EXISTS( ");  // if records is not exist in Eligibility then INVGRP.
                            updateSql.Append("select 1 from client cl ");
                            updateSql.Append("where cl.TPAId= Claim.TPAId ");
                            updateSql.Append("and cl.EIN = Claim.EIN ");
                            updateSql.Append(" ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

        public static SqlWithParameters GenUpdateProcessedSqlForNegativeClaim(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and ( isnull(copay,0)<0 or isnull(deductible,0)<0 or isnull(coins,0)<0 or isnull(NotCovered,0)<0 or isnull(TotalPatientLiability,0)<0 or isnull(Overbeyond,0)<0) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenSelectSqlForManualClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select Id, TPAId, CarrierId, Processed, EIN, EmployeeFirstName, EmployeeLastName, PayorId,");
            sql.Append("PatientFirstName,PatientSSN, PatientLastName, ");
            sql.Append("ClaimNumber, ClaimRecordNum , ");
            sql.Append("CONVERT(varchar(10), CrossOverDate, 126) AS CrossOverDate, CONVERT(varchar(10), ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), ServiceTo, 126) AS ServiceTo,");
            sql.Append("ServiceType, ReimbursementType, AdjustmentType,");
            sql.Append("Copay, Deductible, CoIns, ");
            sql.Append("ProviderFirstName,ProviderLastName,ProviderName,XOFileName  ");
            sql.Append("from claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ProcessedDate is null  ");
            sql.Append("and Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));
            // added condition not to include NEG flagged claims in regular manual file generation
            sql.Append("and Processed <>  '").Append(ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM).Append("'");             
            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenSelectSqlForManualAdjustmentClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select Id, TPAId, CarrierId, Processed, EIN, EmployeeFirstName, EmployeeLastName, PayorId,");
            sql.Append("PatientFirstName,PatientSSN, PatientLastName, ");
            sql.Append("ClaimNumber, ClaimRecordNum , ");
            sql.Append("CONVERT(varchar(10), CrossOverDate, 126) AS CrossOverDate, CONVERT(varchar(10), ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), ServiceTo, 126) AS ServiceTo,");
            sql.Append("ServiceType, ReimbursementType, AdjustmentType,");
            sql.Append("Copay, Deductible, CoIns, ");
            sql.Append("ProviderFirstName,ProviderLastName,ProviderName,XOFileName  ");
            sql.Append("from claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ProcessedDate is null  ");
            sql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM).Append("' ");             
            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
    }
}
