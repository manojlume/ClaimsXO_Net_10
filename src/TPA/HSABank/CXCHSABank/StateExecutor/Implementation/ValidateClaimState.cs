using CXC.HSABank.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Text;

namespace CXC.HSABank.StateExecutor.Implementation
{
    public class ValidateClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateClaimState));
        private string listOfCarriersExcludedForPharmaClaimsFilter;

        public override void InitFromConfig()
        {
            base.InitFromConfig();
            listOfCarriersExcludedForPharmaClaimsFilter = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, CoreConstants.CONFIG_STATE_VALIDATE_CLAIM, HSABank_Constants.CONFIG_PARAM_LIST_OF_CARRIERS_EXCLUDED_FOR_PHARMA_CLAIMS_FILTER, false);
        }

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

            

                int updatedRecordCount = dh.UpdateData(HSABank_SQLSource.GenUpdateProcessedSqlToFilterPharmaClaims(tpaId, listOfCarriersExcludedForPharmaClaimsFilter.ToStringList()));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append(" for ").Append(updatedRecordCount).Append(" Pharma claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(HSABank_SQLSource.GenUpdateProcessedSqlToFilterReversalsAndAdjustmentsClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append(" for ").Append(updatedRecordCount).Append(" Reversal or Adjustment claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);



                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForMissingEINInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_EIN).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(HSABank_SQLSource.GenUpdateProcessedSqlForInvalidGroupInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_INVGRP).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForMissingPayorIDInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(HSABank_SQLSource.GenUpdateProcessedSqlForInvalidParticipantInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(HSABank_SQLSource.GenUpdateProcessedSqlForExpiredPlanClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_SERVICEDATEFILTER).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);



                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateSqlForProcessedDateForManualClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed Date for ").Append(updatedRecordCount).Append(" claims with manual flag.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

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
