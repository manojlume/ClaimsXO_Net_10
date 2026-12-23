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

    class ResetNoHistClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ResetNoHistClaimState));

        private IDataHandler dh = DataHandler.Instance;

        protected override int Run()
        {
            int status = 0;

            string tpaId = this.LifeCycle.TPAId;
            string serviceType = this.LifeCycle.ServiceType;
            StringBuilder msg = new StringBuilder("TPAId= ");
            log.Info(msg.ToString());

            try
            {
                StringBuilder processedMsg = null;
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                int updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenUpdateSqlToChangeToNewAndResetNoHistAdjustmentClaims(tpaId, serviceType));
                processedMsg = new StringBuilder("No of NOHIST Adjustment Claims changed to New and reset = ").Append(updatedRecordCount);
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenUpdateSqlToChangeToNewAndResetNoHistReversalClaims(tpaId, serviceType));
                processedMsg = new StringBuilder("No of NOHIST ( BCBSIL,BCBSTX, BCBSOK ) Reversal Claims changed to New and reset = ").Append(updatedRecordCount);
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
