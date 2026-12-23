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

namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class FlagsExtract
    {
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(FlagsExtract));

        public FlagsExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, string tpaId)
        {
            _tpaId = tpaId;
            _sourceDBDataAccessor = sourceDBDataAccessor;
            _targetDBDataAccessor = targetDBDataAccessor;
            _configurationHelper = configurationHelper;
        }

        public long Run(string targetTableName)
        {
            long insertCount = 0;             
            
                ICollection<string> tpaIds = new HashSet<string>
                {
                    _tpaId,
                    Constants.TPAID_CXC
                };

                DataTable dtSourceFlags = GetDataTable(_sourceDBDataAccessor, SQLSource.GetFlagsSql(tpaIds.ToList()));
                if (dtSourceFlags != null && dtSourceFlags.Rows.Count > 0)
                {
                    Helper.AddMessageToLog(log, String.Concat("No. of records retrieved from Flag table in source: ", dtSourceFlags.Rows.Count));
                    DataColumn id = dtSourceFlags.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                    id.SetOrdinal(0);
                    dtSourceFlags.TableName = targetTableName;
                    using (SqlConnection sqlConnection = _targetDBDataAccessor.GetNewConnection())
                    {
                        SqlTransaction sqlTransaction = _targetDBDataAccessor.BeginNewTransactionForConnection(sqlConnection);
                        try
                        {
                            #region Delete data from Flags Table
                            //We would Truncate the Flags everytime before repopulating it again                           
                           _targetDBDataAccessor.UpdateData("Truncate table " + targetTableName,null, sqlConnection, sqlTransaction);
                            Helper.AddMessageToLog(log, "Truncated Table " + targetTableName);
                            #endregion

                            insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceFlags, sqlConnection, sqlTransaction);
                            Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", targetTableName, " table in target: ", insertCount));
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
                }
                else
                {
                    Helper.AddMessageToLog(log, "No. of records retrieved from Flag table in source: 0");
                }
               

          
            return insertCount;
        }

        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }
    }
}

