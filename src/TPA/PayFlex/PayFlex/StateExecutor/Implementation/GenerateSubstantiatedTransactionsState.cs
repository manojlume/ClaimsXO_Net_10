using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Utility;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CXCCore.Enterprise.Interface;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "Disposed in Finalizer")]
    public class GenerateSubstantiatedTransactionsState : CXCCore.StateExecutor.Implementation.AbsGenerateTransactionState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateSubstantiatedTransactionsState));

        protected DataTable dtSubstantiatedTransactionNotes = null;

        protected readonly HashSet<String> processedSubstantiatedTransaction = new HashSet<String>();
        private int totalTransactionCount;
        private string totalSubstantiatedTransactionAmountStr;

        ~GenerateSubstantiatedTransactionsState()
        {
            if (dtSubstantiatedTransactionNotes != null) dtSubstantiatedTransactionNotes.Dispose();

        }  

        protected override SqlWithParameters GetSelectSql()
        {
            return PayFlex_SQLSource.GenSelectSqlForSubstantiatedTransactionsState(tpaId);
        }


        protected override void AddAdditionalColumns(DataTable dtTransactions)
        {
            DataModelHandler.AddColumn(dtTransactions, PayFlex_Constants.COLUMN_TRANSACTION_TYPE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtTransactions, PayFlex_Constants.COLUMN_NOTE_DETAILS, DataModelHandler.DataColumnType.STRINGTYPE);

        }

        protected override void GetAdditionalData(IDataHandler dh = null)
        {
            if (isIncludeNoteDetails)
            {
                // Fetch notes information only if include note details config parameter is set true.
                dtSubstantiatedTransactionNotes = dh.GetDataTable(PayFlex_SQLSource.GenSelectSqlForSubstantiatedTransactionsNotes(tpaId));
                
                StringBuilder msg = new StringBuilder("Total no. of Notes records retreived for Substantiated Transactions  : ").Append(dtSubstantiatedTransactionNotes.Rows.Count);
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());
            }

        }

        protected override void MassageDataRow(DataRow drTransaction)
        {
            drTransaction[PayFlex_Constants.COLUMN_TRANSACTION_TYPE] = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_PARAM_GEN_SUBSTANT_TRANSACTION, PayFlex_Constants.CONFIG_PARAM_TRANSACTION_TYPE);
            string transactionId = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID);

            if (isIncludeNoteDetails) // Add notes information only if include note details config parameter is set true.
            {
                drTransaction[PayFlex_Constants.COLUMN_NOTE_DETAILS] = GetNoteDetails(transactionId);
            }

            //Add TransactionID to a list for updating transaction status later on.
            processedSubstantiatedTransaction.Add(transactionId);


        }


        protected override void MassageDataTable(IDataHandler dh, DataTable dtTransactions)
        {
            totalTransactionCount = dtTransactions.Rows.Count;
            if (isIncludeNoteDetails)
                totalSubstantiatedTransactionAmountStr = dtSubstantiatedTransactionNotes.AsEnumerable().Sum(x => x.Field<decimal>(PayFlex_Constants.COLUMN_AMOUNT)).ToString("#.##");
            else if (dtTransactions.Columns.Contains(PayFlex_Constants.COLUMN_AMOUNT))
                totalSubstantiatedTransactionAmountStr = dtTransactions.AsEnumerable().Sum(x => x.Field<decimal>(PayFlex_Constants.COLUMN_AMOUNT)).ToString("#.##");
        }

        protected override DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        {
            string outputFileName = System.IO.Path.GetFileName(outputFileNameWithPath);

            DataTable dtCheckSum = DataModelHandler.MakeCheckSumTable();

            DataRow drCheckSum = dtCheckSum.NewRow();
            drCheckSum[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drCheckSum[CoreConstants.DBCOLUMN_TYPE] = ClaimConstants.OUTPUT_CLAIM_FILE_TYPE_AUTOMATED;
            drCheckSum[CoreConstants.DBCOLUMN_SUBTYPE] = PayFlex_Constants.TARGET_SYSTEM_SUBSTANTIATION;
            drCheckSum[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
            drCheckSum[CoreConstants.DBCOLUMN_FILE_NAME] = outputFileName;
            drCheckSum[CoreConstants.DBCOLUMN_ROW_COUNT] = totalTransactionCount;
            drCheckSum[CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1] = totalSubstantiatedTransactionAmountStr;

            dtCheckSum.Rows.Add(drCheckSum);


            dtCheckSum.AcceptChanges();

            return dtCheckSum;
        }

        protected override void UpdateDataBeforeExit(IDataHandler dh, string tpaId)
        {
            #region Update Status columns from TBD to Y in SubstantiatedTransactionSubset table

            StringBuilder msg = new StringBuilder("Total no. of Substantiated Transactions need to be updated: ").Append(processedSubstantiatedTransaction.Count);
            log.Info(msg.ToString());
            Console.WriteLine(msg.ToString());

            int totalUpdateCountForSubstantiatedTransaction = 0;
            int subsetLength = 500;

            string subsetLengthstr = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, PayFlex_Constants.CONFIG_PARAM_UPDATE_COUNT_OF_TRANSACTIONS_PER_BATCH, false);
            if (!String.IsNullOrEmpty(subsetLengthstr))
            {
                subsetLength = int.Parse(subsetLengthstr);
            }

            for (int i = 0; i < processedSubstantiatedTransaction.Count; i = i + subsetLength)
            {
                IList<String> processedSubstantiatedTransactionSubset = processedSubstantiatedTransaction.Skip(i).Take(subsetLength).ToList();

                msg = new StringBuilder("Updating ").Append(processedSubstantiatedTransactionSubset.Count).Append(" Substantiated Transactions in this batch");
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());

                int updateCountForProcessedClaims = dh.UpdateData(PayFlex_SQLSource.GenUpdateSqlForConsolidatedTransactionProcessedStatusToYes(tpaId, processedSubstantiatedTransactionSubset));
                totalUpdateCountForSubstantiatedTransaction = totalUpdateCountForSubstantiatedTransaction + updateCountForProcessedClaims;

                msg = new StringBuilder("Updated Status for ").Append(updateCountForProcessedClaims).Append(" Substantiated Transactions rows in this batch");
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());

            }


            msg = new StringBuilder("Updated Status for a total of " + totalUpdateCountForSubstantiatedTransaction + " Substantiated Transactions rows");
            log.Info(msg.ToString());
            Console.WriteLine(msg.ToString());
            #endregion
        }

        private string GetNoteDetails(string transactionId)
        {
            StringBuilder noteDetail = new StringBuilder();

            string filterCriteria = CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID + "='" + transactionId + "'";
            DataRow[] transactionNotes = dtSubstantiatedTransactionNotes.Select(filterCriteria);

            foreach (var transactionNote in transactionNotes)
            {
                noteDetail.Append(transactionNote[CoreConstants.DBCOLUMN_NOTES]);
                noteDetail.Append(":");
            }

            return noteDetail.ToString().TrimEnd(':');
        }
    }
}
