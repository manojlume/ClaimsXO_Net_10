using CXC.Elevate.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System.Data;
using System.Text;

namespace CXC.Elevate.StateExecutor.Implementation
{
    public class InsertClientState : CXCCore.StateExecutor.Implementation.InsertClientState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertClientState));

        protected override void MassageClientBeforeInsert(DataRow drClient)
        {
            drClient[CoreConstants.DBCOLUMN_EIN] = Elevate_Constants.CLAIM_DEFAULT_EIN;
        }

    }
}
