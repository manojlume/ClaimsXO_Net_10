using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertDeltaDentalKSClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetServiceType(drClaim);
            SetReimbursementType(drClaim, HSABank_Constants.CLAIM_INDICATOR_FOR_DELTADENTALKS_REIMBURSEMENT_TYPE_ADJUSTMENT);

        }

        private static void SetServiceType(DataRow drClaim)
        {
            string serviceTypeCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string serviceType = null;

            if (String.Compare(serviceTypeCode, HSABank_Constants.CLAIM_INDICATOR_FOR_DELTADENTALKS_SERVICE_TYPE_DENTAL, true) == 0)
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
            else if (String.Compare(serviceTypeCode, HSABank_Constants.CLAIM_INDICATOR_FOR_DELTADENTALKS_SERVICE_TYPE_VISION, true) == 0)
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_VISION;
            }

            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;

        }
    }
}
