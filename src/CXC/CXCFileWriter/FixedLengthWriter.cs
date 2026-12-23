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
    internal static class FixedLengthWriter
    {

        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, IDictionary<int, Hashtable> htblPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;

            using (System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(outputFileNameWithPath))
            {
                Write(layout, htblPayload, streamWriter);
            }

        }


        public static void Write(string layoutFileNameWithPath, string outputFileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;

            using (System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(outputFileNameWithPath))
            {

                if (htblHeader != null && htblHeader.ContainsKey(Constants.PARAM_HEADER_ROW))
                {
                    string header = (string)(htblHeader[Constants.PARAM_HEADER_ROW]);
                    streamWriter.WriteLine(header);
                }

                Write(layout, dtPayload, streamWriter);


                if (htblTrailer != null && htblTrailer.ContainsKey(Constants.PARAM_TRAILER_ROW))
                {
                    string trailer = (string)(htblTrailer[Constants.PARAM_TRAILER_ROW]);
                    streamWriter.WriteLine(trailer);
                    streamWriter.Flush();
                }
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


        private static void Write(System.Xml.Linq.XElement layout, IDictionary<int, Hashtable> htblPayload, StreamWriter writer)
        {
           
            Meta meta = GetMeta( layout);
            IEnumerable<Position> positions =GetPositions(layout);

            int lineLength = positions.Sum(w => w.Length);

            int start = 0;
            StringBuilder line = null;

            foreach (int curRowId in htblPayload.Keys)
            {

                Hashtable htblDataRow = htblPayload[curRowId];
                line = new StringBuilder(lineLength);

                start = 0;
                foreach (var p in positions)
                {
                    string fieldValue = null;
                    if (htblDataRow.ContainsKey(p.Name))
                    {
                        fieldValue = Convert.ToString(htblDataRow[p.Name]);
                        fieldValue = Helper.FormatIfDateOrTime(p.DataType, fieldValue, meta.DateFormat, meta.DateTimeFormat);
                        if (fieldValue != null && fieldValue.Length > p.Length)
                        {
                            fieldValue = fieldValue.Substring(0, p.Length);
                        }
                    }

                    line.Insert(start, p.Justification.Equals(Constants.ATTR_VALUE_JUSTIFICATION_LEFT) ? (fieldValue ?? "").PadRight(p.Length, ' ') : (fieldValue ?? "").PadLeft(p.Length, ' '));
                    start = start + p.Length;
                }
                writer.WriteLine(line.ToString());
            }
            writer.Flush();
        }


        private static void Write(System.Xml.Linq.XElement layout, DataTable dtPayload, StreamWriter writer)
        {
            Meta meta = GetMeta(layout);

            IEnumerable<XElement> layoutElements = layout.Elements(Constants.NODE_FIELD);
            Write(layoutElements, dtPayload, writer, meta.DateFormat, meta.DateTimeFormat);
 
        }


        private static void Write(System.Xml.Linq.XElement layout, DataTable[] dtPayloads, StreamWriter writer)
        {
            Meta meta = GetMeta(layout);

            for (int i = 0; i < dtPayloads.Count(); i++)
            {
                if (dtPayloads[i]!=null)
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
                        IEnumerable<XElement> fieldElements = layout.Elements(dtPayloads[i].TableName).Elements(Constants.NODE_FIELD);
                        Write(fieldElements, dtPayloads[i], writer, meta.DateFormat, meta.DateTimeFormat);
                    }
                }
            }
        }


        private static void Write(IEnumerable<XElement> fieldElements, DataTable dtPayload, StreamWriter writer, string dateFormat, string dateTimeFormat)
        {
            IList<Field> fields = fieldElements.Select(c => new Field
            {
                Name = c.Attribute(Constants.ATTR_NAME).Value,
                DataType = c.Attribute(Constants.ATTR_DATA_TYPE) != null ? c.Attribute(Constants.ATTR_DATA_TYPE).Value.ToLower() : Constants.DATA_TYPE_STRING,
                Length = int.Parse(c.Attribute(Constants.ATTR_LENGTH).Value),
                Justification = c.Attribute(Constants.ATTR_JUSTIFICATION) != null ? c.Attribute(Constants.ATTR_JUSTIFICATION).Value.ToLower() : Constants.ATTR_VALUE_JUSTIFICATION_LEFT,
                AddLeadingZeros = c.Attribute(Constants.ATTR_ADD_LEADING_ZEROS) != null ? Convert.ToBoolean(c.Attribute(Constants.ATTR_ADD_LEADING_ZEROS).Value) : false,
                AddingZerosIfNotEmpty = c.Attribute(Constants.ATTR_ADD_LEADING_ZEROS_IF_NOT_EMPTY) != null ? Convert.ToBoolean(c.Attribute(Constants.ATTR_ADD_LEADING_ZEROS_IF_NOT_EMPTY).Value) : false,

            } ).ToList();


            foreach (DataRow drPayload in dtPayload.Rows)
            {
                string line = GetLine(fields, drPayload, dateFormat, dateTimeFormat);
                writer.WriteLine(line);
            }
            writer.Flush();

        }


        private static string GetLine(IList<Field> fields, DataRow drPayload, string dateFormat, string dateTimeFormat)
        {
            int lineLength = fields.Sum(w => w.Length);
            StringBuilder line = new StringBuilder(lineLength);
            int start = 0;
            foreach (Field field in fields)
            {
                string fieldValue = null;
                if (drPayload.Table.Columns.Contains(field.Name))
                {
                    fieldValue = Convert.ToString(drPayload[field.Name]);

                    fieldValue = Helper.FormatIfDateOrTime(field.DataType, fieldValue, dateFormat, dateTimeFormat);

                    fieldValue = TruncateToFieldLength(field.Length, fieldValue);
                }

                fieldValue = PadWithLeadingZeros(field.Length, fieldValue, field.AddingZerosIfNotEmpty, field.AddLeadingZeros);

                if (field.Justification.Equals(Constants.ATTR_VALUE_JUSTIFICATION_LEFT))
                {
                    line.Insert(start, (fieldValue ?? "").PadRight(field.Length, ' '));
                }
                else
                {
                    if (fieldValue != null && fieldValue.StartsWith("-"))
                    {
                        line.Insert(start, "-");
                        fieldValue = fieldValue.Substring(1);
                        line.Insert(start + 1, (fieldValue ?? "").PadLeft(field.Length - 1, '0'));
                    }
                    else
                    {
                        line.Insert(start, (fieldValue ?? "").PadLeft(field.Length, '0'));
                    }
                }
                start = start + field.Length;
            }
            return line.ToString();
        }


        private static string PadWithLeadingZeros(int fieldLength, string fieldValue, bool addingZerosIfNotEmpty, bool addLeadingZeros)
        {
            if (addingZerosIfNotEmpty)
            {
                if (!String.IsNullOrEmpty(fieldValue))
                {
                    fieldValue = fieldValue.PadLeft(fieldLength, '0');
                }
            }
            else if (addLeadingZeros)
            {
                if (String.IsNullOrEmpty(fieldValue))
                {
                    fieldValue = "";
                }
                fieldValue = fieldValue.PadLeft(fieldLength, '0');
            }

 
            return fieldValue;
        }
              

        private static string TruncateToFieldLength(int fieldLength, string fieldValue)
        {
            if (fieldValue != null && fieldValue.Length > fieldLength)
            {
                fieldValue = fieldValue.Substring(0, fieldLength);
            }

            return fieldValue;
        }


        private static Meta GetMeta(System.Xml.Linq.XElement layout)
        {
            
            Meta meta = new Meta
            {
                IncludeHeader = Convert.ToBoolean(layout.Attribute(Constants.ATTR_HAS_HEADER_ROW) == null ? null : layout.Attribute(Constants.ATTR_HAS_HEADER_ROW).Value),
                IncludeTrailer = Convert.ToBoolean(layout.Attribute(Constants.ATTR_HAS_TRAILER_ROW) == null ? null : layout.Attribute(Constants.ATTR_HAS_TRAILER_ROW).Value),
                DateFormat = layout.Attribute(Constants.ATTR_DATE_FORMAT) == null ? null : layout.Attribute(Constants.ATTR_DATE_FORMAT).Value,
                DateTimeFormat = layout.Attribute(Constants.ATTR_DATETIME_FORMAT) == null ? null : layout.Attribute(Constants.ATTR_DATETIME_FORMAT).Value
            };

            return meta;

        }



        private static IEnumerable<Position> GetPositions(System.Xml.Linq.XElement layout)
        {

            IEnumerable<Position> positions = from c in layout.Elements(Constants.NODE_FIELD)
                            select new Position
                            {
                                Name = c.Attribute(Constants.ATTR_NAME).Value,
                                DataType = c.Attribute(Constants.ATTR_DATA_TYPE) != null ? c.Attribute(Constants.ATTR_DATA_TYPE).Value.ToLower() : Constants.DATA_TYPE_STRING,
                                Length = int.Parse(c.Attribute(Constants.ATTR_LENGTH).Value),
                                Justification = c.Attribute(Constants.ATTR_JUSTIFICATION) != null ? c.Attribute(Constants.ATTR_JUSTIFICATION).Value.ToLower() : Constants.ATTR_VALUE_JUSTIFICATION_LEFT
                            };


            return positions;

        }





        internal class Field
        {
            public string Name { get; set; }       
            public string DataType { get; set; }       
            public int Length { get; set; }       
            public string Justification { get; set; }       
            public bool AddLeadingZeros { get; set; }
            public bool AddingZerosIfNotEmpty { get; set; }       

        }



        internal class Meta
        {
            public Boolean IncludeHeader { get; set; }
            public Boolean IncludeTrailer { get; set; }
            public string DateFormat { get; set; }
            public string DateTimeFormat { get; set; }
        }


        internal class Position
        {
            public string Name { get; set; }
            public string DataType { get; set; }
            public int Length { get; set; }
            public string Justification { get; set; }

        }



    }


   



}
