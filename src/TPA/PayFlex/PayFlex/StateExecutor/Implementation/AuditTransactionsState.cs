using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using CXC.PayFlex.Utility;
using CXCCore.Utility.CustomException;


namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class AuditTransactionsState :  LifeCycleStateExecutor

    {
        IDataHandler dh = DataHandler.Instance;

        protected static readonly ILog log = LogManager.GetLogger(typeof(AuditTransactionsState));

        public static readonly string STR_TRANSACTIONS_SUMMARY = "Transactions Summary - till date";
        public static readonly string STR_CXC_GENERATED_SUBSTANTIATED_FILE = "CXC Generated Files For Substantiated Transactions";
        public static readonly string STR_NO_CXC_GENERATED_SUBSTANTIATED_FILE = "No CXC Substantiation files were generated";
        public static readonly string STR_FILE_NAME = "File Name";
        public static readonly string STR_TOTAL_AMOUNT = "Amount";
        public static readonly string STR_FEEDS_PROCESSED = "Feeds Processed";
        public static readonly string STR_NUMBER_OF_TRANSACTIONS = "Number of Transactions";
        public static readonly string STR_CHANNEL = "Channel";
        public static readonly string STR_NUMBERS_MATCH = "Numbers Match";
        public static readonly string STR_NUMBERS_DO_NOT_MATCH = "Numbers Do Not Match";
        public static readonly string STR_CATEGORY = "Category";
        public static readonly string STR_NO_OF_TRANSACTIONS_SUBSTANTIATED_TODAY = "No. of Transactions that were Substantiated today ";
        public static readonly string STR_TOTAL_TRANSACTIONS = "Total Transactions Received";
        public static readonly string STR_FILTERED_TRANSACTIONS = "Filtered Transactions";
        public static readonly string STR_TRANSACTIONS_SUBSTANTIATED_TPA = "Transactions Substantiated by TPA ";
        public static readonly string STR_TRANSACTIONS_NO_CLAIM_MATCH = "Transactions for which there are no Claims to be matched against";
        public static readonly string STR_TRANSACTIONS_NOT_CONFIGURED_FOR_SUBSTANTIATION = "Transactions configured not to be considered for Substantiation";
        public static readonly string STR_TRANSACTIONS_NOT_SUBSTANTIATED = "Transactions that have not been Substantiated";
        public static readonly string STR_TRANSACTIONS_SUBSTANTIATED_TILL_DATE = "Transactions Substantiated";
        public static readonly string STR_SUBSTANTIATION_PERCENTAGE = "Substantiation %";
        public static readonly string STR_TOTAL = "Total";
        public static readonly string STR_ERROR = "Error";
        public static readonly string STR_PRODUCT = "ST";
        protected string state = null;
        protected string tpaId = null;
        private DateTime auditReportDate = DateTime.Today;
        private bool showSubstantiationPercent = false;

        private ISet<string> toAddresses = null;
        private string ccAddress = null;
        private string bccAddress = null;
        protected string dateColumnName = CoreConstants.DBCOLUMN_CROSSOVER_DATE;
        private bool numbersMatch = false;
        private string subject = null;
        private string subjectPrefix;

        protected override int Run()
        {
            int emailSendStatus = 0;

            tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                StringBuilder contextStr = new StringBuilder(tpaId);
                string emailContent = GetEmailBody(tpaId);
                if (!String.IsNullOrEmpty(emailContent))
                {
                    string auditReportDateStr = auditReportDate.ToString(CoreConstants.DATE_FORMAT_MONTH_FIRST_WITH_HYPHEN);

                    subject = subject.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId);
                    subject = subject.Replace(CoreConstants.PLACEHOLDER_AUDIT_REPORT_DATE, auditReportDateStr);

                    StringBuilder subjectStr = new StringBuilder();

                    IEmail email = new Email();

                    if (numbersMatch)
                    {
                        subjectStr.Append(STR_PRODUCT).Append(": ").Append(subject);

                        if (!String.IsNullOrEmpty(subjectPrefix))
                        {
                            subjectStr.Insert(0, subjectPrefix + ": ");
                        }

                        subjectStr.Append(": ").Append(STR_NUMBERS_MATCH);
                    }
                    else
                    {
                        subjectStr.Append(STR_PRODUCT).Append(": ").Append(STR_ERROR).Append(" - ").Append(subject);

                        if (!String.IsNullOrEmpty(subjectPrefix))
                        {
                            subjectStr.Insert(0, subjectPrefix + ": ");
                        }

                        subjectStr.Append(": ").Append(STR_NUMBERS_DO_NOT_MATCH);
                    }

                    email.subject(subjectStr.ToString());
                    email.bodyHtml = true;
                    email.body(emailContent);

                    log.Info("Email Subject: " + subjectStr.ToString());
                    log.Info("Email Body: " + emailContent.ToString());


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


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                emailSendStatus = -1;
            }

            return emailSendStatus;
        }


        public override void InitFromConfig()
        {

            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;



            #region get Crossover Date
            string auditReportDateStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_FOR_DATE, false);
            if (!String.IsNullOrEmpty(auditReportDateStr))
            {
                auditReportDate = Convert.ToDateTime(auditReportDateStr);
            }

            #endregion get Crossover Date


            toAddresses = ParamReader.GetStateParamValues(tpaId, null, state, CoreConstants.CONFIG_PARAM_TO_ADDR);
            ccAddress = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_CC_ADDR, false);
            bccAddress = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_BCC_ADDR, false);
            string dateColumnNameParam = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_DATE_COLUMN, false);
            if (!String.IsNullOrEmpty(dateColumnNameParam))
            {
                dateColumnName = dateColumnNameParam;
            }


            subject = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_SUBJECT);
            subjectPrefix = Helper.GetEmailSubjectPrefix();

            string showSubstantiationPercentStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), PayFlex_Constants.CONFIG_PARAM_SHOW_SUBSTANTIATION_PERCENT, false);
            if (!String.IsNullOrEmpty(showSubstantiationPercentStr))
            {
                showSubstantiationPercent = Convert.ToBoolean(showSubstantiationPercentStr);
            }


        }
        protected virtual DataTable GetCountOfDebitCardTransactionsAtFeedLevel(IDataHandler dh, string tpaId , DateTime auditReportDate)
        {
            DataTable dtAllTransactionsCount = dh.GetDataTable(PayFlex_SQLSource.GetCountOfTransactionsAtFeedLevel(tpaId , auditReportDate, dateColumnName));
            return dtAllTransactionsCount;
        }


        protected virtual DataTable GetCountOfTransactionsTillDate(IDataHandler dh, string tpaId)
        {
            DataTable dtTransactions = dh.GetDataTable(PayFlex_SQLSource.GetCountOfAllTransactions(tpaId));
            return dtTransactions;
        }

        protected virtual DataTable GetCountOfFilteredTransactions(IDataHandler dh, string tpaId)
        {
            DataTable dtTransactions = dh.GetDataTable(PayFlex_SQLSource.GetCountOfFilteredTransactions(tpaId));
            return dtTransactions;
        }

        protected virtual DataTable GetCountOfTransactionsWithNoMatch(IDataHandler dh, string tpaId)
        {
            DataTable dtTransactions = dh.GetDataTable(PayFlex_SQLSource.GetCountOfTransactionsWithNoClaimsMatch(tpaId));
            return dtTransactions;
        }

        protected virtual DataTable GetCountOfTransactionsNotConfiguredForSubstantiation(IDataHandler dh, string tpaId)
        {
            DataTable dtTransactions = dh.GetDataTable(PayFlex_SQLSource.GetCountOfTransactionsNotConfiguredForSubstantiation(tpaId));
            return dtTransactions;
        }


        protected virtual DataTable GetTransactionsNotSubstantiated(IDataHandler dh, string tpaId)
        {
            DataTable dtTransactions = dh.GetDataTable(PayFlex_SQLSource.GetCountOfTransactionsNotSubstantiated(tpaId));
            return dtTransactions;
        }

        protected virtual DataTable GetCountOfTransactionsSubstantiatedToday(IDataHandler dh, string tpaId, DateTime auditReportDate)
        {
            DataTable dtTransactions = dh.GetDataTable(PayFlex_SQLSource.GetCountOfTransactionsSubstantiatedToday(tpaId, auditReportDate, dateColumnName= CoreConstants.DBCOLUMN_LAST_UPDATED_DATE));
            return dtTransactions;
        }

        protected virtual DataTable GetCountOfTransactionsSubstantiatedTillDate(IDataHandler dh, string tpaId)
        {
            DataTable dtTransactions = dh.GetDataTable(PayFlex_SQLSource.GetCountOfTransactionsSubstantiatedTillDate(tpaId));
            return dtTransactions;
        }


        protected virtual DataTable GetCXCGeneratedSubstantiatedFilesToday(IDataHandler dh, string tpaId, DateTime auditReportDate)
        {
            DataTable dtCXCGeneratedSubstantiatedFiles = dh.GetDataTable(PayFlex_SQLSource.GenSelectSqlForCXCGeneratedSubstantiatedFiles(tpaId, auditReportDate));
            return dtCXCGeneratedSubstantiatedFiles;
        }


        private String GetEmailBody(string tpaId)
        {

            DataTable dtTransactionsAtFeedLevelCount = null;
            DataTable dtAllTransactionsTillDateCount = null;
            DataTable dtFilteredTransactionsCount = null;
            DataTable dtTransactionsWithNoMatchCount = null;
            DataTable dtTransactionsNotConfiguredForSubstantiationCount = null;
            DataTable dtTransactionsNotSubstantiatedCount = null;
            DataTable dtTransactionsSubstantiatedTodayCount = null;
            DataTable dtTransactionsSubstantiatedTillDateCount = null;
            DataTable dtCXCGeneratedSubstantiatedFiles = null;

            #region get count of all Transactions at Feed Level
            dtTransactionsAtFeedLevelCount = GetCountOfDebitCardTransactionsAtFeedLevel(dh, tpaId, auditReportDate);
            #endregion get count of all Transactions at Feed Level


            #region get count and Amount for all  Transactions Till Date
            dtAllTransactionsTillDateCount = GetCountOfTransactionsTillDate(dh, tpaId);
            #endregion get count and Amount for all  Transactions Till Date

            #region get count and Amount for Filtered Transactions
            dtFilteredTransactionsCount = GetCountOfFilteredTransactions(dh, tpaId);
            #endregion get count and Amount for Filtered Transactions

            #region get count and Amount for Transactions for which there are no Claims to be matched against
            dtTransactionsWithNoMatchCount = GetCountOfTransactionsWithNoMatch(dh, tpaId);
            #endregion get count and Amount for Transactions for which there are no Claims to be matched against

            #region get count and Amount for Transactions Not configured to be considered for substantiation
            dtTransactionsNotConfiguredForSubstantiationCount = GetCountOfTransactionsNotConfiguredForSubstantiation(dh, tpaId);
            #endregion get count and Amount for Transactions Not configured to be considered for substantiation

            #region get count and Amount for Transactions that have not been Substantiated
            dtTransactionsNotSubstantiatedCount = GetTransactionsNotSubstantiated(dh, tpaId);
            #endregion get count and Amount for Transactions that have not be Substantiated

            #region get count and Amount for Transactions that were Substantiated today
            dtTransactionsSubstantiatedTodayCount = GetCountOfTransactionsSubstantiatedToday(dh, tpaId, auditReportDate);
            #endregion get count and Amount for Transactions that were Substantiated today

            #region get count and Amount for Transactions Substantiated till date
            dtTransactionsSubstantiatedTillDateCount = GetCountOfTransactionsSubstantiatedTillDate(dh, tpaId);
            #endregion get count and Amount for Transactions Substantiated till date


            #region get cxc generated substantiated files that were generated today
            dtCXCGeneratedSubstantiatedFiles = GetCXCGeneratedSubstantiatedFilesToday(dh, tpaId, auditReportDate);
            #endregion get count and Amount for Transactions Substantiated till date


            #region generate email content
            string emailContent = GenerateEmailContent(dtTransactionsAtFeedLevelCount, dtAllTransactionsTillDateCount, dtFilteredTransactionsCount, dtTransactionsWithNoMatchCount, dtTransactionsNotConfiguredForSubstantiationCount, dtTransactionsNotSubstantiatedCount, dtTransactionsSubstantiatedTodayCount, dtTransactionsSubstantiatedTillDateCount, dtCXCGeneratedSubstantiatedFiles);
            return emailContent;
            #endregion generate email content
        }


        protected static string GenerateHtmlRow(string column1,  string column2,  string column3,bool isRowBold=false, bool addHtmlColumnOnlyIfValueIsNotEmpty=false)
        {
            StringBuilder htmlRow = new StringBuilder("<tr>");

            #region 1st column
            if (String.IsNullOrEmpty(column1))
            {
                if (!addHtmlColumnOnlyIfValueIsNotEmpty)
                {
                    htmlRow.Append("<td/>");
                }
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


            #region 2nd column
            if (String.IsNullOrEmpty(column2))
            {
                if (!addHtmlColumnOnlyIfValueIsNotEmpty)
                {
                    htmlRow.Append("<td/>");
                }
            }
            else
            {
                htmlRow.Append("<td>");
                if (isRowBold)
                {
                    htmlRow.Append("<b>");
                }
                htmlRow.Append(column2);
                if (isRowBold)
                {
                    htmlRow.Append("</b>");
                }
                htmlRow.Append("</td>");
            }
            #endregion 2nd column


            #region 3rd column
            if (String.IsNullOrEmpty(column3))
            {
                if (!addHtmlColumnOnlyIfValueIsNotEmpty)
                {
                    htmlRow.Append("<td/>");
                }
            }
            else
            {
                htmlRow.Append("<td align='right'>");
                if (isRowBold)
                {
                    htmlRow.Append("<b>");
                }
                htmlRow.Append(column3);
                if (isRowBold)
                {
                    htmlRow.Append("</b>");
                }
                htmlRow.Append("</td>");
            }
            #endregion 3rd column

            htmlRow.Append("</tr>");
            return htmlRow.ToString();
        }


        private string GenerateEmailContent(DataTable dtTransactionsCountAtFeedLevel, DataTable dtAllTransactionsTillDateCount, DataTable dtFilteredTransactionsCount, DataTable dtTransactionsWithNoMatchCount, DataTable dtTransactionsNotConfiguredForSubstantiation, DataTable dtTransactionsNotSubstantiatedCount, DataTable dtTransactionsSubstantiatedTodayCount, DataTable dtTransactionsSubstantiatedTillDateCount, DataTable dtCXCGeneratedSubstantiatedFiles)
        {


            int countForTransactionsTillDate = 0;
            int countForFilteredTransactions = 0;
            int countForTransactionsSubstantiatedByTpa = 0;
            int countForTransactionsWithNoMatch = 0;
            int countForTransactionsNotConfiguredForSubstantiation = 0;
            int countForTransactionsNotSubstantiated = 0;
            int countForTransactionsSubstantiatedToday = 0;
            int countForTransactionsSubstantiatedTillDate = 0;
            decimal substantiationCountPercentage = 0;
            decimal substantiationAmountPercentage = 0;
            decimal totalAmountForTransactionsTillDate = 0;
            decimal totalAmountForFilteredTransactions = 0;
            decimal totalAmountForTransactionsWithNoMatch = 0;
            decimal totalAmountForTransactionsNotConfiguredForSubstantiation = 0;
            decimal totalAmountForTransactionsNotSubstantiated = 0;
            decimal totalAmountForTransactionsSubstantiatedTillDate = 0;
            int totalTransactionCount = 0;

            StringBuilder emailContent = new StringBuilder("<html><body>");

            emailContent.Append("<br/>");
            emailContent.Append("<br/>");


            if (dtTransactionsCountAtFeedLevel != null && dtTransactionsCountAtFeedLevel.Rows.Count > 0)
            {
                emailContent.Append(new StringBuilder("<br/><b>").Append(STR_FEEDS_PROCESSED).Append("</b>"));
                emailContent.Append("<table  border = '1' >");
                emailContent.Append(GenerateHtmlRow( STR_FILE_NAME,STR_CHANNEL ,STR_NUMBER_OF_TRANSACTIONS ,true,true));
                int transactionsCount = 0;


                string fileName = null;
                string channel = null;
                foreach (DataRow drTransactionsCountAtFeedLevel in dtTransactionsCountAtFeedLevel.Rows)
                {
                    transactionsCount = drTransactionsCountAtFeedLevel.Field<int>(CoreConstants.DBCOLUMN_COUNT);
                    if (transactionsCount > 0)
                    {
                        fileName = drTransactionsCountAtFeedLevel.Field<string>(CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
                        channel = drTransactionsCountAtFeedLevel.Field<string>(CoreConstants.DBCOLUMN_CHANNEL);
                        totalTransactionCount += transactionsCount;

                        emailContent.Append(GenerateHtmlRow(fileName, channel, transactionsCount.ToString() ));
                    }
                }

                emailContent.Append(GenerateHtmlRow(null, STR_TOTAL, totalTransactionCount.ToString(), true));
                emailContent.Append("</table>");
            }

            # region Transactions Substantiated Today
            if (dtTransactionsSubstantiatedTodayCount != null && dtTransactionsSubstantiatedTodayCount.Rows.Count == 1)
            {
                countForTransactionsSubstantiatedToday = dtTransactionsSubstantiatedTodayCount.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
            }

            emailContent.Append(new StringBuilder("<br/><b>").Append(STR_NO_OF_TRANSACTIONS_SUBSTANTIATED_TODAY).Append(" : </b>"));
            emailContent.Append(new StringBuilder("<b>").Append(countForTransactionsSubstantiatedToday.ToString()).Append(" </b>"));
            # endregion

            #region Transactions Details
            emailContent.Append(new StringBuilder("<br/><br/><b>").Append(STR_TRANSACTIONS_SUMMARY).Append("</b>"));

            if (dtAllTransactionsTillDateCount != null && dtAllTransactionsTillDateCount.Rows.Count == 1)
            {

                countForTransactionsTillDate = dtAllTransactionsTillDateCount.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
                totalAmountForTransactionsTillDate = dtAllTransactionsTillDateCount.Rows[0].Field<decimal>(STR_TOTAL_AMOUNT);
            }

            if (dtFilteredTransactionsCount != null && dtFilteredTransactionsCount.Rows.Count == 1)
            {

                countForFilteredTransactions = dtFilteredTransactionsCount.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
                totalAmountForFilteredTransactions = dtFilteredTransactionsCount.Rows[0].Field<decimal>(STR_TOTAL_AMOUNT);
            }


            if (dtTransactionsWithNoMatchCount != null && dtTransactionsWithNoMatchCount.Rows.Count == 1)
            {

                countForTransactionsWithNoMatch = dtTransactionsWithNoMatchCount.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
                totalAmountForTransactionsWithNoMatch = dtTransactionsWithNoMatchCount.Rows[0].Field<decimal>(STR_TOTAL_AMOUNT);
            }

            if (dtTransactionsNotConfiguredForSubstantiation != null && dtTransactionsNotConfiguredForSubstantiation.Rows.Count == 1)
            {

                countForTransactionsNotConfiguredForSubstantiation = dtTransactionsNotConfiguredForSubstantiation.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
                totalAmountForTransactionsNotConfiguredForSubstantiation = dtTransactionsNotConfiguredForSubstantiation.Rows[0].Field<decimal>(STR_TOTAL_AMOUNT);
            }


            if (dtTransactionsNotSubstantiatedCount != null && dtTransactionsNotSubstantiatedCount.Rows.Count == 1)
            {

                countForTransactionsNotSubstantiated = dtTransactionsNotSubstantiatedCount.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
                totalAmountForTransactionsNotSubstantiated = dtTransactionsNotSubstantiatedCount.Rows[0].Field<decimal>(STR_TOTAL_AMOUNT);
            }


            if (dtTransactionsSubstantiatedTillDateCount != null && dtTransactionsSubstantiatedTillDateCount.Rows.Count == 1)
            {

                countForTransactionsSubstantiatedTillDate = dtTransactionsSubstantiatedTillDateCount.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
                totalAmountForTransactionsSubstantiatedTillDate = dtTransactionsSubstantiatedTillDateCount.Rows[0].Field<decimal>(STR_TOTAL_AMOUNT);
            }

            #region Calculate Substantiation  %
            if (showSubstantiationPercent)  // calculate only if SHOW SUBSTANTIATION PERCENTAGE config param is set to true
            {
                if (countForTransactionsSubstantiatedTillDate > 0)
                {
                    substantiationCountPercentage = 100 * Math.Round(Decimal.Divide(countForTransactionsSubstantiatedTillDate ,  countForTransactionsSubstantiatedTillDate + countForTransactionsNotSubstantiated ),4);
                }

                if (countForTransactionsSubstantiatedTillDate > 0)
                {
                    substantiationAmountPercentage = 100 * Math.Round(Decimal.Divide(totalAmountForTransactionsSubstantiatedTillDate, totalAmountForTransactionsSubstantiatedTillDate + totalAmountForTransactionsNotSubstantiated), 4);
                }
            }
            #endregion


            #region Check if numbers Match
            if ( countForFilteredTransactions + countForTransactionsSubstantiatedByTpa +
                 countForTransactionsWithNoMatch + countForTransactionsNotConfiguredForSubstantiation +
                 countForTransactionsNotSubstantiated + countForTransactionsSubstantiatedTillDate
                 == countForTransactionsTillDate )
            {
                numbersMatch=true;
            }
            #endregion

            emailContent.Append("<table  border = '1' >");
            emailContent.Append(GenerateHtmlRow( STR_CATEGORY,STR_NUMBER_OF_TRANSACTIONS ,STR_TOTAL_AMOUNT ,true));

            if (showSubstantiationPercent)  // Show only if SHOW SUBSTANTIATION PERCENTAGE config param is set to true
            {
                emailContent.Append(GenerateHtmlRow(STR_SUBSTANTIATION_PERCENTAGE, substantiationCountPercentage.ToString("#.##"), substantiationAmountPercentage.ToString("#.##")));
            }

            emailContent.Append(GenerateHtmlRow(STR_TRANSACTIONS_SUBSTANTIATED_TILL_DATE, countForTransactionsSubstantiatedTillDate.ToString(), String.Format("{0:C}", totalAmountForTransactionsSubstantiatedTillDate)));

            emailContent.Append(GenerateHtmlRow(STR_TRANSACTIONS_NOT_SUBSTANTIATED, countForTransactionsNotSubstantiated.ToString(), String.Format("{0:C}", totalAmountForTransactionsNotSubstantiated)));

            emailContent.Append(GenerateHtmlRow(STR_TRANSACTIONS_NO_CLAIM_MATCH, countForTransactionsWithNoMatch.ToString(), String.Format("{0:C}", totalAmountForTransactionsWithNoMatch)));

            emailContent.Append(GenerateHtmlRow(STR_FILTERED_TRANSACTIONS, countForFilteredTransactions.ToString(), String.Format("{0:C}", totalAmountForFilteredTransactions)));

            if (countForTransactionsNotConfiguredForSubstantiation > 0)
            {
                emailContent.Append(GenerateHtmlRow(STR_TRANSACTIONS_NOT_CONFIGURED_FOR_SUBSTANTIATION, countForTransactionsNotConfiguredForSubstantiation.ToString(), String.Format("{0:C}", totalAmountForTransactionsNotConfiguredForSubstantiation)));
            }
            
            emailContent.Append(GenerateHtmlRow(STR_TOTAL_TRANSACTIONS, countForTransactionsTillDate.ToString(), String.Format("{0:C}", totalAmountForTransactionsTillDate), true));
            emailContent.Append("</table>");




            #endregion Transactions Details


            #region CXC Generated Substantiated File


            if (dtCXCGeneratedSubstantiatedFiles != null && dtCXCGeneratedSubstantiatedFiles.Rows.Count > 0)
            {
                emailContent.Append(
                    new StringBuilder("<br/><br/><b>").Append(STR_CXC_GENERATED_SUBSTANTIATED_FILE).Append("</b>"));
                emailContent.Append("<table  border = '1' >");
                emailContent.Append(GenerateHtmlRow(STR_FILE_NAME, null, null, true, true));

                foreach (DataRow drCXCGeneratedSubstantiatedFiles in dtCXCGeneratedSubstantiatedFiles.Rows)
                {
                    string fileName = drCXCGeneratedSubstantiatedFiles.Field<string>(CoreConstants.DBCOLUMN_FILE_NAME);
                    emailContent.Append(GenerateHtmlRow(fileName, null, null,false,true));
                }

                emailContent.Append("</table>");
            }
            else
            {
                emailContent.Append(new StringBuilder("<br/><b>").Append(STR_NO_CXC_GENERATED_SUBSTANTIATED_FILE).Append(" </b>"));
            }



            #endregion CXC Generated Substantiated File




            emailContent.Append("</body></html>");


            return emailContent.ToString();

        }


    }

}
