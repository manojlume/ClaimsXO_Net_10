using System;
using System.Data;
using System.Linq;
using CXCCore.Enterprise.Implementation;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.GDI.StateExecutor.Implementation
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "Disposed in Finalizer")]
    public class InsertLRGHMedicalClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertLRGHMedicalClaimState));
        protected DataTable dtProviderDetails = new DataTable();
        private IDataHandler dh = DataHandler.Instance;


        ~InsertLRGHMedicalClaimState()
        {
            if (dtProviderDetails != null) dtProviderDetails.Dispose();

        }


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {

            SetEmployeeName(drClaim);
            RemoveHyphen(drClaim);
            SetProviderDetails(dh, drClaim);
          
        }




        private void SetEmployeeName(DataRow drClaim)
        {
            string subscriberName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME);

            if (!string.IsNullOrEmpty(subscriberName))
            {
                string[] employeeNameParts = subscriberName.Split(',');
                if (employeeNameParts.Length > 1)
                {
                    drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME] = employeeNameParts[1].Trim();
                    drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME] = employeeNameParts[0].Trim();

                }
            }

        }

        private void SetProviderDetails(IDataHandler dh,DataRow drClaim)
        {
 
                DataRow drProviderRow ;
                drProviderRow = GetProviderRow(dh,drClaim);

                if (drProviderRow != null)
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = drProviderRow[CoreConstants.DBCOLUMN_FIRST_NAME];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = drProviderRow[CoreConstants.DBCOLUMN_LAST_NAME];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY] = drProviderRow[CoreConstants.DBCOLUMN_CITY];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = drProviderRow[CoreConstants.DBCOLUMN_ADDRESS_1];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] = drProviderRow[CoreConstants.DBCOLUMN_ADDRESS_2];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = drProviderRow[CoreConstants.DBCOLUMN_STATE];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = drProviderRow[CoreConstants.DBCOLUMN_ZIP];
 

                }
        }

        private DataRow GetProviderRow(IDataHandler dh,DataRow drClaim)
        {
            DataRow drProvider;
            string payeeTin = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID]);

            drProvider = dtProviderDetails.AsEnumerable().SingleOrDefault(provider => provider.Field<string>(CoreConstants.DBCOLUMN_TAX_ID) == payeeTin);

            if (drProvider != null)
            {
              return drProvider;
            }
            else
            {
                DataTable dtProvider = new DataTable();
                dtProvider = dh.GetDataTable(GDI_SQLSource.GetProviderData(payeeTin));
                if (dtProvider.Rows.Count > 0)
                {
                     drProvider = dtProvider.Rows[0];
                    
                    if (dtProviderDetails.Rows.Count == 0 )
                    {
                        dtProviderDetails = dtProvider.Clone();
                    }
 
                    dtProviderDetails.ImportRow(drProvider);
                            
                    return drProvider;
                }
                else
                {
                    throw new CXCInvalidProviderException(new CXCExceptionContext { Provider = payeeTin });
                }

            }
             
        }


        private void RemoveHyphen(DataRow drClaim)
        {  
            if(drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID].ToString().Contains("-"))
            {
              drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID] = Helper.RemoveHyphensAndSpaces(Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID]));                
            }
        }

    }
}
