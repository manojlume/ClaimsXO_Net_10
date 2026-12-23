using System;
using System.IO;
using System.Text;
using System.Threading;
using CXCCore.Utility;
using log4net;

namespace CXCCore.StateExecutor.Implementation
{
    public class PullState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(PullState));

        protected override int Run()
        {
            int pullReturnStatus = 0;

            string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.FTP);
            string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);


            string pattern = this.LifeCycle.Pattern;

            try
            {
                bool hasProcessedFile = false;

                string doCleanupStr = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_DO_CLEANUP, true);
                bool doCleanup = true;
                if (!String.IsNullOrEmpty(doCleanupStr))
                {
                    doCleanup = Convert.ToBoolean(doCleanupStr);
                }

                if (doCleanup)
                {
                    DoCleanUp(targetFolder);
                }

                foreach (string sourceFile in Directory.GetFiles(sourceFolder, pattern))
                {
                    
                    hasProcessedFile = true;

                    string fileName = Helper.GetFileNameFromFullPath(sourceFile);
                    string targetFile = targetFolder + CoreConstants.filePathBackslash + fileName;

                    int maxAttempts = 0;
                    int delayBeforeNextAttempt = 0;

                    string maxAttemptsAllowedStr = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_MAX_ATTEMPTS_ALLOWED, true);
                    if (!String.IsNullOrEmpty(maxAttemptsAllowedStr))
                    {
                        maxAttempts = Convert.ToInt32(maxAttemptsAllowedStr);
                    }


                    string delayBeforeNextAttemptInSecondsStr = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_DELAY_BEFORE_NEXT_ATTEMPT_IN_SECONDS, true);
                    if (!String.IsNullOrEmpty(delayBeforeNextAttemptInSecondsStr))
                    {
                        delayBeforeNextAttempt = Convert.ToInt32(delayBeforeNextAttemptInSecondsStr) * 1000;
                    }


                    int attemptNumber = 1;
                    while (attemptNumber <= maxAttempts)
                    {
                        
                        try
                        {
                            File.Move(sourceFile, targetFile);
                            break;
                        }
                        catch
                        {
                            if (attemptNumber == maxAttempts)
                            {
                                StringBuilder msg= new StringBuilder("Exhausted all ").Append(maxAttempts).Append( " attempts");
                                log.Info(msg.ToString());
                                Console.WriteLine(msg.ToString());
                                throw ;
                            }
                            else
                            {
                                StringBuilder msg= new StringBuilder("Waiting for lock on file ").Append(sourceFile).Append(" to be released by an external process...");
                                log.Info(msg.ToString());
                                Console.WriteLine(msg.ToString());
                                Thread.Sleep(delayBeforeNextAttempt);
                                attemptNumber++;
                            }

                        }
                        
                    }

                    StringBuilder processedMsg = new StringBuilder("Downloaded File ").Append(fileName);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                   
                }

            
                if (!hasProcessedFile)
                {
                    StringBuilder processedMsg = new StringBuilder("Did not find files with pattern ").Append(pattern).Append(" to download from  ").Append(sourceFolder).Append(". Skipping remaining steps...");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    pullReturnStatus = -2;
                }
              
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                pullReturnStatus = -1;
            }

            return pullReturnStatus;
        }



        private void DoCleanUp(string targetFolder)
        {
            string errorFolder = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, null, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_ERROR_FOLDER_RELATIVE, true);
            errorFolder = Path.Combine(targetFolder, errorFolder);

            string currentDateErrorSubFolder = Path.Combine(errorFolder, DateTime.Today.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST));
                      

            if ( (Directory.GetFiles(targetFolder).GetLength(0) > 0) && (!Directory.Exists(currentDateErrorSubFolder) ))
            {
                Directory.CreateDirectory(currentDateErrorSubFolder);
                
            }
                       

            foreach (string residueFileInTargetFolder in Directory.GetFiles(targetFolder))
            {
                try
                {
                    string residueFileName = Path.GetFileName(residueFileInTargetFolder);
                    StringBuilder processedMsg = new StringBuilder("Found residue file ").Append(residueFileName).Append(" in ").Append(targetFolder).Append(" folder. Moving it to ").Append(currentDateErrorSubFolder).Append(" folder...");
                    log.Warn(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());


                    string residueFileInErrorFolder = Path.Combine(currentDateErrorSubFolder, residueFileName);
                    File.Move(residueFileInTargetFolder, residueFileInErrorFolder);
                   
                }
                catch
                {
                    StringBuilder msg= new StringBuilder("Unable to clean up residue files from ").Append(targetFolder).Append(" folder.");
                    log.Info(msg.ToString());
                    Console.WriteLine(msg.ToString());
                    throw ;
                }
            }
           

        }
    }
}
