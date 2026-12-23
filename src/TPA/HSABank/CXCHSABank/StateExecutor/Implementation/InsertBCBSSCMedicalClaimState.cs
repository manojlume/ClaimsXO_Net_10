using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using System;
using System.Data;
using System.Globalization;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertBCBSSCMedicalClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetClaimNumber(drClaim);
            SetDeductible(drClaim);
            SetTotalPatientLiability(drClaim);
            SetReimbursementTypeForBCBSSC(drClaim);
        }

        private static void SetClaimNumber(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            string subClaimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_3);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = string.Concat(claimNumber, subClaimNumber);
        }

        private static void SetDeductible(DataRow drClaim)
        {
            double deductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_4);
            double specialDeductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_5);

            drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = deductible + specialDeductible;
        }

        private void SetTotalPatientLiability(DataRow drClaim)
        {
            double deductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            double coins = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
            drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = deductible + coins;

            ResetClaimAmount(drClaim);
        }

        private static void SetReimbursementTypeForBCBSSC(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (String.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, true) != 0)
            {
                if (string.Equals(adjustmentType, HSABank_Constants.CLAIM_INDICATOR_FOR_BCBSSC_REIMBURSEMENT_TYPE_NEW, StringComparison.OrdinalIgnoreCase))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                }
                else if (!string.IsNullOrWhiteSpace(adjustmentType))
                {
                    // 98 - First adjustment, 97 - Second adjustment, etc.
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
            }
        }

    }
}
