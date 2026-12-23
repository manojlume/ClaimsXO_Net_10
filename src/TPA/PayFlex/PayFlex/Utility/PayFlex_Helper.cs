using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CXC.PayFlex.Utility
{
    public class PayFlex_Helper
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PayFlex_Helper));


        public static bool IsADuplicateTransactionFile(IDataHandler dh, string sourceFileName)
        {
            bool isADuplicateTransactionFile = false;
            DataTable dtTransactionCountForSourceFile = dh.GetDataTable(PayFlex_SQLSource.GetTransactionCountForSourceFileSql(sourceFileName));
            if (dtTransactionCountForSourceFile != null && dtTransactionCountForSourceFile.Rows.Count > 0)
            {
                int transactionCount = Helper.GetIntValue(dtTransactionCountForSourceFile.Rows[0], CoreConstants.DBCOLUMN_COUNT);
                if (transactionCount > 0)
                {
                    isADuplicateTransactionFile = true;
                }
            }
            return isADuplicateTransactionFile;
        }


        public static void FlagDuplicateTransaction(IDataHandler dh, string transactionFileName, string tpaId)
        {
            StringBuilder processedMsg = null;
            int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateProcessedSqlForDuplicateTransactionsOfPastTransactions(tpaId));
            if (updatedRecordCount > 0)
            {
                processedMsg = (transactionFileName != null) ? new StringBuilder("Found duplicates transactions in ").Append(transactionFileName).Append(" for past transactions.\n") : 
                                new StringBuilder("Found duplicates transactions for past transactions.\n");
                processedMsg = processedMsg.Append("Set Processed to ").Append(PayFlex_Constants.TRANSACTION_STATUS_DUPLICATE_TRANSACTION).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
            }
            else
            {
                processedMsg = new StringBuilder("None are duplicates of Past Transactions");
                
            }
            Helper.LogAndOrWriteToConsole(log, processedMsg);


            updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForDuplicateTransactionsInSameFile(tpaId));
            if (updatedRecordCount > 0)
            {
                processedMsg = (transactionFileName != null) ? new StringBuilder("Found duplicates transactions within the transaction file ").Append(transactionFileName).Append(".\n") :
                                new StringBuilder("Found duplicates transactions within the transaction file.\n");
                processedMsg = processedMsg.Append("Set Processed to ").Append(PayFlex_Constants.TRANSACTION_STATUS_DUPLICATE_TRANSACTION).Append(" for ").Append(updatedRecordCount).Append(" transactions.");
            }
            else
            {
                processedMsg = new StringBuilder("No duplicates among new Transactions");
            }
            Helper.LogAndOrWriteToConsole(log, processedMsg);
        }


        public static void SeparateMiddleNameFromFirstName(DataRow drEntity, string columnNameForFirstName, string columnNameForMiddleName)
        {
            string firstName = Helper.GetStringValue(drEntity, columnNameForFirstName);

            if (!String.IsNullOrEmpty(firstName))
            {

                string[] firstNameParts = firstName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (firstNameParts.Length > 1)
                {
                    string lastPart = firstNameParts[firstNameParts.Length - 1];

                    if (String.Compare(lastPart.Substring(lastPart.Length - 1), ".") == 0)
                    {
                        lastPart = lastPart.Substring(0, lastPart.Length - 1).Trim();
                    }

                    if (lastPart.Length.Equals(1))
                    {
                        drEntity[columnNameForFirstName] = firstNameParts[0];
                        drEntity[columnNameForMiddleName] = lastPart;
                    }

                }
            }
        }



       

        public static bool HasPlanEndMatchingRules(string tpaId)
        {
            bool hasPlanEndMatchingRules = false;

            string matchingRulesStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_MATCH_RULES, true);
            string[] matchingRules = matchingRulesStr.Split(',');

            IList<String> planEndRuleCategories = new List<String>();
            string planEndRuleCategoriesStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_MATCH_CLAIM, PayFlex_Constants.CONFIG_PARAM_PLAN_END_RULE_CATEGORIES, false);
            if (!String.IsNullOrEmpty(planEndRuleCategoriesStr))
            {
                planEndRuleCategories = Helper.ConvertDelimitedStringToList(planEndRuleCategoriesStr);
            }

            foreach (string matchingRule in matchingRules)
            {
                string matchingRuleName = matchingRule.Trim();
                if (matchingRule.Contains("_"))
                {
                    matchingRuleName = matchingRule.Split('_')[0];
                }

                string matchingRuleCategory = matchingRuleName.Substring(0, 1);
                if (planEndRuleCategories.Contains(matchingRuleCategory))
                {
                    hasPlanEndMatchingRules = true;
                    break;
                }
            }
            return hasPlanEndMatchingRules;
        }


        public static int DaysAfterCoveragePeriodToApplyPlanEnd(string tpaId)
        {
            int daysAfterCoveragePeriodToApplyPlanEnd = 70;
            string daysAfterCoveragePeriodToApplyPlanEndStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_APPLY_PLAN_END, PayFlex_Constants.CONFIG_PARAM_DAYS_AFTER_COVERAGE_PERIOD, false);
            if (!String.IsNullOrEmpty(daysAfterCoveragePeriodToApplyPlanEndStr))
            {
                daysAfterCoveragePeriodToApplyPlanEnd = Convert.ToInt16(daysAfterCoveragePeriodToApplyPlanEndStr);
            }
            return daysAfterCoveragePeriodToApplyPlanEnd;

        }

    }
}
