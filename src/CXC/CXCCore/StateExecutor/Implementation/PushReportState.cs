using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CXCCore.Utility;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class PushReportState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PushReportState));
        string subjectPrefix;
        protected override int Run()
        {
            int pushReturnStatus = 0;
            StringBuilder processedMsg;

            string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
            string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.FTP);
            string pattern = this.LifeCycle.Pattern;

            bool hasProcessedFile = false;

            string tpaId = this.LifeCycle.TPAId;
            processedMsg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(processedMsg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                foreach (string sourceXmlFile in Directory.GetFiles(sourceFolder, pattern))
                {

                    hasProcessedFile = true;
                    string fileName = Helper.GetFileNameFromFullPath(sourceXmlFile);
                    string targetFile = targetFolder + CoreConstants.filePathBackslash + fileName;

                    File.Copy(sourceXmlFile, targetFile, true);

                    processedMsg = new StringBuilder("Report file ").Append(fileName).Append(" has been uploaded.");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());

                    SendNotification(tpaId, targetFile);

                }

                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder("Did not find Report files with pattern " ).Append( pattern ).Append( " to upload.");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());

                }
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                pushReturnStatus = -1;
            }

            return pushReturnStatus;
        }


        public override void InitFromConfig()
        {
            subjectPrefix = Helper.GetEmailSubjectPrefix();
        }

        private void SendNotification(string tpaId, string reportFileName)
        {

            StringBuilder emailContent = new StringBuilder("Report file ").Append( reportFileName).Append(" has been uploaded.");
            try
            {
                ISet<string> toAddresses = ParamReader.GetStateParamValues(tpaId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_TO_ADDR);
                string ccAddress = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_CC_ADDR, false);
                string bccAddress = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_BCC_ADDR, false);

                IEmail email = new Email();

                string subject = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_SUBJECT);
                if (!String.IsNullOrEmpty(subjectPrefix))
                {
                    subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject).ToString();
                }


                email.subject(subject);
                email.body(emailContent.ToString());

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
                StringBuilder errorMsg = new StringBuilder("Error sending email notification for Report file name: ").Append(reportFileName).Append( '\n').Append(ex.StackTrace);
                Console.WriteLine(errorMsg.ToString());
                log.Error(errorMsg.ToString());

            }



        }

    }
}
