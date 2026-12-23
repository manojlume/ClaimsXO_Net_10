using CXC.HSABank.Utility;
using CXCCore.Enterprise.Implementation;

namespace CXC.HSABank.StateExecutor.Implementation
{
    public class UpdateMetricState : CXCCore.StateExecutor.Implementation.UpdateMetricState
    {
         
        protected override SqlWithParameters GenSelectSqlForCountMetricsData()
        {
            return HSABank_SQLSource.GenSelectSqlForCountMetricsData(this.LifeCycle.TPAId);

        }

    }
}
