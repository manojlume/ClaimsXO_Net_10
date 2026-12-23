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
    /// A8.  SSN, Channel - exact Match
    /// Amt: Closest match  (i.e should be the minimum among the claims that are > Tx amount)
    /// ServiceDate : plus or minus 5 days (this rule can be run multiple times, each time with a diff duration, for e.g. plus or minus 30 days, plus or minus 45 days etc)
    /// Provider - not considered for matching
    /// </summary>
    public class MatchingRuleA8 : IMatchingRule
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MatchingRuleA8));

        public static readonly string RuleName = "RuleA8";

        private static MatchingRuleA8 instance;
        private static readonly object myLock = new object();

        public static MatchingRuleA8 Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (myLock)
                    {
                        if (instance == null)
                        {
                            instance = new MatchingRuleA8();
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

            claims = claims.Where(c => c.FullyUsedForSubstantiation == false).OrderBy(c=>c.BalanceAmount).ToList();

            ConsolidatedClaim claimWithMinAmount = null;

            foreach (ConsolidatedClaim claim in claims)
            {
                if (claim.ServiceDate >= transaction.TransactionDate.AddDays(-noOfDays) && claim.ServiceDate <= transaction.TransactionDate.AddDays(noOfDays) && claim.Channel == transaction.Channel)
                {
                    if (claim.BalanceAmount >= transaction.Amount)
                    {
                        claimWithMinAmount = claim;
                        break;
                    }
                }

            }

            if (claimWithMinAmount != null)
            {
                //log.Info("Selected Claim: " + claimWithMinAmount.ClaimNumber);
                log.Info(daysSuffix + " - Selected Claim for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + " : " + claimWithMinAmount.ClaimNumber);

                //IList<ClaimAmount> claimAmounts = new List<ClaimAmount>();
                //claimAmounts.Add(new ClaimAmount(claimWithMinAmount.Id, transaction.Amount));

                //claimWithMinAmount.BalanceAmount = claimWithMinAmount.BalanceAmount - transaction.Amount;

                IList<ClaimAmount> claimAmounts = MatchingHelper.UpdateClaimBalanceForSelectedClaim(transaction, claimWithMinAmount, claimsUsedFullyForSubstantiation);

                //update transacton status
                transaction.Substantitated = true;
                transaction.ClaimsCombo = new ClaimsCombo(claimWithMinAmount);
                transaction.ClaimAmounts = claimAmounts;
                transaction.MatchRule = RuleName + "_" + noOfDays.ToString(); ;
                return true;
            }
            else
            {
                if (transaction.Substantitated == false)
                {
                    log.Info(daysSuffix + " - for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": No Match");

                }
                return false;
            }

        }




    }
}
