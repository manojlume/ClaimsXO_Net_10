using CXCDataAccess.Source.Implementation;
using CXCSubstantiationDataExtractor.Utility;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using log4net;
using CXCSubstantiationDataExtractor.Utility.CustomException;

namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class SubstantiatedTransactionsExtract
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(SubstantiatedTransactionsExtract));

        private readonly string _lastExtractDateTimeStr;
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;

        public SubstantiatedTransactionsExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, DateTime? lastCompleteExtractDateTime, string tpaId)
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
            long recordsUpdatedSinceLastExtractDate = 0;
            DataTable dtSourceIdsForSTUpdatedSinceLastExtractDate = null;

            IList<String> sourceTableNames = new List<String> { Constants.SOURCE_TBL_SUBSTANTIATED_TRANSACTION };
            bool isInitialRun = String.IsNullOrEmpty(_lastExtractDateTimeStr);
            bool lastRunFailed = Helper.IsLastExtractErroneous(_targetDBDataAccessor, log, sourceTableNames, _tpaId);

            if (!isInitialRun)
            {
                dtSourceIdsForSTUpdatedSinceLastExtractDate = GetDataTable(_sourceDBDataAccessor, SQLSource.GetIdsForSubstantiatedTransactionsUpdatedSinceLastExtractDateSql(_lastExtractDateTimeStr, _tpaId));
                recordsUpdatedSinceLastExtractDate = dtSourceIdsForSTUpdatedSinceLastExtractDate.Rows.Count;
                Helper.AddMessageToLog(log, String.Concat("No. of records retrieved from ST table in source: ", recordsUpdatedSinceLastExtractDate));
                   

                if (!lastRunFailed)
                {
                    #region delete SubstantiatedTransaction data from target which has been updated at source
                    DeleteSubstantiatedTransactionsDataFromTarget(dtSourceIdsForSTUpdatedSinceLastExtractDate, targetTableName);
                    #endregion

                    #region delete SubstantiatedTransactions data from  target which has been deleted at source.
                    DataTable dtSourceIdsForSTDeletedSinceLastExtractDate = GetDataTable(_sourceDBDataAccessor, SQLSource.GetIdsForSubstantiatedTransactionsDeletedAtSourceSinceLastExtractDateSql(_lastExtractDateTimeStr, _tpaId));
                    Helper.AddMessageToLog(log, String.Concat("No. of SubstantiatedTransactionsDeleted records retrieved from ReversalHistory table in source: ", dtSourceIdsForSTDeletedSinceLastExtractDate.Rows.Count));
                    DeleteSubstantiatedTransactionsDataFromTarget(dtSourceIdsForSTDeletedSinceLastExtractDate, targetTableName, deletedAtSource: true);
                    #endregion

                    if (recordsUpdatedSinceLastExtractDate.Equals(0))
                    {
                        //If no records are updated at source since last extract, we should move out instead of processing further.
                        Helper.AddMessageToLog(log, "No records Updated at Source.So,there is no data which needs to be extracted");
                        return insertCount;
                    }
                }
            }

            List<Tuple<int, int>> idRangeForSubstantiatedTransactions = GetIdRangeForExtractingInBatches(isInitialRun, dtSourceIdsForSTUpdatedSinceLastExtractDate); //note for initial run, the 2nd param is not used.
            insertCount = ExtractSubstantiatedTransactionsFromSource(targetTableName, idRangeForSubstantiatedTransactions); //extracts in batches
            Helper.AddMessageToLog(log, String.Concat("Total No. of rows Updated/Inserted in ", targetTableName, " table in target: ", insertCount));

            CheckIfCountsMatch(); //throws an exception if they source & target db counts don't match

            return insertCount;
        }
              

        private List<Tuple<int, int>> GetIdRangeForExtractingInBatches(bool IsInitialRun, DataTable dtTransactionIds = null)
        {
            List<Tuple<int, int>> idRange = null;
            int batchSize = Convert.ToInt32(_configurationHelper.GetValue(Constants.CONFIG_SUBSTANTIATED_TRANSACTIONS_RETRIEVAL_BATCH_SIZE));
            int lastSuccessfullyExtractedId = Helper.GetLastSuccessfullyExtractedId(_targetDBDataAccessor, log, Constants.SOURCE_TBL_SUBSTANTIATED_TRANSACTION, _tpaId);

            if (IsInitialRun) //for initial run, the second argument of the function,dtTransactionIds is not used.
            {
                DataTable dtSourceMinMaxIdFromSubstantiatedTransaction = GetDataTable(_sourceDBDataAccessor, SQLSource.GetMinAndMaxIdfromSubstantiatedTransactionsSql(_tpaId));
                int startId = Helper.GetIntValue(dtSourceMinMaxIdFromSubstantiatedTransaction.Rows[0], Constants.DBCOLUMN_MIN_ID);
                int endId = Helper.GetIntValue(dtSourceMinMaxIdFromSubstantiatedTransaction.Rows[0], Constants.DBCOLUMN_MAX_ID);
                Helper.AddMessageToLog(log, String.Concat("Source ST Min ID: ", startId, " , Max ID: ", endId));

                startId = (lastSuccessfullyExtractedId > 0) ? lastSuccessfullyExtractedId + 1 : startId;
                idRange = SplitIdsIntoRangesForInitialRun(batchSize, startId, endId);

            }
            else    //subsequent run
            {
                List<int> lstTransactionIds = new List<int>(dtTransactionIds.Rows.Count);
                foreach (DataRow row in dtTransactionIds.Rows)
                {
                    lstTransactionIds.Add((int)row[1]); //The index of column Id is 1
                }

                int indexOfStartId = 0;
                indexOfStartId = (lastSuccessfullyExtractedId > 0) ? lstTransactionIds.IndexOf(lastSuccessfullyExtractedId) + 1 : indexOfStartId;
                idRange = SplitIdsIntoRangesForSubsequentRun(batchSize, lstTransactionIds, indexOfStartId);

            }
            return idRange;
        }
         

        private List<Tuple<int, int>> SplitIdsIntoRangesForInitialRun(int batchSize, int startId, int endId)
        {
            List<Tuple<int, int>> idRange = new List<Tuple<int, int>>();
            if (startId > 0)
            {
                int startIdOfCurrentRange = startId;

                do
                {

                    int endIdOfCurrentRange = (startIdOfCurrentRange + batchSize - 1) <= endId ? (startIdOfCurrentRange + batchSize - 1) : endId;
                    idRange.Add(Tuple.Create(startIdOfCurrentRange, endIdOfCurrentRange));

                    startIdOfCurrentRange += batchSize;

                } while (startIdOfCurrentRange <= endId);
            }

            return idRange;
        }


        private List<Tuple<int, int>> SplitIdsIntoRangesForSubsequentRun(int batchSize, IList<int> orderedIds, int indexOfStartId = 0)
        {
            //Note: During subsequent runs, there could be large holes in some ranges if we split up the ids using the min and max id in orderedIds list.
            // So instead we need to arrive at the ranges based on the position of the ids in the orderedIds list, so that we end up with each range having a consistent number of actually valid ids
            List<Tuple<int, int>> idRange = new List<Tuple<int, int>>();
            if (orderedIds != null && orderedIds.Count > 0)
            {

                int countOfIds = orderedIds.Count;          

                while (indexOfStartId < countOfIds)
                {
                    int indexOfEndId = (indexOfStartId + batchSize - 1);
                    if (indexOfEndId >= countOfIds)
                        indexOfEndId = countOfIds - 1;

                    idRange.Add(Tuple.Create(orderedIds[indexOfStartId], orderedIds[indexOfEndId]));

                    indexOfStartId += batchSize;
                }
            }
            return idRange;
        }


        private long ExtractSubstantiatedTransactionsFromSource(string tableName, IList<Tuple<int, int>> listOfIdRangeForSubstantiatedTransactions)
        {
            long totalSubstantiatedTransactionsInsertCount = 0;
            long insertCount = 0;
            //string noOfIterationsToBeExecutedBeforeUpdateStatsExecution = System.Configuration.ConfigurationManager.AppSettings[Constants.CONFIG_NO_OF_ITERATIONS_TO_BE_EXECUTED_BEFORE_UPDATESTATS_EXECUTION];
            string noOfIterationsToBeExecutedBeforeUpdateStatsExecution = _configurationHelper.GetValue(Constants.CONFIG_NO_OF_ITERATIONS_TO_BE_EXECUTED_BEFORE_UPDATESTATS_EXECUTION);

            Helper.AddMessageToLog(log, "Extracting Data from SubstantiatedTransaction  table at Source... ");
            Helper.AddMessageToLog(log, "No. of iterations required for retrieving SubstantiatedTransactions data from source : " + listOfIdRangeForSubstantiatedTransactions.Count);

            int iterationCount = 0;

            foreach (Tuple<int, int> range in listOfIdRangeForSubstantiatedTransactions)
            {
                iterationCount++;
                Helper.AddMessageToLog(log, String.Concat("Iteration  : ", iterationCount));
                Helper.AddMessageToLog(log, String.Concat("Source ID range: ", range.Item1, " to ", range.Item2));
                DataTable dtSourceSubstantiatedTransactions = GetDataTable(_sourceDBDataAccessor, SQLSource.GetSubstantiatedTransactionsSql(_lastExtractDateTimeStr, _tpaId, range.Item1, range.Item2));
                Helper.AddMessageToLog(log, String.Concat("No. of records retrieved for this range from ST table in source: ", dtSourceSubstantiatedTransactions.Rows.Count));
                                
                PrepareForInsert(dtSourceSubstantiatedTransactions,tableName);
                using (SqlConnection sqlConnection = _targetDBDataAccessor.GetNewConnection())
                {
                    SqlTransaction sqlTransaction = _targetDBDataAccessor.BeginNewTransactionForConnection(sqlConnection);

                    try
                    {
                        insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceSubstantiatedTransactions);
                        Helper.AddMessageToLog(log, String.Concat("No. of rows inserted for this range in ", tableName, " table in target: " + insertCount));
                        totalSubstantiatedTransactionsInsertCount += insertCount;

                        UpdateData(_targetDBDataAccessor, SQLSource.UpdateWorkflowMaxIdInsertedSql(range.Item2, _tpaId, CXCSubstantiationDataExtractor.Constants.SOURCE_TBL_SUBSTANTIATED_TRANSACTION), sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log, "Updated " + range.Item2 + " as MaxId inserted for source table " + CXCSubstantiationDataExtractor.Constants.SOURCE_TBL_SUBSTANTIATED_TRANSACTION + " in WorkFlowMaxIdInserted Table .");
                        sqlTransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        StringBuilder errorMsg = new StringBuilder("Error inserting DebitCardTransactionData or updating WorkflowMaxIdInserted table in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                        Console.WriteLine(errorMsg);
                        Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                        RollBackTransaction(sqlTransaction);
                        throw;
                    }
                }
               
                if (iterationCount % Convert.ToInt32(noOfIterationsToBeExecutedBeforeUpdateStatsExecution) == 0)
                {
                    UpdateData(_targetDBDataAccessor, SQLSource.GetUpdateStatsSql());
                    Helper.AddMessageToLog(log, "Updated stats in targetDB");

                }
            }

            return totalSubstantiatedTransactionsInsertCount;
        }

        private void PrepareForInsert(DataTable dtSourceSubstantiatedTransactions,string tableName)
        {
            dtSourceSubstantiatedTransactions.Columns[Constants.DBCOLUMN_ID].ColumnName = Constants.DBCOLUMN_CXC_ID;
            DataColumn id = dtSourceSubstantiatedTransactions.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
            id.SetOrdinal(0);
            dtSourceSubstantiatedTransactions.TableName = tableName;

        } 


        private void DeleteSubstantiatedTransactionsDataFromTarget(DataTable dtSourceIdsForSTUpdatedSinceLastExtractDate, string tableName, bool deletedAtSource = false)
        {
            string operationPerformed = deletedAtSource ? "Deleted" : "Updated";
            if (dtSourceIdsForSTUpdatedSinceLastExtractDate != null && dtSourceIdsForSTUpdatedSinceLastExtractDate.Rows.Count > 0)
            {

                using (SqlConnection sqlConnection = _targetDBDataAccessor.GetNewConnection())
                {
                    SqlTransaction sqlTransaction = _targetDBDataAccessor.BeginNewTransactionForConnection(sqlConnection);
                    try
                    {
                        dtSourceIdsForSTUpdatedSinceLastExtractDate.TableName = CXCSubstantiationDataExtractor.Constants.TBL_WORKFLOW_IDS_IN_PROGRESS;

                        long tempInsertCount = _targetDBDataAccessor.InsertBulkData(dtSourceIdsForSTUpdatedSinceLastExtractDate, sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log, String.Concat("Inserted ", tempInsertCount, " rows in WorkflowIdsInProgress Table"));

                        #region Delete Data from SubstantiatedTransactions Table based on the ids of transactions which have been updated/Deleted   since last extract date.

                        long deletedRowsCount = DeleteData(_targetDBDataAccessor, SQLSource.GetDeleteUpdatedTransactionsSql(tableName, Constants.SOURCE_TBL_SUBSTANTIATED_TRANSACTION, _tpaId), sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log, String.Concat("No. of rows deleted in ", tableName, " table in target as this data has been ", operationPerformed, " in SubstantiatedTransaction table in source since the last time it was extracted", deletedRowsCount));


                        //Clean up WorkflowIdsInProgress Tbl as it is of no use now.                    
                        _targetDBDataAccessor.UpdateData("Truncate table " + CXCSubstantiationDataExtractor.Constants.TBL_WORKFLOW_IDS_IN_PROGRESS, null, sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log, "Truncated WorkflowIdsInProgress Data");

                        #endregion
                        sqlTransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        StringBuilder errorMsg = new StringBuilder("Error  deleting Data from target SubstantiatedTransaction table which has been already ").Append(operationPerformed).Append(" at source in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                        Console.WriteLine(errorMsg);
                        Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                        RollBackTransaction(sqlTransaction);
                        
                        throw;
                    }
                }
            }
            else
            {
                Helper.AddMessageToLog(log, "There are no SubstantiatedTransactions to delete at Target since 0  SubstantiatedTransaction were " + operationPerformed + " at source.");
            }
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
                errorMsg = new StringBuilder("Error rolling back data ").Append(".\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
            }
        }

 
        private void CheckIfCountsMatch()
        {

            DataTable dtSourceSubstantiatedTransactionsCount = GetDataTable(_sourceDBDataAccessor, SQLSource.GetSubstantiatedTransactionsCountForAudit(_tpaId, forSourceDB: true));
            long sourceDBTableRowCount = Helper.GetCount(dtSourceSubstantiatedTransactionsCount);
            Helper.AddMessageToLog(log, "Source DB SubstantiatedTransactions Count : " + sourceDBTableRowCount);

            DataTable dtTargetSubstantiatedTransactionsCount = GetDataTable(_targetDBDataAccessor, SQLSource.GetSubstantiatedTransactionsCountForAudit(_tpaId));
            long targetDBTableRowCount = Helper.GetCount(dtTargetSubstantiatedTransactionsCount);
            Helper.AddMessageToLog(log, "Target DB SubstantiatedTransactions Count : " + targetDBTableRowCount);
            if (sourceDBTableRowCount == targetDBTableRowCount)
            {
                Helper.AddMessageToLog(log, "Source DB SubstantiatedTransactions count MATCH with Target DB SubstantiatedTransactions Count.");
            }
            else
            {
                StringBuilder errorMsg = new StringBuilder("Source DB SubstantiatedTransactions count DO NOT MATCH with Target DB SubstantiatedTransactions Count.");
                Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);

                throw new CXCSubstantiationDataExtractor.Utility.CustomException.CountsDoNotMatchException(new CXCExceptionContext { EntityName = Constants.TBL_SUBSTANTIATED_TRANSACTION, CountInSourceDB = targetDBTableRowCount, CountInTargetDB = sourceDBTableRowCount });
            }

        }


        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }


        private int DeleteData(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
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

