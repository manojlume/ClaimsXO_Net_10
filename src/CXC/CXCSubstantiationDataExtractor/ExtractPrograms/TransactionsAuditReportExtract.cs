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

namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class TransactionsAuditReportExtract
    {
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(TransactionsAuditReportExtract));

        public TransactionsAuditReportExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, string tpaId)
        {
            _tpaId = tpaId;
            _sourceDBDataAccessor = sourceDBDataAccessor;
            _targetDBDataAccessor = targetDBDataAccessor;
            _configurationHelper = configurationHelper;
        }

        public long Run(string targetTableName)
        {
            long insertCount = 0;             
      
                using (SqlConnection sqlConnection = _targetDBDataAccessor.GetNewConnection())
                {
                    SqlTransaction sqlTransaction = _targetDBDataAccessor.BeginNewTransactionForConnection(sqlConnection);
                    try
                    {

                        #region Delete existing data from tables pertaining to Transactions audit report
                        //We would Truncate both the tables which store data pertaining to transactions audit report
                       
                        _targetDBDataAccessor.UpdateData("Truncate table " + CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTIONS_AUD_RPT_FEEDS, null, sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log,CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTIONS_AUD_RPT_FEEDS + " table truncated.");
                        _targetDBDataAccessor.UpdateData("Truncate table " + CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTIONS_AUD_RPT_SUMMARY, null, sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log, CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTIONS_AUD_RPT_SUMMARY + " table truncated.");
                        #endregion

                        insertCount = PopulateTransactionsAuditReportReport(_tpaId, sqlConnection, sqlTransaction);
                        sqlTransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        StringBuilder errorMsg = new StringBuilder("Error  inserting ").Append(targetTableName).Append(" Data in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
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
                            errorMsg = new StringBuilder("Error rolling back database insert for ").Append(targetTableName).Append(" table data ").Append(".\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                            Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                        }

                        throw;
                    }
                }
             
            return insertCount;
        }

        private long PopulateTransactionsAuditReportReport(string tpaId, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            long insertCount = 0;
            DataTable dtSourceTransactionsAuditReportFeeds = GetDataTable(_sourceDBDataAccessor, SQLSource.GetTransactionsAuditReportFeedsSql(tpaId));

            if (dtSourceTransactionsAuditReportFeeds != null && dtSourceTransactionsAuditReportFeeds.Rows.Count > 0)
            {
                Helper.AddMessageToLog(log, String.Concat("No. of TransactionsAuditReportFeed records retrieved from DebitCardTransaction table in source: ", dtSourceTransactionsAuditReportFeeds.Rows.Count));
                DataColumn id = dtSourceTransactionsAuditReportFeeds.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                id.SetOrdinal(0);
                dtSourceTransactionsAuditReportFeeds.TableName = CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTIONS_AUD_RPT_FEEDS;
                insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceTransactionsAuditReportFeeds, sqlConnection, sqlTransaction);
                Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTIONS_AUD_RPT_FEEDS, " table in target: " + insertCount));
            }
            else
            {
                Helper.AddMessageToLog(log, "No. of TransactionsAuditReportFeed records retrieved from DebitCardTransaction table in source: 0");
            }

            DataTable dtSourceTransactionsAuditReportSummary = GetDataTable(_sourceDBDataAccessor, SQLSource.GetTransactionsAuditReportSummarySql(tpaId));


            if (dtSourceTransactionsAuditReportSummary != null && dtSourceTransactionsAuditReportSummary.Rows.Count > 0)
            {
                Helper.AddMessageToLog(log, String.Concat("No. of TransactionsAuditReportSummary records retrieved from DebitCardTransaction table in source: ", dtSourceTransactionsAuditReportSummary.Rows.Count));
                DataColumn id = dtSourceTransactionsAuditReportSummary.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                id.SetOrdinal(0);
                dtSourceTransactionsAuditReportSummary.TableName = CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTIONS_AUD_RPT_SUMMARY;
                insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceTransactionsAuditReportSummary, sqlConnection, sqlTransaction);
                Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTIONS_AUD_RPT_SUMMARY, " table in target: " + insertCount));
            }
            else
            {
                Helper.AddMessageToLog(log, "No. of TransactionsAuditReportSummary records retrieved from DebitCardTransaction table in source: 0");
            }


            return insertCount;
        }

        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }

    }
}

