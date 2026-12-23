using System;
using System.Data;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    class InsertHealthPlusMedicalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {

        protected new static ILog log = LogManager.GetLogger(typeof(InsertHealthPlusMedicalClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetClaimNumber(drClaim);
            SetReimbursementType(drClaim);
        }


        private void SetClaimNumber(DataRow drClaim)
        {
            string fullClaimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER, true);
            drClaim[CoreConstants.DBCOLUMN_NOTES] = fullClaimNumber;

            string claimNumber = fullClaimNumber.Substring(0, 12);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;
            
            string claimLineNumber = fullClaimNumber.Substring(12, 4);
            //claimLineNumber = claimLineNumber.Substring(0,3) +  "0";
            claimLineNumber = "0" + claimLineNumber.Substring(0, 2) ;
            drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = claimLineNumber;
        }


        private void SetReimbursementType(DataRow drClaim)
        {
            string fullClaimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_NOTES, true);
            string claimLineNumberStr = fullClaimNumber.Substring(12, 4);
            int claimLineNumber = Convert.ToInt16(claimLineNumberStr);

            int lineNumber = claimLineNumber % 100;

            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            if (lineNumber > 0 )
            {
                if (lineNumber % 2 == 0)
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
                else
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }


        protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {

            // set only processed flag and targetsystem since these claims need to included in BPS manual file
            int noOfRowsUpdated = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlForBPSClaims());
            string processedMsg = "Set target system to BPS and Processed to " + ClaimConstants.CLAIM_PROCESSED_TOBEDONE + " for " + noOfRowsUpdated + " claims.";
            Console.WriteLine(processedMsg);
            log.Info(processedMsg);


            //noOfRowsUpdated = dh.UpdateData(SQLSource.GenUpdateReimbursementTypeToAdjustmentSql(this.LifeCycle.TPAId, this.LifeCycle.CarrierId));
            //processedMsg = "Set ReimbursementType to Adjustment for " + noOfRowsUpdated + " claims.";
            //log.Info(processedMsg);
            //Console.WriteLine(processedMsg);


            // set both processed flag and processed date
            //Note: this is done here itself (instead of in validation) so that DuplicateClaimCheck does not consider these rows.
            noOfRowsUpdated = dh.UpdateData(SQLSource.GenUpdateProcessedSqlFoZeroAmtClaims(this.LifeCycle.TPAId, this.LifeCycle.CarrierId));
            processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT + " for " + noOfRowsUpdated + " claims.";
            Console.WriteLine(processedMsg);
            log.Info(processedMsg);


        }


    }
}
