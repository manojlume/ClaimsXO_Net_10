using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXCCore.Model
{
    public class Payment
    {
        internal string TPAId { get; set; }
        internal int InvoiceId { get; set; }
        internal string CardNumber { get; set; }
        internal string CardSecurityCode { get; set; }
        internal DateTime CardExpirationDate { get; set; }
        internal string EmailPIN { get; set; }
        internal double PaymentAmt { get; set; }
        internal string Status { get; set; }
        internal DateTime CardIssuedDate { get; set; }
        internal int ProviderId { get; set; }
        internal string CardVendorRequestId { get; set; }

        public Payment()
        {
            CardExpirationDate = DateTime.Today;
            CardIssuedDate = DateTime.Today;
        }

    }
}
