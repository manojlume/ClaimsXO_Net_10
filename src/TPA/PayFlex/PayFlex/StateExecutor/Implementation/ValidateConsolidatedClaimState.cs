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
    public class ValidateConsolidatedClaimState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateConsolidatedClaimState));
        

        protected override int Run()
        {
            int updateStatus = 0;
            int xOutConsolidatedClaimsAfterDays = 550;
            IDataHandler dh = DataHandler.Instance;

            

            string tpaId = this.LifeCycle.TPAId;
            string carrierId = this.LifeCycle.CarrierId;
            string state = this.LifeCycle.State;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                StringBuilder processedMsg = null;


                int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForLockedInConsolidatedClaim(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_LOCKED).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForInvalidGroupInConsolidatedClaim(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_INVALID_GROUP).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForNoSubstantConsolidatedClaim(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_NOT_ELIGIBLE_FOR_MATCHING).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForNotNewConsolidatedClaim(tpaId));
                //processedMsg = new StringBuilder("Set Processed to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_NOT_NEW).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);

               

                bool isFlagCoPayOnly = CheckCoPayOnlyFlag(tpaId, carrierId, state);
                if (isFlagCoPayOnly)
                {
                    updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForOnlyCoPayConsolidatedClaim(tpaId));
                    processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_CLAIM_HAS_ONLY_COPAY).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                }


                #region Mark OLD Consolidated Claims

                string daysAfterCoveragePeriod = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_APPLY_PLAN_END, PayFlex_Constants.CONFIG_PARAM_DAYS_AFTER_COVERAGE_PERIOD, false);
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForOldUnprocessedConsolidatedClaim(tpaId, daysAfterCoveragePeriod));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_OLD).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                
                #endregion

                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForValidConsolidatedClaim(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                #region X Out ConsolidatedClaims

                //Get the configure number of days after which CCs are required to be Xed out
                string xOutConsolidatedClaimsAfterDaysStr = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_STATE_APPLY_PLAN_END, PayFlex_Constants.CONFIG_PARAM_XOUT_INVGRP_AND_NOSUBSTANT_DAYS_AFTER_SERVICE_DATE, false);
                if (!String.IsNullOrEmpty(xOutConsolidatedClaimsAfterDaysStr))
                {
                    xOutConsolidatedClaimsAfterDays = Convert.ToInt16(xOutConsolidatedClaimsAfterDaysStr);
                }
                 
                //X out INVGRP ConsolidatedCLaims
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlToXOutConsolidatedClaimsByStatus(tpaId, PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_INVALID_GROUP, xOutConsolidatedClaimsAfterDays));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_INVALID_GROUP).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //X out NOSUBSTANT ConsolidatedCLaims
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlToXOutConsolidatedClaimsByStatus(tpaId, PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_NOT_ELIGIBLE_FOR_MATCHING, xOutConsolidatedClaimsAfterDays));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_NOT_ELIGIBLE_FOR_MATCHING).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //XX out not valid TOBEMATCHED Consolidated Claims
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlToXXOutConsolidatedClaimsByStatus(tpaId, PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_XX_TO_BE_MATCHED).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                //XX out not valid MATCHED Consolidated Claims
                updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlToXXOutConsolidatedClaimsByStatus(tpaId, PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED));
                processedMsg = new StringBuilder("Set Status to ").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_XX_MATCHED).Append(" for ").Append(updatedRecordCount).Append(" consolidated claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                #endregion


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;

        }

        private static bool CheckCoPayOnlyFlag(string tpaId, string carrierId, string state)
        {
            string updateOnlyCopayStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), PayFlex_Constants.CONFIG_FLAG_FOR_ONLY_COPAY, false);
            bool isCoPayFlagOnly = false;
            if (!String.IsNullOrEmpty(updateOnlyCopayStr))
            {
                if (Convert.ToBoolean(updateOnlyCopayStr))
                {
                    isCoPayFlagOnly = true;
                }
            }
            else
            {
                isCoPayFlagOnly = true;
            }
            return isCoPayFlagOnly;
        }


         
    }
}