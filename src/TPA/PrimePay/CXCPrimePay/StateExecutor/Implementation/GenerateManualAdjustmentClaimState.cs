using CXC.PrimePay.Utility;
using CXCCore.Enterprise.Implementation;
using log4net;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    class GenerateManualAdjustmentClaimState : CXC.PrimePay.StateExecutor.Implementation.GenerateManualClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualAdjustmentClaimState));
        
        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = PrimePay_SQLSource.GenSelectSqlForManualAdjustmentClaims(this.LifeCycle.TPAId);
            return sqlWithParameters;
        }

        
    }
}
