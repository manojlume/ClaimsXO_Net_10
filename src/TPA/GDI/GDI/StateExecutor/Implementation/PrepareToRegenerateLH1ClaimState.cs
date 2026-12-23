using System;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXC.GDI.StateExecutor.Implementation
{
    class PrepareToRegenerateLH1ClaimState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PrepareToRegenerateLH1ClaimState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        private string layoutFileName = null;

        protected override int Run()
        {

            int result = 0;
             StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;

            try
            {

                state = this.LifeCycle.State;
                mapType = this.LifeCycle.MapType;
                tpaId = this.LifeCycle.TPAId;

               
                layoutFileName = this.LifeCycle.ConfigFile;

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                #endregion validate inputs


                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
                Security cxcSecurity = new Security();


                int updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedForLH1ClaimsForEmployeeAndAllDependantsForRegeneration(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append(" for ").Append(updatedRecordCount).Append(" Employee And all Dependant claims.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedForLH1ClaimsForEmployeeOnlyForRegeneration(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append(" for ").Append(updatedRecordCount).Append(" Employee claims.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedForLH1ClaimsForListedDependantsOnlyForRegeneration(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append(" for ").Append(updatedRecordCount).Append(" listed Dependants claims.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedForLH1ClaimsForCXCIDsForRegeneration(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append(" for ").Append(updatedRecordCount).Append(" CXC IDs.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());

            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                result = -1;
            }

            return result;
        }


    
    
    }
}
