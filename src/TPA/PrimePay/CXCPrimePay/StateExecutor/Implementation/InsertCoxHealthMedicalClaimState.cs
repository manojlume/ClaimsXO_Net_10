using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCPrimePay.Utility;
using log4net;


namespace CXC.PrimePay.StateExecutor.Implementation
{
    public class InsertCoxHealthMedicalClaimState : CXC.PrimePay.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertCoxHealthMedicalClaimState));
        
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetClaimInfo(drClaim);
            SetReimbursementType(drClaim);
            drClaim[CoreConstants.DBCOLUMN_PROCEDURE_CODE] = drClaim[CoreConstants.DBCOLUMN_NOTES];
            CollectProviderInfo(drClaim);

        }

        
        private void SetClaimInfo(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = claimNumber.Substring(11, claimNumber.Length - 11);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0, 11);
        }

        private void SetReimbursementType(DataRow drClaim)
        {

            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            string adjustmentIndicator = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (!String.IsNullOrEmpty(adjustmentIndicator))
            {
                if (adjustmentIndicator.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
                else if (adjustmentIndicator.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }

                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

            }

        }
    }
}
