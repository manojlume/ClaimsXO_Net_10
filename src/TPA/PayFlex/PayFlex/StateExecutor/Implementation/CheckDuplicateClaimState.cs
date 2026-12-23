using System;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    class CheckDuplicateClaimState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CheckDuplicateClaimState));

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance; 
            string tpaId = this.LifeCycle.TPAId;
            string carrierId = this.LifeCycle.CarrierId;
            string serviceType = this.LifeCycle.ServiceType;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(";").Append("CarrierID= ").Append(carrierId);

            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                 
                CheckForDuplicates(dh, tpaId, carrierId, serviceType, null);
                 
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
        }

        protected virtual void CheckForDuplicates(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            ClaimHelper.FlagDuplicateClaims(dh, tpaId, carrierId, serviceType);
        }
        
    }
}
