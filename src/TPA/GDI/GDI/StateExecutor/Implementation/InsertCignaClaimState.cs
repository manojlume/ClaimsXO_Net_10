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

    class InsertCignaClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertCignaClaimState));

 
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetServiceType(drClaim);

            SetClaimNumber(drClaim);

            SetReimbursementType(drClaim);

            SetProviderDetails(drClaim);
        }


        

        private void SetServiceType(DataRow drClaim)
        {
            string serviceTypeCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            if (!String.IsNullOrEmpty(serviceTypeCode) && serviceTypeCode.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_CIGNA_PHARMA))
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        }


        private void SetClaimNumber(DataRow drClaim)
        {
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);

            string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            inputClaimNumber.Trim();
            if (inputClaimNumber.Length > 13)
            {
                inputClaimNumber = inputClaimNumber.Substring(0, 13).Trim();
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
                 else if (adjustmentType.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_CIGNA_ADJUSTMENT_CLAIM))
                 {
                     reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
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
        
    }
}
