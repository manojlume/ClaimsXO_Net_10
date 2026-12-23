using log4net;
using System.Data;
using System.IO;
using System;
using System.Collections.Generic;
using CXCCore;
using CXCCore.Utility;
using CXCCore.Enterprise.Interface;
using System.Text;
using CXC.PrimePay.Utility;
using System.Linq;
using CXCCore.Enterprise.Implementation;
using CXCPrimePay.Utility;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    public class InsertExcellusMedicalClaimState : CXC.PrimePay.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertExcellusMedicalClaimState));
 
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            CollectProviderInfo(drClaim);
            SetInNetwork(drClaim);
            SetReimbursementType(drClaim);
        }

        private void SetInNetwork(DataRow drClaim)
        {
            string inNetwork = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_IN_NETWORK);
            if (!String.IsNullOrEmpty(inNetwork))
                drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = inNetwork.Split('-')[0].Trim();
        }
 
        
        private void SetReimbursementType(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            if (!String.IsNullOrEmpty(adjustmentType))
            {
                if (!adjustmentType.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_EXCELLUS_ADJUSTMENT_TYPE_NEW) && (!drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE].Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL)))
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
        }
   
    }
}
