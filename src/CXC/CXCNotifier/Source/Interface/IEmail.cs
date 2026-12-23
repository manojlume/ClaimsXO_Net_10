using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CXCNotifier.Source.Interface
{
    public interface IEmail
    {

        void subject(string subject);

        void body(string body);
        bool bodyHtml { get; set; }

        void recipient(string toAddress);
        void recipients(ISet<string> toAddresses);

        void cc(string ccAddress);
        void bcc(string bccAddress);

        void attach(string fileName);

        void send();
    }
}
