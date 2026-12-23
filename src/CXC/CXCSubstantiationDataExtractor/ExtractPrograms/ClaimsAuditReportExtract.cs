using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXCDataAccess.Source.Implementation;
using CXCSubstantiationDataExtractor.Utility;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading;
using log4net;

namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class ClaimsAuditReportExtract
    {
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(ClaimsAuditReportExtract));

        public ClaimsAuditReportExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, string tpaId)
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
                        #region Delete existing data from tables pertaining to claims audit report
                        //We would Truncate both the tables which store data pertaining to claims audit report
                                             
                        _targetDBDataAccessor.UpdateData("Truncate table " + CXCSubstantiationDataExtractor.Constants.TBL_CLAIMS_AUD_RPT_FEEDS, null, sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log,"Truncated table " + CXCSubstantiationDataExtractor.Constants.TBL_CLAIMS_AUD_RPT_FEEDS);
                        _targetDBDataAccessor.UpdateData("Truncate table " + CXCSubstantiationDataExtractor.Constants.TBL_CLAIMS_AUD_RPT_CLMS_TO_BE_REVIEWED, null, sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log, "Truncated table " + CXCSubstantiationDataExtractor.Constants.TBL_CLAIMS_AUD_RPT_CLMS_TO_BE_REVIEWED);
                        #endregion

                        insertCount = PopulateClaimsAuditReportReport(_tpaId, sqlConnection, sqlTransaction);
                        sqlTransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        StringBuilder errorMsg = new StringBuilder("Error inserting ").Append(targetTableName).Append(" Data in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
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



        public long PopulateClaimsAuditReportReport(string tpaId, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            long insertCount ;
            long totalInsertCount = 0;
            DataTable dtSourceClaimsAuditReportFeeds = GetDataTable(_sourceDBDataAccessor, SQLSource.GetClaimsAuditReportFeedsSql(tpaId));
            if (dtSourceClaimsAuditReportFeeds != null && dtSourceClaimsAuditReportFeeds.Rows.Count > 0)
            {
                Helper.AddMessageToLog(log, String.Concat("No. of ClaimsAuditReportFeed records retrieved from ConsolidatedClaim table in source: ", dtSourceClaimsAuditReportFeeds.Rows.Count));
                DataColumn id = dtSourceClaimsAuditReportFeeds.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                id.SetOrdinal(0);
                dtSourceClaimsAuditReportFeeds.TableName = CXCSubstantiationDataExtractor.Constants.TBL_CLAIMS_AUD_RPT_FEEDS;
                insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceClaimsAuditReportFeeds, sqlConnection, sqlTransaction);
                Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", CXCSubstantiationDataExtractor.Constants.TBL_CLAIMS_AUD_RPT_FEEDS, " table in target: ", insertCount));
                totalInsertCount += insertCount;
                
            }
            else
            {
                Helper.AddMessageToLog(log, "No. of ClaimsAuditReportFeed records retrieved from ConsolidatedClaim table in source: 0");

            }

            DataTable dtSourceClaimsAuditReportClmToBeReveiwed = GetDataTable(_sourceDBDataAccessor, SQLSource.GetClaimsAuditReportClmToBeReviewedSql(tpaId));

            if (dtSourceClaimsAuditReportClmToBeReveiwed != null && dtSourceClaimsAuditReportClmToBeReveiwed.Rows.Count > 0)
            {
                Helper.AddMessageToLog(log, String.Concat("No. of AuditReportClmToBeReveiwed records retrieved from ConsolidatedClaim table in source: ", dtSourceClaimsAuditReportClmToBeReveiwed.Rows.Count));
                DataColumn id = dtSourceClaimsAuditReportClmToBeReveiwed.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                id.SetOrdinal(0);
                dtSourceClaimsAuditReportClmToBeReveiwed.TableName = CXCSubstantiationDataExtractor.Constants.TBL_CLAIMS_AUD_RPT_CLMS_TO_BE_REVIEWED;
                insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceClaimsAuditReportClmToBeReveiwed, sqlConnection, sqlTransaction);
                totalInsertCount += insertCount;
                Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", CXCSubstantiationDataExtractor.Constants.TBL_CLAIMS_AUD_RPT_CLMS_TO_BE_REVIEWED, " table in target: ", insertCount));
            }
            else
            {
                Helper.AddMessageToLog(log, "No. of AuditReportClmToBeReveiwed records retrieved from ConsolidatedClaim table in source: 0");
            }


            return totalInsertCount;
        }

        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }

    }
}

