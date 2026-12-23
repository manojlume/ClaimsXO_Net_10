using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Threading;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using CXCNotifier.Source.Interface;


namespace CXCNotifier.Source.Implementation
{
   [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "Disposed in Finalizer")]
    sealed class CXCSMTPClient : IEmailClient
    {
        private static readonly string CONFIG_NODE_PATH = "SMTP";

        private readonly SmtpClient smtpServer = null;

        private CXCSMTPClient()
        {

            string smtpHost = Config.EmailConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_SMTP_HOST);

            string smtpPortParamVal = Config.EmailConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_SMTP_PORT);
            int smtpPort = 0;
            if (!String.IsNullOrEmpty(smtpPortParamVal))
            {
                smtpPort = Convert.ToInt32(smtpPortParamVal);
            }

            smtpServer = new SmtpClient(smtpHost, smtpPort);

            string credentialUser = Config.EmailConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_USER_ID);

            string credentialPwd = Config.EmailConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_PASSWORD);
            credentialPwd = Config.EmailConfig.decrypt(credentialPwd);

            smtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpServer.Credentials = new System.Net.NetworkCredential(credentialUser, credentialPwd);
            smtpServer.EnableSsl = true;

            
        }

        public static readonly IEmailClient Instance = new CXCSMTPClient();

        public void Send(MailMessage mailMessage)
        {
            int delayInSeconds = Convert.ToInt32(Config.EmailConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_SEND_DELAY));
            int retryAttempts = Convert.ToInt32(Config.EmailConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_RETRY_ATTEMPTS));

            int attemptCount = 0;
            do
            {
                try
                {
                    attemptCount++;
                    Thread.Sleep(delayInSeconds * 1000);
                    smtpServer.Send(mailMessage);
                    break;
                }
                catch
                {
                    if (attemptCount > retryAttempts)
                    {
                        throw;
                    }
                }
            } while (attemptCount <= retryAttempts);
        }


    }
}
