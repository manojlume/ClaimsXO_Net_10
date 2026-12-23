using CXC.GDIST.Utility;
using CXCCore.Enterprise.Implementation;
using log4net;

namespace CXC.GDIST.StateExecutor.Implementation
{

    public class GenerateSubstantiatedTransactionsState : CXC.PayFlex.StateExecutor.Implementation.GenerateSubstantiatedTransactionsState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateSubstantiatedTransactionsState));


        protected override SqlWithParameters GetSelectSql()
        {
            return GDIST_SQLSource.GenSelectSqlForSubstantiatedTransactionsState(tpaId);
        }

    }
}
