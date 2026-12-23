using System;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class ValidateTPAApprovedClaimsState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateTPAApprovedClaimsState));
        protected string tpaId = null;
        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;
            StringBuilder processedMsg = null;


            tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs


                PreValidate(tpaId);

                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlFoZeroAmtTPAApprovedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_ZERO_AMOUNT).Append(" for ").Append(updatedRecordCount).Append(" approvals.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);




                updatedRecordCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForDuplicateTPAApprovedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_DUPLICATE).Append(" for ").Append(updatedRecordCount).Append(" approvals.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);



                updatedRecordCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForInvalidTPAApprovedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_NO_MATCH).Append(" for ").Append(updatedRecordCount).Append(" approvals.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                                
                updatedRecordCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForValidTPAApprovedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_VALIDATED).Append(" for ").Append(updatedRecordCount).Append(" approvals.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
               
                PostValidate(tpaId);




            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
        }


        protected virtual void PreValidate(string tpaId)
        {
        }


        protected virtual void PostValidate(string tpaId)
        {
        }


    }
}

