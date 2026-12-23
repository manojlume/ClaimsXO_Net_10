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
    
    class UpdatePostValidateUHCClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdatePostValidateUHCClaimState));

        private IDataHandler dh = DataHandler.Instance;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;
        protected string fileNamePatternForFlaggingRevAdjClaim = null;
        protected override int Run()
        {
            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
            this.carrierId = this.LifeCycle.CarrierId;
            this.serviceType = this.LifeCycle.ServiceType;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            msg.Append(", ServiceType=").Append(serviceType);

            log.Info(msg.ToString());

            try
            {
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                #endregion validate inputs


                int updateCountForAdjustmentAndReversalClaims = dh.UpdateData(GDI_SQLSource.GenFlagReversalAndAdjustmentClaims(tpaId, carrierId, serviceType, fileNamePatternForFlaggingRevAdjClaim));
                if(!string.IsNullOrEmpty(fileNamePatternForFlaggingRevAdjClaim))
                {
                    string processedMsg = $"No. of UHC Adjustment/Reversal claims with file name containing {fileNamePatternForFlaggingRevAdjClaim} flagged as MANAGG : {updateCountForAdjustmentAndReversalClaims}";
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }
                
                
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                status = -1;
            }

            return status;

        }

        public override void InitFromConfig()
        {
            base.InitFromConfig();

            #region read FLAGS params
            fileNamePatternForFlaggingRevAdjClaim = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, this.LifeCycle.State, GDI_Constants.CONFIG_PARAM_FILE_NAME_PATTERN_FOR_FLAGGING_REV_ADJ, false);
            #endregion read FLAGS params
            

        }
    }
}
