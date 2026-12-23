using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertBCBSMNMedicalClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementTypeForBCBSMN(drClaim);
        }

        private static void SetReimbursementTypeForBCBSMN(DataRow drClaim)
        {
            string processStatusCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (string.Equals(processStatusCode, HSABank_Constants.CLAIM_INDICATOR_FOR_BCBSMN_REIMBURSEMENT_TYPE_REVERSAL, StringComparison.OrdinalIgnoreCase))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (string.Equals(processStatusCode, HSABank_Constants.CLAIM_INDICATOR_FOR_BCBSMN_REIMBURSEMENT_TYPE_ADJUSTMENT, StringComparison.OrdinalIgnoreCase))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }

        }

    }
}
