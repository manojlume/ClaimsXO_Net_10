using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public class ResetXXOutConsolidatedClaimState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ResetXXOutConsolidatedClaimState));
        protected string state = null;
        protected string tpaId = null;
        int resetXXOutConsolidatedClaimsAfterDays = 70;
        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;
            
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                StringBuilder processedMsg = null;


                //Reset XX out TOBEMATCHED Consolidated Claims
                int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateStatusSqlToResetXXOutConsolidatedClaimsByStatus(tpaId, PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED, resetXXOutConsolidatedClaimsAfterDays));
                processedMsg = new StringBuilder("Reset Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //Reset XX out MATCHED Consolidated Claims
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateStatusSqlToResetXXOutConsolidatedClaimsByStatus(tpaId, PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED, resetXXOutConsolidatedClaimsAfterDays));
                processedMsg = new StringBuilder("Reset Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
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


        public override void InitFromConfig()
        {
            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;

            string resetXXOutConsolidatedClaimsAfterDaysStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_APPLY_PLAN_END, PayFlex_Constants.CONFIG_PARAM_DAYS_AFTER_COVERAGE_PERIOD, false);
            if (!String.IsNullOrEmpty(resetXXOutConsolidatedClaimsAfterDaysStr))
            {
                resetXXOutConsolidatedClaimsAfterDays = Convert.ToInt16(resetXXOutConsolidatedClaimsAfterDaysStr);
            }
        }
    }
}
