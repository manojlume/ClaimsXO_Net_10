using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace CXC.CustomLogger
{
    public class CustomLogger : Logger
    {
        private FileInfo _readMeFile = null;
        private FileInfo _logFile = null;


        private List<string> _sqlFileList = new List<string>();
        private List<string> _errorMessageList = new List<string>();
        private string _currentTargetName = string.Empty;
        private List<string> _changedFileList = new List<string>();
        private List<string> _copyNonDbDeployToDeploymentDirTargetNames = null;
        private static readonly string STR_START_CHANGE_SCRIPT = "-- START CHANGE SCRIPT";
        private Options _options = new Options();

        class Options
        {
            public string LogFilePath = string.Empty;
            public string LogFileName = "MSBuild_" + DateTime.Now.ToString("MMddyyyy_HHmmss") + ".txt";
            //public string LogFileNameWithPath = string.Empty;
            public string ReleaseNoteFilePath = string.Empty;
            public string ReadMeFileName = string.Empty;
            public bool SendErrorEmail = true;
            public string EmailUtilityPath = string.Empty;
            //public string FromEmailAddress = string.Empty;
            public string ToEmailAddress = string.Empty;
            public string ProjectName = string.Empty;
            public string EnvironmentName = string.Empty;
        }


        void ParseParameters()
        {
            if (Parameters == null)
            {
                throw new ArgumentException("Parameters is null");
            }

            string[] parameters = Parameters.Split(';');

            foreach (string parameter in parameters)
            {
                //if (parameter.ToUpper().StartsWith("FROMEMAILADDRESS"))
                //{
                //    int index = parameter.IndexOf('=');
                //    _options.FromEmailAddress = parameter.Substring(index + 1).Trim();
                //}
                if (parameter.ToUpper().StartsWith("TOEMAILADDRESS"))
                {
                    int index = parameter.IndexOf('=');
                    _options.ToEmailAddress = parameter.Substring(index + 1).Trim();
                }
                else if (parameter.ToUpper().StartsWith("SENDERROREMAIL"))
                {
                    int index = parameter.IndexOf('=');
                    _options.SendErrorEmail = Convert.ToBoolean(parameter.Substring(index + 1).Trim());
                }
                else if (parameter.ToUpper().StartsWith("PROJECTNAME"))
                {
                    int index = parameter.IndexOf('=');
                    _options.ProjectName = parameter.Substring(index + 1).Trim();
                }
                else if (parameter.ToUpper().StartsWith("LOGFILENAMEWITHPATH"))
                {
                    int index = parameter.IndexOf('=');
                    _options.LogFilePath = Path.GetDirectoryName(parameter.Substring(index + 1).Trim());
                    _options.LogFileName = Path.GetFileName(parameter.Substring(index + 1).Trim());
                }
                else if (parameter.ToUpper().StartsWith("EMAILUTILITYPATH"))
                {
                    int index = parameter.IndexOf('=');
                    _options.EmailUtilityPath = parameter.Substring(index + 1).Trim();
                }
                else if (parameter.ToUpper().StartsWith("ENVIRONMENTNAME"))
                {
                    int index = parameter.IndexOf('=');
                    _options.EnvironmentName = parameter.Substring(index + 1).Trim();
                }
                else if (parameter.ToUpper().StartsWith("READMEFILENAME"))
                {
                    int index = parameter.IndexOf('=');
                    _options.ReadMeFileName = parameter.Substring(index + 1).Trim();
                }
                //else if (parameter.ToUpper().StartsWith("LOGFILENAME"))
                //{
                //    int index = parameter.IndexOf('=');
                //    _options.LogFileName = parameter.Substring(index + 1).Trim();
                //}
                else if (parameter.ToUpper().StartsWith("RELEASENOTESFILENAMEWITHPATHINSOURCEDIR"))
                {
                    int index = parameter.IndexOf('=');
                    _options.ReleaseNoteFilePath = parameter.Substring(index + 1).Trim();
                }
                else
                {
                    throw new ArgumentException(Parameters + "UnrecognizedParameter", parameter);
                }
            }
        }

        public override void Initialize(IEventSource eventSource)
        {
            ParseParameters();
            _copyNonDbDeployToDeploymentDirTargetNames = new List<string> {
                "TARGET_COPYBUILDFILESTODEPLOYMENTDIR",
                "TARGET_COPYWORKFLOWSCRIPTSTODEPLOYMENTDIR",
                "TARGET_COPYCOMMONWORKFLOWSCRIPTSTODEPLOYMENTDIR",
                "TARGET_COPYBUILDFILESTODEPLOYMENTDIRFORDBEXTRACT",
                "TARGET_COPYWORKFLOWSCRIPTSTODEPLOYMENTDIRFORDBEXTRACT"
            };

            //STEPS TO DEBUG CODE
            //uncomment following statment and rebuild solution again. Change path of CXC.CustomLogger.dll from lib folder to debug folder in CXC.ClaimsXO.Build.proj
            //run msbuild from command prompt, it will prompt to debugged window, in that windows select CustomLogger project to debug code.

            //System.Diagnostics.Debugger.Launch();
            if (eventSource != null)
            {
                eventSource.BuildStarted += new BuildStartedEventHandler(eventSource_BuildStarted);
                eventSource.BuildFinished += new BuildFinishedEventHandler(eventSource_BuildFinished);
                eventSource.WarningRaised += new BuildWarningEventHandler(eventSource_WarningRaised);
                eventSource.ErrorRaised += new BuildErrorEventHandler(eventSource_ErrorRaised);
                eventSource.TargetStarted += eventSource_TargetStarted;
                eventSource.TargetFinished += eventSource_TargetEnded;
                eventSource.MessageRaised += MessageRaised;
            }
        }

        private void eventSource_BuildStarted(Object sender, BuildStartedEventArgs e)
        {

            if(!String.IsNullOrEmpty(_options.ReadMeFileName))
            {
                _readMeFile = new FileInfo(Path.Combine(_options.LogFilePath, _options.ReadMeFileName));

                if (_readMeFile.Exists)
                {
                    _readMeFile.Delete();
                }

                using (var stream = new StreamWriter(_readMeFile.FullName, true))
                {
                    stream.WriteLine("Build started. " + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture));
                }
            }

            _logFile = new FileInfo(Path.Combine(_options.LogFilePath, _options.LogFileName));
            if (_logFile.Exists)
            {
                _logFile.Delete();
            }
            using (var stream = new StreamWriter(_logFile.FullName, true))
            {
                stream.WriteLine(e.Message);
            }
        }

        private void eventSource_BuildFinished(object sender, BuildFinishedEventArgs e)
        {
            if (e.Succeeded)
            {
                sendEmail(_options.ProjectName + ":" + _options.EnvironmentName + "- Build has completed successfully ", "Build has completed successfully.");
            }
        }


        private void eventSource_WarningRaised(object sender, BuildWarningEventArgs e)
        {
            using (var stream = new StreamWriter(_logFile.FullName, true))
            {
                stream.WriteLine("Warning at: " + e.LineNumber + "," + e.ColumnNumber + " - " + e.Message);
            }
        }

        private void eventSource_ErrorRaised(Object sender, BuildErrorEventArgs e)
        {
            string erroMessage;
            using (var stream = new StreamWriter(_logFile.FullName, true))
            {
                erroMessage = "========== Target Failed  =========== \r\n Exception during build in Target " + _currentTargetName + "\r\n in " + e.ProjectFile + ((e.File is null) ? "" : "\r\n in " + e.File) + "\r\n at Line number: " + e.LineNumber + "\r\n Message: " + e.Message;
                stream.WriteLine(erroMessage);
                _errorMessageList.Add(erroMessage);
            }
            if (_options.SendErrorEmail)
            {
                sendEmail(_options.ProjectName + ":" + _options.EnvironmentName + "- Build Failed for Target " + _currentTargetName, erroMessage + " See log file for additional details...");

            }
        }

        private void MessageRaised(object sender, BuildMessageEventArgs e)
        {
            using (var stream = new StreamWriter(_logFile.FullName, true))
            {
                // Do not write logs for these targets because their messages may contain user credential details.
                if (!(String.Equals(_currentTargetName, "Target_SaveAssemblyVersionInDestinationDatabase", StringComparison.CurrentCultureIgnoreCase) ||
                      String.Equals(_currentTargetName, "Target_UpdateDestinationDatabase", StringComparison.CurrentCultureIgnoreCase)))
                {
                    string logMessage = e.Message;

                    // These Git targets print Authorization token in the command.
                    // Mask the token before writing the message into the log file.
                    if (String.Equals(_currentTargetName, "Target_CreateGitTag", StringComparison.CurrentCultureIgnoreCase) ||
                        String.Equals(_currentTargetName, "Target_CommitAssemblyInfoFileInGit", StringComparison.CurrentCultureIgnoreCase) ||
                        String.Equals(_currentTargetName, "Target_DownloadPreBuildSourceFromGit", StringComparison.CurrentCultureIgnoreCase))
                    {
                        logMessage = MaskGitAuthorizationToken(logMessage);
                    }

                    stream.WriteLine(logMessage);
                }
            }

            // Add changed file names for ClaimsXO and SubstantiationXO deployment.
            if (_copyNonDbDeployToDeploymentDirTargetNames.Contains(_currentTargetName.ToUpper()))
            {
                AddChangedFilesIntoLlist(e);
            }

            if (String.Equals(_currentTargetName, "Target_CopyDbDeployOutputFilesToDeploymentDir", StringComparison.CurrentCultureIgnoreCase) ||
                String.Equals(_currentTargetName, "Target_CopyDbDeployOutputFilesToDeploymentDirForDbExtract", StringComparison.CurrentCultureIgnoreCase))
            {
                LogDbDeploySqlFileName(e);
            }
        }

        private static string MaskGitAuthorizationToken(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return message;
            }

            return Regex.Replace(message, @"(Authorization:\s*Basic\s+)[^""]+", "$1****", RegexOptions.IgnoreCase);
        }


        private void LogDbDeploySqlFileName(BuildMessageEventArgs e)
        {
            string[] prefixes = { "Copy" };
            string message = e.Message;
            bool result = prefixes.Any(prefix => message.ToUpper().StartsWith(prefix.ToUpper()));

            if (result)
            {


                string dbDeployCopyCommand = message;

                //Check if file contatin dbDeploy_output_
                if (dbDeployCopyCommand.ToUpper().Contains("dbDeploy_output_".ToUpper()) || dbDeployCopyCommand.ToUpper().Contains("dbDeploy_dbExtractOutput_".ToUpper()))
                {
                    //get substring after last space from message
                    int postionOfLastSpace = dbDeployCopyCommand.LastIndexOf(@" ", StringComparison.Ordinal) + 1;
                    string dbDeployFileFullPath = dbDeployCopyCommand.Substring(postionOfLastSpace, dbDeployCopyCommand.Length - postionOfLastSpace);


                    var dbDeployFilePathData = File.ReadAllLines(dbDeployFileFullPath);
                    var dbDeployFileWithRequiredData = dbDeployFilePathData.Where(g => g.Contains(STR_START_CHANGE_SCRIPT));
                    foreach (var item in dbDeployFileWithRequiredData)
                    {
                        var splitedString = item.Split(new string[] { STR_START_CHANGE_SCRIPT }, StringSplitOptions.None);
                        string initialSqlFileName = splitedString[1];
                        //1.CXCCore_SchemaChanges / 1.Ticket_29434.sql(1)
                        string sqlFileAfterRemovedLastIndex = initialSqlFileName.Remove(initialSqlFileName.LastIndexOf(' '));
                        //1.CXCCore_SchemaChanges / 1.Ticket_29434.sql
                        string finalSqlFileName = sqlFileAfterRemovedLastIndex.Substring(sqlFileAfterRemovedLastIndex.IndexOf(".", StringComparison.Ordinal) + 1);
                        //CXCCore_SchemaChanges / 1.Ticket_29434.sql
                        _sqlFileList.Add(finalSqlFileName);
                    }
                }
            }
        }

        private void AddChangedFilesIntoLlist(BuildMessageEventArgs e)
        {

            string[] prefixes = { "Copy " };
            string message = e.Message;

            bool isLogMessageStartWithCopy = prefixes.Any(prefix => message.ToUpper().StartsWith(prefix.ToUpper()));

            if (isLogMessageStartWithCopy)
            {
                _changedFileList.Add(message);
            }
        }

        private void eventSource_TargetStarted(Object sender, TargetStartedEventArgs e)
        {
            using (var stream = new StreamWriter(_logFile.FullName, true))
            {
                if(e.TargetName.StartsWith("target_", StringComparison.InvariantCultureIgnoreCase))
                {
                    stream.WriteLine("============= " + e.TargetName + " target has started. =============");
                }
                else
                {
                    stream.WriteLine("Target " + e.TargetName + " has started");
                }
                
            }

            if (String.Equals(e.TargetName, "Target_CopyBuildFilesToDeploymentDir", StringComparison.CurrentCultureIgnoreCase))
            {
                _changedFileList = new List<string>();
                _changedFileList.Add("");
                _changedFileList.Add("");
                _changedFileList.Add("******* Following files are changed during " + _options.ProjectName + " Build ******* ");
            }

            if (String.Equals(e.TargetName, "Target_CopyBuildFilesToDeploymentDirForDbExtract", StringComparison.CurrentCultureIgnoreCase))
            {
                //Created new instance of List to log DataExtract changed file name in different section
                _changedFileList = new List<string>();
                _changedFileList.Add("");
                _changedFileList.Add("");
                _changedFileList.Add("******* Following files are changed during " + _options.ProjectName + " DataExtract Build ******* ");
            }


            if (String.Equals(e.TargetName, "Target_CopyReadMeFileToDestinationServer", StringComparison.CurrentCultureIgnoreCase))
            {

                if (!string.IsNullOrEmpty(_options.ReleaseNoteFilePath) && !String.IsNullOrEmpty(_options.ReadMeFileName))
                {
                    string readMeContentFilePath = File.ReadAllText(_options.ReleaseNoteFilePath);
                    File.AppendAllText(Path.Combine(_options.LogFilePath, _options.ReadMeFileName), readMeContentFilePath);
                }

            }
            _currentTargetName = e.TargetName;


        }

        private void eventSource_TargetEnded(object sender, TargetFinishedEventArgs e)
        {
            using (var stream = new StreamWriter(_logFile.FullName, true))
            {
                if (e.TargetName.StartsWith("target_", StringComparison.InvariantCultureIgnoreCase))
                {
                    stream.WriteLine("============= " + e.TargetName + " target has completed. =============");
                }
                else
                {
                    stream.WriteLine("Target " + e.TargetName + " has completed");
                }
                
            }
            if (String.Equals(e.TargetName, "Target_CopyBuildFilesToDeploymentDir", StringComparison.CurrentCultureIgnoreCase))
            {
                WriteReadMeNote();
            }

            if (String.Equals(e.TargetName, "Target_CopyBuildFilesToDeploymentDirForDbExtract", StringComparison.CurrentCultureIgnoreCase))
            {
                WriteReadMeNote();
            }

            //if (String.Equals(e.TargetName, "Target_CopyDbDeployOutputFilesToDeploymentDirForDbExtract", StringComparison.CurrentCultureIgnoreCase))
            //{
            //    WriteReadMeNote();
            //}

            if (String.Equals(e.TargetName, "Target_CopyDbDeployOutputFilesToDeploymentDir", StringComparison.CurrentCultureIgnoreCase))
            {
                _sqlFileList = _sqlFileList.OrderBy(i => i).ToList();

                if (_sqlFileList.Count > 0)
                {
                    if (_readMeFile != null)
                    {
                        using (var stream = new StreamWriter(_readMeFile.FullName, true))
                        {
                            stream.WriteLine(Environment.NewLine);
                            stream.WriteLine("Following sql file(s) have been copied");
                        }
                    }


                }
                foreach (var sqlFileName in _sqlFileList)
                {
                    if (_readMeFile != null)
                    {
                        using (var stream = new StreamWriter(_readMeFile.FullName, true))
                        {
                            stream.WriteLine(sqlFileName);

                        }
                    }
                }

            }





        }

        private void WriteReadMeNote()
        {
            if (_readMeFile != null)
            {
                var changed_fils_without_ordered = _changedFileList.OrderBy(p => Path.GetExtension(p));


                string previousExtension = string.Empty;
                foreach (var fileName in changed_fils_without_ordered)
                {
                    string currentExtension = Path.GetExtension(fileName);
                    if (previousExtension != currentExtension)
                    {
                        using (var stream = new StreamWriter(_readMeFile.FullName, true))
                        {
                            stream.WriteLine(Environment.NewLine);
                            stream.WriteLine("Following " + currentExtension + " has copied");

                        }
                    }

                    using (var stream = new StreamWriter(_readMeFile.FullName, true))
                    {
                        stream.WriteLine(fileName);
                    }
                    previousExtension = currentExtension;
                }
            }

        }

        private void sendEmail(string subject, string message)
        {

            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.CreateNoWindow = true;
            startInfo.UseShellExecute = false;
            startInfo.FileName = _options.EmailUtilityPath;
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.Arguments = _options.ToEmailAddress + " \"" + subject + "\"" + " \"" + message + "\"";

            try
            {
                using (Process exeProcess = Process.Start(startInfo))
                {
                    if (exeProcess != null)
                    {
                        
                        exeProcess.WaitForExit();
                        if (exeProcess.ExitCode < 0)
                        {
                            using (var stream = new StreamWriter(_logFile.FullName, true))
                            {
                                stream.WriteLine($"ERROR: Unable to send email with subject '{subject}' and body '{message}'.");

                            }
                        }
                        else
                        {
                            using (var stream = new StreamWriter(_logFile.FullName, true))
                            {
                                stream.WriteLine($"Email sent with subject '{subject}' and body '{message}'.");
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
        }
    }
}
