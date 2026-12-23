using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CXCCore.Utility;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class MoveErrorFilesForStagingState : CXCCore.StateExecutor.Implementation.LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MoveErrorFilesForStagingState));
        private const string LOG_SUBFOLDER = "log";

        protected override int Run()
        {
            int moveReturnStatus = 0;

            string sourceFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LOG_SUBFOLDER);
            string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
            string pattern = this.LifeCycle.Pattern;
            string tpaId = this.LifeCycle.TPAId;
            bool hasErrorFile = false;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {

                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CXCCore.CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                string processedMsg = null;

                foreach (string sourceFileNameWithPath in Directory.GetFiles(sourceFolder, pattern))
                {
                    hasErrorFile = true;
                    string fileName = Path.GetFileName(sourceFileNameWithPath);
                    string targetFileNameWithPath = Path.Combine(targetFolder, fileName);

                    File.Copy(sourceFileNameWithPath, targetFileNameWithPath, true);
                    File.Delete(sourceFileNameWithPath);

                    processedMsg = "Error file " + fileName + " has been moved to Staging.";
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                    
                }

                if (!hasErrorFile)
                {
                    processedMsg = "Did not find files with pattern " + pattern + " to move from  " + sourceFolder + ". Skipping remaining steps...";
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    moveReturnStatus = -2;
                }


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                moveReturnStatus = -1;
            }

            return moveReturnStatus;
        }
    }
}
