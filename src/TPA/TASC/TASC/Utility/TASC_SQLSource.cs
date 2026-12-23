using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CXCCore;
using CXCCore.Utility;

namespace CXC.TASC.Utility
{
    public class TASC_SQLSource : CXCCore.Utility.SQLSource
    {
       
        private static readonly string customSqlFolder = System.IO.Path.Combine(TASC_Constants.CLAIM_TPAID_TASC, ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_SQLS_PATH));
           

        private TASC_SQLSource()
        {
        }


        public static string GenSelectSqlForParticipants(string tpaId, string carrierId, string ein = null)
        {
            // Get rows from Participant table

            StringBuilder sql = new StringBuilder();
            sql.Append("Select * ");
            sql.Append("FROM Participant ");
            sql.Append("WHERE SenderId='").Append(tpaId).Append("' ");
            sql.Append("AND CarrierId ='").Append(carrierId).Append("' ");

            if (!String.IsNullOrEmpty(ein))
            {
                sql.Append("AND EIN ='").Append(ein).Append("' ");
            }

            sql.Append("ORDER BY EIN, TPAParticipantId, Channel ");

            return sql.ToString();
        }



        public static string GenSelectClaimsWithFullHistorySqlForAggregation()
        {
            //Full History

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "1_WithFullHistory.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;

        }


        public static string GenSelectClaimsWithPartialHistorySqlForAggregation()
        {
            // Aggregate to OverAndBeyond

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "4_WithHistorySentToTWI.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;

        }


        //public static string GenTASCTotalManualClaimAmountSelectSql(string tpaId, DateTime crossOverDate)
        //{
        //    StringBuilder sql = new StringBuilder();

        //    sql.Append("SELECT SUM(TotalPatientLiability) as TotalPatientLiability FROM ( ");
        //    sql.Append("SELECT isnull(CoPay,0)+ isnull(CoIns,0) + isnull(Deductible,0) +ISNULL(OverBeyond,0) + ISNULL(NotCovered,0)  as TotalPatientLiability ");
        //    sql.Append("FROM Claim ");
        //    sql.Append("WHERE TPAId='").Append(tpaId).Append("' ");
        //    sql.Append("AND ServiceType in ('H', 'P')  ");
        //    sql.Append("AND ").Append(GetCrossOverDateClause(crossOverDate));
        //    sql.Append("AND Processed in ").Append(GetInClauseForManualClaims(tpaId));


        //    sql.Append("UNION ALL ");


        //    sql.Append("SELECT TotalPatientLiability ");
        //    sql.Append("FROM Claim ");
        //    sql.Append("WHERE TPAId='").Append(tpaId).Append("' ");
        //    sql.Append("AND ServiceType = 'D'  ");
        //    sql.Append("AND ").Append(GetCrossOverDateClause(crossOverDate));
        //    sql.Append("AND Processed in ").Append(GetInClauseForManualClaims(tpaId));


        //    sql.Append(") a");

        //    return sql.ToString();

        //}


        #region Audit Report Sqls

        public static string GetCountOfOriginalABCBSClaims(string tpaId, DateTime reportDate, string dateColumnName = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select COUNT(*) as Count from Claim ");
            sql.Append("where ").Append(GetDateClause(reportDate, dateColumnName));
            sql.Append("and TPAId='").Append(tpaId).Append("' ");
            sql.Append("and carrierid = 'ABCBS' ");
            sql.Append("and Owner is null ");

            return sql.ToString();
        }


        //public static string GetCountOfOriginalABCBS_COTPharmaClaims(string tpaId, DateTime reportDate, string dateColumnName = null)
        //{
        //    StringBuilder sql = new StringBuilder();

        //    sql.Append("select COUNT(*) as Count from Claim ");
        //    sql.Append("where ").Append(GetDateClause(reportDate, dateColumnName));
        //    sql.Append("and carrierid = 'ABCBS' ");
        //    sql.Append("and TPAId='").Append(tpaId).Append("' ");
        //    sql.Append("and Owner is null ");
        //    sql.Append("and EIN ='756000689' ");
        //    sql.Append("and ServiceType='P' ");

        //    return sql.ToString();
        //}


        //public static string GetCountOfFilteredABCBS_COTPharmaClaims(string tpaId, DateTime reportDate, string dateColumnName = null)
        //{
        //    StringBuilder sql = new StringBuilder();

        //    sql.Append("select COUNT(*) as Count from Claim ");
        //    sql.Append("where ").Append(GetDateClause(reportDate, dateColumnName));
        //    sql.Append("and carrierid = 'ABCBS' ");
        //    sql.Append("and TPAId='").Append(tpaId).Append("' ");
        //    sql.Append("and processed not in ").Append(GetInClauseForClaimsSentToTPA(tpaId));
        //    sql.Append("and EIN ='756000689' ");
        //    sql.Append("and ServiceType='P' ");

        //    return sql.ToString();
        //}


        //public static string GetCountOfABCBSClaimsSplitForOtherPR(string tpaId, DateTime reportDate, string dateColumnName = null)
        //{
        //    StringBuilder sql = new StringBuilder();

        //    sql.Append("select COUNT(*) as Count from Claim ");
        //    sql.Append("where ").Append(GetDateClause(reportDate, dateColumnName));
        //    sql.Append("and Carrierid = 'ABCBS' ");
        //    sql.Append("and TPAId='").Append(tpaId).Append("' ");
        //    sql.Append("and Processed != 'Y' ");
        //    sql.Append("and Owner ='CXC' ");
        //    sql.Append("and isnull(NotCovered,0)<>0 ");

        //    return sql.ToString();
        //}

        #endregion Audit Report Sqls


        public static string GetSelectSqlWithLOB(string tpaId, string serviceType, string crossOverDate, bool isDenied = false)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT count(1) ClaimCount, ");
            sql.Append("SUM(isnull(CoPay,0)+ isnull(CoIns,0) + isnull(Deductible,0) +ISNULL(OverBeyond,0) + ISNULL(NotCovered,0) + ISNULL(TotalPatientLiability,0))  as ClaimSum ");
            sql.Append("FROM Claim ");
            sql.Append("WHERE CrossOverDate = cast('" + crossOverDate + "' as DATE) ");
            sql.Append("AND serviceType = '" + serviceType + "' ");
            sql.Append("AND LOB = '").Append(TASC_Constants.CLAIM_INDICATOR_FOR_ABCBS_LOB_BA).Append("' ");
            sql.Append("AND CarrierId = 'ABCBS' and Owner is null ");
            sql.Append("and TPAId='").Append(tpaId).Append("' ");
            if (isDenied)
            {
                sql.Append("AND ClaimReceiptType = 'DENIED' ");
            }
            else
            {
                sql.Append("AND ClaimReceiptType = 'NOT DENIED' ");
            }
            sql.Append("GROUP BY CrossOverDate, serviceType");

            return sql.ToString();
        }


        public static string GetSelectSqlWithOutLOB(string tpaId, string serviceType, string crossOverDate, bool isDenied = false)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT count(1) ClaimCount, ");
            sql.Append("SUM(isnull(CoPay,0)+ isnull(CoIns,0) + isnull(Deductible,0) +ISNULL(OverBeyond,0) + ISNULL(NotCovered,0) + ISNULL(TotalPatientLiability,0))  as ClaimSum ");
            sql.Append("FROM Claim ");
            sql.Append("WHERE CrossOverDate = cast('" + crossOverDate + "' as DATE) ");
            sql.Append("AND CarrierId = 'ABCBS' and Owner is null ");
            sql.Append("and TPAId='").Append(tpaId).Append("' ");
            sql.Append("AND serviceType = '" + serviceType + "' ");

            if (isDenied)
            {
                sql.Append("AND ClaimReceiptType = 'DENIED' ");
            }
            else
            {
                sql.Append("AND ClaimReceiptType = 'NOT DENIED' ");
            }
            sql.Append("GROUP BY CrossOverDate, serviceType");

            return sql.ToString();
        }


        public static string GenUpdateTPAParticipantIdSqlForDentalClaim(string tpaId)
        {
            // Update TPAParticipant ID for Dental Claims

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "UpdateTPAParticipantIdForDentalClaims.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;
        }

           
        public static string GenCancelSqlForHPPharmaClaims(string tpaId)
        {
            // Cancel Harvard Pilgrims Pharma Claims

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "CancelHPPharmaClaims.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;
        }

                      
        public static string GenUpdateReversalReimbursementTypeForDentalXlsClaimsSql(string tpaId)
        {
            // Negative Dental xls claims. 
          
            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "UpdateReversalReimbusementTypeForDentalXlsClaims.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;

        }


        public static string GenUpdateReimbursementTypeForDentalXlsClaimsWithAPastSql(string tpaId)
        {
            // Dental xls claims with a Past. 

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "UpdateReimbusementTypeForDentalXlsClaimsWithAPast.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;

        }


        public static string GenDentalXlsClaimsWithUnprocessedNewSelectSql(string tpaId)
        {
            // Dental xls claims with unprocessed New

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "getDentalXlsClaimsWithUnprocessedNew.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;

        }
        
                
        public static string GenSelectDentalClaimsSqlForAggregation()
        {
            // Dental claims for aggregation

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "5_ForDentalClaims.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;
        }
             
        
        public static string GenUpdateProcessedSqlForWithHistoryWithLegacyId()
        {
            //Sent To TAR

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "3ac_WithHistory_AndSentToTAR.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;

        }


        public static string GenUpdateProcessedSqlForWithHistoryWithNoTASCIdAndWithRA()
        {
            // Not sent to TWI

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "3b_WithHistoryButHasRA_AndNotSent.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;

        }


        public static string GenUpdateProcessedSqlForSAAIdInClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(TASC_Constants.CLAIM_PROCESSED_SAAID).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");

            updateSql.Append("WHERE Processed IS NULL  ");
            updateSql.Append("AND ServiceType  in ('H', 'P') ");
            updateSql.Append("AND LEN(TPAParticipantId)<12 ");
            updateSql.Append("AND CarrierId='ABCBS' ");
            updateSql.Append("and TPAId='").Append(tpaId).Append("' ");


            return updateSql.ToString();

        }

              
        public static string GenUpdateProcessedSqlForACHClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(TASC_Constants.CLAIM_PROCESSED_ACH).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append(" WHERE id IN( ");

            StringBuilder selectSql = new StringBuilder();

            selectSql.Append("SELECT distinct a.Id ");
            selectSql.Append("FROM Claim AS a INNER JOIN ");
            selectSql.Append("Participant AS b ON a.TPAParticipantId = b.TPAParticipantId ");
            selectSql.Append("WHERE (b.EIN = '710236857'  ");
            selectSql.Append("   AND (     (a.ProviderId  IN ('1598773079','1194776757','1346230968')) ");
            selectSql.Append("          OR (a.ProviderId = '1134155831' AND a.ServiceType='P' and a.DivisionId not in ('0100230011', '0100230012', '0100230021', '0100230022')) ");
            selectSql.Append("          OR (a.ProviderId = '1134155831' AND a.ServiceType='H'))) ");
            selectSql.Append("AND a.Processed IS NULL  ");
            selectSql.Append("AND a.CarrierId='ABCBS'  ");
            selectSql.Append("and TPAId='").Append(tpaId).Append("' ");
            selectSql.Append("AND a.ServiceType = b.Channel ");
            selectSql.Append("AND b.Channel in ('H', 'P') ");


            updateSql.Append(selectSql);
            updateSql.Append(")");
            return updateSql.ToString();

        }



        //public static string GenUpdateProcessedSqlForUnclearAdjustmentClaims(string tpaId, string carrierId, string serviceType=null)
        //{
        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append("UPDATE Claim SET Processed = '").Append(TASC_Constants.CLAIM_PROCESSED_UNCLEAR_ADJUSTMENT_CODE).Append("' ");
        //    updateSql.Append(", ProcessedDate=getDate() ");

        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");

        //    updateSql.Append("and CarrierId='").Append(carrierId).Append("' ");
            
        //    if (!String.IsNullOrEmpty(serviceType))
        //    {
        //        updateSql.Append("and ServiceType='").Append(serviceType).Append("' ");
        //    }
        //    updateSql.Append("and isnull(AdjustmentType,'')!='' ");
        //    return updateSql.ToString();
        //}



        public static string GenSelectUnprocessedClaimsSqlForAggregation(string tpaId)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append("select * ");
            sql.Append("from Claim ");
            sql.Append("where processed is null ");
            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");
            //sql.Append("and ServiceType  in ('H', 'P', 'C') ");
            sql.Append("and CarrierId != 'ABCBS' ");
            sql.Append("and TPAId='").Append(tpaId).Append("' ");
            sql.Append("order by CarrierId, ClaimNumber, ClaimRecordNum, Id  ");

            return sql.ToString();

        }

        
        public static new string GenUpdateProcessedSqlForNoHistory(string tpaId)
        {
            //No History

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "2_WithNoHistory.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;

        }


        public static string GenSelectSqlForCoventryReplacements(string carrierId)
        {
            StringBuilder selectSQL = new StringBuilder();
            selectSQL.Append("select * ");
            selectSQL.Append("from claim ");
            selectSQL.Append("where reimbursementtype in ('N', 'M') ");
            selectSQL.Append("and carrierid='").Append(carrierId).Append("' ");
            selectSQL.Append("and servicerecordnum in ( ");
            selectSQL.Append("select distinct servicerecordnum ");
            selectSQL.Append("from claim ");
            selectSQL.Append("where reimbursementtype = 'M' ");
            selectSQL.Append("and processed is null ");
            selectSQL.Append("and carrierid='").Append(carrierId).Append("' ");
            selectSQL.Append(") ");
            selectSQL.Append("order by ClaimNumber, ClaimRecordNum, id ");
            return selectSQL.ToString();
        }

        
        public static string GenUpdateReimbursementTypeSqlForCoventryClaim(List<int> claimIds)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set AdjustmentType=ReimbursementType, ReimbursementType='A' ");
            updateSql.Append("where id ").Append(GetInClause(claimIds));
            return updateSql.ToString();
        }

              
        
        //public static string GenSelectSqlForExceptionReport(string tpaId, int noOfDaysOfHistory, string processedFlags, string serviceTypes, string eins, string carriers)
        //{
        //    StringBuilder selectSQL = new StringBuilder();

        //    selectSQL.Append("select a.ServiceType, a.CarrierId, a.EIN , ISNULL(b.Name,a.EIN) as Employer, a.Payorid, a.PatientFirstName, a.PatientLastName, a.TPAParticipantId, a.Processed ");
        //    selectSQL.Append("from ( ");
        //    selectSQL.Append("select distinct ServiceType, CarrierId, EIN, Payorid, PatientFirstName, PatientLastName,TPAParticipantId, Processed ");
        //    selectSQL.Append("from Claim ");
            
        //    selectSQL.Append("where CrossOverDate >= getdate()-").Append(noOfDaysOfHistory).Append(" ");
        //    selectSQL.Append("and Processed ").Append(GetInClauseForStrings(processedFlags));
           
         
        //    if (!String.IsNullOrEmpty(serviceTypes))
        //    {
        //        selectSQL.Append("and ServiceType ").Append(GetInClauseForStrings(serviceTypes));
        //    }

        //    if (!String.IsNullOrEmpty(eins))
        //    {
        //        selectSQL.Append("and EIN ").Append(GetInClauseForStrings(eins));
        //    }

        //    if (!String.IsNullOrEmpty(carriers))
        //    {
        //        selectSQL.Append("and CarrierId ").Append(GetInClauseForStrings(carriers));
        //    }

        //    selectSQL.Append("and TPAId='").Append(tpaId).Append("' ");

        //    selectSQL.Append(") a left join Employer b ");
        //    selectSQL.Append("on a.EIN=b.Id ");

        //    selectSQL.Append("order by ServiceType desc,CarrierId, EIN ");

        //    return selectSQL.ToString();
        //}

        

        public static string GenUpdateProcessedSqlForBPSClaims()
        {
            // TASC HlthPlus BPS Claims

            StreamReader textFile = new StreamReader(System.IO.Path.Combine(customSqlFolder, "FlagTascHlthPlusBPSClaims.txt"));
            string sql = textFile.ReadToEnd();
            textFile.Close();
            return sql;

        }
        

        public static string GenUpdateProcessedSqlFoDCSClaims(string carrierId, string processedFlag)
        {
            // TASC Ameritas and UMR DCS Claims

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set Processed='").Append(processedFlag).Append("' ");
            updateSql.Append("where TPAId='TASC' ");
            updateSql.Append("and CarrierId='").Append(carrierId).Append("' ");
            updateSql.Append("and TargetSystem='").Append(ClaimConstants.TARGET_SYSTEM_DCS).Append("' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and not (ISNULL(Copay,0)=0 and isnull(Deductible,0)=0 and ISNULL(Coins,0)=0 and ISNULL(OverBeyond,0)=0 and ISNULL(NotCovered,0)=0 and ISNULL(TotalPatientLiability,0)=0 and ISNULL(OtherPR,0)=0) ");

            return updateSql.ToString();

        }
        

        public static string GenSelectSqlForNewNonDeniedClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, a.ServiceType, a.ServiceCode, ");
            sql.Append("isnull(a.CoPay,0)+ isnull(a.CoIns,0) + isnull(a.Deductible,0) +ISNULL(a.OverBeyond,0) + ISNULL(a.NotCovered,0) +  ISNULL(a.TotalPatientLiability,0)  as TotalPatientLiability, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            sql.Append("a.PatientLastName, a.PatientSuffix, a.ProviderId, a.ProviderName, CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, CONVERT(varchar(10), a.ReimbursementDate, 126) AS ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, isnull(substring(a.ProviderZip,1,5),null) as ProviderZip, a.PayTheProvider, ");
            sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, ");

            //sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.Name as EmployerName ");
            //sql.Append("FROM Claim as a left join Employer as b ");
            //sql.Append("ON b.Id = a.EIN ");

            sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.EmployerName as EmployerName ");
            sql.Append("FROM Claim as a left join Participant as b ");
            sql.Append("ON b.TPAParticipantId = a.TPAParticipantId ");

            sql.Append("WHERE a.TPAId='").Append(tpaId).Append("' ");
            //sql.Append("AND a.ServiceType in ('H', 'P', 'C')  ");
            sql.Append("AND ReimbursementType ='N' ");
            sql.Append("AND a.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("AND a.TargetSystem is null ");
            sql.Append("AND ClaimReceiptType = 'NOT DENIED' ");

            //sql.Append("UNION ");


            //sql.Append("SELECT distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, a.ServiceType, a.ServiceCode, ");
            //sql.Append("a.TotalPatientLiability, ");
            //sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            //sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            //sql.Append("a.PatientLastName, a.PatientSuffix, a.ProviderId, a.ProviderName, CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            //sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, CONVERT(varchar(10), a.ReimbursementDate, 126) AS ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            //sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, a.ProviderZip, a.PayTheProvider, ");
            //sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, ");
            //sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.Name as EmployerName ");
            //sql.Append("FROM Claim as a left join Employer as b ");
            //sql.Append("ON b.Id = a.EIN ");
            //sql.Append("WHERE a.TPAId='").Append(tpaId).Append("' ");
            //sql.Append("AND a.ServiceType = 'D'  ");
            //sql.Append("AND ReimbursementType ='N' ");
            //sql.Append("AND a.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            //sql.Append("AND ClaimReceiptType = 'NOT DENIED' ");



           

            sql.Append("ORDER BY ");
            sql.Append("TPAParticipantId, PatientLastName, PatientFirstName, ClaimNumber, ClaimRecordNum ");

            return sql.ToString();

        }


        public static string GenSelectSqlForAdjAndDeniedClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, a.ServiceType, a.ServiceCode, ");
            sql.Append("isnull(a.CoPay,0)+ isnull(a.CoIns,0) + isnull(a.Deductible,0) +ISNULL(a.OverBeyond,0) + ISNULL(a.NotCovered,0) +  ISNULL(a.TotalPatientLiability,0)  as TotalPatientLiability, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            sql.Append("a.PatientLastName, a.PatientSuffix, a.ProviderId, a.ProviderName, CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, CONVERT(varchar(10), a.ReimbursementDate, 126) AS ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, isnull(substring(a.ProviderZip,1,5),null) as ProviderZip, a.PayTheProvider, ");
            sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, ");

            //sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.Name as EmployerName ");
            //sql.Append("FROM Claim as a left join Employer as b ");
            //sql.Append("ON b.Id = a.EIN ");

            sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.EmployerName as EmployerName ");
            sql.Append("FROM Claim as a left join Participant as b ");
            sql.Append("ON b.TPAParticipantId = a.TPAParticipantId ");

            sql.Append("WHERE a.TPAId='").Append(tpaId).Append("' ");
            //sql.Append("AND a.ServiceType in ('H', 'P', 'C')  ");
            sql.Append("AND ReimbursementType in ('A', 'R') ");
            sql.Append("AND a.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("AND a.TargetSystem is null ");
            sql.Append("AND ClaimReceiptType = 'NOT DENIED' ");

            //sql.Append("UNION ");


            //sql.Append("SELECT distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, a.ServiceType, a.ServiceCode, ");
            //sql.Append("a.TotalPatientLiability, ");
            //sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            //sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            //sql.Append("a.PatientLastName, a.PatientSuffix, a.ProviderId, a.ProviderName, CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            //sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, CONVERT(varchar(10), a.ReimbursementDate, 126) AS ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            //sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, a.ProviderZip, a.PayTheProvider, ");
            //sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, ");
            //sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.Name as EmployerName ");
            //sql.Append("FROM Claim as a left join Employer as b ");
            //sql.Append("ON b.Id = a.EIN ");
            //sql.Append("WHERE a.TPAId='").Append(tpaId).Append("' ");
            //sql.Append("AND a.ServiceType = 'D'  ");
            //sql.Append("AND ReimbursementType in ('A', 'R') ");
            //sql.Append("AND a.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            //sql.Append("AND ClaimReceiptType = 'NOT DENIED' ");


            sql.Append("UNION ");


            sql.Append("SELECT distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, a.ServiceType, a.ServiceCode,");
            sql.Append("ISNULL(a.NotCovered,0)  as TotalPatientLiability, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            sql.Append("a.PatientLastName, a.PatientSuffix, a.ProviderId, a.ProviderName, CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, CONVERT(varchar(10), a.ReimbursementDate, 126) AS ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, isnull(substring(a.ProviderZip,1,5),null) as ProviderZip, a.PayTheProvider, ");
            sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, ");

            //sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.Name as EmployerName ");
            //sql.Append("FROM Claim as a left join Employer as b ");
            //sql.Append("ON b.Id = a.EIN ");

            sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.EmployerName as EmployerName ");
            sql.Append("FROM Claim as a left join Participant as b ");
            sql.Append("ON b.TPAParticipantId = a.TPAParticipantId ");

            sql.Append("WHERE a.TPAId='").Append(tpaId).Append("' ");
            sql.Append("AND a.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("AND a.TargetSystem is null ");
            sql.Append("AND a.ClaimReceiptType = 'DENIED' AND a.QME in ('Y','?') ");


            sql.Append("ORDER BY ");
            sql.Append("TPAParticipantId, PatientLastName, PatientFirstName, ClaimNumber, ClaimRecordNum ");

            return sql.ToString();

        }
        
        

        //public static string GenDuplicateBCBSILClaimCountSql(string tpaId, string carrierId)
        //{
        //    // Get Duplicate Claim Count for New Claims
        //    StringBuilder sql = new StringBuilder();
        //    sql.Append("select b.ServiceRecordNum, b.claimcount from  ");
        //    sql.Append("( ");
        //    sql.Append("select ServiceRecordNum, COUNT(id) as claimcount ");
        //    sql.Append("from claim ");
        //    sql.Append("where ServiceRecordNum in ");
        //       sql.Append("(  ");   
        //        sql.Append("select distinct ServiceRecordNum ");
        //        sql.Append("from Claim ");
        //        sql.Append("where processed is null ");
        //        sql.Append("and ReimbursementType='N' ");
        //        sql.Append("and TPAId = '").Append(tpaId).Append("' ");
        //        sql.Append("and CarrierId='").Append(carrierId).Append("' ");
        //    sql.Append("   ) ");
        //    sql.Append("and ReimbursementType='N' ");
        //    sql.Append("and Owner is null ");
        //    sql.Append("and TPAId = '").Append(tpaId).Append("' ");
        //    sql.Append("and CarrierId='").Append(carrierId).Append("' ");
        //    sql.Append("and Processed not in ('MERGED', 'DENIRC', 'OTHERPR', 'ZEROAMT') ");
        //    sql.Append("group by ServiceRecordNum) b ");
        //    sql.Append("where b.claimcount>1 ");

        //    return sql.ToString();
        //}



        public static string GetUpdateProcessedSqlForDuplicateBCBSILClaimsOfPastClaims(string tpaId, string carrierId, string serviceType = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set Processed='").Append(ClaimConstants.CLAIM_PROCESSED_DUPLICATE_CLAIM).Append("' ");
            updateSql.Append("where ServiceRecordNum in ");
            updateSql.Append("( ");
                //had claims in past
                updateSql.Append("select distinct ServiceRecordNum ");
                updateSql.Append("from Claim ");
                updateSql.Append("where ServiceRecordNum in ");
                updateSql.Append("( ");
                //unprocessed New claims 
                    updateSql.Append("select distinct ServiceRecordNum  ");
                    updateSql.Append("from Claim ");
                    updateSql.Append("where processed is null  ");
                    updateSql.Append("and ReimbursementType='N'  ");
                    updateSql.Append("and TPAId='").Append(tpaId).Append("' ");
                    updateSql.Append("and CarrierId='").Append(carrierId).Append("' ");
                    if (!String.IsNullOrEmpty(serviceType))
                    {
                        updateSql.Append("and ServiceType='").Append(serviceType).Append("' ");
                    }
                updateSql.Append(") ");
                updateSql.Append("and (Processed is not null and Processed not in ('MERGED', 'DENIRC', 'OTHERPR', 'ZEROAMT'))");
                updateSql.Append("and Owner is null ");
                updateSql.Append("and ReimbursementType='N'  ");
                updateSql.Append("and TPAId='").Append(tpaId).Append("' ");
            updateSql.Append(") ");
            updateSql.Append("and processed is null ");
            updateSql.Append("and ReimbursementType='N'  ");
            updateSql.Append("and TPAId='").Append(tpaId).Append("' ");

            return updateSql.ToString();
        }



        public static string GenUpdateSqlToChangeToNewAndResetNoHistAdjustmentClaims(string tpaId, string serviceType = null)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set  OrgReimbursementType=ReimbursementType, ReimbursementType='N', Processed=null ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and CarrierId not in ('BCBSIL', 'BCBSTX', 'BCBSOK') ");
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType='").Append(serviceType).Append("' ");
            }
            updateSql.Append("and ReimbursementType='A' ");
            updateSql.Append("and Processed='NOHIST' ");
            updateSql.Append("and ProcessedDate is null ");
            return updateSql.ToString();
        }



        public static string GenUpdateSqlToChangeToNewAndResetNoHistReversalClaims(string tpaId, string serviceType = null)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set  OrgReimbursementType=ReimbursementType, ReimbursementType='N', Processed=null ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and CarrierId in ('BCBSIL', 'BCBSTX', 'BCBSOK') ");
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType='").Append(serviceType).Append("' ");
            }
            updateSql.Append("and ReimbursementType='R' ");
            updateSql.Append("and Processed='NOHIST' ");
            updateSql.Append("and ProcessedDate is null ");
            return updateSql.ToString();
        }



        //public static string GenUpdateProcessedSqlForDisallowedClaims(string tpaId, string carrierId, string serviceType, List<string> reasonCodes, bool doNotUpdateProcessedDate = false)
        //{
        //    StringBuilder updateSql = new StringBuilder();

        //    updateSql.Append("UPDATE Claim SET Processed = '").Append(TASC_Constants.CLAIM_PROCESSED_UNSURE).Append("' ");
        //    if (doNotUpdateProcessedDate == false)
        //    {
        //        updateSql.Append(", ProcessedDate=getDate() ");
        //    }

        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
        //    if (carrierId != null)
        //    {
        //        updateSql.Append("AND CarrierId='").Append(carrierId).Append("' ");
        //    }
        //    if (serviceType != null)
        //    {
        //        updateSql.Append("AND ServiceType='").Append(serviceType).Append("' ");
        //    }
        //    updateSql.Append("AND DisallowedReasonCode ").Append(GetInClause(reasonCodes));
         

        //    return updateSql.ToString();
        //}




        //public static string GenUpdateProcessedSqlForUnclearAmeritasReversalClaims(string tpaId, string carrierId, string serviceType = null)
        //{
        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append("UPDATE Claim SET Processed = '").Append(TASC_Constants.CLAIM_PROCESSED_UNCLEAR_REVERSAL_CODE).Append("' ");
        //    updateSql.Append(", ProcessedDate=getDate() ");

        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");

        //    updateSql.Append("and CarrierId='").Append(carrierId).Append("' ");

        //    if (!String.IsNullOrEmpty(serviceType))
        //    {
        //        updateSql.Append("and ServiceType='").Append(serviceType).Append("' ");
        //    }
        //    updateSql.Append("and DisallowedReasonCode in ('VO', 'RE') ");
        //    return updateSql.ToString();
        //}



        //public static string GenUpdateProcessedSqlForAmeritasClaimsWithDuplicateProcedure(string tpaId, string carrierId, string serviceType = null)
        //{
        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append("UPDATE Claim SET Processed = '").Append(TASC_Constants.CLAIM_PROCESSED_DUPLICATE_PROCEDURE).Append("' ");
        //    updateSql.Append(", ProcessedDate=getDate() ");

        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");

        //    updateSql.Append("and CarrierId='").Append(carrierId).Append("' ");

        //    if (!String.IsNullOrEmpty(serviceType))
        //    {
        //        updateSql.Append("and ServiceType='").Append(serviceType).Append("' ");
        //    }
        //    updateSql.Append("and DisallowedReasonCode ='DP' ");
        //    return updateSql.ToString();
        //}



        private static string GetInClause(List<int> valuesList)
        {

            if (valuesList != null && valuesList.Count > 0)
            {
                StringBuilder inClause = new StringBuilder(" IN (");
                bool isFirst = true;
                foreach (int value in valuesList)
                {
                    if (!isFirst)
                    {
                        inClause.Append(",");
                    }
                    else
                    {
                        isFirst = false;
                    }
                    inClause.Append(value);
                }
                inClause.Append(") ");
                return inClause.ToString();
            }
            else
            {
                return null;
            }

        }


      
    }


}
