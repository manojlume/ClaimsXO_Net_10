using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    class InsertHumanaMedicalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertHumanaMedicalClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            string adjustmentType=Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            adjustmentType = adjustmentType.Trim();

            string remimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            if (!String.IsNullOrEmpty(adjustmentType))
            {

                if (adjustmentType.Equals(TASC.TASC_Constants.CLAIM_INDICATOR_HUMANA_MEDICAL_REIMBURSEMENTTYPE_REVERSAL))
                {
                    remimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
                else if (adjustmentType.Equals(TASC.TASC_Constants.CLAIM_INDICATOR_HUMANA_MEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT))
                {
                    remimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = remimbursementType;
        }
    }
}
