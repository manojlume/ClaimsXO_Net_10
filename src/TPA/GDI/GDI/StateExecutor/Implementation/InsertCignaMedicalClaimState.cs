using CXCCore;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using System;
using System.Data;
using System.Linq;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertCignaMedicalClaimState : InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetServiceType(drClaim);
        }

        private static void SetServiceType(DataRow drClaim)
        {
            string coverageCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string servicetype;

            if (String.Compare(coverageCode, GDI_Constants.CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_MEDICAL, true) == 0 || String.Compare(coverageCode, GDI_Constants.CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_VISION, true) == 0)
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            }
            else if (String.Compare(coverageCode, GDI_Constants.CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_PHARMACY, true) == 0)
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            else
            {
                string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                throw new CXCInvalidChannelException(new CXCExceptionContext { Channel = coverageCode, ClaimNumber = claimNumber });
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = servicetype;
        }
    }
}
