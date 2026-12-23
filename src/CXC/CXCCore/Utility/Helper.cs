using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Model;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using CXCSecurity.Source.Implementation;
//using Tamir.SharpSsh;
using WhaysSoftware.Utilities.FileParsers;
using CXCCore.Utility.CustomException;
using log4net.Core;
using System.Text.RegularExpressions;

namespace CXCCore.Utility
{
    public static class Helper
    {
        private static List<String> toBeEncrptedColumns = new List<string>();

        public enum FolderType
        {
            FTP,
            STAGING,
            ARCHIVE
        }


        static Helper()
        {

            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PAYOR_ID);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PARTICIPANT_SSN);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PARTICIPANT_FIRST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PARTICIPANT_MIDDLE_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PARTICIPANT_LAST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PARTICIPANT_ID);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PATIENT_ID);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PATIENT_SSN);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PATIENT_LAST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_SUBSCRIBER_ID);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_EMPLOYEE_MIDDLE_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PARTICIPANT_PARTIAL_ID);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_MEMBER_ID);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_MEMBER_SSN);


            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_MEMBER_FIRST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_MEMBER_MIDDLE_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_MEMBER_LAST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PAYEE_SSN);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PAYEE_FIRST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_PAYEE_LAST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_SUBSCRIBER_SSN);

            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_SUBSCRIBER_FIRST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_SUBSCRIBER_LAST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_SUBSCRIBER_MIDDLE_NAME);

            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_RECIPIENT_NAME);

            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_FIRST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_LAST_NAME);
            toBeEncrptedColumns.Add(CoreConstants.DBCOLUMN_MIDDLE_NAME);


        }


        public static string GetFileNameFromFullPath(string fileNameWithPath)
        {
            string fileName = string.Empty;

            string[] entitiesInPath = fileNameWithPath.Split('\\');

            fileName = entitiesInPath[entitiesInPath.Length - 1];

            return fileName;
        }


        public static DateTime ConvertToDate(string dateStr, string dateFormat = null)
        {
            DateTime dateResult = DateTime.Today;

            if (dateStr.Length == 8)
            {
                if (String.IsNullOrEmpty(dateFormat))
                {
                    dateFormat = CoreConstants.DATE_FORMAT_YEAR_FIRST;
                }
                dateResult = DateTime.ParseExact(dateStr, dateFormat, null);
            }
            else if (dateStr.Length == 10)
            {
                if (String.IsNullOrEmpty(dateFormat))
                {
                    dateFormat = CoreConstants.DATE_FORMAT_YEAR_FIRST_WITH_HYPHEN;
                }
                dateResult = DateTime.ParseExact(dateStr, dateFormat, null);
            }
            else
            {
                if (!DateTime.TryParse(dateStr, out dateResult))
                {
                    throw new CXCInvalidDateException(new CXCExceptionContext {Date = dateStr });
                }

            }

            return dateResult;
        }


        public static string GetFirstFileFromDirectory(string folderPath)
        {
            string fileName = string.Empty;

            foreach (string sourceXmlFile in Directory.GetFiles(folderPath, CoreConstants.FILE_EXTN_XML))
            {
                fileName = sourceXmlFile;

                if (!string.IsNullOrEmpty(fileName))
                    break;
            }

            return fileName;
        }


        public static void DeleteFile(string fileName)
        {
            File.Delete(fileName);
        }


        public static void ArchiveFile(string sourceFile, string targetFile)
        {
            if (File.Exists(targetFile))
                targetFile = targetFile + DateTime.Now.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN);

            File.Move(sourceFile, targetFile);
        }


        public static string PadLeft(int size, string inputStr)
        {
            StringBuilder outStr = new StringBuilder();

            int numberOfCharsToBePadded = 0;

            if (size >= inputStr.Length)
            {
                numberOfCharsToBePadded = size - inputStr.Length;
            }

            for (int i = 0; i < numberOfCharsToBePadded; i++)
            {
                outStr.Append("0");
            }

            outStr.Append(inputStr);

            return outStr.ToString();

        }


        public static string ReturnStatusStringValue(int status)
        {
            string statusStrValue = string.Empty;

            switch (status)
            {
                case -1:
                    statusStrValue = "Failed";
                    break;
                case 0:
                    statusStrValue = "Succeeded";
                    break;
                case 1:
                    statusStrValue = "Early";
                    break;
                case 2:
                    statusStrValue = "Expired";
                    break;
            }

            return statusStrValue;
        }


        public static String GetValueForAbbrevatedString(String abbrevatedStr)
        {
            String valueForAbbrevatedStr = String.Empty;

            switch (abbrevatedStr)
            {
                case "H":
                    valueForAbbrevatedStr = "MED";
                    break;
                case "P":
                    valueForAbbrevatedStr = "PHAR";
                    break;
                default:
                    break;
            }

            return valueForAbbrevatedStr;
        }


        public static List<String> GetColumnsToBeSecured()
        {
            return toBeEncrptedColumns;
        }


        public static string GetSecureData(string tableColumnName, string value)
        {
            Security cxcSecurity = new Security();

            string encryptedValue = value;
            if (!String.IsNullOrEmpty(encryptedValue) && toBeEncrptedColumns.Contains(tableColumnName))
            {

                encryptedValue = cxcSecurity.Encrypt(value.ToUpper());
            }
            return encryptedValue;
        }


        public static void SecureData(DataTable dt)
        {
            Security cxcSecurity = new Security();
            string decryptedValue = null;
            String encryptedValue = null;

            List<String> toBeEncrptedColumns = Helper.GetColumnsToBeSecured();

            foreach (DataRow dr in dt.Rows)
            {
                foreach (String columnName in toBeEncrptedColumns)
                {
                    if (dt.Columns.Contains(columnName))
                    {
                        object dataValue = dr[columnName];
                        if (dataValue != null)
                        {
                            decryptedValue = Convert.ToString(dataValue);
                            encryptedValue = cxcSecurity.Encrypt(decryptedValue.ToUpper());
                            dr[columnName] = encryptedValue;
                        }
                    }

                }
            }

        }

        
        public static void UnSecureData(DataTable dt)
        {
            Security cxcSecurity = new Security();
            string decryptedValue = null;
            String encryptedValue = null;

            List<String> toBeEncrptedColumns = Helper.GetColumnsToBeSecured();

            foreach (DataRow dr in dt.Rows)
            {
                foreach (String columnName in toBeEncrptedColumns)
                {
                    if (dt.Columns.Contains(columnName))
                    {
                        object dataValue = dr[columnName];
                        if (dataValue != null)
                        {
                            encryptedValue = Convert.ToString(dataValue);
                            decryptedValue = cxcSecurity.Decrypt(encryptedValue);
                            dr[columnName] = decryptedValue;
                        }
                    }

                }
            }

        }


        public static void UnSecureData(DataRow drData)
        {
            Security cxcSecurity = new Security();
            string decryptedValue = null;
            String encryptedValue = null;

            List<String> toBeEncrptedColumns = Helper.GetColumnsToBeSecured();
            DataColumnCollection columns = drData.Table.Columns;

            foreach (String columnName in toBeEncrptedColumns)
            {
                if (columns.Contains(columnName))
                {
                    object dataValue = drData[columnName];
                    if (dataValue != null)
                    {
                        encryptedValue = Convert.ToString(dataValue);
                        decryptedValue = cxcSecurity.Decrypt(encryptedValue);
                        drData[columnName] = decryptedValue;
                    }
                }

            }


        }


        public static void UnSecureData(XmlNode claimRecord)
        {
            Security cxcSecurity = new Security();
            string decryptedValue = null;
            String encryptedValue = null;

            List<String> toBeEncrptedColumns = Helper.GetColumnsToBeSecured();


            XmlNodeList nodesToBeModified = claimRecord.ChildNodes;
            foreach (XmlNode nodeToBeModified in nodesToBeModified)
            {

                string nodeName = nodeToBeModified.Name;
                if (toBeEncrptedColumns.Contains(nodeName))
                {
                    object dataValue = nodeToBeModified.InnerText;
                    if (dataValue != null)
                    {
                        encryptedValue = Convert.ToString(dataValue);
                        decryptedValue = cxcSecurity.Decrypt(encryptedValue);
                        nodeToBeModified.InnerText = decryptedValue;

                    }
                }

            }

        }



        public static DataTable SortData(DataTable dt, string sortOrder)
        {
            if (!String.IsNullOrEmpty(sortOrder))
            {
                DataView view = dt.DefaultView;
                view.Sort = sortOrder;
                return view.ToTable();
            }
            else
                return dt;
        }


        public static string Decrypt(string encryptedValue)
        {
            Security cxcSecurity = new Security();
            string decryptedValue = null;

            if (encryptedValue != null)
            {
                decryptedValue = cxcSecurity.Decrypt(encryptedValue);
            }

            return decryptedValue;
        }


        public static string Encrypt(string decryptedValue)
        {
            Security cxcSecurity = new Security();
            string encryptedValue = null;

            if (decryptedValue != null)
            {
                encryptedValue = cxcSecurity.Encrypt(decryptedValue.ToUpper());
            }

            return encryptedValue;


        }


        public static XmlDocument ConvertClaimToXml(string dataFileNameWithPath, string dataFileExtension, string layoutFileName, string tpaId, string carrierId)
        {
            XmlDocument sourceDoc = new XmlDocument();
            string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
            string schemaPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFileName);

            TextFieldParser tfp = new TextFieldParser(dataFileNameWithPath, schemaPath);
            DataTable dt = tfp.ParseToDataTable();

            using (DataSet dsData = new DataSet())
            {
                if (dt != null)
                {
                    dsData.Tables.Add(dt);
                }
                sourceDoc.LoadXml(dsData.GetXml());
            }
            return sourceDoc;
        }


        public static DataTable ConvertClaimToDataTable(string dataFileNameWithPath, string dataFileExtension, string layoutFileName, string tpaId, string carrierId)
        {
            DataTable dtClaim=null;

            try
            {
                XmlDocument sourceDoc = new XmlDocument();
                string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
                string schemaPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFileName);

                if (dataFileExtension.ToUpper().Equals(CoreConstants.FILE_EXTN_XLS.ToUpper()) || dataFileExtension.ToUpper().Equals(CoreConstants.FILE_EXTN_XLSX.ToUpper()))
                {
                    dtClaim = CXCFileReader.Excel.ExcelFileReader.ParseToDataTable(dataFileNameWithPath, schemaPath);

                }
                else
                {
                    TextFieldParser tfp = new TextFieldParser(dataFileNameWithPath, schemaPath);
                    dtClaim = tfp.ParseToDataTable();
                }
            }
            catch(Exception ex)
            {
                throw new CXCCore.Utility.CustomException.CXCFileParseException(new CXCExceptionContext { FileNameWithPath = dataFileNameWithPath }, ex);
            }

            return dtClaim;
        }

        
        public static DataTable ConvertFeedToDataTable(string dataFileNameWithPath, string dataFileExtension, string layoutFileName, string tpaId, string carrierId)
        {
            DataTable dtFeed = null;
            try
            {
                XmlDocument sourceDoc = new XmlDocument();
                string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
                string schemaPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFileName);

                if (dataFileExtension.ToUpper().Equals(CoreConstants.FILE_EXTN_XLS.ToUpper()) || dataFileExtension.ToUpper().Equals(CoreConstants.FILE_EXTN_XLSX.ToUpper()))
                {
                    dtFeed = CXCFileReader.Excel.ExcelFileReader.ParseToDataTable(dataFileNameWithPath, schemaPath);

                }
                else
                {
                    TextFieldParser tfp = new TextFieldParser(dataFileNameWithPath, schemaPath);
                    dtFeed = tfp.ParseToDataTable();
                }
            }
            catch(Exception ex)
            {
                throw new CXCCore.Utility.CustomException.CXCFileParseException(new CXCExceptionContext { FileNameWithPath = dataFileNameWithPath }, ex);
            }

            return dtFeed;
        }
        

        public static DataTable ConvertXlSpreadsheetToDataTable(string tpaId, string carrierId, string dataFileNameWithPath, string excelSpreadsheetname, string layoutFileName)
        {
            string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
            string schemaPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFileName);

            DataTable dtClaim = null;
            dtClaim = CXCFileReader.Excel.ExcelFileReader.ParseToDataTable(dataFileNameWithPath, schemaPath, excelSpreadsheetname);
            return dtClaim;
        }


        public static DataTable ConvertClaimToDataTable(string dataFileNameWithPath, string schemaPath)
        {
            TextFieldParser tfp = new TextFieldParser(dataFileNameWithPath, schemaPath);
            DataTable dt = tfp.ParseToDataTable();

            return dt;
        }
        

        public static DataTable GetCheckSumDataForLH1(string tpaId, string carrierId, string serviceType, string type, string subtype, string outputFileNameWithPath, DateTime processedDate)
        {

            XmlDocument targetXmlDoc = new XmlDocument();
            targetXmlDoc.Load(outputFileNameWithPath);

            string serviceRecordCount = targetXmlDoc.DocumentElement.Attributes[CXCFileWriter.LH1Writer.ATTR_TOTAL_CLAIMS_COUNT].Value;
            string totalAmount = targetXmlDoc.DocumentElement.Attributes[CXCFileWriter.LH1Writer.ATTR_TOTAL_PAYMENT_AMOUNT].Value;
            string crossoverDateStr = targetXmlDoc.DocumentElement.Attributes[CXCFileWriter.LH1Writer.ATTR_FILE_DATE_TIME].Value;
            DateTime crossoverDate = DateTime.Parse(crossoverDateStr);


            string outputFileName = System.IO.Path.GetFileName(outputFileNameWithPath);

            DataTable dtCheckSum = DataModelHandler.MakeCheckSumTable();

            DataRow drCheckSum = dtCheckSum.NewRow();
            drCheckSum[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drCheckSum[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
            drCheckSum[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
            drCheckSum[CoreConstants.DBCOLUMN_TYPE] = type;
            drCheckSum[CoreConstants.DBCOLUMN_SUBTYPE] = subtype;

            drCheckSum[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
            drCheckSum[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = crossoverDateStr;

            drCheckSum[CoreConstants.DBCOLUMN_FILE_NAME] = outputFileName;

            drCheckSum[CoreConstants.DBCOLUMN_ROW_COUNT] = serviceRecordCount;
            drCheckSum[CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1] = totalAmount;

            dtCheckSum.Rows.Add(drCheckSum);


            dtCheckSum.AcceptChanges();

            return dtCheckSum;
        }


        public static void RemoveTotalAmountFromLH1OutputFile(string outputFileNameWithPath)
        {
            XmlDocument targetXmlDoc = new XmlDocument();
            targetXmlDoc.Load(outputFileNameWithPath);
            targetXmlDoc.DocumentElement.RemoveAttribute(CXCFileWriter.LH1Writer.ATTR_TOTAL_PAYMENT_AMOUNT);
            targetXmlDoc.Save(outputFileNameWithPath);

        }


        public static string GetStringValue(DataRow dr, string columnName, bool trim=false)
        {
            string value = null;
            object valueObj = dr[columnName];
            if (valueObj != DBNull.Value)
            {
                value = Convert.ToString(valueObj);
                if (value!=null && trim)
                {
                    value = value.Trim();
                }

            }
            return value;
        }


        public static double GetDoubleValue(DataRow dr, string columnName)
        {
            double value = 0d;
            if (dr != null && columnName != null)
            {
                if (!Convert.IsDBNull(dr[columnName]))
                {
                    value = Convert.ToDouble(dr[columnName]);
                }
            }
            return value;
        }


        public static void SetDoubleValue(DataRow dr, string columnName, double value)
        {
            if (dr != null && columnName != null)
            {
                if (value == 0)
                {
                    dr[columnName] = DBNull.Value;
                }
                else
                {
                    dr[columnName] = value;
                }
            }
        }


        public static int GetIntValue(DataRow dr, string columnName)
        {
            int value = 0;
            object valueObj = dr[columnName];
            if (valueObj != DBNull.Value)
            {
                value = Convert.ToInt32(valueObj);
            }
            return value;

        }


        public static long GetLongValue(DataRow dr, string columnName)
        {
            long value = 0;
            object valueObj = dr[columnName];
            if (valueObj != DBNull.Value)
            {
                value = Convert.ToInt64(valueObj);
            }
            return value;

        }


        public static bool GetBooleanValue(DataRow dr, string columnName)
        {
            bool value = false;
            if (dr != null && columnName != null && !Convert.IsDBNull(dr[columnName]))
            {
                value = Convert.ToBoolean(dr[columnName]);
            }
            return value;
        }
   

        public static string RemoveHyphensAndSpaces(string value)
        {
            string newValue = null;
            if (value != null)
            {
                newValue=value.Replace("-", "");
                newValue = newValue.Replace(" ", "");
            }
            return newValue;
        }


        public static string RemoveSubstringsFromString(IList<String> substringsToBeRemovedFromValue, string fromValue, bool subStringisWholeWord = false)
        {

            if (!String.IsNullOrEmpty(fromValue) && substringsToBeRemovedFromValue != null && substringsToBeRemovedFromValue.Count > 0)
            {
                foreach (string subString in substringsToBeRemovedFromValue)
                {
                    if (subStringisWholeWord)
                    {
                        string compareString = String.Concat(subString, " ");
                        if (fromValue.StartsWith(compareString, true, System.Globalization.CultureInfo.CurrentCulture))
                        {
                            fromValue = fromValue.Substring(subString.Length);
                        }

                        compareString = String.Concat(" ", subString, " ");
                        fromValue = Regex.Replace(fromValue, compareString, "", RegexOptions.IgnoreCase);

                        compareString = String.Concat(" ", subString);
                        if (fromValue.EndsWith(compareString, true, System.Globalization.CultureInfo.CurrentCulture))
                        {
                            fromValue = fromValue.Substring(0, fromValue.Length - subString.Length);
                        }

                    }
                    else
                    {
                        fromValue = fromValue.Replace(subString, "");
                    }
                }
            }
            return fromValue;
        }
        

        public static string GetMapColumnName(XmlNode childNode, string genericXmlElementName, string rootNodeName)
        {

            string mapColumnName = genericXmlElementName;
            XmlNode ancestorNode = childNode.ParentNode;

            while (ancestorNode != null && !ancestorNode.Name.Equals(rootNodeName))
            {

                mapColumnName = ancestorNode.Name + "/" + mapColumnName;
                ancestorNode = ancestorNode.ParentNode;
            }


            return mapColumnName;
        }
        

        public static void CopyItems(IDictionary<string, object> fromList, IDictionary<string, object> toList)
        {
            foreach (string key in fromList.Keys)
            {
                toList.Add(key, fromList[key]);
            }
        }


        public static void PopulateList(XmlColumnMap xcm, XmlNode node, IDictionary<string, object> xoFileList, string rootNodeName)
        {
            foreach (XmlNode childNode in node.ChildNodes)
            {
                if (!XmlHandler.HasChildNodes(childNode))
                {
                    string xmlElem = childNode.Name;
                    string textValue = childNode.InnerText;
                    if (!String.IsNullOrEmpty(textValue))
                    {
                        string genericXmlElementName = childNode.Name;
                        string mapColumnName = GetMapColumnName(childNode, genericXmlElementName, rootNodeName);

                        string tableColumnName = xcm.GetTableColumnForXmlElem(mapColumnName);
                        if (!string.IsNullOrEmpty(tableColumnName))
                        {
                            xoFileList.Add(tableColumnName, textValue);
                        }
                    }
                }
            }
        }


        public static void LogAndSendEmailAlertForException(log4net.ILog log, Exception ex, LifeCycle lifeCycle)
        {
            if (!(ex is CXCClientException))
            {
                string typeName = ex.TargetSite.ReflectedType.FullName;

                StringBuilder errorMsg = new StringBuilder("Error in ").Append(typeName).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    errorMsg = errorMsg.Append(ex.InnerException.Message).Append("\r\n").Append(ex.InnerException.StackTrace);

                }
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);

                if (ex is CXCException && ((CXCException)ex).ExceptionContext != null)
                {
                    errorMsg = new StringBuilder("\r\n").Append(((CXCException)ex).ExceptionContext.ToString());
                    Console.WriteLine(errorMsg);
                    log.Error(errorMsg);
                }

                SendEmailAlertForException(typeName, errorMsg.ToString(), lifeCycle);
            }
        }


        public static void SendEmailAlertForException(string sourceExecutorName, string errorInfo, LifeCycle lifeCycle)
        {
            string tpaId = lifeCycle.TPAId;
            string carrierId = lifeCycle.CarrierId;
            ISet<string> toAddresses = ParamReader.GetStateParamValues(null, null, "EXCEPTION", "TO_ADDR");
            string ccAddress = ParamReader.GetStateParamValue(null, null, "EXCEPTION", "CC_ADDR", false);
            string bccAddress = ParamReader.GetStateParamValue(null, null, "EXCEPTION", "BCC_ADDR", false);

            IEmail email = new Email();

            StringBuilder subject= new (ParamReader.GetStateParamValue(null, null, "EXCEPTION", "SUBJECT"));
            string subjectPrefix = GetEmailSubjectPrefix();
            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject);
            }
            subject = subject.Append(sourceExecutorName);

            if (!String.IsNullOrEmpty(tpaId))
            {
                subject = subject.Append(" for TPA ").Append(tpaId);
            }

            if (!String.IsNullOrEmpty(carrierId))
            {
                subject = subject.Append(" for Carrier ").Append(carrierId);
            }

            StringBuilder body = new (errorInfo);
            body.Append(Environment.NewLine);
            body.Append("See log file for additional details...");

            email.subject(subject.ToString());
            email.bodyHtml = true;
            email.body(body.ToString());

            email.recipients(toAddresses);
            if (!String.IsNullOrEmpty(ccAddress))
            {
                email.cc(ccAddress);
            }
            if (!String.IsNullOrEmpty(bccAddress))
            {
                email.bcc(bccAddress);
            }

            email.send();

        }

#pragma warning disable 1692   // disable the ‘Invalid Number’ warning
#pragma warning disable S100 // Methods and properties should be named in PascalCase
        public static void SendEmailAlertToTPAForException(CXCClientException exception, LifeCycle lifeCycle)
#pragma warning restore S100 // Methods and properties should be named in PascalCase
#pragma warning restore 1692  // restore  the ‘Invalid Number’ warning
        {
            CXCExceptionContext exContext = exception.ExceptionContext;
            string fileName = null;
            if (!String.IsNullOrEmpty(exContext.FileNameWithPath))
            {
                fileName=System.IO.Path.GetFileName(exContext.FileNameWithPath);
            }


            ISet<string> toAddresses = ParamReader.GetStateParamValues(lifeCycle.TPAId, null, CoreConstants.CONFIG_PARAM_ALERT_TPA, CoreConstants.CONFIG_PARAM_TO_ADDR);
            string ccAddress = ParamReader.GetStateParamValue(lifeCycle.TPAId, null, CoreConstants.CONFIG_PARAM_ALERT_TPA, CoreConstants.CONFIG_PARAM_CC_ADDR, false);
            string bccAddress = ParamReader.GetStateParamValue(lifeCycle.TPAId, null, CoreConstants.CONFIG_PARAM_ALERT_TPA, CoreConstants.CONFIG_PARAM_BCC_ADDR, false);

            IEmail email = new Email();

            email.subject(GetEmailSubject(lifeCycle, fileName, exContext.IsAControlFile));
            email.bodyHtml = true;
            email.body(GetEmailBodyForTPAException(exception, lifeCycle));

            email.recipients(toAddresses);
            if (!String.IsNullOrEmpty(ccAddress))
            {
                email.cc(ccAddress);
            }
            if (!String.IsNullOrEmpty(bccAddress))
            {
                email.bcc(bccAddress);
            }

            email.send();


        }


        public static string GenerateHtmlRow(string column1, string column2, string column3, bool isRowBold = false)
        {
            StringBuilder htmlRow = new StringBuilder("<tr>");
            htmlRow.Append(GenerateHtmlTableColumn(column1, isRowBold));
            htmlRow.Append(GenerateHtmlTableColumn(column2, isRowBold));
            htmlRow.Append(GenerateHtmlTableColumn(column3, isRowBold));
            htmlRow.Append("</tr>");
            return htmlRow.ToString();
        }

        
        public static string GenerateHtmlRow(string column1, bool isRowBold = false)
        {
            StringBuilder htmlRow = new StringBuilder("<tr>");

            #region 1st column
            if (String.IsNullOrEmpty(column1))
            {
                htmlRow.Append("<td/>");
            }
            else
            {
                htmlRow.Append("<td>");
                if (isRowBold)
                {
                    htmlRow.Append("<b>");
                }
                htmlRow.Append(column1);
                if (isRowBold)
                {
                    htmlRow.Append("</b>");
                }
                htmlRow.Append("</td>"); ;
            }
            #endregion 1st column

            htmlRow.Append("</tr>");
            return htmlRow.ToString();
        }

        
        public static string GetCombinedNodeName(string stateId, string immediateChildNodeName)
        {
            if (!String.IsNullOrEmpty(stateId) && !String.IsNullOrEmpty(immediateChildNodeName))
            {
                StringBuilder nodeName = new StringBuilder(stateId).Append("/").Append(immediateChildNodeName);
                return nodeName.ToString();
            }
            else
            {
                return null;
            }


        }


        public static void ChangeToImpliedDecimal(DataRow drClaim, string columnName)
        {

            if (drClaim.Table.Columns.Contains(columnName))
            {
                if (drClaim[columnName] != DBNull.Value)
                {
                    double value = Convert.ToDouble(drClaim[columnName]);
                    value = value * 100;

                    drClaim[columnName] = value;
                }
            }

        }

        
        public static string GetLifeCycleEntryFolder(LifeCycle lifeCycle, FolderType folderType)
        {

            string rootFolder = null;
            string entryFolder = lifeCycle.EntryPoint;
            switch (folderType)
            {
                case FolderType.FTP:
                    rootFolder = GetFtpRootFolder();
                    break;
                case FolderType.STAGING:
                    rootFolder = GetStagingRootFolder();
                    break;
                case FolderType.ARCHIVE:
                    rootFolder = GetArchiveRootFolder();
                    break;
                default:
                    break;
            }

            string errorMsg = new StringBuilder("Possible Path Traversal Attack for root folder: ").Append(rootFolder).Append(" or for entry folder: ").Append(entryFolder).ToString();
            if (!String.IsNullOrEmpty(rootFolder))

                if (!String.IsNullOrEmpty(rootFolder))
                {
                    entryFolder = System.IO.Path.Combine(rootFolder, lifeCycle.EntryPoint);
                }


            if (String.Compare(folderType.ToString(),FolderType.ARCHIVE.ToString(), true) != 0 && String.IsNullOrEmpty(rootFolder))
            {
                throw new CXCConfigException(errorMsg);
            }


            if (!String.IsNullOrEmpty(rootFolder) && rootFolder.Contains(".."))
            {
                throw new CXCConfigException(errorMsg);
            }

            if (!String.IsNullOrEmpty(entryFolder) && entryFolder.Contains(".."))
            {
                throw new CXCConfigException(errorMsg);
            }



            if (!String.IsNullOrEmpty(rootFolder))
            {
                Uri parentUri = new Uri(rootFolder);
                Uri childUri = new Uri(entryFolder);
                if (!parentUri.IsBaseOf(childUri))
                {
                    throw new CXCConfigException(errorMsg);
                }
            }

            return entryFolder;

        }


        public static string GetLifeCycleExitFolder(LifeCycle lifeCycle, FolderType folderType)
        {
            string rootFolder = null;
            string exitFolder = lifeCycle.ExitPoint;

            switch (folderType)
            {
                case FolderType.FTP:
                    rootFolder = GetFtpRootFolder();
                    break;
                case FolderType.STAGING:
                    rootFolder = GetStagingRootFolder();
                    break;
                case FolderType.ARCHIVE:
                    rootFolder = GetArchiveRootFolder();
                    break;
                default:
                    break;
            }

            string errorMsg = new StringBuilder("Possible Path Traversal Attack for root folder: ").Append(rootFolder).Append(" or for exit folder: ").Append(exitFolder).ToString();
            if (!String.IsNullOrEmpty(rootFolder))
            {
                exitFolder = System.IO.Path.Combine(rootFolder, lifeCycle.ExitPoint);
            }


            if (String.Compare(folderType.ToString(), FolderType.ARCHIVE.ToString(), true) != 0 && String.IsNullOrEmpty(rootFolder))
            {
                throw new CXCConfigException(errorMsg);
            }
            if (!String.IsNullOrEmpty(rootFolder) && rootFolder.Contains(".."))
            {
                throw new CXCConfigException(errorMsg);
            }

            if (!String.IsNullOrEmpty(exitFolder) && exitFolder.Contains(".."))
            {
                throw new CXCConfigException(errorMsg);
            }


            if (!String.IsNullOrEmpty(rootFolder))
            {
                Uri parentUri = new Uri(rootFolder);
                Uri childUri = new Uri(exitFolder);
                if (!parentUri.IsBaseOf(childUri))
                {
                    throw new CXCConfigException(errorMsg);
                }
            }

            return exitFolder;

        }


        //public static void UploadFileViaSFTP(string sourceFileNameWithPath, string targetFileNameWithPath, string hostName, string port, string userId, string password, int noOfRetryAttemptsAllowed = 0)
        //{
        //    int attempt=0;
        //    SshTransferProtocolBase sshCp = null;
        //    do
        //    {
        //        if (!String.IsNullOrEmpty(port))
        //        {
        //            hostName = new StringBuilder(hostName).Append(":").Append(port).ToString();
        //        }


        //        try
        //        {

        //            sshCp = new Sftp(hostName, userId);
        //            sshCp.Password = Helper.Decrypt(password);
        //            sshCp.Connect();
        //            sshCp.Put(sourceFileNameWithPath, targetFileNameWithPath);

        //            break;
        //        }
        //        catch (Exception e)
        //        {
        //            if (attempt >=noOfRetryAttemptsAllowed)
        //            {
        //                string errormsg = "Error uploading file " + sourceFileNameWithPath + " to " + targetFileNameWithPath + " folder on FTP Server " + hostName;
        //                throw new CXCException(new CXCExceptionContext { Comment = errormsg }, e);
        //            }

        //        }
        //        finally
        //        {
        //            if (sshCp != null && sshCp.Connected)
        //            {
        //                sshCp.Close();
        //            }

        //            attempt++;
        //        }
        //    } while (attempt <= noOfRetryAttemptsAllowed);
        //}
               

        public static string GetFtpRootFolder()
        {
            string rootFolder = null;
            bool ftpPathInDBIsRelative = Convert.ToBoolean(ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_FTP, CoreConstants.PARAM_NAME_PATH_IN_DB_IS_RELATIVE));
            if (ftpPathInDBIsRelative)
            {
                rootFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_FTP, CoreConstants.PARAM_NAME_ROOT_FOLDER_FOR_PATH_IN_DB);
            }
            return rootFolder;
        }


        public static string GetSubFolderNameToPushAutomatedFilesOnNumbersMismatch()
        {
            string subFolderName = null;
            subFolderName = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_FTP, CoreConstants.PARAM_NAME_SUB_FOLDER_TO_PUSH_AUTOMATED_FILES_ON_NUMBERS_MISMATCH);
            return subFolderName;
        }
        

        private static string GetStagingRootFolder()
        {
            string rootFolder = null;
            bool stagingPathInDBIsRelative = Convert.ToBoolean(ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_STAGING, CoreConstants.PARAM_NAME_PATH_IN_DB_IS_RELATIVE));
            if (stagingPathInDBIsRelative)
            {
                rootFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_STAGING, CoreConstants.PARAM_NAME_ROOT_FOLDER_FOR_PATH_IN_DB);
            }
            return rootFolder;
        }

        
        private static string GetArchiveRootFolder()
        {
            string rootFolder = null;
            bool archivePathInDBIsRelative = Convert.ToBoolean(ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_ARCHIVE, CoreConstants.PARAM_NAME_PATH_IN_DB_IS_RELATIVE));
            if (archivePathInDBIsRelative)
            {
                rootFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_ARCHIVE, CoreConstants.PARAM_NAME_ROOT_FOLDER_FOR_PATH_IN_DB);
            }
            return rootFolder;
        }
        

        public static string GetServiceTypeDesc(string serviceType)
        {
            string serviceTypeDesc = null;
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                serviceTypeDesc = ClaimConstants.CLAIM_SERVICE_TYPEDESC_HEALTH;
            }
            else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_OTHER_HEALTH))
            {
                serviceTypeDesc = ClaimConstants.CLAIM_SERVICE_TYPEDESC_OTHER_HEALTH;
            }
            else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA))
            {
                serviceTypeDesc = ClaimConstants.CLAIM_SERVICE_TYPEDESC_PHARMA;
            }
            else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL))
            {
                serviceTypeDesc = ClaimConstants.CLAIM_SERVICE_TYPEDESC_DENTAL;
            }
            else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_VISION))
            {
                serviceTypeDesc = ClaimConstants.CLAIM_SERVICE_TYPEDESC_VISION;
            }
            else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_DEPENDENT_CARE))
            {
                serviceTypeDesc = ClaimConstants.CLAIM_SERVICE_TYPEDESC_DEPENDENT_CARE;
            }
            else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_MEDICARE))
            {
                serviceTypeDesc = ClaimConstants.CLAIM_SERVICE_TYPEDESC_MEDICARE;
            }
            return serviceTypeDesc;
        }


        public static string DetermineOutputFileName(string fileNameTemplate, string tpaId, string carrierId = null, string ein = null, string lifeCycleStateName=null, string program=null)
        {
            string targetName = fileNameTemplate;

            string dateTimeFormatStr = null;
            if (!String.IsNullOrEmpty(lifeCycleStateName))
            {
                dateTimeFormatStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(lifeCycleStateName, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_DATETIME_FORMAT_IN_FILENAME, false);
            }

            DateTime currentDate = DateTime.Now;
            if (String.IsNullOrEmpty(dateTimeFormatStr))
            {
                dateTimeFormatStr = CoreConstants.DATETIME_FORMAT_YEAR_FIRST3;
            }
            string currentDateTimeStr = currentDate.ToString(dateTimeFormatStr);

            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId.ToUpper());

            targetName = ReplacePlaceholderInFileName(targetName, CoreConstants.PLACEHOLDER_CARRIERID, carrierId );
            targetName = ReplacePlaceholderInFileName(targetName, CoreConstants.PLACEHOLDER_EIN, ein);
            targetName = ReplacePlaceholderInFileName(targetName, CoreConstants.PLACEHOLDER_PROGRAM, program);

            return targetName;
        }


        public static string DetermineOutputFileNameForInstance(string targetInstanceId, string fileNameTemplate, string tpaId, string carrierId = null, string ein = null, string lifeCycleStateName = null)
        {
            string targetName = fileNameTemplate;

            string dateTimeFormatStr = null;
            if (!String.IsNullOrEmpty(lifeCycleStateName))
            {
                dateTimeFormatStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(lifeCycleStateName, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_DATETIME_FORMAT_IN_FILENAME, false);
            }

            DateTime currentDate = DateTime.Now;
            if (String.IsNullOrEmpty(dateTimeFormatStr))
            {
                dateTimeFormatStr = CoreConstants.DATETIME_FORMAT_YEAR_FIRST3;
            }
            string currentDateTimeStr = currentDate.ToString(dateTimeFormatStr);

            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId.ToUpper());

            targetName = ReplacePlaceholderInFileName(targetName, CoreConstants.PLACEHOLDER_CARRIERID, carrierId);
            targetName = ReplacePlaceholderInFileName(targetName, CoreConstants.PLACEHOLDER_EIN, ein);
            targetName = ReplacePlaceholderInFileName(targetName, CoreConstants.PLACEHOLDER_PROGRAM, targetInstanceId);

            return targetName;
        }




        public static string ReplacePlaceholderInFileName(string fileName, string placeholder, string value)
        {
            if (!String.IsNullOrEmpty(fileName) && !String.IsNullOrEmpty(placeholder))
            {
                int indexToPlaceholder = fileName.IndexOf(placeholder);
                if (indexToPlaceholder >= 0)
                {
                    if (!String.IsNullOrEmpty(value))
                    {
                        fileName = fileName.Replace(placeholder, value.ToUpper());
                    }
                    else
                    {
                        fileName = new StringBuilder(fileName.Substring(0, indexToPlaceholder - 1)).Append(fileName.Substring(indexToPlaceholder + placeholder.Length)).ToString();
                    }
                }
            }
            return fileName;
        }

        public static void SendEmailAlertForErrorFeeds( List<string> errorFilenames, LifeCycle lifeCycle,string subjectSuffix)
        {
            string tpaId = lifeCycle.TPAId;
            string carrierId = lifeCycle.CarrierId;            
            ISet<string> toAddresses = ParamReader.GetStateParamValues(tpaId, null,CoreConstants.CONFIG_PARAM_ALERT_TPA, CoreConstants.CONFIG_PARAM_TO_ADDR);
            string ccAddress = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_PARAM_ALERT_TPA, CoreConstants.CONFIG_PARAM_CC_ADDR, false);
            string bccAddress = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_PARAM_ALERT_TPA, CoreConstants.CONFIG_PARAM_BCC_ADDR, false);
  
            IEmail email = new Email();
            StringBuilder subject = new (ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_PARAM_ALERT_TPA, CoreConstants.CONFIG_PARAM_SUBJECT));
            string subjectPrefix = GetEmailSubjectPrefix();
            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject);
            }

            if (!String.IsNullOrEmpty(subjectSuffix))
            {
                subject =  subject.Append(' ').Append(subjectSuffix);
            }


            email.subject(subject.ToString());
            email.bodyHtml = true;
            email.body(GetEmailBodyForAlertForErrorFeeds(errorFilenames,carrierId));

            email.recipients(toAddresses);
            if (!String.IsNullOrEmpty(ccAddress))
            {
                email.cc(ccAddress);
            }
            if (!String.IsNullOrEmpty(bccAddress))
            {
                email.bcc(bccAddress);
            }

            email.send();

        }


        private static string GetEmailBodyForAlertForErrorFeeds(List<string> errorFilenames, string carrierId)
        {
            int fileIndex = 0;
            StringBuilder emailContent = new StringBuilder("<html><body>");
            emailContent.Append("We ran into one or more errors while parsing one or more claim feeds from ").Append(carrierId).Append(". ");
            emailContent.Append("The error rows have been skipped and the remaining rows have been parsed successfully. ");
            emailContent.Append("We have generated error files corresponding to each feed where we ran into an error. Following is/are the error file(s) generated:");
           

            emailContent.Append("<br/>");
            emailContent.Append("<br/>");

            emailContent.Append("<table  border = '1' >");
            foreach (string fileName in errorFilenames)
            {
                fileIndex++;
                emailContent.Append("<tr>");
                emailContent.Append("<td>").Append(fileIndex).Append(" </td> ");
                emailContent.Append("<td>").Append((Path.GetFileName(fileName))).Append("</td>");
                emailContent.Append("</tr>");

            }
            emailContent.Append("</table>");       
       
            emailContent.Append("<br/>");
            emailContent.Append("Please help resolve this.");
            emailContent.Append("<br/>");  
            emailContent.Append("Note that these error files will be made available in manual folder after the Audit Report is sent out.");
            emailContent.Append("<br/>");
            emailContent.Append("<br/>");
            emailContent.Append("Thank You,");
            emailContent.Append("<br/>");
            emailContent.Append("CXC Solutions");


            return emailContent.ToString();
        }


        private static string GenerateHtmlTableColumn(string columnValue, bool isBold, bool? alignRight = null)
        {
            StringBuilder htmlTableColumn = new StringBuilder();
            if (String.IsNullOrEmpty(columnValue))
            {
                htmlTableColumn.Append("<td/>");
            }
            else
            {
                if (alignRight.HasValue && alignRight.Value)
                {
                    htmlTableColumn.Append("<td align='right'>");
                }
                else
                {
                    htmlTableColumn.Append("<td>");
                }

                if (isBold)
                {
                    htmlTableColumn.Append("<b>");
                }
                htmlTableColumn.Append(columnValue);
                if (isBold)
                {
                    htmlTableColumn.Append("</b>");
                }
                htmlTableColumn.Append("</td>");
            }

            return htmlTableColumn.ToString();
        }






        private static string GetEmailSubject(LifeCycle lifeCycle,  string fileName, bool isControlFile)
        {
            StringBuilder subject = new (ParamReader.GetStateParamValue(lifeCycle.TPAId, null, "ALERT_TPA", "SUBJECT"));
            string subjectPrefix = GetEmailSubjectPrefix();
            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject);
            }
            subject = subject.Append(lifeCycle.TPAId).Append(' ');
            if (!String.IsNullOrEmpty(lifeCycle.CarrierId))
            {
                subject = subject.Append(lifeCycle.CarrierId);
            }

            if (isControlFile)
            {
                subject = subject.Append(" Control file ");
            }
            else
            {
                if (!String.IsNullOrEmpty(fileName))
                {
                    subject = subject.Append(" feed ");
                }
            }

            return subject.ToString();
        }


#pragma warning disable 1692   // disable the ‘Invalid Number’ warning
#pragma warning disable S100 // Methods and properties should be named in PascalCase
        private static string GetEmailBodyForTPAException(CXCClientException exception, LifeCycle lifeCycle)
#pragma warning restore S100 // Methods and properties should be named in PascalCase
#pragma warning restore 1692  // restore  the ‘Invalid Number’ warning
        {
            StringBuilder body = new StringBuilder(Environment.NewLine);
            if (exception.ExceptionContext.IsAControlFile)
            {
                body.Append("We ran into the following error while processing Control file: ");
                body.Append("<br/><br/>&nbsp;&nbsp;&nbsp;&nbsp;").Append(exception.Message.Replace("\r\n", "<br/>"));
                string contextStr = exception.ExceptionContext.ToString().Replace("\r\n", "<br/>");
                body.Append("<br/>").Append(contextStr);
                body.Append("<br/><br/>").Append("Please have this fixed and re-send the file. ");
            }
            else
            {
                body.Append("We ran into the following error while processing: ");
                body.Append("<br/><br/>&nbsp;&nbsp;&nbsp;&nbsp;").Append(exception.Message.Replace("\r\n", "<br/>"));
                string contextStr = exception.ExceptionContext.ToString().Replace("\r\n", "<br/>");
                body.Append("<br/>").Append(contextStr);
                body.Append("<br/><br/>").Append("Please help resolve this. ");

                if (!ContinueToNextFeed(exception, lifeCycle))
                {
                    body.Append("<br/><br/>").Append("Note: The remaining feeds (if any) for this Carrier would have therefore not been processed. ");
                }
            }

            body.Append("<br/><br/>").Append("Thank you,");
            body.Append("<br/>").Append("CXC Solutions");

            return body.ToString();
        }


        public static void MoveGeneratedFilesToSubFolder(IDataHandler dh, string tpaId, string lifecycleForPushingAutomatedFiles)
        {
            string cycleEndPoint = string.Empty;
            string[] lifecycleForPushingAutomatedFile = lifecycleForPushingAutomatedFiles.Split(':');
            string cycleName = lifecycleForPushingAutomatedFile[0];
            string cycleState = lifecycleForPushingAutomatedFile[1];

            DataTable dtOutputFilePath = dh.GetDataTable(SQLSource.GenSelectSqlForOutputFolderName(tpaId, cycleName, cycleState));
            foreach (DataRow drOutputFilePath in dtOutputFilePath.Rows)
            {
                cycleEndPoint = drOutputFilePath.Field<string>(CoreConstants.DBCOLUMN_CYCLE_END_POINT);
            }

            string ftpRootFolder = GetFtpRootFolder();
            string subFolderToPushAutomatedFilesToOnNumbersMismatch = GetSubFolderNameToPushAutomatedFilesOnNumbersMismatch();
            string folderPathForAutomatedFiles = Path.Combine(ftpRootFolder, cycleEndPoint);
            string subFolderPathToPushAutomatedFiles = Path.Combine(folderPathForAutomatedFiles, subFolderToPushAutomatedFilesToOnNumbersMismatch);
            

            // Get list of file generated today
            var outputFilesGeneratedToday = Directory.GetFiles(folderPathForAutomatedFiles).Where(x => new FileInfo(x).CreationTime.Date == DateTime.Today.Date).ToList();

            if (!Directory.Exists(subFolderPathToPushAutomatedFiles))
            {
                Directory.CreateDirectory(subFolderPathToPushAutomatedFiles);
            }

            foreach (var outputFile in outputFilesGeneratedToday)
            {
                string subFolderOutputFile = Path.Combine(subFolderPathToPushAutomatedFiles, (new FileInfo(outputFile)).Name);
                if (!File.Exists(subFolderOutputFile))
                {
                    File.Move(outputFile, subFolderOutputFile);
                }

            }
        }


        public static void LogAndOrWriteToConsole(log4net.ILog log, StringBuilder msg, bool isInfo = true, bool writeToConsole = true)
        {

            if (writeToConsole)
                Console.WriteLine(msg.ToString());
             
            if (isInfo)
                log.Info(msg.ToString());
            else
                log.Debug(msg.ToString());
            
        }


        public static void LogAndOrWriteToConsole(log4net.ILog log, string msg, bool isInfo = true, bool writeToConsole = true)
        {

            if (writeToConsole)
                Console.WriteLine(msg);

            if (isInfo)
                log.Info(msg);
            else
                log.Debug(msg);

        }



        public static void TakeActionOnClientException(log4net.ILog log, CXCClientException ex, LifeCycle lifeCycle)
        {
            string typeName = ex.TargetSite.ReflectedType.FullName;
            StringBuilder errorMsg = new StringBuilder("Error in ").Append(typeName).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.ExceptionContext.ToString()).Append("\r\n").Append(ex.StackTrace);
            log.Error(errorMsg);
            Console.WriteLine(errorMsg);
            if (ex.InnerException != null)
            {
                errorMsg = new StringBuilder("\r\n").Append(ex.InnerException.Message).Append("\r\n").Append(ex.InnerException.StackTrace);
                log.Error(errorMsg);
            }


            if (ex.SendEmailAlertToTPA(lifeCycle.TPAId))
            {
                SendEmailAlertToTPAForException(ex, lifeCycle);
            }
            else
            {
                SendEmailAlertForException(typeName, errorMsg.ToString(), lifeCycle);
            }
            RenameErrorFile(log, ex.ExceptionContext.FileNameWithPath);
        }
        

        public static bool ContinueToNextFeed(CXCClientException exception, LifeCycle lifeCycle)
        {
            bool continueToNextFeedOnCustomError = false;
            string continueToNextFeedOnCustomErrorStr = ParamReader.GetStateParamValue(lifeCycle.TPAId, lifeCycle.CarrierId, Helper.GetCombinedNodeName(lifeCycle.State, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_CONTINUE_TO_NEXT_FEED_ON_CUSTOM_ERROR, false);
            if (!String.IsNullOrEmpty(continueToNextFeedOnCustomErrorStr))
            {
                continueToNextFeedOnCustomError = Convert.ToBoolean(continueToNextFeedOnCustomErrorStr);
            }
            bool continueToNextFeed = continueToNextFeedOnCustomError || exception.ContinueToNextFeed;
            return continueToNextFeed;

        }


        public static string CleanupSSN(DataRow drClaim, string columnName, short zeroPrefixSSNFromLengthOnwards)
        {
            string ssn = Helper.RemoveHyphensAndSpaces(Convert.ToString(drClaim[columnName]));

            ssn = Helper.ZeroPrefixSSN(ssn, zeroPrefixSSNFromLengthOnwards);
            return ssn;

        }


        public static IList<String> ConvertDelimitedStringToList(string value, char delimiter = ',')
        {
            List<String> values = null;
            if (!String.IsNullOrEmpty(value))
            {
                values = value.Split(delimiter).Select(c => c.ToString().Trim()).ToList<String>();
            }
            return values;
        }


        private static string ZeroPrefixSSN(string ssn, short forSSNLengthEqualToOrGreaterThan)
        {
            string updatedSSN = ssn;
            if (!String.IsNullOrEmpty(ssn))
            {
                ssn = ssn.Trim();
                if (forSSNLengthEqualToOrGreaterThan > 0 && ssn.Length >= forSSNLengthEqualToOrGreaterThan && ssn.All(char.IsNumber))
                {
                    ssn = ssn.PadLeft(9, '0');
                }
            }
            return ssn;
        }


        private static void RenameErrorFile(log4net.ILog log, string sourceFileNameWithPath)
        {
            if (!String.IsNullOrEmpty(sourceFileNameWithPath))
            {
                string sourceFileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourceFileNameWithPath);
                string sourceFileNameExtension = Path.GetExtension(sourceFileNameWithPath);
                string sourceDirectory = Path.GetDirectoryName(sourceFileNameWithPath);
                string errorFileNameWithPath = Path.Combine(sourceDirectory, String.Concat(sourceFileNameWithoutExtension, CoreConstants.ERROR_FILE_SUFFIX_ERROR, sourceFileNameExtension));
                System.IO.File.Move(sourceFileNameWithPath, errorFileNameWithPath);
                StringBuilder processedMsg = new StringBuilder("Renamed file ").Append(sourceFileNameWithPath).Append(" to ").Append(errorFileNameWithPath);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
            }
        }


        public static bool HasOnlyValidCharacters(string value)
        {
            //Note: Expected Characters are : alphabets, numerals, hyphen, underscore, space and dot

            var regexPatternForAllowedCharacters = new Regex(@"^([A-Za-z0-9_\-\s\.]+)$");
            if (regexPatternForAllowedCharacters.IsMatch(value))
            {
                return true;
            }
            else
            {
                return false;

            }

        }


        public static String RemoveSpecialCharacters(string value)
        {
            //Note: Expected Special Characters are : hyphen, underscore, space and dot. 

            return Regex.Replace(value, @"[_\-\s\.]", string.Empty);

        }


        public static string GetEmailSubjectPrefix()
        {
            string solutionName = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_SETTING, CoreConstants.PARAM_NAME_SOLUTION_NAME, true);
            string envName = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_SETTING, CoreConstants.PARAM_NAME_ENV_NAME, false);
            string subjectPrefix = String.Concat(solutionName, envName);
            return subjectPrefix;
        }

    }
}
