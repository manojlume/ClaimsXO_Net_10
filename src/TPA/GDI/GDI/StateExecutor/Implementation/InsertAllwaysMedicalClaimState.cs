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
    class InsertAllwaysMedicalClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAllwaysMedicalClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SeparateOutClaimNumberInfo(drClaim);
            SetReimbursementType(drClaim);
        }


        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0, 11);
            if (claimNumber.Length > 11)
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER] = claimNumber.Substring(11, 2);
            }
            
        }

        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            string claimAdjustmentNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER);

            if (!String.IsNullOrEmpty(claimAdjustmentNumber))
            {
                if (claimAdjustmentNumber.StartsWith(GDI_Constants.CLAIM_INDICATOR_FOR_ALLWAYS_MEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT, StringComparison.CurrentCultureIgnoreCase))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
                else if (claimAdjustmentNumber.StartsWith(GDI_Constants.CLAIM_INDICATOR_FOR_ALLWAYS_MEDICAL_REIMBURSEMENTTYPE_REVERSAL, StringComparison.CurrentCultureIgnoreCase))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
            }

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

        }
    }
}
