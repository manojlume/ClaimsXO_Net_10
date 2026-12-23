

using System;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;



namespace CXC.GDI.StateExecutor.Implementation
{

    class InsertCignaDentalClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertCignaDentalClaimState));

 
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {

            SetClaimNumber(drClaim);

            SetReimbursementType(drClaim);

            SetProviderDetails(drClaim);

            SetClaimAmount(drClaim);
        }




       

        private void SetClaimNumber(DataRow drClaim)
        {
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);

            string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            inputClaimNumber.Trim();
            if (inputClaimNumber.Length > 12)
            {
                inputClaimNumber = inputClaimNumber.Substring(0, 12).Trim();
            }
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber;

        }


        private void SetReimbursementType(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

             if (!String.IsNullOrEmpty(adjustmentType))
             {
                 adjustmentType = adjustmentType.Trim().ToUpper();

                 if (adjustmentType.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_CIGNA_REVERSAL_CLAIM) )
                 {
                     reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                 }
                 else if (!adjustmentType.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_CIGNA_NEW_CLAIM))
                 {
                     throw new CXCInvalidReimbursementTypeException(new CXCExceptionContext { ReimbursementType = adjustmentType });
                 }
             }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }



        private void SetProviderDetails(DataRow drClaim)
        {
            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            if (string.IsNullOrEmpty(providerName))
            {
                if (!string.IsNullOrEmpty(providerFirstName) && string.IsNullOrEmpty(providerLastName))
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerFirstName;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = DBNull.Value;
                }

            }
        }


        private void SetClaimAmount(DataRow drClaim)
        {
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);
            double claimAmount = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
            if (reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
            {
                if (claimAmount > 0)
                {
                    claimAmount = -claimAmount;
                }

            }
            drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = claimAmount;
            drClaim[CoreConstants.DBCOLUMN_COINS] = DBNull.Value;
            drClaim[CoreConstants.DBCOLUMN_COPAY] = DBNull.Value;
            drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = DBNull.Value;
        }
    }
}
