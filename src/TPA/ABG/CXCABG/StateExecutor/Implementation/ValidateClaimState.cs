using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility.CustomException;
using CXCSecurity.Source.Implementation;
using log4net;
using System;
using CXCCore.Utility;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXC.ABG.Utility;

namespace CXC.ABG.StateExecutor.Implementation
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


                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForMissingEINInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_EIN).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(ABG_SQLSource.GenUpdateProcessedSqlForInvalidGroup(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_INVGRP).Append(" for ").Append(updatedRecordCount).Append(" claims for non-eligible groups.");
                Console.WriteLine(processedMsg);

                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForMissingPayorIDInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForExpiredPlanClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to " + ClaimConstants.CLAIM_PROCESSED_SERVICEDATEFILTER + " for " + updatedRecordCount + " claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForNoHistory(tpaId));
                processedMsg = new StringBuilder("Set Processed to " + ClaimConstants.CLAIM_PROCESSED_NOHISTORY + " for " + updatedRecordCount + " claims.");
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
