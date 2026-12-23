using CXCNotifier.Source.Implementation;
using CXCDataAccess.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;

namespace CXCSubstantiationDataExtractor.Utility
{
    public static class Helper
    {
        private static readonly string EXCEPTION_EMAIL_SUBJECT = "Exception in DataExtract for TPAId: ";
        private static readonly string EXCEPTION_EMAIL_BODY_FOOTER = "See log file for additional details...";

        public static long GetRowsCount(DataTable dtTable)
        {
            long count = 0;

            if (dtTable != null && dtTable.Rows != null)
            {
                count = dtTable.Rows.Count;
            }
            return count;
        }

        public static long GetCount(DataTable dtTable)
        {
            long count = 0;

            if (dtTable != null && dtTable.Rows.Count > 0)
            {
                count = Convert.ToInt64(dtTable.Rows[0][0]);
            }
            return count;
        }
        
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
        
        public static DateTime? GetDateValue(DataRow dr, string columnName)
        {
            DateTime? value = null;

            if (dr[columnName] != DBNull.Value)
            {
                value = (DateTime?)dr[columnName];
            }

            return value;
        }
        
        public static bool GetBooleanValue(DataRow dr, string columnName)
        {
            bool value = false;
            object valueObj = dr[columnName];
            if (valueObj != DBNull.Value)
            {
                value = Convert.ToBoolean(valueObj);
            }
            return value;
        }
        
        public static string ConvertToString(DateTime? dateTime)
        {
            string dateTimeStr = null;
            if (dateTime.HasValue)
            {
                dateTimeStr = dateTime.Value.ToString();
            }
            return dateTimeStr;
        }
              
               
        public static void AddMessageToLog(ILog log, string strMsg, bool isErrorMsg = false)
        {
           if(isErrorMsg)
           {
               log.Error(strMsg);
           }
           else
           {
               log.Info(strMsg);
           }            
            Console.WriteLine(strMsg);
        }
        
        
        public static void SendEmailAlertForException(ConfigurationHelper configurationHelper, string errorInfo, string tpaId)
        {
            IEmail email = new Email();

            StringBuilder subject = new (EXCEPTION_EMAIL_SUBJECT);
            subject.Append(tpaId);

            string subjectPrefix = GetEmailSubjectPrefix(configurationHelper);
            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject);
            }

            StringBuilder body = new (errorInfo);
            body.Append(Environment.NewLine);
            body.Append(EXCEPTION_EMAIL_BODY_FOOTER);

            email.subject(subject.ToString());
            email.bodyHtml = true;
            email.body(body.ToString());

            email.recipient(configurationHelper.GetValue(Constants.CONFIG_KEY_DEFAULT_TO_ADDRESS));

            email.send();

        }



        public static bool IsLastExtractErroneous(DBDataAccessor dataAccessor, ILog log, ICollection<string> sourceTableNames, string tpaId)
        {

            bool lastExtractForThisEntityHadFailed = false;
            int maxId;
            string sourceTableName;
            SqlWithParameters SqlWithParameters = SQLSource.GetLastSuccessfullyExtractedMaxIdSql(sourceTableNames.ToList(), tpaId);

            DataTable dtMaxIds = dataAccessor.GetDataTable(SqlWithParameters.Sql, SqlWithParameters.Parameters);


            foreach (DataRow drMaxIds in dtMaxIds.Rows)
            {
                sourceTableName = Helper.GetStringValue(drMaxIds, "SourceTableName");
                maxId = Helper.GetIntValue(drMaxIds, Constants.DBCOLUMN_ID);
                Helper.AddMessageToLog(log, String.Concat("Max ID successfully inserted into Target DB from  ", sourceTableName, " table in source from last run:  ", maxId));
            }

            int sum = dtMaxIds.AsEnumerable().Sum(x => x.Field<int>(Constants.DBCOLUMN_ID));

            //We do the sum, in order to check if any of (Claim or ConsolidatedClaim sourcetable) ,maxId inserted is non-zero.If any of the two Ids is non-zero
            //it means that the last run encountered some error.
            if (sum > 0)
            {
                lastExtractForThisEntityHadFailed = true;
                Helper.AddMessageToLog(log, "Last Extract for this Entity had failed");
            }
            else
            {
                Helper.AddMessageToLog(log, "Last Extract for this Entity was successful");
            }

            return lastExtractForThisEntityHadFailed;


        }

        public static int GetLastSuccessfullyExtractedId(DBDataAccessor dataAccessor, ILog log, string sourceTableName,string tpaId)
        {
            ICollection<string> sourceTableNames = new HashSet<string>
            {
                sourceTableName
            };
            SqlWithParameters SqlWithParameters = SQLSource.GetLastSuccessfullyExtractedMaxIdSql(sourceTableNames.ToList(), tpaId);
            DataTable dtSuccessfullyExtractedMaxId = dataAccessor.GetDataTable(SqlWithParameters.Sql, SqlWithParameters.Parameters);
            int Id = Helper.GetIntValue(dtSuccessfullyExtractedMaxId.Rows[0], Constants.DBCOLUMN_ID);
            Helper.AddMessageToLog(log, String.Concat("Max ID successfully inserted into Target DB from  ", sourceTableName, " table in source from last run:  ", Id));
            return Id;
        }

        public static string GetEmailSubjectPrefix(ConfigurationHelper configurationHelper)
        {
            string solutionName = configurationHelper.GetValue(Constants.CONFIG_KEY_SOLUTION_NAME);
            string envName = configurationHelper.GetValue(Constants.CONFIG_KEY_ENV);
            string subjectPrefix = String.Concat(solutionName, envName);
            return subjectPrefix;
        }
    }
}
