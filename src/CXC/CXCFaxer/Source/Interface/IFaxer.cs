using CXCFaxer.Source.Model;

namespace CXCFaxer.Source.Interface
{
    public interface IFaxer
    {
        long SendFax(string faxNumber, string message, string fileType);
        long SendFax(string faxNumber, byte[] message, string fileType);

        QueryResponse GetFaxStatus(QueryRequest request);
        
    }
}
