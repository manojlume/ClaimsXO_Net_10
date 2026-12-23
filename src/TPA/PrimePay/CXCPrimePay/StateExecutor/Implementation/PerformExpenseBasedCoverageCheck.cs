using System;
using System.Text;
using CXC.PrimePay.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    public class PerformExpenseBasedCoverageCheck : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(PerformExpenseBasedCoverageCheck));

        protected override int Run()
        {
            int result = 0;
            IDataHandler dh = DataHandler.Instance;


            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {


                int updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlToStoreOriginalAmounts(tpaId));
                StringBuilder processedMsg = new StringBuilder("Stored original Expense amounts for ").Append(updatedRecordCount).Append(" Medical and Pharma claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //Set ExpenseBucketCoverage claims

                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlForExpenseBucketCoverageClaims(tpaId));
                processedMsg = new StringBuilder("Set ExpenseBucketCoverage for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlToResetAmount(tpaId, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH, ClaimConstants.EXPENSE_BUCKET_COPAY));
                processedMsg = new StringBuilder("Reset Copay for ").Append(updatedRecordCount).Append(" Medical claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlToResetAmount(tpaId, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH, ClaimConstants.EXPENSE_BUCKET_DEDUCTIBLE));
                processedMsg = new StringBuilder("Reset Deductible for ").Append(updatedRecordCount).Append(" Medical claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlToResetAmount(tpaId, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH, ClaimConstants.EXPENSE_BUCKET_COINS));
                processedMsg = new StringBuilder("Reset Coins for ").Append(updatedRecordCount).Append(" Medical claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlToResetAmount(tpaId, ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA, ClaimConstants.EXPENSE_BUCKET_COPAY));
                processedMsg = new StringBuilder("Reset Copay for ").Append(updatedRecordCount).Append(" Pharma claim.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlToResetAmount(tpaId, ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA, ClaimConstants.EXPENSE_BUCKET_DEDUCTIBLE));
                processedMsg = new StringBuilder("Reset Deductible for ").Append(updatedRecordCount).Append(" Pharma claims");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlToResetAmount(tpaId, ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA, ClaimConstants.EXPENSE_BUCKET_COINS));
                processedMsg = new StringBuilder("Reset Coins for ").Append(updatedRecordCount).Append("Pharma  claims");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateProcessedSqlForNoExpenseCovered(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_EXPENSE_NOT_COVERED).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                

            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                result = -1;
            }

            return result;
        }
    }
}
