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
using System.Threading;
using Microsoft.Data.SqlClient;
using CXCCore.Utility.CustomException;
 

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class ProcessTPAFinalizedClaimState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ProcessTPAFinalizedClaimState));
        protected string state = null;
        protected string tpaId = null;
        

        long totalNoOfRowsInsertedInReversalHistory = 0;
        long totalNoOfTimesClaimsWereReversed = 0;
        long totalNoOfTxnsReversedToNoMatch = 0;
        long totalNoOfRowsDeletedFromSubstantiatedTransactions = 0;
        long totalNoOfConsolidatedClaimsLocked = 0;
        long totalNoOfFinalizedClaimsProcessed = 0;
        long totalNoOfFinalizedClaimsToBeProcessed = 0;

        protected override int Run()
        {
            int insertStatus = 0;
            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;
            
            try
            {

                SqlWithParameters sqlWithParameters = PayFlex_SQLSource.GetSqlForCountOfPendingFinalizedClaims(tpaId);
                DataTable dtFinalizedClaimCount = dh.GetDataTable(sqlWithParameters);
                totalNoOfFinalizedClaimsToBeProcessed =Helper.GetLongValue(dtFinalizedClaimCount.Rows[0], CoreConstants.DBCOLUMN_COUNT);
                processedMsg = new StringBuilder("Count of finalized Claims to be processed: ").Append(totalNoOfFinalizedClaimsToBeProcessed);
                Helper.LogAndOrWriteToConsole(log, processedMsg);
               

                if (totalNoOfFinalizedClaimsToBeProcessed == 0)
                    return insertStatus;
                    
                UpdateDatabaseForUnmatchedFinalizedClaims(dh);


                sqlWithParameters = PayFlex_SQLSource.GetSqlForPendingFinalizedClaims(tpaId);
                DataTable dtFinalizedClaim = dh.GetDataTable(sqlWithParameters);
                processedMsg = new StringBuilder("Count of pending matched finalized Claims: ").Append(dtFinalizedClaim.Rows.Count);
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                int i = 1;
                foreach (DataRow drFinalizedClaim in dtFinalizedClaim.Rows)
                {
                    string finalizedClaimNumber = Helper.GetStringValue(drFinalizedClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                    processedMsg = new StringBuilder(i.ToString()).Append(": Processing TPA finalized Claim Number ").Append(finalizedClaimNumber).Append("...");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);

                    sqlWithParameters = PayFlex_SQLSource.GetSqlForConsolidatedClaimIds(tpaId, finalizedClaimNumber);
                    DataTable dtFinalizedConsolidatedClaimIds = dh.GetDataTable(sqlWithParameters);
                    processedMsg = new StringBuilder("No. of ConsolidatedClaims with Claim Number ").Append(dtFinalizedConsolidatedClaimIds.Rows.Count);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);


                    foreach (DataRow drFinalizedConsolidatedClaimIds in dtFinalizedConsolidatedClaimIds.Rows)
                    {
                        long finalizedConsolidatedClaimId = Helper.GetLongValue(drFinalizedConsolidatedClaimIds, CoreConstants.DBCOLUMN_ID);
                        ReverseAndLockFinalizedMatchedClaim(dh, finalizedClaimNumber, finalizedConsolidatedClaimId);
                    }
                    i++;
                }

                LogOverallSummary();

                if (totalNoOfFinalizedClaimsToBeProcessed != totalNoOfFinalizedClaimsProcessed ||
                    totalNoOfFinalizedClaimsToBeProcessed != totalNoOfConsolidatedClaimsLocked)
                {
                    throw new CXCException(new CXCExceptionContext { Comment = "Counts mismatch. Not all finalized Claims were successfully processed." });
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


        private void ReverseAndLockFinalizedMatchedClaim(IDataHandler dh, string finalizedClaimNumber, long finalizedConsolidatedClaimId)
        {
            StringBuilder processedMsg = null;
            string finalizedClaimNumberWithId = String.Concat(finalizedClaimNumber, "-", finalizedConsolidatedClaimId.ToString());

            IList<String> tpaTransactionIds = GetTransactionIdsSubstantiatedByFinalizedClaim(dh, finalizedClaimNumber, finalizedConsolidatedClaimId);
            if (tpaTransactionIds!=null && tpaTransactionIds.Count > 0)
            {
                SqlWithParameters sqlWithParameters = PayFlex_SQLSource.GetSqlForSubstantiationInfoOfTransactions(tpaId, tpaTransactionIds);
                DataTable dtSubstantiationInfo = dh.GetDataTable(sqlWithParameters);
                processedMsg = new StringBuilder("No. of Substantiation Info rows retrieved for finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(": ").Append(dtSubstantiationInfo.Rows.Count);
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                #region collect info for all related Transactions & Claims
                DataTable dtReversalHistory = DataModelHandler.MakeReversalHistoryTable();
                IDictionary<String, double> claimsWithPutBackAmt = new Dictionary<String, double>();
                foreach (DataRow drSubstantiationInfo in dtSubstantiationInfo.Rows)
                {
                    AddRowInReversalHistoryDataTable(dtReversalHistory, finalizedClaimNumber, finalizedConsolidatedClaimId, drSubstantiationInfo);
                    CollectPutBackAmount(drSubstantiationInfo, claimsWithPutBackAmt);
                }
                #endregion collect info for all related Transactions & Claims

                processedMsg = new StringBuilder("Total Putback amounts for all claims related directly/indirectly to finalized Claim Number ").Append(finalizedClaimNumberWithId);
                Helper.LogAndOrWriteToConsole(log, processedMsg, false, false);
                foreach (string claimNumberWithId in claimsWithPutBackAmt.Keys)
                {
                    processedMsg = new StringBuilder("    Claim Number ").Append(claimNumberWithId).Append(": ").Append(claimsWithPutBackAmt[claimNumberWithId]);
                    Helper.LogAndOrWriteToConsole(log, processedMsg, false, false);
                }
                UpdateDatabaseForMatchedFinalizedClaim(dh, finalizedClaimNumber, finalizedConsolidatedClaimId, dtReversalHistory, claimsWithPutBackAmt);
                
            }
            else
            {
                processedMsg = new StringBuilder("Matched finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" was already reversed as part of processing another finalized Claim during this run");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                UpdateDatabaseForNowUnmatchedFinalizedClaim(dh, finalizedClaimNumber, finalizedConsolidatedClaimId);

            }


            processedMsg = new StringBuilder("Completed Reversing for finalized Claim Number ").Append(finalizedClaimNumberWithId);
            Helper.LogAndOrWriteToConsole(log, processedMsg);

                        
        }


        private void UpdateDatabaseForMatchedFinalizedClaim(IDataHandler dh, string finalizedClaimNumber, long finalizedConsolidatedClaimId, DataTable dtReversalHistory, IDictionary<String, double> claimsWithPutBackAmt)
        {
            long noOfRowsInsertedInReversalHistory = 0;
            long noOfTimesClaimsWereReversed = 0;
            long noOfTxnsReversedToNoMatch = 0;
            long noOfRowsDeletedFromSubstantiatedTransactions = 0;
            long noOfConsolidatedClaimsLocked = 0;
            long noOfFinalizedClaimsProcessed = 0;
            string finalizedClaimNumberWithId = String.Concat(finalizedClaimNumber, "-", finalizedConsolidatedClaimId.ToString());

            StringBuilder processedMsg = null;
            long updatedRecordCount = 0;
            SqlWithParameters sqlWithParameters = null;
            using (SqlConnection sqlConnection = dh.GetNewConnection())
            {
                SqlTransaction sqlTransaction = dh.BeginNewTransactionForConnection(sqlConnection);
                try
                {
                    noOfRowsInsertedInReversalHistory = dh.InsertBulkData(dtReversalHistory, sqlConnection, sqlTransaction);
                    processedMsg = new StringBuilder("No. of Rows inserted into ReversalHistory for finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" :").Append(noOfRowsInsertedInReversalHistory);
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
                        noOfTimesClaimsWereReversed++;

                    }
                    processedMsg = new StringBuilder("No. of times Claims were Reversed in ConsolidatedClaim table for finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(":").Append(noOfTimesClaimsWereReversed);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    

                    //update all associated Txns to NOMATCH
                    sqlWithParameters = PayFlex_SQLSource.GetUpdateSqlToReverseStatusOfTransactionsOfFinalizedClaim(LifeCycle.TPAId, finalizedConsolidatedClaimId);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                    processedMsg = new StringBuilder("No. of Transactions Reversed in DebitCardTransaction table for finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" to NOMATCH: ").Append(updatedRecordCount);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    noOfTxnsReversedToNoMatch += updatedRecordCount;
                    
                   

                    //delete all records from SubstantiatedTxn table
                    sqlWithParameters = PayFlex_SQLSource.GetDeleteSqlForSubstantiatedTransactionsOfFinalizedClaim(LifeCycle.TPAId, finalizedConsolidatedClaimId);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                    processedMsg = new StringBuilder("No. of rows deleted from SubstantiatedTransaction table for finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(": ").Append(updatedRecordCount);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    noOfRowsDeletedFromSubstantiatedTransactions += updatedRecordCount;



                    //lock finalized Claim in ConsolidatedClaim table
                    sqlWithParameters = PayFlex_SQLSource.GetUpdateSqlToLockMatchedFinalizedConsolidatedClaim(LifeCycle.TPAId, finalizedConsolidatedClaimId);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                    if (updatedRecordCount != 1)
                    {
                        processedMsg = new StringBuilder("Error locking finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" in ConsolidatedClaim table ");
                        throw new CXCException(new CXCExceptionContext { Comment = processedMsg.ToString() });
                    }
                    processedMsg = new StringBuilder("Locked finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" in ConsolidatedClaim table ");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    noOfConsolidatedClaimsLocked += updatedRecordCount;

                
                    // mark finalized Claim as processed in FinalizedClaim table
                    sqlWithParameters = PayFlex_SQLSource.GetUpdateProcessedSqlForFinalizedClaim(LifeCycle.TPAId, finalizedClaimNumber);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                    // Note: Commenting this out for now because of the presence of dup claim with diff EINs. May have to uncomment them later once these are all purged from our system
                    //if (updatedRecordCount != 1)
                    //{
                    //    processedMsg = new StringBuilder("Error setting ").Append("finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append(" in FinalizedClaim table ");
                    //    throw new CXCException(new CXCExceptionContext { Comment = processedMsg.ToString() });
                    //}
                    processedMsg = new StringBuilder("Set ").Append("finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append(" in FinalizedClaim table ");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    noOfFinalizedClaimsProcessed += updatedRecordCount;
                    
                    

                    sqlTransaction.Commit();

                    totalNoOfRowsInsertedInReversalHistory += noOfRowsInsertedInReversalHistory;
                    totalNoOfTimesClaimsWereReversed += noOfTimesClaimsWereReversed;
                    totalNoOfTxnsReversedToNoMatch += noOfTxnsReversedToNoMatch;
                    totalNoOfRowsDeletedFromSubstantiatedTransactions += noOfRowsDeletedFromSubstantiatedTransactions;
                    totalNoOfConsolidatedClaimsLocked += noOfConsolidatedClaimsLocked;
                    totalNoOfFinalizedClaimsProcessed += noOfFinalizedClaimsProcessed;

                }
                catch (Exception ex)
                {
                    StringBuilder errorMsg = new StringBuilder("Error updating database for unsubstantiated TPA finalized Transactions in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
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
                        errorMsg = new StringBuilder("Error rolling back database update for finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(".\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                        log.Error(errorMsg);
                    }

                    throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() }, ex);
                }
            }
            
        }


        private void UpdateDatabaseForNowUnmatchedFinalizedClaim(IDataHandler dh, string finalizedClaimNumber, long finalizedConsolidatedClaimId)
        {

            long noOfConsolidatedClaimsLocked = 0;
            long noOfFinalizedClaimsProcessed = 0;
            string finalizedClaimNumberWithId = String.Concat(finalizedClaimNumber, "-", finalizedConsolidatedClaimId.ToString());
            StringBuilder processedMsg = null;
            long updatedRecordCount = 0;
            SqlWithParameters sqlWithParameters = null;
            using (SqlConnection sqlConnection = dh.GetNewConnection())
            {
                SqlTransaction sqlTransaction = dh.BeginNewTransactionForConnection(sqlConnection);
                try
                {
                    // lock finalized Claim in CC table
                    sqlWithParameters = PayFlex_SQLSource.GetUpdateSqlToLockUnmatchedFinalizedConsolidatedClaim(LifeCycle.TPAId, finalizedConsolidatedClaimId);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                    processedMsg = new StringBuilder("Locked ").Append("finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" in ConsolidatedClaim table ");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    noOfConsolidatedClaimsLocked += updatedRecordCount;
                   

                    //mark finalized Claim as processed in FinalizedClaim table
                    sqlWithParameters = PayFlex_SQLSource.GetUpdateProcessedSqlForFinalizedClaim(LifeCycle.TPAId, finalizedClaimNumber);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                    processedMsg = new StringBuilder("Set ").Append("finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append(" in FinalizedClaim table ");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    noOfFinalizedClaimsProcessed += updatedRecordCount;
                   

                    sqlTransaction.Commit();

                    totalNoOfConsolidatedClaimsLocked += noOfConsolidatedClaimsLocked;
                    totalNoOfFinalizedClaimsProcessed += noOfFinalizedClaimsProcessed;

                }
                catch (Exception ex)
                {
                    StringBuilder errorMsg = new StringBuilder("Error updating database for finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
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
                        errorMsg = new StringBuilder("Error rolling back database update for finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(".\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                        log.Error(errorMsg);
                    }

                    throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() }, ex);
                }
            }

        }


        private void UpdateDatabaseForUnmatchedFinalizedClaims(IDataHandler dh)
        {
            long noOfConsolidatedClaimsLocked = 0;
            long noOfFinalizedClaimsProcessed = 0;


            StringBuilder processedMsg = null;
            long updatedRecordCount = 0;
            SqlWithParameters sqlWithParameters = null;

            sqlWithParameters = PayFlex_SQLSource.GetSqlToForUnmatchedFinalizedClaims(LifeCycle.TPAId);
            DataTable dtUnmatchedFinalizedClaim = dh.GetDataTable(sqlWithParameters);
            processedMsg = new StringBuilder("No. of unmatched finalized Claims: ").Append(dtUnmatchedFinalizedClaim.Rows.Count);
            Helper.LogAndOrWriteToConsole(log, processedMsg);

            if (dtUnmatchedFinalizedClaim.Rows.Count > 0)
            {
                using (SqlConnection sqlConnection = dh.GetNewConnection())
                {
                    SqlTransaction sqlTransaction = dh.BeginNewTransactionForConnection(sqlConnection);
                    try
                    {
                        // mark all unmatched finalized Claims as processed in FinalizedClaim table
                        sqlWithParameters = PayFlex_SQLSource.GetUpdateProcessedSqlForUnmatchedFinalizedClaims(LifeCycle.TPAId);
                        updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                        processedMsg = new StringBuilder("No. of unmatched finalized Claims (i.e. where both org & dup are unmatched) set to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append(" in FinalizedClaim table: ").Append(updatedRecordCount);
                        Helper.LogAndOrWriteToConsole(log, processedMsg);
                        noOfFinalizedClaimsProcessed += updatedRecordCount;
                         

                        foreach (DataRow drUnmatchedFinalizedClaim in dtUnmatchedFinalizedClaim.Rows)
                        {
                            long finalizedConsolidatedClaimId = Helper.GetLongValue(drUnmatchedFinalizedClaim, CoreConstants.DBCOLUMN_ID);
                            string finalizedClaimNumber = Helper.GetStringValue(drUnmatchedFinalizedClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                            string finalizedClaimNumberWithId = String.Concat(finalizedClaimNumber, "-", finalizedConsolidatedClaimId.ToString());

                            // lock Finalized Claim in CC table
                            sqlWithParameters = PayFlex_SQLSource.GetUpdateSqlToLockUnmatchedFinalizedConsolidatedClaim(LifeCycle.TPAId, finalizedConsolidatedClaimId);
                            updatedRecordCount = dh.UpdateData(sqlWithParameters, sqlConnection, sqlTransaction);
                            if (updatedRecordCount != 1)
                            {
                                processedMsg = new StringBuilder("Error locking unmatched finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" in ConsolidatedClaim table: ");
                                throw new CXCException(new CXCExceptionContext { Comment = processedMsg.ToString() });
                            }
                            processedMsg = new StringBuilder("Locked unmatched finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" in ConsolidatedClaim table: ");
                            Helper.LogAndOrWriteToConsole(log, processedMsg, false, false);

                            noOfConsolidatedClaimsLocked += updatedRecordCount;
                         

                        }
                        processedMsg = new StringBuilder("No. of unmatched finalized Claims Locked in ConsolidatedClaim table: ").Append(noOfConsolidatedClaimsLocked);
                        Helper.LogAndOrWriteToConsole(log, processedMsg);

                        sqlTransaction.Commit();

                        totalNoOfConsolidatedClaimsLocked += noOfConsolidatedClaimsLocked;
                        totalNoOfFinalizedClaimsProcessed += noOfFinalizedClaimsProcessed;

                    }
                    catch (Exception ex)
                    {
                        StringBuilder errorMsg = new StringBuilder("Error updating database for Unmatched finalized Claims in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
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
                            errorMsg = new StringBuilder("Error rolling back database update for Unmatched finalized Claims.\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                            log.Error(errorMsg);
                        }

                        throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() }, ex);
                    }
                }
            }

        }


        private void AddRowInReversalHistoryDataTable(DataTable dtReversalHistory, string finalizedClaimNumber, long finalizedConsolidatedClaimId, DataRow drSubstantiationInfo)
        {

            DataRow drReversalHistory = dtReversalHistory.NewRow();
            drReversalHistory[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drReversalHistory[CoreConstants.DBCOLUMN_FINALIZED_TPA_TRANSACTION_ID] = DBNull.Value;
            drReversalHistory[CoreConstants.DBCOLUMN_FINALIZED_CONSOLIDATED_CLAIM_ID] = finalizedConsolidatedClaimId;
            drReversalHistory[CoreConstants.DBCOLUMN_FINALIZED_CLAIM_NUMBER] = finalizedClaimNumber;
            drReversalHistory[CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID] = drSubstantiationInfo[PayFlex_Constants.COLUMN_TPA_TRANSACTION_ID];
            drReversalHistory[CoreConstants.DBCOLUMN_CONSOLIDATED_CLAIM_ID] = drSubstantiationInfo[PayFlex_Constants.COLUMN_CONSOLIDATED_CLAIM_ID];
            drReversalHistory[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = drSubstantiationInfo[CoreConstants.DBCOLUMN_CLAIM_NUMBER];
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
            StringBuilder processedMsg = new StringBuilder("Summary of Claims Finalization:");
            processedMsg.Append("\r\n   Total No. of finalized Claims pending at the start of this run: ").Append(totalNoOfFinalizedClaimsToBeProcessed);
            processedMsg.Append("\r\n   Total No. of finalized Claims successfully processed: ").Append(totalNoOfFinalizedClaimsProcessed);
            processedMsg.Append("\r\n   Total No. of Claims Locked: ").Append(totalNoOfConsolidatedClaimsLocked);
            processedMsg.Append("\r\n   Total No. of rows inserted in Reversal History: ").Append(totalNoOfRowsInsertedInReversalHistory);
            processedMsg.Append("\r\n   Total No. of times Claims were Reversed: ").Append(totalNoOfTimesClaimsWereReversed);
            processedMsg.Append("\r\n   Total No. of times Txns were Reversed to NOMATCH: ").Append(totalNoOfTxnsReversedToNoMatch);
            processedMsg.Append("\r\n   Total No. of rows deleted from SubstantiatedTxn table: ").Append(totalNoOfRowsDeletedFromSubstantiatedTransactions);

            Helper.LogAndOrWriteToConsole(log, processedMsg);
        }


        private IList<String> GetTransactionIdsSubstantiatedByFinalizedClaim(IDataHandler dh, string finalizedClaimNumber, long finalizedConsolidatedClaimId)
        {
            IList<String> tpaTransactionIds = new List<String>();
            string finalizedClaimNumberWithId = String.Concat(finalizedClaimNumber, "-", finalizedConsolidatedClaimId.ToString());
            SqlWithParameters sqlWithParameters = PayFlex_SQLSource.GetSqlForTransactionsSubstantiatedByFinalizedClaim(tpaId, finalizedConsolidatedClaimId);
            DataTable dtSubstantiatedTransaction = dh.GetDataTable(sqlWithParameters);
            if (dtSubstantiatedTransaction != null && dtSubstantiatedTransaction.Rows.Count > 0)
            {
                StringBuilder processedMsg = new StringBuilder("No. of Txns substantiated by finalized Claim Number ").Append(finalizedClaimNumberWithId).Append(" :").Append(dtSubstantiatedTransaction.Rows.Count);
                Helper.LogAndOrWriteToConsole(log, processedMsg);
               
                foreach (DataRow drSubstantiatedTransaction in dtSubstantiatedTransaction.Rows)
                {
                    string tpaTransactionId = Helper.GetStringValue(drSubstantiatedTransaction, PayFlex_Constants.COLUMN_TPA_TRANSACTION_ID);
                    tpaTransactionIds.Add(tpaTransactionId);
                }
            }

            return tpaTransactionIds;
           
        }



        private void CollectPutBackAmount(DataRow drSubstantiationInfo, IDictionary<String, double> claimsWithPutBackAmt)
        {
            string claimNumber = Helper.GetStringValue(drSubstantiationInfo, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            long consolidatedClaimId = Helper.GetLongValue(drSubstantiationInfo, PayFlex_Constants.COLUMN_CONSOLIDATED_CLAIM_ID);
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