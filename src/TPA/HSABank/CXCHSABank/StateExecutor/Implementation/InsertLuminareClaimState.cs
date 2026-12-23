using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertLuminareClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //Note: For Luminare, there will only New claims. We will not receive any Reversals or Adjustments.
            base.MassageClaimBeforeInsert(drClaim);
            SetServiceType(drClaim);
        }

        private static void SetServiceType(DataRow drClaim)
        {
            // Determine Service Type
            string claimType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;

            if (String.Compare(claimType, HSABank_Constants.CLAIM_INDICATOR_FOR_LUMINARE_SERVICETYPE_DENTAL, true) == 0)
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
            else if (String.Compare(claimType, HSABank_Constants.CLAIM_INDICATOR_FOR_LUMINARE_SERVICETYPE_VISION, true) == 0)
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_VISION;
            }

            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        }
    }
}
