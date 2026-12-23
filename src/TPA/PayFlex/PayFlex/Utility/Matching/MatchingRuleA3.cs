using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MatchingHelper = CXC.PayFlex.Utility.Matching.Helper;

namespace CXC.PayFlex.Utility.Matching
{
    public class MatchingRuleA3 : IMatchingRule
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MatchingRuleA3));

        public static readonly string RuleName = "RuleA3";

        private static MatchingRuleA3 instance;
        private static readonly object myLock = new object();

        public static MatchingRuleA3 Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (myLock)
                    {
                        if (instance == null)
                        {
                            instance = new MatchingRuleA3();
                        }
                    }
                }
                return instance;
            }

        }

        

        public bool Match(Transaction transaction, IList<ConsolidatedClaim> claims, IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation, int noOfDays = 0)
        {
            claims = claims.Where(c => c.FullyUsedForSubstantiation == false).ToList();
             
            foreach (ConsolidatedClaim claim in claims)
            {
                if (claim.BalanceAmount == transaction.Amount && claim.Channel == transaction.Channel && String.Compare(claim.ProviderName, transaction.ProviderName) == 0)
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
