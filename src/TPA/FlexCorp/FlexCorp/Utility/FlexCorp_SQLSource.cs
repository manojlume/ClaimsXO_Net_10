using System.Text;
using CXCCore;
using CXCCore.Utility;

namespace CXC.FlexCorp.Utility
{
    public class FlexCorp_SQLSource : CXCCore.Utility.SQLSource
    {

        private static readonly string customSqlFolder = System.IO.Path.Combine(FlexCorp_Constants.CLAIM_TPAID_FLEXCORP, ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_SQLS_PATH));
        //private static readonly string CARRIERID_KAISER_HH = "Kaiser-HH";

        private FlexCorp_SQLSource()
        {
        }


        private static string GetSelectSqlForBPSClaimGen(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT a.TPAId, a.CarrierId,  a.ServiceType, ");
            sql.Append("CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, ");
            sql.Append("a.PayorId, ");
            sql.Append("a.PatientId, a.PatientFirstName, a.PatientLastName, ");
            sql.Append("a.ProviderId, a.ProviderName, ");
            sql.Append("sum(isnull(a.CoPay,0)) as Copay, sum(isnull(a.Deductible,0)) as Deductible, sum(isnull(a.Coins,0)) as Coins, ");

            return sql.ToString();
        }


        private static string GetWhereSqlForBPSClaimGen(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("WHERE a.TPAId='").Append(tpaId).Append("' ");
            //sql.Append(GetAndConditionForBPSClaims());
            sql.Append("AND TargetSystem = '").Append(ClaimConstants.TARGET_SYSTEM_BPS).Append("' ");
            sql.Append("AND a.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("AND ClaimReceiptType = 'NOT DENIED' ");

            return sql.ToString();
        }


        private static string GetGroupBySqlForBPSClaimGen(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("GROUP BY TPAId, CarrierId, ServiceType, ServiceFrom, PayorId, PatientId, PatientFirstName, PatientLastName, ProviderId, ProviderName ");

            return sql.ToString();
        }


        //private static string GetAndConditionForBPSClaims()
        //{
        //    StringBuilder sql = new StringBuilder();
        //    sql.Append("AND CarrierId!='").Append(CARRIERID_KAISER_HH).Append("' ");
        //    return sql.ToString();
        //}


        public static string GenClaimSelectSqlForBPSClaimGen(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            //sql.Append("SELECT a.TPAId, a.CarrierId,  a.ServiceType, ");
            //sql.Append("CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, ");
            //sql.Append("a.PayorId, ");
            //sql.Append("a.PatientId, a.PatientFirstName, a.PatientLastName, ");
            //sql.Append("a.ProviderId, a.ProviderName, ");
            //sql.Append("sum(isnull(a.CoPay,0)+ isnull(a.CoIns,0) + isnull(a.Deductible,0) +ISNULL(a.OverBeyond,0) + ISNULL(a.NotCovered,0) +  ISNULL(a.TotalPatientLiability,0))  as TotalPatientLiability, ");
            //sql.Append("sum(isnull(a.CoPay,0)) as CoPay, sum(isnull(a.Deductible,0)) as Deductible, sum(isnull(a.CoIns,0)) as CoIns ");
        
            //sql.Append("FROM Claim as a  ");
            //sql.Append("WHERE a.TPAId='").Append(tpaId).Append("' ");
            //sql.Append(GetAndConditionForBPSClaims());
            //sql.Append("AND a.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            //sql.Append("AND ClaimReceiptType = 'NOT DENIED' ");
            //sql.Append("GROUP BY TPAId, CarrierId, ServiceType, ServiceFrom, PayorId, PatientId, PatientFirstName, PatientLastName, ProviderId, ProviderName ");
            //sql.Append("HAVING sum(isnull(a.CoPay,0)+ isnull(a.CoIns,0) + isnull(a.Deductible,0) +ISNULL(a.OverBeyond,0) + ISNULL(a.NotCovered,0) +  ISNULL(a.TotalPatientLiability,0))  >0 ");


            sql.Append(GetSelectSqlForBPSClaimGen(tpaId));
            sql.Append("sum(isnull(a.CoPay,0)) as TotalPatientLiability ");
            sql.Append("FROM Claim as a  ");
            sql.Append(GetWhereSqlForBPSClaimGen(tpaId));
            sql.Append(GetGroupBySqlForBPSClaimGen(tpaId));
            sql.Append("HAVING sum(isnull(a.CoPay,0)) > 0 ");

            sql.Append("Union ");


            sql.Append(GetSelectSqlForBPSClaimGen(tpaId));
            sql.Append("sum(isnull(a.Deductible,0)) as TotalPatientLiability ");
            sql.Append("FROM Claim as a  ");
            sql.Append(GetWhereSqlForBPSClaimGen(tpaId));
            sql.Append(GetGroupBySqlForBPSClaimGen(tpaId));
            sql.Append("HAVING sum(isnull(a.Deductible,0)) > 0 ");

            sql.Append("Union ");

            sql.Append(GetSelectSqlForBPSClaimGen(tpaId));
            sql.Append("sum(isnull(a.CoIns,0)) as TotalPatientLiability ");
            sql.Append("FROM Claim as a  ");
            sql.Append(GetWhereSqlForBPSClaimGen(tpaId));
            sql.Append(GetGroupBySqlForBPSClaimGen(tpaId));
            sql.Append("HAVING sum(isnull(a.CoIns,0)) > 0 ");

            sql.Append("Union ");

            sql.Append(GetSelectSqlForBPSClaimGen(tpaId));
            sql.Append("sum(isnull(a.CoPay,0) + isnull(a.Deductible,0)) as TotalPatientLiability ");
            sql.Append("FROM Claim as a  ");
            sql.Append(GetWhereSqlForBPSClaimGen(tpaId));
            sql.Append(GetGroupBySqlForBPSClaimGen(tpaId));
            sql.Append("HAVING sum(isnull(a.CoPay,0)+ isnull(a.Deductible,0)) > 0 ");


            sql.Append("Union ");

            sql.Append(GetSelectSqlForBPSClaimGen(tpaId));
            sql.Append("sum(isnull(a.CoPay,0) + isnull(a.CoIns,0)) as TotalPatientLiability ");
            sql.Append("FROM Claim as a  ");
            sql.Append(GetWhereSqlForBPSClaimGen(tpaId));
            sql.Append(GetGroupBySqlForBPSClaimGen(tpaId));
            sql.Append("HAVING sum(isnull(a.CoPay,0)+ isnull(a.CoIns,0)) > 0 ");


            sql.Append("Union ");

            sql.Append(GetSelectSqlForBPSClaimGen(tpaId));
            sql.Append("sum(isnull(a.Deductible,0) + isnull(a.CoIns,0)) as TotalPatientLiability ");
            sql.Append("FROM Claim as a  ");
            sql.Append(GetWhereSqlForBPSClaimGen(tpaId));
            sql.Append(GetGroupBySqlForBPSClaimGen(tpaId));
            sql.Append("HAVING sum(isnull(a.Deductible,0)+ isnull(a.CoIns,0)) > 0 ");

            sql.Append("Union ");

            sql.Append(GetSelectSqlForBPSClaimGen(tpaId));
            sql.Append("sum(isnull(a.CoPay,0)+ isnull(a.CoIns,0) + isnull(a.Deductible,0) +ISNULL(a.OverBeyond,0) + ISNULL(a.TotalPatientLiability,0)) as TotalPatientLiability ");
            sql.Append("FROM Claim as a  ");
            sql.Append(GetWhereSqlForBPSClaimGen(tpaId));
            sql.Append(GetGroupBySqlForBPSClaimGen(tpaId)); 
            sql.Append("HAVING sum(isnull(a.CoPay,0)+ isnull(a.CoIns,0) + isnull(a.Deductible,0) + ISNULL(a.TotalPatientLiability,0)) > 0 ");
            

            sql.Append("ORDER BY ");
            sql.Append("TPAId, CarrierId,ServiceType, ServiceFrom, PayorId, PatientId, PatientFirstName, PatientLastName,  ProviderId, ProviderName ");

            return sql.ToString();

        }



        public static string GenIdSelectSqlForClaimGen(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT a.Id ");
            sql.Append("FROM Claim as a  ");
            sql.Append(GetWhereSqlForBPSClaimGen(tpaId));

            return sql.ToString();
        }



        public static string GenUpdateProcessedSqlForNegativeClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim set Processed = '").Append(FlexCorp_Constants.CLAIM_PROCESSED_NEGATIVE_AMOUNT).Append("', ");
            sql.Append("ProcessedDate = getDate() ");
            sql.Append("where processed is null ");
            sql.Append("and TPAId='").Append(tpaId).Append("' ");
            //sql.Append(GetAndConditionForBPSClaims());
            sql.Append("AND TargetSystem = '").Append(ClaimConstants.TARGET_SYSTEM_BPS).Append("' ");
            sql.Append("AND ReimbursementType ='R' ");

            return sql.ToString();
        }


        /// <summary>
        /// For manual flags, initially only processed flag is set, not processed date. And then upon
        /// creation of Manual claim file, ProcessedDate is updated.
        /// But for Flexcorp, since no manual files are generated, we update both ProcessedDate as well when we set Processed to NOPART
        /// </summary>
        /// <param name="tpaId"></param>
        /// <returns></returns>
        public new static string GenUpdateProcessedSqlForMissingPayorIDInClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_PARTICIPANT).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("WHERE Processed IS NULL  ");
            updateSql.Append("AND TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and isnull(PayorId,'')='' ");

            return updateSql.ToString();
        }

        public static string GenUpdateProcessedSqlForToBeProcessedBPSClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            updateSql.Append("WHERE Processed IS NULL  ");
            updateSql.Append("AND TPAId='").Append(tpaId).Append("' ");
            //updateSql.Append(GetAndConditionForBPSClaims());
            updateSql.Append("AND TargetSystem = '").Append(ClaimConstants.TARGET_SYSTEM_BPS).Append("' ");
            return updateSql.ToString();
        }


        
    }


}
