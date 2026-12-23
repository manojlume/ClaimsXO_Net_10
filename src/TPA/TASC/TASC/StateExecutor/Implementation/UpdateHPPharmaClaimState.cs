using System;
using System.Text;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    
    class UpdateHPPharmaClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateHPPharmaClaimState));

        private IDataHandler dh = DataHandler.Instance;

        protected override int Run()
        {
            int status = 0;

            string tpaId = this.LifeCycle.TPAId;
            string carrierId = this.LifeCycle.CarrierId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            log.Info(msg.ToString());


            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new ApplicationException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                int updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenCancelSqlForHPPharmaClaims(tpaId));
                string processedMsg = "No. of HP Pharma Claims Cancelled = " + updatedRecordCount;
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + ".\r\n" + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                status = -1;

            }
            return status;
        }
    }
}
