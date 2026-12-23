using CXCCore;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using System;
using System.Data;
using System.Linq;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertCignaClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetServiceType(drClaim);
            SetServiceLineNumber(drClaim);
        }

        private static void SetServiceLineNumber(DataRow drClaim)
        {
            //This method is applicable only for Cigna Dental feed.
            //It truncates the first 14 zeros from the 18-character Line Number field & retaining only the last 4 digits.
            string serviceLineNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER);

            if (!string.IsNullOrEmpty(serviceLineNumber) && serviceLineNumber.Length == 18)
            {
                serviceLineNumber = serviceLineNumber.Substring(14, 4);
            }

            drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = serviceLineNumber;
        }


        private static void SetServiceType(DataRow drClaim)
        {
            string coverageCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string servicetype;
            
            if (String.Compare(coverageCode, HSABank_Constants.CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_MEDICAL, true) == 0 || String.Compare(coverageCode, HSABank_Constants.CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_VISION, true) == 0)
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            }
            else if (String.Compare(coverageCode, HSABank_Constants.CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_PHARMACY, true) == 0)
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            else if (String.Compare(coverageCode, HSABank_Constants.CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_ORTHODONTIA, true) == 0 || String.Compare(coverageCode, HSABank_Constants.CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_DETAL, true) == 0)
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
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
