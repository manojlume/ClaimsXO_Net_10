using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CXCScheduler.Model
{
    public class Schedule
    {
        private readonly string id;
        private readonly string fileTypeId;
        private readonly string dayOfWeek;

        public Schedule(string id, string fileTypeId, string daysOfWeek)
        {
            this.id = id;
            this.fileTypeId = fileTypeId;
            this.dayOfWeek = daysOfWeek;
        }

        public string Id
        {
            get { return this.id; }
        }

        public string FileTypeId
        {
            get { return this.fileTypeId; }
        }

        public string DaysOfWeek
        {
            get { return this.dayOfWeek; }
        }

 
    }
}
