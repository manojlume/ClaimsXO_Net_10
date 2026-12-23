using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertModaHealthClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //Note: For ModaHealth, there will be only New claims. We will not receive any Reversals or Adjustments.
            base.MassageClaimBeforeInsert(drClaim);
        }

    }
}
