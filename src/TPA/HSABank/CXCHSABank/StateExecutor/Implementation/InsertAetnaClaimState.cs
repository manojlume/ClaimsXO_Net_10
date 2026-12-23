using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertAetnaClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementType(drClaim, HSABank_Constants.CLAIM_INDICATOR_FOR_AETNA_REIMBURSEMENT_TYPE_ADJUSTMENT);
            SetServiceType(drClaim);
            RemoveLeadingZeroFromEmployeeSSNInClaim(drClaim);
        }


        private static void SetServiceType(DataRow drClaim)
        {
            //set Service Type
            string claimCategory = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_1]);
            string servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            if (String.Compare(claimCategory, HSABank_Constants.CLAIM_INDICATOR_FOR_AETNA_SERVCICETYPE_DENTAL, true) == 0)
                {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = servicetype;
        }


        private static void RemoveLeadingZeroFromEmployeeSSNInClaim(DataRow drClaim)
        {
            //remove leading zero from Employee SSN
            string payorId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID);
            if (!String.IsNullOrEmpty(payorId))
            {
                if (payorId.Length == 10 && payorId.StartsWith("0"))
                {
                    drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = payorId[1..];
                }
            }
        }
    }
}
