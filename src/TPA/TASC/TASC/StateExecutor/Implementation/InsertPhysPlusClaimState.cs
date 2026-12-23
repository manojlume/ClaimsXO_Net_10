

using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertPhysPlusClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {

        protected new static ILog log = LogManager.GetLogger(typeof(InsertPhysPlusClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetSubscriberMemberID(drClaim);
            
        }


        private void SetSubscriberMemberID(DataRow drClaim)
        {
            string subscriberMemberId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID);
            if (string.IsNullOrEmpty(subscriberMemberId))
            {
                drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = subscriberMemberId.Substring(0, subscriberMemberId.Length-3);
            }
        }


    }
}

