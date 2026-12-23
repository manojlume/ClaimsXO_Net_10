using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;


namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertBCBSTNMedicalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertBCBSTNMedicalClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //SetServiceType(drClaim);

            SetClaimNumberAndReimbursementType(drClaim);
        }



        //private void SetServiceType(DataRow drClaim)
        //{
        //    string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
        //    string claimType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);

        //    if (claimType.ToUpper().Equals(TASC_Constants.CLAIM_INDICATOR_BCSTN_SERVICE_TYPE_PHARMA))
        //    {
        //        serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
        //    }
        //    drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        //}


        private void SetClaimNumberAndReimbursementType(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            int claimNumberSuffix = Convert.ToInt16(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER));
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            //int claimNumberSuffix = Convert.ToInt16(claimNumber.Substring(claimNumber.Length - 2, 2));
            claimNumber = claimNumber.Substring(0, 10);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;

            if (adjustmentType.Equals(TASC_Constants.CLAIM_INDICATOR_BCSTN_ADJUSTMENT_TYPE_REVERSAL))
            {
                reimbursementType=ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
                      

            if (!reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL) && claimNumberSuffix > 0)
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
               
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
            
        }

    }
}