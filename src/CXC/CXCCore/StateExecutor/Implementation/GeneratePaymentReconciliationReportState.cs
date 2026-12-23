

using System;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXCCore.StateExecutor.Implementation
{
    public class GeneratePaymentReconciliationReportState : AbsGenerateReportState
    {
        DateTime paymentCollectedStartDate = DateTime.Today.AddDays(-7);
        DateTime paymentCollectedEndDate = DateTime.Today;

       
        protected override SqlWithParameters GetSelectSql()
        {
            return SQLSource.GenSelectSqlForPaymentReconciliation(this.LifeCycle.TPAId, paymentCollectedStartDate, paymentCollectedEndDate);
        }


        protected override void AddAdditionalColumns(DataTable dtReport)
        {
            DataModelHandler.AddColumn(dtReport, CoreConstants.DBCOLUMN_PROVIDER_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
        }


        protected override void MassageDataRow(DataRow drReport)
        {

            string providerFirstName = Helper.GetStringValue(drReport, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerLastName = Helper.GetStringValue(drReport, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            StringBuilder providerName = new StringBuilder("");
            if (!String.IsNullOrEmpty(providerFirstName))
            {
                providerName.Append(providerFirstName);
            }
            if (!String.IsNullOrEmpty(providerLastName))
            {
                providerName.Append(" ").Append(providerLastName);
            }
            drReport[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
        }


        protected override void UpdateDataBeforeExit(IDataHandler dh, string tpaId)
        {
            int updateCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForReconciledApprovals(tpaId, paymentCollectedStartDate, paymentCollectedEndDate));
            StringBuilder processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_RECONCILED).Append(" for ").Append(updateCount).Append(" Approvals.");
            Console.WriteLine(processedMsg);
            log.Info(processedMsg);


            updateCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForReconciledPayments(tpaId, paymentCollectedStartDate, paymentCollectedEndDate));
            processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_RECONCILED).Append(" for ").Append(updateCount).Append(" Payments.");
            Console.WriteLine(processedMsg);
            log.Info(processedMsg);
        }


        public override void InitFromConfig()
        {
            base.InitFromConfig();

            #region get Payment Collected Start Date
            string paymentCollectedStartDateStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_START_DATE, false);
            if (!String.IsNullOrEmpty(paymentCollectedStartDateStr))
            {
                paymentCollectedStartDate = Convert.ToDateTime(paymentCollectedStartDateStr);
            }
            #endregion  get Payment Collected Start Date



            #region get Payment Collected End Date
            string paymentCollectedEndDateStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_END_DATE, false);
            if (!String.IsNullOrEmpty(paymentCollectedEndDateStr))
            {
                paymentCollectedEndDate = Convert.ToDateTime(paymentCollectedEndDateStr);
            }
            #endregion  get Payment Collected End Date
        }

               
    }
}
