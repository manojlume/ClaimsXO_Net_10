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
    /// A7.  SSN, Channel, ServiceDate - exact Match
    /// Amt: Closest match  (i.e should be the minimum among the claims that are > Tx amount)
    /// Provider - not considered for matching
    /// </summary>
    public class MatchingRuleA7 : IMatchingRule
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MatchingRuleA7));

        public static readonly string RuleName = "RuleA7";

        private static MatchingRuleA7 instance;
        private static readonly object myLock = new object();

        public static MatchingRuleA7 Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (myLock)
                    {
                        if (instance == null)
                        {
                            instance = new MatchingRuleA7();
                        }
                    }
                }
                return instance;
            }
        }

        public bool Match(Transaction transaction, IList<ConsolidatedClaim> claims, IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation, int noOfDays = 0)
        {
            log.Debug("Matching for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN);


            claims = claims.Where(c => c.FullyUsedForSubstantiation == false).OrderBy(c => c.BalanceAmount).ThenBy(c => c.ClaimNumber).ToList();

            ConsolidatedClaim claimWithMinAmount = null;

            foreach (ConsolidatedClaim claim in claims)
            {
                if (claim.ServiceDate == transaction.TransactionDate && claim.Channel == transaction.Channel)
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
                log.Info("Selected Claim for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + " : " + claimWithMinAmount.ClaimNumber);

                //IList<ClaimAmount> claimAmounts = new List<ClaimAmount>();
                //claimAmounts.Add(new ClaimAmount(claimWithMinAmount.Id, transaction.Amount));

                //claimWithMinAmount.BalanceAmount = claimWithMinAmount.BalanceAmount - transaction.Amount;

                IList<ClaimAmount> claimAmounts = MatchingHelper.UpdateClaimBalanceForSelectedClaim(transaction, claimWithMinAmount, claimsUsedFullyForSubstantiation);

                //update transacton status
                transaction.Substantitated = true;
                transaction.ClaimsCombo = new ClaimsCombo(claimWithMinAmount);
                transaction.ClaimAmounts = claimAmounts;
                transaction.MatchRule = RuleName;
                return true;
            }
            else
            {
                if (transaction.Substantitated == false)
                {
                    log.Info("For Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": No Match");

                }
                return false;
            }

        }




    }
}
