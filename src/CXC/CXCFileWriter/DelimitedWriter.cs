using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;


namespace CXCFileWriter
{
    internal static class DelimitedWriter
    {

        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, IDictionary<int, Hashtable> htblPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;


            Meta meta = GetMeta(layout);

            using (System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(outputFileNameWithPath))
            {
                if (meta.IncludeHeader)
                {
                    WriteHeader(layout, htblHeader, streamWriter,  meta.Delimiter);
                }
               
                throw new ApplicationException(Constants.MSG_NOT_YET_IMPLEMENTED);
            }

        }


        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;


            Meta meta = GetMeta(layout);
            
            using (System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(outputFileNameWithPath))
            {
                if (meta.IncludeHeader)
                {
                    WriteHeader(layout, htblHeader, streamWriter,  meta.Delimiter);
                }

                Write(layout, dtPayload, streamWriter, meta.Delimiter, meta.DateFormat, meta.DateTimeFormat);
            }

        }


        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, DataTable[] dtPayloads)
        {
            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;

            using (System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(outputFileNameWithPath))
            {

                Write(layout, dtPayloads, streamWriter);

                streamWriter.Flush();

            }

        }

        
        private static void Write(System.Xml.Linq.XElement layout, DataTable[] dtPayloads, StreamWriter writer)
        {
            Meta meta = GetMeta(layout);

            for (int i = 0; i < dtPayloads.Count(); i++)
            {
                if (dtPayloads[i] != null)
                {
                    bool includePayLoad = true;
                    if (String.Compare(dtPayloads[i].TableName, Constants.NODE_GROUP_HEADER, true) == 0)
                    {
                        includePayLoad = meta.IncludeHeader;
                    }
                    else if (String.Compare(dtPayloads[i].TableName, Constants.NODE_GROUP_TRAILER, true) == 0)
                    {
                        includePayLoad = meta.IncludeTrailer;
                    }

                    if (includePayLoad)
                    {
                        Write(layout, dtPayloads[i], writer, meta.Delimiter, meta.DateFormat, meta.DateTimeFormat);
                    }
                }
            }
        }


        private static void Write(System.Xml.Linq.XElement layout, DataTable dtPayload, StreamWriter writer, string delimiter, string dateFormat = null, string dateTimeFormat = null)
        {

            IEnumerable<Position> positions = GetPositions(layout);
            StringBuilder line = null;

            line = new StringBuilder();
            bool isFirst = true;

            foreach (DataRow drPayload in dtPayload.Rows)
            {
                line = new StringBuilder();

                isFirst = true;
                foreach (var p in positions)
                {
                    string fieldValue = null;
                    bool numberAsText = Convert.ToBoolean(p.NumberAsText);
                    if (dtPayload.Columns.Contains(p.Name))
                    {
                        fieldValue = Convert.ToString(drPayload[p.Name]);

                    }

                    if (!isFirst)
                    {
                        line.Append(delimiter);
                    }
                    else
                    {
                        isFirst = false;
                    }

                    if (fieldValue == null)
                    {
                        fieldValue = "";
                    }
                    else if (fieldValue.Contains(delimiter))
                    {
                        fieldValue = Convert.ToChar(34) + fieldValue + Convert.ToChar(34);
                    }
                    else if (numberAsText)
                    {
                        fieldValue = "=" + Convert.ToChar(34) + fieldValue + Convert.ToChar(34);
                    }
                    fieldValue = Helper.FormatIfDateOrTime(p.DataType, fieldValue, dateFormat, dateTimeFormat);
                    line.Append(fieldValue);
                }
                writer.WriteLine(line.ToString());
            }
            writer.Flush();
        }


        private static void WriteHeader(System.Xml.Linq.XElement layout, Hashtable htblHeader, StreamWriter writer, string delimiter)
        {
 
            IEnumerable<string> headerNames = from f in layout.Elements(Constants.NODE_GROUP_HEADER).Elements(Constants.NODE_FIELD)
                                              select f.Attribute(Constants.ATTR_NAME).Value;

            if (headerNames != null && headerNames.Count<string>() > 0)
            {
                if (htblHeader == null || htblHeader.Keys.Count == 0)
                {
                    throw new ApplicationException(Constants.MSG_EMPTY_HEADER_DATA);
                }
                GenerateHeader(delimiter, headerNames, htblHeader, writer);
            }
            else
            {
                IEnumerable<string> fieldNames = from c in layout.Elements(Constants.NODE_FIELD)
                                                 select c.Attribute(Constants.ATTR_NAME).Value;

                AddFieldNamesAsHeader(delimiter, fieldNames, writer);
            }

        }


        private static void GenerateHeader(string delimiter, IEnumerable<string> headerNames, Hashtable htblHeader, StreamWriter writer)
        {

            StringBuilder line = null;
            line = new StringBuilder();
            bool isFirst = true;
            foreach (string headerName in headerNames)
            {
                string fieldValue = null;
                if (htblHeader.ContainsKey(headerName))
                {
                    fieldValue = Convert.ToString(htblHeader[headerName]);
                }


                if (!isFirst)
                {
                    line.Append(delimiter);
                }
                else
                {
                    isFirst = false;
                }

                if (fieldValue == null)
                {
                    fieldValue = "";
                }
                else if (fieldValue.Contains(delimiter))
                {
                    fieldValue = Convert.ToChar(34) + fieldValue + Convert.ToChar(34);
                }
                line.Append(fieldValue);

            }
            writer.WriteLine(line.ToString());
        }


        private static void AddFieldNamesAsHeader(string delimiter, IEnumerable<string> fieldNames, StreamWriter writer)
        {
            StringBuilder line = null;

            line = new StringBuilder();
            bool isFirst = true;
            foreach (string fieldName in fieldNames)
            {
                if (!isFirst)
                {
                    line.Append(delimiter);
                }
                else
                {
                    isFirst = false;
                }
                line.Append(fieldName);

            }
            writer.WriteLine(line.ToString());
        }


        private static Meta GetMeta(System.Xml.Linq.XElement layout)
        {

            Meta meta = new Meta
            {
                IncludeHeader = Convert.ToBoolean(layout.Attribute(Constants.ATTR_HAS_HEADER_ROW) == null ? null : layout.Attribute(Constants.ATTR_HAS_HEADER_ROW).Value),
                IncludeTrailer = Convert.ToBoolean(layout.Attribute(Constants.ATTR_HAS_TRAILER_ROW) == null ? null : layout.Attribute(Constants.ATTR_HAS_TRAILER_ROW).Value),
                DateFormat = layout.Attribute(Constants.ATTR_DATE_FORMAT) == null ? null : layout.Attribute(Constants.ATTR_DATE_FORMAT).Value,
                DateTimeFormat = layout.Attribute(Constants.ATTR_DATETIME_FORMAT) == null ? null : layout.Attribute(Constants.ATTR_DATETIME_FORMAT).Value,
                Delimiter = layout.Attribute(Constants.ATTR_DELIMITER).Value
            };

            return meta;
        }




        private static IEnumerable<Position> GetPositions(System.Xml.Linq.XElement layout)
        {

            IEnumerable<Position> positions = from c in layout.Elements(Constants.NODE_FIELD)
                                              select new Position
                                              {
                                                  Name = c.Attribute(Constants.ATTR_NAME).Value,
                                                  NumberAsText = Convert.ToBoolean(c.Attribute(Constants.ATTR_NUMBER_AS_TEXT) == null ? null : c.Attribute(Constants.ATTR_NUMBER_AS_TEXT).Value),
                                                  DataType = c.Attribute(Constants.ATTR_DATA_TYPE) != null ? c.Attribute(Constants.ATTR_DATA_TYPE).Value.ToLower() : Constants.DATA_TYPE_STRING
                                              };


            return positions;

        }



        internal class Meta
        {
            public bool IncludeHeader { get; set; }
            public bool IncludeTrailer { get; set; }
            public string DateFormat { get; set; }
            public string DateTimeFormat { get; set; }
            public string Delimiter { get; set; }
        }


        internal class Position
        {
            public string Name { get; set; }
            public bool NumberAsText { get; set; }
            public string DataType { get; set; }
        }


        
    }
}
