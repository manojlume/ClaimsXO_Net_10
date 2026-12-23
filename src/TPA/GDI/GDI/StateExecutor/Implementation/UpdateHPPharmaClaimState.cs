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
    
    class UpdateHPPharmaClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateHPPharmaClaimState));

        private IDataHandler dh = DataHandler.Instance;
        protected string tpaId = null;
        protected string carrierId = null;
        

        protected override int Run()
        {
            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
            this.carrierId = this.LifeCycle.CarrierId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            log.Info(msg.ToString());

            try
            {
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


                int updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenCancelSqlForHPPharmaClaims(tpaId));
                string processedMsg = "No. of HP Pharma Claims Cancelled = " + updatedRecordCount;
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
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
