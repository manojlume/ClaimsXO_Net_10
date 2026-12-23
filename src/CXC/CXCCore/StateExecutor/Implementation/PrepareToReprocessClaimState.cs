
using System;
using System.Linq;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class PrepareToReprocessClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(PrepareToReprocessClaimState));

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
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                string reprocessClaimsStr = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM, CoreConstants.CONFIG_PARAM_REPROCESS_CLAIM, false);
                bool reprocessClaims = false;
                if (!String.IsNullOrEmpty(reprocessClaimsStr))
                {
                    reprocessClaims = Convert.ToBoolean(reprocessClaimsStr);
                }


                if (reprocessClaims)
                {

                    DateTime? baselineServiceDate=null;
                    DateTime? baselineCrossoverDate=null;
                   
                    string processedFlags = null;
                    int weeksToGoBackInHistory = 0;
                    string carrierId = null;
                    string eins = null;
                    string channels = null;
                                       

                    #region get Baseline Service Date
                    string baselineServiceDateStr = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM, CoreConstants.CONFIG_PARAM_BASELINE_SERVICE_DATE, false);
                    if (!String.IsNullOrEmpty(baselineServiceDateStr))
                    {
                        baselineServiceDate = Convert.ToDateTime(baselineServiceDateStr);
                    }
                    
                    #endregion get Baseline Service Date
                     
                    #region get Baselined Crossover Date
                    string baselineCrossoverDateStr = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM, CoreConstants.CONFIG_PARAM_BASELINE_DATE, false);
                    if (!String.IsNullOrEmpty(baselineCrossoverDateStr))
                    {
                        baselineCrossoverDate = Convert.ToDateTime(baselineCrossoverDateStr);
                    }
                    #endregion get Baselined CrossoverDate

                     
                    #region get Weeks to go back in history
                    string weeksToGoBackInHistoryStr = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM, CoreConstants.CONFIG_PARAM_WEEKS_IN_HISTORY, false);
                    if (!String.IsNullOrEmpty(weeksToGoBackInHistoryStr))
                    {
                        weeksToGoBackInHistory = Convert.ToInt32(weeksToGoBackInHistoryStr);
                    }
                    if (String.IsNullOrEmpty(weeksToGoBackInHistoryStr) || weeksToGoBackInHistory <= 0)
                    {
                        weeksToGoBackInHistory = 0;
                       
                    }
                    #endregion get Weeks to go back in history
                    
                    #region get carrier
                    carrierId = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM, CoreConstants.CONFIG_PARAM_CARRIER, false);
                    #endregion get carrier
                     
                    #region get EINs
                    eins = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM, CoreConstants.CONFIG_PARAM_EINS, false);
                    #endregion get EINs

                    #region get Channels
                    channels = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM, CoreConstants.CONFIG_PARAM_CHANNELS, false);
                    #endregion get Channels

                    #region processed flags
                    processedFlags = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM, CoreConstants.CONFIG_PARAM_PROCESSED_FLAGS, false);
                    if (String.IsNullOrEmpty(processedFlags))
                    {
                        StringBuilder errorMsg = new StringBuilder("\nNo Processed Flags are specified under ").Append(CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM).Append(" in StateParams.xml.");
                        throw new CXCConfigException(errorMsg.ToString());
                    }
                    #endregion processed flags
                                         
                    #region Reset processsed flag

                    #region Publish Msg Before Processing
                    StringBuilder beforeProcessingMsg = new StringBuilder("\nPreparing to Reset Processed Flag for Claims with:");

                    beforeProcessingMsg.Append("\n\t Processed Flags: ").Append(processedFlags);

                    if (baselineServiceDate.HasValue)
                    {
                        beforeProcessingMsg.Append("\n\t On or After Service Date: ").Append(String.Format("{0:yyyyMMdd}", baselineServiceDate.Value));
                    }

                    if (baselineCrossoverDate.HasValue)
                    {
                        beforeProcessingMsg.Append("\n\t On or After CrossOver Date: ").Append(String.Format("{0:yyyyMMdd}", baselineCrossoverDate.Value));
                    }

                    if (!String.IsNullOrEmpty(carrierId))
                    {
                        beforeProcessingMsg.Append("\n\t for Carrier: ").Append(carrierId);
                    }

                    if (!String.IsNullOrEmpty(eins))
                    {
                        beforeProcessingMsg.Append("\n\t for EINs: ").Append(eins);
                    }

                    if (!String.IsNullOrEmpty(channels))
                    {
                        beforeProcessingMsg.Append("\n\t for Channel: ").Append(channels);
                    }

                    if (weeksToGoBackInHistory > 0)
                    {
                        beforeProcessingMsg.Append("\n\tNo. Weeks To Go Back In History: ").Append(weeksToGoBackInHistory);
                    }

                    Console.WriteLine(beforeProcessingMsg);
                    log.Info(beforeProcessingMsg);
                    #endregion Publish Msg Before Processing

                    string processedMsg = null;
                    int updatedRecordCount = 0;

                    updatedRecordCount = dh.UpdateData(SQLSource.GenResetProcessedFlagSql(tpaId, carrierId, eins.ToStringList(), channels.ToStringList(), baselineCrossoverDate, baselineServiceDate, weeksToGoBackInHistory, processedFlags.Split(',').ToList<String>()));
                    processedMsg = "Reset Processed flag for " + updatedRecordCount + " claims .";
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);

                    #endregion Reset processsed flag

                }
                else
                {
                    msg = new StringBuilder(CoreConstants.CONFIG_PARAM_REPROCESS_CLAIM).Append(" under ").Append(CoreConstants.CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM).Append(" is turned off in StateParams.xml. So no claims will be reprocessed.");
                    Console.WriteLine(msg.ToString());
                    log.Warn(msg.ToString());
                }
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
        }


        private bool IncludesProcessedClaims(string processedFlags)
        {
            bool includesProcessedClaims = false;
            string[] flags = processedFlags.Split(',');
            foreach (string flag in flags)
            {
                if (flag.Trim().Equals(ClaimConstants.CLAIM_PROCESSED_YES))
                {
                    includesProcessedClaims = true;
                    break;
                }
            }
            return includesProcessedClaims;
        }


      
    }
}
