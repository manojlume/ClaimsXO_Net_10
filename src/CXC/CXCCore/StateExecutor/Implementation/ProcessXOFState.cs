using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
    public class ProcessXOFState : LifeCycleStateExecutor
    {
    
        private static readonly ILog log = LogManager.GetLogger(typeof(ProcessXOFState));
        private string subjectPrefix;
        protected override int Run()
        {
            
            int returnStatus = 0;
            IDataHandler dh = DataHandler.Instance;


            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());
            string processedMsg = null;

            try
            {

                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                bool sendEmailAlertForDuplicateParticipants = true;
                string sendEmailAlertForDuplicateParticipantsStr = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_SEND_EMAIL_ALERT_FOR_DUPLICATE_PARTICIPANTS, false);
                if (!String.IsNullOrEmpty(sendEmailAlertForDuplicateParticipantsStr))
                {
                    sendEmailAlertForDuplicateParticipants = Convert.ToBoolean(sendEmailAlertForDuplicateParticipantsStr);
                }


                if (sendEmailAlertForDuplicateParticipants)
                {
                    DataTable dtParticipant = dh.GetDataTable(SQLSource.GenDuplicateParticipantsSql(tpaId));
                    if (dtParticipant != null && dtParticipant.Rows.Count > 0)
                    {
                        string duplicateRows = null;
                        using (StringWriter sw = new StringWriter())
                        {
                            dtParticipant.TableName = "Participant";
                            dtParticipant.WriteXml(sw);
                            duplicateRows = sw.ToString();
                        }

                        processedMsg = "Duplicate Rows:\n" + duplicateRows;
                        log.Info(processedMsg);

                        SendEmailAlert(tpaId, dtParticipant);
                        processedMsg = "Sent email alert";
                        log.Info(processedMsg);
                    }
                }



       
                int countOfDeletedRows = dh.UpdateData(SQLSource.GenDeleteDuplicateParticipantsSql(tpaId));
                processedMsg = "Removed " + countOfDeletedRows  + " duplicate row(s) from Participant Table.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
            }
          
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                returnStatus = -1;
            }

           
            return returnStatus;
        }

        public override void InitFromConfig()
        {
            subjectPrefix = Helper.GetEmailSubjectPrefix();
        }

        private void SendEmailAlert(string tpaId, DataTable dtParticipant)
        {

            string emailContent = GenerateEmailContent(dtParticipant);

            ISet<string> toAddresses = ParamReader.GetStateParamValues(tpaId, null, "DUPLICATE_PARTICIPANT", "TO_ADDR");
            string ccAddress = ParamReader.GetStateParamValue(tpaId, null, "DUPLICATE_PARTICIPANT", "CC_ADDR", false);
            string bccAddress = ParamReader.GetStateParamValue(tpaId, null, "DUPLICATE_PARTICIPANT", "BCC_ADDR", false);

            IEmail email = new Email();

            string subject = ParamReader.GetStateParamValue(tpaId, null, "DUPLICATE_PARTICIPANT", "SUBJECT");
            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject).ToString();
            }

            
            email.subject(subject);
            email.bodyHtml = true;
            email.body(emailContent);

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


        
        private string GenerateEmailContent(DataTable dtParticipant)
        {
            
            StringBuilder emailContent = new StringBuilder("<html><body>");

            int duplicateParticipantCount = dtParticipant.Rows.Count;

            emailContent.Append("There are ").Append(duplicateParticipantCount).Append(" duplicate entries in XOFilter from ").Append(this.LifeCycle.TPAId).Append(". ");
            emailContent.Append("CXC will remove the duplicate entry for each of these before processing this XOFilter. ");
            emailContent.Append("<br/>");
            emailContent.Append("<br/>");

            emailContent.Append("<table  border = '1' >");
          
            
            emailContent.Append(Helper.GenerateHtmlRow("TPAParticipantId", "Account", "Channel", true));

            foreach (DataRow drParticipant in dtParticipant.Rows)
            {
                string tpaParticpantId = Convert.ToString(drParticipant[CoreConstants.DBCOLUMN_TPA_PARTICIPANT_ID]);
                string account= Convert.ToString(drParticipant[CoreConstants.DBCOLUMN_ACCOUNT]);
                string channel= Convert.ToString(drParticipant[CoreConstants.DBCOLUMN_CHANNEL]);
                emailContent.Append(Helper.GenerateHtmlRow(tpaParticpantId, account, channel));
            }

            
            emailContent.Append("</table></body></html>");

            return emailContent.ToString();

        }


    }
}
