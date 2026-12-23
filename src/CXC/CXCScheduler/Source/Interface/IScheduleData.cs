using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CXCDataAccess.Source.Interface;
using CXCScheduler.Model;

namespace CXCScheduler.Source.Interface
{
    public interface IScheduleData
    {
        void populate(IDataAccessor dataAccessor);

        bool refresh();

        int updateDB(IDataAccessor dataAccessor, String updateSQL);

        ICollection<Schedule> get();

        void clear();
    }
}
