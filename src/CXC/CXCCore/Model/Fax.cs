using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXCCore.Model
{
    public class Fax
    {
        internal int PaymentId  { get; set; }
        internal string FaxServerName  { get; set; }
        internal DateTime Date  { get; set; }
        internal string TransactionId  { get; set; }
        internal string Status  { get; set; }

        public Fax()
        {
            Date = DateTime.Today;
        }
    }
}
