using CXCCore;
using CXCCore.Utility;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    public class InsertHighMarkMedicalClaimState : CXC.PrimePay.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertHighMarkMedicalClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetReimbursementType(drClaim);
            CollectProviderInfo(drClaim);
            drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = GetNetworkIndicator(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_IN_NETWORK));
        }

        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            string adjustmentIndicator = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (!String.IsNullOrEmpty(adjustmentIndicator))
            {
                if (adjustmentIndicator.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_HIGHMARK_ADJUSTMENT_TYPE_ORIGINAL))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                }
                else if (adjustmentIndicator.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_HIGHMARK_ADJUSTMENT_TYPE_VOID))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                    NegateAmount(drClaim);
                }
                else if (adjustmentIndicator.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_HIGHMARK_ADJUSTMENT_TYPE_ADJUSTED))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }

                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

            }

        }

        private void NegateAmount(DataRow drClaim)
        {
            double coIns = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
            double deductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);

            if (coIns > 0)
            {
                drClaim[CoreConstants.DBCOLUMN_COINS] = coIns * -1;
            }
            
            if (deductible > 0)
            {
                drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = deductible * -1;
            }
        }

        private string GetNetworkIndicator(string inOrOutNetwork)
        {
            if (!string.IsNullOrEmpty(inOrOutNetwork))
            {
                if (inOrOutNetwork.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_HIGHMARK_IN_NETWORK_YES))
                {
                    return PrimePay_Constants.CLAIM_IN_NETWORK_YES;
                }
            }
            return PrimePay_Constants.CLAIM_IN_NETWORK_NO;
        }
    }
}
