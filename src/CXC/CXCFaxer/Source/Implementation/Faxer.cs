
using System;
using CXCFaxer.Source.Interface;
using CXCFaxer.Source.Model;

namespace CXCFaxer.Source.Implementation
{
    public class Faxer :IFaxer
    {
        private const string FAXER_INTERFAX = "InterFax";

        private static IFaxer _instance=null;

        public static IFaxer Instance
        {
            get
            {
                return _instance;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1065:DoNotRaiseExceptionsInUnexpectedLocations", Justification = "We do not support any other Faxer types other than the ones listed in the static constructor")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeSmell.Blocker", "S3877:Exceptions should not be thrown from unexpected methods", Justification = "We do not support any other Faxer types other than the ones listed in the static constructor")]
        static Faxer()
        {
            string faxerName = CXCFaxer.Config.FaxerConfig.getDBParam(Constants.CONFIG_NODE_FAXER_NAME);

            switch (faxerName)
            {
                case FAXER_INTERFAX:
                    _instance = CXCInterFaxFaxer.Instance;
                    break;
                
                default:
                    throw new ApplicationException(Constants.MSG_FAXER_NOT_SUPPORTED); //NOSONAR
            }

        }


        public long SendFax(string faxNumber, string message, string fileType)
        {
            return _instance.SendFax(faxNumber, message, fileType);
        }

        public long SendFax(string faxNumber, byte[] message, string fileType)
        {
            return _instance.SendFax(faxNumber, message, fileType);
        }

        public QueryResponse GetFaxStatus(QueryRequest request)
        {
            return _instance.GetFaxStatus(request);
        }
      
    }
}
