using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CXCDataAccess.Source.Interface;
using CXCScheduler.Model;
using CXCScheduler.Source.Interface;

namespace CXCScheduler.Source.Implementation
{
    public class ScheduleData : IScheduleData
    {
        private readonly ICollection<Schedule> scheduleList = new HashSet<Schedule>();

        public void populate(IDataAccessor dataAccessor)
        {
            string sqlQuery = "Select * from Schedule where Active = 'Y'";
            Dictionary<int, Hashtable> scheduleDBdata = (Dictionary<int, Hashtable>) dataAccessor.GetData(sqlQuery, null);

            foreach (int thisRow in scheduleDBdata.Keys)
            {
                Hashtable tableRowData = (Hashtable)scheduleDBdata[thisRow];

                string thisScheduleId = tableRowData["ScheduleId"].ToString();
                Schedule newSchedule = new Schedule(thisScheduleId, 
                    tableRowData["FileTypeId"].ToString(),
                    tableRowData["DayOfWeek"].ToString());

                scheduleList.Add(newSchedule);

            }
        }

        public bool refresh()
        {
            bool hasSucceeded = true;

            return hasSucceeded;
        }

        public int updateDB(IDataAccessor dataAccessor,  String updateSQL)
        {
            return dataAccessor.UpdateData(updateSQL, null);
        }

        public ICollection<Schedule> get()
        {
            return scheduleList;
        }

        public void clear()
        {
            scheduleList.Clear();
        }
    }
}
