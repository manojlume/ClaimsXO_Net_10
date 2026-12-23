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
    public class ValidateTPAFinalizedTransactionState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateTPAFinalizedTransactionState));
        protected string state = null;
        protected string tpaId = null;
         

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                StringBuilder processedMsg = null;


                int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForDuplicateTPAFinalizedTxns(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_DUPLICATE).Append(" for ").Append(updatedRecordCount).Append(" Transactions.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForMissingTPAFinalizedTxns(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_MISSING).Append(" for ").Append(updatedRecordCount).Append(" Transactions.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                //has only ineligible Txns
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForIneligibleTPAFinalizedTxns(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_INELIGIBLE).Append(" for ").Append(updatedRecordCount).Append(" Transactions.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                //has no coverage for the TransactionDate
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForTPAFinalizedTxnsWithoutCoverage(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_INELIGIBLE).Append(" for ").Append(updatedRecordCount).Append(" Transactionswithout Eligibility.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                //FT is PlanEnded (XCXCSUBSTANT, XNOMATCH, XNOCLAIMS)
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForPlanEndedTPAFinalizedTxns(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_XINELIGIBLE).Append(" for ").Append(updatedRecordCount).Append(" PlanEnded Transactions.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                //FT has planEnded Associated Claims
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForFinalizedTxnsWithAssociatedPlanEndedConsolidatedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_PLAN_ENDED).Append(" for ").Append(updatedRecordCount).Append(" Finalized Transactions which has associated PlanEnded consolidated claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                //FT is not one of the valid (live or planended) and not one of xxed out Txns
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForFlaggedTPAFinalizedTxns(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_FLAGGED).Append(" for ").Append(updatedRecordCount).Append(" Transactions.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

   
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;

        }

        public override void InitFromConfig()
        {
            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;
 
        }
      
    }
}