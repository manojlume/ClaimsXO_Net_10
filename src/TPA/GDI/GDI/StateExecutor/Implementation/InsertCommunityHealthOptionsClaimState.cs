using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertCommunityHealthOptionsClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertCommunityHealthOptionsClaimState));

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
            {
                providerLastName = providerLastName.Trim();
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
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (String.Equals(reimbursementType, GDI_Constants.CLAIM_INDICATOR_FOR_CHO_NEW_CLAIM) && Int32.Parse(adjustmentType) > 0)
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }

        }
    }
}
