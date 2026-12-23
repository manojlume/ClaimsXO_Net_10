using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;



namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertCoxHealthMedicalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertCoxHealthMedicalClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            claimNumber = claimNumber.Trim();
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            if (claimNumber.Length > 11)
            {
                string adjustmentIndicator = claimNumber.Substring(11, 1);

                if (!String.IsNullOrEmpty(adjustmentIndicator))
                {
                    if (adjustmentIndicator.Equals(TASC_Constants.CLAIM_INDICATOR_COXHEALTH_REIMBURSEMENTTYPE_REVERSAL))
                    {
                        reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                        claimNumber = claimNumber.Substring(0, 11);


                    }
                    else if (adjustmentIndicator.Equals(TASC_Constants.CLAIM_INDICATOR_COXHEALTH_REIMBURSEMENTTYPE_ADJUSTMENT))
                    {
                        reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                        claimNumber = claimNumber.Substring(0, 11);
                    }


                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
                }
            }

        }


       

    }
}
