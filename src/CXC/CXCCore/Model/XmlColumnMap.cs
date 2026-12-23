using System;
using System.Collections.Generic;

namespace CXCCore.Model
{
    public class XmlColumnMap
    {
        private readonly IDictionary<string, string> xmlElemToTableColumnMap = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);
        private readonly IDictionary<string, string> tableColumnToXmlElemMap = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

        public XmlColumnMap()
        {
        }

        public void Add(string xmlElem, string column)
        {
            xmlElemToTableColumnMap.Add(xmlElem, column);
            tableColumnToXmlElemMap.Add(column, xmlElem);
        }

        public string GetTableColumnForXmlElem(string xmlElem)
        {
            if (xmlElemToTableColumnMap.ContainsKey(xmlElem))
                return xmlElemToTableColumnMap[xmlElem];
            else
                return string.Empty;
        }

        public string GetXmlElemForTableColumn(string column)
        {
            if (tableColumnToXmlElemMap.ContainsKey(column))
                return tableColumnToXmlElemMap[column];
            else
                return string.Empty;
        }

    }
}
