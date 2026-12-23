using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Xml;
using CXCDataAccess.Model;
using CXCDataAccess.Source.Interface;
using CXCCore.Enterprise.Implementation;

namespace CXCCore.Enterprise.Interface
{
    public interface IDataHandler
    {
        void Init(IDataAccessor cxcDataAccessor);

        IDictionary<int, IDictionary<string, object>> GenerateTableDataFromXml(string mapType, XmlDocument doc, string recordElem);

      
        XmlNode GenerateXmlFromTableData(string fileInstanceId, string fileTypeId, string mapType,
           string recordElem, string recordRootElem, XmlNode rootNode, SqlWithParameters sqlWithParameters);
        XmlDocument GenerateXmlFromTableData(string fileInstanceId, string fileTypeId, string mapType,
            string recordElem, string recordRootElem, SqlWithParameters sqlWithParameters);
        XmlDocument GenerateXmlFromTableOrderedData(string fileInstanceId, string fileTypeId, string mapType,
            string recordElem, string recordRootElem, SqlWithParameters sqlWithParameters);



        long InsertBulkData(DataTable dt, IDictionary<int, IDictionary<string, object>> tableData, IDictionary<string, string> parameters);
        long InsertBulkData(DataTable dt);
        long InsertBulkData(DataTable dt, SqlConnection sqlConnection, SqlTransaction sqlTransaction);

        int InsertData(string tableName, IDictionary<int, IDictionary<string, object>> tableData);
        int InsertRowAndReturnID(SqlWithParameters sqlWithParameters);

        int UpdateData(SqlWithParameters sqlWithParameters);

        IDictionary<int, Hashtable> GetData(SqlWithParameters sqlWithParameters);
        IDictionary<int, Hashtable> GetData(string mapType, SqlWithParameters sqlWithParameters);
        

        string GetTableColumnName(string mapType, string mappedColumnName);
        string GetMappedColumnName(string mapType, string tableColumnName);
        bool IsATableColumnName(string mapType, string tableColumnName);
       
        IDictionary<int, Hashtable> GetMappedColumns(IDictionary<int, Hashtable> htblData, string mapType, bool retainUnmappedColumns=true);
        DataTable GetMappedColumns(DataTable dtData, string mapType, bool retainUnmappedColumns = true);
        DataTable GetTableColumns(DataTable dtData, string mapType, bool retainUnmappedColumns = true);

        int DeleteData(SqlWithParameters sqlWithParameters);
        void RenameColumnsToTableColumns(string mapType, DataTable dt);

        
        DataTable GetDataTable(SqlWithParameters sqlWithParameters);

        long FillDataTable(DataTable dtTarget, IDictionary<int, IDictionary<string, object>> tableData, string dateFormat = null);
        long FillDataTable(DataTable dtSource, DataTable dtTarget, string dateFormat = null);

        DataTable GetAuditTrailTable(ICollection<string> claimIds, string fileName, DateTime processedDate);

        DataTable GetAuditTrailTable(ICollection<int> claimIds, string fileName, DateTime processedDate);

        SqlConnection GetNewConnection();
        SqlTransaction BeginNewTransactionForConnection(SqlConnection sqlConnection);
        int InsertRowAndReturnID(SqlWithParameters sqlWithParameters, SqlConnection sqlConnection, SqlTransaction sqlTransaction);
        int UpdateData(SqlWithParameters sqlWithParameters, SqlConnection sqlConnection, SqlTransaction sqlTransaction);
        int DeleteData(SqlWithParameters sqlWithParameters, SqlConnection sqlConnection, SqlTransaction sqlTransaction);
        string GetFullSql(SqlWithParameters sqlWithParameters);
    }
}
