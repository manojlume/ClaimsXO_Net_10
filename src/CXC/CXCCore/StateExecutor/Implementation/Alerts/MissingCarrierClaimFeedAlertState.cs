using System;
using CXCCore.Enterprise.Implementation;
using CXCCore.Utility;

namespace CXCCore.StateExecutor.Implementation.Alerts
{
    class MissingCarrierClaimFeedAlertState: AlertState
    {


        protected override SqlWithParameters GetExpectedCarrierFeedsSql(DateTime crossoverDate)
        {
            return SQLSource.GetExpectedCarrierFeedsSql(tpaId, carrierId, crossoverDate, serviceType, ein);
        }


        protected override SqlWithParameters GetMissingCarrierFeedsSql(DateTime crossoverDate)
        {
            return SQLSource.GetMissingCarrierFeedsSql(tpaId, carrierId, crossoverDate, serviceType, ein);
        }
               
    }
}
