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
    public class EmployerReportExtract
    {
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(EmployerReportExtract));

        public EmployerReportExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, string tpaId)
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
                        #region Delete data from EmployerReport Table
                        //We would Truncate the EmployerReport everytime before repopulating it again                       
                        _targetDBDataAccessor.UpdateData("Truncate table " + targetTableName, null, sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log,"Truncated table " + targetTableName);
                        #endregion

                        DataTable dtSourceEmployerReportYear = GetDataTable(_sourceDBDataAccessor, SQLSource.GetYearFOrEmployerStatsSql(_tpaId));

                        if (dtSourceEmployerReportYear != null && dtSourceEmployerReportYear.Rows.Count > 0)
                        {
                            Helper.AddMessageToLog(log, "No. of Years for which EmployerReportData exists: " + dtSourceEmployerReportYear.Rows.Count);
                            foreach (DataRow dr in dtSourceEmployerReportYear.Rows)
                            {
                                Helper.AddMessageToLog(log, "Populating Employer Report for Year " + Convert.ToString(dr[0]));
                                insertCount += PopulateEmployerReport(Convert.ToInt32(dr[0]), targetTableName, sqlConnection, sqlTransaction);
                                
                            }

                            Helper.AddMessageToLog(log, String.Concat("Total No. of rows inserted in ", targetTableName, " table in target: ", insertCount));
                        }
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


        private long PopulateEmployerReport(int year, string tableName, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            long insertCount = 0;
            DataTable dtSourceEmployerReport = GetDataTable(_sourceDBDataAccessor, SQLSource.GetEmployerReportFromDebitCardTransactionSql(_tpaId, year));


            if (dtSourceEmployerReport != null && dtSourceEmployerReport.Rows.Count > 0)
            {
                Helper.AddMessageToLog(log, String.Concat("No. of EmployerReport records for the year ", year, " retrieved from DebitCardTxn table in source: ", dtSourceEmployerReport.Rows.Count));
                DataColumn id = dtSourceEmployerReport.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                id.SetOrdinal(0);
                dtSourceEmployerReport.TableName = tableName;
                insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceEmployerReport, sqlConnection, sqlTransaction);
                Helper.AddMessageToLog(log, String.Concat(" No. of rows inserted for year ", year, " in ", tableName, " table in target: ", insertCount));
            }
            else
            {
                Helper.AddMessageToLog(log, String.Concat("No. of EmployerReport records for the year ", year, " retrieved from DebitCardTxn table in source: 0"));
            }

            return insertCount;
        }

        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }

    }
}

