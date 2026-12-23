using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Utility;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CXC.GDI.StateExecutor.Implementation
{
    //class GenerateLH1TuftsLRGHClaimState : CXC.GDI.StateExecutor.Implementation.GenerateLH1ClaimState
    //{
    //    protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateLH1TuftsLRGHClaimState));

    //    private const string DBCOLUMN_PAYEENAME = "Payee Name";
    //    private const string DBCOLUMN_PAYEEID = "Payee ID";
    //    private const string DBCOLUMN_PAYEETIN = "Payee TIN";
    //    private const string DBCOLUMN_ACCOUNTNUMBER = "Account Number";

    //    protected override SqlWithParameters GetSelectSql()
    //    {
    //        SqlWithParameters sqlWithParameters = GDI_SQLSource.GenSelectSqlForTuftsLRGHLH1Claims(this.LifeCycle.TPAId, this.carrierId, this.serviceType, this.ein, this.program);
    //        return sqlWithParameters;
    //    }

    //    protected override void AddAdditionalColumns(DataTable dtClaim)
    //    {
    //        base.AddAdditionalColumns(dtClaim);
           
    //        DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PAYEENAME, DataModelHandler.DataColumnType.STRINGTYPE);
    //        DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PAYEEID, DataModelHandler.DataColumnType.STRINGTYPE);
    //        DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PAYEETIN, DataModelHandler.DataColumnType.STRINGTYPE);
    //        DataModelHandler.AddColumn(dtClaim, DBCOLUMN_ACCOUNTNUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            
    //    }

    //    protected override void MassageDataRow(DataRow drClaim)
    //    {
           
    //        string payee = GetPayee(drClaim);
    //        string program = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROGRAM);
    //        if (IsForADiscountedProviderPayee(payee, program)) //only if Tufts LRGH Discounted Provider
    //        {
    //            drClaim[DBCOLUMN_PAYEENAME] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME];
    //            drClaim[DBCOLUMN_PAYEEID] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_NUMBER];
    //            drClaim[DBCOLUMN_PAYEETIN] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID];
    //            drClaim[DBCOLUMN_ACCOUNTNUMBER] = drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_2];
    //        }

    //        base.MassageDataRow(drClaim);

    //    }

    //    protected override void ModifyOptionParamsForOutput(DataTable dtClaim, IDictionary<string, string> options)
    //    {
    //        base.ModifyOptionParamsForOutput(dtClaim, options);
            
    //        if (dtClaim != null && dtClaim.Rows.Count > 0)
    //        {
    //            options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_8] = DBCOLUMN_PAYEENAME;
    //            options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_9] = DBCOLUMN_PAYEEID;
    //            options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_10] = DBCOLUMN_PAYEETIN;
    //            options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_11] = DBCOLUMN_ACCOUNTNUMBER;
    //        }
            
    //    }
    //}
}
