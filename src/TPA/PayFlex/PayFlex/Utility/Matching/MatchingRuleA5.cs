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
    /// One Debit Card Tx match to One Claim
    /// A5.  SSN, Channel, Amt- exact Match
    /// ServiceDate : plus or minus 5 days (this rule can be run multiple times, each time with a diff duration, for e.g. plus or minus 30 days, plus or minus 45 days etc)
    /// Provider - not considered for matching
    /// </summary>
    public class MatchingRuleA5 : IMatchingRule
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MatchingRuleA5));

        public static readonly string RuleName = "RuleA5";

        private static MatchingRuleA5 instance;
        private static readonly object myLock = new object();

        public static MatchingRuleA5 Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (myLock)
                    {
                        if (instance == null)
                        {
                            instance = new MatchingRuleA5();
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

            foreach (ConsolidatedClaim claim in claims)
            {
                if (claim.BalanceAmount == transaction.Amount && claim.Channel == transaction.Channel)
                {
                    if (claim.ServiceDate >= transaction.TransactionDate.AddDays(-noOfDays) && claim.ServiceDate <= transaction.TransactionDate.AddDays(noOfDays))
                    {
                        //log.Info("Selected Claim: " + claim.ClaimNumber);
                        log.Info(daysSuffix + " - Selected Claim for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + " : " + claim.ClaimNumber);
        

                        //IList<ClaimAmount> claimAmounts = new List<ClaimAmount>();
                        //claimAmounts.Add(new ClaimAmount(claim.Id, claim.BalanceAmount));

                        ////update claim status
                        //claim.BalanceAmount = 0;
                        //claim.FullyUsedForSubstantiation = true;
                        //claimsUsedFullyForSubstantiation.Add(claim);

                        IList<ClaimAmount> claimAmounts = MatchingHelper.UpdateClaimBalanceForSelectedClaim(transaction, claim, claimsUsedFullyForSubstantiation);

                        //update transacton status
                        transaction.Substantitated = true;
                        transaction.ClaimsCombo = new ClaimsCombo(claim);
                        transaction.ClaimAmounts = claimAmounts;
                        transaction.MatchRule = RuleName + "_" + noOfDays.ToString(); ;
                        return true;
                    }
                }

            }
            if (transaction.Substantitated == false)
            {
                log.Info(daysSuffix + " - for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": No Match");

            }
            return false;


        }




    }
}
