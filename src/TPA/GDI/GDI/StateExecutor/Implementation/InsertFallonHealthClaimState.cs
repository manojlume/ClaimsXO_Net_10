using System;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System.Collections.Generic;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertFallonHealthClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertFallonHealthClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SeparateOutClaimNumberInfo(drClaim);
            SetReimbursementType(drClaim);
            SetInNetworkAndProgram(drClaim);
        }





        private static void SetInNetworkAndProgram(DataRow drClaim)
        {
            string filename = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
            if (!string.IsNullOrEmpty(filename) && filename.Contains(GDI_Constants.CLAIM_FILE_INDICATOR_FOR_FALLON_OUT_OF_NETWORK))
            {
                drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = GDI_Constants.CLAIM_IN_NETWORK_NO;
                drClaim[CoreConstants.DBCOLUMN_PROGRAM] = GDI_Constants.CLAIM_PROGRAM_OUT_OF_NETWORK;
            }
            else
                drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = GDI_Constants.CLAIM_IN_NETWORK_YES;
        }




        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0, 11);
            drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = claimNumber.Substring(11);
        }




        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (!String.IsNullOrEmpty(adjustmentType))
            {
                if (adjustmentType.StartsWith(GDI_Constants.CLAIM_INDICATOR_FOR_FALLON_REIMBURSEMENTTYPE_ADJUSTMENT, StringComparison.CurrentCultureIgnoreCase))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
                else if (adjustmentType.StartsWith(GDI_Constants.CLAIM_INDICATOR_FOR_FALLON_REIMBURSEMENTTYPE_REVERSAL, StringComparison.CurrentCultureIgnoreCase))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
            }

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
            
        }
    }
}
