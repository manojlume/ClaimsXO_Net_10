
using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;


namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertBCBSTNPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertBCBSTNPharmaClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //SetServiceType(drClaim);

            SetClaimNumberAndReimbursementType(drClaim);
        }



        private void SetClaimNumberAndReimbursementType(DataRow drClaim)
        {
            //string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            int claimNumberSuffix = Convert.ToInt16(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER));
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            //int claimNumberSuffix = Convert.ToInt16(claimNumber.Substring(claimNumber.Length - 2, 2));
            //claimNumber = claimNumber.Substring(0, 10);
            //drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;

            if (adjustmentType.Equals(TASC_Constants.CLAIM_INDICATOR_BCSTN_ADJUSTMENT_TYPE_REVERSAL))
            {
                reimbursementType=ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
                      

            if (!reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL) && claimNumberSuffix > 0)
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
               
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
            
        }

    }
}