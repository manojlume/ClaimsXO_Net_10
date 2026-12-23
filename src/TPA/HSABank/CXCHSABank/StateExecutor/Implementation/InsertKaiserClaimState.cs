using CXCCore;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using System;
using System.Data;
using System.Linq;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertKaiserClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //Note: For Kaiser, Adjustment Indicators in feed are N,R,A
            base.MassageClaimBeforeInsert(drClaim);
            SetServiceType(drClaim);
            SetOriginalClaimNumber(drClaim);
            SetPatientName(drClaim);
        }

        private static void SetServiceType(DataRow drClaim)
        {
            string expense = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string servicetype;
            
            if (String.Compare(expense, HSABank_Constants.CLAIM_INDICATOR_FOR_KAISER_SERVICETYPE_MEDICAL, true) == 0)
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            }
            else if (String.Compare(expense, HSABank_Constants.CLAIM_INDICATOR_FOR_KAISER_SERVICETYPE_PHARMACY, true) == 0)
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            else
            {
                string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                throw new CXCInvalidChannelException(new CXCExceptionContext { Channel = expense, ClaimNumber = claimNumber });
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = servicetype;
        }

        private static void SetOriginalClaimNumber(DataRow drClaim)
        {
            //set OriginalClaimNumber
            string actionCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);            

            if (String.Compare(actionCode, HSABank_Constants.CLAIM_INDICATOR_FOR_KAISER_REIMBURSEMENT_TYPE_ADJUSTMENT, true) == 0)
            {               
                string replacementClaimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);

                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER); ;
                drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER] = replacementClaimNumber;
            }
        }

        private static void SetPatientName(DataRow drClaim)
        {
            string patientName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME);
            if (!String.IsNullOrEmpty(patientName)) 
            {
                string[] splits = patientName.Split(' ');
                string patientLastName = splits.LastOrDefault().Trim();
                string patientFirstName = string.Join(" ", splits.Take(splits.Length - 1)).Trim();

                drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = patientFirstName;
                drClaim[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = patientLastName;
            }
        }
    }
}
