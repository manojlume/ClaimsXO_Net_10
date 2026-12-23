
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
    public class PushState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PushState));

        protected string state = null;
        protected string tpaId = null;
        protected string carrierId = null;
        //private bool viaFtp=false;
        //private string ftpHost=null;
        //private string ftpUserId=null;
        //private string ftpPassword=null;
        private string targetFolderOverride=null;
        //private short retryAttempts=0;
        //private string ftpPort=null;
        //private string ftpFolderDelimiter=null;
        private string subjectPrefix; 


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
                    if (!String.IsNullOrEmpty(targetFolderOverride))
                    {
                        targetFolder = targetFolderOverride;
                    }
                                        
                    string targetFile = System.IO.Path.Combine(targetFolder, fileName);
                    
                    
                    //if (viaFtp)
                    //{
                    //    if (!String.IsNullOrEmpty(ftpFolderDelimiter))
                    //    {
                    //        targetFile=targetFile.Replace(CoreConstants.filePathBackslash, ftpFolderDelimiter);
                    //    }
                    //    //Helper.UploadFileViaSFTP(sourceXmlFile, targetFile, ftpHost, ftpPort, ftpUserId, ftpPassword, retryAttempts);
                    //}
                    //else
                    //{
                        File.Copy(sourceXmlFile, targetFile, true);
                    //}

                    processedMsg = new StringBuilder(tpaId).Append(" file ").Append(fileName).Append(" has been uploaded.");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());

                    SendNotification(tpaId, targetFile);
                }

                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder("Did not find files with pattern " ).Append( pattern ).Append( " to upload.");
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


        private void SendNotification(string tpaId, string fileName)
        {

            StringBuilder emailContent = new StringBuilder(tpaId).Append(" file ").Append( fileName).Append(" has been uploaded.");
            try
            {
                ISet<string> toAddresses = ParamReader.GetStateParamValues(tpaId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_TO_ADDR);
                string ccAddress = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_CC_ADDR, false);
                string bccAddress = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_BCC_ADDR, false);

                IEmail email = new Email();

                string subject = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_SUBJECT);
                if (!String.IsNullOrEmpty(subjectPrefix))
                {
                    subject = new StringBuilder(subjectPrefix).Append(": ").Append(' ').Append(subject).ToString();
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
                StringBuilder errorMsg = new StringBuilder("Error sending email notification for file name: ").Append(fileName).Append( '\n').Append(ex.StackTrace);
                Console.WriteLine(errorMsg.ToString());
                log.Error(errorMsg.ToString());

            }



        }


        public override void InitFromConfig()
        {
            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;

            //string viaFTpStr = ParamReader.GetStateParamValue(tpaId, carrierId, state, CoreConstants.CONFIG_PARAM_VIA_FTP, false);
            //if (!String.IsNullOrEmpty(viaFTpStr))
            //{
            //    viaFtp = Convert.ToBoolean(viaFTpStr);
            //}


            targetFolderOverride = ParamReader.GetStateParamValue(tpaId, carrierId, state, CoreConstants.CONFIG_PARAM_TARGET_FOLDER_OVERRIDE, false);


            //if (viaFtp)
            //{
            //    #region read FTP params
            //    ftpHost = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FTP), CoreConstants.CONFIG_PARAM_HOST_NAME, true);
            //    ftpPort = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FTP), CoreConstants.CONFIG_PARAM_PORT, false);
            //    ftpUserId = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FTP), CoreConstants.CONFIG_PARAM_USER_ID, true);
            //    ftpPassword = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FTP), CoreConstants.CONFIG_PARAM_PASSWORD, true);
            //    string retryAttemptsStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FTP), CoreConstants.CONFIG_PARAM_RETRY_ATTEMPTS, false);
            //    if (!String.IsNullOrEmpty(retryAttemptsStr))
            //    {
            //        retryAttempts = Convert.ToInt16(retryAttemptsStr);
            //    }
            //    ftpFolderDelimiter = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FTP), CoreConstants.CONFIG_PARAM_FOLDER_DELIMITER, false);
            //    #endregion read FTP params
            //}
            
            subjectPrefix = Helper.GetEmailSubjectPrefix();

        }
    }
}
