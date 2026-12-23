

using System;
using System.Data;
using CXCCore;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertRegenerationFilterState : InsertFilterState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));


        protected override void MassageFilterBeforeInsert(DataRow drFilter)
        {
            string channel = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_CHANNEL);
            if (!String.IsNullOrEmpty(channel))
            {
                channel = channel.Trim().ToUpper();

                if (channel.Equals(GDI_Constants.FILTER_INDICATOR_FOR_SERVCICETYPE_BOTH))
                {
                    channel = null;
                }
                else if (channel.Equals(GDI_Constants.FILTER_INDICATOR_FOR_SERVCICETYPE_MEDICAL))
                {
                    channel = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
                }
                else if (channel.Equals(GDI_Constants.FILTER_INDICATOR_FOR_SERVCICETYPE_PHARMA))
                {
                    channel = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
                }
                else
                {
                    throw new CXCInvalidChannelException(new CXCExceptionContext { Channel = channel });
                }
                drFilter[CoreConstants.DBCOLUMN_CHANNEL] = channel;
            }
        }
              
       
    }
}
