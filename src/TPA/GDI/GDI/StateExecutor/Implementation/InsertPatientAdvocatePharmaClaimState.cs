using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Utility;
using log4net;


namespace CXC.GDI.StateExecutor.Implementation
{

    class InsertPatientAdvocatePharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertPatientAdvocatePharmaClaimState));

 
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
           
            SetPatientDetails(drClaim);

            SetProviderDetails(drClaim);
        }

         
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
