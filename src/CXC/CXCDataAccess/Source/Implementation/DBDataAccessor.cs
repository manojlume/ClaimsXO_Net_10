using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using Microsoft.Data.SqlClient;
using CXCDataAccess.Config;
using CXCDataAccess.Model;
using CXCDataAccess.Source.Interface;
using log4net;
using System.Text;
using System.Linq;


namespace CXCDataAccess.Source.Implementation
{
    public class DBDataAccessor : IDataAccessor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(DBDataAccessor));
        protected Int16 commandTimeOut= 0;

        private readonly string _connectionString;

        public DBDataAccessor()
        {
            commandTimeOut = Convert.ToInt16(DBConfig.GetDBParam(Constants.DB_PARAM_COMMAND_TIME_OUT));
        }


        public DBDataAccessor(string connectionString, Int16 commandTimeOut)
        {
            _connectionString = connectionString;
            DBConnection.Instance.ConnectionString = connectionString;
            
            this.commandTimeOut = commandTimeOut;
        }


        public DBDataAccessor(string connectionString)
        {
            _connectionString = connectionString;
            DBConnection.Instance.ConnectionString = connectionString;
        }

        
        public SqlConnection GetNewConnection()
        {
            return GetConnection();
        }


        public SqlTransaction BeginNewTransactionForConnection (SqlConnection sqlConnection)
        {
            if (sqlConnection.State == ConnectionState.Closed)
            {
                sqlConnection.Open();
            }
            return sqlConnection.BeginTransaction();
        }

 
        public IDictionary<int, Hashtable> GetData(string sqlQuery, HashSet<Parameter> parameterList)
        {
            log.Debug("Query: " + sqlQuery);

            int rowNumber = 0;
            Dictionary<int, Hashtable> dbData = new Dictionary<int, Hashtable>();

            using (SqlConnection thisSqlConnection = GetConnection())
            {
                SqlCommand command = GetSqlCommand(sqlQuery, parameterList, thisSqlConnection);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Hashtable dbRowData = new Hashtable();
                    for (int column = 0; column < reader.FieldCount; column++)
                    {
                        dbRowData.Add(reader.GetName(column), reader.GetValue(column));
                    }
                    rowNumber++;
                    dbData.Add(rowNumber, dbRowData);
                }

                reader.Close();
            }

            return dbData;
        }
           
      
        public DataTable GetDataTable(string sqlQuery, HashSet<Parameter> parameterList)
        {
            log.Debug("Query: " + sqlQuery);

            DataTable dtResult = new DataTable("Result");
            using (SqlConnection thisSqlConnection = GetConnection())
            {
                SqlCommand command = GetSqlCommand(sqlQuery, parameterList, thisSqlConnection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                              
                adapter.Fill(dtResult);

                foreach (DataColumn dcResult in dtResult.Columns)
                {
                    dcResult.ReadOnly = false;
                }
                
            }

            return dtResult;
        }
               

        public IDictionary<int, OrderedDictionary> GetOrderedData(string sqlQuery, HashSet<Parameter> parameterList)
        {
            log.Debug("Query: " + sqlQuery);

            int rowNumber = 0;
            Dictionary<int, OrderedDictionary> dbData = new Dictionary<int, OrderedDictionary>();

            using (SqlConnection thisSqlConnection = GetConnection())
            {
                SqlCommand command = GetSqlCommand(sqlQuery, parameterList, thisSqlConnection);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    OrderedDictionary dbRowData = new OrderedDictionary();
                    for (int column = 0; column < reader.FieldCount; column++)
                    {
                        dbRowData.Add(reader.GetName(column), reader.GetValue(column));
                    }
                    rowNumber++;
                    dbData.Add(rowNumber, dbRowData);
                }

                reader.Close();
            }

            return dbData;
        }

        
        public long InsertBulkData(DataTable dt)
        {
            StringBuilder msg = null;
            long insertCount = 0;

            int batchSize =  Convert.ToInt32(DBConfig.GetDBParam(Constants.DB_PARAM_BULK_INSERT_BATCH_SIZE));

            
            using (SqlConnection thisSqlConnection = GetConnection())
            {
                thisSqlConnection.Open();

                if (batchSize > 0 && dt.Rows.Count > batchSize )
                {
                    msg = new StringBuilder("Inserting rows in batch size of ").Append(batchSize);
                    log.Info(msg.ToString());

                    using (SqlTransaction transaction = BeginNewTransactionForConnection(thisSqlConnection))
                    {

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(thisSqlConnection, SqlBulkCopyOptions.Default, transaction))
                        {
                            
                            bulkCopy.BulkCopyTimeout = this.commandTimeOut;

                            bulkCopy.BatchSize = batchSize;
                           
                            bulkCopy.DestinationTableName = dt.TableName;

                            try
                            {
                                bulkCopy.WriteToServer(dt);
                               
                            }
                            catch (Exception ex)
                            {
                                msg = new StringBuilder("Rolling back transaction because of the following exception: ").Append(ex.Message);
                                log.Error(msg.ToString());
                                transaction.Rollback();

                                throw;
                            }
                            transaction.Commit();
                            msg = new StringBuilder("Insert completed");
                            log.Info(msg.ToString());
                            Console.WriteLine(msg.ToString());

                            insertCount = bulkCopy.RowsCopiedCount();
                        }
                        
                    }
                }
                else
                {
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(thisSqlConnection))
                    {
                        bulkCopy.BulkCopyTimeout = this.commandTimeOut;

                        bulkCopy.DestinationTableName = dt.TableName;

                        try
                        {
                            bulkCopy.WriteToServer(dt);
                            msg = new StringBuilder("Inserted completed");
                            log.Info(msg.ToString());
                            Console.WriteLine(msg.ToString());

                            insertCount = bulkCopy.RowsCopiedCount();
                        }
                        catch (Exception ex)
                        {
                            msg = new StringBuilder("Exception: ").Append(ex.Message);
                            log.Error(msg.ToString());

                            throw;
                        }
                    }
                }

            }

            return insertCount;
        }
        

        public long InsertBulkData(DataTable dt, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
             
            StringBuilder msg = null;
            long insertCount = 0;

            if (sqlConnection.State == ConnectionState.Closed)
            {
                sqlConnection.Open();
            }


            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.Default, sqlTransaction))
            {
                bulkCopy.BulkCopyTimeout = this.commandTimeOut;

                int batchSize = Convert.ToInt32(DBConfig.GetDBParam(Constants.DB_PARAM_BULK_INSERT_BATCH_SIZE));
                if (batchSize > 0 && dt.Rows.Count > batchSize)
                {
                    bulkCopy.BatchSize = batchSize;
                    msg = new StringBuilder("Inserting rows in batch size of ").Append(batchSize);
                    log.Info(msg.ToString());
                }

                bulkCopy.DestinationTableName = dt.TableName;
                bulkCopy.WriteToServer(dt);
                msg = new StringBuilder("Insert Completed.");
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());

                insertCount = bulkCopy.RowsCopiedCount();
                
            }
            return insertCount;
        }
        

        public int InsertRowAndReturnID(string insertSql, HashSet<Parameter> parameterList)
        {
            int newID = 0; 
            using (SqlConnection thisSqlConnection = GetConnection())
            {
                var cmd = insertSql + ";SELECT CAST(scope_identity() AS int)";
                using (var insertCommand = GetSqlCommand(cmd, parameterList, thisSqlConnection))
                {
                    newID = (int)insertCommand.ExecuteScalar();
                }
            }

            return newID;
        }
        

        public int InsertRowAndReturnID(string insertSql, HashSet<Parameter> parameterList, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            log.Debug("Insert SQL: " + insertSql);
            int newID = 0;
          
            var cmd = insertSql + ";SELECT CAST(scope_identity() AS int)";
            using (var insertCommand = GetSqlCommand(cmd, parameterList, sqlConnection, sqlTransaction))
            {
                insertCommand.ExecuteScalar();
            }
            return newID;
        }

        
        public int UpdateData(string sqlQuery, HashSet<Parameter> parameterList)
        {
            int updateCount = 0;
            using (SqlConnection thisSqlConnection = GetConnection())
            {
                SqlCommand command = GetSqlCommand(sqlQuery, parameterList, thisSqlConnection);
                updateCount = command.ExecuteNonQuery();
            }

            return updateCount;
        }
        

        public int UpdateData(string sqlQuery, HashSet<Parameter> parameterList, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {

            int updateCount = 0;
            SqlCommand command = GetSqlCommand(sqlQuery, parameterList, sqlConnection, sqlTransaction);
            updateCount = command.ExecuteNonQuery();

            return updateCount;
        }


        public int DeleteData(string sqlQuery, HashSet<Parameter> parameterList)
        {
            
            int deleteCount = 0;

            using (SqlConnection thisSqlConnection = GetConnection())
            {
                SqlCommand command = GetSqlCommand(sqlQuery, parameterList, thisSqlConnection);
                deleteCount = command.ExecuteNonQuery();
            }

            return deleteCount;
        }


        public int DeleteData(string sqlQuery, HashSet<Parameter> parameterList, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            log.Debug("Query: " + sqlQuery);
            int deleteCount = 0;
            sqlQuery = GetSqlWithInClauseParametersExpanded(sqlQuery, parameterList);

            SqlCommand command = GetSqlCommand(sqlQuery, parameterList, sqlConnection, sqlTransaction);
            deleteCount = command.ExecuteNonQuery();

            return deleteCount;
        }

         
        public string GetFullSql(string sqlQuery, HashSet<Parameter> parameterList)
        {
            log.Debug("Query: " + sqlQuery);

            string fullSql = sqlQuery;

            if (!String.IsNullOrEmpty(sqlQuery) && (parameterList != null && parameterList.Count > 0))
            {
                fullSql = GetSqlWithInClauseParametersExpanded(sqlQuery, parameterList);

                foreach (Parameter parameter in parameterList)
                {
                    string parameterName = "@" + parameter.Name;

                    if (parameter.IsAList)
                    {
                        IList values = (IList)parameter.Value;
                        IEnumerator enumerator = values.GetEnumerator();
                        int i = 0;
                        string expandedParameterName = null;
                        while (enumerator.MoveNext())
                        {
                            expandedParameterName = String.Concat(parameterName, ++i);
                            string value = enumerator.Current.ToString();
                            if (parameter.Type.Equals(Constants.DBTYPE_STRING))
                            {
                                value = "'" + value.Trim() + "'";
                            }
                            else if (parameter.Type.Equals(Constants.DBTYPE_DATE))
                            {
                                value = Convert.ToDateTime(value).ToShortDateString();
                                value = "'" + value + "'";
                            }
                            fullSql = fullSql.Replace(expandedParameterName, value);
                        }
                    }
                    else
                    {
                        string value = parameter.Value.ToString();
                        if (parameter.Type.Equals(Constants.DBTYPE_STRING))
                        {
                            value = "'" + value + "'";
                        }
                        else if (parameter.Type.Equals(Constants.DBTYPE_DATE))
                        {
                            value = Convert.ToDateTime(value).ToShortDateString();
                            value = "'" + value + "'";
                        }
                        fullSql = fullSql.Replace(parameterName, value);
                    }


                }
            }

            return fullSql;
        }
        

        protected virtual SqlConnection GetConnection()
        {
            if (String.IsNullOrEmpty(_connectionString))
                return DBConnection.Instance.get();
            else
                return DBConnection.Instance.get(_connectionString);
        }


        private void AddParams(SqlCommand sqlCommand, HashSet<Parameter> parameterList)
        {
            if (parameterList != null)
            {
                foreach (Parameter parameter in parameterList)
                {
                    string parameterName = "@" + parameter.Name;

                    if (parameter.IsAList)
                    {
                        SqlDbType sqlType = GetType(parameter.Type);

                        IList values = (IList)parameter.Value;
                        IEnumerator enumerator = values.GetEnumerator();
                        int i = 0;
                        string expandedParameterName = null;
                        while (enumerator.MoveNext())
                        {
                            expandedParameterName = String.Concat(parameterName, ++i);
                            object value = enumerator.Current;
                            SqlParameter sqlParam = sqlCommand.Parameters.Add(expandedParameterName, sqlType);
                            if (parameter.Type.Equals(Constants.DBTYPE_STRING))
                            {
                                value = value.ToString().Trim();
                            }
                            sqlParam.Value = value;
                            log.Debug("Parameter: " + expandedParameterName + " Value: " + value);
                        }
                    }
                    else
                    {
                        SqlParameter sqlParam = sqlCommand.Parameters.Add(parameterName, GetType(parameter.Type));
                        sqlParam.Value = parameter.Value;
                        log.Debug("Parameter: " + parameter.Name + " Value: " + parameter.Value);
                    }


                }
            }

        }


        private SqlDbType GetType(string typeName)
        {
            SqlDbType sqlDbType = SqlDbType.VarChar;


            if (typeName.Equals(Constants.DBTYPE_DATETIME))
            {
                sqlDbType = SqlDbType.DateTime;
            }
            else if (typeName.Equals(Constants.DBTYPE_DATE))
            {
                sqlDbType = SqlDbType.Date;
            }
            else if (typeName.Equals(Constants.DBTYPE_INT))
            {
                sqlDbType = SqlDbType.Int;
            }
            else if (typeName.Equals(Constants.DBTYPE_SMALL_INT))
            {
                sqlDbType = SqlDbType.SmallInt;
            }

            return sqlDbType;
        }


        private static string GetSqlWithInClauseParametersExpanded(string sqlQuery, HashSet<Parameter> parameterList)
        {
            if (parameterList != null)
            {
                foreach (Parameter parameter in parameterList)
                {
                    if (parameter.IsAList)
                    {
                        IList values = (IList)parameter.Value;
                        StringBuilder inClause = new StringBuilder();
                        for (int i = 0; i < values.Count; i++)
                        {
                            if (i > 0)
                            {
                                inClause.Append(", ");
                            }
                            inClause = inClause.Append("@").Append(parameter.Name).Append(i + 1);
                        }
                        sqlQuery = sqlQuery.Replace("@" + parameter.Name, inClause.ToString());
                    }
                }
            }
            return sqlQuery;
        }


        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "This method uses parameterized sql")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Vulnerability.Blocker", "S3649:User-provided values should be sanitized before use in SQL statements", Justification = "This method uses parameterized sql")]
        private SqlCommand GetSqlCommand(string sqlQuery, HashSet<Parameter> parameterList, SqlConnection sqlConnection, SqlTransaction sqlTransaction=null)
        {
            log.Debug("Query: " + sqlQuery);
            sqlQuery = GetSqlWithInClauseParametersExpanded(sqlQuery, parameterList);
            SqlCommand command = new SqlCommand(sqlQuery, sqlConnection); //NOSONAR
            command.CommandTimeout = commandTimeOut;
            if (sqlTransaction!=null)
            {
                command.Transaction = sqlTransaction;
            }
            AddParams(command, parameterList);
            if (sqlConnection.State == ConnectionState.Closed)
            {
                sqlConnection.Open();
            }
            return command;

        }
   
    }
}



namespace Microsoft.Data.SqlClient
{
    public static class SqlBulkCopyExtension
    {
        public static long RowsCopiedCount(this SqlBulkCopy bulkCopy)
        {
            // Microsoft.Data.SqlClient 6.x stores _rowsCopied as Int64; use the public property instead of reflection.
            return bulkCopy.RowsCopied;
        }
    }
}
