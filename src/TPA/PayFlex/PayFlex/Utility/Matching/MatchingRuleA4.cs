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
    /// A4.  SSN, Channel, Amt, ServiceDate - exact Match
    /// Provider - not considered for matching
    /// </summary>
    public class MatchingRuleA4 : IMatchingRule
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MatchingRuleA4));

        public static readonly string RuleName = "RuleA4";

        private static MatchingRuleA4 instance;
        private static readonly object myLock = new object();

        public static MatchingRuleA4 Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (myLock)
                    {
                        if (instance == null)
                        {
                            instance = new MatchingRuleA4();
                        }
                    }
                }
                return instance;
            }
        }

        public bool Match(Transaction transaction, IList<ConsolidatedClaim> claims, IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation, int noOfDays = 0)
        {
            
            log.Debug("Matching for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN);

            claims = claims.Where(c => c.FullyUsedForSubstantiation == false).ToList();
             
            foreach (ConsolidatedClaim claim in claims)
            {
                if (claim.BalanceAmount == transaction.Amount && claim.Channel == transaction.Channel && claim.ServiceDate == transaction.TransactionDate)
                {
                    //log.Info("Selected Claim: " + claim.ClaimNumber);
                    log.Info(" Selected Claim for Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + " : " + claim.ClaimNumber);
        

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
                    transaction.MatchRule = RuleName;
                    return true;
                }

            }
            if (transaction.Substantitated==false)
            {
                log.Info("For Transaction " + transaction.TPATransactionId + " for Participant " + transaction.SSN + ": No Match");
        
            }
            return false;
        }


    }
}
