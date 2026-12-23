using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertDeltaDentalCAClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementTypeForDDCA(drClaim);
        }

        private static void SetReimbursementTypeForDDCA(DataRow drClaim)
        {
            string deltaSequenceNum = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER);
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (String.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, true) != 0)
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;

                if (!String.IsNullOrEmpty(deltaSequenceNum))
                {
                    int deltaSequenceNumInteger = Convert.ToInt32(deltaSequenceNum);

                    if (deltaSequenceNumInteger == 0)
                    {
                        reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                    }
                    else if (deltaSequenceNumInteger % 2 != 0)
                    {
                        reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                    }

                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
                }
            }
        }

    }
}
