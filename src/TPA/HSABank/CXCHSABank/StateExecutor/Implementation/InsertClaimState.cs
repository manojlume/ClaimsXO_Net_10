using CXC.HSABank.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System;
using System.Data;
using System.Text;

namespace CXC.HSABank.StateExecutor.Implementation
{
    public class InsertClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_EIN] = HSABank_Constants.CLAIM_DEFAULT_EIN;
            ResetClaimAmount(drClaim);
        }

      
        protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            int updatePayTheProviderCount = dh.UpdateData(HSABank_SQLSource.GenUpdatePayTheProviderSqlForNonPharmaClaims(tpaId));
            StringBuilder processedMsg = new StringBuilder("No. of claims for which PayTheProvider was set : ").Append(updatePayTheProviderCount);
            Helper.LogAndOrWriteToConsole(log, processedMsg);
        }


        protected static void SetReimbursementType(DataRow drClaim, string indicatorInFeedForAdjustmentClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (String.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, true) != 0 && String.Compare(adjustmentType, indicatorInFeedForAdjustmentClaim, true) == 0)
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }

        }


        protected virtual void ResetClaimAmount(DataRow drClaim)
        {
            //if PatientResponsibilityAmount !=0, then preserve the splits in the org columns and reset the split columns
            //As part of ticket (XO-9492), we will be considering otherPR as well as part of the split. Since, we don't have a corresponding ORG field, we won't be resetting OtherPR
            //In future if there is a carrier feed which includes both PatientResponsibility and OtherPR then the current logic to determine claim amount will not work. We will need to change the code at that time. Currently we do not have such carriers.
            double totalPatientLiability = Math.Round(Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY), 2);
            if (totalPatientLiability != 0)
            {
                drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COPAY] = drClaim[CoreConstants.DBCOLUMN_COPAY];
                drClaim[CoreConstants.DBCOLUMN_ORIGINAL_DEDUCTIBLE] = drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE];
                drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COINS] = drClaim[CoreConstants.DBCOLUMN_COINS];

                drClaim[CoreConstants.DBCOLUMN_COPAY] = 0;
                drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = 0;
                drClaim[CoreConstants.DBCOLUMN_COINS] = 0;
            }
        }
    }
}
