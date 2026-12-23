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

    class InsertPatientAdvocateClaimState : InsertClaimState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertPatientAdvocateClaimState));

 
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetServiceType(drClaim);

            SetReimbursementType(drClaim);

            //SetClaimLineNumber(drClaim);

            SetPatientDetails(drClaim);

            SetProviderDetails(drClaim);
        }




        private void SetServiceType(DataRow drClaim)
        {
            string serviceTypeCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string serviceType = null;
            if (!String.IsNullOrEmpty(serviceTypeCode) )
            {
                serviceTypeCode=serviceTypeCode.ToUpper();
                if (serviceTypeCode.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_PATADV_MEDICAL) || serviceTypeCode.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_PATADV_HOSPITAL))
                {
                    serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
                }
                else if (serviceTypeCode.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_PATADV_DRUG) )
                {
                    serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
                }
            }

            if (String.IsNullOrEmpty(serviceType))
            {
                StringBuilder errMsg = new StringBuilder("Invalid Claim Type in Feed = ").Append(serviceTypeCode);
                log.Error(errMsg);
                throw new CXCInvalidChannelException(new CXCExceptionContext { Channel = serviceTypeCode });
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        }


        private void SetReimbursementType(DataRow drClaim)
        {
            string chargeNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_1);
            int chargeNumberValue= Convert.ToInt16(chargeNumber);

            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (chargeNumberValue != GDI_Constants.CLAIM_INDICATOR_FOR_PATADV_NEW_CLAIM && reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
            
        }
        

        //private void SetClaimLineNumber(DataRow drClaim)
        //{
        //    string chargeNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER);
        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = chargeNumber;
           
        //}

        
        private void SetPatientDetails(DataRow drClaim)
        {
            string subscriberId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SUBSCRIBER_ID);
            string dependentNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_ID);
            if (!string.IsNullOrEmpty(subscriberId) && !string.IsNullOrEmpty(dependentNumber) && !dependentNumber.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_PATADV_DEPENDENT_NUMBER_SELF))
            {
                drClaim[CoreConstants.DBCOLUMN_PATIENT_ID] = new StringBuilder(subscriberId).Append(dependentNumber).ToString();
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_PATIENT_ID] = subscriberId;
            }

        }

        
        private void SetProviderDetails(DataRow drClaim)
        {
            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerMiddleName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);

            if (string.IsNullOrEmpty(providerFirstName) && string.IsNullOrEmpty(providerMiddleName))
            {
                if (!string.IsNullOrEmpty(providerLastName))
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerLastName;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = DBNull.Value;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(providerFirstName) && !string.IsNullOrEmpty(providerMiddleName))
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = new StringBuilder(providerFirstName.Trim()).Append(" ").Append(providerMiddleName.Trim()).ToString();
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = DBNull.Value;
                }
            }
            
        }

    }
}
