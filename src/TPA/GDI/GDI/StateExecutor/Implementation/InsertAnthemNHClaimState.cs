using System;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;


namespace CXC.GDI.StateExecutor.Implementation
{

    class InsertAnthemNHClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAnthemNHClaimState));

        public static readonly string XLSPREADSHEET_CLAIMS_NAME = "CLAIMS";



        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetEIN(drClaim);
            SetServiceType(drClaim);

            SeparateOutClaimNumberInfo(drClaim);

            SetProviderDetails(drClaim);

            //SetFileDate(drClaim);

            SetReimbursementType(drClaim); 
        }



        protected virtual void SetEIN(DataRow drClaim)
        {

        }

        private void SetServiceType(DataRow drClaim)
        {
            string claimType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            if (!String.IsNullOrEmpty(claimType) && claimType.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_ANTHEM_NH_PHARMA))
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        }


        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            inputClaimNumber.Trim();

            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, inputClaimNumber.Length - 2);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(inputClaimNumber.Length - 2, 2);
        }


        private void SetProviderDetails(DataRow drClaim)
        {
            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            string providerName = null;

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



            string billingProviderAddress = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1);
            if (String.IsNullOrEmpty(billingProviderAddress))
            {
                string renderingProviderAddress = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_1);
                if (!String.IsNullOrEmpty(renderingProviderAddress))
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_1];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY] = drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_2];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_3];
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_4];
                }
            }

        }


        //private void SetFileDate(DataRow drClaim)
        //{
        //    string sourceFileName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);
        //    string fileDateStr = GetFileDateFromFileName(sourceFileName, serviceType, '_').Trim();
        //    try
        //    {
        //        DateTime fileDate = DateTime.Parse(fileDateStr);
        //        drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_DATE] = fileDate;
        //    }
        //    catch { } //do nothing if it is REPROCESS
        //}



        //private static string GetFileDateFromFileName(string sourceFileName, string serviceType, char delimiter = ' ')
        //{
        //    string fileDateStr = null;

        //    string fileName = System.IO.Path.GetFileNameWithoutExtension(sourceFileName);

        //    if (fileName.ToUpper().Contains(GDI_Constants.PATTERN_REPROCESS))
        //    {
        //        fileDateStr = GDI_Constants.PATTERN_REPROCESS;
        //    }
        //    else
        //    {
        //        string dateStr = sourceFileName.Substring(fileName.Length - 8, 8);
        //        DateTime fileDate  = DateTime.ParseExact(dateStr, "yyyyMMdd", null);
        //        fileDateStr = String.Format(String.Format("{0:yyyy-MM-dd}", fileDate));
        //    }

        //    return fileDateStr;
        //}


        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);


            if (adjustmentType.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENTTYPE_REVERSAL))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (adjustmentType.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENTTYPE_ADJUSTMENT))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;

            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;


        }


        
    }
}
