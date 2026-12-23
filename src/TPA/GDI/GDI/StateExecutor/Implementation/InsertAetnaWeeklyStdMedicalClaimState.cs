using System;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXC.GDI.StateExecutor.Implementation
{

    class InsertAetnaWeeklyStdMedicalClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAetnaWeeklyStdMedicalClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetReimbursementType(drClaim);
            SetOverBeyondAmountForReversalClaims(drClaim);
            RemoveLeadingZeroFromEmployeeSSNInClaim(drClaim);
            SetServiceType(drClaim);
        }




        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            string adjustmentType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);

            double copayAmount = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
            double dedAmount = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            double coinsAmount = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);

            if (!String.IsNullOrEmpty(adjustmentType) && String.Compare(adjustmentType, GDI_Constants.CLAIM_INDICATOR_FOR_AETNA_REIMBURSEMENTTYPE_ADJUSTMENT, true) == 0)
            {
                if (copayAmount == 0.0 && dedAmount == 0.0 && coinsAmount == 0.0)
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
                else
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;    
                }
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }


        private void SetOverBeyondAmountForReversalClaims(DataRow drClaim)
        {
            //Note: Per Gail, for these claims, copay, deductible and coins will be 0 in claim feed.
            //To avoid these getting flagged as ZEROAMT, we give it some temporary value for OverAndBeyond, so that get flagged as MANAGG
            //Once they are flagged as MANAGG we will revert the amount back to its original value

            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);
            if (reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
            {
                double overAndBeyondAmount = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND);
                drClaim[CoreConstants.DBCOLUMN_OVER_AND_BEYOND] = overAndBeyondAmount + 100;
            }

        }

        private void RemoveLeadingZeroFromEmployeeSSNInClaim(DataRow drClaim)
        {
            string payorId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID);

            if (!String.IsNullOrEmpty(payorId)) 
            {
                payorId = payorId.Trim();

                if(payorId.Length == 10 && payorId.StartsWith("0"))
                {
                drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = payorId.Substring(1);
                }

            }

        }
        private void SetServiceType(DataRow drClaim)
        {
            string claimCategory = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_1);
            string servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;

            if (claimCategory.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_AETNA_SERVCICETYPE_DENTAL))
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = servicetype;
        }

    }
}