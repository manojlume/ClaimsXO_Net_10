using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.GDI.StateExecutor.Implementation
{
    class CancelAdjClaimPostAggregateState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CancelAdjClaimPostAggregateState));

        private IDataHandler dh = DataHandler.Instance;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string EIN = null;

        protected override int Run()
        {
            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
            this.carrierId = this.LifeCycle.CarrierId;
            this.EIN = this.LifeCycle.EIN;
            
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            msg.Append(", EIN=").Append(EIN);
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


                int updateCountForCancelledClaims = dh.UpdateData(GDI_SQLSource.GenUpdateSqlToCancelAdjClaims(tpaId, carrierId, EIN));
                processedMsg = new StringBuilder("No. of Unprocessed claims with adjustment reimbursement type set to cancelled: ").Append(updateCountForCancelledClaims);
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
