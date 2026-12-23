using CXCDataAccess.Source.Implementation;
using CXCSubstantiationDataExtractor.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading;
using log4net;


namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class DashBoardExtract
    {
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(DashBoardExtract));

        public DashBoardExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, string tpaId)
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
                        #region Delete data from DashBoard Table
                        //We would Truncate the dashboardTable everytime before repopulating the metrics again 
                        _targetDBDataAccessor.UpdateData("Truncate table " + targetTableName, null, sqlConnection, sqlTransaction);
                        Helper.AddMessageToLog(log,"Truncated Table " + targetTableName);
                        #endregion


                        DataTable dtSourceDashBoardData = GetDataTable(_sourceDBDataAccessor, SQLSource.GetDashBoardDataSql(_tpaId));
                        if (dtSourceDashBoardData.Rows.Count > 0)
                        {
                            Helper.AddMessageToLog(log, String.Concat("No. of Dashboard records retrieved from Metric table in source: ", dtSourceDashBoardData.Rows.Count));
                            DataColumn id = dtSourceDashBoardData.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                            id.SetOrdinal(0);
                            dtSourceDashBoardData.TableName = targetTableName;
                            insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceDashBoardData, sqlConnection, sqlTransaction);
                            Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", targetTableName, " table in target: " + insertCount));
                        }
                        else
                        {
                            Helper.AddMessageToLog(log, "No. of Dashboard records retrieved from Metric table in source: 0");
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


        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }

    }
}

