using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.PayFlex.Utility.Matching
{
    public class ClaimsCombo
    {
        public IList<ConsolidatedClaim> Claims { get; set; }

        public ClaimsCombo(ConsolidatedClaim claim)
        {
            this.Claims =  new List<ConsolidatedClaim>();
            this.Claims.Add(claim);
        }


        public ClaimsCombo(IList<ConsolidatedClaim> claims)
        {
            this.Claims = claims;
        }

        public string ClaimsString()
        {
            StringBuilder claimsStr = new StringBuilder();
            foreach (ConsolidatedClaim claim in Claims)
            {
                claimsStr.Append(claim.ClaimNumber).Append(",");
            }
            return claimsStr.ToString();
        }
    }
}
