using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using ExcelDataReader;

namespace CXCFileReader.Excel
{
    public static class ExcelFileReader
    {

        private const string  EXCEL_EXTENSION_XLS=".XLS";

        static ExcelFileReader()
        {
            // In .NET 10, some older character encodings are not available by default.
            // ExcelDataReader may need these encodings  to read older Excel files (.xls).
            // For .xlsx files, ExcelDataReader generally works without this registration.
            // However, older.xls files may fail with an error such as:
            // If we do not register the provider, we get below runtime error:
            // System.NotSupportedException: 'No data is available for encoding 1252. For information on defining a custom encoding, see the documentation for the Encoding.RegisterProvider method.'
            // Therefore we need to register this provider (i.e. CodePagesEncodingProvider) to avoid encoding-related errors while reading Excel files.
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public static DataTable ParseToDataTable(string inputFileNameWithPath, string layoutFileNameWithPath,  string excelSpreadsheetname = null)
        {
            DataTable dtSpreadsheetData;
            string fileExtension = System.IO.Path.GetExtension(inputFileNameWithPath);
            if (fileExtension.ToUpper().Equals(EXCEL_EXTENSION_XLS))
            {
                dtSpreadsheetData = ReadDataFromXlsFile(inputFileNameWithPath, excelSpreadsheetname);
            }
            else
            {
                dtSpreadsheetData = ReadDataFromXlsxFile(inputFileNameWithPath, excelSpreadsheetname);
            }


            MassageData(dtSpreadsheetData, layoutFileNameWithPath);

           
            return dtSpreadsheetData;
        }


        private static DataTable ReadDataFromXlsFile(string inputFileNameWithPath,  string worksheetName)
        {
            //NOTE: with ExcelLibrary.dll removed now, we are unable to read (truly) .xls file based on spradsheet name as well as based on index, because dsAllData is always null when we call excelReader.AsDataSet(). So we do not support reading of .xls file anymore
            //NOTE: however if a .xls file is opened in recent version of excel and saved as .xls again, we are able to read .xls file
            DataTable dtWorksheet = null;
            FileStream stream = File.Open(inputFileNameWithPath, FileMode.Open, FileAccess.Read);
            using (IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream))
            {
                DataSet dsAllData = excelReader.AsDataSet();
                dtWorksheet = GetSpreadsheetData(dsAllData, worksheetName);
            }
            return dtWorksheet;
        }

        private static DataTable ReadDataFromXlsxFile(string inputFileNameWithPath,  string excelSpreadsheetname)
        {
            DataTable dtSpreadsheetData = null;
            FileStream stream = File.Open(inputFileNameWithPath, FileMode.Open, FileAccess.Read);
            using (IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream))
            {
                DataSet dsAllData = excelReader.AsDataSet();
                dtSpreadsheetData = GetSpreadsheetData(dsAllData, excelSpreadsheetname);
            }
            
            return dtSpreadsheetData;
        }


        private static DataTable GetSpreadsheetData(DataSet dsAllData,   string excelSpreadsheetname)
        {
            DataTable dtSpreadsheetData;
           
            if (!String.IsNullOrEmpty(excelSpreadsheetname))
            {
                dtSpreadsheetData = dsAllData.Tables[excelSpreadsheetname];
            }
            else
            {
                dtSpreadsheetData = dsAllData.Tables[0];
            }

           
            return dtSpreadsheetData;
        }


        private static void RenameColumnHeadings(string layoutFileNameWithPath, DataTable dtSpreadsheetData)
        {

            XmlDocument xdoc = new();
            xdoc.Load(layoutFileNameWithPath);
            

            XmlNodeList tableNodeList = xdoc.GetElementsByTagName(Constants.NODE_TABLE);
            XmlNodeList fieldNodeList=tableNodeList[0].ChildNodes;

            for (int i=0; i<fieldNodeList.Count; i++)
            {
                XmlAttribute xmlAttribute = fieldNodeList[i].Attributes[Constants.ATTR_NAME];
                dtSpreadsheetData.Columns[i].ColumnName = xmlAttribute.Value;
            }

        }


        private static void MassageData(DataTable dtSpreadsheetData, string layoutFileNameWithPath )
        {
            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;


            var meta = new
            {
                HasHeader = layout.Attribute(Constants.ATTR_HAS_HEADER_ROW) == null ? false : Convert.ToBoolean(layout.Attribute(Constants.ATTR_HAS_HEADER_ROW).Value),
                DateFormat = layout.Attribute(Constants.ATTR_HAS_DATE_FORMAT) == null ? Constants.ATTR_VALUE_DATE_FORMAT_DATETIME : layout.Attribute(Constants.ATTR_HAS_DATE_FORMAT).Value
            };


            if (meta.HasHeader)
            {
                dtSpreadsheetData.Rows[0].Delete();
                dtSpreadsheetData.AcceptChanges();
            }

            RenameColumnHeadings(layoutFileNameWithPath, dtSpreadsheetData);

            var positions = from c in layout.Descendants(Constants.NODE_FIELD)
                            select new
                            {
                                Name = c.Attribute(Constants.ATTR_NAME).Value,
                                DataType = c.Attribute(Constants.ATTR_DATA_TYPE) != null ? c.Attribute(Constants.ATTR_DATA_TYPE).Value: Constants.ATTR_VALUE_DATA_TYPE_STRING
                            };

           foreach (DataRow drSpreadsheetData in dtSpreadsheetData.Rows)
            {
                foreach (var p in positions)
                {
                    if (String.Compare(p.DataType, Constants.ATTR_VALUE_DATA_TYPE_STRING, true) == 0)
                    {
                        string value = Convert.ToString(drSpreadsheetData[p.Name]);
                        if (!String.IsNullOrEmpty(value))
                        {
                            drSpreadsheetData[p.Name] = value.Trim();
                        }
                    }
                    else if (String.Compare(p.DataType, Constants.ATTR_VALUE_DATA_TYPE_DATE, true) == 0)
                    {
                        if (String.Compare(meta.DateFormat, Constants.ATTR_VALUE_DATE_FORMAT_OADATE, true) == 0)
                        {
                            // Steps to convert Excel date to OADate:
                            // 1. Enter the date in Excel cell example: A1.
                            // 2. Add date in A1 cell in Excel. Example: 01/01/2024.
                            // 3. Change A1 cell format to General to get the OADate value.


                            double value = Convert.ToDouble(drSpreadsheetData[p.Name]);
                            drSpreadsheetData[p.Name] = DateTime.FromOADate(value).ToShortDateString();
                            //object cellValue = drSpreadsheetData[p.Name];

                            //if (cellValue is DateTime dateValue)
                            //{
                            //    drSpreadsheetData[p.Name] = dateValue.ToShortDateString();
                            //}
                            //else
                            //{
                            //    double value = Convert.ToDouble(cellValue);
                            //    drSpreadsheetData[p.Name] = DateTime.FromOADate(value).ToShortDateString();
                            //}

                        }
                        else //Note: Excel sends date in OADATE formate or in DateTime format
                        {
                            //NOTE: Dataformat from Layout is not going to be used going forward
                            //Supported formats are excel custom formats in .xlsx file:
                            //yyyymmdd
                            //mmddyyyy
                            //yyyy/mm/dd, yyyy/m/d
                            //mm/dd/yyyy, m/d/yyyy
                            //yyyy-mm-dd, yyyy-m-d
                            //mm-dd-yyyy, m-d-yyyy

                            DateTime value = (System.DateTime)drSpreadsheetData[p.Name];
                            drSpreadsheetData[p.Name] = value.ToShortDateString();
                        }
                    }
                }
            }


            dtSpreadsheetData.AcceptChanges();
        }


    }
}
