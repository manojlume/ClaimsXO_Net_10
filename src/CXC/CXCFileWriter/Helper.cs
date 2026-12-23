using System;
using System.Data;

namespace CXCFileWriter
{
    internal static class Helper
    {
        public static string GetStringValue(DataRow dr, string columnName, bool trim = false)
        {
            string value = null;
            object valueObj = dr[columnName];
            if (valueObj != DBNull.Value)
            {
                value = Convert.ToString(valueObj);
                if (value != null && trim)
                {
                    value = value.Trim();
                }

            }
            return value;
        }


        public static double GetDoubleValue(DataRow dr, string columnName)
        {
            double value = 0d;
            if (dr != null && columnName != null && !Convert.IsDBNull(dr[columnName]))
            {
                value = Convert.ToDouble(dr[columnName]);
            }
            return value;
        }


        public static string FormatIfDateOrTime(string fieldDataType, string fieldValue, string dateFormat, string dateTimeFormat)
        {
            if (!String.IsNullOrEmpty(fieldValue))
            {
                if (fieldDataType.Equals(Constants.DATA_TYPE_DATE) && !String.IsNullOrEmpty(dateFormat))
                {
                    DateTime dateValue = Convert.ToDateTime(fieldValue);
                    fieldValue = dateValue.ToString(dateFormat);
                }
                else if (fieldDataType.Equals(Constants.DATA_TYPE_DATETIME) && !String.IsNullOrEmpty(dateTimeFormat))
                {
                    DateTime dateValue = Convert.ToDateTime(fieldValue);
                    fieldValue = dateValue.ToString(dateTimeFormat);
                }

            }
            return fieldValue;
        }
    }
}
