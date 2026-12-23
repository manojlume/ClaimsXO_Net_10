using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertDeltaDentalMAClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementTypeForDeltaDental(drClaim);
        }

        private static void SetReimbursementTypeForDeltaDental(DataRow drClaim)
        {
            string adjustmentCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (string.Equals(adjustmentCode, HSABank_Constants.CLAIM_INDICATOR_FOR_DELTA_DENTALMA_REIMBURSEMENT_TYPE_REVERSAL, StringComparison.OrdinalIgnoreCase))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (string.Equals(adjustmentCode, HSABank_Constants.CLAIM_INDICATOR_FOR_DELTA_DENTALMA_REIMBURSEMENT_TYPE_ADJUSTMENT, StringComparison.OrdinalIgnoreCase))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
           
        }

    }
}
