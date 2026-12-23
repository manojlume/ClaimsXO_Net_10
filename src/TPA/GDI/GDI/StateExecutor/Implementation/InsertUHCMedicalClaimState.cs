using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertUHCMedicalClaimState : InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetReimbursementType(drClaim);
            SetServiceTypeCode(drClaim);
            SetRenderingProviderLastName(drClaim);

        }


        private void SetReimbursementType(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            if (String.Equals(adjustmentType, GDI_Constants.CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_ADJUSTMENT))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
 
            if (String.Equals(adjustmentType, GDI_Constants.CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_REVERSAL))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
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
            string renderingProviderName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);

            if (!String.IsNullOrEmpty(renderingProviderName) && renderingProviderName.Length > 100)
            {
                drClaim[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME] = renderingProviderName.Substring(0, 100);
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME] = renderingProviderName;
            }


        }
    }
}
