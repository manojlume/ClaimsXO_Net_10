using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCPrimePay.Utility;
using log4net;


namespace CXC.PrimePay.StateExecutor.Implementation
{
    public class InsertOxfordClaimState : CXC.PrimePay.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertOxfordClaimState));
        
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetInNetwork(drClaim);
            SetClaimInfo(drClaim);            
            RemoveDotAndPrefixFromClaimNumber(drClaim);         
            CollectProviderInfo(drClaim);

        }

        private static void SetInNetwork(DataRow drClaim)
        {
            # region Set InNetwork column

            string inOrOutNetwork = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_IN_NETWORK);

            if (String.Compare(inOrOutNetwork, PrimePay_Constants.CLAIM_INDICATOR_FOR_OXFORD_IN_NETWORK_YES, true) == 0)
            {
                drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = PrimePay_Constants.CLAIM_IN_NETWORK_YES;
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = PrimePay_Constants.CLAIM_IN_NETWORK_NO;
            }
            #endregion
        }


        private void SetClaimInfo(DataRow drClaim)
        {
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);
            if(serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH,StringComparison.CurrentCultureIgnoreCase))
            {                    
               
                SetAdjustmentType(drClaim);               
                SetReimbursementType(drClaim);
            }

        }


        private void SetAdjustmentType(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);           
            string[] strClaimNumber = claimNumber.Split('.');
            if (strClaimNumber.Length > 1)
            {
                if (!string.IsNullOrEmpty(strClaimNumber[1]) && strClaimNumber[1].Length > 1)
                {
                    drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = strClaimNumber[1].Substring(strClaimNumber[1].Length - 2);
                }                 
            }
        }


        private void SetReimbursementType(DataRow drClaim)
        {            
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);
            //reimbursementType type might already have been set as R in case any of the amounts are negative. We need to preserve it and set it as N or A on the basis of claimNumber including a '.'            
            if(!string.IsNullOrEmpty(reimbursementType)  && !reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
            {
                string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);

                if(claimNumber.Contains("."))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
                else
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                } 
            } 
        }


        private void RemoveDotAndPrefixFromClaimNumber(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            //remove 'R' from claimnumber if present
            if (claimNumber.StartsWith(PrimePay_Constants.CLAIM_OXFORD_MEDICAL_CLAIM_NUMBER_PREFIX))
            {
                claimNumber = claimNumber.Substring(1, claimNumber.Length - 1);

            }
            //remove . from claimNumber
            claimNumber = claimNumber.Replace(".", "");
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;

        }

    }
}
