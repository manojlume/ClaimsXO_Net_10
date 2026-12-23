using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Xml;
using CXCCore.Enterprise.Interface;
using CXCCore.Model;
using CXCCore.Utility;
using CXCDataAccess.Model;
using CXCDataAccess.Source.Interface;
using log4net;
using CXCCore.Utility.CustomException;



namespace CXCCore.Enterprise.Implementation
{
    public class DataHandler : IDataHandler
    {
        private static readonly HashSet<String> trueValuesSet = new HashSet<String> { "Y", "YES", "1", "T", "TRUE" };

        private MapMaster mapMaster;

        private static DataHandler instance = new DataHandler();
        private IDataAccessor dataAccessor;
        private static readonly ILog log = LogManager.GetLogger(typeof(DataHandler));

        protected DataHandler()
        {
        }


        public static DataHandler Instance
        {
            get
            {
                return instance;
            }
        }


        public void Init(IDataAccessor cxcDataAccessor)
        {
            instance.dataAccessor = cxcDataAccessor;
            mapMaster = new MapMaster();
            PopulateMapMaster();
        }


        public SqlConnection GetNewConnection()
        {
            return dataAccessor.GetNewConnection();
        }


        public SqlTransaction BeginNewTransactionForConnection(SqlConnection sqlConnection)
        {
            return dataAccessor.BeginNewTransactionForConnection(sqlConnection);
        }


        public long FillDataTable(DataTable dtTarget, IDictionary<int, IDictionary<string, object>> tableData, string dateFormat = null)
        {
            DataRow drTarget;

            foreach (KeyValuePair<int, IDictionary<string, object>> rowData in tableData)
            {
                IDictionary<string, object> myRow = rowData.Value;

                drTarget = dtTarget.NewRow();
                foreach (KeyValuePair<string, object> columnData in myRow)
                {
                    if (dtTarget.Columns[columnData.Key].DataType.Equals(typeof(System.DateTime)))
                    {
                        string columnValue = Convert.ToString(columnData.Value);
                        if (!String.IsNullOrEmpty(columnValue))
                        {
                            try
                            {
                                DateTime dateTime = Helper.ConvertToDate(columnValue, dateFormat);
                                drTarget[columnData.Key] = dateTime;
                            }
                            catch
                            {
                                log.Warn("Unable to parse date: " + columnValue + " in column : " + columnData.Key);
                            }
                        }
                    }
                    else if (dtTarget.Columns[columnData.Key].DataType.Equals(typeof(System.Double)))
                    {
                        string columnValue = Convert.ToString(columnData.Value);

                        if (!String.IsNullOrEmpty(columnValue))
                        {
                            columnValue = columnValue.Trim();
                            if (columnValue[0].Equals('$'))
                            {
                                columnValue = columnValue.Substring(1);
                            }

                            int indexToMinusSign = columnValue.IndexOf('-');
                            if (indexToMinusSign > 0)
                            {
                                columnValue = columnValue.Substring(indexToMinusSign);
                            }
                            double value = Convert.ToDouble(columnValue);
                            drTarget[columnData.Key] = value;
                        }

                    }
                    else
                    {
                        drTarget[columnData.Key] = columnData.Value;
                    }
                }


                dtTarget.Rows.Add(drTarget);
            }

            return dtTarget.Rows.Count;

        }


        public long FillDataTable(DataTable dtSource, DataTable dtTarget, string dateFormat = null)
        {
            DataRow drTarget = null;
            int dataRowIndex = 0;

            foreach (DataRow drSource in dtSource.Rows)
            {
                dataRowIndex++;
                drTarget = dtTarget.NewRow();
                foreach (DataColumn dcTarget in dtTarget.Columns)
                {
                    string targetColumnName = dcTarget.ColumnName;
                    if (dtSource.Columns.Contains(targetColumnName))
                    {
                        if (dtTarget.Columns[targetColumnName].DataType.Equals(typeof(System.DateTime)))
                        {
                            string columnValue = Convert.ToString(drSource[targetColumnName]);
                            if (!String.IsNullOrEmpty(columnValue))
                            {
                                try
                                {
                                    DateTime dateTime = Helper.ConvertToDate(columnValue, dateFormat);
                                    drTarget[targetColumnName] = dateTime;
                                }
                                catch
                                {
                                    StringBuilder warnMsg = new StringBuilder("Unable to parse date  ").Append(columnValue).Append(" in column ").Append(targetColumnName).Append(" in data row ").Append(dataRowIndex);
                                    log.Warn(warnMsg.ToString());
                                }
                            }
                        }
                        else if (dtTarget.Columns[targetColumnName].DataType.Equals(typeof(System.Double)))
                        {

                            string columnValue = Convert.ToString(drSource[targetColumnName]);
                            try
                            {
                                if (!String.IsNullOrEmpty(columnValue))
                                {
                                    columnValue = columnValue.Trim();

                                    bool addMinusSymbol = false;

                                    if (columnValue[0].Equals('(') && columnValue[columnValue.Length - 1].Equals(')'))
                                    {
                                        columnValue = columnValue.Substring(1, columnValue.Length - 2);
                                        addMinusSymbol = true;
                                    }

                                    columnValue = columnValue.Replace("$", "");
                                    columnValue = columnValue.Replace(" ", "");
                                    int indexToMinusSign = columnValue.IndexOf('-');
                                    if (indexToMinusSign > 0)
                                    {
                                        columnValue = columnValue.Substring(indexToMinusSign);
                                    }



                                    if (addMinusSymbol)
                                    {
                                        columnValue = String.Concat("-", columnValue);
                                    }

                                    double value = Convert.ToDouble(columnValue);
                                    drTarget[targetColumnName] = value;
                                }
                            }
                            catch(Exception ex)
                            {
                                StringBuilder errorMsg= new StringBuilder("Unable to parse amount  ").Append(columnValue).Append(" in column ").Append(targetColumnName).Append(" in data row " ).Append(dataRowIndex);
                                Console.WriteLine(errorMsg);
                                log.Error(errorMsg);
                                throw new CXCCore.Utility.CustomException.CXCInvalidAmountException(new CXCExceptionContext {Amount = Convert.ToString(drSource[targetColumnName])}, ex);
                            }

                        }
                        else if (dtTarget.Columns[targetColumnName].DataType.Equals(typeof(System.Boolean)))
                        {
                            string columnValue = Convert.ToString(drSource[targetColumnName]);
                            drTarget[targetColumnName] = StringToBool(columnValue);
                        }
                        else
                        {
                            drTarget[targetColumnName] = drSource[targetColumnName];
                        }
                    }
                }
                dtTarget.Rows.Add(drTarget);
            }
            return dtTarget.Rows.Count;
        }


        public long InsertBulkData(DataTable dt, IDictionary<int,
            IDictionary<string, object>> tableData, IDictionary<string, string> parameters)
        {
            long insertCount = 0;
            DataRow row;

            foreach (KeyValuePair<int, IDictionary<string, object>> rowData in tableData)
            {
                IDictionary<string, object> myRow = rowData.Value;

                row = dt.NewRow();
                foreach (KeyValuePair<string, object> columnData in myRow)
                {
                    if (dt.Columns[columnData.Key].DataType.Equals(typeof(System.DateTime)))
                    {
                        /*string fullDate = columnData.Value.ToString();
                        int yearDate = Int32.Parse(fullDate.Substring(0, 4));
                        int monthDate = Int32.Parse(fullDate.Substring(5, 2));
                        int dayDate = Int32.Parse(fullDate.Substring(8, 2));

                        DateTime dateTime = new DateTime(yearDate, monthDate, dayDate);*/

                        string columnValue = Convert.ToString(columnData.Value);
                        if (!String.IsNullOrEmpty(columnValue))
                        {
                            try
                            {
                                DateTime dateTime = Helper.ConvertToDate(columnValue);
                                row[columnData.Key] = dateTime;
                            }
                            catch
                            {
                                log.Warn("Unable to parse date: " + columnValue + " in column : " + columnData.Key);
                            }
                        }
                    }
                    else
                    {
                        row[columnData.Key] = columnData.Value;
                    }
                }

                // Add File Type & Instance data
                foreach (string columnName in parameters.Keys)
                {
                    row[columnName] = parameters[columnName];
                }

                dt.Rows.Add(row);
            }

            insertCount = dataAccessor.InsertBulkData(dt);

            return insertCount;
        }


        public long InsertBulkData(DataTable dt)
        {
            long insertCount = dataAccessor.InsertBulkData(dt);
            return insertCount;
        }


        public long InsertBulkData(DataTable dt, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            long insertCount = dataAccessor.InsertBulkData(dt, sqlConnection, sqlTransaction);
            return insertCount;
        }


        public int InsertData(string tableName, IDictionary<int, IDictionary<string, object>> tableData)
        {
            int insertCount = 0;
            bool firstColumn = true;

            StringBuilder insertSql = new StringBuilder();
            StringBuilder valuesSql = null;
            foreach (int rowIndex in tableData.Keys)
            {
                IDictionary<string, object> tableRow = tableData[rowIndex];
                insertSql.Append("insert into ").Append(tableName).Append(" (");
                valuesSql = new StringBuilder(") values (");
                firstColumn = true;
                foreach (string tableRowColumnName in tableRow.Keys)
                {
                    object value = tableRow[tableRowColumnName];
                    bool wrapInQuotes = false;

                    if (value.GetType().FullName == "System.String" || value.GetType().FullName == "System.DateTime")
                    {
                        wrapInQuotes = true;
                    }

                    if (!firstColumn)
                    {
                        insertSql.Append(", ");
                        valuesSql.Append(", ");
                    }
                    else
                    {
                        firstColumn = false;
                    }

                    insertSql.Append(tableRowColumnName);
                    if (wrapInQuotes && value != null)
                    {
                        valuesSql.Append("'");
                    }
                    valuesSql.Append(value);
                    if (wrapInQuotes && value != null)
                    {
                        valuesSql.Append("'");
                    }
                }
                insertSql.Append(valuesSql).Append(");\r\n");
            }


            insertCount = dataAccessor.UpdateData(insertSql.ToString(), null);
            return insertCount;
        }


        public int UpdateData(SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.UpdateData(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }


        public int UpdateData(SqlWithParameters sqlWithParameters, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            int updateCount = 0;

            updateCount = dataAccessor.UpdateData(sqlWithParameters.Sql, sqlWithParameters.Parameters, sqlConnection, sqlTransaction);

            return updateCount;
        }


        public IDictionary<int, Hashtable> GetData(SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetData(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }


        public int DeleteData(SqlWithParameters sqlWithParameters)
        {
            int deleteCount = 0;

            deleteCount = dataAccessor.DeleteData(sqlWithParameters.Sql,sqlWithParameters.Parameters);

            return deleteCount;
        }


        public int DeleteData(SqlWithParameters sqlWithParameters, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            int deleteCount = 0;

            deleteCount = dataAccessor.DeleteData(sqlWithParameters.Sql, sqlWithParameters.Parameters, sqlConnection, sqlTransaction);

            return deleteCount;
        }


        public int InsertRowAndReturnID(SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.InsertRowAndReturnID(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }


        public int InsertRowAndReturnID(SqlWithParameters sqlWithParameters, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
            return dataAccessor.InsertRowAndReturnID(sqlWithParameters.Sql, sqlWithParameters.Parameters, sqlConnection, sqlTransaction);
        }


        public IDictionary<int, IDictionary<string, object>> GenerateTableDataFromXml(string mapType, XmlDocument doc, string recordElem)
        {
            IDictionary<int, IDictionary<string, object>> tableData = new Dictionary<int, IDictionary<string, object>>();

            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);

            int rowNumber = 0;

            foreach (XmlNode filterRecordNode in doc.GetElementsByTagName(recordElem))
            {
                IDictionary<string, object> rowData = new Dictionary<string, object>();

                foreach (XmlNode recordFieldNode in filterRecordNode.ChildNodes)
                {
                    string xmlElem = recordFieldNode.Name;
                    string textValue = recordFieldNode.InnerText;

                    if (!String.IsNullOrEmpty(textValue))
                    {
                        textValue = textValue.Trim();
                    }

                    string tableColumn = xcm.GetTableColumnForXmlElem(xmlElem);

                    if (!string.IsNullOrEmpty(tableColumn))
                        rowData.Add(tableColumn, textValue);
                }

                tableData.Add(rowNumber, rowData);

                rowNumber++;
            }

            return tableData;
        }


        public string GetTableColumnName(string mapType, string mappedColumnName)
        {
            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);
            string tableColumnName = xcm.GetTableColumnForXmlElem(mappedColumnName);
            return tableColumnName;
        }


        public string GetMappedColumnName(string mapType, string tableColumnName)
        {
            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);
            string mappedColumnName = xcm.GetXmlElemForTableColumn(tableColumnName);
            return mappedColumnName;
        }


        public bool IsATableColumnName(string mapType, string tableColumnName)
        {
            bool result = false;
            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);
            string mappedColumnName = xcm.GetXmlElemForTableColumn(tableColumnName);

            if (!String.IsNullOrEmpty(mappedColumnName))
            {
                result = true;
            }
            return result;
        }


        public XmlColumnMap GetColumnMap(string mapType)
        {
            return this.mapMaster.GetXmlColumnMap(mapType);
        }


        public IDictionary<int, Hashtable> GetMappedColumns(IDictionary<int, Hashtable> htblData, string mapType, bool retainUnmappedColumns = true)
        {
            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);
            IDictionary<int, Hashtable> htblDataWithMappedColumns = new Dictionary<int, Hashtable>();

            foreach (int curRowId in htblData.Keys)
            {
                Hashtable htblDataRow = htblData[curRowId];
                Hashtable htblNewDataRow = new Hashtable();

                foreach (string curColName in htblDataRow.Keys)
                {
                    string mappedColumnName = xcm.GetXmlElemForTableColumn(curColName);
                    if (retainUnmappedColumns && String.IsNullOrEmpty(mappedColumnName))
                    {
                        mappedColumnName = curColName;
                    }

                    if (!String.IsNullOrEmpty(mappedColumnName))
                    {
                        string columnValue = Convert.ToString(htblDataRow[curColName]);
                        if (columnValue != null)
                        {
                            columnValue = columnValue.Trim();
                        }
                        htblNewDataRow.Add(mappedColumnName, columnValue);
                    }

                }
                htblDataWithMappedColumns.Add(curRowId, htblNewDataRow);
            }

            return htblDataWithMappedColumns;
        }


        public DataTable GetMappedColumns(DataTable dtData, string mapType, bool retainUnmappedColumns = true)
        {
            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);
            List<String> deleteColumns = new List<String>();
            foreach (DataColumn dcData in dtData.Columns)
            {
                string curColName = dcData.ColumnName;
                string mappedColumnName = xcm.GetXmlElemForTableColumn(curColName);
                if (retainUnmappedColumns && String.IsNullOrEmpty(mappedColumnName))
                {
                    mappedColumnName = curColName;
                }

                if (!String.IsNullOrEmpty(mappedColumnName))
                {
                    dtData.Columns[curColName].ColumnName = mappedColumnName;
                }
                else
                {
                    deleteColumns.Add(curColName);
                }
            }
            foreach (string columnName in deleteColumns)
            {
                dtData.Columns.Remove(columnName);
            }

            return dtData;
        }


        public DataTable GetTableColumns(DataTable dtData, string mapType, bool retainUnmappedColumns = true)
        {
            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);
            List<String> deleteColumns = new List<String>();
            foreach (DataColumn dcData in dtData.Columns)
            {
                string curColName = dcData.ColumnName;
                string tableColumnName = xcm.GetTableColumnForXmlElem(curColName);
                if (retainUnmappedColumns && String.IsNullOrEmpty(tableColumnName))
                {
                    tableColumnName = curColName;
                }

                if (!String.IsNullOrEmpty(tableColumnName))
                {
                    dtData.Columns[curColName].ColumnName = tableColumnName;
                }
                else
                {
                    deleteColumns.Add(curColName);
                }
            }
            foreach (string columnName in deleteColumns)
            {
                dtData.Columns.Remove(columnName);
            }

            return dtData;
        }


        public IDictionary<int, Hashtable> GetData(string mapType, SqlWithParameters sqlWithParameters)
        {
            IDictionary<int, Hashtable> htblData = dataAccessor.GetData(sqlWithParameters.Sql, sqlWithParameters.Parameters);
            IDictionary<int, Hashtable> htblDataWithMappedColumns = GetMappedColumns(htblData, mapType, true);
            return htblDataWithMappedColumns;
        }


        public XmlNode GenerateXmlFromTableData(string fileInstanceId, string fileTypeId, string mapType,
            string recordElem, string recordRootElem, XmlNode rootNode, SqlWithParameters sqlWithParameters)
        {

            XmlDocument generatedXml = rootNode.OwnerDocument;

            XmlNode recordsRootElem = generatedXml.CreateElement(recordRootElem);
            rootNode.AppendChild(recordsRootElem);

            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);

            string tableName = this.mapMaster.GetTableNameForMap(mapType);

            string getDataSQL = "SELECT * FROM " + tableName;
            HashSet<Parameter> parameterList = null;

            if (!string.IsNullOrEmpty(sqlWithParameters.Sql))
            {
                getDataSQL = sqlWithParameters.Sql;
                parameterList=sqlWithParameters.Parameters;
            }

            IDictionary<int, Hashtable> tableData = dataAccessor.GetData(getDataSQL, parameterList);

            foreach (int thisRow in tableData.Keys)
            {
                Hashtable tableRowData = tableData[thisRow];

                XmlElement recordsElem = generatedXml.CreateElement(recordElem);

                foreach (string columnName in tableRowData.Keys)
                {
                    string xmlElemForColumn = xcm.GetXmlElemForTableColumn(columnName);
                    string xmlElemText = tableRowData[columnName].ToString();

                    if (!string.IsNullOrEmpty(xmlElemForColumn))
                    {
                        XmlElement dataRecord = generatedXml.CreateElement(xmlElemForColumn.Trim());
                        if (!string.IsNullOrEmpty(xmlElemText))
                        {
                            XmlText recordValue = generatedXml.CreateTextNode(xmlElemText.Trim());
                            dataRecord.AppendChild(recordValue);
                        }

                        recordsElem.AppendChild(dataRecord);
                    }
                }

                recordsRootElem.AppendChild(recordsElem);
            }

            return recordsRootElem;
        }


        public XmlDocument GenerateXmlFromTableData(string fileInstanceId, string fileTypeId, string mapType,
            string recordElem, string recordRootElem, SqlWithParameters sqlWithParameters)
        {
            XmlDocument generatedXml = new XmlDocument();

            XmlElement recordsRootElem = generatedXml.CreateElement(recordRootElem);
            generatedXml.AppendChild(recordsRootElem);

            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);

            string tableName = this.mapMaster.GetTableNameForMap(mapType);

            string getDataSQL = "SELECT * FROM " + tableName;
            HashSet<Parameter> parameterList = null;

            if (!string.IsNullOrEmpty(sqlWithParameters.Sql))
            {
                getDataSQL = sqlWithParameters.Sql;
                parameterList = sqlWithParameters.Parameters;
            }


            IDictionary<int, Hashtable> tableData = dataAccessor.GetData(getDataSQL, parameterList);

            foreach (int thisRow in tableData.Keys)
            {
                Hashtable tableRowData = tableData[thisRow];

                XmlElement recordsElem = generatedXml.CreateElement(recordElem);

                foreach (string columnName in tableRowData.Keys)
                {
                    string xmlElemForColumn = xcm.GetXmlElemForTableColumn(columnName);
                    string xmlElemText = tableRowData[columnName].ToString();

                    if (!string.IsNullOrEmpty(xmlElemForColumn))
                    {
                        XmlElement dataRecord = generatedXml.CreateElement(xmlElemForColumn.Trim());
                        if (!string.IsNullOrEmpty(xmlElemText))
                        {
                            XmlText recordValue = generatedXml.CreateTextNode(xmlElemText.Trim());
                            dataRecord.AppendChild(recordValue);
                        }

                        recordsElem.AppendChild(dataRecord);
                    }
                }

                recordsRootElem.AppendChild(recordsElem);
            }

            return generatedXml;
        }

        public XmlDocument GenerateXmlFromTableOrderedData(string fileInstanceId, string fileTypeId, string mapType,
                    string recordElem, string recordRootElem, SqlWithParameters sqlWithParameters)
        {
            XmlDocument generatedXml = new XmlDocument();

            XmlElement recordsRootElem = generatedXml.CreateElement(recordRootElem);
            generatedXml.AppendChild(recordsRootElem);

            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);

            string tableName = this.mapMaster.GetTableNameForMap(mapType);

            string getDataSQL = "SELECT * FROM " + tableName;
            HashSet<Parameter> parameterList = null;

            if (!string.IsNullOrEmpty(sqlWithParameters.Sql))
            {
                getDataSQL = sqlWithParameters.Sql;
                parameterList = sqlWithParameters.Parameters;
            }

            IDictionary<int, OrderedDictionary> tableData = dataAccessor.GetOrderedData(getDataSQL, parameterList);

            foreach (int thisRow in tableData.Keys)
            {
                OrderedDictionary tableRowData = tableData[thisRow];

                XmlElement recordsElem = generatedXml.CreateElement(recordElem);

                foreach (string columnName in tableRowData.Keys)
                {
                    string xmlElemForColumn = xcm.GetXmlElemForTableColumn(columnName);
                    string xmlElemText = tableRowData[columnName].ToString();

                    if (!string.IsNullOrEmpty(xmlElemForColumn))
                    {
                        XmlElement dataRecord = generatedXml.CreateElement(xmlElemForColumn.Trim());
                        if (!string.IsNullOrEmpty(xmlElemText))
                        {
                            XmlText recordValue = generatedXml.CreateTextNode(xmlElemText);
                            dataRecord.AppendChild(recordValue);
                        }

                        recordsElem.AppendChild(dataRecord);
                    }
                }

                recordsRootElem.AppendChild(recordsElem);
            }

            return generatedXml;
        }


        public void RenameColumnsToTableColumns(string mapType, DataTable dt)
        {

            XmlColumnMap xcm = this.mapMaster.GetXmlColumnMap(mapType);

            foreach (DataColumn dc in dt.Columns)
            {
                string tableColumnName = xcm.GetTableColumnForXmlElem(dc.ColumnName);
                dc.ColumnName = tableColumnName;
            }

        }


        public DataTable GetDataTable(SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }


        public DataTable GetAuditTrailTable(ICollection<string> claimIds, string fileName, DateTime processedDate)
        {
            DataTable dtAudtTrail = DataModelHandler.MakeAuditTrailTable();
            foreach (string claimId in claimIds)
            {
                DataRow drAuditTrail = dtAudtTrail.NewRow();
                drAuditTrail[CoreConstants.DBCOLUMN_ID] = claimId;
                drAuditTrail[CoreConstants.DBCOLUMN_TYPE] = CoreConstants.INFO_CLAIM;
                drAuditTrail[CoreConstants.DBCOLUMN_FILE_NAME] = fileName;
                drAuditTrail[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
                dtAudtTrail.Rows.Add(drAuditTrail);

            }
            dtAudtTrail.AcceptChanges();
            return dtAudtTrail;

        }


        public DataTable GetAuditTrailTable(ICollection<int> claimIds, string fileName, DateTime processedDate)
        {
            DataTable dtAudtTrail = DataModelHandler.MakeAuditTrailTable();
            foreach (long id in claimIds)
            {
                DataRow drAuditTrail = dtAudtTrail.NewRow();
                drAuditTrail[CoreConstants.DBCOLUMN_ID] = id;
                drAuditTrail[CoreConstants.DBCOLUMN_TYPE] = CoreConstants.INFO_CLAIM;
                drAuditTrail[CoreConstants.DBCOLUMN_FILE_NAME] = fileName;
                drAuditTrail[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
                dtAudtTrail.Rows.Add(drAuditTrail);

            }
            dtAudtTrail.AcceptChanges();
            return dtAudtTrail;

        }


        public static void AddParameter(string parameterName, string value, HashSet<Parameter> parameterList, string dbtype)
        {
            if (value == null || value.Trim().Equals(""))
            {
                parameterList.Add(new Parameter(parameterName, DBNull.Value, dbtype));
            }
            else
            {
                parameterList.Add(new Parameter(parameterName, value.Trim(), dbtype));
            }
        }


        public string GetFullSql(SqlWithParameters sqlWithParameters)
        {
            string fullSql = dataAccessor.GetFullSql(sqlWithParameters.Sql, sqlWithParameters.Parameters);
            return fullSql;
        }


        private void PopulateMapMaster()
        {
            mapMaster.Populate(dataAccessor);
        }


        private static bool? StringToBool(string value)
        {
            bool? result = null;
            if (!String.IsNullOrEmpty(value))
            {
                result = false;
                foreach (string trueValue in trueValuesSet)
                {
                    if (value.Trim().Equals(trueValue, StringComparison.CurrentCultureIgnoreCase))
                    {
                        result = true;
                    }
                }
            }
            return result;
        }


    }



    public class SqlWithParameters
    {
        private readonly HashSet<Parameter> parameters = new HashSet<Parameter>();

        public string Sql { get; set; }
        public HashSet<Parameter> Parameters { get { return parameters; } }
        public void AddParameter(Parameter parameter)
        {
            parameters.Add(parameter);
        }


    }
}
