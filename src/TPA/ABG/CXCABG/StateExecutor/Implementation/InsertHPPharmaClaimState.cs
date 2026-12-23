using CXCCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.ABG.StateExecutor.Implementation
{
    class InsertHPPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_EIN] = drClaim[CoreConstants.DBCOLUMN_GROUP_ID];
            drClaim[CoreConstants.DBCOLUMN_TPA_PARTICIPANT_ID] = drClaim[CoreConstants.DBCOLUMN_SUBSCRIBER_ID];
            SetClaimNumber(drClaim);
            SetReimbursementType(drClaim);
            SetInNetwork(drClaim);
        }
        private void SetClaimNumber(DataRow drClaim)
        {
            int adjustmentType = Convert.ToInt16(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);

            switch (adjustmentType)
            {

                case 3:

                    string claimRefNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER]);
                    string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);

                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimRefNumber;
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER] = claimNumber;
                    drClaim[CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER] = drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER];
                    break;

                default:
                    break;
            }
        }

        private void SetReimbursementType(DataRow drClaim)
        {
            int adjustmentType = Convert.ToInt16(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
            string reimbursementType = null;
            switch (adjustmentType)
            {
                case 1:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                    break;
                case 2:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                    break;
                case 3:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                    break;
                case 4:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                    break;
                case 5:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                    break;
                default:
                    break;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }

        private void SetInNetwork(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = ABG_Constants.CLAIM_IN_NETWORK_YES;
        }
    }
}
