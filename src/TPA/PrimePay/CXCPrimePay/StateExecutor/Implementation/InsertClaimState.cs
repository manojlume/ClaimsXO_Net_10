using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;
using CXCPrimePay.Utility;


namespace CXC.PrimePay.StateExecutor.Implementation
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "Disposed in Finalizer")]
    public class InsertClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertClaimState));
        protected DataTable dtProvider = null;

        ~InsertClaimState()
        {
            if (dtProvider != null) dtProvider.Dispose();

        }  


        protected override void IntilializeDependencies(string claimFileNameWithPath, DataTable dtClaims, IDataHandler dh)
        {
            dtProvider = new DataTable();
            DataModelHandler.AddColumn(dtProvider, PrimePay_Constants.DBCOLUMN_PROVIDER_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtProvider, PrimePay_Constants.DBCOLUMN_PAYEE_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtProvider, PrimePay_Constants.DBCOLUMN_PROVIDER_FIRST_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtProvider, PrimePay_Constants.DBCOLUMN_PROVIDER_LAST_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtProvider, CoreConstants.DBCOLUMN_ADDRESS_1, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtProvider, CoreConstants.DBCOLUMN_ADDRESS_2, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtProvider, CoreConstants.DBCOLUMN_CITY, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtProvider, CoreConstants.DBCOLUMN_STATE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtProvider, CoreConstants.DBCOLUMN_ZIP, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtProvider, PrimePay_Constants.DBCOLUMN_PHONE, DataModelHandler.DataColumnType.STRINGTYPE);
                       
        }
        

        #region Populate ProviderMaster
        protected void CollectProviderInfo(DataRow drClaim)
        {
            DataRow drProvider = dtProvider.NewRow();
            drProvider[PrimePay_Constants.DBCOLUMN_PROVIDER_ID] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID];
            drProvider[PrimePay_Constants.DBCOLUMN_PAYEE_NAME] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME];
            drProvider[CoreConstants.DBCOLUMN_ADDRESS_1] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1];
            drProvider[CoreConstants.DBCOLUMN_ADDRESS_2] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2];
            drProvider[CoreConstants.DBCOLUMN_CITY] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY];
            drProvider[CoreConstants.DBCOLUMN_STATE] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE];
            drProvider[CoreConstants.DBCOLUMN_ZIP] = drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP];
            dtProvider.Rows.Add(drProvider);
 
        }
        
        protected override void MassageClaimsBeforeInsert(IDataHandler dh, DataTable dtClaim)
        {
            PopulateProviderMaster(dh, dtProvider);
        }

        protected void PopulateProviderMaster(IDataHandler dh, DataTable dtProvider)
        {
            long numberOfProviderRowsAdded = 0;
            DataTable dtProviderMaster = PrimePay_Helper.ConstructNewProviderMasterRecords(dh, tpaId, dtProvider);

            if (dtProviderMaster.Rows.Count > 0)
                numberOfProviderRowsAdded = dh.InsertBulkData(dtProviderMaster);

            StringBuilder processedMsg = new StringBuilder("No. Of Provider Rows Inserted: ").Append(numberOfProviderRowsAdded);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
                          
        }
        #endregion Populate ProviderMaster


    }
}
