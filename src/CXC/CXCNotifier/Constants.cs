
namespace CXCNotifier
{
    public static class Constants
    {

        #region Config Nodes
        public static readonly string CONFIG_EMAIL_CLIENT = "EmailClient";
        public static readonly string CONFIG_SMTP_HOST = "SMTPHost";
        public static readonly string CONFIG_SMTP_PORT = "SMTPPort";
        public static readonly string CONFIG_USER_ID = "UserId";
        public static readonly string CONFIG_PASSWORD = "UserPassword";
        public static readonly string CONFIG_HOLD_EMAILS = "HoldEmails";
        public static readonly string CONFIG_FROM_ADDRESS = "FromAddress";
        public static readonly string CONFIG_SEND_DELAY = "SendDelayInSeconds";
        public static readonly string CONFIG_RETRY_ATTEMPTS = "RetryAttempts";

        public static readonly string CONFIG_ACCESS_KEY = "AccessKey";
        public static readonly string CONFIG_SECRET_KEY = "SecretKey";

        #endregion Config Nodes

        #region Messages
        public static readonly string MSG_EMAIL_CLIENT_NOT_SUPPORTED = "This Email Client is not supported";
        #endregion Messages

    }
}
