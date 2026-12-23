using System;
using System.Collections.Generic;
using System.Net.Mail;
using CXCNotifier.Source.Interface;

namespace CXCNotifier.Source.Implementation
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "Disposed in Finalizer")]
    public class Email : IEmail
    {
        private const string EMAIL_CLIENT_SMTP = "SMTP";
        private const string EMAIL_CLIENT_AMAZON_SES_WEBSERVICE = "AmazonSESWebservice";

        private readonly string fromAddr = null;
        private string emailSubject;
        private string emailBody;

        public bool bodyHtml { get; set; }

        private readonly IList<string> toAddressList = new List<string>();
        private readonly IList<string> ccAddressList = new List<string>();
        private readonly IList<string> bccAddressList = new List<string>();

        private readonly IList<string> attachFileList = new List<string>();

        private readonly MailMessage mailMessage = new MailMessage();

        private IEmailClient emailClient;

        public Email()
        {
            emailClient = GetEmailClient();
            fromAddr = Config.EmailConfig.getDBParam(Constants.CONFIG_FROM_ADDRESS);
        }


        private IEmailClient GetEmailClient()
        {
            string emailClientName = Config.EmailConfig.getDBParam(Constants.CONFIG_EMAIL_CLIENT);
            switch (emailClientName)
            {
                case EMAIL_CLIENT_SMTP:
                        emailClient = CXCSMTPClient.Instance;
                        break;
                case EMAIL_CLIENT_AMAZON_SES_WEBSERVICE:
                        emailClient = CXCAmazonSESClient.Instance;
                        break;
                default:
                        throw new ApplicationException(Constants.MSG_EMAIL_CLIENT_NOT_SUPPORTED);
            }

            return emailClient;
        }

        public void subject(string subject)
        {
            this.emailSubject = subject;
        }

        public void body(string body)
        {
            this.emailBody = body;
        }

       
        public void recipient(string toAddress)
        {
            this.toAddressList.Add(toAddress);
        }

        public void recipients(ISet<string> toAddresses)
        {
            foreach (string toAdd in toAddresses)
            {
                this.toAddressList.Add(toAdd);
            }
        }

        public void cc(string ccAddress)
        {
            this.ccAddressList.Add(ccAddress);
        }

        public void bcc(string bccAddress)
        {
            this.bccAddressList.Add(bccAddress);
        }

        public void attach(string fileName)
        {
            this.attachFileList.Add(fileName);
        }

        public void send()
        {
            prepareEmail();

            emailClient.Send(mailMessage);
            mailMessage.Dispose();
        }

        private void prepareEmail()
        {
            mailMessage.Subject = this.emailSubject;
            mailMessage.IsBodyHtml = bodyHtml;
            mailMessage.Body = this.emailBody;

            mailMessage.From = new MailAddress(this.fromAddr);

            string holdEmailsParamVal = Config.EmailConfig.getDBParam(Constants.CONFIG_HOLD_EMAILS);
            bool holdEmails = false;
            if (!String.IsNullOrEmpty(holdEmailsParamVal))
            {
                holdEmails = Convert.ToBoolean(holdEmailsParamVal);
            }

            if (!holdEmails)
            {

                foreach (string toAddr in toAddressList)
                {
                    mailMessage.To.Add(toAddr);
                }

                foreach (string ccAddr in ccAddressList)
                {
                    mailMessage.CC.Add(ccAddr);
                }

                foreach (string bccAddr in bccAddressList)
                {
                    mailMessage.Bcc.Add(bccAddr);
                }
            }
            else
            {
                mailMessage.To.Add(this.fromAddr);
            }


            foreach (string attachFileName in this.attachFileList)
            {
                mailMessage.Attachments.Add(new Attachment(attachFileName));
            }

            mailMessage.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;
            mailMessage.ReplyToList.Add(this.fromAddr);
        }
    }
}
