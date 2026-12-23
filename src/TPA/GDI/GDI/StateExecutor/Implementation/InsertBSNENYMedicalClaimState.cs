using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System;
using System.Data;

namespace CXC.GDI.StateExecutor.Implementation
{
    public class InsertBSNENYMedicalClaimState : CXC.GDI.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertBSNENYMedicalClaimState));

        private static readonly string DBCOLUMN_PRIMARY_PROVIDER_NAME = "ProviderPrimaryName";
        private static readonly string DBCOLUMN_PRIMARY_PROVIDER_ADDRESS_1 = "ProviderPrimaryAddressLine1";
        private static readonly string DBCOLUMN_PRIMARY_PROVIDER_ADDRESS_2 = "ProviderPrimaryAddressLine2";
        private static readonly string DBCOLUMN_PRIMARY_PROVIDER_CITY = "ProviderPrimaryAddressCityName";
        private static readonly string DBCOLUMN_PRIMARY_PROVIDER_STATE = "ProviderPrimaryAddressStateCode";
        private static readonly string DBCOLUMN_PRIMARY_PROVIDER_ZIP = "ProviderPrimaryAddressPostalCode";


        protected override void AddAdditionalColumnsBeforeFill(DataTable dtClaim)
        {
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PRIMARY_PROVIDER_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PRIMARY_PROVIDER_ADDRESS_1, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PRIMARY_PROVIDER_ADDRESS_2, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PRIMARY_PROVIDER_CITY, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PRIMARY_PROVIDER_STATE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PRIMARY_PROVIDER_ZIP, DataModelHandler.DataColumnType.STRINGTYPE);
        }


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //To use primary provider info if billing provider info is not available
            SetProviderInfo(drClaim);
        }


        private void SetProviderInfo(DataRow drClaim)
        {
            string mctnProviderName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);
            string mctnProviderAddress1 = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1);

            string primaryProviderName = Helper.GetStringValue(drClaim, DBCOLUMN_PRIMARY_PROVIDER_NAME);
            string primaryProviderAddress1 = Helper.GetStringValue(drClaim, DBCOLUMN_PRIMARY_PROVIDER_ADDRESS_1);

            if ( (String.IsNullOrEmpty(mctnProviderName) || String.IsNullOrEmpty(mctnProviderAddress1)) && (!String.IsNullOrEmpty(primaryProviderName) && !String.IsNullOrEmpty(primaryProviderAddress1)) )
            {
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = drClaim[DBCOLUMN_PRIMARY_PROVIDER_NAME];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = drClaim[DBCOLUMN_PRIMARY_PROVIDER_ADDRESS_1];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] = drClaim[DBCOLUMN_PRIMARY_PROVIDER_ADDRESS_2];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY] = drClaim[DBCOLUMN_PRIMARY_PROVIDER_CITY];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = drClaim[DBCOLUMN_PRIMARY_PROVIDER_STATE];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = drClaim[DBCOLUMN_PRIMARY_PROVIDER_ZIP];

            }

        }


        protected override void MassageClaimsBeforeInsert(IDataHandler dh, DataTable dtClaim)
        {
            dtClaim.Columns.Remove(DBCOLUMN_PRIMARY_PROVIDER_NAME);
            dtClaim.Columns.Remove(DBCOLUMN_PRIMARY_PROVIDER_ADDRESS_1);
            dtClaim.Columns.Remove(DBCOLUMN_PRIMARY_PROVIDER_ADDRESS_2);
            dtClaim.Columns.Remove(DBCOLUMN_PRIMARY_PROVIDER_CITY);
            dtClaim.Columns.Remove(DBCOLUMN_PRIMARY_PROVIDER_STATE);
            dtClaim.Columns.Remove(DBCOLUMN_PRIMARY_PROVIDER_ZIP);
        }

    }
}
