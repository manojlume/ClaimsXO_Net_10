using System;
using System.Data;
using System.IO;
using System.Text;
using System.Linq;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using Microsoft.Win32.TaskScheduler;
using CXCDataAccess.Config;


namespace CXCCore.StateExecutor.Implementation
{
    class InsertJobState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertJobState));
       
        #region local constants
        private static readonly string TYPE_JOB = "Job";
        private static readonly string TYPE_TASK = "Task";

        private static readonly string TASK_PATTERN_GOOGLE = "GOOGLE";
        private static readonly string TASK_PATTERN_EC2 = "EC2";
        private static readonly string TASK_PATTERN_AMAZON = "AMAZON";
        private static readonly string TASK_TRIGGER_MONTHLY = "MONTHLYTRIGGER";

        private static readonly string[] dayNames = new string[7] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

        private static readonly string SCHED_DESC_EVERYDAY = "Everyday";
        private static readonly string SCHED_DESC_FIRST_DAY_OF_MONTH = "First day of every month";
        private static readonly string SCHED_DESC_LAST_DAY_OF_MONTH = "Last day of every month";
        private static readonly string SCHED_DESC_EVERY_MONTH = "of every month";
        private static readonly string SCHED_DESC_EVERY_WEEK = "of every week";
        private static readonly string SCHED_DESC_DAY = "Day";
        private static readonly string SCHED_DESC_OTHER = "Other";

        private static readonly string SCHED_DESC_PATTERN_AM = "AM ";
        private static readonly string SCHED_DESC_PATTERN_PM = "PM ";
        private static readonly string SCHED_DESC_PATTERN_STARTING = ", starting ";
        private static readonly string SCHED_DESC_PATTERN_EVERY_DAY = "EVERY DAY";
        private static readonly string SCHED_DESC_PATTERN_EVERY_DAY_OF_WEEK = "EVERY EVERY DAY OF EVERY WEEK";
        private static readonly string SCHED_DESC_PATTERN_ON = "ON ";
        private static readonly string SCHED_DESC_PATTERN_EVERY = "EVERY ";

        private static readonly int JOB_FREQ_TYPE_DAILY = 4;
        private static readonly int JOB_FREQ_TYPE_WEEKLY = 8;
        private static readonly int JOB_FREQ_TYPE_MONTHLY = 16;
        private static readonly int JOB_FREQ_TYPE_MONTHLY_RELATIVE = 32;

        private static readonly int JOB_FREQ_RECURRENCE_TYPE_EVERY_ONE_PERIOD = 1;
        #endregion local constants
        
               
        protected override int Run()
        {
            int returnStatus = 0;
            
            IDataHandler dh = DataHandler.Instance;
            StringBuilder processedMsg = null;
            try
            {

                DeleteJobs(dh);

                DataTable dtTaskAndJob = DataModelHandler.MakeJobTable();
                AddTasksToTable(dtTaskAndJob);
                AddJobsToTable(dh, dtTaskAndJob);

                #region insert to db

                long insertCount = dh.InsertBulkData(dtTaskAndJob);
               
                processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
                #endregion insert to db


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                returnStatus = -1;
            }

            return returnStatus;
        }

        
        private static void AddRow(DataTable dtTaskAndJob, Task task)
        {
            if (!task.Name.ToUpper().Contains(TASK_PATTERN_GOOGLE) && !task.Name.ToUpper().Contains(TASK_PATTERN_EC2) && !task.Name.ToUpper().Contains(TASK_PATTERN_AMAZON))
            {

                DataRow drTask = dtTaskAndJob.NewRow();
                drTask[CoreConstants.DBCOLUMN_TYPE] = TYPE_TASK;
                drTask[CoreConstants.DBCOLUMN_NAME] = task.Name;
                log.Debug(task.Name);

                Trigger trg = task.Definition.Triggers.First();
                drTask[CoreConstants.DBCOLUMN_DESC] = trg.ToString();
                log.Debug(drTask[CoreConstants.DBCOLUMN_DESC]);

                //drTask[CoreConstants.DBCOLUMN_AT] = trg.StartBoundary.ToShortTimeString();

                string timeStr = trg.StartBoundary.ToShortTimeString();
                if (timeStr.Length == 7)
                {
                    timeStr = "0" + timeStr;
                }
                drTask[CoreConstants.DBCOLUMN_AT] = timeStr;
                drTask[CoreConstants.DBCOLUMN_ON] = GetTaskScheduleDesc(trg);
                if (task.Enabled)
                {
                    drTask[CoreConstants.DBCOLUMN_ENABLED] = CoreConstants.CXC_INDICATOR_JOB_ENABLED_YES;
                }
                else
                {
                    drTask[CoreConstants.DBCOLUMN_ENABLED] = CoreConstants.CXC_INDICATOR_JOB_ENABLED_NO;
                }

               
              
                string action = null;
                Microsoft.Win32.TaskScheduler.Action act = task.Definition.Actions.First();
                log.Debug(act.ToString());
                string actionName=act.ToString();
                int indexOfRedirectPosition = actionName.IndexOf(">");
                if (indexOfRedirectPosition>0)
                {
                    actionName = actionName.Substring(0, indexOfRedirectPosition).Trim();
                }
                int indexOfSwitchPosition = actionName.IndexOf("/");
                if (indexOfSwitchPosition > 0)
                {
                    actionName = actionName.Substring(0, indexOfSwitchPosition).Trim();
                }

                FileInfo fi = new FileInfo(actionName);
                action = fi.Name;

 
                 
                drTask[CoreConstants.DBCOLUMN_COMMAND] = action;
                dtTaskAndJob.Rows.Add(drTask);
            }
        }


        private static void AddRow(DataTable dtTaskAndJob, DataRow drJob)
        {

            DataRow drTask = dtTaskAndJob.NewRow();
            drTask[CoreConstants.DBCOLUMN_TYPE] = TYPE_JOB;
            drTask[CoreConstants.DBCOLUMN_NAME] = drJob[CoreConstants.DBCOLUMN_NAME];
            log.Debug(drJob[CoreConstants.DBCOLUMN_NAME]);

            int freqType = Helper.GetIntValue(drJob, CoreConstants.DBCOLUMN_DESC_FREQUENCY_TYPE);
            int freqInterval = Helper.GetIntValue(drJob, CoreConstants.DBCOLUMN_DESC_FREQUENCY_INTERVAL);
            int freqRelativeInterval = Helper.GetIntValue(drJob, CoreConstants.DBCOLUMN_DESC_FREQUENCY_RELATIVE_INTERVAL);
            int freqRecurrenceFactor = Helper.GetIntValue(drJob, CoreConstants.DBCOLUMN_DESC_FREQUENCY_RECURRENCE_FACTOR);
            drTask[CoreConstants.DBCOLUMN_ON] = GetJobScheduleDesc(freqType, freqInterval, freqRelativeInterval, freqRecurrenceFactor);

            StringBuilder scheduleDesc = new StringBuilder(freqType.ToString());
            scheduleDesc.Append(":").Append(freqInterval).Append(":").Append(freqRelativeInterval).Append(":").Append(freqRecurrenceFactor);
            drTask[CoreConstants.DBCOLUMN_DESC] = scheduleDesc.ToString();
            log.Debug(drTask[CoreConstants.DBCOLUMN_DESC]);

            string timeStr = Helper.GetStringValue(drJob, CoreConstants.DBCOLUMN_AT);

            drTask[CoreConstants.DBCOLUMN_AT] = timeStr;

          

            int isEnabled = Helper.GetIntValue(drJob, CoreConstants.DBCOLUMN_ENABLED);
            if (isEnabled == CoreConstants.SQL_INDICATOR_JOB_ENABLED_YES)
            {
                drTask[CoreConstants.DBCOLUMN_ENABLED] = CoreConstants.CXC_INDICATOR_JOB_ENABLED_YES;
            }
            else
            {
                drTask[CoreConstants.DBCOLUMN_ENABLED] = CoreConstants.CXC_INDICATOR_JOB_ENABLED_NO;
            }

            dtTaskAndJob.Rows.Add(drTask);

        }


        private static string ConvertIntToBinaryString(int n)
        {
            char[] b = new char[32];
            int pos = 31;
            int i = 0;

            while (i < 32)
            {
                if ((n & (1 << i)) != 0)
                {
                    b[pos] = '1';
                }
                else
                {
                    b[pos] = '0';
                }
                pos--;
                i++;
            }
            return new string(b);
        }


        private static string GetTaskScheduleDesc(Trigger trg)
        {
            string schedDesc = trg.ToString();
                       

            if (trg.GetType().Name.ToString().ToUpper().Equals(TASK_TRIGGER_MONTHLY))
            {
                MonthlyTrigger monthlyTrg = (MonthlyTrigger)trg;
                if (monthlyTrg.DaysOfMonth.Length > 0 && monthlyTrg.DaysOfMonth[0] == 1)
                {
                    schedDesc = SCHED_DESC_FIRST_DAY_OF_MONTH;
                }

                if (monthlyTrg.RunOnLastDayOfMonth)
                {
                    schedDesc = SCHED_DESC_LAST_DAY_OF_MONTH;
                }
            }

            int indexOfAMPM = schedDesc.IndexOf(SCHED_DESC_PATTERN_AM);
            if (indexOfAMPM < 0)
            {
                indexOfAMPM = schedDesc.IndexOf(SCHED_DESC_PATTERN_PM);
            }
            if (indexOfAMPM > 0)
            {
                schedDesc = schedDesc.Substring(indexOfAMPM + 3);
            }


            int indexOfStarting = schedDesc.IndexOf(SCHED_DESC_PATTERN_STARTING);
            if (indexOfStarting > 0)
            {
                schedDesc = schedDesc.Substring(0, indexOfStarting);
            }


            if (schedDesc.ToUpper().Equals(SCHED_DESC_PATTERN_EVERY_DAY) || schedDesc.ToUpper().Equals(SCHED_DESC_PATTERN_EVERY_DAY_OF_WEEK))
            {
                schedDesc = SCHED_DESC_EVERYDAY;
            }


            if (schedDesc.ToUpper().StartsWith(SCHED_DESC_PATTERN_ON))
            {
                schedDesc = schedDesc.Substring(3);
            }


            if (schedDesc.ToUpper().StartsWith(SCHED_DESC_PATTERN_EVERY))
            {
                schedDesc = schedDesc.Substring(6);
            }

            schedDesc = new StringBuilder(schedDesc.Substring(0, 1).ToUpper()).Append(schedDesc.Substring(1)).ToString();
            
            return schedDesc;
        }


        private static string GetJobScheduleDesc(int freqType, int freqInterval, int freqRelativeInterval, int freqRecurrenceFactor)
        {
            StringBuilder scheduleDesc = new StringBuilder(SCHED_DESC_OTHER);

            #region daily
            if (freqType == JOB_FREQ_TYPE_DAILY)
            {
                if (freqInterval == 1)
                {
                    scheduleDesc = new StringBuilder(SCHED_DESC_EVERYDAY);
                }
            }
            #endregion daily


            #region weekly
            if (freqType == JOB_FREQ_TYPE_WEEKLY)
            {

                if (freqRecurrenceFactor == JOB_FREQ_RECURRENCE_TYPE_EVERY_ONE_PERIOD) // every 1 week
                {
                    if (freqInterval >= 1 && freqInterval <= 127)
                    {
                        string freqIntervalStr = ConvertIntToBinaryString(freqInterval);
                        scheduleDesc = new StringBuilder();
                        bool isFirst = true;
                        for (int j = 0, i = freqIntervalStr.Length - 1; i > freqIntervalStr.Length - 7; i--, j++)
                        {
                            if (freqIntervalStr[i] == '1')
                            {
                                if (!isFirst)
                                {
                                    scheduleDesc.Append(", ");
                                }

                                scheduleDesc.Append(dayNames[j]);
                                isFirst = false;
                            }

                        }
                        scheduleDesc.Append(" ").Append(SCHED_DESC_EVERY_WEEK);

                    }
                }
            }
            #endregion weekly


            #region monthly
            if (freqType == JOB_FREQ_TYPE_MONTHLY)
            {
                if (freqRecurrenceFactor == JOB_FREQ_RECURRENCE_TYPE_EVERY_ONE_PERIOD) // every 1 month
                {
                    if (freqInterval >= 1 && freqInterval <= 31)
                    {
                        scheduleDesc = new StringBuilder(SCHED_DESC_DAY).Append(" ").Append(freqInterval).Append(" ").Append(SCHED_DESC_EVERY_MONTH);
                    }
                }
            }
            #endregion monthly


            #region monthly relative
            if (freqType == JOB_FREQ_TYPE_MONTHLY_RELATIVE)
            {
                if (freqRecurrenceFactor == JOB_FREQ_RECURRENCE_TYPE_EVERY_ONE_PERIOD)  // every 1 month
                {
                    if (freqRelativeInterval == 1)
                    {
                        scheduleDesc = new StringBuilder(SCHED_DESC_FIRST_DAY_OF_MONTH);
                    }
                    else if (freqRelativeInterval == 16)
                    {
                        scheduleDesc = new StringBuilder(SCHED_DESC_LAST_DAY_OF_MONTH);
                    }
                }
            }
            #endregion monthly relative


            return scheduleDesc.ToString();
        }


        private static void AddTasksToTable(DataTable dtTaskAndJob)
        {
            using (TaskService ts = new TaskService())
            {
                TaskFolder tf = ts.RootFolder;

                StringBuilder processedMsg = new StringBuilder("No. of Windows Tasks: ").Append(tf.Tasks.Count);
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());

                foreach (Task task in tf.Tasks)
                {
                    log.Debug("Task Name: " + task.Name);
                    AddRow(dtTaskAndJob, task);
                }
            }
        }


        private static void AddJobsToTable(IDataHandler dh, DataTable dtTaskAndJob)
        {
            string dbName = DBConfig.Decrypt(DBConfig.GetDBParam(CXCDataAccess.Constants.DB_PARAM_NAME));

            DataTable dtJob = dh.GetDataTable(SQLSource.GetSqlForJobs(dbName));
            int jobCount = 0;
            if (dtJob != null)
            {
                jobCount = dtJob.Rows.Count;
            }
                        

            StringBuilder processedMsg = new StringBuilder("No. of SqlServer Jobs: ").Append(jobCount);
            Console.WriteLine(processedMsg.ToString());
            log.Info(processedMsg.ToString());

            if (dtJob != null)
            {
                foreach (DataRow drJob in dtJob.Rows)
                {
                    AddRow(dtTaskAndJob, drJob);
                }
            }
        }

        
        private static void DeleteJobs(IDataHandler dh)
        {

            int deleteRecordCount = dh.UpdateData(SQLSource.GetSqlToDeleteJobs());
        
            StringBuilder processedMsg = new StringBuilder("No. of rows deleted from Jobs table = ").Append(deleteRecordCount);
            Console.WriteLine(processedMsg.ToString());
            log.Info(processedMsg.ToString());


        }
    }
}
