using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using CXCDataAccess.Source.Interface;
using CXCScheduler.Model;
using CXCScheduler.Source.Interface;
using log4net;
using log4net.Config;

namespace CXCScheduler.Source.Implementation
{
    public class ScheduleHandler
    {
        private IScheduleData scheduleData;
        private IDataAccessor dataAccessor;

        private readonly int scheduleThreadSleepTime;

        private static readonly ILog log = LogManager.GetLogger(typeof(ScheduleHandler));

        public ScheduleHandler(int schedulePollTime)
        {
            scheduleThreadSleepTime = schedulePollTime * 1000;
        }
        public IDataAccessor DataAccessor
        {
            set { this.dataAccessor = value; }
        }

        public ICollection<Schedule> getSchedules()
        {
            return scheduleData.get();
        }

        public ICollection<Schedule> getSchedulesForToday()
        {
            ICollection<Schedule> activeSchedules = new HashSet<Schedule>();
            ICollection<Schedule> scheduleListForToday = new HashSet<Schedule>();

            DayOfWeek thisDayOfWeek = DateTime.Now.DayOfWeek;

            activeSchedules = this.getSchedules();

            foreach(Schedule schedule in activeSchedules)
            {
                if (isScheduleValidForToday(thisDayOfWeek, schedule.DaysOfWeek))
                    scheduleListForToday.Add(schedule);
            }

            return scheduleListForToday;
        }

        public void clearSchedules()
        {
            scheduleData.clear();
        }

        public void start()
        {
            scheduleData = new ScheduleData();

            Thread scheduleThread = new Thread(new ThreadStart(RefreshSchedule));
            scheduleThread.Start();
        }

        private void RefreshSchedule()
        {
            while (true)
            {
                scheduleData.populate(dataAccessor);

                log.Debug("Schedule polling Thread is going to sleep : " + DateTime.Now);
                Thread.Sleep(scheduleThreadSleepTime);
                log.Debug("Schedule polling Thread is going to work : " + DateTime.Now);
            }
        }

        private bool isScheduleValidForToday(DayOfWeek thisDayOfWeek, String daysOfWeek)
        {
            bool isValidForToday = false;

            string[] weekDays = daysOfWeek.Split(',');

            foreach (String weekDay in weekDays)
            {
                if (!String.IsNullOrEmpty(weekDay))
                {
                    if (thisDayOfWeek == (DayOfWeek)Int32.Parse(weekDay))
                    {
                        isValidForToday = true;
                        break;
                    }
                }
            }


            return isValidForToday;
        }

    }
}
