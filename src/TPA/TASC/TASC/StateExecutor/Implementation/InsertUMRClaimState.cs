using System;
using System.Data;
using System.Text;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    class InsertUMRClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertUMRClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            if (!String.IsNullOrEmpty(adjustmentType))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = adjustmentType;
            }
           // drClaim[CoreConstants.DBCOLUMN_TARGET_SYSTEM] = TASC_Constants.CLAIM_PROCESSED_DCS;

        }

        protected override void MassageClaimsBeforeExit(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {

            //int updateCountForClaims = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlForUnclearAdjustmentClaims(tpaId, carrierId, serviceType));
            //StringBuilder processedMsg = new StringBuilder("Set Processed to ").Append(TASC_Constants.CLAIM_PROCESSED_UNCLEAR_ADJUSTMENT_CODE).Append(" for ").Append(updateCountForClaims).Append(" adjustment claims.");
            //Console.WriteLine(processedMsg);
            //log.Info(processedMsg);


            // set processed flag since these claims need to included in DCS manual file
            int noOfRowsUpdated = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlFoDCSClaims(carrierId, ClaimConstants.CLAIM_PROCESSED_TOBEDONE));
            StringBuilder processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append(" for ").Append(noOfRowsUpdated).Append(" DCS claims.");
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }



        
    }
}
