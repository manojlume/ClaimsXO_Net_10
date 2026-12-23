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
    public class ValidateTPAFinalizedClaimState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateTPAFinalizedClaimState));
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


                int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForDuplicateFinalizedConsolidatedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_DUPLICATE).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForMissingFinalizedConsolidatedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_MISSING).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                //has only ineligible CCs
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForIneligibleFinalizedConsolidatedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_INELIGIBLE).Append(" for ").Append(updatedRecordCount).Append(" Ineligible consolidated claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                //has no coverage for the ServiceDate
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForFinalizedConsolidatedClaimsWithoutCoverage(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_INELIGIBLE).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims without Eligibility.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                //FC is PlanEnded (XMATCHED or XTOBEMATCHED)
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForPlanEndedFinalizedConsolidatedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_XINELIGIBLE).Append(" for ").Append(updatedRecordCount).Append(" PlanEnded consolidated claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);

                //FC has planEnded Associated Claims
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForFinalizedClaimsWithAssociatedPlanEndedConsolidatedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_PLAN_ENDED).Append(" for ").Append(updatedRecordCount).Append(" Finalized Claims which has associated PlanEnded consolidated claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                //FC has planEnded Associated Transactions
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForFinalizedClaimsWithAssociatedPlanEndedTransactions(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_PLAN_ENDED).Append(" for ").Append(updatedRecordCount).Append(" Finalized Claims which has associated PlanEnded transactions.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                //FC is not one of the valid (live or planended) and not one of xxed out CCs
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlFoFlaggedFinalizedConsolidatedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_FLAGGED).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Helper.LogAndOrWriteToConsole(log, processedMsg);


                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GetUpdateSqlForMultipleFinalizedConsolidatedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_MUTLIPLE).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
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