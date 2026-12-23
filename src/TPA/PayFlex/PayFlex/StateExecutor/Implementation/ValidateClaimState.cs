using System;
using System.Text;
using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    class ValidateClaimState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateClaimState));

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            

            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                StringBuilder processedMsg = null;

              
                //int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlFoZeroAmtClaims(this.LifeCycle.TPAId));
                //processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);

                //updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForMissingEINInClaims(tpaId));
                //processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_EIN).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);

                int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForNoPartInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(PayFlex_Constants.CLAIM_PROCESSED_PARTICIPANT_SSN_MISSING).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForReversalClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(PayFlex_Constants.CLAIM_PROCESSED_ISREVERSAL).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForAdjustmentClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(PayFlex_Constants.CLAIM_PROCESSED_ISADJUSTMENT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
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
