using System;
using System.Text;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class ValidateClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateClaimState));

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            Security cxcSecurity = new Security();

            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlFoZeroAmtClaims(this.LifeCycle.TPAId));
                string processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlForSAAIdInClaims(tpaId));
                processedMsg = "Set Processed to " + TASC_Constants.CLAIM_PROCESSED_SAAID + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForMissingEINInClaims(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_MISSING_EIN + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForInvalidParticipantInClaims(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForInvalidTPAParticipantInClaims(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_INVALID_TPA_PARTICIPANT + " for " + updatedRecordCount + " ABCBS Medical & Pharma claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);



                updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlForACHClaims(tpaId));
                processedMsg = "Set Processed to " +TASC_Constants.CLAIM_PROCESSED_ACH + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);



                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForExpiredPlanClaims(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_SERVICEDATEFILTER + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);



                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForNonAutoReimbursementClaims(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_NOTAUTOREIMBURSEMENT + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForReversalForDeniedClaims(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_REVERSAL_FOR_DENIED + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForOtherPR(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_OTHERPR + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlForNoHistory(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_NOHISTORY + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);



                updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlForWithHistoryWithLegacyId());
                processedMsg = "Set Processed to " + TASC_Constants.CLAIM_PROCESSED_SENTTOTAR + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);



                //updatedRecordCount = dh.updateData(SQLSource.genUpdateProcessedSqlForWithHistoryWithNoTASCIdAndWithRA());
                //processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_NOTSENTTOTWI + " for " + updatedRecordCount + " claims.";
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);



                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForNOFSADeniedClaims(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_NOFSA + " for " + updatedRecordCount + " Denied claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForDeniedClaim(tpaId));
                processedMsg = "No. of Denied Claims To Be Processed = " + updatedRecordCount;
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + ".\r\n" + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                updateStatus = -1;
            }

            return updateStatus;
        }




    }
}
