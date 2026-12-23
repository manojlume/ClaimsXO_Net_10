using System;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.GDI.StateExecutor.Implementation
{

    class UpdateClaimPostAggregateState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateClaimPostAggregateState));

        private IDataHandler dh = DataHandler.Instance;
        protected string tpaId = null;
        protected string carrierId = null;
        private int payTheProviderClaimsMinimumAmount = 0;


        protected override int Run()
        {
            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());
            string processedMsg;

            try
            {
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                
                #endregion validate inputs

                if (payTheProviderClaimsMinimumAmount > 0)
                {
                    int updateResetPayTheProviderCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToResetPayTheProviderClaimsBelowThresholdAmount(tpaId, payTheProviderClaimsMinimumAmount));
                    processedMsg = "No. of PayTheProvider claims with net amount below threshold for which PayTheProvider was reset : " + updateResetPayTheProviderCount;
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                }


                int updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForCXCInsertedNegativeClaim(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM + " for " + updatedRecordCount + " LH1 Pharma claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                status = -1;

            }
            return status;
        }


        public override void InitFromConfig()
        {
            base.InitFromConfig();

            string minimumAmountForPayTheProviderClaimsStr = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, null, this.LifeCycle.State, GDI_Constants.CONFIG_PARAM_MINIMUM_AMOUNT_FOR_PAY_THE_PROVIDER, false);
            payTheProviderClaimsMinimumAmount = Convert.ToInt16(minimumAmountForPayTheProviderClaimsStr);

        }
    }
}
