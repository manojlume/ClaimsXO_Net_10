using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertMedicaClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementType(drClaim, HSABank_Constants.CLAIM_INDICATOR_FOR_MEDICA_REIMBURSEMENT_TYPE_ADJUSTMENT);
        }

    }
}
