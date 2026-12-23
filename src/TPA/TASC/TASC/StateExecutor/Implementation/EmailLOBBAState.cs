using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class EmailLOBBAState : LifeCycleStateExecutor
    {
        IDataHandler dh = DataHandler.Instance;

        private static readonly ILog log = LogManager.GetLogger(typeof(EmailLOBBAState));

        private string crossOverDateStr = null;
        private  Int32 totalClaims = 0;

        protected override int Run()
        {
            int emailSendStatus = 0;

            StringBuilder emailContent = new StringBuilder();

            string tpaId = this.LifeCycle.TPAId;
            string carrierId = this.LifeCycle.CarrierId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            log.Info(msg.ToString());


            

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new ApplicationException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                emailContent.Append(GetEmailContent(tpaId, carrierId, "ABMED – Medical claims", "H"));
                emailContent.Append(GetEmailContent(tpaId, carrierId, "ABPHA – Pharmacy claims", "P"));
                emailContent.Append(GetEmailContent(tpaId, carrierId, "DENTAL – Dental claims", "D"));
                emailContent.Append(GetEmailContent(tpaId, carrierId, "ABDEN – Denied Medical claims", "H", true));
                emailContent.Append("Total Claim Count = " + totalClaims);

               
                ISet<string> toAddresses = ParamReader.GetStateParamValues(tpaId, carrierId, "EMAILLOBBA", "TO_ADDR");
                string ccAddress = ParamReader.GetStateParamValue(tpaId, carrierId, "EMAILLOBBA", "CC_ADDR", false);
                string bccAddress = ParamReader.GetStateParamValue(tpaId, carrierId, "EMAILLOBBA", "BCC_ADDR", false);

                IEmail email = new Email();

                string subject = ParamReader.GetStateParamValue(tpaId, carrierId, "EMAILLOBBA", "SUBJECT");
                string subjectPrefix = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_SETTING, CoreConstants.PARAM_NAME_ENV_NAME,false);


                if (!String.IsNullOrEmpty(subjectPrefix))
                {
                    subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject).ToString();
                }


                subject = new StringBuilder(subject).Append(crossOverDateStr).ToString();

                email.subject(subject);
                email.body(emailContent.ToString());

                log.Info("Email Subject: " + subject);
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

     
        private String GetEmailContent(string tpaId, string carrierId, string claimTypeDetail, string serviceType, bool isDenied=false)
        {
            
            #region get Crossover Date
            crossOverDateStr = ParamReader.GetStateParamValue(tpaId, carrierId, "EMAILLOBBA", "FOR_DATE", false);

            if (String.IsNullOrEmpty(crossOverDateStr))
            {
                crossOverDateStr = DateTime.Now.Date.ToString("yyyy-MM-dd");
            }
            #endregion get Crossover Date


            IDictionary<String, Double> claimSummaryWithLOB = GetClaimSummaryWithLOB(serviceType, crossOverDateStr, isDenied);
            IDictionary<String, Double> claimSummaryWithOutLOB = GetClaimSummaryWithOutLOB(serviceType, crossOverDateStr, isDenied);

            Double claimWithLOBCount = 0;
            if (claimSummaryWithLOB.ContainsKey("ClaimCount"))
                claimWithLOBCount = claimSummaryWithLOB["ClaimCount"];

            Double claimSumWithLOB = 0;
            if (claimSummaryWithLOB.ContainsKey("ClaimSum"))
                claimSumWithLOB = claimSummaryWithLOB["ClaimSum"];
            
            Double claimWithOutLOBCount = 0;
            if (claimSummaryWithOutLOB.ContainsKey("ClaimCount"))
            {
                claimWithOutLOBCount = claimSummaryWithOutLOB["ClaimCount"];
                totalClaims = totalClaims + Int32.Parse(claimWithOutLOBCount.ToString());
            }

            Double claimSumWithOutLOB = 0;
            if (claimSummaryWithOutLOB.ContainsKey("ClaimSum"))
                claimSumWithOutLOB = claimSummaryWithOutLOB["ClaimSum"];

            return GenEmailContent(claimTypeDetail, claimWithLOBCount, claimSumWithLOB, claimWithOutLOBCount, claimSumWithOutLOB);
        }

        private String GenEmailContent(String claimTypeDetail, Double claimCountWithLOB, Double claimSummaryWithLOB,
            Double claimCountWithOutLOB, Double claimSummaryWithOutLOB)
        {
            StringBuilder emailContent = new StringBuilder();

            emailContent.Append(claimTypeDetail);
            emailContent.Append(" – contains ");
            emailContent.Append(claimCountWithOutLOB);
            emailContent.Append(" claims = ");
            emailContent.Append(claimSummaryWithOutLOB);
            emailContent.Append(" – of those ");
            emailContent.Append(claimCountWithOutLOB);
            emailContent.Append(", " + claimCountWithLOB);
            emailContent.Append(" have LOB=BA. Those ");
            emailContent.Append(claimCountWithLOB);
            emailContent.Append(" totaled = ");
            emailContent.Append(claimSummaryWithLOB);
            emailContent.Append("\n");
                       
            return emailContent.ToString();
        }

        private IDictionary<String, Double> GetClaimSummaryWithLOB(String serviceType, String crossOverDate, bool isDenied = false)
        {
            return GetClaimSummary( serviceType, crossOverDate, true, isDenied);
        }

        private IDictionary<String, Double> GetClaimSummaryWithOutLOB(String serviceType, String crossOverDate, bool isDenied = false)
        {
            return GetClaimSummary( serviceType, crossOverDate, false, isDenied);
        }

        private IDictionary<String, Double> GetClaimSummary(String serviceType, String crossOverDate, bool isLOBBA, bool isDenied = false)
        {
            String selectSQL = string.Empty;

            if (isLOBBA)
                selectSQL = TASC_SQLSource.GetSelectSqlWithLOB(this.LifeCycle.TPAId, serviceType, crossOverDate, isDenied);
            else
                selectSQL = TASC_SQLSource.GetSelectSqlWithOutLOB(this.LifeCycle.TPAId, serviceType, crossOverDate, isDenied);

            IDictionary<int, Hashtable> tableData = dh.GetData(selectSQL);

            IDictionary<String, Double> claimSummaryMap = new Dictionary<String, Double>();

            foreach (int thisRow in tableData.Keys)
            {
                Hashtable tableRowData = (Hashtable)tableData[thisRow];

                foreach (string columnName in tableRowData.Keys)
                {
                    claimSummaryMap.Add(columnName, Double.Parse(tableRowData[columnName].ToString()));
                }

            }

            return claimSummaryMap;
        }


    }

}
