using System;
using System.IO;
using CXCArchiver.Source.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXCCore.StateExecutor.Implementation
{
    class ArchiveClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ArchiveClaimState));

        protected override int Run()
        {
            int claimArchiveStatus = 0;

            string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
            string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.ARCHIVE);

            string pattern = this.LifeCycle.Pattern;
            try
            {
                bool hasProcessedFile = false;
                foreach (string sourceFileNameWithPath in Directory.GetFiles(sourceFolder, pattern))
                {
                    hasProcessedFile = true;
                  
                    string fileName = Helper.GetFileNameFromFullPath(sourceFileNameWithPath);
                    Archiver.Instance.Archive(sourceFileNameWithPath, targetFolder, true);
                    string processedMsg = "Claim file " + fileName + " archived.";
                    log.Info(processedMsg);
                    
                }

                if (!hasProcessedFile)
                {
                    string processedMsg = "Did not find any Claim file to archive.";
                    log.Info(processedMsg);

                }
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                claimArchiveStatus = -1;
            }

            return claimArchiveStatus;
        }
    }
}
