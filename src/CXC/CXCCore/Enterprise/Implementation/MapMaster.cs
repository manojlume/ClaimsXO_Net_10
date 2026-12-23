using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using CXCCore.Model;
using CXCDataAccess.Source.Interface;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;

namespace CXCCore.Enterprise.Implementation
{
    public class MapMaster
    {
        private readonly IDictionary<string, string> typeToMapId = new Dictionary<string, string>();
        private readonly IDictionary<string, string> typeToTableMap = new Dictionary<string, string>();
        private readonly IDictionary<string, XmlColumnMap> xmlColumMapByType = new Dictionary<string, XmlColumnMap>();

        public MapMaster()
        {
        }

        public void Populate(IDataAccessor dataAccessor)
        {
            PopulateColumnMap(dataAccessor);
            PopulateXmlColumnMap(dataAccessor);
        }

        private void PopulateColumnMap(IDataAccessor dataAccessor)
        {
            SqlWithParameters sqlWithParameters = SQLSource.GenSelectSqlForCXCMapMaster();
            Dictionary<int, Hashtable> columnMapData = (Dictionary<int, Hashtable>)dataAccessor.GetData(sqlWithParameters.Sql, sqlWithParameters.Parameters);

            foreach (int thisRow in columnMapData.Keys)
            {
                Hashtable tableRowData = columnMapData[thisRow];

                string mapType = tableRowData["MapType"].ToString();
                string mapId = tableRowData["MapId"].ToString();
                string tableName = tableRowData["TableName"].ToString();

                try
                {
                    typeToMapId.Add(mapType, mapId);
                    typeToTableMap.Add(mapType, tableName);
                    
                }
                catch (Exception e)
                {
                    StringBuilder errMsg = new StringBuilder("Error adding to map MapId=").Append(mapId).Append(" and TableName=").Append(tableName);
                    throw new CXCConfigException(errMsg.ToString(), e);
                }
            }
        }

        private void PopulateXmlColumnMap(IDataAccessor dataAccessor)
        {
            foreach (KeyValuePair<string, string> typeIdMap in typeToMapId)
            {
                string mapType = typeIdMap.Key;
                string mapId = typeIdMap.Value;

                SqlWithParameters sqlWithParameters = SQLSource.GenSelectSqlForCXCMap(mapId);
                Dictionary<int, Hashtable> columnMapData = (Dictionary<int, Hashtable>)dataAccessor.GetData(sqlWithParameters.Sql, sqlWithParameters.Parameters);

                XmlColumnMap xmlColumnMap = new XmlColumnMap();

                foreach (int thisRow in columnMapData.Keys)
                {
                    Hashtable tableRowData = columnMapData[thisRow];

                    string tableColumnName = tableRowData["TableColumnName"].ToString();
                    string mappedXMLElem = tableRowData["ColumnName"].ToString();

                    try
                    {
                        xmlColumnMap.Add(mappedXMLElem, tableColumnName);
                    }
                    catch (Exception e)
                    {
                        StringBuilder errMsg = new StringBuilder("Error adding to map for MapType ").Append(mapType).Append(" for TableColumnName=").Append(tableColumnName);
                        throw new CXCConfigException(errMsg.ToString(), e);
                    }
                }

                try
                {
                    xmlColumMapByType.Add(mapType, xmlColumnMap);
                }
                catch (Exception e)
                {
                    StringBuilder errMsg = new StringBuilder("Error adding to map MapType=").Append(mapType);
                    throw new CXCConfigException(errMsg.ToString(), e);
                }
            }

        }

        public XmlColumnMap GetXmlColumnMap(string mapType)
        {
            try
            {
                return xmlColumMapByType[mapType];
            }
            catch (Exception e)
            {
                StringBuilder errMsg = new StringBuilder("Error getting ColumnMap for MapType=").Append(mapType);
                throw new CXCConfigException(errMsg.ToString(), e);
            }
        }

        public string GetTableNameForMap(string mapType)
        {
            try
            {
                return typeToTableMap[mapType];
            }
            catch (Exception e)
            {
                StringBuilder errMsg = new StringBuilder("Error getting TableColumnnMap for MapType=").Append(mapType);
                throw new CXCConfigException(errMsg.ToString(), e);
            }
        }
    }
}
