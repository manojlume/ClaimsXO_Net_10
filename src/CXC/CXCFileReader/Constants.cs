
namespace CXCFileReader
{
    public static class Constants
    {

        #region Xml Nodes
        public static readonly string NODE_TABLE = "Table";
        public static readonly string NODE_FIELD = "Field";
        #endregion Xml Nodes


        #region Xml Attributes
        public static readonly string ATTR_NAME = "Name";
        public static readonly string ATTR_DATA_TYPE = "DataType";
       
        public static readonly string ATTR_HAS_HEADER_ROW = "HasHeaderRow";
        public static readonly string ATTR_HAS_DATE_FORMAT = "DateFormat";
        #endregion Xml Attributes

        
        #region Xml Attribute Values
        public static readonly string ATTR_VALUE_DATA_TYPE_STRING = "string";
        public static readonly string ATTR_VALUE_DATA_TYPE_DATE= "date";

        public static readonly string ATTR_VALUE_DATE_FORMAT_DATETIME = "datetime";
        public static readonly string ATTR_VALUE_DATE_FORMAT_OADATE = "oadate";
        #endregion Xml Attribute Values
    }
}
