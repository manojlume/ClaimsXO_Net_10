using System;
using System.Text;
using CXC.FlexCorp.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;

namespace CXC.FlexCorp.StateExecutor.Implementation
{
    public class ValidateClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateClaimState));

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            Security cxcSecurity = new Security();

            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {

                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlFoZeroAmtClaims(this.LifeCycle.TPAId));
                string processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(FlexCorp_SQLSource.GenUpdateProcessedSqlForMissingPayorIDInClaims(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_MISSING_PARTICIPANT + " for " + updatedRecordCount + " claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(FlexCorp_SQLSource.GenUpdateProcessedSqlForNegativeClaims(this.LifeCycle.TPAId));
                processedMsg = "Set Processed to " + FlexCorp_Constants.CLAIM_PROCESSED_NEGATIVE_AMOUNT + " for " + updatedRecordCount + " claims.";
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
