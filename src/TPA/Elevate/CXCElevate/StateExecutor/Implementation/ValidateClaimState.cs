using CXC.Elevate.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Text;

namespace CXC.Elevate.StateExecutor.Implementation
{
    public class ValidateClaimState : LifeCycleStateExecutor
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


                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForMissingPayorIDInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(Elevate_SQLSource.GenUpdateProcessedSqlForInvalidParticipantInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(Elevate_SQLSource.GenUpdateProcessedSqlForExpiredPlanClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_SERVICEDATEFILTER).Append(" for ").Append(updatedRecordCount).Append(" claims.");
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
