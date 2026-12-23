using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    class GenerateManualClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualClaimState));

        protected override SqlWithParameters GetSelectSql()
        {
            return PayFlex_SQLSource.GenSelectSqlForManualClaims(this.LifeCycle.TPAId);
        }
        protected override void AddAdditionalColumns(DataTable dtClaim)
        {

            DataModelHandler.AddColumn(dtClaim, PayFlex_Constants.COLUMN_SERVICE_FROM_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PayFlex_Constants.COLUMN_CROSSOVER_DATE_STR, DataModelHandler.DataColumnType.STRINGTYPE);

        }

        protected override void MassageDataRow(DataRow drClaim)
        {

            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType.Trim();

            DateTime serviceFromDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
            string serviceFromDateStr = serviceFromDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drClaim[PayFlex_Constants.COLUMN_SERVICE_FROM_STR] = serviceFromDateStr;

            DateTime crossoverDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE]);
            string crossoverDateStr = crossoverDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drClaim[PayFlex_Constants.COLUMN_CROSSOVER_DATE_STR] = crossoverDateStr;          


        }

        protected override void PerformPostGenUpdate(IDataHandler dh, IList<int> processedClaims)
        {
            int updateCountForToBeProcessedClaims = dh.UpdateData(PayFlex_SQLSource.GenUpdateLastUpdatedDateSqlForConsolidatedClaim(tpaId, processedClaims));
            log.Info("Updated LastUpdatedDate in ConsolidatedClaim table for " + updateCountForToBeProcessedClaims + " claim rows");           
        }
    }
}
