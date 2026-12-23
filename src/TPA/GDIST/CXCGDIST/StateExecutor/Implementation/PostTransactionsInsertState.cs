using CXC.GDIST.Utility;
using CXC.PayFlex;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Text;

namespace CXC.GDIST.StateExecutor.Implementation
{
    public class PostTransactionsInsertState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PostTransactionsInsertState));
        protected override int Run()
        {
            int updateStatus = 0;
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

                int updatedRecordCount = dh.UpdateData(GDIST_SQLSource.GenUpdateProcessedSqlForFilteringPharmaTransactions(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append(" for ").Append(updatedRecordCount).Append(" pharma transactions.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //Locking Txns marked by TPA as "Not Needed"
                updatedRecordCount = dh.UpdateData(GDIST_SQLSource.GenUpdateProcessedSqlForLockedInDebitcardTransactions(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_LOCKED).Append(" for ").Append(updatedRecordCount).Append(" transactions marked as Not Needed and Received.");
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