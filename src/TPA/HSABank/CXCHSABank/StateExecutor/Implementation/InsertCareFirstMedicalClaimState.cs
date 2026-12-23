using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertCareFirstMedicalClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //Note: For CareFirstMedical, there will only New claims. We will not receive any Reversals or Adjustments
            base.MassageClaimBeforeInsert(drClaim);
            SetChannel(drClaim);
        }

        private static void SetChannel(DataRow drClaim)
        {
            // Determine Channel
            string transactionCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string channel = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;

            if (String.Compare(transactionCode, HSABank_Constants.CLAIM_INDICATOR_FOR_CAREFIRST_CHANNEL_PHARMA, true) == 0)
            {
                channel = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            else if (String.Compare(transactionCode, HSABank_Constants.CLAIM_INDICATOR_FOR_CAREFIRST_CHANNEL_DENTAL, true) == 0)
            {
                channel = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
            else if (String.Compare(transactionCode, HSABank_Constants.CLAIM_INDICATOR_FOR_CAREFIRST_CHANNEL_VISION, true) == 0)
            {
                channel = ClaimConstants.CLAIM_SERVICE_TYPE_VISION;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = channel;
        }
    }
}
