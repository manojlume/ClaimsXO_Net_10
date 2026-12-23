using System;
using System.Text;
using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXC.PayFlex.StateExecutor.Implementation
{
    class CheckDuplicateTransactionState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CheckDuplicateTransactionState));

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;
            string tpaId = this.LifeCycle.TPAId;
            //string carrierId = this.LifeCycle.CarrierId;
            string serviceType = this.LifeCycle.ServiceType;
            
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);//.Append(";").Append("CarrierID= ").Append(carrierId);

            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                CheckForDuplicates(dh, tpaId);
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
        }

        protected virtual void CheckForDuplicates(IDataHandler dh, string tpaId)
        {
            PayFlex_Helper.FlagDuplicateTransaction(dh, null, tpaId);
        }
    }
}
