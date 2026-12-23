using System;
using System.IO;
using CXCArchiver.Source.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXCCore.StateExecutor.Implementation
{
    class ArchiveState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ArchiveState));

        protected override int Run()
        {
            int archiveStatus = 0;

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
                    string processedMsg = "File " + sourceFileNameWithPath + " has been archived.";
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                }
                if (!hasProcessedFile)
                {
                    string processedMsg = "Did not find any file to archive.";
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);

                }
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                archiveStatus = -1;
            }

            return archiveStatus;
        }
    }
}
