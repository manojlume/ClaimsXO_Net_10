using System;
using System.Text;
using CXC.PrimePay.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    
    class UpdatePostValidateClaim : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdatePostValidateClaim));

        private IDataHandler dh = DataHandler.Instance;
        protected string tpaId = null;
        
        protected string serviceType = null;

        protected override int Run()
        {
            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
          
            this.serviceType = this.LifeCycle.ServiceType;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            

            log.Info(msg.ToString());

            try
            {
                StringBuilder processedMsg = null;
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(new CXCExceptionContext { Comment = CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE });
                }
                                
                #endregion validate inputs
                
                int updateClaimCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlForProviderInClaim(tpaId));
                processedMsg = new StringBuilder("No. of claims for which CXC generated Provider Id was set: ").Append(updateClaimCount);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());

                updateClaimCount = dh.UpdateData(PrimePay_SQLSource.GenUpdatePayTheProviderInClaim(tpaId));
                processedMsg = new StringBuilder("No. of claims for which PayTheProvider was set: ").Append(updateClaimCount);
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
