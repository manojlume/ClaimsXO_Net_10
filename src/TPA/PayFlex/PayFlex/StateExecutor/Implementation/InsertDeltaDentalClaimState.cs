using CXCCore;
using log4net;
using CXCCore.Utility;
using System.Data;
using System;
namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class InsertDeltaDentalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertDeltaDentalClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SeparateOutClaimNumberInfo(drClaim);
            SetReimbursementType(drClaim);
        }

     
        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string fullClaimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);

            if (!String.IsNullOrEmpty(fullClaimNumber) && fullClaimNumber.Contains("-"))
            {
                string[] claimNumberInfo = fullClaimNumber.Split('-');
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumberInfo[0];
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = claimNumberInfo[1];
            }

        }


        private void SetReimbursementType(DataRow drClaim)
        {
           
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if ((adjustmentType == PayFlex_Constants.CLAIM_INDICATOR_FOR_DELTADENTAL_ADJUSTMENT_TYPE_YES) || (adjustmentType == PayFlex_Constants.CLAIM_INDICATOR_FOR_DELTADENTAL_ADJUSTMENT_TYPE_TRUE))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }

        }
    }
}
