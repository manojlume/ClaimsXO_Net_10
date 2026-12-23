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
    /// B1.  SSN, Channel, Amt, Provider - exact Match 
    /// ServiceDate : plus or minus 5 days  (this rule can be run multiple times, each time with a diff duration, for e.g plus or minus 30 days, plus or minus 45 days etc)
    /// </summary>
    public class MatchingRuleB1 : IMatchingRule
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MatchingRuleB1));

        public static readonly string RuleName = "RuleB1";

        private static MatchingRuleB1 instance;
        private static readonly object myLock = new object();

        public static MatchingRuleB1 Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (myLock)
                    {
                        if (instance == null)
                        {
                            instance = new MatchingRuleB1();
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

            //Get all matches
            //IList<IList<ConsolidatedClaim>> currComboSoFar = new List<IList<ConsolidatedClaim>>();
            //foreach (ConsolidatedClaim claim in claims)
            //{
            //    IList<ConsolidatedClaim> newCombo = new List<ConsolidatedClaim>();
            //    newCombo.Add(claim);
            //    currComboSoFar.Add(newCombo);

            //    MatchingHelper.GetCombinations(currComboSoFar, claims, claim, newCombo);
            //}

            //IList<IList<ConsolidatedClaim>> currComboSoFar = MatchingHelper.GetAllCombinations(claims);
            //log.Info(daysSuffix + " - Total Combinations for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + " : " + currComboSoFar.Count());
         

            //foreach (IList<ConsolidatedClaim> combo in currComboSoFar)
            //{
            //    StringBuilder claimsStr = new StringBuilder();

            //    foreach (ConsolidatedClaim claim in combo)
            //    {
            //        claimsStr.Append(claim.ClaimNumber).Append(",");
            //    }
            //    log.Debug(claimsStr.ToString());
            //}

            IList<IList<ConsolidatedClaim>> currComboSoFar = MatchingHelper.GetFirstCombination(claims, transaction.Amount, true);
           
            if (currComboSoFar.Count() == 0) // no match
            {
                log.Info(daysSuffix + " - for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": No Match");
                return false;
            }


            double transactionAmount = transaction.Amount;
            log.Debug(daysSuffix + " - Transaction Amount: " + transactionAmount);

            //get all matches with transaction amount

            IList<ClaimsCombo> claimCombosWithMatchingAmount = new List<ClaimsCombo>();
            foreach (IList<ConsolidatedClaim> combo in currComboSoFar)
            {
                if (Math.Round(combo.Sum(c => c.BalanceAmount),2) == transactionAmount)
                {
                    claimCombosWithMatchingAmount.Add(new ClaimsCombo(combo));

                }

            }

            if (claimCombosWithMatchingAmount.Count() == 0) // no matching amount
            {
                log.Info(daysSuffix + " - for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": No Match");
                return false;
            }

            log.Debug(daysSuffix + " - Total Combinations with Matching amount: " + claimCombosWithMatchingAmount.Count());
            foreach (ClaimsCombo claimCombo in claimCombosWithMatchingAmount)
            {
                log.Debug(claimCombo.ClaimsString());
            }



            //find match(es) with least no. of claims
            //int minCountOfClaims = 0;
            //IList<ClaimsCombo> combosWithMinClaims = new List<ClaimsCombo>();
            //foreach (ClaimsCombo combo in claimCombosWithMatchingAmount)
            //{

            //    if (minCountOfClaims == 0)
            //    {
            //        combosWithMinClaims.Add(new ClaimsCombo(combo.Claims));
            //        minCountOfClaims = combo.Claims.Count();
            //    }
            //    else
            //    {
            //        if (combo.Claims.Count() < minCountOfClaims)
            //        {
            //            combosWithMinClaims.Clear();
            //            combosWithMinClaims.Add(new ClaimsCombo(combo.Claims));
            //            minCountOfClaims = combo.Claims.Count();
            //        }
            //        else if (combo.Claims.Count() == minCountOfClaims)
            //        {
            //            combosWithMinClaims.Add(new ClaimsCombo(combo.Claims));

            //        }
            //    }

            //}

            IList<ClaimsCombo> combosWithMinClaims = MatchingHelper.FindComboWithMinClaims(claimCombosWithMatchingAmount);


            log.Debug(daysSuffix + " - Combos with Min number of Claims: " + combosWithMinClaims.Count());
            foreach (ClaimsCombo claimCombo in combosWithMinClaims)
            {
                log.Debug(claimCombo.ClaimsString());
            }



            // if multiple combos, select first one
            ClaimsCombo selectedCombo = combosWithMinClaims.FirstOrDefault();

            


            //log.Info("Selected Combo: " + selectedCombo.ClaimsString());
            log.Info(daysSuffix + " - Selected Combo for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": " + selectedCombo.ClaimsString());
        


            ////update claim status
            //double totalAmount = 0;
            //IOrderedEnumerable<ConsolidatedClaim> orderedClaims = selectedCombo.Claims.OrderByDescending(c => c.BalanceAmount);
            //IList<ClaimAmount> claimAmounts = new List<ClaimAmount>();
            //double amountUsedFromThisClaim = 0;
            //foreach (ConsolidatedClaim claim in orderedClaims)
            //{
            //    if (totalAmount + claim.BalanceAmount <= transactionAmount)
            //    {
            //        amountUsedFromThisClaim = claim.BalanceAmount;
            //        claimAmounts.Add(new ClaimAmount(claim.Id, amountUsedFromThisClaim));
            //        claim.BalanceAmount = 0;
            //        claim.FullyUsedForSubstantiation = true;
            //        claimsUsedFullyForSubstantiation.Add(claim);
            //        //claims.Remove(claim);
            //    }
            //    else
            //    {
            //        amountUsedFromThisClaim = transactionAmount - totalAmount;
            //        claimAmounts.Add(new ClaimAmount(claim.Id, amountUsedFromThisClaim));
            //        claim.BalanceAmount = claim.BalanceAmount - amountUsedFromThisClaim;
            //    }

            //    totalAmount += amountUsedFromThisClaim;
            //}


            IList<ClaimAmount> claimAmounts = MatchingHelper.UpdateClaimBalanceForSelectedCombo(transaction, selectedCombo, claimsUsedFullyForSubstantiation);


            //update transacton status
            transaction.Substantitated = true;
            transaction.ClaimsCombo = selectedCombo;
            transaction.ClaimAmounts = claimAmounts;
            transaction.MatchRule = RuleName +"_" + noOfDays.ToString();
            return true;

        }

       

      

    }
}
