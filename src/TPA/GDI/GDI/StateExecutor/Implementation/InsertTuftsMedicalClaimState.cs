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
    public class InsertTuftsMedicalClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertTuftsMedicalClaimState));
        protected DataTable dtProviderDetails = new DataTable();
        private IDataHandler dh = DataHandler.Instance;

        private const string EIN_LRGH = "17314000";
        private const int FROMYEAR_PAYTHEPROVIDER_FOR_LRGH_NONDISCOUNTEDPROVIDERS = 2018;

        private string[] providerTaxIdsWithProviderDiscount = null;

        ~InsertTuftsMedicalClaimState()
        {
            if (dtProviderDetails != null) dtProviderDetails.Dispose();

        } 

        public override void InitFromConfig()
        {
            base.InitFromConfig();

            string providerTaxIdsWithProviderDiscountStr = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, this.LifeCycle.State, GDI_Constants.CONFIG_PARAM_PROVIDER_TAX_IDS_WITH_PROVIDER_DISCOUNT, false);
            if (!String.IsNullOrEmpty(providerTaxIdsWithProviderDiscountStr))
            {
                providerTaxIdsWithProviderDiscount = providerTaxIdsWithProviderDiscountStr.Split(',');
            }

        }


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {

            SetReimbursementType(drClaim);

            string ein = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EIN);
            if (String.Compare(ein, EIN_LRGH) == 0) //only for LRGH EIN
            {
                SetProgram(drClaim);

                SetProviderDetails(dh, drClaim);
            }
        }




        private void SetReimbursementType(DataRow drClaim)
        {
            int claimSuffix = Helper.GetIntValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            if (claimSuffix > 0)
            {
                if (claimSuffix % 2 == 1)
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
                else
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
            }

            if (HasNegativeAmounts(drClaim))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

        }


        private void SetProgram(DataRow drClaim)
        {
            //Set Program to PROVNODISC for LRGH additional providers for Year-2016,2017
            string providerId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_ID);
            string serviceDate = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_FROM);
            if (providerTaxIdsWithProviderDiscount == null || !providerTaxIdsWithProviderDiscount.Contains(providerId)) //Additional LRGH Providers
            {
                drClaim[CoreConstants.DBCOLUMN_PROGRAM] = GDI_Constants.CLAIM_PROGRAM_PROVIDER_NO_DISCOUNT;
            }
        }


        private void SetProviderDetails(IDataHandler dh, DataRow drClaim)
        {
            string providerId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_ID);
            if (providerTaxIdsWithProviderDiscount == null || !providerTaxIdsWithProviderDiscount.Contains(providerId)) //Additional LRGH Providers
            {
                string serviceDate = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_FROM);
                if (Convert.ToDateTime(serviceDate).Year < FROMYEAR_PAYTHEPROVIDER_FOR_LRGH_NONDISCOUNTEDPROVIDERS)
                {
                    //reset provider address to make it pay the participant
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = null;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] = null;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY] = null;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = null;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = null;
                }

            }
            else // the 3 LRGH Parent Providers
            {
                DataRow drProviderRow;
                drProviderRow = GetProviderRow(dh, drClaim);

                if (drProviderRow != null)
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = drProviderRow[CoreConstants.DBCOLUMN_FIRST_NAME];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = drProviderRow[CoreConstants.DBCOLUMN_LAST_NAME];

                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = drProviderRow[CoreConstants.DBCOLUMN_ADDRESS_1];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] = drProviderRow[CoreConstants.DBCOLUMN_ADDRESS_2];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY] = drProviderRow[CoreConstants.DBCOLUMN_CITY];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = drProviderRow[CoreConstants.DBCOLUMN_STATE];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = drProviderRow[CoreConstants.DBCOLUMN_ZIP];
                }

                else
                {
                    StringBuilder providerNotFoundMsg = new StringBuilder(" Provider not found: ").Append(Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID]));
                    log.Error(providerNotFoundMsg.ToString());
                    throw new CXCMissingProviderException();
                }

            }

        }


        private DataRow GetProviderRow(IDataHandler dh, DataRow drClaim)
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

                    if (dtProviderDetails.Rows.Count == 0)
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


    }
}
