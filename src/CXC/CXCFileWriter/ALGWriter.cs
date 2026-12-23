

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
    internal static class ALGWriter
    {
        static readonly string DEFAULT_DELIMITER = ",";
        static IDictionary<string, string> recordIds = new Dictionary<string, string>();
       

        static ALGWriter()
        {
            recordIds.Add(Constants.NODE_GROUP_HEADER, Constants.ALG_RECORD_ID_HEADER);
            recordIds.Add(Constants.NODE_GROUP_EMPLOYEE_DEMOGRAPHICS, Constants.ALG_RECORD_ID_EMPLOYEE_DEMOGRAPHICS);
            recordIds.Add(Constants.NODE_GROUP_EMPLOYEE_ACCOUNT, Constants.ALG_RECORD_ID_EMPLOYEE_ACCOUNT);
            recordIds.Add(Constants.NODE_GROUP_DEPENDENT_DEMOGRAPHICS, Constants.ALG_RECORD_ID_DEPENDENT_DEMOGRAPHICS);
            recordIds.Add(Constants.NODE_GROUP_HR_INFO, Constants.ALG_RECORD_ID_HR_INFO);
            recordIds.Add(Constants.NODE_GROUP_MANUAL_CLAIM, Constants.ALG_RECORD_ID_MANUAL_CLAIM);
            recordIds.Add(Constants.NODE_GROUP_CLAIM, Constants.ALG_RECORD_ID_FX_CLAIM);
            recordIds.Add(Constants.NODE_GROUP_ADMINISTRATOR_PROVIDER, Constants.ALG_RECORD_ID_ADMINISTRATOR_PROVIDER);
            recordIds.Add(Constants.NODE_GROUP_ADJUDICATED_TRANSACTION, Constants.ALG_RECORD_ID_ADJUDICATED_TRANSACTION);
        }

        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null)
        {
            DataTable[] dtPayloads = new DataTable[1];
            dtPayloads[0] = dtPayload;
            Write(layoutFileNameWithPath, outputFileNameWithPath, dtPayloads, htblHeader);
        }

        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, DataTable[] dtPayloads, Hashtable htblHeader = null )
        {
            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;
            
            Meta meta = GetMeta(layout);
            using (System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(outputFileNameWithPath))
            {
                if (meta.IncludeHeader)
                {
                    WriteHeader(meta.Delimiter, layout, htblHeader, streamWriter);
                }
                

                for (int i = 0; i < dtPayloads.Count(); i++)
                {
                    Write(meta.Delimiter, layout, dtPayloads[i], streamWriter, meta.DateFormat);
                }
                streamWriter.Flush();
            }

        }


        private static void WriteHeader(string delimiter, System.Xml.Linq.XElement layout, Hashtable htblHeader, StreamWriter writer)
        {

            IEnumerable<string> headerNames = from c in layout.Elements(Constants.NODE_GROUP_HEADER).Elements(Constants.NODE_FIELD)
                                              select c.Attribute(Constants.ATTR_NAME).Value;

            if (headerNames != null && headerNames.Any())
            {
                if (htblHeader == null || htblHeader.Keys.Count == 0)
                {
                    throw new ApplicationException(Constants.MSG_EMPTY_HEADER_DATA);
                }
                GenerateHeader(delimiter, headerNames, htblHeader, writer);
            }
            else
            {
                throw new ApplicationException(Constants.MSG_EMPTY_HEADER_LAYOUT);
            }

        }


        private static void GenerateHeader(string delimiter, IEnumerable<string> headerNames, Hashtable htblHeader, StreamWriter writer)
        {

            StringBuilder line = new StringBuilder(Constants.ALG_RECORD_ID_HEADER);
            foreach (string headerName in headerNames)
            {
                string fieldValue = null;
                if (htblHeader.ContainsKey(headerName))
                {
                    fieldValue = Convert.ToString(htblHeader[headerName]);
                }

                if (fieldValue == null)
                {
                    fieldValue = "";
                }
                else if (fieldValue.Contains(delimiter))
                {
                    fieldValue = Convert.ToChar(34) + fieldValue + Convert.ToChar(34);
                }
                line.Append(delimiter).Append(fieldValue);

            }
            writer.WriteLine(line.ToString());
        }


     
        private static void Write(string delimiter, System.Xml.Linq.XElement layout, DataTable dtPayload, StreamWriter writer, string dateFormat = null)
        {
            

            var positions = from c in layout.Elements(dtPayload.TableName).Elements(Constants.NODE_FIELD)
                            select new
                            {
                                Name = c.Attribute(Constants.ATTR_NAME).Value,
                                NumberAsText = c.Attribute(Constants.ATTR_NUMBER_AS_TEXT) != null ? c.Attribute(Constants.ATTR_NUMBER_AS_TEXT).Value.ToLower() : "False",
                                DataType = c.Attribute(Constants.ATTR_DATA_TYPE) != null ? c.Attribute(Constants.ATTR_DATA_TYPE).Value.ToLower() : Constants.DATA_TYPE_STRING
                            };


            StringBuilder line = null;
            foreach (DataRow drPayload in dtPayload.Rows)
            {
                line = new StringBuilder(recordIds[dtPayload.TableName]);
                foreach (var p in positions)
                {
                    string fieldValue = null;
                    bool numberAsText = Convert.ToBoolean(p.NumberAsText);
                    if (dtPayload.Columns.Contains(p.Name))
                    {
                        fieldValue = Convert.ToString(drPayload[p.Name]);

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
                    fieldValue = Helper.FormatIfDateOrTime(p.DataType, fieldValue, dateFormat, null);
                    line.Append(delimiter).Append(fieldValue);
                    
                }
                writer.WriteLine(line.ToString());
            }
            
        }

        private static Meta GetMeta(System.Xml.Linq.XElement layout)
        {

            Meta meta = new Meta
            {
                IncludeHeader = layout.Elements(Constants.NODE_GROUP_HEADER).Any(),
                IncludeTrailer = Convert.ToBoolean(layout.Attribute(Constants.ATTR_HAS_TRAILER_ROW) == null ? null : layout.Attribute(Constants.ATTR_HAS_TRAILER_ROW).Value),
                DateFormat = layout.Attribute(Constants.ATTR_DATE_FORMAT) == null ? null : layout.Attribute(Constants.ATTR_DATE_FORMAT).Value,
                Delimiter = string.IsNullOrEmpty(layout.Attribute(Constants.ATTR_DELIMITER)?.Value) ? DEFAULT_DELIMITER : layout.Attribute(Constants.ATTR_DELIMITER).Value
        };

            return meta;
        }

        internal class Meta
        {
            public bool IncludeHeader { get; set; }
            public bool IncludeTrailer { get; set; }
            public string DateFormat { get; set; }
            public string Delimiter { get; set; }
        }

    }
}
