using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertMVPMedicalClaimState : InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SeparateOutClaimNumberInfo(drClaim);
            SetReimbursementType(drClaim);
        }

        private static void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            // setting claimNumber as first 10 chars of claimId
            string claimId = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimId.Substring(0, 10);

            // setting adjustmentType as 11th, 12th and 13th char (if any) of claimId
            if (claimId.Length > 12)
            {
                drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = claimId.Substring(10, 3);
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = claimId.Substring(10, 2);
            }

        }

        private static void SetReimbursementType(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (String.Equals(adjustmentType, GDI_Constants.CLAIM_INDICATOR_FOR_MVP_MEDICAL_CLAIM_REIMBURSEMENT_TYPE_NEW))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            }
            else if (String.Equals(adjustmentType.Substring(2), GDI_Constants.CLAIM_INDICATOR_FOR_MVP_MEDICAL_CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }

        }

    }
}
