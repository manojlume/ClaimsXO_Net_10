using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;



namespace CXC.TSP.StateExecutor.Implementation
{
    public class AuditState : LifeCycleStateExecutor
    {
        IDataHandler dh = DataHandler.Instance;

        protected static ILog log = LogManager.GetLogger(typeof(AuditState));

        public static readonly string STR_CARRIER_FEEDS_PROCESSED = "Eligibility Feeds Processed";
        public static readonly string STR_CXC_GENERATED_FILES = "CXC Generated Files";
        public static readonly string STR_FILE_NAME = "File Name";
        public static readonly string STR_ROW_COUNT = "Rows";
          
        public static readonly string STR_TPA = "TPA";
        public static readonly string STR_CXC = "CXC";

        protected string state = null;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;
        private DateTime auditReportDate = DateTime.Today;


        private ISet<string> toAddresses = null;
        private string ccAddress = null;
        private string bccAddress = null;
        protected string dateColumnName = CoreConstants.DBCOLUMN_CROSSOVER_DATE;

        private string subject = null;
        private string subjectPrefix = null;
        private bool listCarrierFeeds = false;
        private bool sendEmailEvenIfNoFeedsAreProcessed = true;

 
        
       

        

        protected override int Run()
        {
            int emailSendStatus = 0;
            string state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                StringBuilder contextStr = new StringBuilder(tpaId);
                if (!String.IsNullOrEmpty(carrierId))
                {
                    contextStr.Append(" ").Append(carrierId);
                }

                if (!String.IsNullOrEmpty(serviceType))
                {
                    contextStr.Append(" ").Append(Helper.GetServiceTypeDesc(serviceType));
                }
               


                string emailContent = GetEmailBody(tpaId);
                if (!String.IsNullOrEmpty(emailContent))
                {
                    StringBuilder subjectStr = new StringBuilder(subject);

                    IEmail email = new Email();


                    if (!String.IsNullOrEmpty(subjectPrefix))
                    {
                        subjectStr = new StringBuilder(subjectPrefix).Append(": ").Append(subject);
                    }

                    string auditReportDateStr = String.Format(String.Format("{0:yyyy-MM-dd}", auditReportDate));
                    subjectStr.Append(auditReportDateStr).Append(" for ").Append(contextStr);

                    //subjectStr.Append(auditReportDateStr).Append(" for ").Append(tpaId);

                    //if (!String.IsNullOrEmpty(carrierId))
                    //{
                    //    subjectStr.Append(" ").Append(carrierId);
                    //}

                    //if (!String.IsNullOrEmpty(serviceType))
                    //{
                    //    subjectStr.Append(" ").Append(Helper.GetServiceTypeDesc(serviceType));
                    //}

             

                  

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
                    msg = new StringBuilder("No ").Append(contextStr).Append(" feeds were processed today");
                    log.Info(msg);
                    Console.WriteLine(msg);
                }

            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + ".\r\n" + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                emailSendStatus = -1;
            }

            return emailSendStatus;
        }


        public override void InitFromConfig()
        {

            /*
               <CXCAUDIT>
                  <SUBJECT/>
                  <FROM_ADDR/>
                  <TO_ADDR/>
                  <CC_ADDR/>
                  <BCC_ADDR/> 
                  <FOR_DATE/>
                  <LIST_CARRIER_FEEDS/> <!-- default: False --> 
                  <SEND_EMAIL_EVEN_IF_NO_FEEDS_ARE_PROCESSED/>  <!-- default: True --> 
                </CXCAUDIT>
              */


            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
            serviceType = this.LifeCycle.ServiceType;
            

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
            subjectPrefix = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_SETTING, CoreConstants.PARAM_NAME_ENV_NAME, false);


            string listCarrierFeedsStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_LIST_CARRIER_FEEDS, false);
            if (!String.IsNullOrEmpty(listCarrierFeedsStr))
            {
                listCarrierFeeds = Convert.ToBoolean(listCarrierFeedsStr);
            }

            string sendEmailEvenIfNoFeedsAreProcessedStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_SEND_EMAIL_EVEN_IF_NO_FEEDS_ARE_PROCESSED, false);
            if (!String.IsNullOrEmpty(sendEmailEvenIfNoFeedsAreProcessedStr))
            {
                sendEmailEvenIfNoFeedsAreProcessed = Convert.ToBoolean(sendEmailEvenIfNoFeedsAreProcessedStr);
            }
            
        }


       
        protected virtual DataTable GetCheckSumDetails(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtCheckSum = dh.GetDataTable(SQLSource.GetSelectSqlForCheckSumDetails(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtCheckSum;
        }



        protected virtual DataTable GetListOfEligibilityFeedsProcessed(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtFeeds = dh.GetDataTable(SQLSource.GetListOfEligibilityFeedsProcessed(tpaId, carrierId,  serviceType));
            return dtFeeds;
        }




        


        private String GetEmailBody(string tpaId)
        {
            

            #region get CheckSum details
            DataTable dtCheckSum = GetCheckSumDetails(dh, tpaId, carrierId, auditReportDate, serviceType);
            #endregion get CheckSum details


            #region get Feed names
            DataTable dtFeeds = null;
            if (listCarrierFeeds)
            {
               dtFeeds= GetListOfEligibilityFeedsProcessed(dh, tpaId, carrierId, auditReportDate, serviceType);
            }
            #endregion get Feed names


            #region generate email content
            string emailContent = GenerateEmailContent(dtCheckSum, dtFeeds);
           
            return emailContent;
            #endregion generate email content
        }
        

         

       
       
        protected static string GenerateHtmlRow(string column1,  string column2,  bool isRowBold=false, bool addHtmlColumnOnlyIfValueIsNotEmpty=false)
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


           
            htmlRow.Append("</tr>");
            return htmlRow.ToString();
        }





        private string GenerateEmailContent(DataTable dtCheckSum, DataTable dtFeeds = null)
        {

            bool hasData = false;
            StringBuilder emailContent = new StringBuilder("<html><body>");

            #region add Feeds
            if (listCarrierFeeds)
            {
                if (dtFeeds != null && dtFeeds.Rows.Count > 0)
                {
                    hasData = true;

                    emailContent.Append(new StringBuilder("<b>").Append(STR_CARRIER_FEEDS_PROCESSED).Append("</b>"));
                    emailContent.Append("<table  border = '1' >");

                    emailContent.Append(GenerateHtmlRow(STR_FILE_NAME, null, true, true));
                    foreach (DataRow drFeeds in dtFeeds.Rows)
                    {
                        string carrierId = Helper.GetStringValue(drFeeds, CoreConstants.DBCOLUMN_CARRIER_ID);
                        string fileName = Helper.GetStringValue(drFeeds, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
                        emailContent.Append(GenerateHtmlRow(carrierId,fileName,   false, true));
                    }
                    emailContent.Append("</table><br/>");
                }
            }
            #endregion add Feeds


            #region add CheckSum Details
    
            if (dtCheckSum != null && dtCheckSum.Rows.Count > 0)
            {

                emailContent.Append(new StringBuilder("<br/><b>").Append(STR_CXC_GENERATED_FILES).Append("</b>"));
                emailContent.Append("<table  border = '1' >");

                emailContent.Append(GenerateHtmlRow(STR_FILE_NAME, STR_ROW_COUNT, true));
                foreach (DataRow drCheckSum in dtCheckSum.Rows)
                {
                    string fileName = Helper.GetStringValue(drCheckSum, CoreConstants.DBCOLUMN_FILE_NAME);
                    int rowCount = Helper.GetIntValue(drCheckSum, CoreConstants.DBCOLUMN_ROW_COUNT);
                    
                    emailContent.Append(GenerateHtmlRow(fileName, rowCount.ToString(), false));
                }
                emailContent.Append("</table>");
            }
            #endregion add CheckSum Details
                        
            emailContent.Append("</body></html>");

            return hasData?emailContent.ToString():null;

        }

        
     

        protected virtual bool AppendToEmail(StringBuilder emailContent, DateTime auditReportDate, string dateColumnName)
        {
            return true;
        }


       
        
    }

}
