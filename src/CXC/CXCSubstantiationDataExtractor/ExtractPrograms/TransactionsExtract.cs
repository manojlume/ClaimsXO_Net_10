using CXCDataAccess.Source.Implementation;
using CXCSubstantiationDataExtractor.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using log4net;
using CXCSubstantiationDataExtractor.Utility.CustomException;

namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class TransactionsExtract
    {

        private readonly string _lastExtractDateTimeStr;
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(TransactionsExtract));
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

        public TransactionsExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, DateTime? lastCompleteExtractDateTime, string tpaId)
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
            List<Tuple<int, int>> idRangeForTransactions;
            
                if (!string.IsNullOrEmpty(_lastExtractDateTimeStr))
                {
                    DataTable dtSourceIdsForTransactionsUpdatedSinceLastExtractDate = GetDataTable(_sourceDBDataAccessor, SQLSource.GetIdsForTransactionsUpdatedSinceLastExtractDateSql(_lastExtractDateTimeStr, _tpaId));
                    if (dtSourceIdsForTransactionsUpdatedSinceLastExtractDate != null && dtSourceIdsForTransactionsUpdatedSinceLastExtractDate.Rows.Count > 0)
                    {
                        Helper.AddMessageToLog(log, String.Concat("No. of records retrieved from DebitCardTransaction table in source: ", dtSourceIdsForTransactionsUpdatedSinceLastExtractDate.Rows.Count));
                        
                        ICollection<string> sourceTableNames = new HashSet<string>
                        {
                            Constants.SOURCE_TBL_TRANSACTION
                        };
                        if (!Helper.IsLastExtractErroneous(_targetDBDataAccessor, log, sourceTableNames, _tpaId))                       
                        {
                            DeleteTransactionsDataFromTargetWhichHasBeenUpdatedAtSource(dtSourceIdsForTransactionsUpdatedSinceLastExtractDate, targetTableName);
                        }

                            idRangeForTransactions = GetIdRangeForBatchRetrieval(dtSourceIdsForTransactionsUpdatedSinceLastExtractDate);
                        }
                    else
                    {
                        Helper.AddMessageToLog(log, "No. of records retrieved from DebitCardTransaction table in source: 0");
                        return insertCount;
                    }
                }
                else
                {
                    DataTable dtSourceMaxMinIdFromTransaction = GetDataTable(_sourceDBDataAccessor, SQLSource.GetMaxAndMinIdfromTransactionsSql( _tpaId));
                    Dictionary<string, int> minMaxIdsForTransactionsTable = GetMinMaxIdForTransactions(dtSourceMaxMinIdFromTransaction);
                    Helper.AddMessageToLog(log, String.Concat("Source DebitCardTxn Min ID: ", minMaxIdsForTransactionsTable[Constants.KEY_MIN_ID], " , Max ID: ", minMaxIdsForTransactionsTable[Constants.KEY_MAX_ID]));

                    idRangeForTransactions = GetIdRangeForBatchRetrieval(minMaxIdsForTransactionsTable);

                }




                Helper.AddMessageToLog(log, "Extracting Data from DebitCardTransaction  table... ");

                if (idRangeForTransactions.Count > 0)
                {
                    insertCount = ExtractTransactionsFromSource(targetTableName, idRangeForTransactions);
                }
                else
                {
                    Helper.AddMessageToLog(log, "There is no data to be extracted from source DebitCardTransaction table.");
                }

                Helper.AddMessageToLog(log, String.Concat("Total No. of rows Updated/Inserted in ", targetTableName, " table in target: " + insertCount));

                //Check if source counts match with target count, throw an exception with an email if they dont match and come out
                if (!CountsMatch(_sourceDBDataAccessor, _targetDBDataAccessor, _tpaId))
                {                    
                    StringBuilder errorMsg = new StringBuilder("Source DB Transactions count DO NOT MATCH with Target DB Transactions count.");
                    Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);                     
                    throw new CXCSubstantiationDataExtractor.Utility.CustomException.CountsDoNotMatchException(new CXCExceptionContext { EntityName = Constants.TBL_TRANSACTION, CountInSourceDB = SourceCount, CountInTargetDB = TargetCount });
            }
           
            return insertCount;

        }

        private List<Tuple<int, int>> GetIdRangeForBatchRetrieval(DataTable dtTransactionIds)
        {
            List<int> lstTransactionIds = new List<int>(dtTransactionIds.Rows.Count);

            foreach (DataRow row in dtTransactionIds.Rows)
            {
                //Get Ids in the form of list . The index of column Id is 1
                lstTransactionIds.Add((int)row[1]);
            }

            int ClaimsRetrievalBatchSize = Convert.ToInt32((_configurationHelper.GetValue(Constants.CONFIG_TRANSACTIONS_RETRIEVAL_BATCH_SIZE)));
            List<Tuple<int, int>> idRange = new List<Tuple<int, int>>();
            int lastSuccessfullyExtractedId;
            int startIndex = 0;

            lastSuccessfullyExtractedId = Helper.GetLastSuccessfullyExtractedId(_targetDBDataAccessor, log, Constants.SOURCE_TBL_TRANSACTION, _tpaId);           
            if (lastSuccessfullyExtractedId > 0)
            {
                startIndex = lstTransactionIds.IndexOf(lastSuccessfullyExtractedId) + 1;
            }


            for (int i = startIndex; i < lstTransactionIds.Count; i += ClaimsRetrievalBatchSize)
            {

                //We split the list first by getting the range from startIndex to the batchSize,then we are picking up the last item in that split list.
                int itemAtLastIndexOfBatch = lstTransactionIds.GetRange(i, Math.Min(ClaimsRetrievalBatchSize, lstTransactionIds.Count - i))[Math.Min(ClaimsRetrievalBatchSize - 1, lstTransactionIds.Count - i - 1)];

                idRange.Add(Tuple.Create(lstTransactionIds[i], itemAtLastIndexOfBatch));
            }

            return idRange;
        }

        private long ExtractTransactionsFromSource(string tableName, List<Tuple<int, int>> listOfIdRangeForTransactions)
        {
            long totalTransactionsInsertCount = 0;
            long insertCount ;

            Helper.AddMessageToLog(log, "No. of iterations required for retrieving Transactions data from source : " + listOfIdRangeForTransactions.Count);
            int iterationCount = 0;
            string NoOfIterationsToBeExecutedBeforeUpdateStatsExecution = _configurationHelper.GetValue(Constants.CONFIG_NO_OF_ITERATIONS_TO_BE_EXECUTED_BEFORE_UPDATESTATS_EXECUTION);
            foreach (Tuple<int, int> range in listOfIdRangeForTransactions)
            {
                iterationCount++;
                Helper.AddMessageToLog(log, String.Concat("Iteration  : ", iterationCount));
                Helper.AddMessageToLog(log, String.Concat("Source ID range: ", range.Item1, " to ", range.Item2));
                DataTable dtSourceTransactionsData = GetDataTable(_sourceDBDataAccessor, SQLSource.GetSearchTransactionsDataSql(_lastExtractDateTimeStr, _tpaId, range.Item1, range.Item2));

                if (dtSourceTransactionsData.Rows.Count > 0)
                {
                    Helper.AddMessageToLog(log, String.Concat("No. of records retrieved between IDs ", range.Item1, " and ", range.Item2, " from DebitCardTransaction table in source: ", dtSourceTransactionsData.Rows.Count));
                    DataColumn id = dtSourceTransactionsData.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                    id.SetOrdinal(0);
                    dtSourceTransactionsData.TableName = tableName;
                    using (SqlConnection sqlConnection = _targetDBDataAccessor.GetNewConnection())
                    {
                        SqlTransaction sqlTransaction = _targetDBDataAccessor.BeginNewTransactionForConnection(sqlConnection);

                        try
                        {
                            insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceTransactionsData, sqlConnection, sqlTransaction);
                            Helper.AddMessageToLog(log, String.Concat("No. of rows inserted for this range in ", tableName, " table in target: " + insertCount));
                            totalTransactionsInsertCount += insertCount;

                            UpdateData(_targetDBDataAccessor, SQLSource.UpdateWorkflowMaxIdInsertedSql(range.Item2, _tpaId, CXCSubstantiationDataExtractor.Constants.SOURCE_TBL_TRANSACTION), sqlConnection, sqlTransaction);
                            Helper.AddMessageToLog(log, "Updated " + range.Item2 + " as MaxId inserted for source table " + CXCSubstantiationDataExtractor.Constants.SOURCE_TBL_TRANSACTION + " in WorkFlowMaxIdInserted Table .");
                            sqlTransaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            StringBuilder errorMsg = new StringBuilder("Error inserting DebitCardTransaction Data in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                            Console.WriteLine(errorMsg);
                            Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                            RollBackTransaction(sqlTransaction);
                            throw;
                        }
                    }
                }
                else
                {
                    Helper.AddMessageToLog(log, String.Concat("No. of records retrieved between IDs ", range.Item1, " and ", range.Item2, " from DebitCardTransaction table in source: 0"));
                }

                if (iterationCount % Convert.ToInt32(NoOfIterationsToBeExecutedBeforeUpdateStatsExecution) == 0)
                {
                    UpdateData(_targetDBDataAccessor, SQLSource.GetUpdateStatsSql());
                    Helper.AddMessageToLog(log, "Updated stats in targetDB");

                }
            }
            return totalTransactionsInsertCount;
        }

        private Dictionary<string, int> GetMinMaxIdForTransactions(DataTable dtSourceMaxMinIdTransactions)
        {
            Dictionary<string, int> minMaxIds = new Dictionary<string, int>();

            if (dtSourceMaxMinIdTransactions != null && dtSourceMaxMinIdTransactions.Rows.Count > 0)
            {                 
                    minMaxIds.Add(Constants.KEY_MIN_ID, Convert.ToInt32(dtSourceMaxMinIdTransactions.Rows[0][0]));
                
                    minMaxIds.Add(Constants.KEY_MAX_ID, Convert.ToInt32(dtSourceMaxMinIdTransactions.Rows[0][1]));
                
            }

            return minMaxIds;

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
                errorMsg = new StringBuilder("Error rolling back database insert for TransactionsData").Append(" table data ").Append(".\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
            }
        }


        private void DeleteTransactionsDataFromTargetWhichHasBeenUpdatedAtSource(DataTable dtSourceTransactionsUpdatedSinceLastExtractDate, string tableName)
        {
            Helper.AddMessageToLog(log, String.Concat("No. of Transaction records  updated since last extract in DebitCardTransaction table at Source Database : ", dtSourceTransactionsUpdatedSinceLastExtractDate.Rows.Count));

            using (SqlConnection sqlConnection = _targetDBDataAccessor.GetNewConnection())
            {
                SqlTransaction sqlTransaction = _targetDBDataAccessor.BeginNewTransactionForConnection(sqlConnection);
                try
                {
                    //Insert ids pertaining to all transactions in Temp table which have been updated since the last extract date
                    dtSourceTransactionsUpdatedSinceLastExtractDate.TableName = CXCSubstantiationDataExtractor.Constants.TBL_WORKFLOW_IDS_IN_PROGRESS;
                    long tempInsertCount = _targetDBDataAccessor.InsertBulkData(dtSourceTransactionsUpdatedSinceLastExtractDate, sqlConnection, sqlTransaction);
                    Helper.AddMessageToLog(log, String.Concat("Inserted ", tempInsertCount, " rows in WorkflowIdsInProgress Table"));

                    # region Delete Data from Transactions Table based on the ids of transactions which have been updated   since last extract date.
                    long deletedRowsCount = DeleteData(_targetDBDataAccessor, SQLSource.GetDeleteUpdatedTransactionsSql(tableName, Constants.SOURCE_TBL_TRANSACTION, _tpaId), sqlConnection, sqlTransaction);
                    Helper.AddMessageToLog(log, String.Concat("No. of rows deleted in ", tableName, " table in target (based on source DebitCardTxns updated since last extract)", deletedRowsCount));


                    //Clean up WorkflowIdsInProgress Tbl as it is of no use now.                   
                    _targetDBDataAccessor.UpdateData("Truncate table " + CXCSubstantiationDataExtractor.Constants.TBL_WORKFLOW_IDS_IN_PROGRESS, null, sqlConnection, sqlTransaction);
                    Helper.AddMessageToLog(log, "Truncated WorkflowIdsInProgress Data");
                    #endregion
                    sqlTransaction.Commit();
                }
                catch (Exception ex)
                {
                    StringBuilder errorMsg = new StringBuilder("Error  deleting Data from target Transaction table which has been already updated at source in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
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
                        errorMsg = new StringBuilder("Error rolling back deleted Data from target Transaction table  ").Append(".\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                        Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                    }

                    throw;
                }
            }
        }

        private bool CountsMatch(DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, string tpaId)
        {            
            DataTable dtSourceTransactionsCount = GetDataTable(sourceDBDataAccessor, SQLSource.GetTransactionsCountForAudit(tpaId, forSourceDB: true));
            DataTable dtTargetTransactionsCount = GetDataTable(targetDBDataAccessor, SQLSource.GetTransactionsCountForAudit(tpaId));
            SourceCount = Helper.GetCount(dtSourceTransactionsCount);
            Helper.AddMessageToLog(log, "Source DB Transactions Count : " + SourceCount);
            TargetCount = Helper.GetCount(dtTargetTransactionsCount);
            Helper.AddMessageToLog(log, "Target DB Transactions Count : " + TargetCount);
            if (SourceCount == TargetCount)
            {
                Helper.AddMessageToLog(log, "Source DB Transactions count  MATCH with Target DB Transactions Count.");
                return true;
            }
            return false;
        }


        private List<Tuple<int, int>> GetIdRangeForBatchRetrieval(Dictionary<string, int> minMaxIdsForTransaction)
        {
            List<Tuple<int, int>> listOfIdRange = new List<Tuple<int, int>>();

            string TransactionsRetrievalBatchSize = _configurationHelper.GetValue(Constants.CONFIG_TRANSACTIONS_RETRIEVAL_BATCH_SIZE);
            int minId;
            int maxid;
            int lastSuccessfullyExtractedId;

            lastSuccessfullyExtractedId = Helper.GetLastSuccessfullyExtractedId(_targetDBDataAccessor, log, Constants.SOURCE_TBL_TRANSACTION, _tpaId);
            minId = minMaxIdsForTransaction[Constants.KEY_MIN_ID];
            maxid = minMaxIdsForTransaction[Constants.KEY_MAX_ID];

            int offset = Convert.ToInt32(TransactionsRetrievalBatchSize);
            int startindex = (lastSuccessfullyExtractedId > 0) ? lastSuccessfullyExtractedId + 1 : minId;
            int endIndex = startindex + offset - 1;

            while ((endIndex <= maxid) || (startindex <= maxid))
            {

                if (endIndex <= maxid)
                {
                    listOfIdRange.Add(Tuple.Create(startindex, endIndex));                  
                    startindex += offset;
                    endIndex += offset;
                }
                else
                {
                    listOfIdRange.Add(Tuple.Create(startindex, maxid));    
                    startindex = maxid + 1;
                }

            }
      
            return listOfIdRange;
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

    }
}
