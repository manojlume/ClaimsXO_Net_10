using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.PayFlex.Utility.Matching
{
    public class ConsolidatedClaim
    {
        public int Id { get; set; }
        public string EIN { get; set; }
        public string ClaimNumber { get; set; }
        public string SSN { get; set; }
        public DateTime ServiceDate { get; set; }
        public string CarrierId { get; set; }
        public string Channel { get; set; }
        public string ProviderName { get; set; }
        public double Amount { get; set; }
        public Boolean FullyUsedForSubstantiation { get; set; }
        public double BalanceAmount { get; set; }

        
        public ConsolidatedClaim(int id, string carrierId, string channel, string ein, string ssn,  string claimNumber, DateTime serviceDate, string providerName, double amount)
        {
            this.Id = id;
            
            this.CarrierId = carrierId;
            this.Channel = channel;
            this.EIN = ein;
            this.ServiceDate = serviceDate;
            this.SSN = ssn;

            this.ClaimNumber = claimNumber;
            this.Amount = amount;
            this.ProviderName = providerName;

            this.BalanceAmount = amount;
            this.FullyUsedForSubstantiation = false;
            
        }



    }
}
