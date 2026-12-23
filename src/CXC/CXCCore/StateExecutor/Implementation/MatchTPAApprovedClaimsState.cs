using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXCCore.StateExecutor.Implementation
{
    public class MatchTPAApprovedClaimsState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(MatchTPAApprovedClaimsState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
       
        private string subjectPrefix;
        protected override int Run()
        {
            int updateStatus = 0;
            StringBuilder processedMsg;
            IDataHandler dh = DataHandler.Instance;

            tpaId = this.LifeCycle.TPAId;
            try
            {

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs

                int updatedApprovalCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForTPAApprovalsForNotReadyClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_CLAIM_NOT_READY).Append(" for ").Append(updatedApprovalCount).Append(" approvals.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                int updatedClaimCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForTPAApprovedAmtForMatchingClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_TPA_APPROVED).Append(" for ").Append(updatedClaimCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

             
                updatedApprovalCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForMatchedTPAApprovedClaims(tpaId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append(" for ").Append(updatedApprovalCount).Append(" approvals.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);



                DataTable dtClaimCount = dh.GetDataTable(SQLSource.GenSelectSqlClaimsWithMultipleApprovals(tpaId));
                if (dtClaimCount != null && dtClaimCount.Rows.Count >= 1)
                {
                    int countOfClaimsWithMultipleApprovals = dtClaimCount.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
                    if (countOfClaimsWithMultipleApprovals > 0)
                    {
                        SendEmailAlert(countOfClaimsWithMultipleApprovals);
                        processedMsg = new StringBuilder("No. of Claims approved today that have multiple approvals:").Append(countOfClaimsWithMultipleApprovals);
                        Console.WriteLine(processedMsg);
                        log.Info(processedMsg);
                    }
                }
               
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
        }



        public void SendEmailAlert(int countOfClaimsWithMultipleApprovals)
        {

            ISet<string> toAddresses = ParamReader.GetStateParamValues(null, null, "EXCEPTION", "TO_ADDR");
            IEmail email = new Email();

            StringBuilder subject = new ("Alert - Multiple Approvals for same Claim");
            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject);
            }


            if (!String.IsNullOrEmpty(tpaId))
            {
                subject = subject.Append(" for TPA ").Append(tpaId);
            }



            StringBuilder body = new StringBuilder("Please note that ").Append(countOfClaimsWithMultipleApprovals).Append(" Claim(s) that were approved today have multiple Approvals.");
           
       
            email.subject(subject.ToString());
            email.bodyHtml = true;
            email.body(body.ToString());
            email.recipients(toAddresses);
          
            email.send();

        }

        public override void InitFromConfig()
        {
            subjectPrefix = Helper.GetEmailSubjectPrefix();
        }


    }
}
