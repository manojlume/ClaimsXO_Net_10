using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MatchingHelper = CXC.PayFlex.Utility.Matching.Helper;


namespace CXC.PayFlex.Utility.Matching
{
    /// <summary>
    /// One Debit Card Tx match to one or more Claims from matching Provider
    /// B2.  SSN, Channel, Provider - exact Match 
    /// Amt: Closest match (i.e should be the minimum among the totals of the claim combinations that are >= Tx amount)
    /// ServiceDate : plus or minus 5 days  (this rule can be run multiple times, each time with a diff duration, for e.g plus or minus 30 days, plus or minus 45 days etc)
    /// </summary>
    public class MatchingRuleB2 : IMatchingRule
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MatchingRuleB2));

        public static readonly string RuleName = "RuleB2";

        private static MatchingRuleB2 instance;
        private static readonly object myLock = new object();

        public static MatchingRuleB2 Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (myLock)
                    {
                        if (instance == null)
                        {
                            instance = new MatchingRuleB2();
                        }
                    }
                }
                return instance;
            }
        }

        public bool Match(Transaction transaction, IList<ConsolidatedClaim> claims, IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation, int noOfDays = 0)
        {
            string daysSuffix = noOfDays > 0 ? String.Concat(RuleName, "_", noOfDays) : "";
            log.Debug(daysSuffix + " - Matching for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN);

            claims = claims.Where(c => c.FullyUsedForSubstantiation == false).ToList();
            claims = claims.Where(c => String.Compare(c.ProviderName, transaction.ProviderName) == 0 && c.ServiceDate >= transaction.TransactionDate.AddDays(-noOfDays) && c.ServiceDate <= transaction.TransactionDate.AddDays(noOfDays) && c.Channel == transaction.Channel).ToList();

            IList<IList<ConsolidatedClaim>> currComboSoFar = MatchingHelper.GetFirstCombination(claims, transaction.Amount, false);
            if (currComboSoFar.Count() == 0) // no match
            {
                log.Info(daysSuffix + " - for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": No Match");
                return false;
            }


            double transactionAmount = transaction.Amount;
            log.Debug(daysSuffix + " - Transaction Amount: " + transactionAmount);
            IList<ClaimsCombo> claimCombosWithMinTotal = GetAllMatchesWithMinAmount(currComboSoFar, transactionAmount, daysSuffix);
            if (claimCombosWithMinTotal.Count() == 0) // no matching amount
            {
                log.Info(daysSuffix + " - for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": No Match");
                return false;
            }

           

            IList<ClaimsCombo> combosWithMinClaims = MatchingHelper.FindComboWithMinClaims(claimCombosWithMinTotal);
            log.Debug(daysSuffix + " - Combos with Min number of Claims: " + combosWithMinClaims.Count());
            foreach (ClaimsCombo claimCombo in combosWithMinClaims)
            {
                log.Debug(claimCombo.ClaimsString());
            }


            // if multiple combos, select first one
            ClaimsCombo selectedCombo = combosWithMinClaims.FirstOrDefault();
            //log.Debug("Selected Combo: " + selectedCombo.ClaimsString());
            log.Info(daysSuffix + " - Selected Combo for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": " + selectedCombo.ClaimsString());
        

            IList<ClaimAmount> claimAmounts = MatchingHelper.UpdateClaimBalanceForSelectedCombo(transaction, selectedCombo, claimsUsedFullyForSubstantiation);


            //update transacton status
            transaction.Substantitated = true;
            transaction.ClaimsCombo = selectedCombo;
            transaction.ClaimAmounts = claimAmounts;
            transaction.MatchRule = RuleName + "_" + noOfDays.ToString();
            return true;
        }



        private IList<ClaimsCombo> GetAllMatchesWithMinAmount(IList<IList<ConsolidatedClaim>> currComboSoFar, double transactionAmount, string daysSuffix)
        {
            double minAmount = 0;
            IList<ClaimsCombo> claimCombosWithMinTotal = new List<ClaimsCombo>();
            foreach (IList<ConsolidatedClaim> combo in currComboSoFar)
            {
                if (Math.Round(combo.Sum(c => c.BalanceAmount), 2) >= transactionAmount)
                {
                    if (minAmount == 0)
                    {
                        claimCombosWithMinTotal.Add(new ClaimsCombo(combo));
                        minAmount = Math.Round(combo.Sum(c => c.BalanceAmount), 2);
                    }
                    else
                    {
                        if (Math.Round(combo.Sum(c => c.BalanceAmount), 2) < minAmount)
                        {
                            claimCombosWithMinTotal.Clear();
                            claimCombosWithMinTotal.Add(new ClaimsCombo(combo));
                            minAmount = Math.Round(combo.Sum(c => c.BalanceAmount), 2);
                        }
                        else if (Math.Round(combo.Sum(c => c.BalanceAmount), 2) == minAmount)
                        {
                            claimCombosWithMinTotal.Add(new ClaimsCombo(combo));
                        }
                    }
                }

            }
            if (claimCombosWithMinTotal.Count() > 0)
            {
                log.Debug(daysSuffix + " - minAmount: " + minAmount);
                log.Debug(daysSuffix + " - Total Combinations with MinTotal: " + claimCombosWithMinTotal.Count());
                foreach (ClaimsCombo claimCombo in claimCombosWithMinTotal)
                {
                    log.Debug(claimCombo.ClaimsString());
                }

            }

            return claimCombosWithMinTotal;

        }

    }
}
