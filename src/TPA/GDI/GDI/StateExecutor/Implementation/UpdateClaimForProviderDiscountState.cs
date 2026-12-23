using System;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.GDI.StateExecutor.Implementation
{

    class UpdateClaimForProviderDiscountState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateClaimForProviderDiscountState));

        private IDataHandler dh = DataHandler.Instance;
        protected string tpaId = null;
        protected string serviceType = null;

        protected override int Run()
        {
            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
            this.serviceType = this.LifeCycle.ServiceType;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", ServiceType=").Append(serviceType);

            log.Info(msg.ToString());

            try
            {
                StringBuilder processedMsg = null;
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                #endregion validate inputs


                int updateCountForNewClaims = dh.UpdateData(GDI_SQLSource.GenUpdateProviderDiscountFlagSqlForClaims(tpaId, serviceType));
                processedMsg = new StringBuilder("No. of Claims marked for Provider Discount : ").Append(updateCountForNewClaims);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());

                 
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                status = -1;
            }
            return status;
        }
    }
}
