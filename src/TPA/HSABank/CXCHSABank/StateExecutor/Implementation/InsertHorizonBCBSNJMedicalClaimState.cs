using CXCCore;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertHorizonBCBSNJMedicalClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetServiceType(drClaim);
        }

        private static void SetServiceType(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);

            int claimLength = claimNumber.Length;

            if (claimLength != 14 && claimLength != 9)
            {
                throw new CXCInvalidClaimNumberException(new CXCExceptionContext
                {
                    Comment = $"Claim number length is expected to be 9 or 14 but it is {claimLength}",
                    ClaimNumber = claimNumber
                });
            }

            if (claimLength == 14)
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = CXCCore.ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            }
            else // claimLength == 9
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = CXCCore.ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
        }
    }
}
