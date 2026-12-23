//using System;
//using System.Data;
//using System.Text;
//using CXC.GDI.Utility;
//using CXCCore;
//using CXCCore.Enterprise.Interface;
//using CXCCore.Utility;
//using log4net;


//namespace CXC.GDI.StateExecutor.Implementation
//{

//    class InsertUHCClaimState : InsertClaimState
//    {
//        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertUHCClaimState));
               
//        protected override void MassageClaimBeforeInsert(DataRow drClaim)
//        {
//            SetServiceType(drClaim);
//            SetProviderDetails(drClaim);
//            SetReimbursementType(drClaim);
//         }


//        private void SetServiceType(DataRow drClaim)
//        {
//            string serviceTypeCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
//            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
//            if (!String.IsNullOrEmpty(serviceTypeCode) && serviceTypeCode.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_UHC_PHARMA))
//            {
//                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
//            }
//            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
//        }
       
        
//        private void SetProviderDetails(DataRow drClaim)
//        {
//            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
//            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
//            string providerName = null;

//            if (!String.IsNullOrEmpty(providerLastName))
//            {    providerLastName = providerLastName.Trim();
//                if (!String.IsNullOrEmpty(providerFirstName))
//                {
//                    providerFirstName = providerFirstName.Trim();
//                }
//            }
//            else
//            {
//                if (!String.IsNullOrEmpty(providerFirstName))
//                {
//                    providerName = providerFirstName.Trim();
//                    providerFirstName = null;
//                }
//            }
                     

//            drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
//            drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = providerFirstName;
//            drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerLastName;
             
//        }


//        private void SetReimbursementType(DataRow drClaim)
//        {
//             string reimbursementType = drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE].ToString();
//             string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

//             if (String.Equals(reimbursementType,GDI_Constants.CLAIM_INDICATOR_FOR_UHC_NEW_CLAIM)  &&  Int32.Parse(adjustmentType) > 0)
//             {
//                 drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] =  ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
//             }
            
//        }

//    }
//}
