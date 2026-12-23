using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.PayFlex.Utility.Matching
{
    public class Transaction
    {
        public int Id { get; set; }
        public string EIN { get; set; }
        public string TPAParentTransactionId { get; set; }
        public string TPATransactionId { get; set; }
        public string SSN { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Channel { get; set; }
        public string ProviderName { get; set; }
        public double Amount { get; set; }
        public bool Substantitated { get; set; }
        public string MatchRule { get; set; }
        //public string Claims { get; set; }
        public ClaimsCombo ClaimsCombo { get; set; }

        public IList<ClaimAmount> ClaimAmounts { get; set; }
        public int SubstantiationOrder { get; set; }
        public IList<CoveragePeriod> CoveragePeriods { get { return coveragePeriods; } }

        private IList<CoveragePeriod> coveragePeriods = new List<CoveragePeriod>();

        public Transaction(int id, string tpaParentTransactionId, string tpaTransactionId, string ein, string ssn, DateTime transactionDate, string channel, string providerName, double amount)
        {
            this.Id = id;
            this.EIN = ein;
            this.TPAParentTransactionId = tpaParentTransactionId;
            this.TPATransactionId = tpaTransactionId;
            this.SSN = ssn;
            this.TransactionDate = transactionDate;
            this.Channel = channel;
            this.ProviderName = providerName;
            this.Amount = amount;
            this.Substantitated = false;
    
        }



        public void AddCoveragePeriod( DateTime coverageStartDate, DateTime coverageEndDate, DateTime gracePeriodEndDate, string planType)
        {
            CoveragePeriod coveragePeriod = new CoveragePeriod(coverageStartDate, coverageEndDate, gracePeriodEndDate, planType);
            coveragePeriods.Add(coveragePeriod);
        }



    }
}
