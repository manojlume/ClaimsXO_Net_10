using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MatchingHelper = CXC.PayFlex.Utility.Matching.Helper;

namespace CXC.PayFlex.Utility.Matching
{
    public class MatchingRuleA6 : IMatchingRule
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MatchingRuleA6));

        public static readonly string RuleName = "RuleA6";

        private static MatchingRuleA6 instance;

        
        public static MatchingRuleA6 Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new MatchingRuleA6();
                }
                return instance;
            }
        }

        public bool Match(Transaction transaction, IList<ConsolidatedClaim> claims, IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation, int noOfDays = 0)
        {
            claims = claims.Where(c => c.FullyUsedForSubstantiation == false).ToList();

            foreach (ConsolidatedClaim claim in claims)
            {

                if (claim.BalanceAmount == transaction.Amount && claim.Channel == transaction.Channel)
                {
                    if (claim.ServiceDate >= transaction.TransactionDate.AddDays(-15) && claim.ServiceDate <= transaction.TransactionDate.AddDays(15))
                    {
                        log.Info("Selected Claim: " + claim.ClaimNumber);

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

            }
            return false;

        }
    }
}
