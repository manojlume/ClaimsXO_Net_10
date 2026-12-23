using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXCCore.Model
{
    public class InvoiceLine
    {
        internal int InvoiceLineId { get; set; }
        internal int InvoiceId { get; set; }
        internal string TPAId { get; set; }
        internal double Amt { get; set; }
        internal int ClaimId { get; set; }
    }
}
