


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
    internal static class WexHealthWriter
    {
        private const string DELIMITER = "|";
        private const string EMPLOYER_CODE_FOR_MULTITPLE_EMPLOYERS = "*";
     
        private static IDictionary<String, String> recordIds = new Dictionary<String, String>();
        private static IList<String> headerLayout = new List<String>();
        private static IList<String> footerLayout = new List<String>();

        static WexHealthWriter()
        {

            recordIds.Add(Constants.WEX_HEALTH_RECORD_TYPE_PARTICIPANT, Constants.WEX_HEALTH_RECORD_TYPE_VALUE_PARTICIPANT);
            recordIds.Add(Constants.WEX_HEALTH_RECORD_TYPE_ENROLLMENT, Constants.WEX_HEALTH_RECORD_TYPE_VALUE_ENROLLMENT);
            recordIds.Add(Constants.WEX_HEALTH_RECORD_TYPE_DEPENDENT, Constants.WEX_HEALTH_RECORD_TYPE_VALUE_DEPENDENT);
            
            headerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_RECORD_TYPE);
            headerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_ADMINISTRATOR_CODE);
            headerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE);
            headerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_SYNCHRONIZE_FLAG);
            headerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_SUBMITTED_DATE);
            headerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_SUBMITTED_TIME);
            headerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_FILE_VERSION);


            footerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_RECORD_TYPE);
            footerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_RECORD_COUNT);
            footerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_ADMINISTRATOR_CODE);
            footerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE);
            footerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_SUBMITTED_DATE);
            footerLayout.Add(Constants.WEX_HEALTH_COLUMN_NAME_SUBMITTED_TIME);

        }


        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, DataTable dtPayload, Hashtable htblHeader)
        {
            DataTable[] dtPayloads = new DataTable[1];
            dtPayloads[0]=dtPayload;
            Write( layoutFileNameWithPath,  outputFileNameWithPath, dtPayloads,  htblHeader);
        }


        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, DataTable[] dtPayloads, Hashtable htblHeader)
        {
            bool includeEmployerCodeInDataRows = false;
            if (!htblHeader.ContainsKey(Constants.WEX_HEALTH_COLUMN_NAME_ADMINISTRATOR_CODE) || String.IsNullOrEmpty(Convert.ToString(htblHeader[Constants.WEX_HEALTH_COLUMN_NAME_ADMINISTRATOR_CODE])))
            {
                throw new ApplicationException(Constants.MSG_MISSING_ADMINISTRATOR_CODE);
            }
            else if  (!htblHeader.ContainsKey(Constants.WEX_HEALTH_COLUMN_NAME_FILE_VERSION) || String.IsNullOrEmpty(Convert.ToString(htblHeader[Constants.WEX_HEALTH_COLUMN_NAME_FILE_VERSION])))
            {
                throw new ApplicationException(Constants.MSG_MISSING_FILE_VERSION);
            }
            if (!htblHeader.ContainsKey(Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE) || String.IsNullOrEmpty(Convert.ToString(htblHeader[Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE])))
            {
                htblHeader[Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE] = EMPLOYER_CODE_FOR_MULTITPLE_EMPLOYERS;
            }

            if (String.Compare(htblHeader[Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE].ToString(), EMPLOYER_CODE_FOR_MULTITPLE_EMPLOYERS) == 0 )
            {
                includeEmployerCodeInDataRows = true;
            }


            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;


            using (System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(outputFileNameWithPath))
            {
                WriteHeader(DELIMITER, htblHeader, streamWriter);

                int recordCount = 0;
                for (int i = 0; i < dtPayloads.Count(); i++)
                {
                    recordCount = recordCount + Write(DELIMITER, layout, dtPayloads[i], streamWriter, includeEmployerCodeInDataRows);
                }

                WriteFooter(DELIMITER, htblHeader, streamWriter, recordCount);

                streamWriter.Flush();
            }

        }


        private static void WriteHeader(string delimiter, Hashtable htblHeader, StreamWriter writer)
        {
            IDictionary<String, String> headerValues = new Dictionary<String, String>();

            headerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_RECORD_TYPE, Constants.WEX_HEALTH_RECORD_TYPE_VALUE_HEADER);
            headerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_ADMINISTRATOR_CODE, Convert.ToString(htblHeader[Constants.WEX_HEALTH_COLUMN_NAME_ADMINISTRATOR_CODE]));
            headerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE, Convert.ToString(htblHeader[Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE]));
            headerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_SYNCHRONIZE_FLAG, "");
            headerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_SUBMITTED_DATE,  String.Format("{0:MMddyyyy}", DateTime.Today));
            headerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_SUBMITTED_TIME, String.Format("{0:HHmmss}", DateTime.Now));
            headerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_FILE_VERSION, Convert.ToString(htblHeader[Constants.WEX_HEALTH_COLUMN_NAME_FILE_VERSION]));

            writer.WriteLine(GetLine(delimiter, headerLayout, headerValues));
             
        }


        private static void WriteFooter(string delimiter, Hashtable fileInfo, StreamWriter writer, int recordCount)
        {
            IDictionary<String, String> footerValues = new Dictionary<String, String>();

            footerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_RECORD_TYPE, Constants.WEX_HEALTH_RECORD_TYPE_VALUE_FOOTER);
            footerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_RECORD_COUNT, recordCount.ToString());
            footerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_ADMINISTRATOR_CODE, Convert.ToString(fileInfo[Constants.WEX_HEALTH_COLUMN_NAME_ADMINISTRATOR_CODE]));
            footerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE, Convert.ToString(fileInfo[Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE]));
            footerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_SUBMITTED_DATE, String.Format("{0:MMddyyyy}", DateTime.Today));
            footerValues.Add(Constants.WEX_HEALTH_COLUMN_NAME_SUBMITTED_TIME, String.Format("{0:HHmmss}", DateTime.Now));

            writer.WriteLine(GetLine(delimiter, footerLayout, footerValues));
        }
        

        private static string GetLine(string delimiter, IList<string> layout, IDictionary<String, String> values)
        {
            
            StringBuilder line = new StringBuilder();
            foreach (string columnName in layout)
            {
                string fieldValue = Convert.ToString(values[columnName]);
                if (fieldValue == null)
                {
                    fieldValue = "";
                }
                else if (fieldValue.Contains(delimiter))
                {
                    fieldValue = Convert.ToChar(34) + fieldValue + Convert.ToChar(34);
                }
                if (line.Length>0)
                {
                    line.Append(delimiter);
                }
                line.Append(fieldValue);

            }
            return line.ToString();
        }


        private static int Write(string delimiter, System.Xml.Linq.XElement layout, DataTable dtPayload, StreamWriter writer, bool includeEmployerCodeInDataRows)
        {
            int recordCount = 0;

            var positions = from c in layout.Elements(dtPayload.TableName).Elements(Constants.NODE_FIELD)
                            select new
                            {
                                Name = c.Attribute(Constants.ATTR_NAME).Value,
                                NumberAsText = c.Attribute(Constants.ATTR_NUMBER_AS_TEXT) != null ? c.Attribute(Constants.ATTR_NUMBER_AS_TEXT).Value.ToLower() : "False"
                            };


            StringBuilder line = null;
            foreach (DataRow drPayload in dtPayload.Rows)
            {
                line = new StringBuilder();
                if (includeEmployerCodeInDataRows)
                {
                    line = line.Append(Convert.ToString(drPayload[Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE])).Append(delimiter);
                }
                line = line.Append(recordIds[dtPayload.TableName]);
                foreach (var p in positions)
                {
                    if (String.Compare(p.Name,Constants.WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE,true) != 0 )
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

                        line.Append(delimiter).Append(fieldValue);
                        }

                }
                writer.WriteLine(line.ToString());
                recordCount++;
            }

            return recordCount;

        }

    }
}
