using CXC.PayFlex;
using CXCCore;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.HQY.StateExecutor.Implementation
{
    class InsertEligibilityFilterState : CXC.PayFlex.StateExecutor.Implementation.InsertEligibilityFilterState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));
        protected override void SetSubscriberSSN(DataRow drFilter)
        {
            drFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_SSN] = drFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_ID];
        }
    }
}
