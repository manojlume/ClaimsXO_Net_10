using CXCCore;
using CXCCore.StateExecutor.Implementation;
using log4net;
using System.Data;


namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertEligibilityFilterState : InsertFilterState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));

       
        protected override void MassageFilterBeforeInsert(DataRow drFilter)
        {
            drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = drFilter[CoreConstants.DBCOLUMN_RUN_OUT_DATE];
            drFilter[CoreConstants.DBCOLUMN_EIN] = HSABank_Constants.CLAIM_DEFAULT_EIN;
        }

               
    }
}
