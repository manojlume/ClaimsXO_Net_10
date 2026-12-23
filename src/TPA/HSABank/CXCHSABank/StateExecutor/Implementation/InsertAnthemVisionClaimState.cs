using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertAnthemVisionClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementTypeForAnthem(drClaim);
            SetServiceType(drClaim);
        }

        private static void SetReimbursementTypeForAnthem(DataRow drClaim)
        {
            string adjustmentIndicator = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (String.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, true) != 0)
            {
                if (string.Equals(adjustmentIndicator, HSABank_Constants.CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENT_TYPE_REVERSAL, StringComparison.OrdinalIgnoreCase))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
                else if (string.Equals(adjustmentIndicator, HSABank_Constants.CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENT_TYPE_ADJUSTMENT, StringComparison.OrdinalIgnoreCase))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
                else if (string.Equals(adjustmentIndicator, HSABank_Constants.CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENT_TYPE_DENIED, StringComparison.OrdinalIgnoreCase))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                }

            }

        }


        private static void SetServiceType(DataRow drClaim)
        {
            string claimType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE]);
            string servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_VISION;

            if (String.Compare(claimType, HSABank_Constants.CLAIM_INDICATOR_FOR_ANTHEM_SERVICE_TYPE_DENTAL, true) == 0)
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }

            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = servicetype;

        }


    }
}
