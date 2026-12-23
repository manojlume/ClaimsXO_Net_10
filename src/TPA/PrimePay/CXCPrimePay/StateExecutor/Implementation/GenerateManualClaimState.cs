using System;
using CXC.PrimePay.Utility;
using log4net;
using System.Data;
using CXCCore.Enterprise.Implementation;
using CXCCore;
using CXCCore.Utility;
using CXCPrimePay.Utility;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    class GenerateManualClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualClaimState));



        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = PrimePay_SQLSource.GenSelectSqlForManualClaims(this.LifeCycle.TPAId);
            return sqlWithParameters;
        }

        protected override void AddAdditionalColumns(DataTable dtClaim)
        {
           
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_SERVICE_FROM_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_SERVICE_TO_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_CROSSOVER_DATE_STR, DataModelHandler.DataColumnType.STRINGTYPE);            
           
        }

        protected override void MassageDataRow(DataRow drClaim)
        {
            string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);

            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType.Trim();

            DateTime serviceFromDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
            string serviceFromDateStr = serviceFromDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drClaim[PrimePay_Constants.DBCOLUMN_SERVICE_FROM_STR] = serviceFromDateStr;

            DateTime serviceToDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_TO]);
            string serviceToDateStr = serviceToDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drClaim[PrimePay_Constants.DBCOLUMN_SERVICE_TO_STR] = serviceToDateStr;

            DateTime crossoverDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE]);
            string crossoverDateStr = crossoverDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drClaim[PrimePay_Constants.DBCOLUMN_CROSSOVER_DATE_STR] = crossoverDateStr;                              
                       
            PrimePay_Helper.SetProviderInfo(drClaim);

            
        }
    }
}
