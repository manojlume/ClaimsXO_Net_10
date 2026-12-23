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
    public class PushXOFilterState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PushXOFilterState));
        string subjectPrefix;
        protected override int Run()
        {
            int pushReturnStatus = 0;

            string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
            string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.FTP);
            string pattern = this.LifeCycle.Pattern;
            bool hasProcessedFile = false;

            string tpaId = this.LifeCycle.TPAId;
            string carrierId = this.LifeCycle.CarrierId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            log.Info(msg.ToString());


            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                string processedMsg = null;
                foreach (string sourceXmlFile in Directory.GetFiles(sourceFolder, pattern))
                {
                    hasProcessedFile = true;

                    string fileName = Helper.GetFileNameFromFullPath(sourceXmlFile);
                    string targetFile = targetFolder + CoreConstants.filePathBackslash + fileName;
                    File.Copy(sourceXmlFile, targetFile, true);

                    processedMsg = "File " + fileName + " has been uploaded.";
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);

                    SendNotification(tpaId, carrierId, fileName);

                }

                if (!hasProcessedFile)
                {
                    processedMsg = "Did not find files to upload.";
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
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

        private void SendNotification(string tpaId, string carrierId, string filterFileName)
        {
            String emailContent = "XOFilter file " + filterFileName + " has been uploaded.";
            try
            {
                ISet<string> toAddresses = ParamReader.GetStateParamValues(tpaId, carrierId, "GENERATE_XOF", "TO_ADDR");
                string ccAddress = ParamReader.GetStateParamValue(tpaId, carrierId, "GENERATE_XOF", "CC_ADDR", false);
                string bccAddress = ParamReader.GetStateParamValue(tpaId, carrierId, "GENERATE_XOF", "BCC_ADDR", false);

                IEmail email = new Email();

                string subject = ParamReader.GetStateParamValue(tpaId, carrierId, "GENERATE_XOF", "SUBJECT");
                if (!String.IsNullOrEmpty(subjectPrefix))
                {
                    subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject).ToString();
                }

                email.subject(subject);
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
            catch (Exception ex)
            {
                String errorMsg = "Error sending email notification for Filter file: " + filterFileName + "\n" + ex.StackTrace; ;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
            }
        }
    }
}
