using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Text;
using System.Threading;
using CXCCore.Utility;
using CXCEngine.Enterprise.Interface;
using CXCEngine.Model;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using CXCScheduler.Model;
using log4net;
 

namespace CXCEngine.Enterprise.Implementation
{
    public class FileKarmaHandler
    {
        private readonly Queue<Schedule> scheduleQueue = new();
        private IFileLifeCycleData fileLifeCycleData;
        private FileKarma fk;

        private readonly int karmaThreadSleepTime;

        private static readonly ILog log = LogManager.GetLogger(typeof(FileKarmaHandler));


        private static readonly string EMAIL_SUBJECT = "Exception in CXC";
        private static readonly string EMAIL_BODY_FOOTER = "See log file for additional details...";

        private static readonly string KEY_ENV_NAME = "Env";
        private static readonly string KEY_SOLUTION_NAME = "SolutionName";
        private static readonly string KEY_DEFAULT_TO_ADDRESS = "DefaultToAddress";

        public FileKarmaHandler(int karmaSleepTime)
        {
            karmaThreadSleepTime = karmaSleepTime * 1000;
        }

        public void SetFileLifeCycleDefinition(IFileLifeCycleData value)
        {
            this.fileLifeCycleData = value;
        }

        public void AddSchedule(Schedule schedule)
        {
            lock (scheduleQueue)
            {
                scheduleQueue.Enqueue(schedule);
            }
        }


        public void Start()
        {
            try
            {
                fk = new FileKarma();

                Thread karmaThread = new (new ThreadStart(ApplyKarma));
                karmaThread.Start();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }


        public int StartNow()
        {
            int resultStatus;
            try
            {
                fk = new FileKarma();
                Schedule schedule = scheduleQueue.Dequeue();
                string scheduleId = schedule.Id;
                string fileTypeId = schedule.FileTypeId;
                FileLifeCycle flc = fileLifeCycleData.Get(fileTypeId);
                FileInstance fi = new (fileTypeId, flc.GetCycleId(), scheduleId, flc);
                fk.AddFileInstance(fi);
                resultStatus = fk.RunNow();
            }
            catch (Exception ex)
            {
                log.Error(ex);

                String errorMsg = "Error in " + ex.Source + ": " + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                SendEmailAlertForException(errorMsg);
                resultStatus = -1;
            }

            return resultStatus;
        }

        private void ApplyKarma()
        {
            while (true)
            {
                RefreshScheduleQueue();

                fk.Run();

                log.Info("File Karma thread is going to Sleep: " + DateTime.Now);

                Thread.Sleep(karmaThreadSleepTime);

                log.Info("File Karma thread is going to Work: " + DateTime.Now);
            }
        }

        private void RefreshScheduleQueue()
        {
            lock (scheduleQueue)
            {
                while (scheduleQueue.Count > 0)
                {
                    Schedule schedule = scheduleQueue.Dequeue();
                    string scheduleId = schedule.Id;
                    string fileTypeId = schedule.FileTypeId;
                    FileLifeCycle flc = fileLifeCycleData.Get(fileTypeId);

                    flc.OffsetTimeForLifecycle(fileLifeCycleData.GetOffsetTime(flc.GetCycleId()));

                    FileInstance fi = new (fileTypeId, flc.GetCycleId(), scheduleId, flc);

                    fk.AddFileInstance(fi);
                }
            }
        }


        private static void SendEmailAlertForException(string errorInfo)
        {
            IEmail email = new Email();

            StringBuilder subject = new (EMAIL_SUBJECT);
            string subjectPrefix = GetEmailSubjectPrefix();
            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject);
            }

            StringBuilder body = new (errorInfo);
            body.Append(Environment.NewLine);
            body.Append(EMAIL_BODY_FOOTER);

            email.subject(subject.ToString());
            email.bodyHtml = true;
            email.body(body.ToString());

            email.recipient(ConfigurationHelper.GetValue(KEY_DEFAULT_TO_ADDRESS));

            email.send();

        }


        private static string GetEmailSubjectPrefix()
        {
            string solutionName = ConfigurationHelper.GetValue(KEY_SOLUTION_NAME);
            string envName = ConfigurationHelper.GetValue(KEY_ENV_NAME);
            string subjectPrefix = String.Concat(solutionName, envName);
            return subjectPrefix;
        }
    }
}
