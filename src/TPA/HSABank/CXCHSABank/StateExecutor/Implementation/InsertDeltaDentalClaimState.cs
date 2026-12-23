using CXCCore;
using CXCCore.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertDeltaDentalClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementTypeForDeltaDental(drClaim);
        }
        private static void SetReimbursementTypeForDeltaDental(DataRow drClaim)
        {
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (String.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, true) != 0)
            {
                string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

                //if Adjustment Flag ="N" or <blank>, then "N" else "A"
                bool isNewReimbursementType = string.IsNullOrEmpty(adjustmentType) || string.Equals(adjustmentType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW, StringComparison.OrdinalIgnoreCase);

                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = isNewReimbursementType
                    ? ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW
                    : ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;

            }
        }

    }
}

