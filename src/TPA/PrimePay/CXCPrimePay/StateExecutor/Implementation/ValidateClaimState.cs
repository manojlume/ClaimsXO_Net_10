using System;
using System.Text;
using CXC.PrimePay.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.PrimePay.StateExecutor.Implementation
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
                    throw new CXCConfigException(new CXCExceptionContext { Comment = CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE });
                }
                StringBuilder processedMsg = null;
                

                //int updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForZeroAmtClaims(this.LifeCycle.TPAId));
                //processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);


                int updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForSubstantiationClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(PrimePay_Constants.CLAIM_PROCESSED_SUBSTANT).Append(" for ").Append(updatedRecordCount).Append(" Substantiation claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForMissingEINInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_EIN).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForInvalidGroup(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_INVGRP).Append(" for ").Append(updatedRecordCount).Append(" claims for non-eligible groups.");
                Console.WriteLine(processedMsg); 

                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForMissingPayorIDInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForInvalidParticipantClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" claims non-eligible participants.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForNoHistory(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_NOHISTORY).Append(" for ").Append(updatedRecordCount).Append(" Reversal and Adjusment claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForExpiredPlanClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_SERVICEDATEFILTER).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForDependentNotCoveredClaimsUsingCoverageType(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append(" for ").Append(updatedRecordCount).Append(" not covered dependent claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForDependentNotCoveredClaimsUsingSSN(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append(" for ").Append(updatedRecordCount).Append(" not covered dependent claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForDependentNotCoveredClaimsUsingName(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append(" for ").Append(updatedRecordCount).Append(" not covered dependent claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForNoAutoClaimsBasedOnClaimsCrossOver(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_NOTAUTOREIMBURSEMENT).Append(" for ").Append(updatedRecordCount).Append(" Participant has not elected Crossover.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForMissingProviderTaxId(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(PrimePay_Constants.CLAIM_PROCESSED_NOPROV).Append(" for ").Append(updatedRecordCount).Append(" medical claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForSpecialClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(PrimePay_Constants.CLAIM_PROCESSED_SPECIAL).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForClaimsWithMultipleSubscriberOrDependentIds(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(PrimePay_Constants.CLAIM_PROCESSED_INVALID_ELIGIBILITY_RECORD).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                 
               
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
        }

    }
}
