using System;
using CXCCore.Model;
using log4net;


namespace CXCCore.StateExecutor.Implementation
{
    public abstract class LifeCycleStateExecutor
    {
        protected string fileInstanceId;
        protected string fileTypeId;
        private LifeCycle lifeCycle;

        private static readonly ILog log = LogManager.GetLogger(typeof(LifeCycleStateExecutor));

        public string FileInstanceId
        {
            set { this.fileInstanceId = value; }
        }

        public string FileTypeId
        {
            set { this.fileTypeId = value; }
        }

        public LifeCycle LifeCycle
        {
            set { this.lifeCycle = value; }
            get { return this.lifeCycle; }
        }

        public int ExecuteState()
        {
            // -1 - Failed
            // 0 - Success
            // 1 - Early
            // 2 - Expired
            int returnStatus = 0;

            log.Debug("Time Now: " + DateTime.Now);
            Console.WriteLine(DateTime.Now + ": " + lifeCycle.Id + " to run between " + lifeCycle.StartTime.TimeOfDay + " & " + lifeCycle.EndTime.TimeOfDay);
            log.Debug("Lifecycle Start & End time: " + lifeCycle.StartTime.TimeOfDay + " & " + lifeCycle.EndTime.TimeOfDay);

            if (DateTime.Now.TimeOfDay >= lifeCycle.StartTime.TimeOfDay
                && DateTime.Now.TimeOfDay < lifeCycle.EndTime.TimeOfDay)
            {
                returnStatus = Run();
            }
            else if (DateTime.Now.TimeOfDay >= lifeCycle.EndTime.TimeOfDay)
            {
                returnStatus = 2;
            }
            else if (DateTime.Now.TimeOfDay < lifeCycle.StartTime.TimeOfDay)
            {
                returnStatus = 1;
            }

            return returnStatus;
        }


        public int ExecuteStateNow()
        {
            int returnStatus=Run();
            return returnStatus;
        }

        public virtual void InitFromConfig()
        {
        }

        protected abstract int Run();
    }
}
