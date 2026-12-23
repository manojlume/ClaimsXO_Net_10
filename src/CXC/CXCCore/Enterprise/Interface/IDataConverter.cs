using System.Collections.Generic;
using System.Data;

namespace CXCCore.Enterprise.Interface
{
    public interface IDataConverter
    {
        object ConvertData(DataTable dtClaim, IDictionary<string, string> options = null);
    }
}
