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
    public class ResetXXOutDebitCardTransactionState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ResetXXOutDebitCardTransactionState));
        protected string state = null;
        protected string tpaId = null;
        int resetXXOutDebitCardTransactionsAfterDays = 70;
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


                //Reset XX out NOMATCH DebitCard Transactions
                int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateStatusSqlToResetXXOutTransactionsByStatus(tpaId, PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH, resetXXOutDebitCardTransactionsAfterDays));
                processedMsg = new StringBuilder("Reset Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append(" for ").Append(updatedRecordCount).Append(" ").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //Reset XX out NOCLAIMS DebitCard Transactions
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateStatusSqlToResetXXOutTransactionsByStatus(tpaId, PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH, resetXXOutDebitCardTransactionsAfterDays));
                processedMsg = new StringBuilder("Reset Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append(" for ").Append(updatedRecordCount).Append(" ").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append(" transactions.");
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

            string resetXXOutDebitCardTransactionsAfterDaysStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_APPLY_PLAN_END, PayFlex_Constants.CONFIG_PARAM_DAYS_AFTER_COVERAGE_PERIOD, false);
            if (!String.IsNullOrEmpty(resetXXOutDebitCardTransactionsAfterDaysStr))
            {
                resetXXOutDebitCardTransactionsAfterDays = Convert.ToInt16(resetXXOutDebitCardTransactionsAfterDaysStr);
            }
        }
    }
}
