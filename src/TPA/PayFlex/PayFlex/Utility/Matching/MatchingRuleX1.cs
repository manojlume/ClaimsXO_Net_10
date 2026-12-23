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
    /// One Debit Card Tx match to one or more Claims
    /// C1.  SSN, Amt - exact Match 
    /// Channel - not considered for matching
    /// ServiceDate : plus or minus 5 days  (this rule can be run multiple times, each time with a diff duration, for e.g plus or minus 30 days, plus or minus 45 days etc)
    /// Provider - not considered for matching
    /// </summary>
    public class MatchingRuleX1 : IMatchingRule
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MatchingRuleC1));

        public static readonly string RuleName = "RuleX1";



        private static MatchingRuleC1 instance;
        private static readonly object myLock = new object();

        public static MatchingRuleC1 Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (myLock)
                    {
                        if (instance == null)
                        {
                            instance = new MatchingRuleC1();
                        }
                    }
                }
                return instance;
            }
        }

             

        public  bool Match(Transaction transaction, IList<ConsolidatedClaim> claims, IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation, int noOfDays = 0)
        {
            string daysSuffix = noOfDays > 0 ? String.Concat(RuleName, "_", noOfDays) : "";
            log.Debug(daysSuffix + " - Matching for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN);

            claims = claims.Where(c => c.FullyUsedForSubstantiation == false).ToList();
            claims = claims.Where(c => c.BalanceAmount <= transaction.Amount && c.ServiceDate >= transaction.TransactionDate.AddDays(-noOfDays) && c.ServiceDate <= transaction.TransactionDate.AddDays(noOfDays) ).ToList();

   
            IList<IList<ConsolidatedClaim>> currComboSoFar = MatchingHelper.GetFirstCombination(claims, transaction.Amount, true);


            if (currComboSoFar.Count() == 0) // no match
            {
                log.Info(daysSuffix + " - for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": No Match");
                return false;
            }



            double transactionAmount = transaction.Amount;
            log.Debug(daysSuffix + " - Transaction Amount:" + transactionAmount);

            
            ClaimsCombo selectedCombo = new ClaimsCombo(currComboSoFar.First());
            //log.Info("Selected Combo:" + selectedCombo.ClaimsString());
            log.Info(daysSuffix + " - Selected Combo for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": " + selectedCombo.ClaimsString());
        

            IList<ClaimAmount> claimAmounts = MatchingHelper.UpdateClaimBalanceForSelectedCombo(transaction, selectedCombo, claimsUsedFullyForSubstantiation);



            //update transacton status
            transaction.Substantitated = true;
            transaction.ClaimsCombo = selectedCombo;
            transaction.ClaimAmounts = claimAmounts;
            transaction.MatchRule = RuleName + "_" + noOfDays.ToString();
            return true;

        }




    }
}
