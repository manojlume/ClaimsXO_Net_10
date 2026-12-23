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
    public class XOutValidTransactionsState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(XOutValidTransactionsState));
        protected string state = null;
        protected string tpaId = null;
        int xOutTransactionsAfterDays = 70;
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

                //Xout valid CXCSUBSTANT Transactions
                int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateStatusSqlToXOutValidTransactionsByStatus(tpaId, PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED, xOutTransactionsAfterDays));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_X_CXC_SUBSTANTIATED).Append(" for ").Append(updatedRecordCount).Append(" CXC Subtantiated transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                //Xout valid NOCLAIMS Transactions
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateStatusSqlToXOutValidTransactionsByStatus(tpaId,PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH, xOutTransactionsAfterDays));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_X_NO_CLAIMS_TO_MATCH).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //Xout valid NOMATCH Transactions
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateStatusSqlToXOutValidTransactionsByStatus(tpaId,PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH, xOutTransactionsAfterDays));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_X_COULD_NOT_MATCH).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //Change status from XNOMATCH to XNOCLAIMS for channel-specific employers - this will only work if consolidated claims are Xed out first.
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForXedOutTransactionsWithNoClaimsToMatchForChannelSpecificEmployers(tpaId));
                processedMsg = new StringBuilder("Changed Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_X_NO_CLAIMS_TO_MATCH).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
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

            string xOutTransactionsAfterDaysStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_APPLY_PLAN_END, PayFlex_Constants.CONFIG_PARAM_DAYS_AFTER_COVERAGE_PERIOD, false);
            if (!String.IsNullOrEmpty(xOutTransactionsAfterDaysStr))
            {
                xOutTransactionsAfterDays = Convert.ToInt16(xOutTransactionsAfterDaysStr);
            }
        }

    }
}