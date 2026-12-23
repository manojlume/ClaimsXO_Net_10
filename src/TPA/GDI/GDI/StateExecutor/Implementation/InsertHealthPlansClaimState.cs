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

    class InsertHealthPlansClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertHealthPlansClaimState));

 
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetServiceType(drClaim);

            SeparateOutClaimNumberInfo(drClaim);

            SetProviderDetails(drClaim);
        }

        


        private void SetServiceType(DataRow drClaim)
        {
            string serviceTypeCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            if (!String.IsNullOrEmpty(serviceTypeCode) && serviceTypeCode.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_HEALTHPLANS_PHARMA))
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        }


        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);

            string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            inputClaimNumber.Trim();
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber;

            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                
                if (inputClaimNumber.Length > 12)
                {
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 12);
                }
                else
                {
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, inputClaimNumber.Length);
                }

            }
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA))
            {

                if (inputClaimNumber.Length >= 19)
                {
                    string claimNumber = inputClaimNumber.Substring(0, 15);
                    string claimRecordNumber = inputClaimNumber.Substring(15, 3);
                    string adjustmentType = inputClaimNumber.Substring(18, 1);

                    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = claimRecordNumber;
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;

                    if (adjustmentType == GDI_Constants.CLAIM_INDICATOR_FOR_HEALTH_PLAN_PHARMA_REIMBURSEMENTTYPE_REVERSAL)
                    {
                        drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                    }

                    drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = adjustmentType;
                    
                }

            }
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
