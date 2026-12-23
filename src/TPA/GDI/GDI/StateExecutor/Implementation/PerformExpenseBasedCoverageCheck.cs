using System;
using System.Text;
using CXC.GDI.Utility;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore;


namespace CXC.GDI.StateExecutor.Implementation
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

                 int updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToStoreOriginalAmountsInMedicalClaims(tpaId));
                 StringBuilder processedMsg = new StringBuilder("Stored original Expense amounts for " ).Append(updatedRecordCount).Append(" medical, medicare claims and other medical.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);


                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToStoreOriginalAmountsInPharmaClaims(tpaId));
                 processedMsg = new StringBuilder("Stored original Expense amounts for ").Append(updatedRecordCount).Append(" pharma claims.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);

                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToStoreOriginalAmountsInDentalClaims(tpaId));
                 processedMsg = new StringBuilder("Stored original Expense amounts for ").Append(updatedRecordCount).Append(" dental claims.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);


                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToResetMedicalCopay(tpaId));
                 processedMsg = new StringBuilder("Reset Medical Copay ").Append(updatedRecordCount).Append(" claims.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);

                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToResetMedicalDeductible(tpaId));
                 processedMsg = new StringBuilder("Reset Medical Deductible ").Append(updatedRecordCount).Append(" claims.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);


                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToResetMedicalCoins(tpaId));
                 processedMsg = new StringBuilder("Reset Medical Coins ").Append(updatedRecordCount).Append(" claims.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);


                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToResetPharmaCopay(tpaId));
                 processedMsg = new StringBuilder("Reset Pharma Copay ").Append(updatedRecordCount).Append(" claims.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);


                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToResetPharmaDeductible(tpaId));
                 processedMsg = new StringBuilder("Reset Pharma Deductible ").Append(updatedRecordCount).Append(" claims.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);


                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToResetPharmaCoins(tpaId));
                 processedMsg = new StringBuilder("Reset Pharma Coins ").Append(updatedRecordCount).Append(" claims.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);

                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToResetDentalTotalPatientLiability(tpaId));
                 processedMsg = new StringBuilder("Reset Dental ").Append(updatedRecordCount).Append(" claims.");
                 Console.WriteLine(processedMsg);
                 log.Info(processedMsg);


                 updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNoExpenseCovered(tpaId));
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
