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
    public class ValidateDebitCardTransactionState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateDebitCardTransactionState));
        protected override int Run()
        {
            int updateStatus = 0;
            int xOutTransactionsAfterDays = 550;
            IDataHandler dh = DataHandler.Instance;

            string tpaId = LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                StringBuilder processedMsg = null;

                int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForLockedInDebitcardTransaction(LifeCycle.TPAId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_LOCKED).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForInvalidChannelTransactions(LifeCycle.TPAId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_INVALID_CHANNEL).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForInvalidEligibilityChannelTransactions(LifeCycle.TPAId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_INVALID_ELIGIBLE_CHANNEL).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlFoInvalidGroupTransactions(LifeCycle.TPAId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_INVALID_GROUP).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForNoSubstantTransactions(LifeCycle.TPAId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_NOT_ELIGIBLE_FOR_SUBSTANTIATION).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                #region Mark OLDTRAN Transaction
                string daysAfterCoveragePeriod = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_APPLY_PLAN_END, PayFlex_Constants.CONFIG_PARAM_DAYS_AFTER_COVERAGE_PERIOD, false);
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForOldUnprocessedTransaction(tpaId, daysAfterCoveragePeriod));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_OLD_TRANSACTION).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                #endregion

                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForValidTransactions(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                #region X Out Transactions

                //Get the configure number of days after which Transactions are required to be Xed out
                string xOutTransactionsAfterDaysStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_APPLY_PLAN_END, PayFlex_Constants.CONFIG_PARAM_XOUT_INVGRP_AND_NOSUBSTANT_DAYS_AFTER_SERVICE_DATE, false);
                if (!String.IsNullOrEmpty(xOutTransactionsAfterDaysStr))
                {
                    xOutTransactionsAfterDays = Convert.ToInt16(xOutTransactionsAfterDaysStr);
                }

                //XOut INVGRP transactions
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlToXOutTransactionsByStatus(tpaId, PayFlex_Constants.TRANSACTION_STATUS_INVALID_GROUP, xOutTransactionsAfterDays));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_X_INVALID_GROUP).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //XOut NOSUBSTANT transactions
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlToXOutTransactionsByStatus(tpaId, PayFlex_Constants.TRANSACTION_STATUS_NOT_ELIGIBLE_FOR_SUBSTANTIATION, xOutTransactionsAfterDays));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_X_NOT_ELIGIBLE_FOR_SUBSTANTIATION).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                //XX Out not valid NOMATCH transactions
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlToXXOutTransactionsByStatus(tpaId, PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_XX_COULD_NOT_MATCH).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //XX Out not valid NOCLAIMS transactions
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlToXXOutTransactionsByStatus(tpaId, PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_XX_NO_CLAIMS_TO_MATCH).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                #endregion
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