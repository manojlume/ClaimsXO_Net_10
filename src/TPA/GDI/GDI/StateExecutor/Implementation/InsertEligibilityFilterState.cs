using System.Data;
using CXCCore;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;


namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertEligibilityFilterState : InsertFilterState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));

       
        protected override void MassageFilterBeforeInsert(DataRow drFilter)
        {
            string dependantName = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_USER_DEFINED_1);

            drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_1] = Helper.Encrypt(dependantName);
        }

               
    }
}
