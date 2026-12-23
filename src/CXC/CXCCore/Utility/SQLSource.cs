
using CXCCore.Enterprise.Implementation;
using CXCCore.StateExecutor.Implementation;
using CXCDataAccess.Model;
using CXCCore.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace CXCCore.Utility
{
    public class SQLSource
    {


        protected SQLSource()
        {
        }


        public static SqlWithParameters GenSelectSqlForCXCMapMaster()
        {
             
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = "Select MapType, MapId, TableName from CXCMapMaster";
            return sqlWithParameters;

        }

     
        public static SqlWithParameters GenSelectSqlForCXCMap(string mapId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select TableColumnName, ColumnName ");
            sql.Append("from CXCMap ");
            sql.Append("where MapId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_MAP_ID));
         

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_MAP_ID, mapId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }
               

        public static SqlWithParameters GenUpdateSqlForProcessedClaims(string tpaId, IList<int> claimIds)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE Claim SET ");
            updateSql.Append(ClaimConstants.PROCESSED_COLUMN_NAME);
            updateSql.Append(" = 'Y' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CLAIM_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, claimIds, CXCDataAccess.Constants.DBTYPE_INT, true));
            return sqlWithParameters;
        }
        
      
        //update processed date for the given claim ids for the given tpaid
        public static SqlWithParameters GenUpdateProcessedDateSqlForClaims(string tpaId, IList<int> claimIds)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE Claim SET ");
            updateSql.Append(" ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CLAIM_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, claimIds, CXCDataAccess.Constants.DBTYPE_INT, true));
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenUpdateProcessedSqlForMissingEINInClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_EIN).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL  ");
            updateSql.Append("AND isnull(EIN,'')='' ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForInvalidParticipantInClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL  ");
            updateSql.Append("AND TPAParticipantId is null ");
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForInvalidTPAParticipantInClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_TPA_PARTICIPANT).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL  ");
            updateSql.Append("AND TPAParticipantId IS not NULL  ");
            
            updateSql.Append("AND NOT EXISTS ( ");
                    StringBuilder notExistsSelectSql = new StringBuilder();
                    notExistsSelectSql.Append("SELECT Participant.TPAParticipantId FROM Participant ");
                    notExistsSelectSql.Append("where SenderId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    notExistsSelectSql.Append("and Participant.TPAParticipantId= Claim.TPAParticipantId ");
                    notExistsSelectSql.Append("AND  Participant.Channel=Claim.ServiceType ");

                    updateSql.Append(notExistsSelectSql);

            updateSql.Append(")");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

        
        public static SqlWithParameters GenUpdateProcessedSqlForInvalidPlanInClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PLAN).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL  ");    
            updateSql.Append("AND NOT EXISTS ( ");

                    StringBuilder notExistsSelectSql = new StringBuilder();
                    notExistsSelectSql.Append("SELECT EIN FROM Client ");
                    notExistsSelectSql.Append("WHERE Client.TPAId= Claim.TPAId ");
                    notExistsSelectSql.Append("AND Client.CarrierId= Claim.CarrierId ");
                    notExistsSelectSql.Append("AND Client.EIN= Claim.EIN ");
                    updateSql.Append(notExistsSelectSql);

            updateSql.Append(")");
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForNonAutoReimbursementClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_NOTAUTOREIMBURSEMENT).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("WHERE id IN( ");

                    StringBuilder selectSql = new StringBuilder();

                    selectSql.Append("SELECT distinct a.Id ");
                    selectSql.Append("FROM Claim AS a INNER JOIN ");
                    selectSql.Append("Participant AS b ON a.TPAParticipantId = b.TPAParticipantId ");
                    updateSql.Append("and a.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    selectSql.Append("AND a.Processed IS NULL AND b.AutoReimbursementInd = 'N' ");
                    selectSql.Append("AND a.ServiceType = b.Channel ");
                    selectSql.Append("AND b.Channel in ('H', 'P', 'D') ");

                    updateSql.Append(selectSql);
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForReversalForDeniedClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed='").Append(ClaimConstants.CLAIM_PROCESSED_REVERSAL_FOR_DENIED).Append("' ");
            updateSql.Append(", ProcessedDate = GETDATE() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL ");
            updateSql.Append("AND ReimbursementType in ('R') ");
            updateSql.Append("AND ISNULL(NotCovered,0)!=0 ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

        
        public static SqlWithParameters GenUpdateProcessedSqlForOtherPR(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed='").Append(ClaimConstants.CLAIM_PROCESSED_OTHERPR).Append("' ");
            updateSql.Append(", ProcessedDate = GETDATE() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL ");
            updateSql.Append("AND ReimbursementType in ('N','A') ");
            updateSql.Append("AND ClaimReceiptType = 'NOT DENIED' ");
            updateSql.Append("AND ISNULL(Copay,0)=0 AND ISNULL(Deductible,0)=0 AND ISNULL(Coins,0)=0 AND ISNULL(NotCovered,0)=0 AND ISNULL(OverBeyond,0)=0 ");
            updateSql.Append("AND ISNULL(OtherPR,0)!=0 ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;


        }


        public static SqlWithParameters GenUpdateProcessedSqlFoZeroAmtClaims(string tpaId, string carrierId = null)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            updateSql.Append("and Processed IS NULL  ");
            updateSql.Append("and (ISNULL(Copay,0)=0 and isnull(Deductible,0)=0 and ISNULL(Coins,0)=0 and ISNULL(OverBeyond,0)=0 and ISNULL(NotCovered,0)=0 and ISNULL(TotalPatientLiability,0)=0 and ISNULL(OtherPR,0)=0) ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;


        }


        public static SqlWithParameters GenUpdateProcessedSqlForExpiredPlanClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed='SDF' , ProcessedDate = GETDATE() ");
            updateSql.Append("where Id in ");
            updateSql.Append("( ");
                updateSql.Append("select Id ");
                updateSql.Append("from Claim a, (select  TPAParticipantId, Channel, min(StartDate) minstart, max(isnull(GracePeriodEndDate,Enddate)) maxend from Participant ");
                                                updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                updateSql.Append("and autoreimbursementInd ='Y' ");
                                                updateSql.Append("and TPAParticipantId in ");
                                                                updateSql.Append("( ");
                                                                updateSql.Append("select distinct TPAParticipantId ");
                                                                updateSql.Append("from Claim ");
                                                                updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                updateSql.Append("and processed is null ");
                                                                updateSql.Append(") ");
                                                updateSql.Append("group by TPAParticipantId, Channel ");
                                                updateSql.Append(") as b ");
                updateSql.Append("where a.Id in ");
                updateSql.Append("( ");
                            updateSql.Append("select Id ");
                            updateSql.Append("from Claim ");
                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and processed is null ");
                updateSql.Append(") ");
                updateSql.Append("and a.TPAParticipantId = b.TPAParticipantId ");
                updateSql.Append("and a.ServiceFrom not between b.minstart and b.maxend ");
                updateSql.Append("and a.ServiceType = b.Channel ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForDeniedClaim(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim ");
            updateSql.Append("set Processed = 'TBD' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ClaimReceiptType = 'DENIED' ");
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForClaims(string tpaId, string value, IList<int> claimIds, bool doNotUpdateProcessedDate = false)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE Claim SET Processed = '").Append(value).Append("' ");
            if (!doNotUpdateProcessedDate)
            {
                updateSql.Append(", ProcessedDate=getDate() ");
            }
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CLAIM_ID));
           

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, claimIds, CXCDataAccess.Constants.DBTYPE_INT, true));
            return sqlWithParameters;
        }


        //update processed date for the given claim ids for the given tpaid
        public static SqlWithParameters GenUpdateSqlForProcessedDateClaims(string tpaId, IList<int> claimIds)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE Claim SET ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CLAIM_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, claimIds, CXCDataAccess.Constants.DBTYPE_INT, true));
            return sqlWithParameters;
        }


        //update processed date for claims whose processed flag is set but not processed date
        // for the given tpaid and carrierid
        public static SqlWithParameters GenUpdateSqlForProcessedDateForFilteredClaims(string tpaId, string carrierId = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE Claim SET ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (carrierId != null)
            {
                updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            updateSql.Append("and Processed").Append(GetParameterizedInClauseForFilteredClaims(tpaId));
            updateSql.Append("AND ProcessedDate is null ");
           

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (carrierId != null)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlForProcessedDateForManualClaims(string tpaId, string carrierId = null)
        {
            StringBuilder updateSql = new();

            updateSql.Append("update Claim set ProcessedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (carrierId != null)
            {
                updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            updateSql.Append("and Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));
            updateSql.Append("and ProcessedDate is null ");


            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (carrierId != null)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }

        public static SqlWithParameters GenUpdateProcessedSqlForNoHistory(string tpaId)
        {
            //No History
             StringBuilder updateSql = new StringBuilder();
             updateSql.Append("update claim set Processed = 'NOHIST' ");
             updateSql.Append("where Id in "); 
             updateSql.Append("( "); 
				 updateSql.Append("select Id "); 
				 updateSql.Append("from Claim c1 ");
                 updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
				 updateSql.Append("and processed is null "); 
				 updateSql.Append("and ClaimReceiptType = 'NOT DENIED' "); 
				 updateSql.Append("and (ReimbursementType='R' or ReimbursementType='A') "); 
				 updateSql.Append("and not exists "); 
				 updateSql.Append("( "); 
					 updateSql.Append("select 1 ");  
					 updateSql.Append("from Claim c2 "); 
                     updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
					 updateSql.Append("and ClaimReceiptType = 'NOT DENIED' "); 
					 updateSql.Append("and ReimbursementType='N' "); 
					 updateSql.Append("and c2.ServiceRecordNum=c1.ServiceRecordNum  ");
				 updateSql.Append(") ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenUpdateEINSql(string tpaId, string carrierId)
        {
            // Update EIN for Unprocessed claims
            // Note: If this fails, it could be because the same TPAParticipantId is associated with multiple EINs in Participant table.

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set EIN=(select distinct EIN from Participant where Participant.TPAParticipantId=Claim.TPAParticipantId) ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            updateSql.Append("and EIN is null ");
            updateSql.Append("and processed is null ");
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateReimbursementTypeToAdjustmentSql(string tpaId, string carrierId)
        {
            // For each unprocessed 'N' claim,  if a corresponding New or Reversal Claim exists on a prior crossover date, 
            // then mark the claim as an Adjustment
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set ReimbursementType='").Append(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT).Append("' ");
            updateSql.Append("where ID in ( ");
                        updateSql.Append("select id from claim a ");
                        updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                        updateSql.Append("and a.ReimbursementType='N' ");
                        updateSql.Append("and Processed is null ");
                        updateSql.Append("and exists (select distinct ServiceRecordNum from Claim b  where b.ServiceRecordNum= a.ServiceRecordNum ");
                                            updateSql.Append("and (b.ReimbursementType='N' or b.ReimbursementType='R') ");
                                            updateSql.Append("and b.CrossOverDate < a.CrossOverDate ) ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateServiceEndDateSql(string tpaId, string carrierId)
        {
            // Update ServiceEndDate for Unprocessed claims
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set ServiceTo=ServiceFrom ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            updateSql.Append("and ServiceTo is null ");
            updateSql.Append("and processed is null ");
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;


        }

        
        public static SqlWithParameters GetCountOfClaims(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("select ServiceType, CarrierId, COUNT(*) as Count from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            sql.Append("and (Owner is null or (Owner='CXC' and Processed='C')) ");
            sql.Append("Group By ServiceType, CarrierId ");
            sql.Append("Order By CarrierId, ServiceType ");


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
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCountOfFilteredClaims(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("select Processed, COUNT(*) as Count from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            sql.Append("and Processed").Append(GetParameterizedInClauseForFilteredClaims(tpaId));
            sql.Append("Group By Processed ");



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
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCountOfManualClaims(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("select Processed, COUNT(*) as Count from Claim ");
            sql.Append("where TPAId ").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            sql.Append("and Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));
            sql.Append("and ProcessedDate is not null ");
            sql.Append("Group By Processed ");
          

            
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
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GetCountOfAutomatedClaims(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("select COUNT(*) as Count from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            sql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("' ");
            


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
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCountOfCancelledClaims(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("select COUNT(*) as Count from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            sql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_CANCELLED).Append("' ");
            
            
            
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
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }

                      
        // The CXC Generated "C" claims are neither included the Receipt counts nor in the Disposition counts
        public static SqlWithParameters GetCountOfGeneratedClaims(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("select COUNT(*) as Count from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            sql.Append("and Processed != '").Append(ClaimConstants.CLAIM_PROCESSED_CANCELLED).Append("' ");
            sql.Append("and Owner = '").Append(ClaimConstants.CLAIM_OWNER_CXC).Append("' ");

           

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
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }



        public static SqlWithParameters GetListOfClaimFeedsProcessedBasedOnCrossoverDate(string tpaId, string carrierId, DateTime reportDate, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate);

            StringBuilder sql = new StringBuilder();

            sql.Append("select distinct CarrierId, Name as XOFileName from Feed ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append(" and Type ='Claim' ");
            sql.Append(" order by CarrierId, Name ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING, false));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING, false));
            }
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }


        public static SqlWithParameters GetListOfClaimFeedsProcessed(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        {

            if (dateColumnName == null || dateColumnName.Equals(CoreConstants.DBCOLUMN_CROSSOVER_DATE, StringComparison.CurrentCultureIgnoreCase))
            {
                return GetListOfClaimFeedsProcessedBasedOnCrossoverDate(tpaId, carrierId, reportDate, serviceType);
            }

            else
            {
                SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

                StringBuilder sql = new StringBuilder();

                sql.Append("select distinct CarrierId, XOFilename from Claim ");
                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                if (!String.IsNullOrEmpty(carrierId))
                {
                    sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                }
                if (!String.IsNullOrEmpty(serviceType))
                {
                    sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                }
                sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
                sql.Append(" order by CarrierId, XOFilename ");

                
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
                sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
                return sqlWithParameters;
            }

            
        }

        
        public static SqlWithParameters GetListOfEligibilityFeedsProcessed(string tpaId, string carrierId, string serviceType = null)
        {
            StringBuilder sql = new StringBuilder();
            string dateStr = String.Format(String.Format("{0:MM/dd/yyyy}", DateTime.Today));

            sql.Append("select distinct CarrierId, XOFilename, count(*) as Count from Eligibility ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and convert(varchar(10), ").Append(CoreConstants.DBCOLUMN_LAST_UPDATED_DATE).Append(", 101)='").Append(dateStr).Append("' ");
            sql.Append("group by CarrierId, XOFilename ");
            sql.Append("order by CarrierId, XOFilename ");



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

        
        public static SqlWithParameters GetLastCrossOverDate(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select MAX(CrossOverDate) as LastCrossOverDate from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenDuplicateParticipantsSql(string tpaId)
        {
            // Get Duplicate Participant rows from Participant table

            StringBuilder sql = new StringBuilder();
            sql.Append("Select * ");
            sql.Append("FROM Participant ");
            sql.Append("where SenderId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and PID NOT IN ");
                                sql.Append("( ");
                                sql.Append("SELECT MAX(PID) FROM Participant ");
                                sql.Append("where SenderId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                sql.Append("GROUP BY ParticipantId, EIN, LegacyId, TPAParticipantId, StartDate, EndDate, Account, Channel, AutoReimbursementInd, SenderId, Status, CarrierId ");
                                sql.Append(") ");
            sql.Append("ORDER BY TPAParticipantId, Channel ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;


        }


        public static SqlWithParameters GenDeleteDuplicateParticipantsSql(string tpaId)
        {
            // Delete Duplicate Participant rows from Participant table
            StringBuilder sql = new StringBuilder();
            sql.Append("DELETE ");
            sql.Append("FROM Participant ");
            sql.Append("where SenderId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and PID NOT IN ");
                            sql.Append("( ");
                            sql.Append("SELECT MAX(PID) FROM Participant ");
                            sql.Append("where SenderId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            sql.Append("GROUP BY ParticipantId, EIN, LegacyId, TPAParticipantId, StartDate, EndDate, Account, Channel, AutoReimbursementInd, SenderId, Status, CarrierId ");
                            sql.Append(") ");
            


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenDeleteDuplicateClaimsSql(string tpaId, long rowCount, string carrierId, string serviceType = null)
        {
            // delete duplicate claims from Claim table

            StringBuilder sql = new StringBuilder();
            sql.Append("delete from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and ID IN (select top @").Append(ClaimConstants.SQL_PARAMETER_ROW_COUNT).Append(" id from Claim order by ID desc) ");
            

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
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ROW_COUNT, rowCount, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }
         
        public static SqlWithParameters GetUpdateProcessedSqlForDuplicateClaimsOfPastClaims(string tpaId, string carrierId, string serviceType = null, string processedFlag = null)
        {
            if (String.IsNullOrEmpty(processedFlag))
            {
                processedFlag = ClaimConstants.CLAIM_PROCESSED_DUPLICATE_CLAIM;
            }

            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set Processed='").Append(processedFlag).Append("' ");
            updateSql.Append(", ProcessedDate = ");
                                updateSql.Append("( case ");
                                    updateSql.Append("when exists ( select 1 from Flag f ");
                                                    updateSql.Append("where f.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                    updateSql.Append("and f.Name").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FLAG));
                                                    updateSql.Append("and f.Type='Manual' ");
                                                    updateSql.Append(") ");
                                        updateSql.Append("then ProcessedDate ");
                                    updateSql.Append("else getDate() ");
                                updateSql.Append("end ) ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ServiceRecordNum in ");
                                                    updateSql.Append("( ");
                                                    //had claims in past
                                                    updateSql.Append("select distinct ServiceRecordNum ");
                                                    updateSql.Append("from Claim ");
                                                    updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                    updateSql.Append("and ServiceRecordNum in ");
                                                                                            updateSql.Append("( ");
                                                                                            //unprocessed New claims 
                                                                                            updateSql.Append("select distinct ServiceRecordNum ");
                                                                                            updateSql.Append("from Claim ");
                                                                                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                                            if (!String.IsNullOrEmpty(carrierId))
                                                                                            {
                                                                                                updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                                                                                            }
                                                                                            if (!String.IsNullOrEmpty(serviceType))
                                                                                            {
                                                                                                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                                                                                            }
                                                                                            updateSql.Append("and processed is null ");
                                                                                            updateSql.Append("and ReimbursementType='N' ");
                                                                                            updateSql.Append(") ");
                                                    updateSql.Append("and processed is not null ");
                                                    updateSql.Append("and processed !='ZEROAMT' ");
                                                    updateSql.Append("and processed !='DUP' ");
                                                    updateSql.Append("and Owner is null ");
                                                    updateSql.Append("and ReimbursementType='N'  ");
                                                    updateSql.Append(") ");
            updateSql.Append("and processed is null ");
            updateSql.Append("and ReimbursementType='N'  ");
            



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG, processedFlag, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GetUpdateProcessedSqlForDuplicateClaimsInSameFile(string tpaId, string carrierId, string serviceType = null, string processedFlag = null)
        {
            if (String.IsNullOrEmpty(processedFlag))
            {
                processedFlag = ClaimConstants.CLAIM_PROCESSED_DUPLICATE_CLAIM;
            }

            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set Processed='").Append(processedFlag).Append("' ");
            updateSql.Append(", ProcessedDate = ");
                            updateSql.Append("( case ");
                                    updateSql.Append("when exists ( select 1 from Flag f ");
                                                    updateSql.Append("where f.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                    updateSql.Append("and f.Name").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FLAG));
                                                    updateSql.Append("and f.Type='Manual' ");
                                                    updateSql.Append(") ");
                                        updateSql.Append("then ProcessedDate ");
                                    updateSql.Append("else getDate() ");
                            updateSql.Append("end ) ");
            updateSql.Append("where id in ");
                        updateSql.Append("( ");
                        updateSql.Append("select id ");
                        updateSql.Append("from Claim a ");
                        updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and ServiceRecordNum in ");
                                                    updateSql.Append("( ");
                                                    //unprocessed New claims with Duplicates in same file
                                                    updateSql.Append("select ServiceRecordNum  ");
                                                    updateSql.Append("from Claim ");
                                                    updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                    if (!String.IsNullOrEmpty(carrierId))
                                                    {
                                                        updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                                                    }
                                                    if (!String.IsNullOrEmpty(serviceType))
                                                    {
                                                        updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                                                    }
                                                    updateSql.Append("and processed is null ");
                                                    updateSql.Append("and ReimbursementType='N' ");
                                                    updateSql.Append("group by ServiceRecordNum ");
                                                    updateSql.Append("having COUNT(*) > 1 ");
                                                    updateSql.Append(") ");
                        updateSql.Append("and processed is null ");
                        updateSql.Append("and ReimbursementType='N' ");
                        updateSql.Append("and Id > (select min(ID) from Claim  b ");
                                updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and b.ServiceRecordNum=a.ServiceRecordNum ");
                                updateSql.Append("and processed is null ");
                                updateSql.Append("and ReimbursementType='N' ");
                                updateSql.Append("group by ServiceRecordNum ) ");
                        updateSql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG, processedFlag, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenSelectSqlForParticipants(string tpaId, string carrierId, string ein = null, string orderBy = null, int planEndYear = 0)
        {
            List<String> carrierIds = null;
            if (!String.IsNullOrEmpty(carrierId))
            {
                carrierIds = new List<String>();
                carrierIds.Add(carrierId);
            }


            return GenSelectSqlForParticipants(tpaId, carrierIds, ein, orderBy, planEndYear);
        }


        public static SqlWithParameters GenSelectSqlForParticipants(string tpaId, IList<string> carrierIds, string ein = null, string orderBy = null, int planEndYear = 0)
        {
            // Get rows from Participant table

            StringBuilder sql = new StringBuilder();
            sql.Append("Select distinct TPACode, CarrierId, EIN, dbo.DecryptValue(ParticipantId) as ParticipantId, TPAParticipantId, ");
            sql.Append("dbo.DecryptValue(LastName) as LastName, dbo.DecryptValue(FirstName) as FirstName, dbo.DecryptValue(MiddleName) as MiddleName, ");
            sql.Append("MIN(StartDate) StartDate,  MAX(EndDate) EndDate, MAX(RunOutDate) RunOutDate ");
            sql.Append("FROM Participant ");
            sql.Append("where SenderId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (carrierIds!=null && carrierIds.Count>0)
            {
                sql.Append("and CarrierId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            if (planEndYear >= DateTime.Today.Year - 1)
            {
                sql.Append("and DATEPART(YEAR,EndDate)").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_YEAR));
            }
            sql.Append("group by TPACode, Carrierid, EIN, ParticipantId, TPAParticipantId, LastName,  FirstName, MiddleName ");
            if (String.IsNullOrEmpty(orderBy))
            {
                sql.Append("ORDER BY TPACode, CarrierId, EIN, LastName, FirstName , MiddleName ");
            }
            else
            {
                sql.Append("ORDER BY @").Append(ClaimConstants.SQL_PARAMETER_ORDER_BY);
            }


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (carrierIds != null && carrierIds.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierIds, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (planEndYear >= DateTime.Today.Year - 1)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_YEAR, planEndYear, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            }
            if (!String.IsNullOrEmpty(orderBy))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ORDER_BY, orderBy, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            }

            return sqlWithParameters;
        }
        

        public static SqlWithParameters GenSelectSqlForDistinctParticipants(string tpaId, string carrierId, string ein = null, string orderBy = null)
        {
            // Get rows from Participant table

            StringBuilder sql = new StringBuilder();
            sql.Append("Select distinct dbo.DecryptValue(ParticipantId) as ParticipantId, TPAParticipantId, dbo.DecryptValue(FirstName) as FirstName, dbo.DecryptValue(LastName) as LastName ");
            sql.Append("FROM Participant ");
            sql.Append("where SenderId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));

            if (!String.IsNullOrEmpty(ein))
            {
                sql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            if (String.IsNullOrEmpty(orderBy))
            {
                sql.Append("ORDER BY ParticipantId ");
            }
            else
            {
                sql.Append("ORDER BY @").Append(ClaimConstants.SQL_PARAMETER_ORDER_BY);
            }


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(orderBy))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ORDER_BY, orderBy, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            }

            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenDeleteSql(string tableName, string tpaId, string carrierId = null, string columnName = null, string filterType = null)
        {
            string deleteTableName = tableName;

            string tpaIdColumnName = "TPAId";
            if (tableName.ToUpper().Equals("PARTICIPANT"))
            {
                tpaIdColumnName = "SenderId";
            }

            string dataTypeColumnName = null;
            if (!String.IsNullOrEmpty(columnName))
            {
                dataTypeColumnName = columnName;
            }


            StringBuilder sql = new StringBuilder();

            sql.Append("delete from ").Append(deleteTableName).Append(" ");
            sql.Append("where ").Append(tpaIdColumnName).Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(dataTypeColumnName) && !String.IsNullOrEmpty(filterType))
            {
                sql.Append("and ").Append (dataTypeColumnName).Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FILTER_TYPE));
            }


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(dataTypeColumnName) && !String.IsNullOrEmpty(filterType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FILTER_TYPE, filterType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GenDeleteCXCInsertedClaimsSql(string tpaId, string carrierId, IList<String> eins, IList<String> channels, DateTime xoFilterBaselineDate, int weeksToGoBackInHistory)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set Processed=null, ProcessedDate=null ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (channels != null && channels.Count > 0)
            {
                sql.Append("and ServiceType").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (eins != null && eins.Count > 0)
            {
                sql.Append("and EIN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            sql.Append("and CrossoverDate >= @").Append(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE).Append(" ");
            if (weeksToGoBackInHistory > 0)
            {
                sql.Append("and CrossoverDate >= DATEADD(WEEK,-@").Append(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY).Append(",GETDATE()) ");
            }
            sql.Append("and Processed = 'Y' ");
            sql.Append("and Owner = 'CXC' ");
            
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (channels!=null && channels.Count>0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channels, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (eins!=null && eins.Count>0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, eins, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE, xoFilterBaselineDate, CXCDataAccess.Constants.DBTYPE_DATE));
            if (weeksToGoBackInHistory > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY, weeksToGoBackInHistory, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            }
            return sqlWithParameters;
        }

       
        public static SqlWithParameters GenResetProcessedFlagSql(string tpaId, string carrierId, IList<String> eins, IList<String> channels, DateTime? baselineCrossoverDate, DateTime? baselineServiceDate, int weeksToGoBackInHistory, IList<String> processedFlags)
        {
            
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set Processed=null, ProcessedDate=null ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (eins != null && eins.Count > 0)
            {
                sql.Append("and EIN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            if (channels != null && channels.Count > 0)
            {
                sql.Append("and ServiceType").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (baselineCrossoverDate.HasValue)
            {
                sql.Append("and CrossoverDate >= @").Append(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE).Append(" ");
            }
            if (weeksToGoBackInHistory > 0)
            {
                sql.Append("and CrossoverDate >= DATEADD(WEEK,-@").Append(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY).Append(",GETDATE()) ");
            }
            if (baselineServiceDate.HasValue)
            {
                sql.Append("and ServiceFrom >= @").Append(ClaimConstants.SQL_PARAMETER_BASELINE_SERVICE_DATE).Append(" ");
            }
            if (processedFlags != null && processedFlags.Count > 0)
            {
                sql.Append("and Processed").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_FLAG));
            }
                      
          

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (eins != null && eins.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, eins, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (channels != null && channels.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channels, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (baselineCrossoverDate.HasValue)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE, baselineCrossoverDate.Value, CXCDataAccess.Constants.DBTYPE_DATE)); 
            }
            if (weeksToGoBackInHistory > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY, weeksToGoBackInHistory, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            }
            if (baselineServiceDate.HasValue)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_BASELINE_SERVICE_DATE, baselineServiceDate.Value, CXCDataAccess.Constants.DBTYPE_DATE)); 
            }
            if (processedFlags != null && processedFlags.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG, processedFlags, CXCDataAccess.Constants.DBTYPE_STRING,true)); 
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectUnprocessedClaimsSqlForAggregation(string tpaId, string carrierId = null)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append("select * ");
            sql.Append("from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            sql.Append("and processed is null ");
            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");
            sql.Append("order by CarrierId, ClaimNumber, ClaimRecordNum, Id  ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
           
            return sqlWithParameters;

        }

        
        public static SqlWithParameters GenClaimSelectSql(string tpaId, string carrierId)
        {
            List<string> carrierIds = null;
            if (!String.IsNullOrEmpty(carrierId))
            {
                carrierIds = new List<string>();
                carrierIds.Add(carrierId);
                
            }
            return GenClaimSelectSql(tpaId, carrierIds);
        }

        
        public static SqlWithParameters GenClaimSelectSql(string tpaId, List<string> carrierIds = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, convert(varchar(10), a.ServiceFrom, 126) ServiceFrom, convert(varchar(10), a.ServiceTo, 126) ServiceTo, a.ServiceType, a.ServiceCode, ");
            sql.Append("isnull(a.CoPay,0) + isnull(a.CoIns,0) + isnull(a.Deductible,0) + isnull(a.OverBeyond,0) + isnull(a.NotCovered,0) +  isnull(a.TotalPatientLiability,0)  TotalPatientLiability, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            sql.Append("a.PatientLastName, a.PatientSuffix, a.ProviderId, a.ProviderName, convert(varchar(10), a.CrossOverDate, 126) CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, convert(varchar(10), a.ReimbursementDate, 126) ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, a.ProviderZip, a.PayTheProvider, ");
            sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, ");
            sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.Name EmployerName ");
            sql.Append("from Claim a left join Employer b ");
            sql.Append("on b.Id = a.EIN ");
            sql.Append("where a.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (carrierIds != null && carrierIds.Count > 0)
            {
                sql.Append("and a.CarrierId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            sql.Append("and a.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");


            
            sql.Append("union ");


            sql.Append("select distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, convert(varchar(10), a.ServiceFrom, 126) ServiceFrom, convert(varchar(10), a.ServiceTo, 126) ServiceTo, a.ServiceType, a.ServiceCode,");
            sql.Append("isnull(a.NotCovered,0) TotalPatientLiability, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            sql.Append("a.PatientLastName, a.PatientSuffix, a.ProviderId, a.ProviderName, convert(varchar(10), a.CrossOverDate, 126) CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, convert(varchar(10), a.ReimbursementDate, 126) ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, a.ProviderZip, a.PayTheProvider, ");
            sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, ");
            sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.Name EmployerName ");
            sql.Append("from Claim a left join Employer b ");
            sql.Append("on b.Id = a.EIN ");
            sql.Append("where a.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (carrierIds != null && carrierIds.Count > 0)
            {
                sql.Append("and a.CarrierId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            sql.Append("and a.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and a.ClaimReceiptType = 'DENIED'  ");
            sql.Append("order by ");
            sql.Append("TPAParticipantId, PatientLastName, PatientFirstName, ClaimNumber, ClaimRecordNum ");




            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (carrierIds != null && carrierIds.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierIds, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            return sqlWithParameters;

        }
        

        public static SqlWithParameters GenTPATotalClaimAmountSelectSql(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("select ServiceType, sum(TotalPatientLiability) TotalPatientLiability ");
            sql.Append("from ( ");
                            sql.Append("select ServiceType, isnull(CoPay,0) + isnull(CoIns,0) + isnull(Deductible,0) + isnull(OverBeyond,0) + isnull(NotCovered,0) + isnull(TotalPatientLiability,0)  TotalPatientLiability ");
                            sql.Append("from Claim ");
                            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            if (!String.IsNullOrEmpty(carrierId))
                            {
                                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                            }
                            if (!String.IsNullOrEmpty(serviceType))
                            {
                                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                            }
                            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
                            sql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("' ");
                            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");

                            sql.Append("union all ");

                            sql.Append("select ServiceType, isnull(NotCovered,0)  TotalPatientLiability ");
                            sql.Append("from Claim ");
                            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            if (!String.IsNullOrEmpty(serviceType))
                            {
                                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                            }
                            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
                            sql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("' ");
                            sql.Append("and ClaimReceiptType = 'DENIED'  ");
            sql.Append(") a ");
            sql.Append("group by ServiceType ");
             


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
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;

        }


        public static SqlWithParameters GenTPATotalManualClaimAmountSelectSql(string tpaId, string carrierId, DateTime reportDate, string dateColumnName = null, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT ServiceType, SUM(TotalPatientLiability) as TotalPatientLiability FROM ( ");
                    sql.Append("SELECT ServiceType, isnull(CoPay,0)+ isnull(CoIns,0) + isnull(Deductible,0) +ISNULL(OverBeyond,0) + ISNULL(NotCovered,0)  + ISNULL(TotalPatientLiability,0)  as TotalPatientLiability ");
                    sql.Append("FROM Claim ");
                    sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    if (!String.IsNullOrEmpty(carrierId))
                    {
                        sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                    }
                    if (!String.IsNullOrEmpty(serviceType))
                    {
                        sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                    }
                    sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
                    sql.Append("AND Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));
            
            sql.Append(") a ");
            sql.Append("group by ServiceType ");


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
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;

        }


        public static SqlWithParameters GenManualClaimSelectSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();


            sql.Append("SELECT distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, a.ServiceType, a.ServiceCode, ");
            sql.Append("isnull(a.CoPay,0)+ isnull(a.CoIns,0) + isnull(a.Deductible,0) +ISNULL(a.OverBeyond,0) + ISNULL(a.NotCovered,0)  + ISNULL(a.TotalPatientLiability,0)  as TotalPatientLiability, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            sql.Append("a.PatientLastName, a.PatientSuffix, a.ProviderId, a.ProviderName, CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, CONVERT(varchar(10), a.ReimbursementDate, 126) AS ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, isnull(substring(a.ProviderZip,1,5),null) as ProviderZip, a.PayTheProvider, ");
            sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, a.Processed, ");
            sql.Append("a.Location, a.InNetwork, a.DependencyCode ");
            sql.Append("FROM Claim AS a ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("AND a.ProcessedDate is null  ");
            sql.Append("AND a.Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));

            sql.Append(" ORDER BY ");
            sql.Append("TPAParticipantId, PatientLastName, PatientFirstName, ClaimNumber, ClaimRecordNum ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateReimbursementSqlForClaims(string tpaId, string value, List<int> claimIds)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE Claim SET ReimbursementType = '").Append(value).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CLAIM_ID));
             
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, claimIds, CXCDataAccess.Constants.DBTYPE_INT, true));
            return sqlWithParameters;
        }




        public static SqlWithParameters GetUpdateTPAParticipantIdSqlForClaims(string tpaId, string carrierId, string serviceType = null, string ein = null)
        {

            // Update TPAParticipant ID for claims
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set TPAParticipantId = ");
                                                    updateSql.Append("( ");
                                                    updateSql.Append("select distinct b.TPAParticipantId ");
                                                    updateSql.Append("from Participant b  ");
                                                    updateSql.Append("where b.ParticipantId=Claim.PayorId ");
                                                    updateSql.Append("and b.EIN= Claim.EIN ");
                                                    updateSql.Append("and b.Channel= Claim.ServiceType ");
                                                    updateSql.Append("and b.CarrierId=Claim.CarrierId ");
                                                    updateSql.Append("and b.SenderId=Claim.TPAId ");
                                                    updateSql.Append(") ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                updateSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            updateSql.Append("and Processed is null ");
            updateSql.Append("and TPAParticipantId is null ");
            
             
          

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;

        }

        
        public static SqlWithParameters GetUpdateTPAParticipantIdUsingPartialParticipantIdSqlForClaims(string tpaId, string carrierId, string serviceType = null, string ein = null)
        {

            // Update TPAParticipant ID for claims

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set TPAParticipantId = ");
                                                    updateSql.Append("( ");
                                                    updateSql.Append("select distinct b.TPAParticipantId ");
                                                    updateSql.Append("from Participant b  ");
                                                    updateSql.Append("where b.ParticipantPartialId = Claim.PayorId ");
                                                    updateSql.Append("and b.FirstName = Claim.EmployeeFirstName ");
                                                    updateSql.Append("and b.LastName = Claim.EmployeeLastName ");
                                                    updateSql.Append("and b.EIN= Claim.EIN ");
                                                    updateSql.Append("and b.Channel= Claim.ServiceType ");
                                                    updateSql.Append("and b.CarrierId=Claim.CarrierId ");
                                                    updateSql.Append("and b.SenderId=Claim.TPAId ");
                                                    updateSql.Append(") ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                updateSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            updateSql.Append("and Processed is null ");
            updateSql.Append("and TPAParticipantId is null ");
            
            
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;

        }

        

        public static SqlWithParameters GetUpdatePatientLastNameSqlForClaims(string tpaId, string carrierId, string serviceType = null, string ein = null)
        {

            // Update Patient Last Name for claims

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set PatientLastName = ");
                                                updateSql.Append("( ");
                                                updateSql.Append("select distinct b.LastName ");
                                                updateSql.Append("from Participant b  ");
                                                updateSql.Append("where b.TPAParticipantId=Claim.TPAParticipantId ");
                                                updateSql.Append("and b.EIN= Claim.EIN ");
                                                updateSql.Append("and b.Channel= Claim.ServiceType ");
                                                updateSql.Append("and b.CarrierId=Claim.CarrierId ");
                                                updateSql.Append("and b.SenderId=Claim.TPAId ");
                                                updateSql.Append(") ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                updateSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }

            updateSql.Append("and Processed is null ");
            updateSql.Append("and TPAParticipantId is not null ");
            updateSql.Append("and PatientFirstName is not null ");
            updateSql.Append("and isnull(PatientLastName,'')='' ");
            
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;

        }

        
        public static SqlWithParameters GenUpdateTPAParticipantIdSql(string tpaId, string carrierId, IList<String> eins, IList<String> channels, DateTime xoFilterBaselineDate, int weeksToGoBackInHistory)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set TPAParticipantId =  ");
                                        sql.Append("(  ");
                                        sql.Append("select distinct b.TPAParticipantId  ");
                                        sql.Append("from Participant b  ");
                                        sql.Append("where b.ParticipantId=Claim.PayorId  ");
                                        sql.Append("and b.EIN= Claim.EIN  ");
                                        sql.Append("and b.Channel= Claim.ServiceType  ");
                                        sql.Append("and b.CarrierId=Claim.CarrierId  ");
                                        sql.Append(")  ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (eins != null && eins.Count > 0)
            {
                sql.Append("and EIN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            if (channels != null && channels.Count > 0)
            {
                sql.Append("and ServiceType").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and TPAParticipantId is null ");
            sql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append("' ");
            sql.Append("and CrossoverDate >= @").Append(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE).Append(" ");
           
            if (weeksToGoBackInHistory > 0)
            {
                sql.Append("and CrossoverDate >= DATEADD(WEEK,-@").Append(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY).Append(",GETDATE()) ");
            }


            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (channels != null && channels.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channels, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (eins != null && eins.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, eins, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_BASELINE_CROSSOVER_DATE, xoFilterBaselineDate, CXCDataAccess.Constants.DBTYPE_DATE));
            if (weeksToGoBackInHistory > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY, weeksToGoBackInHistory, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForDuplicates(string tpaId, string flag)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim set Processed = @").Append(ClaimConstants.SQL_PARAMETER_FLAG).Append(" ");
            sql.Append("where ServiceRecordNum in ");
                                                    sql.Append("( ");
                                                    sql.Append("select ServiceRecordNum ");
                                                    sql.Append("from claim ");
                                                    sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                    sql.Append("and ServiceRecordNum in ");
                                                                                sql.Append("( ");
                                                                                sql.Append("select distinct ServiceRecordNum ");
                                                                                sql.Append("from Claim ");
                                                                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                                sql.Append("and Processed is null ");
                                                                                sql.Append("and ReimbursementType='N' ");
                                                                                sql.Append(") ");
                                                    sql.Append("and ReimbursementType='N' ");
                                                    sql.Append("and Owner is null ");
                                                    sql.Append("group by ServiceRecordNum ");
                                                    sql.Append("having COUNT(id) > 1 ");
                                                    sql.Append(") ");
            sql.Append("and Processed is null ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG, flag, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;
           
        }


        public static SqlWithParameters UpdateEINBasedOnGroup(string sourceFileName, string tpaId, string carrierId = null, string serviceType = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set GroupId=EIN, EIN =  ");
                                                    sql.Append("(select EIN from GroupMap gm ");
                                                    sql.Append("where gm.TPAId=Claim.TPAId ");
                                                    sql.Append("and gm.CarrierId=Claim.CarrierId ");
                                                    sql.Append("and gm.GroupId=Claim.EIN) ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and xofilename='").Append(sourceFileName).Append("' ");
            sql.Append("and Processed is null ");
            sql.Append("and exists (select EIN from GroupMap gm ");
                            sql.Append("where gm.TPAId=Claim.TPAId ");
                            sql.Append("and gm.CarrierId=Claim.CarrierId ");
                            sql.Append("and gm.GroupId=Claim.EIN) ");
       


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

        
        public static SqlWithParameters ReverseGroupMapEIN(string sourceFileName, string tpaId, string carrierId = null, string serviceType = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set GroupId=EIN, EIN =  ");
                                                    sql.Append("(select Distinct GroupID from GroupMap gm ");
                                                    sql.Append("where gm.TPAId=Claim.TPAId ");
                                                    sql.Append("and gm.EIN=Claim.EIN) ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and XOFilename").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FILE_NAME));
            sql.Append("and Processed is null ");
            sql.Append("and exists (select GroupId from GroupMap gm ");
                        sql.Append("where gm.TPAId=Claim.TPAId ");
                        sql.Append("and gm.EIN = Claim.EIN) ");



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
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FILE_NAME, sourceFileName, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenDeleteSqlForMemberMap(string tpaId, string carrierId, IList<string> memberIds)
        {
            StringBuilder deleteSql = new StringBuilder();

            deleteSql.Append("delete from MemberMap ");
            deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            deleteSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (memberIds != null && memberIds.Count > 0)
            {
                deleteSql.Append("and MemberId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_MEMBER_ID));
            }


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = deleteSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (memberIds != null && memberIds.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_MEMBER_ID, memberIds, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenDeleteDuplicateMemberMapSql(string tpaId, string carrierId)
        {
            // delete rows with duplicate memberIds from MemberMap table
            StringBuilder sql = new StringBuilder();
            sql.Append("delete from MemberMap ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            sql.Append("and id not in ");
                                sql.Append("( ");
                                sql.Append("select max(id) FROM MemberMap ");
                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                                sql.Append("group by MemberId ");
                                sql.Append(") ");
                                

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
        



        public static SqlWithParameters UpdateEmployeeBasedOnEmployeeMemberId(string tpaId, string carrierId, string serviceType = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set PayorId=  ");
                                    sql.Append("(select distinct MemberSSN from MemberMap b  ");
                                    sql.Append("where b.TPAId=Claim.TPAId  ");
                                    sql.Append("and CarrierId='").Append(carrierId).Append("' ");
                                    sql.Append("and b.MemberId=Claim.SubscriberId),  ");

            sql.Append("EmployeeFirstName = case when (dbo.decryptValue(EmployeeFirstName)='' and dbo.decryptValue(EmployeeLastName)='') ");
                                                sql.Append("then (select distinct FirstName from MemberMap b  ");
                                                    sql.Append("where b.TPAId=Claim.TPAId  ");
                                                    sql.Append("and b.CarrierId=Claim.CarrierId ");
                                                    sql.Append("and b.MemberId=Claim.SubscriberId) ");
                                sql.Append("else EmployeeFirstName end, ");


            sql.Append("EmployeeMiddleName = case when ( dbo.decryptValue(EmployeeFirstName)='' and dbo.decryptValue(EmployeeLastName)='') ");
                                                sql.Append("then (select distinct MiddleName from MemberMap b  ");
                                                    sql.Append("where b.TPAId=Claim.TPAId  ");
                                                    sql.Append("and b.CarrierId=Claim.CarrierId ");
                                                    sql.Append("and b.MemberId=Claim.SubscriberId) ");
                                    sql.Append("else EmployeeMiddleName end, ");


            sql.Append("EmployeeLastName = case when ( dbo.decryptValue(EmployeeFirstName)='' and dbo.decryptValue(EmployeeLastName)='') ");
                                                sql.Append("then (select distinct LastName from MemberMap b  ");
                                                    sql.Append("where b.TPAId=Claim.TPAId  ");
                                                    sql.Append("and b.CarrierId=Claim.CarrierId ");
                                                    sql.Append("and b.MemberId=Claim.SubscriberId) ");
                                sql.Append("else EmployeeLastName end ");


            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("and Processed is null ");
            sql.Append("and dbo.decryptValue(PayorId)='' ");
            sql.Append("and exists (select MemberSSN from MemberMap b  ");
                        sql.Append("where b.TPAId=Claim.TPAId  ");
                        sql.Append("and b.CarrierId=Claim.CarrierId ");
                        sql.Append("and b.MemberId=Claim.SubscriberId) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        //This assumes that for a given EIN with a given TPAId, there will be participants from only CarrierId.
        //That is say for e.g. in TASC XOFilter, there will not be participants from one EIN under both BCBSIL and BCBSTX carriers
        public static SqlWithParameters UpdateCarrierIdBasedOnEIN(string tpaId, string carrierId = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set CarrierId=  ");
                                        sql.Append("(select distinct CarrierId from Participant b ");
                                        sql.Append("where b.SenderId=Claim.TPAId ");
                                        sql.Append("and b.EIN=Claim.EIN) ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            sql.Append("and Processed is null ");
            sql.Append("and exists (select CarrierId from Participant b ");
                            sql.Append("where b.SenderId=Claim.TPAId ");
                            sql.Append("and b.EIN=Claim.EIN) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForExceptionReport(string tpaId, int noOfDaysOfHistory, IList<String> processedFlags, IList<String> serviceTypes, IList<String> eins, IList<String> carrierIds)
        {
            StringBuilder selectSQL = new StringBuilder();

            selectSQL.Append("select a.ServiceType, a.CarrierId, a.EIN , ISNULL(b.Name,a.EIN) as Employer, a.Payorid, a.PatientFirstName, a.PatientLastName, a.TPAParticipantId, a.Processed ");
            selectSQL.Append("from ( ");
                                    selectSQL.Append("select distinct ServiceType, CarrierId, EIN, Payorid, PatientFirstName, PatientLastName,TPAParticipantId, Processed ");
                                    selectSQL.Append("from Claim ");
                                    selectSQL.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    if (carrierIds != null && carrierIds.Count > 0)
                                    {
                                        selectSQL.Append("and CarrierId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                                    }
                                    if (serviceTypes != null && serviceTypes.Count > 0)
                                    {
                                        selectSQL.Append("and ServiceType").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                                    }
                                    if (eins != null && eins.Count > 0)
                                    {
                                        selectSQL.Append("and EIN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_EIN));
                                    }
                                    selectSQL.Append("and CrossOverDate >= getdate()- @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS_OF_HISTORY).Append(" ");
                                    if (processedFlags != null && processedFlags.Count > 0)
                                    {
                                        selectSQL.Append("and Processed").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_FLAG));
                                    }
            selectSQL.Append(") a left join Employer b ");
            selectSQL.Append("on a.EIN=b.Id ");
            selectSQL.Append("order by ServiceType desc,CarrierId, EIN ");

          


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSQL.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (carrierIds != null && carrierIds.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierIds, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (serviceTypes != null && serviceTypes.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceTypes, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (eins != null && eins.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, eins, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS_OF_HISTORY, tpaId, CXCDataAccess.Constants.DBTYPE_INT));
            if (processedFlags != null && processedFlags.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG, processedFlags, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }

            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForClaims(string tpaId, string dateColumnName, DateTime reportDate, IList<String> processedFlags, IList<String> serviceTypes, IList<String> eins, IList<String> carrierIds)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder selectSQL = new StringBuilder();

            selectSQL.Append("select TPAParticipantId, PayorId, ");
            selectSQL.Append("PatientLastName, PatientFirstName, PatientMiddleName, PatientSuffix, PatientSSN, PatientId, DependencyCode, ");
            selectSQL.Append("ClaimNumber, ClaimRecordNum, ServiceType, ReimbursementType, CONVERT(varchar(10), ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), ServiceTo, 126) AS ServiceTo, Notes, ");
            selectSQL.Append("ProcedureCode,  CONVERT(varchar(10), CrossOverDate, 126) as CrossOverDate, ");
            selectSQL.Append("isnull(Copay,0)+ isnull(Deductible,0) + isnull(CoIns,0) +ISNULL(OverBeyond,0) + ISNULL(NotCovered,0) + ISNULL(TotalPatientLiability,0) as TotalPatientLiability, ");
            selectSQL.Append("isnull(Copay,0) as Copay, isnull(Deductible,0) as Deductible , isnull(CoIns,0) as CoIns, ISNULL(OverBeyond,0) as OverBeyond, ISNULL(NotCovered,0) as NotCovered, ");
            selectSQL.Append("AmtCharged, AmtAllowed, AmtPaid, ");
            selectSQL.Append("ProviderId, ProviderName, ProviderFirstName, ProviderLastName, ProviderAddress1, ProviderAddress2, ProviderCity, ProviderState, isnull(substring(ProviderZip,1,5),null) as ProviderZip, Provider, PayTheProvider, ");
            selectSQL.Append("DisallowedReasonCode, QME, QMECode, Processed, ");
            selectSQL.Append("EmployeeFirstName, EmployeeLastName, ReimbursementDate, ");
            selectSQL.Append("CarrierId, EIN, Id, InNetwork, Location ");
            selectSQL.Append("from Claim ");
            selectSQL.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (carrierIds != null && carrierIds.Count > 0)
            {
                selectSQL.Append("and CarrierId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (serviceTypes != null && serviceTypes.Count > 0)
            {
                selectSQL.Append("and ServiceType").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (eins != null && eins.Count > 0)
            {
                selectSQL.Append("and EIN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            selectSQL.Append("and Processed").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_FLAG));
            selectSQL.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            selectSQL.Append("order by TPAParticipantId, PatientLastName, PatientFirstName, ClaimNumber, ClaimRecordNum ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSQL.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (carrierIds != null && carrierIds.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierIds, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (serviceTypes != null && serviceTypes.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceTypes, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (eins != null && eins.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, eins, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (processedFlags != null && processedFlags.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG, processedFlags, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }

            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        
        }


        public static SqlWithParameters GenSelectSqlForClaims(string tpaId, IList<String> processedFlags)
        {
            StringBuilder sql = new StringBuilder();


            sql.Append("SELECT distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, a.ServiceType, a.ServiceCode, ");
            sql.Append("isnull(a.CoPay,0)+ isnull(a.CoIns,0) + isnull(a.Deductible,0) +ISNULL(a.OverBeyond,0) + ISNULL(a.NotCovered,0) + ISNULL(a.TotalPatientLiability,0) as TotalPatientLiability, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            sql.Append("a.PatientLastName, a.PatientSuffix, a.ProviderId, a.ProviderName, CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, CONVERT(varchar(10), a.ReimbursementDate, 126) AS ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, isnull(substring(a.ProviderZip,1,5),null) as ProviderZip, a.PayTheProvider, ");
            sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, a.Processed, ");
            sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.Name as EmployerName ");
            sql.Append("FROM Claim as a left join Employer as b ");
            sql.Append("ON b.Id = a.EIN ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("AND a.ProcessedDate is null  ");
            sql.Append("and a.Processed").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_FLAG));

            sql.Append(" ORDER BY ");
            sql.Append("TPAParticipantId, PatientLastName, PatientFirstName, ClaimNumber, ClaimRecordNum ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG, processedFlags, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenSelectSqlForClaimGenForTargetSystem(string tpaId, string targetSystem)
        {
            StringBuilder sql = new StringBuilder();


            sql.Append("SELECT distinct a.Id, a.FileTypeId, a.FileInstanceId, a.PlanId, a.GroupId, a.SubscriberId, a.CarrierId, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, a.ServiceType, a.ServiceCode, ");
            sql.Append("isnull(a.CoPay,0)+ isnull(a.CoIns,0) + isnull(a.Deductible,0) +ISNULL(a.OverBeyond,0) + ISNULL(a.NotCovered,0) + ISNULL(a.TotalPatientLiability,0) as TotalPatientLiability, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, a.OverBeyond, a.NotCovered, ");
            sql.Append("a.Notes, a.TPAId, a.TPAParticipantId, a.PatientId, a.PatientFirstName, a.PatientMiddleName, a.PatientSSN, ");
            sql.Append("a.PatientLastName, a.PatientSuffix, CONVERT(varchar(10), a.PatientDOB, 126) as PatientDOB, a.ProviderId, a.ProviderName, CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, a.ReimbursementType, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, ");
            sql.Append("a.PayorId, a.QME, a.QMECode, a.LOB, a.EIN, a.Program, a.ProcedureCode, CONVERT(varchar(10), a.ReimbursementDate, 126) AS ReimbursementDate, a.AmtCharged, a.AmtAllowed, a.AmtPaid, a.Provider, ");
            sql.Append("a.ProviderFirstName, a.ProviderLastName, a.ProviderAddress1, a.ProviderAddress2, a.ProviderCity, a.ProviderState, isnull(substring(a.ProviderZip,1,5),null) as ProviderZip, a.PayTheProvider, ");
            sql.Append("a.DisallowedReasonCode, a.TotalPatientLiabilityZD, a.Processed, a.TargetSystem, ");
            sql.Append("a.Location, a.InNetwork, a.DependencyCode, b.Name as EmployerName ");
            sql.Append("FROM Claim as a left join Employer as b ");
            sql.Append("ON b.Id = a.EIN ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("AND a.Processed ='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("AND a.ProcessedDate is null  ");
            sql.Append("and a.TargetSystem").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM));
            sql.Append("ORDER BY PAParticipantId, PatientLastName, PatientFirstName, ClaimNumber, ClaimRecordNum ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM, targetSystem, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetSelectSqlForCheckSumDetails(string tpaId, string carrierId, DateTime auditReportDate, string dateColumnName = null, string serviceType = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(auditReportDate, dateColumnName);

            StringBuilder sql = new StringBuilder("SELECT * from CheckSum ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            sql.Append("AND Type = 'Automated' ");
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);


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

            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GenUpdateProcessedSqlForMissingPayorIDInClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL  ");
            updateSql.Append("and isnull(PayorId,'')='' ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GenUpdateReversalAmountsFromNewClaim(string tpaId, string carrierId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim ");
            updateSql.Append("set Claim.Copay = -r.Copay, Claim.Deductible=-r.Deductible, Claim.CoIns=-r.CoIns, claim.OverBeyond=-r.OverBeyond,claim.NotCovered=-r.NotCovered, claim.TotalPatientLiability=-r.TotalPatientLiability ");
            updateSql.Append("from Claim a inner join ");
                                        updateSql.Append("( ");
                                        updateSql.Append("select  ServiceRecordNum, Copay, Deductible, CoIns, OverBeyond, NotCovered, TotalPatientLiability ");
                                        updateSql.Append("from Claim b ");
                                        updateSql.Append("where b.TPAId=a.TPAId ");
                                        updateSql.Append("and (b.ReimbursementType='N') ");
                                        updateSql.Append(") r ");
            updateSql.Append("on r.ServiceRecordNum=a.ServiceRecordNum ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            updateSql.Append("and a.Processed is null ");
            updateSql.Append("and a.ReimbursementType='R' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlToChangeToNewAndResetNoHistAdjustmentClaims(string tpaId, string carrierId, string serviceType = null)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set ReimbursementType='N', AdjustmentType='A', Processed=null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and ReimbursementType='A' ");
            updateSql.Append("and Processed='NOHIST' ");
            updateSql.Append("and ProcessedDate is null ");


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


        public static SqlWithParameters GenUpdateSqlToResetNoHistReversalClaims(string tpaId, string carrierId, string serviceType = null)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed=null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and ReimbursementType='R' ");
            updateSql.Append("and Processed='NOHIST' ");
            updateSql.Append("and ProcessedDate is null ");
            updateSql.Append("and exists ( ");
                        updateSql.Append("select * from Claim b "); 
                        updateSql.Append("where b.ServiceRecordNum = Claim.ServiceRecordNum ");
                        updateSql.Append("and b.ReimbursementType='N' "); 
                        updateSql.Append("and b.Processed is null ");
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

        
        public static SqlWithParameters GenSelectSqlForLH1Claims(string tpaId, string carrierId = null, string serviceType = null, string ein = null, string program = null)
        {
            StringBuilder selectSQL = new StringBuilder();

            selectSQL.Append("select c.Id, c.CarrierId, c.EIN, c.ServiceType, c.ReimbursementType, ");
            selectSQL.Append("c.TPAParticipantId, c.PayorId, c.EmployeeFirstName, c.EmployeeLastName, ");
            selectSQL.Append("c.PatientLastName, c.PatientFirstName, c.PatientMiddleName, c.PatientSSN, c.PatientId, c.DependencyCode, ");
            selectSQL.Append("case when isnull(c.HasDummyClaimLineNumber,'0')='1' then c.ClaimNumber else (c.ClaimNumber + c.ClaimRecordNum) end as ClaimNumber, ");
            selectSQL.Append("c.Processed, c.ProcessedDate, c.XOFileName, c.SourceFileDate, ");
            selectSQL.Append("convert(varchar(10), c.ServiceFrom, 126) as ServiceFrom, convert(varchar(10), c.ServiceTo, 126) as ServiceTo,  ");
            selectSQL.Append("convert(varchar(10), c.CrossOverDate, 126) as CrossOverDate, convert(varchar(10), c.ReimbursementDate, 126) as ReimbursementDate,");
            selectSQL.Append("isnull(c.Copay,0) as Copay, isnull(c.Deductible,0) as Deductible , isnull(c.CoIns,0) as CoIns,  isnull(c.TotalPatientLiability,0) as TotalPatientLiability, ");
            selectSQL.Append("c.ProviderName, c.ProviderFirstName, c.ProviderLastName, c.ProviderAddress1, c.ProviderAddress2, c.ProviderCity, c.ProviderState, c.ProviderZip, ");
            selectSQL.Append("c.RenderingProviderFirstName, c.RenderingProviderLastName, c.PayTheProvider, c.Payee, c.SourceClaimNumber, c.PlanId, e.ExpenseType,c.Program, c.typeofservice, c.IsSensitive ");
            selectSQL.Append("from Claim c ");
            selectSQL.Append("left join Eligibility e ");
                                        selectSQL.Append("on ( e.TPAId = c.TPAId   and e.CarrierId = c.CarrierId ");
                                              selectSQL.Append("and e.Channel = c.ServiceType and e.FilterType = 'EligibleExpense' ");
                                              selectSQL.Append("and e.PlanId = c.PlanId) ");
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
            if (!String.IsNullOrEmpty(program))
            {
                selectSQL.Append("and exists (select 1 from Client where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                        selectSQL.Append("and EIN = c.EIN ");
                                                        selectSQL.Append("and TargetSystem").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PROGRAM));
                selectSQL.Append(") ");
            }
            selectSQL.Append("and c.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            selectSQL.Append("and c.ClaimReceiptType = 'NOT DENIED' ");
            selectSQL.Append("order by c.claimnumber, c.ClaimRecordNum ");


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


        public static SqlWithParameters GenSelectSqlForLH1ClaimsForWEXInstance(string targetInstanceId, string tpaId, string carrierId = null, string serviceType = null, string ein = null)
        {
            StringBuilder selectSQL = new();

            selectSQL.Append("select c.Id, c.CarrierId, c.EIN, c.ServiceType, c.ReimbursementType, ");
            selectSQL.Append("c.TPAParticipantId, c.PayorId, c.EmployeeFirstName, c.EmployeeLastName, ");
            selectSQL.Append("c.PatientLastName, c.PatientFirstName, c.PatientMiddleName, c.PatientSSN, c.PatientId, c.DependencyCode, ");
            selectSQL.Append("case when isnull(c.HasDummyClaimLineNumber,'0')='1' then c.ClaimNumber else (c.ClaimNumber + c.ClaimRecordNum) end as ClaimNumber, ");
            selectSQL.Append("c.Processed, c.ProcessedDate, c.XOFileName, c.SourceFileDate, ");
            selectSQL.Append("convert(varchar(10), c.ServiceFrom, 126) ServiceFrom, convert(varchar(10), c.ServiceTo, 126) ServiceTo, ");
            selectSQL.Append("convert(varchar(10), c.CrossOverDate, 126) CrossOverDate, convert(varchar(10), c.ReimbursementDate, 126) ReimbursementDate,");
            selectSQL.Append("isnull(c.Copay,0) Copay, isnull(c.Deductible,0) Deductible , isnull(c.CoIns,0) CoIns,  isnull(c.TotalPatientLiability,0) TotalPatientLiability, ");
            selectSQL.Append("c.ProviderName, c.ProviderFirstName, c.ProviderLastName, c.ProviderAddress1, c.ProviderAddress2, c.ProviderCity, c.ProviderState, c.ProviderZip, ");
            selectSQL.Append("c.RenderingProviderFirstName, c.RenderingProviderLastName, c.PayTheProvider, c.Payee, c.SourceClaimNumber, c.PlanId, e.ExpenseType, c.Program, c.typeofservice, c.IsSensitive ");
            selectSQL.Append("from Claim c ");
            selectSQL.Append("left join Eligibility e ");
                                            selectSQL.Append("on ( e.TPAId = c.TPAId   and e.CarrierId = c.CarrierId ");
                                            selectSQL.Append("and e.Channel = c.ServiceType and e.FilterType = 'EligibleExpense' ");
                                            selectSQL.Append("and e.PlanId = c.PlanId) ");
            selectSQL.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSQL.Append("and c.TargetSystem").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM));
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
            selectSQL.Append("and c.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            selectSQL.Append("and c.ClaimReceiptType = 'NOT DENIED' ");
            selectSQL.Append("and by c.claimnumber, c.ClaimRecordNum ");


            SqlWithParameters sqlWithParameters = new()
            {
                Sql = selectSQL.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM, targetInstanceId, CXCDataAccess.Constants.DBTYPE_STRING));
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
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForClaimsIncludedInImportFile(string tpaId, string targetInstanceId, string carrierId = null, string serviceType = null, string ein = null)
        {
            StringBuilder updateSql = new();
            updateSql.Append("update Claim set  Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("', ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and TargetSystem").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM));
            if (!String.IsNullOrEmpty(carrierId))
            {
                updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                updateSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            updateSql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            updateSql.Append("and ClaimReceiptType = 'NOT DENIED' ");



            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM, targetInstanceId, CXCDataAccess.Constants.DBTYPE_STRING));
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
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSelectSqlForDistinctTargetInstances(string tpaId)
        {
            StringBuilder selectSql = new();
            selectSql.Append("select distinct TargetSystem ");
            selectSql.Append("from Eligibility ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and FilterType = 'Eligibility' ");

            SqlWithParameters sqlWithParameters = new()
            {
                Sql = selectSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlToResetProcessedClaimsForRegen(string tpaId, string carrierId, IList<String> claimNumbers, string serviceType = null)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            updateSql.Append(", ProcessedDate = null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("' ");
            updateSql.Append("and ClaimNumber").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CLAIM_NUMBER));



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_NUMBER, claimNumbers, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSqlForProcessedClaimsToBeReset(string tpaId, string carrierId, List<String> claimNumbers, string serviceType = null)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("select id from claim ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("' ");
            updateSql.Append("and ClaimNumber").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CLAIM_NUMBER));

             

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_NUMBER, claimNumbers, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetSqlToDeleteJobs()
        {
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = "delete from job ";
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSqlForJobs(string sysDatabaseName)
        {
          
            StringBuilder sql = new StringBuilder();

            sql.Append("select j.name as Name, s.freq_type, s.freq_interval,  s.freq_relative_interval, s.freq_recurrence_factor, ");
            sql.Append("REPLACE(REPLACE(RIGHT('0'+LTRIM(RIGHT(CONVERT(varchar, ");
            sql.Append("DATEADD(second, s.active_start_time%100,DATEADD(minute,s.active_start_time%10000/100,Dateadd(hour,s.active_start_time/10000,'19000101'))) ");
            sql.Append(",100),7)),7),'AM',' AM'),'PM',' PM') as 'At', s.enabled as Enabled ");
            sql.Append("from msdb..sysschedules s, msdb..sysjobschedules js , msdb..sysjobs j ");
            sql.Append("where js.schedule_id=s.schedule_id ");
            sql.Append("and j.job_id=js.job_id ");
            sql.Append("and s.owner_sid = ");
                            sql.Append("( ");
                            sql.Append("select owner_sid ");
                            sql.Append("from sys.databases  ");
                            sql.Append("where Name").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_NAME));
                            sql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NAME, sysDatabaseName, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateWithUniqueServiceLineNumSqlForClaims(string sourceFileName, string tpaId, string carrierId, string serviceType = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("with ClaimLineSeq(Id,  Seq) ");
            updateSql.Append("as ");
                                updateSql.Append("( ");
                                updateSql.Append("select Id,  ROW_NUMBER() over ( partition by ClaimNumber order by Id) ");
                                updateSql.Append("from Claim ");
                                updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and CarrierId ").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                                if (!String.IsNullOrEmpty(serviceType))
                                {
                                    updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                                }
                                updateSql.Append("and XOFileName").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FILE_NAME));
                                updateSql.Append(") ");
            updateSql.Append("update Claim ");
            updateSql.Append("set ClaimRecordNum = ");
                                    updateSql.Append("right('00'+ cast( cast (d.Seq as int) ");
                                    updateSql.Append("+ isnull(cast ( ( select MAX(b.ClaimRecordNum) ");
                                                        updateSql.Append("from Claim b ");
                                                        updateSql.Append("where b.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                        updateSql.Append("and b.CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                                                        if (!String.IsNullOrEmpty(serviceType))
                                                        {
                                                            updateSql.Append("and b.ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                                                        }
                                                        updateSql.Append("and b.ClaimNumber= c.ClaimNumber ");
                                                        updateSql.Append("and B.XOFileName").Append(GetParameterizedNotEqualsClause(ClaimConstants.SQL_PARAMETER_FILE_NAME));
                                                        updateSql.Append(") as int), 0) as varchar),3) ");
            updateSql.Append("from Claim as c ");
            updateSql.Append("join ClaimLineSeq as d on c.Id = d.Id ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FILE_NAME, sourceFileName, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        #region Alerts

        public static SqlWithParameters GetExpectedCarrierFeedsSql(string tpaId, string carrierId, DateTime crossoverDate, string serviceType = null, string ein = null)
        {
            StringBuilder selectSQL = new ();

            selectSQL.Append("select distinct Pattern, Carrierid, ServiceType from Monitor ");
            selectSQL.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                selectSQL.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                selectSQL.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                selectSQL.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            selectSQL.Append("and ( (WeekFlag is not null and WeekFlag = (datePart(wk, @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(") % 2)) or WeekFlag is null ) ");
            selectSQL.Append("and ( (DayOfWeek is not null and DayOfWeek = datePart(weekday, @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(")) or DayOfWeek is null ) ");
            selectSQL.Append("and ( (DayOfMonth is not null ");
                    selectSQL.Append("and dateFromParts(datePart(year, @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append("), datePart(month, @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append("), DayOfMonth) <= @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(" ");
                    selectSQL.Append("and ((datePart(wk, dateFromParts(datePart(year,@").Append(ClaimConstants.SQL_PARAMETER_DATE).Append("), datePart(month, @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append("), DayOfMonth)) = datePart(wk,  @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(")) ");
                    selectSQL.Append("and (datePart(year, dateFromParts(datePart(year, @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append("), datePart(month, @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append("), DayOfMonth)) = datePart(year,  @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append("))) ");
            selectSQL.Append(") or DayOfMonth is null) ");

            SqlWithParameters sqlWithParameters = new ();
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
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, crossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetMissingCarrierFeedsSql(string tpaId, string carrierId, DateTime crossoverDate, string serviceType = null, string ein = null)
        {
            SqlWithParameters sqlWithParameters = GetExpectedCarrierFeedsSql(tpaId, carrierId, crossoverDate, serviceType, ein);
            StringBuilder selectSQL = new StringBuilder(sqlWithParameters.Sql);
            selectSQL.Append("and not exists ( ");
            selectSQL.Append("select * from Feed ");
            selectSQL.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSQL.Append("and CarrierId = Monitor.CarrierId ");
            selectSQL.Append("and (Channel = Monitor.ServiceType or Monitor.ServiceType is null) ");
            if (!String.IsNullOrEmpty(ein))
            {
                selectSQL.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            selectSQL.Append("and Name like '%' + Monitor.Pattern + '%' ");
            selectSQL.Append("and ( datepart(wk, CrossOverDate) = datepart(wk, @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(") and datepart(year, CrossOverDate) = datepart(year, @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(") )");
            selectSQL.Append(") ");
            selectSQL.Append("order by Pattern ");


            sqlWithParameters.Sql = selectSQL.ToString();
            return sqlWithParameters;
        }
        #endregion


        #region P2P

        public static SqlWithParameters GetP2PStatusUpdateToSentToTPASql(string tpaId, IList<int> claimIds)
        {
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();

            if (claimIds != null && claimIds.Count > 0)
            {
                StringBuilder updateSql = new StringBuilder();
                updateSql.Append("update Claim set ");
                updateSql.Append("P2PStatus = '").Append(ClaimConstants.CLAIM_P2PSTATUS_SENT_TO_TPA_FOR_APPROVAL).Append("', ");
                updateSql.Append("P2PLastProcessedDate = getDate() ");
                updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CLAIM_ID));
                updateSql.Append("and Payee is not null ");
                updateSql.Append("and ((P2PStatus is null) OR (P2PStatus <>  '").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append("' )) ");

                sqlWithParameters.Sql = updateSql.ToString();
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, claimIds, CXCDataAccess.Constants.DBTYPE_INT, true));
            }
          
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForNewProvidersInClaims(string tpaId = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select distinct ProviderId as TaxId, ");
            sql.Append("case ");
            sql.Append("when isnull(ProviderName,'')='' ");
                sql.Append("then ProviderFirstName ");
                sql.Append("else null ");
            sql.Append("end FirstName, ");
            sql.Append("case ");
            sql.Append("when isnull(ProviderName,'')='' ");
                sql.Append("then ProviderLastName ");
                sql.Append("else ProviderName ");
            sql.Append("end LastName, ");
            sql.Append("providerzip as Zip ");
            sql.Append("from Claim ");
            sql.Append("where P2PStatus ='").Append(ClaimConstants.CLAIM_P2PSTATUS_SENT_TO_TPA_FOR_APPROVAL).Append("' ");
            sql.Append("and not exists ( ");
            sql.Append("select * from Provider ");
                            sql.Append("where TaxId=Claim.ProviderId ");
                            sql.Append("and isnull(FirstName,'')=isnull(Claim.ProviderFirstName,'') and isnull(LastName,'')=isnull(Claim.ProviderLastName,'') "); 
                            sql.Append("and Zip=Claim.ProviderZip ");
            sql.Append(") ");
            if (!String.IsNullOrEmpty(tpaId))
            {
                sql.Append("and TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            }



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            if (!String.IsNullOrEmpty(tpaId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GetFeedCountSql(string fileName, string type = null, string tpaId = null, string carrierId = null, string channel = null)
        {

            StringBuilder sql = new StringBuilder();
            sql.Append("select Count(*) as Count ");
            sql.Append("from Feed ");
            sql.Append("where Name").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FILE_NAME));
            if (!String.IsNullOrEmpty(tpaId))
            {
                sql.Append("and TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            }
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                sql.Append("and Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(type))
            {
                sql.Append("and Type").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TYPE));
            }

          

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FILE_NAME, fileName, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(tpaId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(type))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TYPE, type, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenUpdateProcessedSqlFoZeroAmtTPAApprovedClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Approval set Status = '").Append(ClaimConstants.CLAIM_P2PSTATUS_ZERO_AMOUNT).Append("' ");
            updateSql.Append(", LastProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_PENDING).Append("' ");
            updateSql.Append("and ( isnull(TPAApprovedAmt,0)=0 )  ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForDuplicateTPAApprovedClaims(string tpaId, string carrierId = null, string channel = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Approval set Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_DUPLICATE).Append("', LastProcessedDate=getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                updateSql.Append("and Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_PENDING).Append("' ");
            updateSql.Append("and exists (select * from Approval a2 ");
                        updateSql.Append("where Approval.XOClaimId=a2.XOClaimId "); 
                        updateSql.Append("and Approval.ExpenseCategory =a2.ExpenseCategory "); 
                        updateSql.Append("and Approval.ExpenseType=a2.ExpenseType ");  
                        updateSql.Append("and Approval.TPAApprovalId!=a2.TPAApprovalId) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForInvalidTPAApprovedClaims(string tpaId, string carrierId = null, string channel = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Approval set Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_NO_MATCH).Append("', LastProcessedDate=getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                updateSql.Append("and Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_PENDING).Append("' ");
            updateSql.Append("and not exists (select * from Claim c2 where c2.TPAId=Approval.TPAId and c2.Id=Approval.XOClaimId  ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForValidTPAApprovedClaims(string tpaId, string carrierId = null, string channel = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Approval set Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("', LastProcessedDate=getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                updateSql.Append("and Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            updateSql.Append("and Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_PENDING).Append("' ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForTPAApprovalsForNotReadyClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Approval Set ");
            updateSql.Append("Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_CLAIM_NOT_READY).Append("' , LastProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("' ");
            updateSql.Append("and exists ( ");
                        updateSql.Append("select * from Claim c where c.Id = Approval.XOClaimId ");
                        updateSql.Append("and ( ");
                            updateSql.Append("c.P2PStatus not in (");
                                                updateSql.Append("'").Append(ClaimConstants.CLAIM_P2PSTATUS_SENT_TO_TPA_FOR_APPROVAL).Append("', ");
                                                updateSql.Append("'").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append("', ");
                                                updateSql.Append("'").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append("' ");
                                                updateSql.Append(") ");
                            updateSql.Append(") ");
                        updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForTPAApprovedAmtForMatchingClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim Set TPAApprovedAmt=  ");
                                    updateSql.Append("(select sum(TPAApprovedAmt) from Approval a where a.XOClaimId = Claim.Id and a.Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("'), ");
            updateSql.Append("TotalTPAApprovedAmt=  isnull(TotalTPAApprovedAmt,0) + ");
                                    updateSql.Append("(select sum(TPAApprovedAmt) from Approval a where a.XOClaimId = Claim.Id and a.Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("'), ");
            updateSql.Append("P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_TPA_APPROVED).Append("' , P2PLastProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ( ");
                                    updateSql.Append("P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_SENT_TO_TPA_FOR_APPROVAL).Append("' ");
                                    updateSql.Append("or P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append("' ");
                                    updateSql.Append("or P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append("' ");
            updateSql.Append(") ");
            updateSql.Append("and exists (select * from Approval a where a.XOClaimId = Claim.Id and a.Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("') ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlClaimsWithMultipleApprovals(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select count(*) as Count ");
            sql.Append("from Claim ");
            sql.Append("where TPAId ").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and P2PStatus ='").Append(ClaimConstants.CLAIM_P2PSTATUS_TPA_APPROVED).Append("' ");
            sql.Append("and TotalTPAApprovedAmt > TPAApprovedAmt ");
            sql.Append("and P2PLastProcessedDate > CONVERT(varchar(10), getDate() , 126) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenUpdateProcessedSqlForMatchedTPAApprovedClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Approval Set ");
            updateSql.Append("Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append("' , LastProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("' ");
            updateSql.Append("and exists (select * from Claim c where c.Id = Approval.XOClaimId and c.P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_TPA_APPROVED).Append("') and LastProcessedDate>CAST(GETDATE() AS DATE) ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForDuplicateProviders()
        {

            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Provider set Status= '").Append(ClaimConstants.CLAIM_P2PSTATUS_DUPLICATE).Append("', LastUpdatedDate=getdate() ");
            updateSql.Append("where Status= '").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("' ");
            updateSql.Append("and exists ( ");
                        updateSql.Append("select * from Provider p2 ");
                        updateSql.Append("where p2.Status= '").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("' ");
                        updateSql.Append("and p2.ProviderId!=Provider.ProviderId ");
                        updateSql.Append("and ( ");
                                    updateSql.Append("p2.TaxId=Provider.TaxId ");
                                    updateSql.Append("or (p2.FirstName = Provider.FirstName and p2.LastName = Provider.LastName and p2.Zip = Provider.Zip) ");
                        updateSql.Append(") ");

            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateBillingProviderCodeSqlForClaims(string tpaId, string currentStatus)
        {

            StringBuilder updateSql = new StringBuilder();
            
            updateSql.Append("update claim set BillingProviderId= ");
                                                updateSql.Append("( select distinct ProviderId from Provider ");
                                                updateSql.Append("where ( TaxId= claim.ProviderId ");
                                                        updateSql.Append("or (FirstName= claim.ProviderFirstName and LastName= claim.ProviderLastName and Zip=claim.ProviderZip) ");
                                                        updateSql.Append(") ");
                                                updateSql.Append("and Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("' ");
                                                updateSql.Append("), ");
            updateSql.Append("P2PLastProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and P2PStatus").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT));
            updateSql.Append("and isnull(BillingProviderId,'0')='0' ");
            updateSql.Append("and ProviderId is not null ");
            updateSql.Append("and exists ( ");
                                        updateSql.Append("select * from Provider ");
                                        updateSql.Append("where ( TaxId= claim.ProviderId ");
                                                        updateSql.Append("or (FirstName= claim.ProviderFirstName and LastName= claim.ProviderLastName and Zip=claim.ProviderZip) ");
                                                        updateSql.Append(") ");
                                        updateSql.Append("and status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("' ");
                                        updateSql.Append(") ");

 

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT, currentStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForValidProvider(string tpaId, string currentStatus)
        {

            StringBuilder updateSql = new StringBuilder();
            
            updateSql.Append("update claim set ");
            updateSql.Append("P2PStatus = '").Append(ClaimConstants.CLAIM_P2PSTATUS_VALID_PROVIDER).Append("', ");
            updateSql.Append("P2PLastProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and P2PStatus").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT));
            updateSql.Append("and isnull(BillingProviderId,'0')!='0' ");
         

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT, currentStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForInvalidProvider(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set ");
            updateSql.Append("P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_INVALID_PROVIDER).Append("' , P2PLastProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and P2PStatus ='").Append(ClaimConstants.CLAIM_P2PSTATUS_TPA_APPROVED).Append("' ");
            updateSql.Append("and isnull(BillingProviderId,'0')='0' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForCanBeInvoiced(string tpaId, string currentStatus)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set ");
            updateSql.Append("P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_CAN_BE_INVOICED).Append("' , P2PLastProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and P2PStatus").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT));
            updateSql.Append("and exists ( ");
                            updateSql.Append("select * from Provider b ");
                            updateSql.Append("where b. ProviderId = Claim.BillingProviderId ");
                            updateSql.Append("and b. FaxNumber is not null ");
                            updateSql.Append("and b.Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("' ");
                            updateSql.Append(")");




            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT, currentStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForMissingProviderFax(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set ");
            updateSql.Append("P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_NO_PROVIDER_FAX).Append("' , P2PLastProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and P2PStatus ='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALID_PROVIDER).Append("' ");
            updateSql.Append("and not exists ( ");
                            updateSql.Append("select * from Provider b ");
                            updateSql.Append("where b.ProviderId = Claim.BillingProviderId ");
                            updateSql.Append("and b. FaxNumber is not null ");
                            updateSql.Append("and b.Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append("' ");
                            updateSql.Append(")");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForPayer(string tpaId, string payerId = null)
        {
            StringBuilder sql = new StringBuilder();
            
            sql.Append("SELECT * ");
            sql.Append("from Payer ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(payerId))
            {
                sql.Append("and PayerId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PAYER_ID));
            }
          


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(payerId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PAYER_ID, payerId, CXCDataAccess.Constants.DBTYPE_INT));
            }
            return sqlWithParameters;

        }


        public static SqlWithParameters GenSelectSqlForClaimsForInvoicing(string tpaId = null)
        {
            StringBuilder sql = new StringBuilder();


            sql.Append("SELECT Id, ProviderId, BillingProviderId, TPAApprovedAmt ");
            sql.Append("from Claim ");
            sql.Append("where P2PStatus = '").Append(ClaimConstants.CLAIM_P2PSTATUS_CAN_BE_INVOICED).Append("' ");
            if (!String.IsNullOrEmpty(tpaId))
            {
                sql.Append("and TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            }
            sql.Append("ORDER BY ");
            sql.Append("ProviderId, BillingProviderId ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            if (!String.IsNullOrEmpty(tpaId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateInvoiceLineIdSqlForClaim(string tpaId, int claimId, int invoiceLineId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set InvoiceLineId = @").Append(ClaimConstants.SQL_PARAMETER_INVOICE_LINE_ID).Append(", ");
            updateSql.Append("P2PStatus = '").Append(ClaimConstants.CLAIM_P2PSTATUS_INVOICE_GENERATED).Append("', ");
            updateSql.Append("P2PLastProcessedDate=getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CLAIM_ID));
            updateSql.Append("and P2PStatus ='").Append(ClaimConstants.CLAIM_P2PSTATUS_CAN_BE_INVOICED).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, claimId, CXCDataAccess.Constants.DBTYPE_INT));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_INVOICE_LINE_ID, invoiceLineId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForPendingInvoices(string tpaId = null)
        {
            StringBuilder sql = new StringBuilder();


            sql.Append("SELECT i.InvoiceId, i.PayerId, i.MerchantCode, i.InvoiceDate, i.TotalAmt, i.Status, i.ProviderId, ");
            sql.Append("il.InvoiceLineId, il.TPAId, il.Amt ");
            sql.Append("from Invoice i right join InvoiceLine il on il.InvoiceId = i.InvoiceId  ");
            sql.Append("where i.Status = '").Append(ClaimConstants.CLAIM_P2PSTATUS_PENDING).Append("' ");
            if (!String.IsNullOrEmpty(tpaId))
            {
                sql.Append("and TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            }

            sql.Append("ORDER BY ");
            sql.Append("InvoiceId, InvoiceLineId ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            if (!String.IsNullOrEmpty(tpaId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateStatusSqlForInvoice(int invoiceId, string newStatus, string currentStatus = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Invoice set Status = @").Append(ClaimConstants.SQL_PARAMETER_STATUS_NEW).Append(" ");
            updateSql.Append(", LastUpdatedDate=getDate() ");
            updateSql.Append("where InvoiceId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_INVOICE_ID));
            if (!String.IsNullOrEmpty(currentStatus))
            {
                updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT));
            }

            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_NEW, newStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_INVOICE_ID, invoiceId, CXCDataAccess.Constants.DBTYPE_INT));
            if (!String.IsNullOrEmpty(currentStatus))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT, currentStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateStatusSqlCardIssuedClaims(string tpaId, List<int> invoiceLineIds, string currentStatus = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append("', ");
            updateSql.Append("P2PLastProcessedDate=getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_INVOICE_ID));
            updateSql.Append("and InvoiceLineId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_INVOICE_LINE_ID));
            if (!String.IsNullOrEmpty(currentStatus))
            {
                updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT));
            }


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_INVOICE_LINE_ID, invoiceLineIds, CXCDataAccess.Constants.DBTYPE_STRING, true));
            if (!String.IsNullOrEmpty(currentStatus))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT, currentStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenSelectSqlForClaimsToHPay(string tpaId, string carrierId = null, string serviceType = null, string ein = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select Id, CONVERT(varchar(10), Crossoverdate, 126) AS Crossoverdate , c.Tpaid, Carrierid, Servicetype, ClaimNumber, ClaimRecordNum, SourceClaimNumber, CONVERT(varchar(10), ServiceFrom, 126) AS ServiceFrom , ProcedureCode, ");
            sql.Append("PayorId, EmployeeFirstName, EmployeeLastName, ");
            sql.Append("PatientSSN, PatientFirstName, PatientMiddleName, PatientLastName, ");
            sql.Append("AmtAllowed, AmtPaid,Copay, Deductible,CoIns, TPAApprovedAmt, c.ProviderId,ProviderName, ProviderFirstName, ProviderLastName, ");
            sql.Append("ProviderAddress1, ProviderAddress2, ProviderCity, ProviderState,ProviderZip, ");
            sql.Append("dbo.DecryptValue(p.CardNumber) CardNumber, p.CardVendorRequestId,  CONVERT(varchar(10), p.CardIssuedDate, 126) AS CardIssuedDate, ");
            sql.Append("CASE ");
                sql.Append("WHEN Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_CANCELED).Append("' ");
                sql.Append("THEN '1' ");
                sql.Append("ELSE '0' ");
            sql.Append("END as PaymentCanceled ");
            sql.Append("from Claim c left join InvoiceLine il on il.ClaimId=c.id ");
            sql.Append("left join Payment p on p.InvoiceId=il.InvoiceId ");
            sql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            sql.Append("and P2PStatus ='").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append("' ");
            sql.Append("order by  tpaid, carrierid,ServiceRecordNum ");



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
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GetP2PStatusUpdateToPostedToHPaySql(string tpaId, ICollection<int> claimIds)
        {
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();

            if (claimIds != null && claimIds.Count > 0)
            {
                StringBuilder updateSql = new StringBuilder();
                updateSql.Append("update Claim set ");
                updateSql.Append("P2PStatus = '").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append("', ");
                updateSql.Append("P2PLastProcessedDate = getDate() ");
                updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_INVOICE_ID));
                updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_INVOICE_LINE_ID));
                updateSql.Append("and P2PStatus").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT));
                        

                sqlWithParameters.Sql = updateSql.ToString();
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, claimIds, CXCDataAccess.Constants.DBTYPE_INT, true));

            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForPendingPayments(string tpaId = null, string ein = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select p.*, bp.FirstName, bp.LastName, bp.FaxNumber, bp.TaxId as ProviderTaxId, bp.MerchantCode, ");
            sql.Append("bp.Address1, bp.Address2, bp.City, bp.State, bp.Zip ");
            sql.Append("from Payment p left join Provider bp on p.ProviderId = bp.ProviderId  ");
            sql.Append("where p.Status = '").Append(ClaimConstants.CLAIM_P2PSTATUS_PENDING).Append("' ");
            if (!String.IsNullOrEmpty(tpaId))
            {
                sql.Append("and p.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sql.Append("and bp.TaxId in ( ");
                                        sql.Append("select distinct providerid from Claim  c  ");
                                        sql.Append("where c.P2PStatus ='CARDISSUED' ");
                                        if (!String.IsNullOrEmpty(tpaId))
                                        {
                                            sql.Append("and c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        }
                                        sql.Append("and c.EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
                                        
                sql.Append(") ");
            }
            sql.Append("and bp.status='VALIDATED' ");
            sql.Append("ORDER BY ");
            sql.Append("p.PaymentId ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            if (!String.IsNullOrEmpty(tpaId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectClaimsSqlForPayment(string tpaId, int paymentId)
        {
            StringBuilder sql = new StringBuilder();
                      
            sql.Append("select cast( ");
                        sql.Append("case ");
                            sql.Append("when isnull(HasDummyClaimLineNumber,'0')='1' ");
                                sql.Append("then c.ClaimNumber  ");
                            sql.Append("else convert(nvarchar(50),c.ClaimNumber)+ convert(nvarchar(5),c.ClaimRecordNum) ");
                        sql.Append("end ");
            sql.Append("as nvarchar) as EOBNumber, ");
            sql.Append("c.ServiceFrom, c.CrossoverDate, ");
            sql.Append("dbo.DecryptValue(c.EmployeeFirstName) EmployeeFirstName, dbo.DecryptValue(c.EmployeeLastName) EmployeeLastName, dbo.DecryptValue(c.PayorId) ParticipantSSN, ");
            sql.Append("dbo.DecryptValue(c.PatientFirstName) PatientFirstName, dbo.DecryptValue(c.PatientLastName) PatientLastName, dbo.DecryptValue(c.PatientSSN) PatientSSN, ");
            sql.Append("c.RenderingProviderFirstName, c.RenderingProviderLastName, ");
            sql.Append("isnull(c.Deductible,0) + isnull(c.Coins,0) SubmittedAmt, c.TPAApprovedAmt, ");
            sql.Append("a.DiscountAmt, a.DeniedAmt, ");
            sql.Append("c.ProviderAddress1, c.ProviderAddress2, c.ProviderCity, c.ProviderState, c.ProviderZip ");
            sql.Append("from Claim c ");
            sql.Append("inner join InvoiceLine il on il.InvoiceLineId=c.InvoiceLineId ");
            sql.Append("left join ( select XOClaimId, sum(DiscountAmt) DiscountAmt, sum(DeniedAmt) DeniedAmt ");
                        sql.Append("from Approval ");
                        sql.Append("where Status = '").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append("' ");
                        sql.Append("group by XOClaimId ");
                        sql.Append(") a on a.XOClaimId = c.Id ");
            sql.Append("left join Provider bp on (bp.ProviderId=c.BillingProviderId and bp.IsActive='1') ");
            sql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and c.P2PStatus ='").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append("' ");
            sql.Append("and c. InvoiceLineId in ( ");
                                sql.Append("select distinct InvoiceLineId ");
                                sql.Append("from InvoiceLine ");
                                sql.Append("where InvoiceId in ( ");
                                            sql.Append("select distinct InvoiceId ");
                                            sql.Append("from Payment ");
                                            sql.Append("where PaymentId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PAYMENT_ID));
                                            sql.Append(") ");
            sql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PAYMENT_ID, paymentId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateStatusSqlForPayment(int paymentId, string newStatus, string currentStatus = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Payment set Status = @").Append(ClaimConstants.SQL_PARAMETER_STATUS_NEW).Append(" ");
            updateSql.Append(", LastUpdatedDate=getDate() ");
            updateSql.Append("where PaymentId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PAYMENT_ID));
            if (!String.IsNullOrEmpty(currentStatus))
            {
                updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT));
            }


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_NEW, newStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PAYMENT_ID, paymentId, CXCDataAccess.Constants.DBTYPE_INT));
            if (!String.IsNullOrEmpty(currentStatus))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT, currentStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForPendingFaxes()
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT * from Fax ");
            sql.Append("where Status = '").Append(ClaimConstants.CLAIM_P2PSTATUS_PENDING).Append("' ");
            sql.Append("ORDER BY ");
            sql.Append("FaxId ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateStatusSqlForFax(int faxId, string newStatus, string statusCode, string currentStatus = null)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Fax set Status = @").Append(ClaimConstants.SQL_PARAMETER_STATUS_NEW).Append(" ");
            updateSql.Append("StatusCode =  @").Append(ClaimConstants.SQL_PARAMETER_STATUS_CODE).Append(" ");
            updateSql.Append(", LastUpdatedDate=getDate() ");
            updateSql.Append("where FaxId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FAX_ID));
            if (!String.IsNullOrEmpty(currentStatus))
            {
                updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT));
            }


          
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_NEW, newStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_CODE, statusCode, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FAX_ID, faxId, CXCDataAccess.Constants.DBTYPE_INT));
            if (!String.IsNullOrEmpty(currentStatus))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT, currentStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForPaymentReconciliation(string tpaId, DateTime paymentCollectedStartDate, DateTime paymentCollectedEndDate)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select p.PaymentId, a.TPAReferenceNumber,  il.Amt as PaymentAmt, convert(varchar(10), p.CardIssuedDate, 126) as CardIssuedDate , convert(varchar(10), p.PaymentCollectedDate, 126) as PaymentCollectedDate, ");
            sql.Append("CAST( ");
                    sql.Append("CASE ");
                    sql.Append("WHEN isnull(HasDummyClaimLineNumber,'0')='1' ");
                    sql.Append("THEN c.ClaimNumber  ");
                    sql.Append("ELSE Convert(nvarchar(50),c.ClaimNumber)+ Convert(nvarchar(5),c.ClaimRecordNum) ");
                    sql.Append("END AS nvarchar ");
            sql.Append(") as EOBNumber, ");
            sql.Append("(isnull(c.Copay,0) + isnull(c.Deductible,0) + isnull(c.Coins,0)) as ClaimAmount, ");
            sql.Append("a.ExpenseCategory, c.ProviderFirstName, c.ProviderLastName, c.Id ");
            sql.Append("from Payment p ");
            sql.Append("left join InvoiceLine il on il.InvoiceId= p.InvoiceId ");
            sql.Append("left join Claim c on c.InvoiceLineId= il.InvoiceLineId ");
            sql.Append("left join Approval a on a.XOClaimId= c.Id ");
            sql.Append("where p.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and p.Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_PAYMENT_COLLECTED).Append("' ");
            sql.Append("and p.PaymentCollectedDate >= @").Append(ClaimConstants.SQL_PARAMETER_DATE_START).Append(" ");
            sql.Append("and p.PaymentCollectedDate < @").Append(ClaimConstants.SQL_PARAMETER_DATE_END).Append(" ");
            sql.Append("and c.P2PStatus in ( ");
                                    sql.Append("'").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append("', ");
                                    sql.Append("'").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append("') ");
            sql.Append("and a.Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append("' ");

           


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE_START, paymentCollectedStartDate, CXCDataAccess.Constants.DBTYPE_DATE));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE_END, paymentCollectedEndDate.AddDays(1), CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;

        }

        
        public static SqlWithParameters GenUpdateProcessedSqlForReconciledApprovals(string tpaId, DateTime paymentCollectedStartDate, DateTime paymentCollectedEndDate)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Approval set Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_RECONCILED).Append("', LastProcessedDate = getdate() ");
            sql.Append("where Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append("' ");
            sql.Append("and xoclaimid in ( select Id from Claim c ");
                                sql.Append("where c.Id = approval.XOClaimId ");
                                sql.Append("and c.P2PStatus='").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append("' ");
                                sql.Append("and c.InvoiceLineId in (select InvoiceLineId from InvoiceLine il ");
                                sql.Append("where il.InvoiceId in ( ");
                                        sql.Append("select InvoiceId ");
                                        sql.Append("from Payment p ");
                                        sql.Append("where p.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        sql.Append("and p.Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_PAYMENT_COLLECTED).Append("' ");
                                        sql.Append("and p.PaymentCollectedDate >= @").Append(ClaimConstants.SQL_PARAMETER_DATE_START).Append(" ");
                                        sql.Append("and p.PaymentCollectedDate < @").Append(ClaimConstants.SQL_PARAMETER_DATE_END).Append(" ");
                                        sql.Append(") ");
                                sql.Append(") ");
            sql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE_START, paymentCollectedStartDate, CXCDataAccess.Constants.DBTYPE_DATE));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE_END, paymentCollectedEndDate.AddDays(1), CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForReconciledPayments(string tpaId, DateTime paymentCollectedStartDate, DateTime paymentCollectedEndDate)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Payment set Status ='").Append(ClaimConstants.CLAIM_P2PSTATUS_RECONCILED).Append("', LastUpdatedDate = getdate() ");
            sql.Append("where p.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Status='").Append(ClaimConstants.CLAIM_P2PSTATUS_PAYMENT_COLLECTED).Append("' ");
            sql.Append("and PaymentCollectedDate >= @").Append(ClaimConstants.SQL_PARAMETER_DATE_START).Append(" ");
            sql.Append("and PaymentCollectedDate < @").Append(ClaimConstants.SQL_PARAMETER_DATE_END).Append(" ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE_START, paymentCollectedStartDate, CXCDataAccess.Constants.DBTYPE_DATE));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE_END, paymentCollectedEndDate.AddDays(1), CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForProviders()
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select ProviderId, TaxId, NPI, FirstName, LastName, Zip, ContactName, ContactNumber, ContactEmailId, FaxNumber,  Status, LastUpdatedDate ");
            sql.Append("from Provider ");
            sql.Append("order by TaxId, FirstName, LastName, Zip ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            return sqlWithParameters;

        }


        public static SqlWithParameters GetUpdateProcessedSqlForPostedPayments(string newStatus, string currentStatus, string merchantLogId, DateTime postingDate, string referenceNumber)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Payment set Status='").Append(newStatus).Append("', LastUpdatedDate=getdate(), ");
                                    updateSql.Append("Note ='").Append(referenceNumber).Append("', ");
                                    updateSql.Append("PaymentCollectedDate = @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(" ");
            updateSql.Append("where CardVendorRequestId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_MERTCHANT_LOG_ID));
            updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT));
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_REFERENCE_NUMBER, referenceNumber, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_MERTCHANT_LOG_ID, merchantLogId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_CURRENT, currentStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS_NEW, newStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, postingDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetProviderPaySummaryCount(string tpaId, DateTime crossoverDate)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append("select 1,'Approvals' as AppliesTo, p.Type, COUNT(*) as Count ");
            sql.Append("from Approval a left join p2pstatus p on p.Name=a.Status and p.AppliesTo='TPAApprovedClaim' ");
            sql.Append("where a.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and a.CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
            sql.Append("group by p.Type ");


            sql.Append("union ");

            sql.Append("select 2, 'Claims', p.Type, COUNT(*) ");
            sql.Append("from Claim  c left join p2pstatus p on p.Name=c.P2PStatus and p.AppliesTo='Claim' ");
            sql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and c.id IN  ( select xoclaimid from Approval ");
                            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
                            sql.Append(") ");
            sql.Append("group by p.Type ");


            sql.Append("union ");


            sql.Append("select 3, 'Payments', s.Type, COUNT(*) ");
            sql.Append("from Payment p left join p2pstatus s on s.Name=p.Status and s.AppliesTo='Payment' ");
            sql.Append("where p.InvoiceId in ( ");
                                sql.Append("select distinct InvoiceId from InvoiceLine ");
                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                sql.Append("and InvoiceLineId in (select InvoiceLineId from Claim "); 
                                                        sql.Append("where id in (select xoclaimid from Approval ");
                                                                        sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                        sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
                                                                        sql.Append(") ");
                                                        sql.Append(") ");
                                sql.Append(") ");
            sql.Append("group by s.Type ");


            sql.Append("union ");

            
            sql.Append("select 4,'Faxes', s.Type, COUNT(*) ");
            sql.Append("from Fax f left join p2pstatus s on s.Name=f.Status and s.AppliesTo='Fax' ");
            sql.Append("where f.PaymentId in ( select distinct PaymentId from Payment p ");
                                sql.Append("where p.InvoiceId in ( ");
                                                    sql.Append("select distinct InvoiceId from InvoiceLine ");
                                                    sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                    sql.Append("and InvoiceLineId in (select InvoiceLineId from Claim ");
                                                                            sql.Append("where id in (select xoclaimid from Approval ");
                                                                                            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                                            sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
                                                                                            sql.Append(") ");
                                                                            sql.Append(") ");
                                                    sql.Append(") ");
                                sql.Append(") ");
            sql.Append("group by s.Type ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, crossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetProviderPayApprovalCount(string tpaId, DateTime crossoverDate)
        {

            StringBuilder sql = new StringBuilder();
            sql.Append("select case p.Type ");
                                sql.Append("when 'Filtered' then 1 ");
                                sql.Append("when 'InProcess' then 2 ");
                                sql.Append("when 'Complete' then 3 ");
                                sql.Append("when 'Manual' then 4 ");
                                sql.Append("else 'Error' "); 
            sql.Append("end, ");
            sql.Append("p.Type, a.Status, COUNT(*) as Count ");
            sql.Append("from approval a left join p2pstatus p on (p.Name=a.Status and p.AppliesTo='TPAApprovedClaim') ");
            sql.Append("where a.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and a.CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
            sql.Append("and a.Status in (select name from P2PStatus p where AppliesTo='TPAApprovedClaim' ) ");
            sql.Append("group by p.Type, a.Status ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, crossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetProviderPayClaimCount(string tpaId, DateTime crossoverDate)
        {

            StringBuilder sql = new StringBuilder();
            sql.Append("select case p.Type ");
            sql.Append("when 'Filtered' then 1 ");
            sql.Append("when 'InProcess' then 2 ");
            sql.Append("when 'Complete' then 3 ");
            sql.Append("when 'Manual' then 4 ");
            sql.Append("else 'Error' ");
            sql.Append("end, ");

            sql.Append("p.Type, c.P2PStatus, COUNT(*) as Count ");
            sql.Append("from Claim  c left join p2pstatus p on (p.Name=c.P2PStatus and p.AppliesTo='Claim') ");
            sql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and c.id IN  ( select xoclaimid from Approval ");
                                    sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
                                    sql.Append(") ");
            sql.Append("and c.P2PStatus in (select name from P2PStatus p where AppliesTo='Claim' ) ");
            sql.Append("group by p.type, c.P2PStatus ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, crossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetProviderPayPaymentCount(string tpaId, DateTime crossoverDate)
        {

            StringBuilder sql = new StringBuilder();
            sql.Append("select case s.Type ");
            sql.Append("when 'Filtered' then 1 ");
            sql.Append("when 'InProcess' then 2 ");
            sql.Append("when 'Complete' then 3 ");
            sql.Append("when 'Manual' then 4 ");
            sql.Append("else 'Error' ");
            sql.Append("end, ");

            sql.Append("s.Type, p.Status, COUNT(*) as Count ");
            sql.Append("from Payment p left join p2pstatus s on (s.Name=p.Status and s.AppliesTo='Payment') ");
            sql.Append("where p.InvoiceId in ( ");
			                    sql.Append("select distinct InvoiceId from InvoiceLine ");
                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
			                    sql.Append("and InvoiceLineId in (select InvoiceLineId from Claim "); 
                                                        sql.Append("where id in (select XOClaimId from Approval ");
                                                                        sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                        sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
                                                                        sql.Append(") ");
			                                            sql.Append(") ");													
			sql.Append(") ");
            sql.Append("and p.Status in (select name from P2PStatus p where AppliesTo='Payment' ) ");		
            sql.Append("group by s.Type, p.Status ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, crossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetProviderPayFaxCount(string tpaId, DateTime crossoverDate)
        {

            StringBuilder sql = new StringBuilder();
            sql.Append("select case s.Type ");
            sql.Append("when 'Filtered' then 1 ");
            sql.Append("when 'InProcess' then 2 ");
            sql.Append("when 'Complete' then 3 ");
            sql.Append("when 'Manual' then 4 ");
            sql.Append("else 'Error' ");
            sql.Append("end, ");

            sql.Append("s.Type, f.Status, COUNT(*) as Count ");
            sql.Append("from Fax f left join p2pstatus s on (s.Name=f.Status and s.AppliesTo='Fax') ");
            sql.Append("where f.PaymentId in ( select distinct PaymentId from Payment p ");
			                        sql.Append("where p.InvoiceId in ( ");
			                                            sql.Append("select distinct InvoiceId from InvoiceLine ");
                                                        sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
			                                            sql.Append("and InvoiceLineId in (select InvoiceLineId from Claim "); 
                                                                                sql.Append("where id in (select xoclaimid from Approval ");
                                                                                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                                                sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
                                                                                                sql.Append(") ");
                                                                                sql.Append(") ");	
                                                        sql.Append(") ");										
            sql.Append(") ");
            sql.Append("and f.Status in (select name from P2PStatus p where AppliesTo='Fax' ) ");
            sql.Append("group by s.Type, f.Status ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, crossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetApprovalFeedsProcessed(string tpaId, DateTime crossoverDate)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select distinct Name from Feed ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
            sql.Append("and Type ='ApprovedAmount' ");
            sql.Append("order by Name ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, crossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetApprovalAmount(string tpaId, DateTime crossoverDate)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select 1, 'Total Approved Amount' as Metric, sum(isnull(TPAApprovedAmt,0)) as Amt from Approval ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
                                                                                              
            
            sql.Append("union ");

            sql.Append("select 2, 'Total Paid Amount' as Metric, sum(isnull(PaymentAmt,0)) as Amount ");
            sql.Append("from Payment p left join p2pstatus s on (s.Name=p.Status and s.AppliesTo='Payment') ");
            sql.Append("where p.InvoiceId in ( ");
                                sql.Append("select distinct InvoiceId from InvoiceLine ");
                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                sql.Append("and InvoiceLineId in (select InvoiceLineId from Claim ");
                                                                sql.Append("where id in (select XOClaimId from Approval ");
                                                                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                                sql.Append("and CrossoverDate").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
                                                                                              
                                                                sql.Append(") ");
                                sql.Append(") ");
            sql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, crossoverDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }

                
        public static SqlWithParameters GenInsertInvoiceSql(Invoice invoice)
        {
            StringBuilder insertSql = new StringBuilder();

            insertSql.Append("insert into Invoice(PayerId, MerchantCode, InvoiceDate, TotalAmt, Status, ProviderId) values ( ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_PAYER_ID).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_MERTCHANT_CODE).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_AMOUNT).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_STATUS).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_PROVIDER_ID).Append(" ");
            insertSql.Append(") ");

       

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = insertSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PAYER_ID, invoice.PayerId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_MERTCHANT_CODE, invoice.MerchantCode, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, invoice.InvoiceDate, CXCDataAccess.Constants.DBTYPE_DATE));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_AMOUNT, invoice.TotalAmt, CXCDataAccess.Constants.DBTYPE_MONEY));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, invoice.Status, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PROVIDER_ID, invoice.ProviderId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenInsertInvoiceLineSql(InvoiceLine invoiceLine)
        {
            StringBuilder insertSql = new StringBuilder();

            insertSql.Append("insert into InvoiceLine(InvoiceId, TPAId, Amt, ClaimId) values (");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_INVOICE_ID).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_TPA_ID).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_AMOUNT).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_CLAIM_ID).Append(" ");
            insertSql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = insertSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_INVOICE_ID, invoiceLine.InvoiceId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, invoiceLine.TPAId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_AMOUNT, invoiceLine.Amt, CXCDataAccess.Constants.DBTYPE_MONEY));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, invoiceLine.ClaimId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenInsertPaymentSql(Payment payment)
        {
            StringBuilder insertSql = new StringBuilder();

            insertSql.Append("insert into Payment(InvoiceId, CardNumber,  CardSecurityCode, CardExpirationDate, EmailPIN, PaymentAmt, CardIssuedDate, Status, ProviderId, CardVendorRequestId, tpaId) values ( ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_INVOICE_ID).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_CARD_NUMBER).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_SECURITY_CODE).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_DATE_EXPIRATION).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_PIN).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_AMOUNT).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_DATE_ISSUED).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_STATUS).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_PROVIDER_ID).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_REQUEST_ID).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_TPA_ID).Append(" ");
            insertSql.Append(") ");
            
          
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = insertSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_INVOICE_ID, payment.InvoiceId, CXCDataAccess.Constants.DBTYPE_INT));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARD_NUMBER, payment.InvoiceId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SECURITY_CODE, payment.CardSecurityCode, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE_EXPIRATION, payment.CardExpirationDate, CXCDataAccess.Constants.DBTYPE_DATE));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PIN, payment.EmailPIN, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_AMOUNT, payment.PaymentAmt, CXCDataAccess.Constants.DBTYPE_MONEY));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE_ISSUED, payment.CardIssuedDate, CXCDataAccess.Constants.DBTYPE_DATE));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, payment.Status, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PROVIDER_ID, payment.ProviderId, CXCDataAccess.Constants.DBTYPE_INT));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_REQUEST_ID, payment.CardVendorRequestId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, payment.TPAId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenInsertFaxSql(Fax fax)
        {
            StringBuilder insertSql = new StringBuilder();

            insertSql.Append("insert into Fax(PaymentId, FaxServerName,  Date, TransactionId, Status) values ( ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_PAYMENT_ID).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_SERVER_NAME).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID).Append(", ");
            insertSql.Append("@").Append(ClaimConstants.SQL_PARAMETER_STATUS).Append(", ");
            insertSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = insertSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PAYMENT_ID, fax.PaymentId, CXCDataAccess.Constants.DBTYPE_INT));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVER_NAME, fax.FaxServerName, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, fax.Date, CXCDataAccess.Constants.DBTYPE_DATE));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, fax.TransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, fax.Status, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        #endregion P2P



        protected static string GetParameterizedEqualsClause(string sqlParameterName)
        {
            StringBuilder equalsClause = new StringBuilder(" = ");
            equalsClause.Append("@").Append(sqlParameterName).Append(" ");
            return equalsClause.ToString();
        }


        protected static string GetParameterizedNotEqualsClause(string sqlParameterName)
        {
            StringBuilder equalsClause = new StringBuilder(" != ");
            equalsClause.Append("@").Append(sqlParameterName).Append(" ");
            return equalsClause.ToString();
        }
        

        protected static string GetParameterizedInClause(string sqlParameterName)
        {
            StringBuilder inClause = new StringBuilder(" in (  ");
            inClause.Append("@").Append(sqlParameterName);
            inClause.Append(" ) ");
            return inClause.ToString();
        }

        
        protected static string GetParameterizedNotInClause(string sqlParameterName)
        {
            StringBuilder inClause = new StringBuilder(" not in (  ");
            inClause.Append("@").Append(sqlParameterName);
            inClause.Append(" ) ");
            return inClause.ToString();
        }

        
        protected static string GetParameterizedInClauseForFilteredClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder(" in ( SELECT distinct Name from Flag ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and AppliesTo = 'Claim' ");
            sql.Append("and Type = 'Filtered' ");

            sql.Append("union ");

            sql.Append("select distinct Name from Flag ");
            sql.Append("where TPAId ='CXC' ");
            sql.Append("and AppliesTo = 'Claim' ");
            sql.Append("and Type = 'Filtered' ");
            sql.Append("and Name not in ( ");
                            sql.Append("select distinct Name from Flag ");
                            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            sql.Append("and AppliesTo = 'Claim' ");
                            sql.Append("and Type != 'Filtered') )  ");

            return sql.ToString();
        }


        protected static string GetParameterizedInClauseForManualClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder(" in ( select distinct Name from Flag ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and AppliesTo = 'Claim' ");
            sql.Append("and Type = 'Manual' ");

            sql.Append("union ");

            sql.Append("select distinct Name from Flag ");
            sql.Append("where TPAId ='CXC' ");
            sql.Append("and AppliesTo = 'Claim' ");
            sql.Append("and Type = 'Manual' ");
            sql.Append("and Name not in ( ");
                                sql.Append("select distinct Name from Flag ");
                                        sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        sql.Append("and AppliesTo = 'Claim' ");
                                        sql.Append("and Type != 'Manual' ");
            sql.Append(") ) ");

            return sql.ToString();

        }


        protected static SqlWithParameters GetParameterizedSqlForFlags(string tpaId, string appliesTo, string flagType)
        {

            StringBuilder sql = new StringBuilder(" ( select distinct Name from Flag ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and AppliesTo").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_APPLIES_TO));
            sql.Append("and Type").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FLAG_TYPE));
            

            sql.Append("union ");

            sql.Append("select distinct Name from Flag ");
            sql.Append("where TPAId ='CXC' ");
            sql.Append("and AppliesTo").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_APPLIES_TO));
            sql.Append("and Type").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FLAG_TYPE));
            sql.Append("and Name not in ( ");
                                sql.Append("select distinct Name from Flag ");
                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                sql.Append("and AppliesTo").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_APPLIES_TO));
                                sql.Append("and Type").Append(GetParameterizedNotEqualsClause(ClaimConstants.SQL_PARAMETER_FLAG_TYPE));
                                sql.Append(") ");
            sql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_APPLIES_TO, appliesTo, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FLAG_TYPE, flagType, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        protected static SqlWithParameters GetParameterizedSqlForReportDate(DateTime date, string dateColumnName = null)
        {
            if (String.IsNullOrEmpty(dateColumnName))
            {
                dateColumnName = CoreConstants.DBCOLUMN_CROSSOVER_DATE;
            }

            StringBuilder dateClause = new StringBuilder(" convert(date,").Append(dateColumnName).Append(") = @").Append(ClaimConstants.SQL_PARAMETER_DATE).Append(" ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = dateClause.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, date, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForOutputFolderName(string tpaId, string cycleName, string cycleState)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select CycleEndPoint ");
            sql.Append("from LifeCycle ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CycleName").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CYCLE_NAME));
            sql.Append("and CycleState").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CYCLE_STATE));


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CYCLE_NAME, cycleName, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CYCLE_STATE, cycleState, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

        //Note: This assumes that ExpenseBasedCoverage, if applicable for the TPA, is already run
        public static SqlWithParameters GenUpdateProcessedSqlForNonDiscountedCopayClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update Claim set Processed='").Append(ClaimConstants.CLAIM_PROCESSED_PROVIDER_NO_DISCOUNT).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Processed='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and ServiceType='").Append(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH).Append("' ");
            sql.Append("and isnull(Copay,0) > 0  and Copay not in ");
                    sql.Append("( ");
                        sql.Append("select distinct copay from DiscountedCopay dc ");
                        sql.Append("where dc.TPAId = Claim.TPAId ");
                        sql.Append("and dc.CarrierId = Claim.CarrierId ");
                        sql.Append("and dc.EIN = Claim.EIN ");
                        sql.Append("and dc.Channel = Claim.ServiceType   ");                
                    sql.Append(") ");
            sql.Append("and exists ");
                    sql.Append("( ");
                        sql.Append("select 1 from DiscountedCopay dc1 ");
                        sql.Append("where dc1.TPAId=Claim.TPAId ");
                        sql.Append("and dc1.CarrierId=Claim.CarrierId ");
                        sql.Append("and dc1.EIN = Claim.EIN ");
                        sql.Append("and dc1.Channel = Claim.ServiceType ");
                        sql.Append("and dc1.FlagNonDiscountedCopay = 1 ");
                    sql.Append(") ");
            sql.Append("and (isnull(OrgCopay,0) = 0 or OrgCopay = Copay )"); //This is bcos TPA may or may not use Expense based coverage check
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        //Note: This assumes that ExpenseBasedCoverage, if applicable for the TPA, is already run
        public static SqlWithParameters GenUpdateProcessedSqlForNonDiscountedProvidersClaims(string tpaId)
        {
	
	        StringBuilder sql = new StringBuilder();
            sql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_PROVIDER_NO_DISCOUNT).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Processed='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and ServiceType='").Append(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH).Append("' ");
            sql.Append("and isnull(Copay,0) > 0 ");
            sql.Append("and (isnull(Claim.OrgCopay,0) = 0 or Claim.OrgCopay = Claim.Copay )"); //This is bcos TPA may or may not use Expense based coverage check
            sql.Append("and Providerid not in (select Ltrim(Rtrim(m.n.value('.[1]', 'varchar(20)'))) "); //This outer query converts the list of providers stored(comma separated format) in Providers column in DiscountedCopay table into  row format
	       										           sql.Append("as ProviderId "); 
														           sql.Append("from   (select cast('<Root><RowData>'  + Replace(ProviderIds, ',', '</RowData><RowData>') + '</RowData></Root>' as XML) as x "); 
																	          sql.Append("from  ");
                                                                              sql.Append("(select distinct isnull(providers,'') AS ProviderIds "); 
																		        sql.Append("from  discountedcopay dc ");
                                                                                sql.Append("where dc.tpaid = Claim.TPAId ");
                                                                                sql.Append("and dc.Carrierid = Claim.CarrierId ");
                                                                                sql.Append("and dc.EIN = Claim.EIN ");                                                                                
                                                                                sql.Append("and dc.Channel = Claim.ServiceType ");
                                                                                sql.Append("and dc.Copay = Claim.Copay ");
                                                                                sql.Append("and dc.Flagnondiscountedproviders = 1 ");
																		        sql.Append(" )ListOfProviderIds ");
															                    sql.Append(")t "); 
															        sql.Append(" cross apply x.nodes('/Root/RowData')m(n) ");
										        sql.Append(" ) ");      
	        sql.Append("and exists ");
	        sql.Append("( ");
                sql.Append("select 1 from DiscountedCopay dc1 ");
	            sql.Append("where dc1.TPAId=Claim.TPAId ");
                sql.Append("and dc1.CarrierId=Claim.CarrierId ");
                sql.Append("and dc1.EIN =Claim.EIN ");                
                sql.Append("and dc1.Channel = Claim.ServiceType ");
                sql.Append("and dc1.Copay = Claim.Copay ");
                sql.Append("and dc1.FlagNonDiscountedProviders=1 ");
	        sql.Append(") ");
	 
	        SqlWithParameters sqlWithParameters = new SqlWithParameters();
	        sqlWithParameters.Sql = sql.ToString();
	        sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING)); 
	        return sqlWithParameters;
 
        }


        public static SqlWithParameters GenUpdateDiscountedCopayInClaims(string tpaId)
        {
	
             StringBuilder sql = new StringBuilder();
             sql.Append("update Claim set Copay = (select DiscountedCopay from DiscountedCopay dc ");
                                             sql.Append("where dc.TPAId=Claim.TPAId ");
                                             sql.Append("and dc.CarrierId=Claim.CarrierId ");
                                             sql.Append("and dc.EIN = Claim.EIN ");
                                             sql.Append("and dc.Channel = Claim.ServiceType ");  
                                             sql.Append("and dc.Copay=Claim.Copay ");
                                             sql.Append("and (isnull(Claim.OrgCopay,0) = 0 or Claim.OrgCopay = Claim.Copay )"); //This is bcos TPA may or may not use Expense based coverage check
                                             sql.Append("and ( ");
                                                sql.Append("   (dc.Providers is not null ");
                                                     sql.Append("and  Claim.Providerid   in (select Ltrim(Rtrim(m.n.value('.[1]', 'varchar(20)'))) as ProviderId  "); 
                                                                     sql.Append("from (select cast('<Root><RowData>'  + Replace(ProviderIds, ',', '</RowData><RowData>') + '</RowData></Root>' as XML) as x "); 
                                                                               sql.Append("from "); 
                                                                                  sql.Append("(select distinct isnull(providers,'') AS ProviderIds "); 
                                                                                    sql.Append("from   discountedcopay dc "); 
																		                sql.Append("where  dc.TPAId = Claim.TPAId "); 
                                                                                    sql.Append("and dc.Carrierid = Claim.Carrierid "); 
                                                                                    sql.Append("and dc.EIN = Claim.EIN "); 
                                                                                    sql.Append("and dc.Channel = Claim.ServiceType ");
                                                                                    sql.Append("and dc.Copay = Claim.Copay ");                                                                                    
                                                                                    sql.Append(")ListOfProviderIds ");
                                                                                sql.Append(")t "); 
                                                                        sql.Append("cross apply x.nodes('/Root/RowData')m(n) ");
                                                                        sql.Append(") ");
                                                        sql.Append(") ");
                                                        sql.Append("or ");
                                                        sql.Append("dc.Providers is null ");
                                             sql.Append(") "); 
                                       sql.Append(") "); 
             sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
             sql.Append("and Processed='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
             sql.Append("and ServiceType='").Append(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH).Append("' ");
             sql.Append("and exists ");
             sql.Append("( ");
                sql.Append("select 1 from DiscountedCopay dc1 ");
                    sql.Append("where dc1.TPAId=Claim.TPAId ");  
                    sql.Append("and dc1.CarrierId=Claim.CarrierId ");
                    sql.Append("and dc1.EIN =Claim.EIN ");
                    sql.Append("and dc1.Channel = Claim.ServiceType ");
                    sql.Append("and dc1.Copay=Claim.Copay ");
            sql.Append(") ");

             SqlWithParameters sqlWithParameters = new SqlWithParameters();
	          sqlWithParameters.Sql = sql.ToString();
	          sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING)); 
	          return sqlWithParameters;
        }
 
        public static SqlWithParameters GenSelectSqlForMetricData(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_PARTICIPANTS).Append("' Name, count(distinct(SubscriberSSN)) Value, year(getDate()) Year ");
            sql.Append("from Eligibility ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and FilterType = 'Eligibility' ");
            sql.Append("group by TPAId ");

            sql.Append("union ");

            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_TPA_EMPLOYERS).Append("' Name, count(distinct(EmployerCode)) Value, year(getDate()) Year ");
            sql.Append("from Eligibility ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and FilterType = 'Eligibility' ");
            sql.Append("group by TPAId ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GenUpdateIsLatestSqlForMetricData(string tpaId)
        {
             StringBuilder updateSql = new StringBuilder();
             updateSql.Append("update Metric set IsLatest = 0 ");
             updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));


             SqlWithParameters sqlWithParameters = new SqlWithParameters();
             sqlWithParameters.Sql = updateSql.ToString();
             sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
             return sqlWithParameters;
        }

        public static SqlWithParameters GenUpdateStatusSqlForFeed(string tpaId,string fileName,string Status)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Feed set Status = '").Append(Status).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and  Name").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_NAME));

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
          
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NAME, fileName, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
    }

}

