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

    class InsertValenceMedicalClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertValenceMedicalClaimState));
               
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetProviderDetails(drClaim);
            SetReimbursementType(drClaim);
         }
         

       
        
        private void SetProviderDetails(DataRow drClaim)
        {
            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            string providerName = null;

            if (!String.IsNullOrEmpty(providerLastName))
            {    providerLastName = providerLastName.Trim();
                if (!String.IsNullOrEmpty(providerFirstName))
                {
                    providerFirstName = providerFirstName.Trim();
                }
            }
            else
            {
                if (!String.IsNullOrEmpty(providerFirstName))
                {
                    providerName = providerFirstName.Trim();
                    providerFirstName = null;
                }
            }
                     

            drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = providerFirstName;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerLastName;
             
        }


        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
           
            if (Int32.Parse(adjustmentType) % 2 == 0)
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
            else
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;

            }

            if (adjustmentType.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_VALENCE_REIMBURSEMENTTYPE_NEW))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            }

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }

    }
}
