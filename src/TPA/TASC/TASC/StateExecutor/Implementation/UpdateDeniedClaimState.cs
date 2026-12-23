using System;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class UpdateDeniedClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateDeniedClaimState));

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateReimbursementTypeSqlForDeniedClaim(tpaId));
                string processedMsg = "Updated ReimbursementType for " + updatedRecordCount + " denied claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + ".\r\n" + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                updateStatus = -1;
            }

            return updateStatus;
        }



        

    }
}
