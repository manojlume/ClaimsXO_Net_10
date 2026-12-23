using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXCCore.Model
{
    public class Invoice
    {
       
        private readonly List<InvoiceLine> invoiceLines = new List<InvoiceLine>();


        internal int InvoiceId { get; set; }
        internal int PayerId { get; set; }
        internal string MerchantCode { get; set; }
        internal DateTime InvoiceDate { get; set; }
        internal double TotalAmt { get; set; }
        internal string Status { get; set; }
        internal string Note { get; set; }
        internal int ProviderId { get; set; }
        internal List<InvoiceLine> InvoiceLines { get { return invoiceLines; } }


        public Invoice()
        {
            InvoiceDate = DateTime.Today;
        }


        public void AddInvoiceLine(InvoiceLine invoiceLine)
        {
            InvoiceLines.Add(invoiceLine);
        }
         
    }

}
