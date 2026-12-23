
using System;
using System.Data;
using CXCCore;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;


namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertNonParticipantFilterState : InsertFilterState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertNonParticipantFilterState));

        private const string CHANNEL_MEDICAL = "1";
        private const string CHANNEL_PHARMA = "2";
        private const string CHANNEL_BOTH = "3";


        protected override void MassageFilterBeforeInsert(DataRow drFilter)
        {
            string channel = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_CHANNEL);
            if (channel != null)
            {

                if (channel.Equals(CHANNEL_MEDICAL))
                {
                    channel = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
                }
                else if (channel.Equals(CHANNEL_PHARMA))
                {
                    channel = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
                }
                else
                {
                    channel = null;
                }
            }

            if (channel == null)
            {
                drFilter[CoreConstants.DBCOLUMN_CHANNEL] = DBNull.Value;
            }
            else
            {
                drFilter[CoreConstants.DBCOLUMN_CHANNEL] = channel;
            }
        }


    }
}
