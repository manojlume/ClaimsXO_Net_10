using CXCCore;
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
    class InsertAllwaysPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAllwaysPharmaClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TO] = drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM];
            
            SetReimbursementType(drClaim);
        }

        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (!String.IsNullOrEmpty(adjustmentType))
            {
                if (adjustmentType.StartsWith(GDI_Constants.CLAIM_INDICATOR_FOR_ALLWAYS_PHARMA_REIMBURSEMENTTYPE_REVERSAL, StringComparison.CurrentCultureIgnoreCase))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
            }

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

        }
    }
}
