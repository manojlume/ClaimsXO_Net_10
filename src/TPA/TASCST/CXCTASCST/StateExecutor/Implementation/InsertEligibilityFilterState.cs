using System.Data;
using log4net;


namespace CXC.TASCST.StateExecutor.Implementation
{
    public class InsertEligibilityFilterState : CXC.PayFlex.StateExecutor.Implementation.InsertEligibilityFilterState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));
             
        protected override void SetEligibilityDates(DataRow drFilter)
        {
            //Intentionally left blank
        }
    }
}
