using CXCCore;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using System;
using System.Data;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertUHCMedicalClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetReimbursementType(drClaim);
            SetServiceTypeCode(drClaim);
            SetRenderingProviderLastName(drClaim);
            SetClaimLineNumberWithProcedureCode(drClaim);
        }

        protected override void ResetClaimAmount(DataRow drClaim)
        {
            // For UHC medical claims, As per requirement, split amounts should move to original fields.
            // Only Patient Liability amount will be used.
            // Assumption is there will be atleast one record for the same claim line number which has rolled up total to total patient liability field.

            drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COPAY] = drClaim[CoreConstants.DBCOLUMN_COPAY];
            drClaim[CoreConstants.DBCOLUMN_ORIGINAL_DEDUCTIBLE] = drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE];
            drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COINS] = drClaim[CoreConstants.DBCOLUMN_COINS];

            drClaim[CoreConstants.DBCOLUMN_COPAY] = 0;
            drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = 0;
            drClaim[CoreConstants.DBCOLUMN_COINS] = 0;
        }

        private void SetReimbursementType(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (String.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, true) != 0)
            {
                if (String.Equals(adjustmentType, HSABank_Constants.CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_NEW))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                }

                else if (String.Equals(adjustmentType, HSABank_Constants.CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_ADJUSTMENT))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
                else if (String.Equals(adjustmentType, HSABank_Constants.CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_REVERSAL))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
                else
                {
                    throw new CXCInvalidReimbursementTypeException(new CXCExceptionContext { ReimbursementType = adjustmentType });
                }
            }

        }

        private void SetServiceTypeCode(DataRow drClaim)
        {
            string serviceTypeCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);

            if (serviceTypeCode != null && serviceTypeCode.Length > 50)
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE] = serviceTypeCode.Substring(0, 50);
            }
        }

        private void SetRenderingProviderLastName(DataRow drClaim)
        {
            string renderingProviderLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME);

            if (!string.IsNullOrEmpty(renderingProviderLastName) && renderingProviderLastName.Length > 100)
            {
                drClaim[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME] = renderingProviderLastName.Substring(0, 100);
            }
            
        }

        private void SetClaimLineNumberWithProcedureCode(DataRow drClaim)
        {
            //We will be receiving multiple records for some Claim Lines.
            //In order for these to not get flagged as duplicates, we need to concatenate procedure code to line number in Feed.
            
            string serviceLineNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER);
            string procedureCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROCEDURE_CODE);
            string procedureCodePrefix = "P";

            drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = serviceLineNumber + procedureCodePrefix + procedureCode;
        }
    }
}
