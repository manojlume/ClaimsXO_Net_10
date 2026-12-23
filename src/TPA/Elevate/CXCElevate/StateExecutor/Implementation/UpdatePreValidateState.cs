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

namespace CXC.Elevate.StateExecutor.Implementation
{
    class UpdatePreValidateState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdatePreValidateState));

        private readonly IDataHandler dh = DataHandler.Instance;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;

        protected override int Run()
        {
            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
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


                int noOfClaimsUpdatedForPayee = dh.UpdateData(CXC.Elevate.Utility.Elevate_SQLSource.GenUpdateProcessedSqlForEmployeeFirstNameAndLastNameInClaims(tpaId));
                processedMsg = new StringBuilder("No. of Claims updated for Employee details: ").Append(noOfClaimsUpdatedForPayee);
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
