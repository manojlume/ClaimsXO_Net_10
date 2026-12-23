using System;
using System.Text;
using CXCCore;
using CXCCore.Utility;
using System.Collections;
using System.Collections.Generic;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;

namespace CXC.GDI.Utility
{
    public class GDI_SQLSource : CXCCore.Utility.SQLSource
    {

        private static readonly string customSqlFolder = System.IO.Path.Combine(GDI_Constants.CLAIM_TPAID_GDI, ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_SQLS_PATH));

        private const string CARRIER_ID_HPHC = "HPHC";

        private const string INVALID_SSN_VALUES = " ('UNKNOWN','*','','000000000') ";

        private GDI_SQLSource()
        {
        }


        public static SqlWithParameters GenSelectSqlForManualPatient(string tpaId, string carrierId = null, string serviceType = null)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT DISTINCT Processed,a.EmployerName,a.EIN,a.PayorId,a.PatientFirstName,a.PatientSSN,a.PatientLastName,  ");
            sql.Append("a.CarrierId,a.EmployeeFirstName,a.EmployeeLastName,b.Name AS EmployerNameInControl ");
            sql.Append("FROM Claim as a left join (select distinct TPAId, CarrierId, EIN, Name from Client) as b ");
            sql.Append("on b.TPAId=a.TPAId and b.CarrierId=a.CarrierId and b.EIN=a.EIN ");
            sql.Append("where a.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and a.CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and a.ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("AND a.ProcessedDate is null  ");
            sql.Append("and a.Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));
            sql.Append("AND a.ClaimReceiptType = 'NOT DENIED' ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlForProcessedDateForManualPatient(string tpaId, IList<string> patientSSNs)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE Claim SET ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ProcessedDate is null  ");
            updateSql.Append("AND Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));
            updateSql.Append("and patientSSN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_PATIENT_SSN));


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PATIENT_SSN, patientSSNs, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForManualClaims(string tpaId, string carrierId = null, string serviceType = null)
        {
            StringBuilder sql = new StringBuilder();

            //sql.Append("SELECT a.TPAId, a.CarrierId, isnull(a.EmployerName, a.EIN) as EmployerName, a.PayorId, a.TPAParticipantId, a.SubscriberId, ");

            sql.Append("SELECT a.TPAId, a.CarrierId, a.EmployerName, a.EIN, a.PayorId, a.TPAParticipantId, a.SubscriberId, ");
            sql.Append("a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, a.PatientLastName, ");
            sql.Append("a.Id, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, a.SourceClaimNumber, ");
            sql.Append("CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, Processed, ");
            sql.Append("a.ServiceType, a.ReimbursementType, a.AdjustmentType, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, ");
            sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderName, ");
            sql.Append("a.PlanId, a.GroupId, a.DivisionId, a.LOB, ");
            sql.Append("a.XOFileName, a.SourceFileDate, a.Notes, a.UserDefined1, a.UserDefined2, a.UserDefined3, a.UserDefined4, a.UserDefined5, ");
            sql.Append("a.HasDummyClaimLineNumber, a.EmployeeFirstName, a.EmployeeLastName , b.Name as EmployerNameInControl, a.PayTheProvider, a.IsSensitive ");
            sql.Append("FROM Claim as a left join (select distinct TPAId, CarrierId, EIN, Name from Client) as b ");
            sql.Append("on b.TPAId=a.TPAId and b.CarrierId=a.CarrierId and b.EIN=a.EIN ");
            sql.Append("where a.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and a.CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and a.ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("AND a.ProcessedDate is null  ");
            sql.Append("and a.Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));
            sql.Append("AND a.ClaimReceiptType = 'NOT DENIED' ");
            sql.Append("ORDER BY a.PlanId, a.ClaimNumber, a.ClaimRecordNum ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectUnprocessedClaimsSqlForAggregation(string tpaId)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append("select * ");
            sql.Append("from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and processed is null ");
            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");
            sql.Append("order by CarrierId, ClaimNumber, ClaimRecordNum, Id  ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public new static SqlWithParameters GenUpdateProcessedSqlForExpiredPlanClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_SERVICE_DATE_FILTER).Append("' ");
            updateSql.Append("WHERE Id in ");
                        updateSql.Append("( ");
                        updateSql.Append("select distinct id from Claim ");
                        updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        //updateSql.Append("and CarrierId != '").Append(CARRIER_ID_HPHC).Append("' ");
                        updateSql.Append("AND Processed is null ");
                        updateSql.Append("and not exists ( ");
                                        updateSql.Append("select * from Client ");
                                        updateSql.Append("where client.EIN=claim.EIN ");
                                        updateSql.Append("and client.StartDate <= Claim.ServiceFrom and client.RunoutDate>=claim.ServiceFrom) ");
                        updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNoExpenseCovered(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("Update Claim Set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_EXPENSE_NOT_COVERED).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            //updateSql.Append(", Copay=OrgCopay, Deductible=OrgDeductible, Coins=OrgCoins "); //TODO: Do we need to do this?
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and (isnull(Copay,0)=0 and isnull(Deductible,0)=0 and isnull(Coins,0)=0  ");
            updateSql.Append("and isnull(TotalPatientLiability,0)=0) ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlToStoreOriginalAmountsInDentalClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update claim set OrgDeductible  = TotalPatientLiability , "); // Set TotalPatientLiability column.
            updateSql.Append("ExpenseBucketCoverage  = "); // Set ExpenseBucketCoverage column.
                                    updateSql.Append(" (select case when Dental ='Y' ");
                                    updateSql.Append("then 10  ");
                                    updateSql.Append("else 0 end  ");
                                    updateSql.Append("from Client cl  ");
                                    updateSql.Append("where cl.TPAId= Claim.TPAId ");
                                    updateSql.Append("and cl.CarrierId= Claim.CarrierId ");
                                    updateSql.Append("and cl.EIN= Claim.EIN  ");
                                    updateSql.Append("and Claim.ServiceFrom>=cl.StartDate and Claim.ServiceFrom<=cl.RunoutDate ) ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Servicetype ='D' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(OrgDeductible,0)=0 "); //this check is to ensure that orginal amounts do not get overwritten inadvertently during re-processing
            updateSql.Append("and exists ( ");
                        updateSql.Append("select 1 from Client cl ");
                        updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and cl.CarrierId=Claim.CarrierId ");            
                        updateSql.Append("and cl.EIN= Claim.EIN ");
                        updateSql.Append("and (Claim.ServiceFrom >= cl.StartDate and Claim.ServiceFrom <= cl.RunoutDate) ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;



        }


        public static SqlWithParameters GenUpdateSqlToResetDentalTotalPatientLiability(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set TotalPatientLiability = 0 ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(TotalPatientLiability,0) !=0 ");
            updateSql.Append("and ServiceType ='D' ");
            updateSql.Append("and exists ");
                        updateSql.Append(" (select 1 from Client cl  ");
                        updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and cl.CarrierId= Claim.CarrierId ");
                        updateSql.Append("and cl.EIN= Claim.EIN ");            
                        updateSql.Append("and (cl.StartDate <= Claim.ServiceFrom and cl.RunoutDate >= Claim.ServiceFrom) ");
                        updateSql.Append("and isnull(Dental, 'N') = 'N' ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public new static SqlWithParameters GenUpdateProcessedSqlForInvalidPlanInClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PLAN).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL  ");
            //updateSql.Append("and CarrierId != '").Append(CARRIER_ID_HPHC).Append("' ");
            updateSql.Append("AND NOT EXISTS ( ");
                            updateSql.Append("SELECT EIN FROM Client ");
                            updateSql.Append("WHERE Client.TPAId= Claim.TPAId ");
                            updateSql.Append("AND Client.CarrierId= Claim.CarrierId ");
                            updateSql.Append("AND Client.EIN= Claim.EIN ");
            updateSql.Append(")");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        #region Filtering Dental and Vision Claims

        public static SqlWithParameters GenUpdateProcessedSqlForFilteringDentalAndVisionClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append("', ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and (ServiceType ='").Append(ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL).Append("' or ServiceType ='").Append(ClaimConstants.CLAIM_SERVICE_TYPE_VISION).Append("')");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        #endregion Filtering Dental and Vision Claims


        #region Denied claims

        public static SqlWithParameters GenUpdateProcessedSqlForFilteringDeniedClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_DENIED).Append("', ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ClaimReceiptType ='").Append(GDI_Constants.CLAIM_PROCESSED_DENIED).Append("'");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        #endregion Denied claims


        #region NonParticipant and Eligibility Filter


        public static SqlWithParameters GenUpdateProcessedSqlForNonParticipatingEmployer(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPATING_EMPLOYER).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility np ");
                            updateSql.Append("where np.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and np.FilterType='NonParticipant' ");
                            updateSql.Append("and np.CarrierId=claim.CarrierId ");
                            updateSql.Append("and np.EIN=Claim.EIN ");
                            updateSql.Append("and ( np.Channel is null or np.Channel=claim.ServiceType ) ");
                            updateSql.Append("and np.CoverageType='0' ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GenUpdateProcessedSqlForAllNonParticipantDependantsUsingEIN(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            // patient ssn has a value and is not the same as participant ssn
            updateSql.Append("and PatientSSN is not null ");
            //11 updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ")");
            updateSql.Append("and PatientSSN!=PayorId  ");
            updateSql.Append("and exists ( ");
                                updateSql.Append("select * from Eligibility np ");
                                updateSql.Append("where np.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and np.FilterType='NonParticipant' ");
                                updateSql.Append("and np.CarrierId=claim.CarrierId ");
                                updateSql.Append("and np.EIN=Claim.EIN ");
                                updateSql.Append("and ( np.Channel is null or np.Channel=claim.ServiceType ) ");
                                updateSql.Append("and np.CoverageType='4' ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GenUpdateProcessedSqlForNonParticipantEmployeeAndDependants(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility np ");
                            updateSql.Append("where np.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and np.FilterType='NonParticipant' ");
                            updateSql.Append("and np.CarrierId=claim.CarrierId ");
                            updateSql.Append("and np.EIN=Claim.EIN ");
                            updateSql.Append("and ( np.Channel is null or np.Channel=claim.ServiceType ) ");
                            updateSql.Append("and np.SubscriberSSN=Claim.PayorId ");
                            updateSql.Append("and np.CoverageType='1' ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForAllNonParticipantDependantsUsingSSN(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            // patient ssn has a value and is not the same as participant ssn
            updateSql.Append("and PatientSSN is not null ");
            //11  updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ")");
            updateSql.Append("and PatientSSN!=PayorId  ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility np ");
                            updateSql.Append("where np.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and np.FilterType='NonParticipant' ");
                            updateSql.Append("and np.CarrierId=claim.CarrierId ");
                            updateSql.Append("and np.EIN=Claim.EIN ");
                            updateSql.Append("and ( np.Channel is null or np.Channel=claim.ServiceType ) ");
                            updateSql.Append("and np.SubscriberSSN=Claim.PayorId ");
                            //updateSql.Append("and not (np.SubscriberFirstName=Claim.PatientFirstName and np.SubscriberLastName=Claim.PatientLastName) ");
                            updateSql.Append("and np.CoverageType='2' ) ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForAllNonParticipantDependantsUsingName(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            // PatientSSN is not available
            //11 updateSql.Append("and (PatientSSN is null or dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and (PatientSSN is null or dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ") ");
            updateSql.Append("and dbo.DecryptValue(PatientFirstName)!='' ");
            updateSql.Append("and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility np ");
                            updateSql.Append("where np.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and np.FilterType='NonParticipant' ");
                            updateSql.Append("and np.CarrierId=claim.CarrierId ");
                            updateSql.Append("and np.EIN=Claim.EIN ");
                            updateSql.Append("and ( np.Channel is null or np.Channel=claim.ServiceType ) ");
                            updateSql.Append("and np.SubscriberSSN=Claim.PayorId ");
                            updateSql.Append("and not (np.SubscriberFirstName=Claim.PatientFirstName and np.SubscriberLastName=Claim.PatientLastName) "); //this is needed to make sure that it is not an employee claim since in some employee claims , the employee name and patient name do not exactly match because of middle initial in employee first name but not in patient first name
                            updateSql.Append("and np.CoverageType='2' ) ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNonParticipantListedDependantsUsingSSN(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            // patient ssn has a value and is not the same as participant ssn
            updateSql.Append("and PatientSSN is not null ");
            //11 updateSql.Append("and not (dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ")");
            updateSql.Append("and PatientSSN!=PayorId  ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility np ");
                            updateSql.Append("where np.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and np.FilterType='NonParticipant' ");
                            updateSql.Append("and np.CarrierId=claim.CarrierId ");
                            updateSql.Append("and np.EIN=Claim.EIN ");
                            updateSql.Append("and ( np.Channel is null or np.Channel=claim.ServiceType ) ");
                            updateSql.Append("and np.SubscriberSSN=Claim.PayorId ");
                            updateSql.Append("and np.MemberSSN=Claim.PatientSSN ");
                            updateSql.Append("and np.CoverageType='3' ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNonParticipantListedDependantsUsingName(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            //updateSql.Append("and (PatientSSN is null or  dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='' ) "); 
            // PatientSSN is not available
            //11 updateSql.Append("and (PatientSSN is null or dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and (PatientSSN is null or dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ") ");
            updateSql.Append("and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ");
            updateSql.Append("and exists ( ");
                                updateSql.Append("select * from Eligibility np ");
                                updateSql.Append("where np.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and np.FilterType='NonParticipant' ");
                                updateSql.Append("and np.CarrierId=claim.CarrierId ");
                                updateSql.Append("and np.EIN=Claim.EIN ");
                                updateSql.Append("and ( np.Channel is null or np.Channel=claim.ServiceType ) ");
                                updateSql.Append("and np.SubscriberSSN=Claim.PayorId ");
                                updateSql.Append("and np.MemberFirstName=claim.PatientFirstName and np.MemberLastName=claim.PatientLastName ");
                                updateSql.Append("and np.CoverageType='3' ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNonParticipantListedDependantsWithoutSSNInFilterUsingName(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and dbo.DecryptValue(PatientFirstName)!='' ");
            updateSql.Append("and exists ( ");
                                updateSql.Append("select * from Eligibility np ");
                                updateSql.Append("where np.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and np.FilterType='NonParticipant' ");
                                updateSql.Append("and np.CarrierId=claim.CarrierId ");
                                updateSql.Append("and np.EIN=Claim.EIN ");
                                updateSql.Append("and ( np.Channel is null or np.Channel=claim.ServiceType ) ");
                                updateSql.Append("and np.SubscriberSSN=Claim.PayorId ");
                                updateSql.Append("and (dbo.DecryptValue(np.MemberSSN) = '' or np.MemberSSN is null) ");
                                updateSql.Append("and np.MemberFirstName=Claim.PatientFirstName and np.MemberLastName=Claim.PatientLastName ");
                                updateSql.Append("and np.CoverageType='3' ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenUpdateProcessedSqlForInvalidLH1CodeClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_INVALID_LH1_CODE).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and exists ( ");
                                    updateSql.Append("select 1 from Eligibility e  ");
                                    updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    updateSql.Append("and e.FilterType='Eligibility' ");
                                    updateSql.Append("and e.SubscriberSSN=Claim.PayorId) ");
            updateSql.Append("and not exists ( ");
                                    updateSql.Append("select SubscriberSSN from Eligibility e ");
                                    updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    updateSql.Append("and e.FilterType='Eligibility' ");
                                    updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
                                    updateSql.Append("and e.SubscriberSSN=Claim.PayorId) ");

            
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenUpdateProcessedSqlForInvalidParticipantClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and PayorId not in ( ");
                                    updateSql.Append("select SubscriberSSN from Eligibility e ");
                                    updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    updateSql.Append("and e.FilterType='Eligibility' ");
                                    updateSql.Append("and e.SubscriberSSN=Claim.PayorId) ");

            
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForEmployeeOnlyCoveredClaimsInControlFileUsingSSN(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NO_DEPENDENT_COVERAGE).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            // patient ssn has a value and is not the same as participant ssn
            updateSql.Append("and PatientSSN is not null ");
            //11   updateSql.Append("and not (dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ")");
            updateSql.Append("and PatientSSN!=PayorId  ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Client cl ");
                            updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and cl.EIN= Claim.EIN ");
                            updateSql.Append("and (Claim.ServiceFrom >= cl.StartDate and Claim.ServiceFrom <= cl.RunoutDate) ");
                            updateSql.Append("and ( ");
                                        updateSql.Append("(Claim.ServiceType='H' and cl.MedEmployeeOnly='Y') ");
                                        updateSql.Append("or (Claim.ServiceType='MC' and cl.MedEmployeeOnly='Y') ");
                                        updateSql.Append("or (Claim.ServiceType='P' and cl.PharmaEmployeeOnly='Y') ");
                            updateSql.Append(") ");
            updateSql.Append(") ");




            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        //TODO: Do we need to do this? 
        //If we do this, then employee claims, where employee first name does not match with patient first name because of middle initial in employee first name, 
        //could get treated as a dependent claim because of the name mismatch and therefore get inadvertently flagged as NODEPC
        //public static string GenUpdateProcessedSqlForEmployeeOnlyCoveredClaimsInControlFileUsingName(string tpaId)
        //{

        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NO_DEPENDENT_COVERAGE).Append("' ");
        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append("and Processed is null ");

        //    // PatientSSN is not available
        //    updateSql.Append("and (PatientSSN is null or dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");

        //    updateSql.Append("and dbo.DecryptValue(PatientFirstName)!='' ");
        //    updateSql.Append("and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ");

        //    updateSql.Append("and exists ( ");

        //        updateSql.Append("select * from Client cl ");
        //        updateSql.Append("where cl.TPAId='").Append(tpaId).Append("' ");

        //        updateSql.Append("and cl.EIN= Claim.EIN ");
        //        updateSql.Append("and Claim.ServiceFrom >= cl.StartDate and Claim.ServiceFrom <= cl.RunoutDate) ");
        //        updateSql.Append("and ( ");
        //            updateSql.Append(" (Claim.ServiceType='H' && cl.MedEmployeeOnly='Y') ");
        //            updateSql.Append("or (Claim.ServiceType='MC' && cl.MedEmployeeOnly='Y') "); 
        //            updateSql.Append("or (Claim.ServiceType='P' && cl.PharmaEmployeeOnly='Y') ");
        //        updateSql.Append(") ");

        //    updateSql.Append(" )");



        //    return updateSql.ToString();

        //}


        public static SqlWithParameters GenUpdateProcessedSqlForEmployeeOnlyCoveredClaimsUsingSSN(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NO_DEPENDENT_COVERAGE).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            // patient ssn has a value and is not the same as participant ssn
            updateSql.Append("and PatientSSN is not null ");
            //11 updateSql.Append("and not (dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ")");
            updateSql.Append("and PatientSSN!=PayorId  ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility e ");
                            updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and e.FilterType='Eligibility' ");
                            updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
                            updateSql.Append("and e.SubscriberSSN=Claim.PayorId ");
                            updateSql.Append("and e.CoverageType='0' ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForEmployeeOnlyCoveredClaimsUsingName(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NO_DEPENDENT_COVERAGE).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");

            // PatientSSN is not available
            //11 updateSql.Append("and (PatientSSN is null or dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and (PatientSSN is null or dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ") ");
            updateSql.Append("and dbo.DecryptValue(PatientFirstName)!='' ");
            updateSql.Append("and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility e ");
                            updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and e.FilterType='Eligibility' ");
                            updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
                            updateSql.Append("and e.SubscriberSSN=Claim.PayorId ");
                            updateSql.Append("and not (e.SubscriberFirstName=Claim.PatientFirstName and e.SubscriberLastName=Claim.PatientLastName) "); //this is needed to make sure that it is not an employee claim since in some employee claims , the employee name and patient name do not exactly match because of middle initial in employee first name but not in patient first name
                            updateSql.Append("and e.CoverageType='0' ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        //public static string GenUpdateProcessedSqlForCoveredDependantClaimsUsingSSN(string tpaId)
        //{

        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_COVERED_DEP_TEMP).Append("' ");
        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append("and Processed is null ");

        //    // patient ssn has a value and is not the same as participant ssn
        //    updateSql.Append("and PatientSSN is not null ");
        //    updateSql.Append("and not (dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
        //    updateSql.Append("and PatientSSN!=PayorId  ");


        //    updateSql.Append("and ( ");

        //    updateSql.Append(" exists ( ");
        //    updateSql.Append("select * from Eligibility e ");
        //    updateSql.Append("where e.TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append("and e.FilterType='Eligibility' ");
        //    updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
        //    updateSql.Append("and e.SubscriberSSN=Claim.PayorId ");
        //    updateSql.Append("and e.MemberSSN=Claim.PatientSSN ");
        //    updateSql.Append("and e.CoverageType!='0' )");

        //    updateSql.Append(") ");


        //    return updateSql.ToString();
        //}


        //public static string GenUpdateProcessedSqlForCoveredEmployeeClaimsWithoutSSNInFilterUsingName(string tpaId)
        //{
        //    // This is the scenario where Member SSN is not available in Eligibility, and it is an Employee Claim. In this case:
        //    // Member SSN may is not available in Elgiibility
        //    // Patient SSN may nor may not be available in Claim
        //    // Patient Name is available in Claim
        //    // Patient Name in Claim matches with Subscriber Name in Eligiblity , i.e. employee claim
        //    // Member Name may or may not be available in Eligibility

        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_COVERED_DEP_TEMP).Append("' ");
        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append("and Processed is null ");

        //    //updateSql.Append("and PatientSSN=PayorId  ");
        //    updateSql.Append("and dbo.DecryptValue(PatientFirstName)!='' ");

        //    updateSql.Append("and ( ");

        //    updateSql.Append("exists ( ");
        //    updateSql.Append("select * from Eligibility e ");
        //    updateSql.Append("where e.TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append("and e.FilterType='Eligibility' ");
        //    updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
        //    updateSql.Append("and e.SubscriberSSN=Claim.PayorId ");
        //    updateSql.Append("and (dbo.DecryptValue(e.MemberSSN) = '' or e.MemberSSN is null) ");
        //    updateSql.Append("and e.SubscriberFirstName=Claim.PatientFirstName and e.SubscriberLastName=Claim.PatientLastName ");
        //    updateSql.Append("and e.CoverageType!='0' )");

        //    updateSql.Append(") ");


        //    return updateSql.ToString();
        //}


        public static SqlWithParameters GenUpdateProcessedSqlForCoveredDependantClaimsWithoutSSNInFilterUsingName(string tpaId)
        {
            // This is the scenario where Member SSN is not available in Eligibility, and it is an Dependent Claim. In this case:
            // Member SSN may is not available in Elgiibility
            // Patient SSN may nor may not be available in Claim
            // Patient Name is available in Claim
            // Patient Name in Claim matches with Member Name in Eligiblity , i.e. dependent claim


            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_COVERED_DEP_TEMP).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");

            //// patient ssn has a value and is not the same as participant ssn
            //updateSql.Append("and PatientSSN is not null ");
            //updateSql.Append("and not (dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            //updateSql.Append("and PatientSSN!=PayorId  ");

            updateSql.Append("and dbo.DecryptValue(PatientFirstName)!='' ");
            updateSql.Append("and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility e ");
                            updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and e.FilterType='Eligibility' ");
                            updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
                            updateSql.Append("and e.SubscriberSSN=Claim.PayorId ");
                            updateSql.Append("and (dbo.DecryptValue(e.MemberSSN) = '' or e.MemberSSN is null) ");
                            updateSql.Append("and e.MemberFirstName=Claim.PatientFirstName and e.MemberLastName=Claim.PatientLastName ");
                            updateSql.Append("and not (e.SubscriberFirstName=Claim.PatientFirstName and e.SubscriberLastName=Claim.PatientLastName) "); //this is needed to make sure that it is not an employee claim since in some employee claims , the employee name and patient name do not exactly match because of middle initial in employee first name but not in patient first name
                            updateSql.Append("and e.CoverageType!='0' ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNotCoveredDependantClaimsUsingSSN(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");

            // patient ssn has a value and is not the same as participant ssn
            updateSql.Append("and PatientSSN is not null ");
            //11 updateSql.Append("and not (dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and not ( dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ")");
            updateSql.Append("and PatientSSN!=PayorId  ");
            updateSql.Append("and not exists ( ");
                                updateSql.Append("select * from Eligibility e ");
                                updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and e.FilterType='Eligibility' ");
                                updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
                                updateSql.Append("and e.SubscriberSSN=Claim.PayorId ");
                                updateSql.Append("and e.MemberSSN=Claim.PatientSSN ");
                                updateSql.Append("and e.CoverageType!='0' ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

                
        public static SqlWithParameters GenUpdateProcessedSqlForNotCoveredDependantClaimsUsingName(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");

            //updateSql.Append("and (PatientSSN is null or  dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='' ) ");

            //PatientSSN is not available
            //11 updateSql.Append("and (PatientSSN is null or dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and (PatientSSN is null or dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ") ");
            updateSql.Append("and dbo.DecryptValue(PatientFirstName)!='' ");
            updateSql.Append("and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ");
            updateSql.Append("and not exists ( ");
                                updateSql.Append("select * from Eligibility e ");
                                updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and e.FilterType='Eligibility' ");
                                updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
                                updateSql.Append("and e.SubscriberSSN=Claim.PayorId ");
                                updateSql.Append("and ( ");
                                updateSql.Append("(e.MemberFirstName=Claim.PatientFirstName and e.MemberLastName=Claim.PatientLastName) ");
                                updateSql.Append("or (e.SubscriberFirstName=Claim.PatientFirstName and e.SubscriberLastName=Claim.PatientLastName) "); //this is needed to make sure that it is not an employee claim since in some employee claims , the employee name and patient name do not exactly match because of middle initial in employee first name but not in patient first name
                                updateSql.Append(") ");
                                updateSql.Append("and e.CoverageType!='0' ");
            updateSql.Append(") ");
            updateSql.Append("and not exists ( ");
                                updateSql.Append("select * from Eligibility e ");
                                updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and e.FilterType='Eligibility' ");
                                updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
                                updateSql.Append("and e.SubscriberSSN=Claim.PayorId ");
                                updateSql.Append("and (e.SubscriberFirstName=Claim.PatientFirstName and e.SubscriberLastName=Claim.PatientLastName) "); //this is needed to make sure that it is not an employee claim since in some employee claims , the employee name and patient name do not exactly match because of middle initial in employee first name but not in patient first name
                                updateSql.Append("and e.CoverageType='0' ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenResetProcessedSqlForCoveredDependantClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed ='").Append(GDI_Constants.CLAIM_PROCESSED_COVERED_DEP_TEMP).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNameMisMatchForCoveredEmployeeClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NAME_NOT_MATCHING).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and PatientSSN is not null ");
            //11 updateSql.Append("and not (dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
            updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ")");
            updateSql.Append("and PatientSSN=PayorId ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility e ");
                            updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and e.FilterType='Eligibility' ");
                            updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
                            updateSql.Append("and e.SubscriberSSN=Claim.PatientSSN ");
                            updateSql.Append("and (e.SubscriberFirstName!=Claim.PatientFirstName or e.SubscriberLastName!=Claim.PatientLastName) ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNameMisMatchForCoveredDependantClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NAME_NOT_MATCHING).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and PatientSSN is not null ");
            //11 updateSql.Append("and not (dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') "); 
            updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ")");
            updateSql.Append("and PatientSSN!=PayorId ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Eligibility e ");
                            updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and e.FilterType='Eligibility' ");
                            updateSql.Append("and e.EmployerCode in ( select distinct EmployerCode from Client where Client.TPAId= Claim.TPAId and Client.Carrierid=Claim.Carrierid and  Client.EIN = Claim.EIN ) ");
                            updateSql.Append("and e.SubscriberSSN=Claim.PayorId ");
                            updateSql.Append("and e.MemberSSN=Claim.PatientSSN ");
                            updateSql.Append("and (e.MemberFirstName!=Claim.PatientFirstName or e.MemberLastName!=Claim.PatientLastName) ");
                            updateSql.Append("and e.CoverageType!='0' ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        #endregion NonParticipant and Eligibility Filter


    

        public static SqlWithParameters GenUpdateProcessedSqlForUnmatchedPharmaReversalClaim(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Id in ( ");
                            sql.Append("select distinct id from claim a ");
                            sql.Append("where processed is null ");
                            sql.Append("and ReimbursementType ='R' ");
                            sql.Append("and ServiceType= 'P' ");
                            sql.Append("and not exists (select claimnumber from claim b where b.claimnumber = a.claimnumber and b.processed is null  and b.reimbursementType!='R') ");
            sql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenCancelSqlForHPPharmaClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_CANCELLED).Append("', ProcessedDate = getDate() ");
            sql.Append("from Claim a ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and a.CarrierId = '").Append(CARRIER_ID_HPHC).Append("' ");
            sql.Append("and a.ServiceType = 'P' ");
            sql.Append("and a.Processed is null ");
            sql.Append("and  ( ");
                    sql.Append("(a.ReimbursementType = 'N' ");
                    sql.Append("and exists (select 1 from claim b ");
                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                sql.Append("and CarrierId = '").Append(CARRIER_ID_HPHC).Append("' ");
                                sql.Append("and ServiceType = 'P' ");
                                sql.Append("and ReimbursementType = 'R' ");
                                sql.Append("and Processed is null ");
                                sql.Append("and b.ServiceRecordNum = a.ServiceRecordNum) ");
                                sql.Append(") ");

                    sql.Append("or ");

                    sql.Append("(a.ReimbursementType = 'R' ");
                    sql.Append("and exists (select 1 from claim b ");
                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                sql.Append("and CarrierId = '").Append(CARRIER_ID_HPHC).Append("' ");
                                sql.Append("and ServiceType = 'P' ");
                                sql.Append("and ReimbursementType = 'N' ");
                                sql.Append("and Processed is null ");
                                sql.Append("and b.ServiceRecordNum = a.ServiceRecordNum) ");
                                sql.Append(") ");

            sql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        //public new static string GetCountOfClaims(string tpaId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        //{
        //    StringBuilder sql = new StringBuilder();

        //    sql.Append("select ServiceType, CarrierId, COUNT(*) as Count from Claim ");
        //    sql.Append("where ").Append(GetDateClause(reportDate, dateColumnName));
        //    sql.Append("and Owner is null ");
        //    sql.Append("AND TPAId='").Append(tpaId).Append("' ");
        //    if (!String.IsNullOrEmpty(serviceType))
        //    {
        //        sql.Append("and ServiceType='").Append(serviceType).Append("' ");
        //    }
        //    sql.Append("Group By ServiceType, CarrierId ");

        //    return sql.ToString();
        //}



        //public new static string GetCountOfGeneratedClaims(string tpaId, DateTime reportDate, string dateColumnName = null)
        //{
        //    StringBuilder sql = new StringBuilder();

        //    sql.Append("select COUNT(*) as Count from Claim ");
        //    sql.Append("where ").Append(GetDateClause(reportDate, dateColumnName));
        //    sql.Append("and Processed in ('Y', 'NEG') ");
        //    sql.Append("and Owner = '").Append(ClaimConstants.CLAIM_OWNER_CXC).Append("' ");
        //    sql.Append("AND TPAId='").Append(tpaId).Append("' ");
        //    return sql.ToString();
        //}

        
        public static SqlWithParameters GenUpdateProcessedSqlForCXCInsertedNegativeClaim(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and processed ='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and ( isnull(copay,0)<0 or isnull(deductible,0)<0 or isnull(coins,0)<0 ) ");
            sql.Append("and Owner='CXC' ");
           


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForAggClaims(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("select ServiceRecordNum, TPAParticipantId, PayorId, PatientFirstName, PatientLastName, PatientSSN, isnull(EmployerName,EIN) as EmployerName, ");
            sql.Append("CrossoverDate, ClaimNumber, ClaimRecordNum, ServiceFrom, ServiceType, ReimbursementType, ");
            sql.Append("Deductible, Copay, Coins, NotCovered, OverBeyond, ");
            sql.Append("ISNULL(copay,0) + ISNULL(Deductible,0) + ISNULL(coins,0) as 'TotalPatientLiability', ");
            sql.Append("'Processed' = ");
                        sql.Append("case ");
                                    sql.Append("when Owner='CXC' then Processed + '*' ");
                                    sql.Append("else Processed ");
                        sql.Append("end, ");
            sql.Append("Id, ");
            sql.Append("'Provider' = ");
                            sql.Append("case ");
                                            sql.Append("when ProviderId Is null then isnull(ProviderFirstName,'') + ' ' + isnull(ProviderLastName,'') ");
                                            sql.Append("else ProviderId ");
                            sql.Append("end, ");
            sql.Append("AmtCharged, XOFileName, SourceFileDate, CarrierId, AdjClaimNumber, AdjustmentType, UserDefined5 ");
            sql.Append("from Claim where ServiceRecordNum in ( ");
                                                        sql.Append("select servicerecordnum from Claim  ");
                                                        sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                        sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                                                        sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
                                                        sql.Append("and Owner ='CXC') ");
                                                        
                                                        
            sql.Append("order by ClaimNumber, ClaimRecordNum, Id ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }
                 

        public static SqlWithParameters GenInsertClaimsToArchiveSql(string tpaId, string carrierId, string serviceType, DateTime? forCrossoverDate, DateTime? baselineCrossoverDate, int weeksToGoBackInHistory, IList<String> processedFlags)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append("Insert Into ClaimArchive ");
                sql.Append("Select GetDate(), * from Claim ");
                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                if (!String.IsNullOrEmpty(carrierId))
                {
                    sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                }
                if (!String.IsNullOrEmpty(serviceType))
                {
                    sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                }
                if (forCrossoverDate != null)
                {
                    sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
                }
                else
                {
                    sql.Append("and CrossoverDate >= @").Append(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE).Append(" ");
                    if (weeksToGoBackInHistory > 0)
                    {
                        sql.Append("and CrossoverDate >= DATEADD(WEEK, -@").Append(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
                    }
                }
                sql.Append("and Processed").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_FLAG));
                sql.Append("ORDER BY Id ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (forCrossoverDate != null)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, forCrossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            }
            else
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE, baselineCrossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
                if (weeksToGoBackInHistory > 0)
                {
                    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY, weeksToGoBackInHistory, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
                }
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG, processedFlags, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenDeleteArchivedClaims(string tpaId, string carrierId, string serviceType, DateTime? forCrossoverDate, DateTime? baselineCrossoverDate, int weeksToGoBackInHistory, IList<String> processedFlags)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("delete from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
                
            if (forCrossoverDate != null)
            {
                sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
            }
            else
            {
                sql.Append("and CrossoverDate >= @").Append(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE).Append(" ");
                if (weeksToGoBackInHistory > 0)
                {
                    sql.Append("and CrossoverDate >= DATEADD(WEEK, -@").Append(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
                }
            }
            sql.Append("and Processed").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_FLAG));


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (forCrossoverDate != null)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, forCrossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            }
            else
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE, baselineCrossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
                if (weeksToGoBackInHistory > 0)
                {
                    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY, weeksToGoBackInHistory, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
                }
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG, processedFlags, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateClaimsForPayee(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim ");
            updateSql.Append("set Payee= (select Payee from client ");
                                            updateSql.Append("where client.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                            updateSql.Append("and client.EIN = Claim.EIN ");
                                            updateSql.Append("and client.StartDate <= Claim.ServiceFrom ");
                                            updateSql.Append("and client.RunoutDate >= Claim.ServiceFrom ");
                                            updateSql.Append("and ISNULL(Payee,'')!='' ) ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ServiceType !='P' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(PayTheProvider,'') ='1' "); //Note: this check is added since we now reset provider address for additional providers for Tufts LRGH to make it pay the participant, and therefore for these claims Payee field in Claim table should not be set
            updateSql.Append("and exists ( ");
                        updateSql.Append("select Payee from client ");
                        updateSql.Append("where client.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and client.EIN=Claim.EIN ");
                        updateSql.Append("and client.StartDate <= Claim.ServiceFrom and client.RunoutDate>=Claim.ServiceFrom  ");
                        updateSql.Append("and ISNULL(Payee,'')!='' ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenFlagNewClaimsWithUnprocessedReversalsOrAdjustments(string tpaId, string carrierId, string serviceType = null)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim ");
            updateSql.Append("set Processed='").Append(GDI_Constants.CLAIM_PROCESSED_REQUIRES_MANUAL_AGGREGATION).Append("' ");
            updateSql.Append("from Claim a ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ReimbursementType='N' ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Claim b ");
                            updateSql.Append("where b.ServiceRecordNum = a.ServiceRecordNum ");
                            if (!String.IsNullOrEmpty(serviceType))
                            {
                                updateSql.Append("and b.ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                            }
                            updateSql.Append("and b.ReimbursementType in ('R', 'A' ) ");
                            updateSql.Append("and b.ProcessedDate is null ");
                            updateSql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenFlagReversalAndAdjustmentClaims(string tpaId, string carrierId, string serviceType = null, string fileNamePattern = null)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim ");
            updateSql.Append("set Processed='").Append(GDI_Constants.CLAIM_PROCESSED_REQUIRES_MANUAL_AGGREGATION).Append("' ");
            updateSql.Append("from Claim a ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ReimbursementType in ('R', 'A') ");
            if (!String.IsNullOrEmpty(fileNamePattern))
            {
                updateSql.Append("and XOFileName like '").Append(fileNamePattern).Append("%' ");
            }
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }

        public static SqlWithParameters RevertBackToOriginalOverAndBeyondAmtForReversalClaims(string tpaId, string carrierId, string serviceType, int amtToRevertBack)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim ");
            updateSql.Append("set OverBeyond = OverBeyond - @").Append(ClaimConstants.SQL_PARAMETER_AMOUNT).Append(" ");
            updateSql.Append("from Claim a ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and Processed='").Append(GDI_Constants.CLAIM_PROCESSED_REQUIRES_MANUAL_AGGREGATION).Append("' ");
            updateSql.Append("and ProcessedDate is null ");
            updateSql.Append("and ReimbursementType = 'R' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_AMOUNT, amtToRevertBack, CXCDataAccess.Constants.DBTYPE_SMALL_MONEY));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            
            return sqlWithParameters;
        }


        //public static string GenSelectSqlForLH1Claims(string tpaId, string carrierId = null, string serviceType = null)
        //{
        //    StringBuilder selectSQL = new StringBuilder();

        //    selectSQL.Append("select Id, CarrierId, EIN, ServiceType, ReimbursementType, ");
        //    selectSQL.Append("TPAParticipantId, PayorId, EmployeeFirstName, EmployeeLastName, ");
        //    selectSQL.Append("PatientLastName, PatientFirstName, PatientMiddleName, PatientSSN, PatientId, DependencyCode, ");
        //    selectSQL.Append("ClaimNumber, ClaimRecordNum, Processed, ProcessedDate, XOFileName, SourceFileDate, ");
        //    selectSQL.Append("CONVERT(varchar(10), ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), ServiceTo, 126) AS ServiceTo,  ");
        //    selectSQL.Append("CONVERT(varchar(10), CrossOverDate, 126) as CrossOverDate, CONVERT(varchar(10), ReimbursementDate, 126) as ReimbursementDate,");
        //    selectSQL.Append("isnull(Copay,0) as Copay, isnull(Deductible,0) as Deductible , isnull(CoIns,0) as CoIns, ");
        //    selectSQL.Append("ProviderName, ProviderFirstName, ProviderLastName, ProviderAddress1, ProviderAddress2, ProviderCity, ProviderState, ProviderZip, ");
        //    selectSQL.Append("PayTheProvider ");

        //    selectSQL.Append("from Claim ");

        //    selectSQL.Append("WHERE TPAId='").Append(tpaId).Append("' ");
        //    if (!String.IsNullOrEmpty(carrierId))
        //    {
        //        selectSQL.Append("AND CarrierId='").Append(carrierId).Append("' ");
        //    }
        //    if (!String.IsNullOrEmpty(serviceType))
        //    {
        //        selectSQL.Append("AND ServiceType ='").Append(serviceType).Append("' ");
        //    }

        //    selectSQL.Append("AND Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
        //    selectSQL.Append("AND ClaimReceiptType = 'NOT DENIED' ");

        //    selectSQL.Append("ORDER BY ");
        //    selectSQL.Append("claimnumber, ClaimRecordNum ");




        //    return selectSQL.ToString();
        //}


        public static SqlWithParameters GenUpdatePayTheProviderForLH1Claims(string tpaId, string carrierId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE claim set PayTheProvider ='1' ");
            updateSql.Append("where Id in ");
            updateSql.Append("( ");
                    updateSql.Append("select distinct id from Claim ");
                    updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                    updateSql.Append("and ( ");
                            updateSql.Append("ServiceType = '").Append(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH).Append("' ");
                            updateSql.Append("or ServiceType = '").Append(ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL).Append("' ");
                    updateSql.Append(") ");
                    updateSql.Append("and Processed is null ");
                    updateSql.Append("and ProviderAddress1 is not null ");
                    updateSql.Append("and (ProviderName is not null or ProviderFirstName is not null or ProviderLastName is not null) ");
                    updateSql.Append("and exists ( ");
                                    updateSql.Append("select * from Client ");
                                    updateSql.Append("where (client.EIN=Claim.EIN or client.EIN=Claim.GroupId) ");
                                    updateSql.Append("and (client.StartDate <= Claim.ServiceFrom and client.RunoutDate>=Claim.ServiceFrom) ");
                                    updateSql.Append("and PayTheProvider='1' ");
                    updateSql.Append(") ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GetSelectSqlForControlData(string tpaId, string carrierId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select * from Control  ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            sql.Append("order by Id ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedForLH1ClaimsForEmployeeAndAllDependantsForRegeneration(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set  processed='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("', processedDate=null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed='").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("' ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select 1 ");
                            updateSql.Append("from Eligibility e ");
                            updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and e.FilterType='ClaimsRegeneration' ");
                            updateSql.Append("and isnull(e.PlanId,'') = '' ");
                            updateSql.Append("and e.CarrierId=claim.CarrierId ");
                            updateSql.Append("and (e.Channel is null or e.Channel=claim.ServiceType) ");
                            updateSql.Append("and e.EIN=claim.EIN ");
                            updateSql.Append("and e.CoverageType='").Append(GDI_Constants.FILTER_INDICATOR_FOR_COVERAGETYPE_EMPLOYEE_AND_ALL_DEPENDANTS).Append("' ");
                            updateSql.Append("and e.SubscriberSSN=claim.PayorId ");
                            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedForLH1ClaimsForEmployeeOnlyForRegeneration(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set  processed='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("', processedDate=null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed='").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("' ");
            updateSql.Append("and ( ");
                        updateSql.Append("( ");
                        updateSql.Append("PatientSSN is not null ");
                        updateSql.Append("and not ( dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ") ");
                        updateSql.Append("and PatientSSN=PayorId  ");
                        updateSql.Append("and exists ( ");
                                        updateSql.Append("select 1 ");
                                        updateSql.Append("from Eligibility e ");
                                        updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and e.FilterType='ClaimsRegeneration' ");
                                        updateSql.Append("and isnull(e.PlanId,'') = '' ");
                                        updateSql.Append("and e.CarrierId=claim.CarrierId ");
                                        updateSql.Append("and (e.Channel is null or e.Channel=claim.ServiceType) ");
                                        updateSql.Append("and e.EIN=claim.EIN ");
                                        updateSql.Append("and e.CoverageType='").Append(GDI_Constants.FILTER_INDICATOR_FOR_COVERAGETYPE_EMPLOYEE_ONLY).Append("' ");
                                        updateSql.Append("and e.SubscriberSSN=claim.PatientSSN ");
                                        updateSql.Append("and isnull(e.MemberSSN,'')='' ");
                                        updateSql.Append(") ");
                        updateSql.Append(") ");
                        updateSql.Append("or ");
                        updateSql.Append("( ");
                            updateSql.Append("( dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ") ");
                            updateSql.Append("and exists ( ");
                                        updateSql.Append("select 1 ");
                                        updateSql.Append("from Eligibility e ");
                                        updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and e.FilterType='ClaimsRegeneration' ");
                                        updateSql.Append("and isnull(e.PlanId,'') = '' ");
                                        updateSql.Append("and e.CarrierId=claim.CarrierId ");
                                        updateSql.Append("and (e.Channel is null or e.Channel=claim.ServiceType) ");
                                        updateSql.Append("and e.EIN=claim.EIN ");
                                        updateSql.Append("and e.FilterType='ClaimsRegeneration' ");
                                        updateSql.Append("and e.CoverageType='").Append(GDI_Constants.FILTER_INDICATOR_FOR_COVERAGETYPE_EMPLOYEE_ONLY).Append("' ");
                                        updateSql.Append("and e.SubscriberSSN=claim.PayorId ");
                                        updateSql.Append("and e.SubscriberFirstName=claim.PatientFirstName ");
                                        updateSql.Append("and e.SubscriberLastName=claim.PatientLastName ");
                                        updateSql.Append("and isnull(e.MemberSSN,'')='' ");
                                        updateSql.Append(") ");
                        updateSql.Append(") ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedForLH1ClaimsForListedDependantsOnlyForRegeneration(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set Processed ='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' , ProcessedDate=null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed='").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("' ");
            updateSql.Append("and ( ");
                        updateSql.Append("( ");
                        updateSql.Append("PatientSSN is not null ");
                        updateSql.Append("and not (  dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ") ");
                        updateSql.Append("and PatientSSN!=PayorId  ");
                        updateSql.Append("and exists ( ");
                                        updateSql.Append("select 1 ");
                                        updateSql.Append("from Eligibility e ");
                                        updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and e.FilterType='ClaimsRegeneration' ");
                                        updateSql.Append("and isnull(e.PlanId,'') = '' ");
                                        updateSql.Append("and e.CarrierId=claim.CarrierId ");
                                        updateSql.Append("and (e.Channel is null or e.Channel=claim.ServiceType) ");
                                        updateSql.Append("and e.EIN=claim.EIN ");
                                        updateSql.Append("and e.CoverageType='").Append(GDI_Constants.FILTER_INDICATOR_FOR_COVERAGETYPE_LISTED_DEPENDANT_ONLY).Append("' ");
                                        updateSql.Append("and e.SubscriberSSN=claim.PayorId ");
                                        updateSql.Append("and e.MemberSSN=claim.PatientSSN ");
                                        updateSql.Append(") ");
                        updateSql.Append(") ");
                        updateSql.Append("or ");
                        updateSql.Append("( ");
                            updateSql.Append("( dbo.DecryptValue(PatientSSN) in " + GetInClauseForInvalidSSNs() + ") ");
                            updateSql.Append("and exists ( ");
                                            updateSql.Append("select 1 ");
                                            updateSql.Append("from Eligibility e ");
                                            updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                            updateSql.Append("and e.FilterType='ClaimsRegeneration' ");
                                            updateSql.Append("and isnull(e.PlanId,'') = '' ");
                                            updateSql.Append("and e.CarrierId=claim.CarrierId ");
                                            updateSql.Append("and (e.Channel is null or e.Channel=claim.ServiceType) ");
                                            updateSql.Append("and e.EIN=claim.EIN ");
                                            updateSql.Append("and e.CoverageType='").Append(GDI_Constants.FILTER_INDICATOR_FOR_COVERAGETYPE_LISTED_DEPENDANT_ONLY).Append("' ");
                                            updateSql.Append("and e.SubscriberSSN=claim.PayorId ");
                                            updateSql.Append("and isnull(e.MemberSSN,'')!='' ");
                                            updateSql.Append("and e.SubscriberSSN!=e.MemberSSN ");
                                            updateSql.Append("and e.MemberFirstName=claim.PatientFirstName ");
                                            updateSql.Append("and e.MemberLastName=claim.PatientLastName ");
                                            updateSql.Append(") ");
                         updateSql.Append(") ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedForLH1ClaimsForCXCIDsForRegeneration(string tpaId)
        { 
            //Note: CXC IDs are persisted in PlanId column in Eligibility table
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set  processed='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("', processedDate=null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed='").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("' ");
            updateSql.Append("and Id in (");
                        updateSql.Append("select PlanId ");
                        updateSql.Append("from Eligibility e ");
                        updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and e.FilterType='ClaimsRegeneration' ");
                        updateSql.Append("and isnull(e.PlanId,'') != '' ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlToStoreOriginalAmountsInMedicalClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set OrgCopay = Copay, OrgDeductible=Deductible, OrgCoins=Coins, ");
            updateSql.Append("ExpenseBucketCoverage=( ");
                                    updateSql.Append("select ");
                                    updateSql.Append("case ");
                                    updateSql.Append("when MedCopay='Y' then 1 ");
                                    updateSql.Append("else  0 ");
                                    updateSql.Append("end  | ");
                                    updateSql.Append("case ");
                                    updateSql.Append("when MedDeductible='Y' then 10 ");
                                    updateSql.Append("else  0 ");
                                    updateSql.Append("end  | ");
                                    updateSql.Append("case ");
                                    updateSql.Append("when MedCoins='Y' then 100 ");
                                    updateSql.Append("else  0 ");
                                    updateSql.Append("end ");
                                    updateSql.Append("from Client cl ");
                                    updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    updateSql.Append("and cl.CarrierId=Claim.CarrierId ");
                                    updateSql.Append("and cl.EIN=Claim.EIN ");
                                    updateSql.Append("and Claim.ServiceFrom>=cl.StartDate and Claim.ServiceFrom<=cl.RunoutDate ");
                                    updateSql.Append(") ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Servicetype in ('H', 'MC') ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and (isnull(OrgCopay,0)=0 and  isnull(OrgDeductible,0)=0 and isnull(OrgCoins,0)=0 )  "); //this check is to ensure that orginal amounts do not get overwritten inadvertently during re-processing
            updateSql.Append("and exists ( ");
                        updateSql.Append("select 1 from Client cl ");
                        updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and cl.CarrierId=Claim.CarrierId ");            
                        updateSql.Append("and cl.EIN= Claim.EIN ");
                        updateSql.Append("and (Claim.ServiceFrom >= cl.StartDate and Claim.ServiceFrom <= cl.RunoutDate) ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlToStoreOriginalAmountsInPharmaClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set OrgCopay = Copay, OrgDeductible=Deductible, OrgCoins=Coins, ");
            updateSql.Append("ExpenseBucketCoverage=( ");
                                    updateSql.Append("select ");
                                    updateSql.Append("case ");
                                    updateSql.Append("when PharmaCopay='Y' then 1 ");
                                    updateSql.Append("else  0 ");
                                    updateSql.Append("end  | ");
                                    updateSql.Append("case ");
                                    updateSql.Append("when PharmaDeductible='Y' then 10 ");
                                    updateSql.Append("else  0 ");
                                    updateSql.Append("end  | ");
                                    updateSql.Append("case ");
                                    updateSql.Append("when PharmaCoins='Y' then 100 ");
                                    updateSql.Append("else  0 ");
                                    updateSql.Append("end ");
                                    updateSql.Append("from Client cl ");
                                    updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    updateSql.Append("and cl.CarrierId=Claim.CarrierId ");
                                    updateSql.Append("and cl.EIN=Claim.EIN ");
                                    updateSql.Append("and Claim.ServiceFrom>=cl.StartDate and Claim.ServiceFrom<=cl.RunoutDate ");
                                    updateSql.Append(") ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Servicetype ='P' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and (isnull(OrgCopay,0)=0 and  isnull(OrgDeductible,0)=0 and isnull(OrgCoins,0)=0 )  "); //this check is to ensure that orginal amounts do not get overwritten inadvertently during re-processing
            updateSql.Append("and exists ( ");
                        updateSql.Append("select 1 from Client cl ");
                        updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and cl.CarrierId=Claim.CarrierId ");            
                        updateSql.Append("and cl.EIN= Claim.EIN ");
                        updateSql.Append("and (Claim.ServiceFrom >= cl.StartDate and Claim.ServiceFrom <= cl.RunoutDate) ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlToResetMedicalCopay(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Copay=0 ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(Copay,0)!=0 ");
            updateSql.Append("and ServiceType in ('H', 'MC') ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select 1 from Client cl ");
                            updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and cl.CarrierId= Claim.CarrierId ");
                            updateSql.Append("and cl.EIN= Claim.EIN ");
                            updateSql.Append("and (cl.StartDate <= Claim.ServiceFrom and cl.RunoutDate >= Claim.ServiceFrom) ");
                            updateSql.Append("and isnull(MedCopay,'N')='N' ");
             updateSql.Append(" )");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;


        }


        public static SqlWithParameters GenUpdateSqlToResetMedicalDeductible(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Deductible=0 ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(Deductible,0)!=0 ");
            updateSql.Append("and ServiceType in ('H', 'MC') ");
            updateSql.Append("and exists ( ");
                        updateSql.Append("select 1 from Client cl ");
                        updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and cl.CarrierId= Claim.CarrierId ");     
                        updateSql.Append("and cl.EIN= Claim.EIN ");
                        updateSql.Append("and (cl.StartDate <= Claim.ServiceFrom and cl.RunoutDate >= Claim.ServiceFrom) ");
                        updateSql.Append("and isnull(MedDeductible,'N')='N' ");
            updateSql.Append(" )");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateSqlToResetMedicalCoins(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Coins=0 ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(Coins,0)!=0 ");
            updateSql.Append("and ServiceType in ('H', 'MC') ");
            updateSql.Append("and exists ( ");
                        updateSql.Append("select 1 from Client cl ");
                        updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and cl.CarrierId= Claim.CarrierId ");
                        updateSql.Append("and cl.EIN= Claim.EIN ");
                        updateSql.Append("and (cl.StartDate <= Claim.ServiceFrom and cl.RunoutDate >= Claim.ServiceFrom) ");
                        updateSql.Append("and isnull(MedCoins,'N')='N' ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateSqlToResetPharmaCopay(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Copay=0 ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(Copay,0)!=0 ");
            updateSql.Append("and Claim.ServiceType='P' ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select 1 from Client cl ");
                            updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and cl.CarrierId= Claim.CarrierId ");
                            updateSql.Append("and cl.EIN= Claim.EIN ");
                            updateSql.Append("and (cl.StartDate <= Claim.ServiceFrom and cl.RunoutDate >= Claim.ServiceFrom) ");
                            updateSql.Append("and isnull(PharmaCopay,'N')='N' ");
            updateSql.Append(" )");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;


        }


        public static SqlWithParameters GenUpdateSqlToResetPharmaDeductible(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Deductible=0 ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(Deductible,0)!=0 ");
            updateSql.Append("and Claim.ServiceType='P' ");
            updateSql.Append("and exists ( ");
                        updateSql.Append("select 1 from Client cl ");
                        updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and cl.CarrierId= Claim.CarrierId ");     
                        updateSql.Append("and cl.EIN= Claim.EIN ");
                        updateSql.Append("and (cl.StartDate <= Claim.ServiceFrom and cl.RunoutDate >= Claim.ServiceFrom) ");
                        updateSql.Append("and isnull(PharmaDeductible,'N')='N' ");
            updateSql.Append(" )");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;


        }


        public static SqlWithParameters GenUpdateSqlToResetPharmaCoins(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Coins=0 ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(Coins,0)!=0 ");
            updateSql.Append("and ServiceType='P' ");
            updateSql.Append("and exists ( ");
                        updateSql.Append("select 1 from Client cl ");
                        updateSql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and cl.CarrierId= Claim.CarrierId ");
                        updateSql.Append("and cl.EIN= Claim.EIN ");
                        updateSql.Append("and (cl.StartDate <= Claim.ServiceFrom and cl.RunoutDate >= Claim.ServiceFrom) ");
                        updateSql.Append("and isnull(PharmaCoins,'N')='N' ");
            updateSql.Append(" )");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;


        }


        public static SqlWithParameters GenSelectSqlForTuftsLRGHLH1Claims(string tpaId, string carrierId = null, string serviceType = null, string ein = null, string program = null)
        {
            StringBuilder selectSQL = new StringBuilder();

            selectSQL.Append("select c.Id, c.CarrierId, c.EIN, c.ServiceType, c.ReimbursementType, ");
            selectSQL.Append("c.TPAParticipantId, c.PayorId, c.EmployeeFirstName, c.EmployeeLastName, ");
            selectSQL.Append("c.PatientLastName, c.PatientFirstName, c.PatientMiddleName, c.PatientSSN, c.PatientId, c.DependencyCode, ");
            selectSQL.Append("case when isnull(c.HasDummyClaimLineNumber,'0')='1' then c.ClaimNumber else (c.ClaimNumber + c.ClaimRecordNum) end as ClaimNumber, ");
            selectSQL.Append("c.Processed, c.ProcessedDate, c.XOFileName, c.SourceFileDate, ");
            selectSQL.Append("CONVERT(varchar(10), c.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), c.ServiceTo, 126) AS ServiceTo,  ");
            selectSQL.Append("CONVERT(varchar(10), c.CrossOverDate, 126) as CrossOverDate, CONVERT(varchar(10), c.ReimbursementDate, 126) as ReimbursementDate,");
            selectSQL.Append("isnull(c.Copay,0) as Copay, isnull(c.Deductible,0) as Deductible , isnull(c.CoIns,0) as CoIns,  isnull(c.TotalPatientLiability,0) as TotalPatientLiability, ");
            selectSQL.Append("c.Provider ,c.ProviderName, c.ProviderFirstName, c.ProviderLastName, c.ProviderAddress1, c.ProviderAddress2, c.ProviderCity, c.ProviderState, c.ProviderZip, ");
            selectSQL.Append("c.RenderingProviderFirstName, c.RenderingProviderLastName, c.PayTheProvider, c.Payee, c.SourceClaimNumber, c.PlanId, c.ProviderNum ,c.ProviderId , c.UserDefined2,c.Program, c.typeofservice ");
            selectSQL.Append("from Claim c ");
            selectSQL.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                selectSQL.Append("and c.CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                selectSQL.Append("and c.ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                selectSQL.Append("and c.EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            selectSQL.Append("AND c.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            selectSQL.Append("AND c.ClaimReceiptType = 'NOT DENIED' ");
            if (!String.IsNullOrEmpty(program))
            {
                selectSQL.Append("and c.Program").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PROGRAM));
            } 
            selectSQL.Append("ORDER BY c.claimnumber, c.ClaimRecordNum ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSQL.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(program))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PROGRAM, program, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GetProviderData(string payeeTin)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select * from Provider ");
            sql.Append("where TaxId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TAX_ID));
            sql.Append("AND Status	= 'VALIDATED' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TAX_ID, payeeTin, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        
        public static new SqlWithParameters GenSelectClaimsSqlForPayment(string tpaId, int paymentId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select dbo.DecryptValue(c.EmployeeFirstName) EmployeeFirstName, dbo.DecryptValue(c.EmployeeLastName) EmployeeLastName, ");
            sql.Append("dbo.DecryptValue(c.PatientFirstName) PatientFirstName, dbo.DecryptValue(c.PatientLastName) PatientLastName, ");
            sql.Append("c.UserDefined2, c.ServiceFrom, ");
            sql.Append("isnull(c.Deductible, 0) + isnull(c.Coins, 0) as SubmittedAmt, ");
            sql.Append("a.DiscountAmt, a.PatientResponsibilityAmt, a.DeniedAmt, c.TPAApprovedAmt, ");
            sql.Append("c.ProviderAddress1, c.ProviderAddress2, c.ProviderCity, c.ProviderState, c.ProviderZip,c.ProviderNum,c.ProviderName ");
            sql.Append("from Claim c ");
            sql.Append("inner join InvoiceLine il on il.InvoiceLineId = c.InvoiceLineId ");
            sql.Append("left join ( select XOClaimId, sum(DiscountAmt) DiscountAmt, sum(PatientResponsibilityAmt) PatientResponsibilityAmt, ");
                        sql.Append("sum(DeniedAmt) DeniedAmt ");
                        sql.Append("from Approval ");
                        sql.Append("where Status = '").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append("' ");
                        sql.Append("group by XOClaimId ");
                        sql.Append(") a on a.XOClaimId = c.Id ");
            sql.Append("left join Provider bp on (bp.ProviderId = c.BillingProviderId  and bp.IsActive = '1') ");
            sql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and c.P2PStatus = '").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append("' ");
            sql.Append("and c.InvoiceLineId in ( select distinct InvoiceLineId ");
                                        sql.Append("from InvoiceLine ");
                                        sql.Append("where InvoiceId in (select distinct  InvoiceId ");
                                                            sql.Append("from Payment ");
                                                            sql.Append("where PaymentId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PAYMENT_ID));
                                                            sql.Append(") ");
                                    sql.Append(") ");
            sql.Append("order by c.ProviderNum");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PAYMENT_ID, paymentId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }

                 
        #region ResetNonParticipant  Claims

        public static SqlWithParameters GenResetClaimSqlForNonParticipantListedDependentUsingSSN(string tpaId)
        {

           StringBuilder updateSql = new StringBuilder();
               updateSql.Append("update Claim set Processed = null, ProcessedDate=null ");
               updateSql.Append("where Id in ( ");
		                       updateSql.Append("select Id from claim  ");
                               updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                               updateSql.Append("and Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("'  ");
		                       updateSql.Append("and patientssn is not null ");
		                       updateSql.Append("and not dbo.decryptvalue(patientssn) in " + GetInClauseForInvalidSSNs() );
		                       updateSql.Append("and patientssn != payorid ");
		                       updateSql.Append("and exists  ");
		                                       updateSql.Append("(Select * from eligibility r ");
		                                       updateSql.Append("where r.filtertype = 'Reset' ");
                                               updateSql.Append("and r.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
		                                       updateSql.Append("and r.EIN=Claim.EIN ");		  
		                                       updateSql.Append("and claim.payorid = r.subscriberssn ");
		                                       updateSql.Append("and claim.patientssn = r.memberssn ");
		                       updateSql.Append("and r.coveragetype = 1 ) ");
                               updateSql.Append("and not exists  ");
                                                               updateSql.Append("(Select * from eligibility r ");
                                                               updateSql.Append("where r.filtertype = 'Reset' ");
                                                               updateSql.Append("and r.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                               updateSql.Append("and r.EIN=Claim.EIN ");
                                                               updateSql.Append("and claim.payorid = r.subscriberssn ");
                                                               updateSql.Append("and r.coveragetype = 0 ) ");
                               updateSql.Append(" )");

               SqlWithParameters sqlWithParameters = new SqlWithParameters();
               sqlWithParameters.Sql = updateSql.ToString();
               sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
               return sqlWithParameters;

        }
        

        public static SqlWithParameters GenResetClaimSqlForNonParticipantListedDependentUsingName(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
             
            updateSql.Append("update Claim set Processed =null, ProcessedDate=null ");
            updateSql.Append("where Id in ( ");
                            updateSql.Append("select Id from claim  ");
                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("'  ");
                            updateSql.Append("and (patientssn is  null or  dbo.decryptvalue(patientssn) in " + GetInClauseForInvalidSSNs() + ") " );
                            updateSql.Append("and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName)  ");
                            updateSql.Append("and exists ");
                                        updateSql.Append("(Select * from eligibility r ");
                                        updateSql.Append("where r.filtertype = 'Reset' ");
                                        updateSql.Append("and r.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and r.EIN = claim.EIN	 ");		
                                        updateSql.Append("and claim.payorid = r.subscriberssn ");
                                        updateSql.Append("and (r.MemberFirstName = Claim.PatientFirstName and r.MemberLastName = Claim.PatientLastName )");
                                        updateSql.Append("and r.coveragetype = 1) ");
                            updateSql.Append("and not exists  ");
                                        updateSql.Append("(Select * from eligibility r ");
                                        updateSql.Append("where r.filtertype = 'Reset' ");
                                        updateSql.Append("and r.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and r.EIN=Claim.EIN ");
                                        updateSql.Append("and claim.payorid = r.subscriberssn ");
                                        updateSql.Append("and r.coveragetype = 0 ) ");
                            updateSql.Append(" )");



                SqlWithParameters sqlWithParameters = new SqlWithParameters();
                sqlWithParameters.Sql = updateSql.ToString();
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
                return sqlWithParameters;

        }


        public static SqlWithParameters GenResetClaimSqlForNonParticipantListedDependentWithoutSSNinFilterUsingName(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();

            updateSql.Append(" update Claim set Processed =null, ProcessedDate=null ");
            updateSql.Append("where Id in( ");
		                    updateSql.Append("select Id from claim  ");
                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and Processed =  '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("'  ");
		                    updateSql.Append("and dbo.DecryptValue(PatientFirstName)!='' ");
                            updateSql.Append("and not (EmployeeFirstName = PatientFirstName and EmployeeLastName = PatientLastName) ");
		                    updateSql.Append("and exists  ");
		                                updateSql.Append("(Select * from eligibility r ");
		                                updateSql.Append("where r.filtertype = 'Reset' ");
                                        updateSql.Append("and r.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
		                                updateSql.Append("and r.EIN=Claim.EIN ");		 	  
		                                updateSql.Append("and claim.payorid = r.subscriberssn ");
		                                updateSql.Append("and (dbo.DecryptValue(r.MemberSSN) = '' or r.MemberSSN is null) ");
		                                updateSql.Append("and (r.MemberFirstName = Claim.PatientFirstName and r.MemberLastName = Claim.PatientLastName )");
                                        updateSql.Append("and not (r.SubscriberFirstName = Claim.PatientFirstName and r.SubscriberLastName = Claim.PatientLastName) ");
		                                updateSql.Append("and r.coveragetype = 1 ) ");
                            updateSql.Append("and not exists  ");
                                        updateSql.Append("(Select * from eligibility r ");
                                        updateSql.Append(" where r.filtertype = 'Reset' ");
                                        updateSql.Append("and r.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and r.EIN=Claim.EIN ");
                                        updateSql.Append("and claim.payorid = r.subscriberssn ");
                                        updateSql.Append("and r.coveragetype = 0 ) ");
            updateSql.Append(" )");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenResetClaimSqlForNonParticipantEmployeeUsingSSN(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();

                 updateSql.Append("update Claim set Processed =null, ProcessedDate=null ");
                 updateSql.Append("where Id in ( ");
		         updateSql.Append("select Id from claim ");
                 updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                 updateSql.Append("and Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("'  ");
		         updateSql.Append("and patientssn is not null ");
		         updateSql.Append("and not dbo.decryptvalue(patientssn) in " + GetInClauseForInvalidSSNs());
		         updateSql.Append("and patientssn = payorid ");
		         updateSql.Append("and exists ");
		                         updateSql.Append("(Select * from eligibility r ");
		                         updateSql.Append("where r.filtertype = 'Reset' ");
                                 updateSql.Append("and r.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
		                         updateSql.Append("and r.EIN = claim.EIN ");
		                         updateSql.Append("and claim.payorid = r.subscriberssn  ");
                                 updateSql.Append("and r.coveragetype in ( 0,1) ) ) ");



                 SqlWithParameters sqlWithParameters = new SqlWithParameters();
                 sqlWithParameters.Sql = updateSql.ToString();
                 sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
                 return sqlWithParameters;

        }
        

        public static SqlWithParameters GenResetClaimSqlForNonParticipantEmployeeUsingSubscriberName(string tpaId)
        {
            // this query covers the scenario for employee claims in which employeefirstname contains  a middle initial and doesnt match with patientname

            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set Processed =null, ProcessedDate=null ");
            updateSql.Append("where Id in ( ");
                            updateSql.Append("select Id from claim ");
                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and Processed = '").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append("'  ");
                            updateSql.Append("and (patientssn is  null or  dbo.decryptvalue(patientssn) in  " + GetInClauseForInvalidSSNs() + ") ");
                            updateSql.Append("and exists  ");
                                        updateSql.Append("(Select * from eligibility r ");
                                        updateSql.Append("where r.filtertype = 'Reset' ");
                                        updateSql.Append("and r.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and r.EIN = claim.EIN ");           
                                        updateSql.Append("and claim.payorid = r.subscriberssn ");
                                        updateSql.Append("and (claim.PatientFirstName = r.subscriberFirstName and claim.PatientLastName = r.subscriberLastName) ");
                                        updateSql.Append("and  r.coveragetype in ( 0,1) )) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

        #endregion ResetNonParticipant  Claims

        
        public static SqlWithParameters GenUpdateSqlToCancelAdjClaims(string tpaId, string carrierId, string ein)
        {
            //Cancel Tufts LRGH Claims
            StringBuilder sql = new StringBuilder();

            sql.Append("UPDATE Claim  SET Processed='").Append(ClaimConstants.CLAIM_PROCESSED_CANCELLED).Append("', ProcessedDate=getDate() ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            sql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            sql.Append("AND Processed IS NULL ");
            sql.Append("AND ReimbursementType='").Append(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT).Append("' ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GenUpdatePayorIdForClaimsUsingEligibilityFilter(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim ");
            updateSql.Append("set Payorid = e.SubscriberSSN ");
            updateSql.Append("from Claim  ");
            updateSql.Append("inner join Eligibility e ");
                    updateSql.Append("on e.TPAId = Claim.TPAId ");
                    updateSql.Append("and ( ");
                            updateSql.Append("e.FilterType='Eligibility' and e.EmployerCode = (select distinct EmployerCode from Client ");
                            updateSql.Append("where Client.TPAId= Claim.TPAId ");
                            updateSql.Append("and Client.Carrierid=Claim.CarrierId ");
                            updateSql.Append("and Client.EIN = Claim.EIN )");
                            updateSql.Append(") ");
                    updateSql.Append("and ( ");
                            updateSql.Append("(e.SubscriberSSN = Claim.PatientSSN) ");
                            updateSql.Append("or ");
                            updateSql.Append("(isnull(e.MemberSSN,'')!= '' and e.MemberSSN = Claim.PatientSSN) ");
                            updateSql.Append(") ");
            updateSql.Append("where Claim.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Claim.Processed is null ");
            updateSql.Append("and isnull(Claim.PayorId,'')='' ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdatePayorIdForClaimsUsingNonParticipantFilter(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim ");
            updateSql.Append("set Payorid = e.SubscriberSSN ");
            updateSql.Append("from Claim  ");
            updateSql.Append("inner join Eligibility e ");
                    updateSql.Append("on e.TPAId = Claim.TPAId ");
                    updateSql.Append("and ( ");
                            updateSql.Append("e.FilterType = 'NonParticipant' and e.EIN = Claim.EIN ");
                            updateSql.Append(") ");
                    updateSql.Append("and ( ");
                            updateSql.Append("(e.SubscriberSSN = Claim.PatientSSN) ");
                            updateSql.Append("or ");
                            updateSql.Append("(isnull(e.MemberSSN,'')!= '' and e.MemberSSN = Claim.PatientSSN) ");
                            updateSql.Append(") ");
            updateSql.Append("where Claim.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Claim.Processed is null ");
            updateSql.Append("and isnull(Claim.PayorId,'')='' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }



        public static SqlWithParameters GenSelectEmployersWithMultipleRecords(string tpaId)
        {
            StringBuilder selectSql = new StringBuilder();

            selectSql.Append("select CarrierId, EIN, StartDate ");
            selectSql.Append("from Client ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("group by CarrierId, EIN, StartDate ");
            selectSql.Append("having count(*) > 1 ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenSelectEmployersWithOverlappingPlanPeriods(string tpaId)
        {
            //Note: This method will not look for overlapping plan periods with the same start date.
            //This is because if we do that it will join with the same row (i.e. itself) which is incorrect.
            //The method GenSelectEmployersWithMultipleRecords is used to retrieve overlapping plan periods with the same start date.
            StringBuilder selectSql = new StringBuilder();

            selectSql.Append("select a.CarrierId, a.EIN, a.StartDate ");
            selectSql.Append("from Client a ");
            selectSql.Append("right join Client b on ( ");
                                        selectSql.Append("b.TPAId = a.TPAId ");
                                        selectSql.Append("and b.CarrierId = a.CarrierId ");
                                        selectSql.Append("and b.EIN = a.EIN ");
                                        selectSql.Append("and b.StartDate > a.StartDate ");
                                        selectSql.Append("and b.StartDate <= a.RunOutdate ");
            selectSql.Append(") ");

            selectSql.Append("where a.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
          

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateSqlForPayorIdForInvalidParticipantClaims(string tpaId, int noOfInitialCharactersForFirstNameMatch, int monthsToGoBackInHistory,  IList<String> listOfEncryptedCommaSeparatedUnknownSSNs )
        {
            
            StringBuilder sql = new StringBuilder();
            sql.Append("update Claim ");
            sql.Append("set PayorId=(select top 1 SubscriberSSN from Eligibility e ");
                        sql.Append("where e.TPAId = Claim.TPAId ");
		                sql.Append("and e.EmployerCode = (select distinct EmployerCode ");
                                                sql.Append("from Client "); 
                                                sql.Append("where Client.EIN = Claim.EIN ");
                                                sql.Append("and Client.CarrierId = Claim.CarrierId ");
                                                sql.Append(") ");
			            sql.Append("and e.FilterType = 'Eligibility' ");			            
			            sql.Append("and e.SubscriberSSN != Claim.PayorId ");
                        sql.Append("and e.SubscriberLastName = Claim.EmployeeLastName ");
                        sql.Append("and (substring(dbo.DecryptValue(e.SubscriberFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(") ").Append(" = substring(dbo.DecryptValue(Claim.EmployeeFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(")) ");			 
		            sql.Append(") ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ( ");
                        sql.Append("PayorId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_ENCRYPTED_LIST_OF_UNKNOWN_SSN));
                        sql.Append("or PayorId is null ");
                        sql.Append(") ");
           
            if (monthsToGoBackInHistory > 0)
            {
                sql.Append("and ServiceFrom >= DATEADD(m, -@").Append(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
                sql.Append("and CrossoverDate >= DATEADD(m, -@").Append(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
            }


            sql.Append("and Processed  = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append("' ");
            sql.Append("and exists (select 1 from Eligibility e1 "); 
                        sql.Append("where e1.TPAId = Claim.TPAId ");
		                sql.Append("and e1.EmployerCode = (select distinct EmployerCode "); 
                                                sql.Append("from Client ");
                                                sql.Append("where Client.EIN = Claim.EIN ");
                                                sql.Append("and Client.CarrierId = Claim.CarrierId ");
                                                sql.Append(") ");
			            sql.Append("and e1.FilterType = 'Eligibility' ");			            
			            sql.Append("and e1.SubscriberSSN != Claim.PayorId ");
                        sql.Append("and e1.SubscriberLastName = Claim.EmployeeLastName ");
                        sql.Append("and (substring(dbo.DecryptValue(e1.SubscriberFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(") ").Append(" = substring(dbo.DecryptValue(Claim.EmployeeFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(")) ");	
			            sql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ENCRYPTED_LIST_OF_UNKNOWN_SSN, listOfEncryptedCommaSeparatedUnknownSSNs, CXCDataAccess.Constants.DBTYPE_STRING,true));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH, noOfInitialCharactersForFirstNameMatch, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY, monthsToGoBackInHistory, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            
            return sqlWithParameters;
             
        }



        public static SqlWithParameters GenSelectSqlForEmployeeNameMatchReport(string tpaId, int noOfInitialCharactersForFirstNameMatch, int monthsToGoBackInHistory)
        {
            
            StringBuilder sql = new StringBuilder();

            sql.Append("select distinct cl.CarrierId, cl.EIN, cl.PayorId, ");
            sql.Append("cl.EmployeeFirstName, cl.EmployeeLastName, e.SubscriberSSN, e.SubscriberFirstName, ");
            sql.Append("e.SubscriberLastName, e.EmployerName ");         
            sql.Append("from Claim cl ");
            sql.Append("inner join Eligibility e on ( ");
                                        sql.Append("e.TPAId = cl.TPAId ");
                                        sql.Append("and e.EmployerCode = (select distinct EmployerCode "); 
                                                             sql.Append("from Client ");
                                                             sql.Append("where Client.EIN = cl.EIN ");
                                                             sql.Append("and Client.CarrierId = cl.CarrierId ");
                                                             sql.Append(") ");
	                                    sql.Append("and e.FilterType = 'Eligibility' ");	            
	                                    sql.Append("and e.SubscriberSSN != cl.PayorId ");
                                        sql.Append("and e.SubscriberLastName = cl.EmployeeLastName ");
                                        sql.Append("and (substring(dbo.DecryptValue(e.SubscriberFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(") ").Append(" = substring(dbo.DecryptValue(cl.EmployeeFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(") )");
                                        sql.Append(") ");
            sql.Append("where cl.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));

            if (monthsToGoBackInHistory > 0)
            {
                sql.Append("and cl.ServiceFrom >= DATEADD(m, -@").Append(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
                sql.Append("and cl.CrossoverDate >= DATEADD(m, -@").Append(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
            }

            sql.Append("and cl.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append("' ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH, noOfInitialCharactersForFirstNameMatch, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY, monthsToGoBackInHistory, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProviderDiscountFlagSqlForClaims(string tpaId, string serviceType)
        {

            StringBuilder sql = new StringBuilder();
           
            sql.Append("update Claim  ");
            sql.Append("set Program='").Append(GDI_Constants.CLAIM_PROGRAM_PROVIDER_DISCOUNT).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            sql.Append("and Processed is null ");
            sql.Append("and ProviderId in (");
                                sql.Append("select ProviderId from EmployerRule er ");
                                sql.Append("where er.TPAId=Claim.TPAId "); 
                                sql.Append("and er.CarrierId=Claim.CarrierId ");
                                sql.Append("and er.TPAEmployerId=Claim.EIN ");
                                sql.Append("and er.RuleName='").Append(GDI_Constants.EMPLOYER_RULE_NAME_APPLY_PROVIDER_DISCOUNT).Append("' ");
                                sql.Append("and er.RuleValue='").Append(ClaimConstants.EMPLOYER_RULE_VALUE_YES).Append("' ");
           sql.Append(" )");
             
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateEINsUsingSubgroups(string tpaId, string carrierId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set GroupId = EIN, EIN = substring(DivisionId,1,len(DivisionId)-4) ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            sql.Append("and Processed is null ");
            sql.Append("and EIN in ( ");
                        sql.Append("select distinct TPAEmployerId from EmployerRule er ");
                        sql.Append("where er.TPAId = Claim.TPAId ");
                        sql.Append("and er.CarrierId = Claim.CarrierId ");
                        sql.Append("and er.RuleName = '").Append(GDI_Constants.EMPLOYER_RULE_NAME_USE_SUB_GROUPS).Append("' "); ;
            sql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlToResetPayTheProviderClaimsBelowThresholdAmount(string tpaId, int payTheProviderClaimsMinimumAmount)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set PayTheProvider = null ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ServiceType in ('H', 'D')");
            sql.Append("and Processed ='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and PayTheProvider = '1' ");
            sql.Append("and abs(isnull(Copay, 0) + isnull(CoIns, 0) + isnull(Deductible, 0)) < ").Append(payTheProviderClaimsMinimumAmount);
            sql.Append("and EIN not in ( ");
                sql.Append("select distinct TPAEmployerId from EmployerRule er ");
                sql.Append("where er.TPAId = Claim.TPAId ");
                sql.Append("and er.CarrierId = Claim.CarrierId ");
                sql.Append("and er.RuleName = '").Append(GDI_Constants.EMPLOYER_RULE_NAME_DO_NOT_RESET_PAY_THE_PROVIDER_BELOW_THRESHOLD_AMOUNT).Append("' "); ;
            sql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GenSelectSqlForGenerateALGClaimReport(string tpaId, string targetSytemName)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select clm.id, clm.CarrierId, clt.EmployerCode, clm.PayorId, ");
            sql.Append("clm.PatientFirstName, clm.PatientLastName, clm.ClaimNumber, clm.ClaimRecordNum, ");
            sql.Append("clm.ReimbursementType, clm.ServiceFrom, clm.ServiceTo, clm.ServiceType, clm.CrossOverDate, ");
            sql.Append("clm.Deductible, clm.CoIns, clm.Copay, clm.TotalPatientLiability, clm.Provider, clm.ProviderName, clm.ProviderFirstName, clm.ProviderLastName, clm.RenderingProviderFirstName, clm.RenderingProviderLastName, ");
            
            sql.Append("case ");
                // If the employee claim, then blank as MemberSSN
                sql.Append("when clm.PatientSSN = clm.PayorId ");
                    sql.Append("then '' ");
                // If Patient Name is available in Claim, then Dependent SSN in the Alegeus Import file should be taken from Eligibility when Patient Name matches Member Name in the Eligibility table.
                sql.Append("when isnull(clm.PatientFirstName, '') != '' and isnull(clm.PatientLastName, '') != ''  ");
                    sql.Append("then ");
                    sql.Append("( ");
                        sql.Append("select distinct e.MemberSSN ");
                        sql.Append("from Eligibility e ");
                        sql.Append("where e.TPAId = clm.TPAId ");
                        sql.Append("and e.SubscriberSSN = clm.PayorId ");
                        sql.Append("and e.MemberFirstName = clm.PatientFirstName ");
                        sql.Append("and e.MemberLastName = clm.PatientLastName ");
                        sql.Append("and e.FilterType = 'Eligibility' ");
                    sql.Append(") ");
                
                // If PatientSSN is available in Claim, use it as MemberSSN.
                sql.Append("when isnull(clm.PatientSSN, '') != '' ");
                    sql.Append("then clm.PatientSSN ");

                sql.Append("else '' ");

            sql.Append("end MemberSSN ");

            sql.Append("from Claim clm ");
            sql.Append("inner join Client clt ");
                        sql.Append("on clt.TPAId = clm.TPAId ");
                        sql.Append("and clt.CarrierId = clm.CarrierId ");
                        sql.Append("and clt.EIN = clm.EIN ");
                        sql.Append("and clt.TargetSystem = '").Append(targetSytemName).Append("' ");
                        sql.Append("and clt.StartDate <= clm.ServiceFrom ");
                        sql.Append("and clt.RunOutDate >= clm.ServiceFrom ");
            sql.Append("where clm.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and clm.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and clm.ClaimReceiptType = 'NOT DENIED' ");
            sql.Append("order by clm.claimnumber, clm.ClaimRecordNum");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        private static string GetInClauseForInvalidSSNs()
        {
            return INVALID_SSN_VALUES;
        }
    }


}
