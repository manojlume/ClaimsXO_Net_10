using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using System.Reflection;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using CXCNotifier.Source.Interface;



namespace CXCNotifier.Source.Implementation
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "Disposed in Finalizer")]
    sealed class CXCAmazonSESClient : IEmailClient
    {
        private static readonly string CONFIG_NODE_PATH = "AmazonSESWebservice";
        private readonly AmazonSimpleEmailServiceClient client = null;

        private const BindingFlags nonPublicInstance = BindingFlags.Instance | BindingFlags.NonPublic;

        private static readonly ConstructorInfo _mailWriterContructor;
        private static readonly MethodInfo _sendMethod;
        private static readonly MethodInfo _closeMethod;

        static CXCAmazonSESClient()
        {
            Assembly systemAssembly = typeof(SmtpClient).Assembly;
            Type mailWriterType = systemAssembly
                .GetType("System.Net.Mail.MailWriter");

            _mailWriterContructor = mailWriterType.GetConstructor(nonPublicInstance, null,
                    new[] { typeof(Stream) }, null);

            _sendMethod = typeof(MailMessage).GetMethod("Send", nonPublicInstance);

            _closeMethod = mailWriterType.GetMethod("Close", nonPublicInstance);
        }

        private CXCAmazonSESClient()
        {
            string accessKey = Config.EmailConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_ACCESS_KEY);

            string secretKey = Config.EmailConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_SECRET_KEY);
            secretKey = Config.EmailConfig.decrypt(secretKey);

            client = new AmazonSimpleEmailServiceClient(accessKey, secretKey, Amazon.RegionEndpoint.USEast1);

           

        }

        public static readonly IEmailClient Instance = new CXCAmazonSESClient();



        public void Send(MailMessage mailMessage)
        {
            if (mailMessage.Attachments.Count == 0)
            {
                SendEmailRequest request = new SendEmailRequest();
                request.Source = mailMessage.From.Address;

                List<String> toAddresses = new List<String>();
                foreach (MailAddress mailAddress in mailMessage.To)
                {
                    toAddresses.Add(mailAddress.Address);
                }
                Destination dest = new Destination();
                dest.ToAddresses = toAddresses;


                List<String> ccAddresses = new List<String>();
                foreach (MailAddress mailAddress in mailMessage.CC)
                {
                    ccAddresses.Add(mailAddress.Address);
                }
                dest.CcAddresses = ccAddresses;


                List<String> bccAddresses = new List<String>();
                foreach (MailAddress mailAddress in mailMessage.Bcc)
                {
                    bccAddresses.Add(mailAddress.Address);
                }
                dest.BccAddresses = bccAddresses;
                request.Destination = dest;

                Content subjContent = new Content();
                subjContent.Data = mailMessage.Subject;

                Message msg = new Message();
                msg.Subject = subjContent;

                Body body = new Body();

                Content content = new Content();
                content.Data = mailMessage.Body;
                if (mailMessage.IsBodyHtml)
                {
                    body.Html = content;
                }
                else
                {
                    body.Text = content;
                }


                msg.Body = body;
                request.Message = msg;

                client.SendEmailAsync(request).GetAwaiter().GetResult();
            }
            else
            {
              
                SendRawEmailRequest request2 = new SendRawEmailRequest();
                request2.Source = mailMessage.From.Address;
                foreach (MailAddress mailAddress in mailMessage.To)
                {
                    request2.Destinations.Add(mailAddress.Address);
                }

                request2.RawMessage = new RawMessage();
                using (request2.RawMessage.Data = ConvertMailMessageToMemoryStream(mailMessage))
                {
                    client.SendRawEmailAsync(request2).GetAwaiter().GetResult();
                }
                
            }

        }


        private MemoryStream ConvertMailMessageToMemoryStream(MailMessage message)
        {

            MemoryStream memoryStream = new MemoryStream();
            
            object mailWriter = _mailWriterContructor.Invoke(
                new object[] { memoryStream });

            _sendMethod.Invoke(message, nonPublicInstance, null, new[] { mailWriter, true, true }, null);

            _closeMethod.Invoke(mailWriter, nonPublicInstance, null, new object[] { }, null);

            return memoryStream;
            
        }
    }
}
