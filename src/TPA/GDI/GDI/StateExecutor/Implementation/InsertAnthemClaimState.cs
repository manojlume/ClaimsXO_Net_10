using System;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXC.GDI.StateExecutor.Implementation
{
   
    class InsertAnthemClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAnthemClaimState));

        public static readonly string XLSPREADSHEET_CLAIMS_NAME = "CLAIMS";


        protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {

            DataTable dtClaimFeed = Helper.ConvertXlSpreadsheetToDataTable(tpaId, carrierId, sourceFile, XLSPREADSHEET_CLAIMS_NAME, layoutFile);

            dh.GetTableColumns(dtClaimFeed, mapType);

            DataTable dtClaim = DataModelHandler.MakeClaimsTable();
            dh.FillDataTable(dtClaimFeed, dtClaim, dateFormatInSourceFile);

            return dtClaim;

        }


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {

            SetServiceType(drClaim);

            SeparateOutClaimNumberInfo(drClaim);

            SetReimbursementType(drClaim);

            SetProviderDetails(drClaim);

            SetFileDate(drClaim);
        }


        

        private void SetServiceType(DataRow drClaim)
        {
            string claimType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            if (claimType.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_ANTHEM_ME_PHARMA))
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        }


        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER).Trim();
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0, 8);
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = claimNumber.Substring(8, 4);
                drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = claimNumber.Substring(12, 2);
            }
            else
            {
                if (claimNumber.Substring(claimNumber.Length - 1).Equals("*"))
                {
                    claimNumber=claimNumber.Substring(0, claimNumber.Length -1);
                }
                drClaim[CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER] = claimNumber;
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0,9);
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = claimNumber.Substring(9, 4);
            }

        }


        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                if (adjustmentType.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_ANTHEM_ME_MEDICAL_REIMBURSEMENTTYPE_REVERSAL))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
                else if (adjustmentType.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_ANTHEM_ME_MEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT))
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;

                }
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
            }
            
        }


        private void SetProviderDetails(DataRow drClaim)
        {
            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            string providerName= null;
          
            if (!String.IsNullOrEmpty(providerLastName))
            {
                providerLastName = providerLastName.Trim();
            }

            if (!String.IsNullOrEmpty(providerFirstName))
            {
                providerFirstName = providerFirstName.Trim();

                if (providerFirstName.Trim().Equals("*"))
                {
                    providerFirstName = null;
                    providerName = providerLastName;
                    providerLastName = null;
                }
            }
   
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = providerFirstName;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerLastName;
        }


        private void SetFileDate(DataRow drClaim)
        {
            string sourceFileName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);
            string fileDateStr = Anthem_Helper.GetFileDateFromFileName(sourceFileName, serviceType, '_').Trim();
            try
            {
                DateTime fileDate = DateTime.Parse(fileDateStr);
                drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_DATE] = fileDate;
            }
            catch { } //do nothing if it is REPROCESS
        }
    }
}
