using CXC.GDI.Utility;
using CXCCore.Enterprise.Interface;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.GDI.StateExecutor.Implementation
{
    public class InsertClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertClaimState));

        protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            int updatePayTheProviderCount = dh.UpdateData(GDI_SQLSource.GenUpdatePayTheProviderForLH1Claims(tpaId, carrierId));
            StringBuilder processedMsg = new StringBuilder("No. of claims for which PayTheProvider was set : ").Append(updatePayTheProviderCount);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }
    }
}
