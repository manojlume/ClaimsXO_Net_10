using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertBCBSRIMedicalClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementTypeForBCBSRI(drClaim);
        }

        private static void SetReimbursementTypeForBCBSRI(DataRow drClaim)
        {
            string claimStatus = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (String.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, true) != 0)
            {
                if (string.Equals(claimStatus, HSABank_Constants.CLAIM_INDICATOR_FOR_BCBSRI_CLAIM_STATUS_ADJUSTMENT, StringComparison.OrdinalIgnoreCase))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
                else if (string.Equals(claimStatus, HSABank_Constants.CLAIM_INDICATOR_FOR_BCBSRI_CLAIM_STATUS_PAID, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(claimStatus, HSABank_Constants.CLAIM_INDICATOR_FOR_BCBSRI_CLAIM_STATUS_DENIED, StringComparison.OrdinalIgnoreCase))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                }
            }
        }
    }
}
