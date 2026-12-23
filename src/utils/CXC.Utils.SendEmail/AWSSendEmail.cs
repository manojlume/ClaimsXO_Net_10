using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using System;

namespace CXC
{
    public class SendEmail
    {
        public static void Main(string[] args)
        {
            string firstArg = "-f";
            if (String.Compare(firstArg, args[0]) == 0)
            {
                string toAddress = args[3];
                string emailSubject = args[5];
                string emailBody = args[7];

                SendEmailAlert(toAddress, emailSubject, emailBody);
            }
            else
            {
                SendEmailAlert(args[0], args[1], args[2]);
            }
            
        }

        public static void SendEmailAlert(string toAddress, string subject, string body)
        {
            IEmail email = new Email();

            email.subject(subject);
            email.bodyHtml = true;
            email.body(body);
            email.recipient(toAddress);

            email.send();
        }

    }
}
