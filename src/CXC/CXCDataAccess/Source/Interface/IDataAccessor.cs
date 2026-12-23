using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using Microsoft.Data.SqlClient;
using CXCDataAccess.Model;

namespace CXCDataAccess.Source.Interface
{
    public interface IDataAccessor
    {

        IDictionary<int, Hashtable> GetData(string sqlQuery, HashSet<Parameter> parameterList);
        IDictionary<int, OrderedDictionary> GetOrderedData(string sqlQuery, HashSet<Parameter> parameterList);
        long InsertBulkData(DataTable dt);
        long InsertBulkData(DataTable dt, SqlConnection sqlConnection, SqlTransaction sqlTransaction);
        int InsertRowAndReturnID(string insertSql, HashSet<Parameter> parameterList);
        int UpdateData(string sqlQuery, HashSet<Parameter> parameterList);
        int DeleteData(string sqlQuery, HashSet<Parameter> parameterList);
        DataTable GetDataTable(string sqlQuery, HashSet<Parameter> parameterList);
        SqlConnection GetNewConnection();
        SqlTransaction BeginNewTransactionForConnection (SqlConnection sqlConnection);
        int InsertRowAndReturnID(string insertSql, HashSet<Parameter> parameterList, SqlConnection sqlConnection, SqlTransaction sqlTransaction);
        int UpdateData(string sqlQuery, HashSet<Parameter> parameterList, SqlConnection sqlConnection, SqlTransaction sqlTransaction);
        int DeleteData(string sqlQuery, HashSet<Parameter> parameterList, SqlConnection sqlConnection, SqlTransaction sqlTransaction);
       
        string GetFullSql(string sqlQuery, HashSet<Parameter> parameterList);


       
    }
}
