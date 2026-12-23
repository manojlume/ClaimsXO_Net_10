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
    public class AuditClaimState :  LifeCycleStateExecutor
    {
        

        protected static readonly ILog log = LogManager.GetLogger(typeof(AuditClaimState));

        public static readonly string STR_CLAIMS_TO_BE_REVIEWED = "Claims To Be Reviewed";
        public static readonly string STR_NO_CLAIMS_FEEDS_AVAILABLE = "No Claim Feeds were available for processing";
        public static readonly string STR_NO_CLAIMS_TO_BE_REVIEWED = "There are no Claims to be reviewed";
        public static readonly string STR_FILE_NAME = "File Name";
        public static readonly string STR_TOTAL_AMOUNT = "Amount";
        public static readonly string STR_FEEDS_PROCESSED = "Feeds Processed";
        public static readonly string STR_SENDER = "Sender";
        public static readonly string STR_CHANNEL = "Channel";
        public static readonly string STR_NO_OF_CLAIMS = "No. of Claims";
        public static readonly string STR_FLAG = "Flag";
        public static readonly string STR_TOTAL = "Total";
        public static readonly string STR_PRODUCT = "ST";
        protected string state = null;
        protected string tpaId = null;
        private DateTime auditReportDate = DateTime.Today;


        private ISet<string> toAddresses = null;
        private string ccAddress = null;
        private string bccAddress = null;
        protected string dateColumnName = CoreConstants.DBCOLUMN_CROSSOVER_DATE;

        private string subject = null;
        private string subjectPrefix;
       
        protected override int Run()
        {
            IDataHandler dh = DataHandler.Instance;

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

                string emailContent = GetEmailBody(dh, tpaId);
                if (!String.IsNullOrEmpty(emailContent))
                {
                    
                    string auditReportDateStr = auditReportDate.ToString(CoreConstants.DATE_FORMAT_MONTH_FIRST_WITH_HYPHEN);

                    subject = subject.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId);
                    subject = subject.Replace(CoreConstants.PLACEHOLDER_AUDIT_REPORT_DATE, auditReportDateStr);

                    StringBuilder subjectStr = new StringBuilder();

                    IEmail email = new Email();
                    
                    if (!String.IsNullOrEmpty(subjectPrefix))
                    {
                        subjectStr = new StringBuilder(subjectPrefix).Append(": ").Append(STR_PRODUCT).Append(": ").Append(subject);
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

        }
        
          
         protected virtual DataTable GetCountOfClaimsCrossedOverToday(IDataHandler dh, string tpaId , DateTime auditReportDate)
        {
            DataTable dtAllCrossedOverClaimsCount = dh.GetDataTable(PayFlex_SQLSource.GetCrossedOverConsolidatedClaimsCount(tpaId, auditReportDate));
            return dtAllCrossedOverClaimsCount;
        }

         protected virtual DataTable GetCountOfClaimsToBeReviewed(IDataHandler dh, string tpaId, DateTime auditReportDate)
         {
             DataTable dtAllClaimsToBeReviewedCount = dh.GetDataTable(PayFlex_SQLSource.GetClaimsToBeReviewedCount(tpaId, auditReportDate, dateColumnName));
             return dtAllClaimsToBeReviewedCount;
         }
         

        private String GetEmailBody(IDataHandler dh, string tpaId)
        {
              
            DataTable dtAllCrossedOverClaimsCount = null;
            DataTable dtAllClaimsToBeReviewedCount = null;

            #region get count of all CrossedOver consolidatedclaims
            if (!state.Equals(PayFlex_Constants.CONFIG_STATE_CXC_CLAIM_AUDIT_REPROCESS))
            {
                dtAllCrossedOverClaimsCount = GetCountOfClaimsCrossedOverToday(dh, tpaId, auditReportDate);
            }
            #endregion get count of all CrossedOver consolidatedclaims

            #region get count of all claims to be Reviewed  
            dtAllClaimsToBeReviewedCount = GetCountOfClaimsToBeReviewed(dh, tpaId, auditReportDate);
            #endregion get count of all claims to be Reviewed

              
            #region generate email content
            string emailContent = GenerateEmailContent(dtAllCrossedOverClaimsCount, dtAllClaimsToBeReviewedCount);
            return emailContent;
            #endregion generate email content
        }


        protected static string GenerateHtmlRow(string column1, string column2, string column3, string column4, bool isRowBold = false, bool addHtmlColumnOnlyIfValueIsNotEmpty = false)
        {
            StringBuilder htmlRow = new StringBuilder("<tr>");
            htmlRow.Append(GenerateHtmlTableColumn(column1, isRowBold, addHtmlColumnOnlyIfValueIsNotEmpty));
            htmlRow.Append(GenerateHtmlTableColumn(column2, isRowBold, addHtmlColumnOnlyIfValueIsNotEmpty));
            htmlRow.Append(GenerateHtmlTableColumn(column3, isRowBold, addHtmlColumnOnlyIfValueIsNotEmpty, true));
            htmlRow.Append(GenerateHtmlTableColumn(column4, isRowBold, addHtmlColumnOnlyIfValueIsNotEmpty, true));
            htmlRow.Append("</tr>");
            return htmlRow.ToString();
        }



        private static string GenerateHtmlTableColumn(string columnValue, bool isBold, bool addHtmlColumnOnlyIfValueIsNotEmpty, bool? alignRight=null)
        {
            StringBuilder htmlTableColumn = new StringBuilder();
             
            if (String.IsNullOrEmpty(columnValue))
            {
                if (!addHtmlColumnOnlyIfValueIsNotEmpty)
                {
                    htmlTableColumn.Append("<td/>");
                }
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




        private string GenerateEmailContent(DataTable dtAllCrossedOverClaimsCount, DataTable dtAllClaimsToBeReviewedCount)
        {
            
            StringBuilder emailContent = new StringBuilder("<html><body>");

            if (!state.Equals(PayFlex_Constants.CONFIG_STATE_CXC_CLAIM_AUDIT_REPROCESS))
            { 
                #region Feeds Processed Details
                emailContent.Append(GenerateEmailContentForFeedsProcessedSection(dtAllCrossedOverClaimsCount));
                 #endregion
            }
             
            #region Claims to be reviewed
            emailContent.Append(GenerateEmailContentForClaimsToBeViewedSection(dtAllClaimsToBeReviewedCount));
            #endregion Claims to be reviewed

            emailContent.Append("<br/>");
            emailContent.Append("<br/>");

            emailContent.Append("</body></html>");
             
            return emailContent.ToString();

        }



        private string GenerateEmailContentForFeedsProcessedSection(DataTable dtAllCrossedOverClaimsCount)
        {
            StringBuilder emailContent = new StringBuilder();
            emailContent.Append(new StringBuilder("<br/><b>").Append(STR_FEEDS_PROCESSED).Append("</b>"));
            if (dtAllCrossedOverClaimsCount != null && dtAllCrossedOverClaimsCount.Rows.Count > 0)
            {

                emailContent.Append("<table  border = '1' >");
                emailContent.Append(GenerateHtmlRow(STR_SENDER, STR_FILE_NAME, STR_CHANNEL, STR_NO_OF_CLAIMS, true));

                int numberOfClaims = 0;
                int totalNumberOfClaims = 0;
                string sender = null;
                string fileName = null;
                string serviceType = null;
                foreach (DataRow drAllCrossedOverClaimsCount in dtAllCrossedOverClaimsCount.Rows)
                {

                    numberOfClaims = drAllCrossedOverClaimsCount.Field<int>(CoreConstants.DBCOLUMN_COUNT);
                    if (numberOfClaims > 0)
                    {
                        totalNumberOfClaims = totalNumberOfClaims + numberOfClaims;
                        sender = drAllCrossedOverClaimsCount.Field<string>(CoreConstants.DBCOLUMN_CARRIER_ID);
                        fileName = drAllCrossedOverClaimsCount.Field<string>(CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
                        serviceType = drAllCrossedOverClaimsCount.Field<string>(CoreConstants.DBCOLUMN_SERVICE_TYPE);
                        emailContent.Append(GenerateHtmlRow(sender, fileName, serviceType, numberOfClaims.ToString()));
                    }
                }
                emailContent.Append(GenerateHtmlRow(null, null, STR_TOTAL, totalNumberOfClaims.ToString(), true));
                emailContent.Append("</table>");
            }
            else
            {

                emailContent.Append(new StringBuilder("<br/>").Append(STR_NO_CLAIMS_FEEDS_AVAILABLE).Append("<br/>"));
            }

            return emailContent.ToString();
        }


        private string GenerateEmailContentForClaimsToBeViewedSection(DataTable dtAllClaimsToBeReviewedCount)
        {
            StringBuilder emailContent = new StringBuilder();
            emailContent.Append(new StringBuilder("<br/><b>").Append(STR_CLAIMS_TO_BE_REVIEWED).Append("</b>"));
            if (dtAllClaimsToBeReviewedCount != null && dtAllClaimsToBeReviewedCount.Rows.Count > 0)
            {

                emailContent.Append("<table  border = '1' >");
                emailContent.Append(GenerateHtmlRow(STR_FLAG, STR_NO_OF_CLAIMS, string.Empty, string.Empty, true, true));
                string flaggedclaimStatus = null;
                int flaggedclaimCount = 0;
                foreach (DataRow drAllClaimsToBeReviewedCount in dtAllClaimsToBeReviewedCount.Rows)
                {

                    flaggedclaimCount = drAllClaimsToBeReviewedCount.Field<int>(CoreConstants.DBCOLUMN_COUNT);
                    flaggedclaimStatus = drAllClaimsToBeReviewedCount.Field<string>(CoreConstants.DBCOLUMN_STATUS);
                    emailContent.Append(GenerateHtmlRow(flaggedclaimStatus, flaggedclaimCount.ToString(), string.Empty, string.Empty, addHtmlColumnOnlyIfValueIsNotEmpty: true));

                }

                emailContent.Append("</table>");
            }
            else
            {

                emailContent.Append(new StringBuilder("<br/>").Append(STR_NO_CLAIMS_TO_BE_REVIEWED));

            }
            return emailContent.ToString();
        }
    }

}
            