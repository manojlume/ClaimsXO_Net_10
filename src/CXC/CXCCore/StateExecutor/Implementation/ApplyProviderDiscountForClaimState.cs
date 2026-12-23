
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXCCore.StateExecutor.Implementation
{
    /// <summary>
    /// Updates copays with discounted copay amounts where applicable based on the metadata in DiscountedCopay table
    /// Also flags Claims having Non discounted Copay and Providers if configured so in metadata
    /// 
    /// </summary>
    class ApplyProviderDiscountForClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ApplyProviderDiscountForClaimState));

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


                //Flag Non-Discounted Copay
                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForNonDiscountedCopayClaims(this.LifeCycle.TPAId));
                string processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_PROVIDER_NO_DISCOUNT + " for " + updatedRecordCount + " claims having Non-Discounted Copay.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                //Flag Non-Discounted Providers
                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForNonDiscountedProvidersClaims(tpaId));
                processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_PROVIDER_NO_DISCOUNT + " for " + updatedRecordCount + " claims having Non-Discounted provider.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                //Update copay as discounted value
                updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateDiscountedCopayInClaims(tpaId));
                processedMsg = "Updated Copay as discounted value for " + updatedRecordCount + "  claims.";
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
