using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    class AuditProviderPaymentState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(AuditProviderPaymentState));

        public static readonly string STR_SUMMARY = "Summary";
        public static readonly string STR_APPROVALS = "Approvals";
        public static readonly string STR_CLAIMS = "Claims";
        public static readonly string STR_PAYMENTS = "Payments";
        public static readonly string STR_FAXES = "Faxes";
        public static readonly string STR_FEEDS = "Feeds";
        public static readonly string STR_AMOUNTS = "Amounts";
        public static readonly string STR_TOTAL = "Total";


        protected string state = null;
        protected string tpaId = null;
        private DateTime auditReportForDate = DateTime.Today;

        private ISet<string> toAddresses = null;
        private string ccAddress = null;
        private string bccAddress = null;
      
        private string subject = null;
        private string subjectPrefix;

        protected override int Run()
        {

            IDataHandler dh = DataHandler.Instance;
            int emailSendStatus = 0;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                StringBuilder contextStr = new StringBuilder(tpaId);
                

                string emailContent = GetEmailBody(dh, tpaId);
                if (!String.IsNullOrEmpty(emailContent))
                {
                    StringBuilder subjectStr = new StringBuilder(subject);

                    IEmail email = new Email();
                    if (!String.IsNullOrEmpty(subjectPrefix))
                    {
                        subjectStr = new StringBuilder(subjectPrefix).Append(": ").Append(subject);
                    }

                    string auditReportForDateStr = String.Format(String.Format("{0:yyyy-MM-dd}", auditReportForDate));
                    subjectStr.Append(auditReportForDateStr).Append(" for ").Append(contextStr);

                 
                    subjectStr.Append(" Claims");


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
                else
                {
                    msg = new StringBuilder("No ").Append(contextStr).Append(" Approved Claims were processed today");
                    log.Info(msg);
                    Console.WriteLine(msg);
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
                auditReportForDate = Convert.ToDateTime(auditReportDateStr);
            }
            

            #endregion get Crossover Date

            toAddresses = ParamReader.GetStateParamValues(tpaId, null, state, CoreConstants.CONFIG_PARAM_TO_ADDR);
            ccAddress = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_CC_ADDR, false);
            bccAddress = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_BCC_ADDR, false);

            subject = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_SUBJECT);
            subjectPrefix = Helper.GetEmailSubjectPrefix();
        }




        private String GetEmailBody(IDataHandler dh, string tpaId)
        {
            #region init
          
            DataTable dtSummary=null;
            DataTable dtApproval=null;
            DataTable dtClaim=null;
            DataTable dtPayment=null;
            DataTable dtFax = null;
            DataTable dtApprovalFeed = null;
            DataTable dtApprovalAmount = null;
            #endregion init



            #region get summary
            dtSummary = dh.GetDataTable(SQLSource.GetProviderPaySummaryCount(tpaId, auditReportForDate));
            if (dtSummary == null || dtSummary.Rows.Count == 0)
            {
                return null;
            }
            #endregion get summary

            #region get approval count
            dtApproval = dh.GetDataTable(SQLSource.GetProviderPayApprovalCount(tpaId, auditReportForDate));
            #endregion get  approval count

            #region get claim count
            dtClaim = dh.GetDataTable(SQLSource.GetProviderPayClaimCount(tpaId, auditReportForDate));
            #endregion get  claim count

            #region get payment count
            dtPayment = dh.GetDataTable(SQLSource.GetProviderPayPaymentCount(tpaId, auditReportForDate));
            #endregion get  payment count

            #region get fax count
            dtFax = dh.GetDataTable(SQLSource.GetProviderPayFaxCount(tpaId, auditReportForDate));
            #endregion get  fax count

            #region get approval feed
            dtApprovalFeed = dh.GetDataTable(SQLSource.GetApprovalFeedsProcessed(tpaId, auditReportForDate));
            #endregion get approval feed

            #region get amount
            dtApprovalAmount = dh.GetDataTable(SQLSource.GetApprovalAmount(tpaId, auditReportForDate));
            #endregion get amount


            #region generate email content
            string emailContent = GenerateEmailContent(dtSummary, dtApproval, dtClaim, dtPayment, dtFax, dtApprovalFeed, dtApprovalAmount);
            return emailContent;


            #endregion generate email content
        }




        private string GenerateEmailContent(DataTable dtSummary, DataTable dtApproval, DataTable dtClaim, DataTable dtPayment, DataTable dtFax, DataTable dtApprovalFeed, DataTable dtApprovalAmount)
        {
           
            StringBuilder emailContent = new StringBuilder("<html><body>");


            emailContent.Append("<br/>");
            emailContent.Append("<br/>");

            emailContent.Append("<table  border = '1' >");

            #region summary
            emailContent.Append(GenerateHtmlRow(STR_SUMMARY, null, null, true));
            foreach (DataRow drSummary in dtSummary.Rows)
            {
                string appliesTo = Helper.GetStringValue(drSummary,CoreConstants.DBCOLUMN_APPLIES_TO);
                string type = Helper.GetStringValue(drSummary, CoreConstants.DBCOLUMN_TYPE);
                int count = Helper.GetIntValue(drSummary, CoreConstants.DBCOLUMN_COUNT);

                emailContent.Append(GenerateHtmlRow(appliesTo, type, count.ToString()) );
            }
            #endregion summary

            emailContent.Append("<tr height='15'/>");

            #region approval
            emailContent.Append(GenerateHtmlRow(STR_APPROVALS, null, null, true));
            int approvalCount = 0;
            foreach (DataRow drApproval in dtApproval.Rows)
            {
                string type = Helper.GetStringValue(drApproval, CoreConstants.DBCOLUMN_TYPE);
                string status = Helper.GetStringValue(drApproval, CoreConstants.DBCOLUMN_STATUS);
                int count = Helper.GetIntValue(drApproval, CoreConstants.DBCOLUMN_COUNT);
                approvalCount = approvalCount + count;
                emailContent.Append(GenerateHtmlRow(type, status, count.ToString()));
            }
            emailContent.Append(GenerateHtmlRow(null, STR_TOTAL, approvalCount.ToString(), true));
            #endregion approval

            emailContent.Append("<tr height='15'/>");

            #region claim
            emailContent.Append(GenerateHtmlRow(STR_CLAIMS, null, null, true));
            int claimCount = 0;
            foreach (DataRow drClaim in dtClaim.Rows)
            {
                string type = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_TYPE);
                string status = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_P2P_STATUS);
                int count = Helper.GetIntValue(drClaim, CoreConstants.DBCOLUMN_COUNT);
                claimCount = claimCount + count;

                emailContent.Append(GenerateHtmlRow(type, status, count.ToString()));
            }
            emailContent.Append(GenerateHtmlRow(null, STR_TOTAL, claimCount.ToString(), true));
            #endregion claim

            emailContent.Append("<tr height='15'/>");

            #region payment
            emailContent.Append(GenerateHtmlRow(STR_PAYMENTS, null, null, true));
            int paymentCount = 0;
            foreach (DataRow drPayment in dtPayment.Rows)
            {
                string type = Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_TYPE);
                string status = Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_STATUS);
                int count = Helper.GetIntValue(drPayment, CoreConstants.DBCOLUMN_COUNT);
                paymentCount = paymentCount + count;
                emailContent.Append(GenerateHtmlRow(type, status, count.ToString()));
            }
            emailContent.Append(GenerateHtmlRow(null, STR_TOTAL, paymentCount.ToString(), true));
            #endregion payment



            emailContent.Append("<tr height='15'/>");

            #region fax
            emailContent.Append(GenerateHtmlRow(STR_FAXES, null, null, true));
            int faxCount = 0;
            foreach (DataRow drFax in dtFax.Rows)
            {
                string type = Helper.GetStringValue(drFax, CoreConstants.DBCOLUMN_TYPE);
                string status = Helper.GetStringValue(drFax, CoreConstants.DBCOLUMN_STATUS);
                int count = Helper.GetIntValue(drFax, CoreConstants.DBCOLUMN_COUNT);
                faxCount = faxCount + count;
                emailContent.Append(GenerateHtmlRow(type, status, count.ToString()));
            }
            emailContent.Append(GenerateHtmlRow(null, STR_TOTAL, faxCount.ToString(), true));
            #endregion fax


            emailContent.Append("</table><br/>");

            if (dtApprovalFeed != null && dtApprovalFeed.Rows.Count > 0)
            {

                emailContent.Append(new StringBuilder("<br/><b>").Append(STR_FEEDS).Append("</b>"));
                emailContent.Append("<table  border = '1' >");

               
                foreach (DataRow drApprovalFeed in dtApprovalFeed.Rows)
                {

                    string fileName = Helper.GetStringValue(drApprovalFeed, CoreConstants.DBCOLUMN_NAME);
                    emailContent.Append(GenerateHtmlRow(fileName, null, null, false, true));
                }
                emailContent.Append("</table><br/>");
            }



            emailContent.Append("</table><br/>");

            if (dtApprovalAmount != null && dtApprovalAmount.Rows.Count > 0)
            {

                emailContent.Append(new StringBuilder("<br/><b>").Append(STR_AMOUNTS).Append("</b>"));
                emailContent.Append("<table  border = '1' >");


                foreach (DataRow drApprovalAmount in dtApprovalAmount.Rows)
                {

                    string metric = Helper.GetStringValue(drApprovalAmount, CoreConstants.DBCOLUMN_METRIC);
                    double amount = Helper.GetDoubleValue(drApprovalAmount, CoreConstants.DBCOLUMN_AMOUNT);
                    emailContent.Append(GenerateHtmlRow(metric, String.Format("{0:C}", amount), null, false, true));
                }
                emailContent.Append("</table><br/>");
            }


            return emailContent.ToString();

        }


        protected static string GenerateHtmlRow(string column1, string column2, string column3, bool isRowBold = false, bool addHtmlColumnOnlyIfValueIsNotEmpty = false)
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
                htmlRow.Append("</td>");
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

    }
}
