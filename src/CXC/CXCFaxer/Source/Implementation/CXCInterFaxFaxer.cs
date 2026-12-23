using System;
using System.Text;
using System.Threading;
using CXCFaxer.Source.Interface;
using CXCFaxer.Source.Model;
using log4net;

namespace CXCFaxer.Source.Implementation
{
    class CXCInterFaxFaxer : IFaxer
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(CXCInterFaxFaxer));

        private static readonly string CONFIG_NODE_PATH = "InterFax";
        private static readonly string VERB_EQ = "EQ";
        public static readonly int RESULT_CODE_MAX_ATTEMPTS_FOR_POLLING_EXCEEDED = -1011;
        public static readonly int MAX_ATTEMPTS_ALLOWED = 3;

        public static readonly int DUMMY_STATUS_CODE_FOR_FAX_QUERY_RESULT_EMPTY = 5000;


        private readonly string userName = null;
        private readonly string password = null;
       
        static readonly CXCInterFaxFaxer _instance = new CXCInterFaxFaxer();
        public static CXCInterFaxFaxer Instance
        {
            get
            {
                return _instance;
            }
        }

        private CXCInterFaxFaxer()
        {
            userName = CXCFaxer.Config.FaxerConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_NODE_USER_NAME);

            password = CXCFaxer.Config.FaxerConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_NODE_PASSWORD);

            password = CXCFaxer.Config.FaxerConfig.decrypt(password);

           
        }

        public long SendFax(string faxNumber, byte[] message, string fileType)
        {
            
            InterFax.InterFaxSoap interFaxSoap = new InterFax.InterFaxSoapClient();

            InterFax.SendfaxExRequest request = new InterFax.SendfaxExRequest();
            request.FaxNumbers = faxNumber;
            request.FilesData = message;
            request.FileTypes = fileType;
            request.FileSizes = message.Length.ToString();
            request.Password = password;
            request.Username = userName;
            InterFax.SendfaxExResponse response = interFaxSoap.SendfaxEx(request);
            return response.SendfaxExResult;
        }



        public long SendFax(string faxNumber, string message, string fileType)
        {
            
            long faxResultCode = 0;
            InterFax.InterFaxSoap interFaxSoap = new InterFax.InterFaxSoapClient();


            #region using SendCharFax
            faxResultCode = interFaxSoap.SendCharFax(userName, password, faxNumber, message, fileType);
            #endregion using SendCharFax

                       
            return faxResultCode;
        }


        public QueryResponse GetFaxStatus(QueryRequest request)
        {
            StringBuilder processedMsg = null;
            QueryResponse queryResponse = null;
            string transactionId = request.TransactionId;
            try
            {
                InterFax.FaxQueryRequest faxQueryRequest = new InterFax.FaxQueryRequest();
                faxQueryRequest.Verb = VERB_EQ;
                faxQueryRequest.VerbData = transactionId;
                faxQueryRequest.MaxItems = request.MaxItems;
                faxQueryRequest.Username = userName;
                faxQueryRequest.Password = password;


                InterFax.InterFaxSoap interFaxSoap = new InterFax.InterFaxSoapClient();
                InterFax.FaxQueryResponse faxQueryResponse = null;

                
                long resultCode=0;
                int attempt = 0;

                do
                {
                    if (resultCode == RESULT_CODE_MAX_ATTEMPTS_FOR_POLLING_EXCEEDED)
                    {
                        Thread.Sleep(60000);
                    }
                    attempt++;
                    faxQueryResponse = interFaxSoap.FaxQuery(faxQueryRequest);
                    

                } while (faxQueryResponse.ResultCode == RESULT_CODE_MAX_ATTEMPTS_FOR_POLLING_EXCEEDED && attempt < MAX_ATTEMPTS_ALLOWED);

                resultCode = faxQueryResponse.ResultCode;
                if (resultCode == RESULT_CODE_MAX_ATTEMPTS_FOR_POLLING_EXCEEDED)
                {
                    processedMsg = new StringBuilder(Constants.MSG_MAX_ATTEMPTS_FOR_POLLING_EXCEEED).Append(" for Fax Transaction ID: ").Append(transactionId);
                    log.Error(processedMsg);
                    Console.WriteLine(processedMsg);
                    throw new ApplicationException(processedMsg.ToString());
                }
                queryResponse = GetQueryResponse(faxQueryResponse);

                processedMsg = new StringBuilder("ResultCode=").Append(queryResponse.ResultCode).Append(", StatusCode=").Append(queryResponse.StatusCode);
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);

            }

            catch
            {
                StringBuilder errMsg = new StringBuilder("Error querying for Fax Status for Transaction ID:").Append(transactionId);
                log.Error(errMsg.ToString());
                throw;
            }

           return queryResponse;
        }


        private QueryResponse GetQueryResponse( InterFax.FaxQueryResponse faxQueryResponse)
        {
            QueryResponse queryResponse = new QueryResponse();
            queryResponse.ResultCode = faxQueryResponse.ResultCode;
            if (faxQueryResponse.ResultCode == 0)
            {
                if (faxQueryResponse.FaxQueryResult != null && faxQueryResponse.FaxQueryResult.Length == 1)
                {
                    queryResponse.StatusCode = faxQueryResponse.FaxQueryResult[0].Status;
                }
                else
                {
                    queryResponse.StatusCode = DUMMY_STATUS_CODE_FOR_FAX_QUERY_RESULT_EMPTY;
                    StringBuilder processedMsg = new StringBuilder(Constants.MSG_FAX_QUERY_RESULT_IS_EMPTY);
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }
            }


            return queryResponse;


        }
    }
}
