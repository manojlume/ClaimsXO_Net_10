using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using CXCDataAccess.Source.Implementation;
using CXCDataAccess.Source.Interface;
using CXCEngine.Enterprise.Implementation;
using CXCEngine.Enterprise.Interface;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using CXCScheduler.Model;
using CXCScheduler.Source.Implementation;
using log4net;
using log4net.Config;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace CXCEngine
{
    public static class core
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(core));

        private static int karmaThreadSleepTime = 60;
        private static int schedulerThreadSleepTime = 60;
        private static int mainThreadSleepTime = 60;
        private static readonly string KEY_ENV_NAME = "Env";
        private static readonly string KEY_SOLUTION_NAME = "SolutionName";

        public static int Main(string[] args)
        {
            InitLogger();
            InitCoreParams();

            mainThreadSleepTime = mainThreadSleepTime * 1000;


            if (args != null)
            {
                return core.Main2(args);

            }

            IDataAccessor dataAccessor = new DBDataAccessor();

            ScheduleHandler sh = new ScheduleHandler(schedulerThreadSleepTime);
            sh.DataAccessor = dataAccessor;
            sh.start();

            IDataHandler enterpriseDataHandler = DataHandler.Instance;
            enterpriseDataHandler.Init(dataAccessor);

            IFileLifeCycleData fileLifeCycleData = new FileLifeCycleData();

            fileLifeCycleData.Populate(dataAccessor);

            FileKarmaHandler fkh = new FileKarmaHandler(karmaThreadSleepTime);
            fkh.SetFileLifeCycleDefinition(fileLifeCycleData);
            fkh.Start();



            while (true)
            {
                fileLifeCycleData.PopulateLifecycleOverride(dataAccessor);

                ICollection<Schedule> scheduleDataList = sh.getSchedulesForToday();

                if (scheduleDataList.Count > 0)
                {
                    String scheduleCountMsg = "Have found Schedule count: " + scheduleDataList.Count + " at " + DateTime.Now.ToString();
                    Console.WriteLine(scheduleCountMsg);
                    log.Info(scheduleCountMsg);
                }

                foreach (Schedule schedule in scheduleDataList)
                {
                    fkh.AddSchedule(schedule);
                }

                sh.clearSchedules();

                log.Info("Main thread is going to Sleep: " + DateTime.Now);

                Thread.Sleep(mainThreadSleepTime);

                log.Info("Main thread is going to Work: " + DateTime.Now);

            }


        }




        private static int Main2(string[] args)
        {
            int resultStatus;
            FileKarmaHandler fkh = null;
            try
            {

                if (args == null || args.Length < 2)
                {
                    Console.WriteLine("Invalid Arguments");
                    return 0;
                }

                if (args.Length > 2 && args[2].ToUpper().Equals("DEBUG"))
                {
                    Console.WriteLine("Press Enter to continue");
                    Console.Read();
                }

                IDataAccessor dataAccessor = new DBDataAccessor();

                IDataHandler enterpriseDataHandler = DataHandler.Instance;
                enterpriseDataHandler.Init(dataAccessor);

                IFileLifeCycleData fileLifeCycleData = new FileLifeCycleData();
                fileLifeCycleData.Populate(dataAccessor);


                Schedule sch = new Schedule(args[0], args[1], "0,1,2,3,4,5,6");

                fkh = new FileKarmaHandler(karmaThreadSleepTime);
                fkh.SetFileLifeCycleDefinition(fileLifeCycleData);
                fkh.AddSchedule(sch);
            }
            catch (Exception ex)
            {
                LogAndSendEmailAlertForException(args, ex);
                return 1; //error
            }

            resultStatus = fkh.StartNow();
            if (resultStatus == -1)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }


        private static void InitCoreParams()
        {
            try
            {
                karmaThreadSleepTime = Int32.Parse(ParamReader.GetCoreParamValue("ThreadSleepTime", "LifeCycleStateInterval"));
                schedulerThreadSleepTime = Int32.Parse(ParamReader.GetCoreParamValue("ThreadSleepTime", "SchedulerPoll"));
                mainThreadSleepTime = Int32.Parse(ParamReader.GetCoreParamValue("ThreadSleepTime", "CoreSync"));
            }
            catch (Exception ex)
            {
                String errorMsg = "Error initializing Core Params.\n" + ex.Message;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                throw;
            }
        }


        private static void InitLogger()
        {
            try
            {
                XmlConfigurator.Configure(new System.IO.FileInfo("config\\cxclog.xml"));
            }
            catch (Exception ex)
            {
                String errorMsg = "Error initializing logger.\n" + ex.Message;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                throw;
            }
        }

        
        private static void LogAndSendEmailAlertForException(string[] args, Exception ex)
        {

            string typeName = ex.TargetSite.ReflectedType.FullName;

            StringBuilder errorMsg = new StringBuilder("Unable to run CXCEngine");
            if (args.Length > 0 && args[0] != null)
            {
                errorMsg.Append(" with args: ").Append(args[0].ToString());
                if (args.Length > 1 && args[1] != null)
                {
                    errorMsg.Append(" ").Append(args[1].ToString());
                }
                errorMsg.Append("\r\n");
            }


            errorMsg.Append("Error in ").Append(typeName).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
            if (ex is CXCException && ((CXCException)ex).ExceptionContext != null)
            {
                errorMsg.Append("\r\n").Append(((CXCException)ex).ExceptionContext.ToString());

            }
            if (ex.InnerException != null)
            {
                errorMsg.Append("\r\n").Append(ex.InnerException.Message).Append("\r\n").Append(ex.InnerException.StackTrace);

            }

            Console.WriteLine(errorMsg);
            log.Error(errorMsg);

            SendEmailAlertForException(errorMsg);
           
        }

        
        private static void SendEmailAlertForException(StringBuilder errorMsg)
        {
            ISet<string> toAddresses = ParamReader.GetStateParamValues(null, null, "EXCEPTION", "TO_ADDR");
            string subject = ParamReader.GetStateParamValue(null, null, "EXCEPTION", "SUBJECT");
            subject = String.Concat(subject, " CXCEngine");


            //reading env name from core params
            string subjectPrefix = GetEmailSubjectPrefix();
            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = String.Concat(subjectPrefix, ": ", subject);
            }

            StringBuilder body = errorMsg;
            body.Append(Environment.NewLine);
            body.Append("See log file for additional details...");

            IEmail email = new Email();
            email.subject(subject.ToString());
            email.bodyHtml = true;
            email.body(body.ToString());

            email.recipients(toAddresses);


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




