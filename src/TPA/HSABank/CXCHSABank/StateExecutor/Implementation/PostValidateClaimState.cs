using CXC.HSABank.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Text;

namespace CXC.HSABank.StateExecutor.Implementation
{

    class PostValidateClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(PostValidateClaimState));

        private readonly IDataHandler dh = DataHandler.Instance;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;

        protected override int Run()
        {
            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
            this.carrierId = this.LifeCycle.CarrierId;
            this.serviceType = this.LifeCycle.ServiceType;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            msg.Append(", ServiceType=").Append(serviceType);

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


                int updateCountForValidClaims = dh.UpdateData(HSABank_SQLSource.GenUpdateFromEligSqlForValidClaims(tpaId));
                processedMsg = new StringBuilder("No. of valid claims updated with Eligibility Info for ").Append(updateCountForValidClaims).Append(" claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                updateCountForValidClaims = dh.UpdateData(HSABank_SQLSource.GenUpdateProcessedSqlForValidClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append(" for ").Append(updateCountForValidClaims).Append(" claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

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
