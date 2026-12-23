using System;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class CheckProviderState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(CheckProviderState));
        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;
            StringBuilder processedMsg = null;

            string tpaId=this.LifeCycle.TPAId;

            try
            {

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs


                int updatedProviderCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForDuplicateProviders());
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_DUPLICATE).Append(" for ").Append(updatedProviderCount).Append(" Providers.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                int updatedClaimCount = dh.UpdateData(SQLSource.GetUpdateBillingProviderCodeSqlForClaims(tpaId, ClaimConstants.CLAIM_P2PSTATUS_TPA_APPROVED)); 
                processedMsg = new StringBuilder("Set Billing Provider Code for ").Append(updatedClaimCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedClaimCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForValidProvider(tpaId, ClaimConstants.CLAIM_P2PSTATUS_TPA_APPROVED));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_VALID_PROVIDER).Append(" for ").Append(updatedClaimCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedClaimCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForInvalidProvider(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_INVALID_PROVIDER).Append(" for ").Append(updatedClaimCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedClaimCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForCanBeInvoiced(tpaId, ClaimConstants.CLAIM_P2PSTATUS_VALID_PROVIDER));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_CAN_BE_INVOICED).Append(" for ").Append(updatedClaimCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedClaimCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForMissingProviderFax(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_NO_PROVIDER_FAX).Append(" for ").Append(updatedClaimCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
        }


     
    }
}
