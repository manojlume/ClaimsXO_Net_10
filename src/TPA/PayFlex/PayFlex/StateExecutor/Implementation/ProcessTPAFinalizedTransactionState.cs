using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using Microsoft.Data.SqlClient;
using System.Threading;
using CXCCore.Utility.CustomException;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class ProcessTPAFinalizedTransactionState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ProcessTPAFinalizedTransactionState));
        protected string state = null;
        protected string tpaId = null;

        long totalNoOffinalizedTransactionsToBeProcessed = 0;
        long totalNoOfRowsInsertedInReversalHistory = 0;
        long totalNoOfClaimsReversed = 0;
        long totalNoOfRowsDeletedFromSubstantiatedTransactions = 0;
        long totalNoOfTransactionsLocked = 0;
        long totalNoOfFinalizedTransactionsProcessed = 0;


        protected override int Run()
        {
            int insertStatus = 0;
            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;
            

            try
            {

                SqlWithParameters sqlWithParameters = PayFlex_SQLSource.GetSqlForCountOfPendingTPAFinalizedTransactions(tpaId);
                DataTable dtTPAFinalizedTransactionCount = dh.GetDataTable(sqlWithParameters);
                totalNoOffinalizedTransactionsToBeProcessed = Helper.GetLongValue(dtTPAFinalizedTransactionCount.Rows[0], CoreConstants.DBCOLUMN_COUNT);
                processedMsg = new StringBuilder("Count of finalized Transactions to be processed: ").Append(totalNoOffinalizedTransactionsToBeProcessed);
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                if (totalNoOffinalizedTransactionsToBeProcessed == 0)
                    return insertStatus;
                    

                UpdateDatabaseForUnsubstantiatedTPAFinalizedTransactions(dh);


                sqlWithParameters = PayFlex_SQLSource.GetSqlForPendingTPAFinalizedTransactions(tpaId);
                DataTable dtTPAFinalizedTransaction = dh.GetDataTable(sqlWithParameters);
                processedMsg = new StringBuilder("Count of pending Substantiated TPA finalized Transactions: ").Append(dtTPAFinalizedTransaction.Rows.Count);
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                int i = 1;
                foreach (DataRow drTPAFinalizedTransaction in dtTPAFinalizedTransaction.Rows)
                {
                    
                    string tpaFinalizedTransactionId = Helper.GetStringValue(drTPAFinalizedTransaction, PayFlex_Constants.COLUMN_TPA_TRANSACTION_ID);
                    processedMsg = new StringBuilder(i.ToString()).Append(": Processing TPA finalized TransactionId ").Append(tpaFinalizedTransactionId).Append("...");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);

                    ReverseAndLockSubstantiatedTPAFinalizedTransactions(dh, tpaFinalizedTransactionId);
                    i++;
                }


                LogOverallSummary();


                if (totalNoOffinalizedTransactionsToBeProcessed != totalNoOfFinalizedTransactionsProcessed || 
                    totalNoOffinalizedTransactionsToBeProcessed !=totalNoOfTransactionsLocked )
                {
                    throw new CXCException(new CXCExceptionContext { Comment = "Counts mismatch. Not all finalized Transactions were successfully processed." });
                }

            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                LogOverallSummary();
                insertStatus = -1;
            }
            return insertStatus;
        }
        

        private void UpdateDatabaseForUnsubstantiatedTPAFinalizedTransactions(IDataHandler dh)
        {
            long noOfTransactionsLocked = 0;
            long noOfFinalizedTransactionsProcessed = 0;

            StringBuilder processedMsg = null;
            long updatedRecordCount = 0;
            SqlWithParameters sqlWithParameters = null;

            sqlWithParameters = PayFlex_SQLSource.GetSqlToForUnsubstantiatedTPAFinalizedTransactions(LifeCycle.TPAId);
            DataTable dtUnmatchedTPAFinalizedTransaction = dh.GetDataTable(sqlWithParameters);
            processedMsg = new StringBuilder("No. of unsubstantiated TPA finalized Transactions: ").Append(dtUnmatchedTPAFinalizedTransaction.Rows.Count);
            Helper.LogAndOrWriteToConsole(log, processedMsg);
            if (dtUnmatchedTPAFinalizedTransaction.Rows.Count > 0)
            {
                using (SqlConnection sqlConnection = dh.GetNewConnection())
                {
                    SqlTransaction sqlTransaction = dh.BeginNewTransactionForConnection(sqlConnection);
                    try
                    {
                        // mark finalized Transactions as processed in FinalizedTransaction table (only there does not exist same txn with diff ein which is substantiated)
                        sqlWithParameters = PayFlex_SQLSource.GetUpdateProcessedSqlForUnsubstantiatedTPAFinalizedTransactions(LifeCycle.TPAId);
                        updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                        processedMsg = new StringBuilder("No. of unsubstantiated TPA finalized Transactions set to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append(" in FinalizedTransaction table: ").Append(updatedRecordCount);
                        Helper.LogAndOrWriteToConsole(log, processedMsg);
                        noOfFinalizedTransactionsProcessed += updatedRecordCount;
                        

                        foreach (DataRow drUnmatchedTPAFinalizedTransaction in dtUnmatchedTPAFinalizedTransaction.Rows)
                        {
                            string tpaFinalizedTransactionId = Helper.GetStringValue(drUnmatchedTPAFinalizedTransaction, PayFlex_Constants.COLUMN_TPA_TRANSACTION_ID);
                            long finalizedTxnCXCId = Helper.GetLongValue(drUnmatchedTPAFinalizedTransaction, CoreConstants.DBCOLUMN_ID);


                            // lock TPA finalized Transaction in DCT table
                            sqlWithParameters = PayFlex_SQLSource.GetUpdateSqlToLockUnsubstantiatedTPAFinalizedTransaction(LifeCycle.TPAId, finalizedTxnCXCId);
                            updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                            if (updatedRecordCount != 1)
                            {
                                processedMsg = new StringBuilder("Error locking unsubstantiated TPA finalized Transaction ").Append(tpaFinalizedTransactionId).Append(" in DebitCardTransaction table: ");
                                Helper.LogAndOrWriteToConsole(log, processedMsg);

                                throw new CXCException(new CXCExceptionContext { Comment = processedMsg.ToString() });
                            }
                            
                            noOfTransactionsLocked += updatedRecordCount;
                             

                        }
                        processedMsg = new StringBuilder("No. of unsubstantiated TPA finalized Transactions Locked in DebitCardTransaction table: ").Append(noOfTransactionsLocked);
                        Helper.LogAndOrWriteToConsole(log, processedMsg);

                        sqlTransaction.Commit();

                       
                        totalNoOfTransactionsLocked += noOfTransactionsLocked;
                        totalNoOfFinalizedTransactionsProcessed += noOfFinalizedTransactionsProcessed;
                    }
                    catch (Exception ex)
                    {
                        StringBuilder errorMsg = new StringBuilder("Error updating database for unsubstantiated TPA finalized Transactions in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                        Console.WriteLine(errorMsg);
                        log.Error(errorMsg);

                        try
                        {
                            processedMsg = new StringBuilder("Rolling back because an exception was encountered...");
                            log.Info(processedMsg);
                            Console.WriteLine(processedMsg.ToString());

                            sqlTransaction.Rollback();
                            Thread.Sleep(60);

                            processedMsg = new StringBuilder("Roll back complete");
                            log.Info(processedMsg);
                            Console.WriteLine(processedMsg.ToString());
                        }
                        catch (Exception ex2)
                        {
                            errorMsg = new StringBuilder("Error rolling back database update for unsubstantiated TPA finalized Transactions.\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                            log.Error(errorMsg);
                        }

                        throw new CXCException(new CXCExceptionContext { Comment= errorMsg.ToString() }, ex);
                    }
                }
            }

        }
        

        private void ReverseAndLockSubstantiatedTPAFinalizedTransactions(IDataHandler dh, string tpaFinalizedTransactionId)
        {

            StringBuilder processedMsg = null;

            SqlWithParameters sqlWithParameters = PayFlex_SQLSource.GetSqlForSubstantiationInfoOfTransaction(tpaId, tpaFinalizedTransactionId);
            DataTable dtSubstantiationInfo = dh.GetDataTable(sqlWithParameters);
            processedMsg = new StringBuilder("No. of Substantiation Info rows retrieved for TPA finalized Transaction Id ").Append(tpaFinalizedTransactionId).Append(": ").Append(dtSubstantiationInfo.Rows.Count);
            Helper.LogAndOrWriteToConsole(log, processedMsg);

            if (dtSubstantiationInfo != null && dtSubstantiationInfo.Rows.Count > 0)
            {

                #region collect  info for all related Transactions  & Claims
                DataTable dtReversalHistory = DataModelHandler.MakeReversalHistoryTable();
                IDictionary<String, double> claimsWithPutBackAmt = new Dictionary<String, double>();
                foreach (DataRow drSubstantiationInfo in dtSubstantiationInfo.Rows)
                {
                    AddRowInReversalHistoryDataTable(dtReversalHistory, tpaFinalizedTransactionId, drSubstantiationInfo);
                    CollectPutBackAmount(drSubstantiationInfo, claimsWithPutBackAmt);
                }
                #endregion collect info for all related Transactions & Claims

                processedMsg = new StringBuilder("Total Putback amounts for all claims related to finalized Transaction Id ").Append(tpaFinalizedTransactionId);
                Helper.LogAndOrWriteToConsole(log, processedMsg,false,false);
                foreach (string claimNumberWithId in claimsWithPutBackAmt.Keys)
                {
                    processedMsg = new StringBuilder("    Claim Number ").Append(claimNumberWithId).Append(": ").Append(claimsWithPutBackAmt[claimNumberWithId]);
                    Helper.LogAndOrWriteToConsole(log, processedMsg, false, false);
                }

                UpdateDatabaseForSubstantiatedTPAFinalizedTransaction(dh, tpaFinalizedTransactionId, dtReversalHistory, claimsWithPutBackAmt);

            }
            else
            {
                processedMsg = new StringBuilder("There are no Claims associated with ").Append(" substantiated finalized Transaction Id ").Append(tpaFinalizedTransactionId);
                log.Error(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());

                throw new CXCException(new CXCExceptionContext { Comment = "Substantiated TPA finalized Transaction has no rows in SubstantiatedTransaction table " });
            }

            processedMsg = new StringBuilder("Completed Reversing for TPA finalized Transaction ").Append(tpaFinalizedTransactionId);
            Helper.LogAndOrWriteToConsole(log, processedMsg);
        }
        

        private void AddRowInReversalHistoryDataTable(DataTable dtReversalHistory, string tpaFinalizedTransactionId, DataRow drSubstantiationInfo)
        {
            
            DataRow drReversalHistory = dtReversalHistory.NewRow();
            drReversalHistory[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drReversalHistory[CoreConstants.DBCOLUMN_FINALIZED_TPA_TRANSACTION_ID] = tpaFinalizedTransactionId;
            drReversalHistory[CoreConstants.DBCOLUMN_FINALIZED_CONSOLIDATED_CLAIM_ID] = DBNull.Value;
            drReversalHistory[CoreConstants.DBCOLUMN_FINALIZED_CLAIM_NUMBER] = DBNull.Value;
            drReversalHistory[CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID] = tpaFinalizedTransactionId;
            drReversalHistory[CoreConstants.DBCOLUMN_CONSOLIDATED_CLAIM_ID] = drSubstantiationInfo[PayFlex_Constants.COLUMN_CONSOLIDATED_CLAIM_ID];
            drReversalHistory[CoreConstants.DBCOLUMN_CLAIM_NUMBER] =  drSubstantiationInfo[CoreConstants.DBCOLUMN_CLAIM_NUMBER];
            drReversalHistory[CoreConstants.DBCOLUMN_TRANSACTION_AMOUNT] = drSubstantiationInfo[CoreConstants.DBCOLUMN_TRANSACTION_AMOUNT];
            drReversalHistory[CoreConstants.DBCOLUMN_CLAIM_BALANCE_AMOUNT] = drSubstantiationInfo[CoreConstants.DBCOLUMN_CLAIM_BALANCE_AMOUNT];
            drReversalHistory[CoreConstants.DBCOLUMN_MATCHED_AMOUNT] = drSubstantiationInfo[CoreConstants.DBCOLUMN_MATCHED_AMOUNT];
            drReversalHistory[CoreConstants.DBCOLUMN_MATCHING_RULE] = drSubstantiationInfo[CoreConstants.DBCOLUMN_MATCHING_RULE];
            drReversalHistory[CoreConstants.DBCOLUMN_TRANSACTION_STATUS] = drSubstantiationInfo[CoreConstants.DBCOLUMN_TRANSACTION_STATUS];
            drReversalHistory[CoreConstants.DBCOLUMN_CLAIM_STATUS] = drSubstantiationInfo[CoreConstants.DBCOLUMN_CLAIM_STATUS];
            drReversalHistory[CoreConstants.DBCOLUMN_SUBSTANTIATION_DATE_TIME] = drSubstantiationInfo[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE];
            drReversalHistory[CoreConstants.DBCOLUMN_REVERSAL_DATE_TIME] = DateTime.Now;
            drReversalHistory[CoreConstants.DBCOLUMN_CXC_SUBSTANTIATED_TRANSACTION_ID] = drSubstantiationInfo[CoreConstants.DBCOLUMN_ID];
            drReversalHistory[CoreConstants.DBCOLUMN_TRANSACTION_ID] = drSubstantiationInfo[CoreConstants.DBCOLUMN_TRANSACTION_ID];
            dtReversalHistory.Rows.Add(drReversalHistory);
        }
        

        private void UpdateDatabaseForSubstantiatedTPAFinalizedTransaction(IDataHandler dh, string tpaFinalizedTransactionId, DataTable dtReversalHistory, IDictionary<String, double> claimsWithPutBackAmt)
        {
            long noOfRowsInsertedInReversalHistory = 0;
            long noOfClaimsReversed = 0;
            long noOfRowsDeletedFromSubstantiatedTransactions = 0;
            long noOfTransactionsLocked = 0;
            long noOfFinalizedTransactionsProcessed = 0;


            StringBuilder processedMsg = null;
            long updatedRecordCount = 0;
            SqlWithParameters sqlWithParameters = null;
            using (SqlConnection sqlConnection = dh.GetNewConnection())
            {
                SqlTransaction sqlTransaction = dh.BeginNewTransactionForConnection(sqlConnection);
                try
                {
                    noOfRowsInsertedInReversalHistory = dh.InsertBulkData(dtReversalHistory, sqlConnection, sqlTransaction);
                    processedMsg = new StringBuilder("No. of Rows inserted into ReversalHistory for TPA finalized TransactionId ").Append(tpaFinalizedTransactionId).Append(" :").Append(noOfRowsInsertedInReversalHistory);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                     
                    


                    //update CC to MATCHED, XXMATCHED, TOBEMATCHED,XXTOBEMATCHED based on the new Balance amount
                    bool ignoreCopay = CheckIgnoreCoPayFlagValue();
                    foreach (string claimNumberWithId in claimsWithPutBackAmt.Keys)
                    {
                        long consolidatedClaimId = Convert.ToInt64(claimNumberWithId.Split('-')[1]);
                        sqlWithParameters = PayFlex_SQLSource.GetUpdateSqlToReverseConsolidatedClaim(LifeCycle.TPAId, consolidatedClaimId, Math.Round(claimsWithPutBackAmt[claimNumberWithId], 2), ignoreCopay);
                        updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                        processedMsg = new StringBuilder("Reversed ").Append(updatedRecordCount).Append(" row(s) for Claim Number :").Append(claimNumberWithId);
                        Helper.LogAndOrWriteToConsole(log, processedMsg, false, false);
                        noOfClaimsReversed++;

                    }
                    processedMsg = new StringBuilder("No. of Claims Reversed in ConsolidatedClaim table for TPA finalized TransactionId : ").Append(noOfClaimsReversed);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    

                   

                    //delete all records from SubstantiatedTxn table
                    sqlWithParameters = PayFlex_SQLSource.GetDeleteSqlForSubstantiatedTransactionForTPAFinalizedTransaction(LifeCycle.TPAId, tpaFinalizedTransactionId);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                    processedMsg = new StringBuilder("No. of rows deleted from SubstantiatedTransaction table for TPA finalized TransactionId ").Append(tpaFinalizedTransactionId).Append(": ").Append(updatedRecordCount);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    noOfRowsDeletedFromSubstantiatedTransactions += updatedRecordCount;
                   


                    // lock finalized Txns in DCT table for Substantiated Txn 
                    sqlWithParameters = PayFlex_SQLSource.GetUpdateSqlToLockSubstantiatedTPAFinalizedTransaction(LifeCycle.TPAId, tpaFinalizedTransactionId);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                    //Note: Commenting this out for now because of the presence of dup Txns with diff EINs. May have to uncomment them later once these are all purged from our system
                    //if (updatedRecordCount != 1)
                    //{
                    //    processedMsg = new StringBuilder("Error Locking substantiated TPA finalized Transaction ").Append(tpaFinalizedTransactionId).Append(" in DebitCardTransaction table ");
                    //    throw new CXCException(new CXCExceptionContext { Comment = processedMsg.ToString() });
                    //}
                    processedMsg = new StringBuilder("Locked TPA substantiated finalized Transaction ").Append(tpaFinalizedTransactionId).Append(" in DebitCardTransaction table ");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    noOfTransactionsLocked += updatedRecordCount;

                


                    // mark finalized Txn as Processed in FinalizedTransaction table
                    sqlWithParameters = PayFlex_SQLSource.GetUpdateProcessedSqlForSubstantiatedTPAFinalizedTransaction(LifeCycle.TPAId, tpaFinalizedTransactionId);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                    if (updatedRecordCount != 1)
                    {
                        processedMsg = new StringBuilder("Error setting TPA finalized Transaction ").Append(tpaFinalizedTransactionId).Append(" to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append(" in FinalizedTransaction table ");
                        throw new CXCException(new CXCExceptionContext { Comment = processedMsg.ToString() });
                    }
                    processedMsg = new StringBuilder("Set TPA finalized Transaction ").Append(tpaFinalizedTransactionId).Append(" to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append(" in FinalizedTransaction table ");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    noOfFinalizedTransactionsProcessed += updatedRecordCount;
                    

                    sqlTransaction.Commit();

                    totalNoOfRowsInsertedInReversalHistory += noOfRowsInsertedInReversalHistory;
                    totalNoOfClaimsReversed += noOfClaimsReversed;
                    totalNoOfRowsDeletedFromSubstantiatedTransactions += noOfRowsDeletedFromSubstantiatedTransactions;
                    totalNoOfTransactionsLocked += noOfTransactionsLocked;
                    totalNoOfFinalizedTransactionsProcessed += noOfFinalizedTransactionsProcessed;
                    
                }
                catch (Exception ex)
                {
                    StringBuilder errorMsg = new StringBuilder("Error updating database for TPA finalized Transaction ").Append(tpaFinalizedTransactionId).Append(" in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                    log.Error(errorMsg);
                    Console.WriteLine(errorMsg.ToString());

                    try
                    {
                        processedMsg = new StringBuilder("Rolling back because an exception was encountered...");
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg.ToString());

                        sqlTransaction.Rollback();
                        Thread.Sleep(60);

                        processedMsg = new StringBuilder("Roll back complete");
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg.ToString());
                    }
                    catch (Exception ex2)
                    {
                        errorMsg = new StringBuilder("Error rolling back database update for TPA finalized Transaction ").Append(tpaFinalizedTransactionId).Append(".\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                        log.Error(errorMsg);
                    }

                    throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() }, ex);
                }
            }

        }


        private bool CheckIgnoreCoPayFlagValue()
        {
            string ignoreCopayStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(PayFlex_Constants.CONFIG_STATE_CONSOLIDATE_CLAIM, CoreConstants.CONFIG_GROUP_FLAGS), PayFlex_Constants.CONFIG_FLAG_FOR_IGNORE_COPAY, false);
            if (!String.IsNullOrEmpty(ignoreCopayStr))
            {
                return Convert.ToBoolean(ignoreCopayStr);
            }
            return false;
        }


        private void LogOverallSummary()
        {
            StringBuilder processedMsg = new StringBuilder("Summary of Transaction Finalization:");
            processedMsg.Append("\r\n   Total No. of TPA finalized Txns pending at the start of this run: ").Append(totalNoOffinalizedTransactionsToBeProcessed);
            processedMsg.Append("\r\n   Total No. of TPA finalized Txns successfully processed: ").Append(totalNoOfFinalizedTransactionsProcessed);
            processedMsg.Append("\r\n   Total No. of Txns Locked: ").Append(totalNoOfTransactionsLocked);
            processedMsg.Append("\r\n   Total No. of rows inserted in Reversal History: ").Append(totalNoOfRowsInsertedInReversalHistory);
            processedMsg.Append("\r\n   Total No. of Claims Reversed: ").Append(totalNoOfClaimsReversed);
            processedMsg.Append("\r\n   Total No. of rows deleted from SubstantiatedTxn table: ").Append(totalNoOfRowsDeletedFromSubstantiatedTransactions);

            Helper.LogAndOrWriteToConsole(log, processedMsg);
        }


        private void CollectPutBackAmount(DataRow drSubstantiationInfo, IDictionary<String, double> claimsWithPutBackAmt)
        {
            string claimNumber = Helper.GetStringValue(drSubstantiationInfo, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            long consolidatedClaimId  = Helper.GetLongValue(drSubstantiationInfo, PayFlex_Constants.COLUMN_CONSOLIDATED_CLAIM_ID);
            string claimNumberWithId = String.Concat(claimNumber, "-", consolidatedClaimId.ToString());
            double matchedAmt = Helper.GetDoubleValue(drSubstantiationInfo, CoreConstants.DBCOLUMN_MATCHED_AMOUNT);

            StringBuilder processedMsg = new StringBuilder("Put back amount for Claim Number ").Append(claimNumberWithId).Append(": ").Append(matchedAmt);
            Helper.LogAndOrWriteToConsole(log, processedMsg, false, false);


            #region determine claim put back amounts
            if (!claimsWithPutBackAmt.ContainsKey(claimNumberWithId))
            {
                claimsWithPutBackAmt.Add(claimNumberWithId, matchedAmt);
            }
            else
            {
                claimsWithPutBackAmt[claimNumberWithId] = claimsWithPutBackAmt[claimNumberWithId] + matchedAmt;
            }
            #endregion determine claim put back amounts

        }
        public override void InitFromConfig()
        {
            tpaId = this.LifeCycle.TPAId;
            state = this.LifeCycle.State;
          
        }
                
    }
}