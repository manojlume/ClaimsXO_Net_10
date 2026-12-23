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
    public class PushClaimState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PushClaimState));
        string subjectPrefix;
        protected override int Run()
        {
            int pushReturnStatus = 0;

            string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
            string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.FTP);
            string pattern = this.LifeCycle.Pattern;

            bool hasProcessedFile = false;

            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());
            
            try
            {
                
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                string processedMsg = null;

                foreach (string sourceXmlFile in Directory.GetFiles(sourceFolder, pattern))
                {
                   
                    hasProcessedFile = true;
                    string fileName = Helper.GetFileNameFromFullPath(sourceXmlFile);
                    string targetFile = targetFolder + CoreConstants.filePathBackslash + fileName;

                    File.Copy(sourceXmlFile, targetFile, true);

                    processedMsg = "Claim file " + fileName + " has been uploaded.";
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);

                    SendNotification(tpaId, targetFile);

                }

                if (!hasProcessedFile)
                {
                    processedMsg = "Did not find Claim files with pattern " + pattern + " to upload.";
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

        private void SendNotification(string tpaId, string claimFileName)
        {
           
            String emailContent = "Claim file " + claimFileName + " has been uploaded.";
            try
            {
                ISet<string> toAddresses = ParamReader.GetStateParamValues(tpaId, null, "GENERATE_CLAIM", "TO_ADDR");
                string ccAddress = ParamReader.GetStateParamValue(tpaId, null, "GENERATE_CLAIM", "CC_ADDR", false);
                string bccAddress = ParamReader.GetStateParamValue(tpaId, null, "GENERATE_CLAIM", "BCC_ADDR", false);

                IEmail email = new Email();
               
                string subject = ParamReader.GetStateParamValue(tpaId, null, "GENERATE_CLAIM", "SUBJECT");
                if (!String.IsNullOrEmpty(subjectPrefix))
                {
                    subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject).Append(" for ").Append(tpaId).ToString();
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
                String errorMsg = "Error sending email notification for Claim file name: " + claimFileName + "\n" + ex.StackTrace; ;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                
            }
            
            
            
        }
    
    }
}
