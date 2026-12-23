using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.PayFlex.Utility.Matching
{
    public class CoveragePeriod
    {
        public DateTime CoverageStartDate { get; set; }
        public DateTime CoverageEndDate { get; set; }
        public DateTime GracePeriodEndDate { get; set; }
        public string PlanType { get; set; }

        public CoveragePeriod( DateTime coverageStartDate, DateTime coverageEndDate, DateTime gracePeriodEndDate, string planType)
        {
             

            this.CoverageStartDate = coverageStartDate;
            this.CoverageEndDate = coverageEndDate;
            this.GracePeriodEndDate = gracePeriodEndDate;
            this.PlanType = planType;
        }
    }
}
