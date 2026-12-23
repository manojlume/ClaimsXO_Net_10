using System;
using System.Data;
using CXCCore;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertHPPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertHPPharmaClaimState));
        
               
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetClaimNumber(drClaim);
            SetReimbursementType(drClaim);
        }


        private void SetClaimNumber(DataRow drClaim)
        {
            int adjustmentType = Convert.ToInt16(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);

            switch (adjustmentType)
            {
               
                case 3:
                    string claimRefNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER]);
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimRefNumber;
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

            //this is required, so both TASC and GDI share the same cxcmap for HPHC
            // and GDI uses value from Notes column during re-insert of claims for re-processing
            drClaim[CoreConstants.DBCOLUMN_NOTES] = DBNull.Value;  
        }

           
    }
}
