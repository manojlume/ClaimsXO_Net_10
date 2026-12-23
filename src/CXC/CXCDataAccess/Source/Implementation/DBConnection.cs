using Microsoft.Data.SqlClient;
using CXCDataAccess.Config;
using System;

namespace CXCDataAccess.Source.Implementation
{
    sealed class DBConnection
    {
        private string dbName;
        private string dbServerName;
        private string dbUserId;
        private string dbPassword;
        private bool isViaIPAddress=false;
        private string dbConnectTimeout;
        private bool trustServerCertificate = false;
        private int maxPoolSize=0;

        public string ConnectionString { get; internal set; }

        private DBConnection()
        {
            this.setConnectionProps();
            this.setConnectionString();
        }

        public static readonly DBConnection Instance = new DBConnection();

        private void setConnectionProps()
        {
            this.dbName =DBConfig.Decrypt( DBConfig.GetDBParam(Constants.DB_PARAM_NAME));
            this.dbServerName = DBConfig.Decrypt( DBConfig.GetDBParam(Constants.DB_PARAM_SERVER_NAME));
            this.dbUserId = DBConfig.Decrypt(DBConfig.GetDBParam(Constants.DB_PARAM_USER_ID));
            this.dbPassword = DBConfig.Decrypt(DBConfig.GetDBParam(Constants.DB_PARAM_PASSWORD));
            this.dbConnectTimeout = DBConfig.GetDBParam(Constants.DB_PARAM_CONNECTION_TIME_OUT);
            
            string maxPoolSizeStr = DBConfig.GetDBParam(Constants.DB_PARAM_MAX_POOL_SIZE);
            if (!String.IsNullOrEmpty(maxPoolSizeStr))
            {
                this.maxPoolSize = Convert.ToInt32(maxPoolSizeStr);
            }

            string isViaIPAddressStr = DBConfig.GetDBParam(Constants.DB_PARAM_IS_VIA_IP_ADDRESS);
            if (!String.IsNullOrEmpty(isViaIPAddressStr))
            {
                this.isViaIPAddress = Convert.ToBoolean(isViaIPAddressStr);
            }

            string trustServerCertificateStr = DBConfig.GetDBParam(Constants.DB_PARAM_TRUST_SERVER_CERTIFICATE);
            if (!String.IsNullOrEmpty(trustServerCertificateStr))
            {
                this.trustServerCertificate = Convert.ToBoolean(trustServerCertificateStr);
            }

        }

        private void setConnectionString()
        {


            this.ConnectionString = Constants.DB_PERSIST_SECURITY_INFO + "=False;";



            if (isViaIPAddress)
            {
                this.ConnectionString = this.ConnectionString + Constants.DB_DATASOURCE + "=" + this.dbServerName + ",1433; Network Library=DBMSSOCN;";
            }
            else
            {
                this.ConnectionString = this.ConnectionString + Constants.DB_DATASOURCE + "=" + this.dbServerName + ";";
            }
            this.ConnectionString = this.ConnectionString + Constants.DB_INITIALCATALOG + "=" + this.dbName + ";";

            if (!String.IsNullOrEmpty(dbUserId))
            {
                this.ConnectionString = this.ConnectionString + Constants.DB_USER_ID + "=" + this.dbUserId + ";" +
                                       Constants.DB_PWD + "=" + this.dbPassword + ";";
            }
            else
            {
                this.ConnectionString = this.ConnectionString + Constants.DB_INTEGRATED_SECURITY + "=True;";
            }

            if (this.maxPoolSize > 0)
            {
                this.ConnectionString = this.ConnectionString + Constants.DB_MAX_POOL_SIZE + "=" + this.maxPoolSize + ";";
            }

            this.ConnectionString = this.ConnectionString + Constants.DB_CONNECT_TIMEOUT + "=" + this.dbConnectTimeout + ";" + Constants.DB_PARAM_TRUST_SERVER_CERTIFICATE + "=" + this.trustServerCertificate;
            
        }


       
        public SqlConnection get()
        {
            return new SqlConnection(this.ConnectionString);
        }


        public SqlConnection get(string connectionString)
        {
            return new SqlConnection(connectionString);
        }

       
    }
}
