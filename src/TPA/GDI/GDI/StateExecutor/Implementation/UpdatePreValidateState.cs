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
    
    class UpdatePreValidateState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdatePreValidateState));

        private IDataHandler dh = DataHandler.Instance;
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


                int noOfClaimsUpdatedForPayee = dh.UpdateData(GDI_SQLSource.GenUpdateClaimsForPayee(tpaId));
                processedMsg = new StringBuilder("No. of Claims updated for Payee : ").Append(noOfClaimsUpdatedForPayee);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());


                int noOfClaimsUpdatedForPayorId = dh.UpdateData(GDI_SQLSource.GenUpdatePayorIdForClaimsUsingEligibilityFilter(tpaId));
                processedMsg = new StringBuilder("No. of claims updated for PayorId using Eligibility Filter : ").Append(noOfClaimsUpdatedForPayorId);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());


                noOfClaimsUpdatedForPayorId = dh.UpdateData(GDI_SQLSource.GenUpdatePayorIdForClaimsUsingNonParticipantFilter(tpaId));
                processedMsg = new StringBuilder("No. of claims updated for PayorId using Non Participant Filter : ").Append(noOfClaimsUpdatedForPayorId);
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
