
using System;
using System.Data;
using CXCCore;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertUHCRVPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertUHCRVPharmaClaimState));

      

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //Removing the "M" at the end of SubscriberId so as match with the ParticipantId in XOFilter file
            // and persisting it as PayorId since XOFilter has subsciberId and not SSN for UHCRV members
            string subscriberId = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SUBSCRIBER_ID]);
            subscriberId=subscriberId.Trim();
            drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = subscriberId.Substring(0, subscriberId.Length - 1);
        }

    }
}
