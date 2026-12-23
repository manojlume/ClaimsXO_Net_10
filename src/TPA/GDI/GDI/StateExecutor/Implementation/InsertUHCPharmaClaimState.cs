using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertUHCPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            //NOTE: Do not to set PayTheProvider since PayTheProvider should be false for all UHC pharma claims because we do not receive Billing provider info in claim feed.
        }

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetReimbursementType(drClaim);
        }


        private static void SetReimbursementType(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
 
            if (String.Equals(adjustmentType, GDI_Constants.CLAIM_INDICATOR_FOR_UHC_PHARMA_PROCESSOR_PAYMENT_CLARIFICATION_CODE_REVERSAL))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }

        }
    }
}
