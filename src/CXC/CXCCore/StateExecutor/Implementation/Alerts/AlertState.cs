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


namespace CXCCore.StateExecutor.Implementation.Alerts
{
    public abstract class AlertState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(AlertState));
       
        private static readonly string HEADER_CARRIER = "Carrier";
        private static readonly string HEADER_CHANNEL = "Channel";
        private static readonly string HEADER_FEED = "Feed";
    
        protected string state = null;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;

        protected string ein = null;
        protected DateTime crossoverDate = DateTime.Today;

        protected bool alertIsEnabled = true;

        private string subjectPrefix = null;
        
        private string emailSubject = null;
        private string emailBody = null;
        private ISet<String> toAddresses = null;
        private string ccAddress = null;
        private string bccAddress = null;
        
    

        protected override int Run()
        {
            IDataHandler dh = DataHandler.Instance;

            int status = 0;
            tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());
            StringBuilder processedMsg = null;

            try
            {
                processedMsg = new StringBuilder("CarrierId: ").Append(carrierId);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());

                if (!alertIsEnabled)
                {
                    processedMsg = new StringBuilder("This Alert is disabled");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    return status;
                }


                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                #region get data

               
              

                DataTable dtAlertData = GetAlertData(dh);
                int rowCount = 0;
                if (dtAlertData != null && dtAlertData.Rows.Count > 0)
                {
                    rowCount = dtAlertData.Rows.Count;
                }

                processedMsg = new StringBuilder("No. of rows retrieved : ").Append(rowCount);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
                #endregion get data


                if (rowCount > 0)
                {
                    string emailContent = GetEmailBody(dtAlertData, emailBody);
                    emailSubject=ReplacePlaceHoldersInEmailSubject(emailSubject);
                    
                    StringBuilder subjectStr = new StringBuilder(emailSubject);
                    if (!String.IsNullOrEmpty(subjectPrefix))
                    {
                        subjectStr = new StringBuilder(subjectPrefix).Append(": ").Append(emailSubject);
                    }
                    
                    IEmail email = new Email();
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
                    processedMsg = new StringBuilder("Email has been sent");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());

                }

            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                status = -1;
            }

            return status;
        }


        protected abstract SqlWithParameters GetExpectedCarrierFeedsSql(DateTime crossoverDate);


        protected abstract SqlWithParameters GetMissingCarrierFeedsSql(DateTime crossoverDate);
                      

        public override void InitFromConfig()
        {

            /*
               <Filter>
			        <EIN/>
                    <FOR_DATE/>
	           </Filter>
	           <Email>
			       <SUBJECT>ALERT: CXC did not receive $$CARRIERID$$ $$SERVICETYPE$$ Claim files for $$TPAID$$ today</SUBJECT>
                   <BODY>CXC did not receive the following feeds today:</BODY>
                   <TO_ADDR/>
                   <CC_ADDR/>
                   <BCC_ADDR/>
	           </Email>
               <Flags>
                    <Enabled/> <!--default = True -->
               </Flags>
             */


            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
            serviceType = this.LifeCycle.ServiceType;


            #region read Email params
            emailSubject = ParamReader.GetAlertParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_EMAIL), CoreConstants.CONFIG_PARAM_SUBJECT);
            emailBody = ParamReader.GetAlertParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_EMAIL), CoreConstants.CONFIG_PARAM_BODY);
            toAddresses = ParamReader.GetAlertParamValues(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_EMAIL), CoreConstants.CONFIG_PARAM_TO_ADDR);
            ccAddress = ParamReader.GetAlertParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_EMAIL), CoreConstants.CONFIG_PARAM_CC_ADDR, false);
            bccAddress = ParamReader.GetAlertParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_EMAIL), CoreConstants.CONFIG_PARAM_BCC_ADDR, false);
            #endregion read Email params


            #region read Filter params
            ein = ParamReader.GetAlertParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FILTER), CoreConstants.CONFIG_PARAM_EIN, false);


            string crossoverDateStr = ParamReader.GetAlertParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FILTER), CoreConstants.CONFIG_PARAM_FOR_DATE, false);
            if (!String.IsNullOrEmpty(crossoverDateStr))
            {
                crossoverDate = Convert.ToDateTime(crossoverDateStr);
            }

            
            #endregion read Filter params


            #region read FLAGS params

            string alertIsEnabledStr = ParamReader.GetAlertParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_ENABLED, false);
            if (!String.IsNullOrEmpty(alertIsEnabledStr))
            {
                alertIsEnabled = Convert.ToBoolean(alertIsEnabledStr);
            }
            #endregion read FLAGS params

            subjectPrefix = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_SETTING, CoreConstants.PARAM_NAME_ENV_NAME, false);

        }

        
        private DataTable GetAlertData(IDataHandler dh)
        {
            DataTable dtMissingFiles = null;
            SqlWithParameters sqlWithParameters = GetExpectedCarrierFeedsSql(crossoverDate);
            DataTable dtExpectedFiles = dh.GetDataTable(sqlWithParameters);

            if (dtExpectedFiles != null && dtExpectedFiles.Rows.Count > 0)
            {
                sqlWithParameters = GetMissingCarrierFeedsSql(crossoverDate);
                dtMissingFiles = dh.GetDataTable(sqlWithParameters);
            }


            return dtMissingFiles;
        }


        private  string ReplacePlaceHoldersInEmailSubject(string emailSubject)
        {
            if (String.IsNullOrEmpty(carrierId))
            {
                emailSubject=emailSubject.Replace(" $$CARRIERID$$", "");
            }
            else
            {
                emailSubject=emailSubject.Replace("$$CARRIERID$$", carrierId);
            }


            if (String.IsNullOrEmpty(tpaId))
            {
                emailSubject=emailSubject.Replace(" $$TPAID$$", "");
            }
            else
            {
                emailSubject = emailSubject.Replace("$$TPAID$$", tpaId);
            }


            if (String.IsNullOrEmpty(serviceType))
            {
                emailSubject=emailSubject.Replace(" $$SERVICETYPE$$", "");
            }
            else
            {
                emailSubject=emailSubject.Replace("$$SERVICETYPE$$", Helper.GetServiceTypeDesc(serviceType));
            }

            return emailSubject;
        }


        private string GetEmailBody(DataTable dtAlertData, string emailBody)
        {
            StringBuilder emailContent = null;
            if (dtAlertData != null && dtAlertData.Rows.Count > 0)
            {
                emailContent = new StringBuilder("<html><body>");

                emailContent.Append(emailBody);
                emailContent.Append("<br/>");
                emailContent.Append("<br/>");
                
       

                emailContent.Append("<table  border = '1' >");
                emailContent.Append(Helper.GenerateHtmlRow(HEADER_CARRIER, HEADER_CHANNEL, HEADER_FEED,true));

                string carrierId = null;
                string serviceType = null;
                string pattern = null;
                foreach (DataRow drAlertData in dtAlertData.Rows)
                {
                    carrierId = drAlertData.Field<string>(CoreConstants.DBCOLUMN_CARRIER_ID);
                    serviceType = drAlertData.Field<string>(CoreConstants.DBCOLUMN_SERVICE_TYPE);
                    pattern = drAlertData.Field<string>(CoreConstants.DBCOLUMN_PATTERN).Replace('%', '*');
                    emailContent.Append(Helper.GenerateHtmlRow(carrierId, serviceType, pattern, false));

                 }
                emailContent.Append("</table><br/>");
                return emailContent.ToString();

            }

            return null;
        }
    }
}
