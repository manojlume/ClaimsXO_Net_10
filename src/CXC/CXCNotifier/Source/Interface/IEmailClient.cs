
using System.Net.Mail;
namespace CXCNotifier.Source.Interface
{
    interface IEmailClient
    {
        void Send(MailMessage mailMessage);
    }
}
