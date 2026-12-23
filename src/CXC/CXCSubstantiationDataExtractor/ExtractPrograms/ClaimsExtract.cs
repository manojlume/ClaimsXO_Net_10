using CXCDataAccess.Source.Implementation;
using CXCSubstantiationDataExtractor.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using log4net;
using CXCSubstantiationDataExtractor.Utility.CustomException;

namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class ClaimsExtract
    {
        private readonly string _lastExtractDateTimeStr;
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(ClaimsExtract));
        private long _sourceCount;
        private long _targetCount;

        public long SourceCount
        {

            get { return _sourceCount; }
            set { _sourceCount = value; }
        }

        public long TargetCount
        {
            get { return _targetCount; }
            set { _targetCount = value; }
        }

        public ClaimsExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, DateTime? lastCompleteExtractDateTime, string tpaId)
        {
            _tpaId = tpaId;
            _lastExtractDateTimeStr = Helper.ConvertToString(lastCompleteExtractDateTime);
            _sourceDBDataAccessor = sourceDBDataAccessor;
            _targetDBDataAccessor = targetDBDataAccessor;
            _configurationHelper = configurationHelper;
        }

        public long Run(string targetTableName)
        {
            long insertCount = 0;
            long totalClaimsInsertCount = 0;            
            List<Tuple<int, int>> idRangeForClaims;
            List<Tuple<int, int>> idRangeForConsolidatedClaims;
            
                #region Delete Data from target which has been updated at source since lastExtractDate
                if (!string.IsNullOrEmpty(_lastExtractDateTimeStr))
                {
                    DataTable dtSourceIdsForClaimsUpdatedSinceLastExtractDate = GetDataTable(_sourceDBDataAccessor, SQLSource.GetIdsForClaimsUpdatedSinceLastExtractDateSql(_lastExtractDateTimeStr, _tpaId));
                    Helper.AddMessageToLog(log, String.Concat("No. of records retrieved from Claim table in source: ", Helper.GetRowsCount(dtSourceIdsForClaimsUpdatedSinceLastExtractDate)));
                       

                    DataTable dtSourceIdsForConsolidatedClaimsUpdatedSinceLastExtractDate = GetDataTable(_sourceDBDataAccessor, SQLSource.GetIdsForConsolidatedClaimsUpdatedSinceLastExtractDateSql(_lastExtractDateTimeStr, _tpaId));
                    Helper.AddMessageToLog(log, String.Concat("No. of records retrieved from ConsolidatedClaim table in source: ", Helper.GetRowsCount(dtSourceIdsForConsolidatedClaimsUpdatedSinceLastExtractDate)));
                   

                    if ((dtSourceIdsForClaimsUpdatedSinceLastExtractDate.Rows.Count > 0 || dtSourceIdsForConsolidatedClaimsUpdatedSinceLastExtractDate.Rows.Count > 0) )
                    {

                    ICollection<string> sourceTableNames = new HashSet<string>();                     
                    sourceTableNames.Add(Constants.SOURCE_TBL_CLAIM);
                    sourceTableNames.Add(Constants.SOURCE_TBL_CONSOLIDATED_CLAIM);
                    if (!Helper.IsLastExtractErroneous(_targetDBDataAccessor, log, sourceTableNames, _tpaId))   
                        {
                            DeleteClaimsDataFromTargetWhichHasBeenUpdatedAtSource(dtSourceIdsForClaimsUpdatedSinceLastExtractDate, dtSourceIdsForConsolidatedClaimsUpdatedSinceLastExtractDate, targetTableName);
                        }
                    }
                    else
                    {
                        Helper.AddMessageToLog(log, "No source Claim or ConsolidatedClaim have not been updated since last extract date");
                        return insertCount;
                    }

                    idRangeForClaims = GetIdRangeForBatchRetrieval(dtSourceIdsForClaimsUpdatedSinceLastExtractDate, Constants.SOURCE_TBL_CLAIM);
                    idRangeForConsolidatedClaims = GetIdRangeForBatchRetrieval(dtSourceIdsForConsolidatedClaimsUpdatedSinceLastExtractDate, Constants.SOURCE_TBL_CONSOLIDATED_CLAIM);                   
                }
                else
                {             
                    //This is for the initial run. We shouldnt be retrieving all the Ids at once as the query might time-out due to huge data. 
                    //Therefore We should be relying on the min and max ids so as to get the Batch ranges.
                    DataTable dtSourceMaxMinIdFromClaim = GetDataTable(_sourceDBDataAccessor, SQLSource.GetMaxAndMinIdfromClaimSql( _tpaId));
                    Dictionary<string, int> minMaxIdsForClaimTable = GetMinMaxIdForClaims(dtSourceMaxMinIdFromClaim);
                    Helper.AddMessageToLog(log, String.Concat("Source Claim Min ID : " + minMaxIdsForClaimTable[Constants.KEY_MIN_ID] + " , Max ID : "  + minMaxIdsForClaimTable[Constants.KEY_MAX_ID]));
                    
                    DataTable dtSourceMaxMinIdFromConsolidatedClaim = GetDataTable(_sourceDBDataAccessor, SQLSource.GetMaxAndMinIdfromConsolidatedClaimSql( _tpaId));
                    Dictionary<string, int> minMaxIdsForConsolidatedClaimTable = GetMinMaxIdForClaims(dtSourceMaxMinIdFromConsolidatedClaim);
                    Helper.AddMessageToLog(log, String.Concat("Source ConsolidatedClaim Min ID : " + minMaxIdsForConsolidatedClaimTable[Constants.KEY_MIN_ID] + " , Max ID : " + minMaxIdsForConsolidatedClaimTable[Constants.KEY_MAX_ID]));

                    idRangeForClaims = GetIdRangeForBatchRetrieval(minMaxIdsForClaimTable, Constants.SOURCE_TBL_CLAIM);
                    idRangeForConsolidatedClaims = GetIdRangeForBatchRetrieval(minMaxIdsForConsolidatedClaimTable, Constants.SOURCE_TBL_CONSOLIDATED_CLAIM);
                } 

                #endregion

                totalClaimsInsertCount = InsertClaimsData(targetTableName, idRangeForClaims, idRangeForConsolidatedClaims);
                Helper.AddMessageToLog(log, String.Concat("Total No. of rows inserted/updated in ", targetTableName, " table in target: " + totalClaimsInsertCount));

                //Check if source counts match with target count, throw an exception with an email if they dont match and come out
                if (!CountsMatch())
                {
                //Get the configuration ( to continue To Extract Next Entity If Claims Count  Match or not)
                bool ContinueToExtractNextEntityIfClaimsCountNotMatch = Convert.ToBoolean(_configurationHelper.GetValue(Constants.CONFIG_CONTINUE_TO_EXTRACT_NEXT_ENTITY_IF_CLAIMS_COUNT_NOT_MATCH));


                if (!ContinueToExtractNextEntityIfClaimsCountNotMatch)
                    {                    
                        throw new CXCSubstantiationDataExtractor.Utility.CustomException.CountsDoNotMatchException(new CXCExceptionContext { EntityName = Constants.TBL_CLAIM,CountInSourceDB= SourceCount, CountInTargetDB=TargetCount });
                    }
                }
            
            return totalClaimsInsertCount;
        }


        private long InsertClaimsData(string targetTableName, List<Tuple<int, int>> listOfIdRangeForClaim, List<Tuple<int, int>> listOfIdRangeForConsolidatedClaim)
        {
            long totalClaimsInsertCount=0;
            long insertCount=0;
            

            if (listOfIdRangeForClaim.Count > 0)
            {
                Helper.AddMessageToLog(log, "Extracting data from source Claim table... ");
                insertCount = ExtractClaimsFromSource(CXCSubstantiationDataExtractor.Constants.SOURCE_TBL_CLAIM, targetTableName, listOfIdRangeForClaim);
                totalClaimsInsertCount += insertCount;
            }
            else
            {
                Helper.AddMessageToLog(log, "There is no data to be extracted from source Claim table. ");
            }


           
            if (listOfIdRangeForConsolidatedClaim.Count > 0)
            {
                Helper.AddMessageToLog(log, "Extracting data from source ConsolidatedClaim table... ");
                insertCount = ExtractClaimsFromSource(CXCSubstantiationDataExtractor.Constants.SOURCE_TBL_CONSOLIDATED_CLAIM, targetTableName, listOfIdRangeForConsolidatedClaim);
                totalClaimsInsertCount += insertCount;
            }
            else
            {
                Helper.AddMessageToLog(log, "There is no data to be extracted from source ConsolidatedClaim table.");
            }
            return totalClaimsInsertCount;
        }

         
        private Dictionary<string, int> GetMinMaxIdForClaims(DataTable dtSourceMaxMinIdClaims)
        {
            Dictionary<string, int> minMaxIds = new Dictionary<string, int>();

            if (dtSourceMaxMinIdClaims != null && dtSourceMaxMinIdClaims.Rows.Count > 0)
            {
                minMaxIds.Add(Constants.KEY_MIN_ID, Convert.ToInt32(dtSourceMaxMinIdClaims.Rows[0][0]));
                minMaxIds.Add(Constants.KEY_MAX_ID, Convert.ToInt32(dtSourceMaxMinIdClaims.Rows[0][1]));
             }
            return minMaxIds;

        }


        private bool CountsMatch()
        {
            
            DataTable dtSourceClaimsCount = GetDataTable(_sourceDBDataAccessor, SQLSource.GetClaimCountForAudit(_tpaId, forSourceDB: true));
            SourceCount = Helper.GetCount(dtSourceClaimsCount);
            Helper.AddMessageToLog(log, String.Concat("Source DB Claims Count : " + SourceCount));

            DataTable dtTargetClaimsCount = GetDataTable(_targetDBDataAccessor, SQLSource.GetClaimCountForAudit(_tpaId));
            TargetCount = Helper.GetCount(dtTargetClaimsCount);
            Helper.AddMessageToLog(log, String.Concat("Target DB Claims Count : " + TargetCount));

            if (SourceCount == TargetCount)
            {
                Helper.AddMessageToLog(log, "Source DB Claims count MATCHES with Target DB Claims Count.");
                return true;
            }
            else
            {
                Helper.AddMessageToLog(log, "Source DB Claims count DOES NOT MATCH with Target DB Claims Count.", isErrorMsg: true);
                Helper.AddMessageToLog(log, "Check if there are any rows were deleted in source but not reflected in target.", isErrorMsg: true);
                return false;
            }
            
        }


        private void RenameColumns(DataTable dtSourceClaimData)
        {
            dtSourceClaimData.Columns[Constants.DBCOLUMN_ID].ColumnName = Constants.DBCOLUMN_CXC_ID;
        }


        private List<Tuple<int, int>> GetIdRangeForBatchRetrieval(DataTable dtClaimIds,string tableName)
        {
            List<int> lstClaimIds = new List<int>(dtClaimIds.Rows.Count);
         
            foreach (DataRow row in dtClaimIds.Rows)
            { 
                //Get Ids in the form of list . The index of column Id is 1
                lstClaimIds.Add((int)row[1]);
            }

            int ClaimsRetrievalBatchSize = Convert.ToInt32((_configurationHelper.GetValue(Constants.CONFIG_CLAIMS_RETRIEVAL_BATCH_SIZE)));
            List<Tuple<int, int>> idRange = new List<Tuple<int, int>>();
            int lastSuccessfullyExtractedId;
            int startIndex=0;

            lastSuccessfullyExtractedId = Helper.GetLastSuccessfullyExtractedId(_targetDBDataAccessor, log, tableName, _tpaId);            
            if(lastSuccessfullyExtractedId > 0)
            {
                startIndex = lstClaimIds.IndexOf(lastSuccessfullyExtractedId) + 1;                
            }
   

            for (int i = startIndex; i < lstClaimIds.Count; i += ClaimsRetrievalBatchSize)
            {

                //We split the list first by getting the range from startIndex to the batchSize,then we are picking up the last item in that split list.
                int itemAtLastIndexOfBatch = lstClaimIds.GetRange(i, Math.Min(ClaimsRetrievalBatchSize, lstClaimIds.Count - i))[Math.Min(ClaimsRetrievalBatchSize - 1, lstClaimIds.Count - i - 1)];

                idRange.Add(Tuple.Create(lstClaimIds[i], itemAtLastIndexOfBatch));
            }

            return idRange;
        }


        private List<Tuple<int, int>> GetIdRangeForBatchRetrieval(Dictionary<string, int> minMaxIdsForClaim, string tableName)
        {

            List<Tuple<int, int>> idRange = new List<Tuple<int, int>>();

            string ClaimsRetrievalBatchSize = _configurationHelper.GetValue(Constants.CONFIG_CLAIMS_RETRIEVAL_BATCH_SIZE);
            int minId ;
            int maxid ;
            int lastSuccessfullyExtractedId;

            lastSuccessfullyExtractedId = Helper.GetLastSuccessfullyExtractedId(_targetDBDataAccessor, log, tableName, _tpaId);
            minId = minMaxIdsForClaim[Constants.KEY_MIN_ID];
            maxid = minMaxIdsForClaim[Constants.KEY_MAX_ID];

         
            if (minId != 0  && maxid != 0)
            { 
                int offset = Convert.ToInt32(ClaimsRetrievalBatchSize);
                int startindex = (lastSuccessfullyExtractedId > 0) ? lastSuccessfullyExtractedId + 1 : minId;
                int endIndex = startindex + offset - 1;

                while ((endIndex <= maxid) || (startindex <= maxid))
                {

                    if (endIndex <= maxid)
                    {
                        idRange.Add(Tuple.Create(startindex, endIndex));                   
                        startindex += offset;
                        endIndex += offset;
                    }
                    else
                    {
                        idRange.Add(Tuple.Create(startindex, maxid));                
                        startindex = maxid + 1;
                    }

                }
            }
        
            return idRange;
        }

           
        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }


        private long DeleteData(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            return dataAccessor.DeleteData(sqlWithParameters.Sql, sqlWithParameters.Parameters, sqlConnection, sqlTransaction);
        }


        private void UpdateData(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            dataAccessor.UpdateData(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }


        private void UpdateData(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            dataAccessor.UpdateData(sqlWithParameters.Sql, sqlWithParameters.Parameters, sqlConnection, sqlTransaction);
        }
                

        private void DeleteClaimsDataFromTargetWhichHasBeenUpdatedAtSource(DataTable dtSourceClaimsUpdatedSinceLastExtractDate,DataTable dtSourceIdsForConsolidatedClaimsUpdatedSinceLastExtractDate, string tableName)
        {            
            using (SqlConnection sqlConnection = _targetDBDataAccessor.GetNewConnection())
            {
                SqlTransaction sqlTransaction = _targetDBDataAccessor.BeginNewTransactionForConnection(sqlConnection);
                try
                {

                    //Insert ids pertaining to all claims in WorkflowIdsInProgress table which have been updated since the last extract date
                    dtSourceClaimsUpdatedSinceLastExtractDate.TableName = CXCSubstantiationDataExtractor.Constants.TBL_WORKFLOW_IDS_IN_PROGRESS;
                    long workflowIdsInProgressInsertCount = _targetDBDataAccessor.InsertBulkData(dtSourceClaimsUpdatedSinceLastExtractDate, sqlConnection, sqlTransaction);
                    Helper.AddMessageToLog(log, String.Concat("No. of source Non-Consolidated claims IDs inserted in WorkflowIdsInProgress Table: ", workflowIdsInProgressInsertCount));
                    dtSourceIdsForConsolidatedClaimsUpdatedSinceLastExtractDate.TableName = CXCSubstantiationDataExtractor.Constants.TBL_WORKFLOW_IDS_IN_PROGRESS;
                    workflowIdsInProgressInsertCount = _targetDBDataAccessor.InsertBulkData(dtSourceIdsForConsolidatedClaimsUpdatedSinceLastExtractDate, sqlConnection, sqlTransaction);
                    Helper.AddMessageToLog(log, String.Concat("No. of source Consolidated claims IDs inserted in WorkflowIdsInProgress Table for: ", workflowIdsInProgressInsertCount));
                                 
                    #region Delete Data from claimsData Table based on the ids of claims which have been updated since last extract date.
                    long deletedRowsCount = DeleteData(_targetDBDataAccessor, SQLSource.GetDeleteUpdatedClaimsSql( Constants.SOURCE_TBL_CLAIM, _tpaId), sqlConnection, sqlTransaction);
                    Helper.AddMessageToLog(log, String.Concat("No. of rows deleted in ", tableName, " table in target (based on source Claims updated since last extract)", deletedRowsCount));


                    deletedRowsCount = DeleteData(_targetDBDataAccessor, SQLSource.GetDeleteUpdatedClaimsSql(Constants.SOURCE_TBL_CONSOLIDATED_CLAIM, _tpaId), sqlConnection, sqlTransaction);
                    Helper.AddMessageToLog(log, String.Concat("No. of rows deleted in ", tableName, " table in target (based on source Consolidated Claims updated since last extract)", deletedRowsCount));
                    #endregion


                    //Clean up WorkflowIdsInProgress as it is of no use now.                    
                    _targetDBDataAccessor.UpdateData("Truncate table " + CXCSubstantiationDataExtractor.Constants.TBL_WORKFLOW_IDS_IN_PROGRESS, null, sqlConnection, sqlTransaction);
                    Helper.AddMessageToLog(log, "Truncated WorkflowIdsInProgress Data");

                    sqlTransaction.Commit();
                }
                catch (Exception ex)
                {
                    StringBuilder errorMsg = new StringBuilder("Error deleting from target ClaimsData (based on source Claims or Consolidated Claims updated since last extract) ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                    Console.WriteLine(errorMsg);
                    Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                    try
                    {
                        if (sqlTransaction.Connection != null && sqlTransaction.Connection.State == ConnectionState.Open)
                        {
                            errorMsg = new StringBuilder("Rolling back because an exception was encountered...");
                            Helper.AddMessageToLog(log, errorMsg.ToString());
                            sqlTransaction.Rollback();
                            Thread.Sleep(60);
                        }
                        errorMsg = new StringBuilder("Roll back complete");
                        Helper.AddMessageToLog(log, errorMsg.ToString());
                    }
                    catch (Exception ex2)
                    {
                        errorMsg = new StringBuilder("Error rolling back deleted Data from target claim table  ").Append(".\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                        Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                    }
                    throw;
                }
            }
        }


        private long ExtractClaimsFromSource(string sourceTableName, string targetTableName, List<Tuple<int, int>> listOfIdRangeForClaim)
        {
            #region Extract All claim data which was extracted after the lastextractdate but couldnt be consolidated
            long totalClaimsInsertCount = 0;
            long insertCount ;

            Helper.AddMessageToLog(log, String.Concat("No. of iterations required for retrieving source ", sourceTableName, ": " + listOfIdRangeForClaim.Count));
            int iterationCount = 0;
            string NoOfIterationsToBeExecutedBeforeUpdateStatsExecution = _configurationHelper.GetValue(Constants.CONFIG_NO_OF_ITERATIONS_TO_BE_EXECUTED_BEFORE_UPDATESTATS_EXECUTION);

            foreach (Tuple<int, int> range in listOfIdRangeForClaim)
            {
                iterationCount++;
                Helper.AddMessageToLog(log, String.Concat("Iteration  : ", iterationCount));
                Helper.AddMessageToLog(log, String.Concat("Source ID range: ", range.Item1, " to ", range.Item2 ));
                   
                DataTable dtSourceClaimData = GetSourceClaims(sourceTableName, range);

                if (dtSourceClaimData.Rows.Count > 0)
                {
                    Helper.AddMessageToLog(log, String.Concat("No. of records retrieved for this range from ", sourceTableName, " table in source: ", dtSourceClaimData.Rows.Count));
                    RenameColumns(dtSourceClaimData);
                    DataColumn id = dtSourceClaimData.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                    id.SetOrdinal(0);
                    dtSourceClaimData.TableName = targetTableName;
                    using (SqlConnection sqlConnection = _targetDBDataAccessor.GetNewConnection())
                    {
                        SqlTransaction sqlTransaction = _targetDBDataAccessor.BeginNewTransactionForConnection(sqlConnection);
                        try
                        {
                            insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceClaimData, sqlConnection, sqlTransaction);
                            Helper.AddMessageToLog(log, String.Concat("No. of rows inserted for this range in ", targetTableName, " table in target: " + insertCount));

                            totalClaimsInsertCount += insertCount;
                            UpdateData(_targetDBDataAccessor, SQLSource.UpdateWorkflowMaxIdInsertedSql(range.Item2, _tpaId, sourceTableName), sqlConnection, sqlTransaction);
                            Helper.AddMessageToLog(log, String.Concat("Updated Max ID in WorkFlowMaxIdInserted table to " + range.Item2));
                            sqlTransaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            StringBuilder errorMsg = new StringBuilder("Error inserting ").Append(sourceTableName).Append(" data in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                            Console.WriteLine(errorMsg);
                            Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                            RollBackTransaction(sqlTransaction);
                            throw;
                        }
                    }
                    dtSourceClaimData.Clear();
                              
                }
                else
                {
                    Helper.AddMessageToLog(log, String.Concat("No. of records retrieved for this range from ", sourceTableName, " table in source: 0"));
                }

                if (iterationCount % Convert.ToInt32(NoOfIterationsToBeExecutedBeforeUpdateStatsExecution) == 0)
                {
                    UpdateData(_targetDBDataAccessor, SQLSource.GetUpdateStatsSql());
                    Helper.AddMessageToLog(log, "Updated stats in target DB");

                }
            }
            return totalClaimsInsertCount;
            #endregion
        }


        private void RollBackTransaction(SqlTransaction sqlTransaction)
        {          
            StringBuilder errorMsg;
            try
            {
                if (sqlTransaction.Connection != null && sqlTransaction.Connection.State == ConnectionState.Open)
                {
                    errorMsg = new StringBuilder("Rolling back because an exception was encountered...");
                    Helper.AddMessageToLog(log, errorMsg.ToString());
                    sqlTransaction.Rollback();
                    Thread.Sleep(60);
                }

                errorMsg = new StringBuilder("Roll back complete");
                Helper.AddMessageToLog(log, errorMsg.ToString());
            }
            catch (Exception ex2)
            {
                errorMsg = new StringBuilder("Error rolling back deleted data from target claim table  ").Append(".\r\n")
                    .Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
            }         
        }


        private DataTable GetSourceClaims(string sourceTableName, Tuple<int, int> range)
        {
            DataTable dtSourceClaimsdata = null;
            if (string.Equals(sourceTableName, CXCSubstantiationDataExtractor.Constants.SOURCE_TBL_CLAIM))
            {
                dtSourceClaimsdata = GetDataTable(_sourceDBDataAccessor, SQLSource.GetSearchClaimsDataFromClaimSql(_lastExtractDateTimeStr, _tpaId, range.Item1, range.Item2));
            }
            else if (string.Equals(sourceTableName, CXCSubstantiationDataExtractor.Constants.SOURCE_TBL_CONSOLIDATED_CLAIM))
            {
                dtSourceClaimsdata = GetDataTable(_sourceDBDataAccessor, SQLSource.GetSearchClaimsDataFromClaimAndConsolidatedClaimSql(_lastExtractDateTimeStr, _tpaId, range.Item1, range.Item2));
            }

            return dtSourceClaimsdata;
        }

    }
}
