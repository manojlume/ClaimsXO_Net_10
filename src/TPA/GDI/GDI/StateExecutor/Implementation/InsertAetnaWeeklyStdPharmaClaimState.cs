using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.GDI.StateExecutor.Implementation
{
   
    class InsertAetnaWeeklyStdPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAetnaWeeklyStdPharmaClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetAmounts(drClaim);
            SetReimbursementType(drClaim);
            RemoveLeadingZeroFromEmployeeSSNInClaim(drClaim);
        }
       

        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            double deductibleAmount = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE]); 
            if (deductibleAmount < 0)
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
            }
           
        }


        private void SetAmounts(DataRow drClaim)
        {
            double deductibleAmountInFeed = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_3);
            double memberOutOfPocketAmount = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_9);
            double ahfPaidAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_4);
            
            double deductibleAmount = deductibleAmountInFeed - ahfPaidAmt;
            double copayAmount = memberOutOfPocketAmount - deductibleAmountInFeed;

            drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = deductibleAmount/100.0;
            drClaim[CoreConstants.DBCOLUMN_COPAY] = copayAmount/100.0; 
        }


        private void RemoveLeadingZeroFromEmployeeSSNInClaim(DataRow drClaim)
        {
            string payorId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID);

            if (!String.IsNullOrEmpty(payorId))
            {
                payorId = payorId.Trim();

                if (payorId.Length == 10 && payorId.StartsWith("0"))
                {
                    drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = payorId.Substring(1);
                }

            }

        }
    }
}