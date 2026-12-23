using System;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;

namespace CXCCore.StateExecutor.Implementation
{
    class ResetScheduleState : LifeCycleStateExecutor
    {
        protected override int Run()
        {
            int resetScheduleStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            string scheduleId = this.LifeCycle.EntryPoint;

            try
            {
                int updateCount = dh.UpdateData(SQLSource.UpdateSqlForScheduleReset(scheduleId));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                resetScheduleStatus = -1;
            }

            return resetScheduleStatus;
        }
    }
}
