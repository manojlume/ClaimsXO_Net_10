using CXCCore;
using log4net;
using CXCCore.Utility;
using System.Data;
using System;
using System.Text;
 

namespace CXC.HQY.StateExecutor.Implementation
{
    public class InsertTPACarrierClaimState : CXC.PayFlex.StateExecutor.Implementation.InsertPayFlexCarrierClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertTPACarrierClaimState));
          

        protected override void SetServiceType(DataRow drClaim)
        {
            // Method intentionally left empty.
        }


    }
}
