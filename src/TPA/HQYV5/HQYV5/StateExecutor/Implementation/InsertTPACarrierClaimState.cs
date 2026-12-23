using CXCCore;
using log4net;
using CXCCore.Utility;
using System.Data;
using System;
using System.Text;
 

namespace CXC.HQYV5.StateExecutor.Implementation
{
    public class InsertTPACarrierClaimState : CXC.PayFlex.StateExecutor.Implementation.InsertPayFlexCarrierClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertTPACarrierClaimState));
          

        protected override void SetServiceType(DataRow drClaim)
        {
            // Method intentionally left empty.
        }

        protected override void ResetPatientResponsibilityAmount(DataRow drClaim)
        {
            //we do this because:
            //we need to treat totalOutOfPocketAmt as Claim amount if expenseTypeId is not null (so we set the splits to 0)
            //else we need to treat Copay + Deductible + Coins + FSAOnlyAmount as Claim amount (so we overwrite total patient liability column with fsaonly amount)
            //Note:
            //1. zero amount check flags a claim as zeroamt only if Copay , Deductible ,Coins ,totalpatientliability and otherpr db columns are all 0
            //2. consolidation does Copay + Deductible + Coins + totalpatientliability db columns to calculate balance amount

            string expenseTypeId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_QME);
            double copayAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
            double deductibleAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            double coInsAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
            double fsaOnlyAmount = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_OTHERPR);
            double totalOutOfPocketAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);
            

            drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COPAY] = copayAmt;
            drClaim[CoreConstants.DBCOLUMN_ORIGINAL_DEDUCTIBLE] = deductibleAmt;
            drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COINS] = coInsAmt;
            drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_1] = totalOutOfPocketAmt;
            drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_2] = fsaOnlyAmount;
            if (String.IsNullOrEmpty(expenseTypeId))
            {
                drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = fsaOnlyAmount;
                drClaim[CoreConstants.DBCOLUMN_OTHERPR] = 0;
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_COPAY] = 0;
                drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = 0;
                drClaim[CoreConstants.DBCOLUMN_COINS] = 0;
                drClaim[CoreConstants.DBCOLUMN_OTHERPR] = 0;
            }
        }
    }
}
