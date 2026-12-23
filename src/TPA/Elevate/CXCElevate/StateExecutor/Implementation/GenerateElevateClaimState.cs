using CXC.Elevate.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CXC.Elevate.StateExecutor.Implementation
{
    class GenerateElevateClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected string recordType = string.Empty;
        protected string IdSource = string.Empty;
        protected string providerBillingCountry = string.Empty;

        public override void InitFromConfig()
        {
            base.InitFromConfig();
            recordType = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TPA_VALUES), Elevate_Constants.CONFIG_PARAM_RECORD_TYPE);
            IdSource = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TPA_VALUES), Elevate_Constants.CONFIG_PARAM_ID_SOURCE);
            providerBillingCountry = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TPA_VALUES), Elevate_Constants.CONFIG_PARAM_PROVIDER_BILLING_COUNTRY);
        }
        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = Elevate_SQLSource.GenSelectSqlForElevateClaimsImportFile(this.LifeCycle.TPAId);
            return sqlWithParameters;
        }
        protected override void AddAdditionalColumns(DataTable dtClaim)
        {
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_RECORD_TYPE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_SUMMITTER_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_TPA_PARTNER_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_SUBSCRIBER_EMPLOYER_EMPLOYEE_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_SUBSCRIBER_PARTNER_EMPLOYEE_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_ID_SOURCE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_SUBSCRIBER_SUFFIX, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_SUBSCRIBER_DATE_OF_BIRTH, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_PATIENT_SUFFIX, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_TOTAL_CLAIM_AMOUNT, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_PROVIDER_COUNTRY, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_PROVIDER_BILLING_COUNTRY, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_PROVIDER_BANK_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_PROVIDER_BANK_ROUTING_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_PROVIDER_BANK_ACCOUNT_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, Elevate_Constants.DBCOLUMN_PROVIDER_BANK_ACCOUNT_TYPE, DataModelHandler.DataColumnType.STRINGTYPE);
        }
        protected override void MassageDataRow(DataRow drClaim)
        {
            drClaim[Elevate_Constants.DBCOLUMN_RECORD_TYPE] = recordType;
            drClaim[Elevate_Constants.DBCOLUMN_SUMMITTER_ID] = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CARRIER_ID);
            drClaim[Elevate_Constants.DBCOLUMN_ID_SOURCE] = IdSource;
            drClaim[Elevate_Constants.DBCOLUMN_PROVIDER_BILLING_COUNTRY] = providerBillingCountry;
        }
        
    }
   
}

