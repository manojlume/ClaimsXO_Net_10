using CXC.ABG.Utility;
using CXCCore.Enterprise.Implementation;
using log4net;

namespace CXC.ABG.StateExecutor.Implementation
{
    class GenerateManualAdjustmentClaimState : CXC.ABG.StateExecutor.Implementation.GenerateManualClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualAdjustmentClaimState));
        
        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = ABG_SQLSource.GenSelectSqlForManualAdjustmentClaims(this.LifeCycle.TPAId);
            return sqlWithParameters;
        }

        
    }
}
