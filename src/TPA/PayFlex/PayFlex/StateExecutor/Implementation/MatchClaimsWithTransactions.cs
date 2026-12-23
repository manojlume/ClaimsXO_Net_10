using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXC.PayFlex.Utility.Matching;
using CXCCore.Enterprise.Implementation;
using log4net;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Enterprise.Interface;
using CXCCore;
using System.Threading;
using Microsoft.Data.SqlClient;
using CXC.PayFlex.Utility;
using Helper = CXCCore.Utility.Helper;
using System.Collections.Concurrent;
using CXCCore.Utility.CustomException;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class MatchClaimsWithTransactions : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(MatchClaimsWithTransactions));

        protected string state = null;
        protected string tpaId = null;

        private int participantIndex = 0;
        private int totalParticipantCount = 0;
        private readonly ConcurrentQueue<Exception> concurrentExceptions = new();

        private string carrierId = null;
        private string ein = null;
        private string notInEINs = null;
        private string channel = null;


        private string encryptedParticipantSSN = null;
        private string tpaTransactionId = null;
        private int participantCount = 0;
        private bool resetAllUnsubstantiatedTransactions = false;

        IList<String> planEndRuleCategories = new List<String>();
        int ruleDaysIncrement = 50;
        int applyPlanEndRulesAfterDays = 70;
        int beforeCoverageEndRunUptilRulePeriod = 180;


        public override void InitFromConfig()
        {
            tpaId = this.LifeCycle.TPAId;
            state = this.LifeCycle.State;

            carrierId = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, CoreConstants.CONFIG_PARAM_CARRIER, false);
            ein = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_EIN, false);
            notInEINs = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_NOT_IN_EINS, false);


            channel = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_CHANNEL, false);

            string participantSSN = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_PARTICIPANT_SSN, false);
            if (!String.IsNullOrEmpty(participantSSN))
            {
                encryptedParticipantSSN = Helper.Encrypt(participantSSN);
            }

            tpaTransactionId = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_TPA_TRANSACTION_ID, false);

            string participantCountStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_MAX_PARTICIPANT_COUNT, false);
            if (!String.IsNullOrEmpty(participantCountStr))
            {
                participantCount = Convert.ToInt32(participantCountStr);
            }



            string resetAllUnsubstantiatedTransactionsStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS, false);
            if (!String.IsNullOrEmpty(resetAllUnsubstantiatedTransactionsStr))
            {
                resetAllUnsubstantiatedTransactions = Convert.ToBoolean(resetAllUnsubstantiatedTransactionsStr);
            }

            string ruleDaysIncrementStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_RULE_DAYS_INCREMENT, true);
            if (!String.IsNullOrEmpty(ruleDaysIncrementStr))
            {
                ruleDaysIncrement = Convert.ToInt16(ruleDaysIncrementStr);
            }


            applyPlanEndRulesAfterDays = PayFlex_Helper.DaysAfterCoveragePeriodToApplyPlanEnd(tpaId);

            string planEndRuleCategoriesStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_PLAN_END_RULE_CATEGORIES, false);
            if (!String.IsNullOrEmpty(planEndRuleCategoriesStr))
            {
                planEndRuleCategories = Helper.ConvertDelimitedStringToList(planEndRuleCategoriesStr);
            }

            
            string beforeCoverageEndRunUptilRulePeriodStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_BEFORE_COVERAGEEND_RUN_UNTIL_RULEPERIOD, false);
            if (!String.IsNullOrEmpty(beforeCoverageEndRunUptilRulePeriodStr))
            {
                beforeCoverageEndRunUptilRulePeriod = Convert.ToInt16(beforeCoverageEndRunUptilRulePeriodStr);
            }


            

        }


        protected override int Run()
        {
            int status = 0;
            IDataHandler dh = DataHandler.Instance;
            StringBuilder processedMsg;
            int updatedRecordCount;
            try
            {
                processedMsg = new StringBuilder("Beginning Matching...");
                Helper.LogAndOrWriteToConsole(log, processedMsg );

                if (!String.IsNullOrEmpty(notInEINs))
                {
                    //Note: For NotInEINs configuration to work correctly, specify it in silo, and not in combination with Channel, ParticipantSSN, TPAParticipantId in State Params
                    updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForNewlyCrossedOverTransactionsForNotInEINs(tpaId, PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED, notInEINs.ToStringList()));
                    processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append(" for ").Append(updatedRecordCount).Append(" newly crossed over ").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append(" transactions for NotInEINs before Matching.");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                }

                if (resetAllUnsubstantiatedTransactions)
                {
                    #region reset Transactions that could not be Substantiated earlier

                    SqlWithParameters sqlWithParameters = PayFlex_SQLSource.GenResetProcessedSqlForNonSubstantiatedTransactions(tpaId, carrierId, ein, notInEINs.ToStringList(), channel, encryptedParticipantSSN, tpaTransactionId);
                    Helper.LogAndOrWriteToConsole(log, new StringBuilder(dh.GetFullSql(sqlWithParameters)), true, false);
                    updatedRecordCount = dh.UpdateData(sqlWithParameters);
                                        
                    processedMsg = new StringBuilder("Reset ").Append(updatedRecordCount).Append(" Non-Substantiated Transactions from earlier runs.");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    #endregion reset Transactions that could not be Substantiated earlier

                    updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateStats());
                    processedMsg = new StringBuilder("Updated Stats");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                }

                #region flag Transactions that do not have any claims
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForTransactionsWithNoClaimsToMatch(tpaId, PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED, ein, notInEINs.ToStringList(), channel, encryptedParticipantSSN, tpaTransactionId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append(" for ").Append(updatedRecordCount).Append(" transactions before Matching.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);
                #endregion flag Transactions that do not have any claims


                #region flag Transactions whose total balance of all Claims < Txn Amt

                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForTransactionsWithNotEnoughClaimBalanceToNoMatch(tpaId, PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED, carrierId, ein, notInEINs.ToStringList(), channel, encryptedParticipantSSN, tpaTransactionId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append(" for ").Append(updatedRecordCount).Append(" transactions with not enough Claim Balance before Matching.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);
                #endregion flag Transactions whose total balance of all Claims < Txn Amt


                bool runSequentially = false;
                string matchSequentiallyStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_MATCH_SEQUENTIALLY, false);
                if (!String.IsNullOrEmpty(matchSequentiallyStr))
                {
                    runSequentially = Convert.ToBoolean(matchSequentiallyStr);
                }

                if (runSequentially)
                {
                    MatchClaimsForAllParticipantsSequentially(dh);
                }
                else
                {
                    MatchClaimsForAllParticipants(dh);
                }


                #region once again flag Transactions that do not have any claims
                processedMsg = new StringBuilder("Completed Matching process. Checking for NOCLAIMS transaction once again...");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForTransactionsWithNoClaimsToMatch(tpaId, PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH, ein, notInEINs.ToStringList(), channel, encryptedParticipantSSN, tpaTransactionId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append(" for ").Append(updatedRecordCount).Append(" transactions after Matching.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);
                #endregion once again flag Transactions that do not have any claims

            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                status = -1;

            }
            return status;
        }


        private void MatchClaimsForAllParticipantsSequentially(IDataHandler dh)
        {
            StringBuilder processedMsg = null;
            DateTime startTime = DateTime.Now;
            DataTable dtParticipant = GetParticipantsWithUnsubstantiatedTransactions(dh);

            if (dtParticipant != null && dtParticipant.Rows.Count > 0)
            {
                totalParticipantCount = dtParticipant.Rows.Count;
                string matchingRulesStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_MATCH_RULES, true);
                string[] matchingRules = matchingRulesStr.Split(',');

                foreach (DataRow drParticipant in dtParticipant.Rows)
                {
                    MatchClaimsWithTransactionsForParticipant(dh, drParticipant, matchingRules, participantIndex++, concurrentExceptions);
                }

                if (concurrentExceptions.Count > 1)
                {
                    StringBuilder errorMsg = new StringBuilder("There were a total of ").Append(concurrentExceptions.Count).Append(" errors during Matching. Please check your log.");

                    errorMsg.Append("\r\nFollowing are the different types of exceptions encountered: ");

                    IList<String> distinctExceptionTypes = concurrentExceptions.Select(e => e.GetType().FullName).Distinct().ToList();
                    foreach (string distinctExceptionType in distinctExceptionTypes)
                    {
                        errorMsg.Append("\r\n").Append(distinctExceptionType);
                    }


                    Console.WriteLine(errorMsg.ToString());
                    log.Error(errorMsg.ToString());
                    Helper.SendEmailAlertForException(this.GetType().Name, errorMsg.ToString(), this.LifeCycle);

                }

                processedMsg = new StringBuilder("Attempted matching Claims for all ").Append(dtParticipant.Rows.Count).Append(" Participants with unsubstantiated Transactions in ").Append((DateTime.Now - startTime).TotalSeconds / 60).Append(" minutes.");
            }
            else
            {
                processedMsg = new StringBuilder("There are no participants with unsubstantiated Transactions and unmatched Consolidated Claims.");
            }
            Helper.LogAndOrWriteToConsole(log, processedMsg);

        }



        private void MatchClaimsForAllParticipants(IDataHandler dh)
        {


            StringBuilder processedMsg = null;
            DateTime startTime = DateTime.Now;
            DataTable dtParticipant = GetParticipantsWithUnsubstantiatedTransactions(dh);

            if (dtParticipant != null && dtParticipant.Rows.Count > 0)
            {
                totalParticipantCount = dtParticipant.Rows.Count;
                string matchingRulesStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_MATCH_RULES, true);
                if (String.IsNullOrEmpty(matchingRulesStr))
                {
                    throw new CXCConfigException(PayFlex_Constants.MSG_MATCHING_RULES_NOT_SPECIFIED);
                }
                string[] matchingRules = matchingRulesStr.Split(',');


                string maxThreadCountStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_MAX_THREAD_COUNT, true);
                int maxThreadCount = -1;
                if (!String.IsNullOrEmpty(maxThreadCountStr))
                {
                    maxThreadCount = Convert.ToInt16(maxThreadCountStr);
                }
                ParallelOptions po = new ParallelOptions
                {
                    MaxDegreeOfParallelism = maxThreadCount
                };

                processedMsg = new StringBuilder("Max Thread Count:").Append(maxThreadCount);
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                Parallel.ForEach(dtParticipant.AsEnumerable(), po, drParticipant => MatchClaimsWithTransactionsForParticipant(dh, drParticipant, matchingRules, ++participantIndex, concurrentExceptions));
                if (concurrentExceptions.Count > 0)
                {
                    StringBuilder errorMsg = new StringBuilder("There were a total of ").Append(concurrentExceptions.Count).Append(" error(s) during Matching. Please check your log.");

                    errorMsg.Append("\r\nFollowing are the different types of exceptions encountered: ");

                    IList<String> distinctExceptionTypes = concurrentExceptions.Select(e => e.GetType().FullName).Distinct().ToList();
                    foreach (string distinctExceptionType in distinctExceptionTypes)
                    {
                        errorMsg.Append("\r\n").Append(distinctExceptionType);
                    }


                    Console.WriteLine(errorMsg.ToString());
                    log.Error(errorMsg.ToString());
                    Helper.SendEmailAlertForException(this.GetType().Name, errorMsg.ToString(), this.LifeCycle);

                }
                processedMsg = new StringBuilder("Attempted matching Claims for all ").Append(dtParticipant.Rows.Count).Append(" Participants with unsubstantiated Transactions in ").Append((DateTime.Now - startTime).TotalSeconds / 60).Append(" minutes.");
            }
            else
            {
                processedMsg = new StringBuilder("There are no participants with unsubstantiated Transactions and unmatched Consolidated Claims.");
                
            }
            Helper.LogAndOrWriteToConsole(log, processedMsg);
        }

        
        private void MatchClaimsWithTransactionsForParticipant(IDataHandler dh, DataRow drParticipant, string[] matchingRules, int participantIndex, ConcurrentQueue<Exception> concurrentExceptions)
        {

            StringBuilder processedMsg = null;
            string einOfParticipant = Helper.GetStringValue(drParticipant, CoreConstants.DBCOLUMN_EIN);
            string encryptedSSNOfParticipant = Helper.GetStringValue(drParticipant, CoreConstants.DBCOLUMN_PARTICIPANT_SSN);
            processedMsg = new StringBuilder("Attemping to match for participant with SSN ").Append(encryptedSSNOfParticipant).Append(" , that is the ").Append(participantIndex).Append("th Participant out of ").Append(totalParticipantCount).Append(" participants");
            Helper.LogAndOrWriteToConsole(log, processedMsg);

            try
            {

                #region get data from database
                IList<Transaction> transactions = GetTransactions(dh, einOfParticipant, encryptedSSNOfParticipant, channel);
                if (transactions.Count == 0)
                {
                    return;
                }

                IList<ConsolidatedClaim> claims = GetClaims(dh, einOfParticipant, encryptedSSNOfParticipant, channel);
                if (claims.Count == 0)
                {
                    return;
                }
                #endregion get data from database


                #region match Claims with Transactions
               
                IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation = new List<ConsolidatedClaim>();
                foreach (string matchingRule in matchingRules)
                {
                    MatchUsingRule(matchingRule, encryptedSSNOfParticipant, transactions, claims, claimsUsedFullyForSubstantiation);
                    
                }
                #endregion match Claims with Transactions


                IList<Transaction> substantiatedTransactions = transactions.Where(t => t.Substantitated == true).ToList();
                if (substantiatedTransactions.Count == 0)
                {
                    processedMsg = new StringBuilder("Unable to substantiate any Transactions for the ").Append(participantIndex).Append("th Participant");
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                }
                else
                {
                    processedMsg = new StringBuilder("No. of Transactions substantiated for the ").Append(participantIndex).Append("th Participant ").Append(": ").Append(substantiatedTransactions.Count);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                    LogTransactionsAndClaims(transactions, claims);
                }

                UpdateDatabase(dh, encryptedSSNOfParticipant, transactions);

            }
            catch (Exception ex)
            {
                StringBuilder errorMsg = new StringBuilder("Error in ").Append(this.GetType().Name).Append(" for Participant ").Append(encryptedSSNOfParticipant).Append("\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                Console.WriteLine(errorMsg.ToString());
                log.Error(errorMsg.ToString());
                concurrentExceptions.Enqueue(ex);
                log.Error(new StringBuilder("No. of exceptions during matching so far: ").Append(concurrentExceptions.Count));
                if (concurrentExceptions.Count == 1)
                {
                    Helper.SendEmailAlertForException(this.GetType().Name, errorMsg.ToString(), this.LifeCycle);
                }

            }

        }



        private void MatchUsingRule(string matchingRule, string encryptedSSNOfParticipant, IList<Transaction> transactions, IList<ConsolidatedClaim> claims, IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation)
        {
            StringBuilder processedMsg = null;
            IOrderedEnumerable<ConsolidatedClaim> orderedClaimsInCoveragePeriod;
            IOrderedEnumerable<Transaction> orderedTransactions;
            

            string matchingRuleName = matchingRule.Trim();
            int noOfDaysInRule = 0;
            if (matchingRule.Contains("_"))
            {
                matchingRuleName = matchingRule.Split('_')[0];
                noOfDaysInRule = Convert.ToInt16(matchingRule.Split('_')[1]);
            }
            string matchingRuleCategory = matchingRuleName.Substring(0, 1);

            int substantitationOrder = 0;
            orderedTransactions = transactions.Where(t => t.Substantitated == false).OrderByDescending(t => t.Amount).ThenBy(t => t.TransactionDate).ThenBy(t => t.Id);

            foreach (Transaction transaction in orderedTransactions)
            {
                foreach (CoveragePeriod coveragePeriod in transaction.CoveragePeriods)
                {
                    double coverageDays = (coveragePeriod.GracePeriodEndDate - coveragePeriod.CoverageStartDate).TotalDays;
                    if (noOfDaysInRule > coverageDays + ruleDaysIncrement)
                    {
                        continue;
                    }

                    if (planEndRuleCategories.Contains(matchingRuleCategory))
                    {
                        if (!String.IsNullOrEmpty(coveragePeriod.PlanType) && String.Compare(coveragePeriod.PlanType, PayFlex_Constants.PLAN_TYPE_CHANNEL_SPECIFIC) == 0)
                        {
                            continue;
                        }

                        orderedClaimsInCoveragePeriod = claims.Where(c => c.FullyUsedForSubstantiation == false)
                           .Where(c => coveragePeriod.CoverageStartDate <= c.ServiceDate && coveragePeriod.GracePeriodEndDate >= c.ServiceDate)
                           .Where(c => DateTime.Today > coveragePeriod.GracePeriodEndDate.AddDays(applyPlanEndRulesAfterDays))
                           .OrderBy(c => c.BalanceAmount).ThenBy(c => c.ServiceDate).ThenBy(c => c.Id);
                    }
                    else
                    {
                        orderedClaimsInCoveragePeriod = claims.Where(c => c.FullyUsedForSubstantiation == false)
                            .Where(c => coveragePeriod.CoverageStartDate <= c.ServiceDate && coveragePeriod.GracePeriodEndDate >= c.ServiceDate)
                            .Where(c => DateTime.Today > coveragePeriod.GracePeriodEndDate || noOfDaysInRule <= beforeCoverageEndRunUptilRulePeriod)
                            .OrderBy(c => c.BalanceAmount).ThenBy(c => c.ServiceDate).ThenBy(c => c.Id);
                    }

                    IList<ConsolidatedClaim> orderedClaimsListInCoveragePeriod = orderedClaimsInCoveragePeriod.ToList();
                    if (orderedClaimsListInCoveragePeriod.Count > 0)
                    {
                        MatchingRuleFactory.GetMatchingRule(matchingRuleName.Trim()).Match(transaction, orderedClaimsListInCoveragePeriod, claimsUsedFullyForSubstantiation, noOfDaysInRule);
                        if (transaction.Substantitated == true)
                        {
                            transaction.SubstantiationOrder = ++substantitationOrder;
                            foreach (ConsolidatedClaim claim in transaction.ClaimsCombo.Claims)
                            {
                                processedMsg = new StringBuilder("ConsolidatedClaim ").Append(claim.ClaimNumber).Append(" has a balance of ").Append(claim.BalanceAmount);
                                Helper.LogAndOrWriteToConsole(log, processedMsg, false, false);            

                                if (Math.Round(claim.BalanceAmount,2) != claim.BalanceAmount)
                                {
                                    processedMsg = new StringBuilder("ConsolidatedClaim ").Append(claim.ClaimNumber).Append(" has a balance of ").Append(claim.BalanceAmount);
                                    Helper.LogAndOrWriteToConsole(log, processedMsg, true, false);
                                    claim.BalanceAmount = Math.Round(claim.BalanceAmount, 2);
                                    processedMsg = new StringBuilder("ConsolidatedClaim ").Append(claim.ClaimNumber).Append(" balance amount rounded to 2 decimals to ").Append(claim.BalanceAmount);
                                    Helper.LogAndOrWriteToConsole(log, processedMsg, true, false);
                                }
                            }
                            break;
                        }
                    }
                    else
                    {
                        processedMsg = new StringBuilder(matchingRule + " - for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": Skipped");
                        Helper.LogAndOrWriteToConsole(log, processedMsg);
                    }
                }
            }
        }

        private void LogTransactionsAndClaims(IList<Transaction> transactions, IList<ConsolidatedClaim> claims)
        {
            StringBuilder processedMsg = null;
            foreach (Transaction transaction in transactions.Where(t => t.Substantitated == true))
            {
                processedMsg = new StringBuilder("Transaction: " + transaction.TPATransactionId);
                processedMsg.Append("\tMatchRule: ").Append(transaction.MatchRule);
                processedMsg.Append("\tClaims Used: ").Append(transaction.ClaimsCombo.ClaimsString());
                Helper.LogAndOrWriteToConsole(log, processedMsg, false, false);
            }

            ConsolidatedClaim negativeBalanceClaim = claims.FirstOrDefault<ConsolidatedClaim>(cc => cc.BalanceAmount < 0);
            if (negativeBalanceClaim!=null)
            {
                throw new CXCException(new CXCExceptionContext { Comment = PayFlex_Constants.MSG_MATCHING_ERROR_NEGATIVE_BALANCE_AMOUNT, ClaimNumber = negativeBalanceClaim.ClaimNumber });
            }
        }

        private DataTable GetParticipantsWithUnsubstantiatedTransactions(IDataHandler dh)
        {
            int totalNoOfToBeSubstantiatedTransactions = 0;
            int totalNoOfParticipantsWithToBeSubstantiatedTransactions = 0;

            SqlWithParameters sqlWithParameters = PayFlex_SQLSource.GetSqlForCountOfToBeSubstantiatedTransactions(tpaId);
            DataTable dtToBeSubstantiatedTransactionsCount = dh.GetDataTable(sqlWithParameters);
            totalNoOfToBeSubstantiatedTransactions = dtToBeSubstantiatedTransactionsCount.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
            StringBuilder processedMsg = new StringBuilder("Total No. of TOBESUBSTANTIATED transactions: ").Append(totalNoOfToBeSubstantiatedTransactions);
            Helper.LogAndOrWriteToConsole(log, processedMsg);

            sqlWithParameters = PayFlex_SQLSource.GetSqlForCountOfParticipantsWithToBeSubstantiatedTransactions(tpaId);
            DataTable dtParticipantsWithToBeSubstantiatedTransactionsCount = dh.GetDataTable(sqlWithParameters);
            totalNoOfParticipantsWithToBeSubstantiatedTransactions = dtParticipantsWithToBeSubstantiatedTransactionsCount.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
            processedMsg = new StringBuilder("Total No. of participants with TOBESUBSTANTIATED transactions: ").Append(totalNoOfParticipantsWithToBeSubstantiatedTransactions);
            Helper.LogAndOrWriteToConsole(log, processedMsg);

            sqlWithParameters = PayFlex_SQLSource.GenSelectSqlForParticipantWithUnsubstantiatedTransactions(tpaId, participantCount, carrierId, ein, notInEINs.ToStringList(), channel, encryptedParticipantSSN, tpaTransactionId);
            DataTable dtParticipant = dh.GetDataTable(sqlWithParameters);

            processedMsg = new StringBuilder("No. of Participants retrieved with Unsubstantiated Transactions and Unmatched Claims: ").Append(dtParticipant.Rows.Count);
            Helper.LogAndOrWriteToConsole(log, processedMsg);

            return dtParticipant;

        }
        


        private IList<ConsolidatedClaim> GetClaims(IDataHandler dh, string einOfParticipant, string encryptedSSNOfParticipant, string channel)
        {
            StringBuilder processedMsg = null;
            IList<ConsolidatedClaim> consolidatedClaims = new List<ConsolidatedClaim>();
            SqlWithParameters sqlWithParameters =  PayFlex_SQLSource.GenSelectSqlForUnMatchedClaimsForParticipant(tpaId, einOfParticipant, channel, encryptedSSNOfParticipant);
            DataTable dtConsolidatedClaim = dh.GetDataTable(sqlWithParameters);

            if (dtConsolidatedClaim != null && dtConsolidatedClaim.Rows.Count > 0)
            {
                foreach (DataRow drConsolidatedClaim in dtConsolidatedClaim.Rows)
                {
                    int id = Helper.GetIntValue(drConsolidatedClaim, CoreConstants.DBCOLUMN_ID);

                    string claimCarrierId = Helper.GetStringValue(drConsolidatedClaim, CoreConstants.DBCOLUMN_CARRIER_ID);
                    string claimChannel = Helper.GetStringValue(drConsolidatedClaim, CoreConstants.DBCOLUMN_CHANNEL);
                    string claimNumber = Helper.GetStringValue(drConsolidatedClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                    DateTime serviceDate = Convert.ToDateTime(Helper.GetStringValue(drConsolidatedClaim, CoreConstants.DBCOLUMN_SERVICE_FROM));
                    string providerName = Helper.GetStringValue(drConsolidatedClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);

                    double balanceClaimAmount = Math.Round(Helper.GetDoubleValue(drConsolidatedClaim, CoreConstants.DBCOLUMN_BALANCE_AMOUNT),2);

                    ConsolidatedClaim consolidatedClaim = new ConsolidatedClaim(id, claimCarrierId, claimChannel, einOfParticipant, encryptedSSNOfParticipant, claimNumber, serviceDate, providerName, balanceClaimAmount);

                    consolidatedClaims.Add(consolidatedClaim);
                }
            }

            if (consolidatedClaims.Count == 0)
                processedMsg = new StringBuilder("There are no Claims  that can used to substantiate Transactions for Participant with SSN ").Append(encryptedSSNOfParticipant);
            else
                processedMsg = new StringBuilder("No. of Claims that can used to substantiate Transactions  for Participant with SSN ").Append(encryptedSSNOfParticipant).Append(" : ").Append(consolidatedClaims.Count);
            Helper.LogAndOrWriteToConsole(log, processedMsg);

            return consolidatedClaims;

        }



        private IList<Transaction> GetTransactions(IDataHandler dh, string einOfParticipant, string encryptedSSNOfParticipant, string channel)
        {
            StringBuilder processedMsg = null;

            IList<Transaction> transactions = new List<Transaction>();
            SqlWithParameters sqlWithParameters = PayFlex_SQLSource.GenSelectSqlForUnSubstantiatedTransactionsForParticipant(tpaId, einOfParticipant, channel, encryptedSSNOfParticipant, tpaTransactionId);

            DataTable dtTransaction = dh.GetDataTable(sqlWithParameters);
            if (dtTransaction != null && dtTransaction.Rows.Count > 0)
            {
                int prevId = 0;
                Transaction transaction = null;
                foreach (DataRow drTransaction in dtTransaction.Rows)
                {
                    int id = Helper.GetIntValue(drTransaction, CoreConstants.DBCOLUMN_ID);
                    if (transaction == null || prevId != id)
                    {
                        string tpaParentTransactionId = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_TPA_PARENT_TRANSACTION_ID);
                        string transactionTPATransactionId = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID);
                        DateTime transactionDate = Convert.ToDateTime(Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_TRANSACTION_DATE));
                        string transactionChannel = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_CHANNEL);
                        string providerName = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_PROVIDER_NAME);
                        double amount = Math.Round(Helper.GetDoubleValue(drTransaction, CoreConstants.DBCOLUMN_AMOUNT),2);
                        DateTime coverageStartDate = Convert.ToDateTime(Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE));
                        DateTime coverageEndDate = Convert.ToDateTime(Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE));
                        DateTime gracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE));

                        transaction = new Transaction(id, tpaParentTransactionId, transactionTPATransactionId, einOfParticipant, encryptedSSNOfParticipant, transactionDate, transactionChannel, providerName, amount);
                        string planType = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_PLAN_TYPE);
                        transaction.AddCoveragePeriod(coverageStartDate, coverageEndDate, gracePeriodEndDate, planType);

                        transactions.Add(transaction);

                    }
                    else
                    {
                        DateTime coverageStartDate = Convert.ToDateTime(Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE));
                        DateTime coverageEndDate = Convert.ToDateTime(Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE));
                        DateTime gracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE));
                        string planType = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_PLAN_TYPE);
                        transaction.AddCoveragePeriod(coverageStartDate, coverageEndDate, gracePeriodEndDate, planType);
                    }
                    prevId = id;
                }
            }

            if (transactions.Count == 0)
                processedMsg = new StringBuilder("There are no Transactions to be substantiated for Participant with SSN ").Append(encryptedSSNOfParticipant);
            else
                processedMsg = new StringBuilder("No. of Transactions to be substantiated for Participant with SSN ").Append(encryptedSSNOfParticipant).Append(" : ").Append(transactions.Count);
            Helper.LogAndOrWriteToConsole(log, processedMsg);

            return transactions;


        }


        private void UpdateDatabase(IDataHandler dh, string encryptedSSNOfParticipant, IList<Transaction> transactions)
        {
            StringBuilder processedMsg = new StringBuilder("Updating database for Participant ").Append(encryptedSSNOfParticipant);
            Helper.LogAndOrWriteToConsole(log, processedMsg);
            
            using (SqlConnection sqlConnection = dh.GetNewConnection())
            {
                SqlTransaction sqlTransaction = dh.BeginNewTransactionForConnection(sqlConnection);

                try
                {
                    int updatedRecordCount = 0;


                    IList<Transaction> nonSubstantiatedTransactions = transactions.Where(t => t.Substantitated == false).ToList();
                    if (nonSubstantiatedTransactions.Count > 0)
                    {

                        #region update Transactions Not Substantitiated
                        updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateSqlForTransactionsNotSubstantiated(tpaId, transactions.Where(t => t.Substantitated == false).Select(t => t.Id).ToList()), sqlConnection, sqlTransaction);
                        processedMsg = new StringBuilder("Set Status to NOMATCH for ").Append(updatedRecordCount).Append(" Transactions.");
                        Helper.LogAndOrWriteToConsole(log, processedMsg, true, false);
                        #endregion update Transactions Not Substantitiated

                    }

                    

                    IList<Transaction> substantiatedTransactions = transactions.Where(t => t.Substantitated == true).ToList();
                    if (substantiatedTransactions.Count > 0)
                    {
                        #region insert SubstantiatedTransactions  to db
                        DataTable dtSubstantiatedTransaction = DataModelHandler.MakeSubstantiatedTransactionTable();
                        foreach (Transaction transaction in transactions.Where(t => t.Substantitated == true))
                        {
                            foreach (ConsolidatedClaim claim in transaction.ClaimsCombo.Claims)
                            {
                                DataRow drSubstantiatedTransaction = dtSubstantiatedTransaction.NewRow();

                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_TRANSACTION_ID] = transaction.Id;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_TPA_PARENT_TRANSACTION_ID] = transaction.TPAParentTransactionId;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID] = transaction.TPATransactionId;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_CARRIER_ID] = claim.CarrierId;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_CHANNEL] = transaction.Channel;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_EIN] = transaction.EIN;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_CONSOLIDATED_CLAIM_ID] = claim.Id;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claim.ClaimNumber;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_AMOUNT] = transaction.ClaimAmounts.Where(c => c.Id == claim.Id).Single().Amount;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_STATUS] = PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_TOBEDONE;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_IS_DELETED] = 0;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE] = DateTime.Now;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_MATCHING_RULE] = transaction.MatchRule;
                                drSubstantiatedTransaction[CoreConstants.DBCOLUMN_SUBSTANTIATION_ORDER] = transaction.SubstantiationOrder;

                                dtSubstantiatedTransaction.Rows.Add(drSubstantiatedTransaction);
                            }

                        }




                        Helper.SecureData(dtSubstantiatedTransaction);

                        long insertCount = dh.InsertBulkData(dtSubstantiatedTransaction, sqlConnection, sqlTransaction);
                        processedMsg = new StringBuilder("No. of SubstantiatedTransaction Rows inserted: ").Append(insertCount);
                        Helper.LogAndOrWriteToConsole(log, processedMsg, true, false);
                        #endregion insert SubstantiatedTransactions  to db


                        #region update Claims used for matching
                        updatedRecordCount = 0;
                        foreach (Transaction transaction in transactions.Where(t => t.Substantitated == true))
                        {
                            foreach (ConsolidatedClaim claim in transaction.ClaimsCombo.Claims)
                            {
                                double claimAmountUsedForThisTransaction = transaction.ClaimAmounts.Where(c => c.Id == claim.Id).Single().Amount;

                                updatedRecordCount = updatedRecordCount + dh.UpdateData(PayFlex_SQLSource.GenUpdateSqlForConsolidatedClaimMatched(tpaId, claim.Id, claimAmountUsedForThisTransaction), sqlConnection, sqlTransaction);

                            }
                        }
                        processedMsg = new StringBuilder("Updated Balance Amount for ").Append(updatedRecordCount).Append(" ConsolidatedClaims.");
                        Helper.LogAndOrWriteToConsole(log, processedMsg, true, false); 
                        #endregion update Claims used for matching


                        #region update Transactions Substantitiated
                        updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateSqlForTransactionsSubstantiated(tpaId, transactions.Where(t => t.Substantitated == true).Select(t => t.Id).ToList()), sqlConnection, sqlTransaction);
                        processedMsg = new StringBuilder("Set IsSubstantiated flag for ").Append(updatedRecordCount).Append(" Transactions.");
                        Helper.LogAndOrWriteToConsole(log, processedMsg, true, false); 

                        #endregion update Transactions Substantitiated

                    }

                    sqlTransaction.Commit();

                    processedMsg = new StringBuilder("Updated database for Participant ").Append(encryptedSSNOfParticipant);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                }

                catch (Exception ex)
                {
                    StringBuilder errorMsg = new StringBuilder("Error updating database for Participant ").Append(encryptedSSNOfParticipant).Append(" in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                    Console.WriteLine(errorMsg);
                    log.Error(errorMsg);
                    
                    try
                    {
                        processedMsg = new StringBuilder("Rolling back because an exception was encountered...");
                        Helper.LogAndOrWriteToConsole(log, processedMsg);

                        sqlTransaction.Rollback();
                        Thread.Sleep(60);

                        processedMsg = new StringBuilder("Roll back complete");
                        Helper.LogAndOrWriteToConsole(log, processedMsg);
                    }
                    catch (Exception ex2)
                    {
                        errorMsg = new StringBuilder("Error rolling back database update for Participant ").Append(encryptedSSNOfParticipant).Append(".\r\n").Append(ex2.Message).Append("\r\n").Append(ex2.StackTrace);
                        log.Error(errorMsg);
                    }

                    throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() }, ex);
                }

            }


        }
    }





}

