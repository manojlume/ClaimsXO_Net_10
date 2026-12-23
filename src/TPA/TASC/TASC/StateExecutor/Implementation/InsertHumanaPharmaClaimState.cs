using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    class InsertHumanaPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertHumanaPharmaClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);

            string adjustmentType = claimNumber.Substring(claimNumber.Length - 1, 1);
            claimNumber = claimNumber.Substring(0, claimNumber.Length - 1);
                        

            string remimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            if (!String.IsNullOrEmpty(adjustmentType))
            {

                if (adjustmentType.Equals(TASC.TASC_Constants.CLAIM_INDICATOR_HUMANA_PHARMA_REIMBURSEMENTTYPE_REVERSAL))
                {
                    remimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
               
            }
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;
            drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = adjustmentType;
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = remimbursementType;
        }
    }
}
