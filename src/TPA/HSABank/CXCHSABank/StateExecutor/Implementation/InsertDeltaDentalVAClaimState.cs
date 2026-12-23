using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertDeltaDentalVAClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementType(drClaim, HSABank_Constants.CLAIM_INDICATOR_FOR_DELTADENTALVA_REIMBURSEMENT_TYPE_ADJUSTMENT);
        }

    }
}
