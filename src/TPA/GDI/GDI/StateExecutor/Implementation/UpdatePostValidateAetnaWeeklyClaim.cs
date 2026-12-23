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
    
    class UpdatePostValidateAetnaWeeklyClaim : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdatePostValidateAetnaWeeklyClaim));

        private IDataHandler dh = DataHandler.Instance;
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

                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                #endregion validate inputs


                int updateCountForNewClaims = dh.UpdateData(GDI_SQLSource.GenFlagNewClaimsWithUnprocessedReversalsOrAdjustments(tpaId, carrierId, serviceType));
                processedMsg = new StringBuilder("No. of New claims with Reversals and/or Adjustments flagged : ").Append(updateCountForNewClaims);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());


                int updateCountForReversalAndAdjustmentClaims = dh.UpdateData(GDI_SQLSource.GenFlagReversalAndAdjustmentClaims(tpaId, carrierId, serviceType));
                processedMsg = new StringBuilder("No. of Reversal And Adjustment claims flagged : ").Append(updateCountForReversalAndAdjustmentClaims);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());


                int updateCountForReversalClaims = dh.UpdateData(GDI_SQLSource.RevertBackToOriginalOverAndBeyondAmtForReversalClaims(tpaId, carrierId, serviceType, 100));
                processedMsg = new StringBuilder("No. of Reversals whose OverAndBeyond was reverted back to original amount : ").Append(updateCountForReversalClaims);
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
