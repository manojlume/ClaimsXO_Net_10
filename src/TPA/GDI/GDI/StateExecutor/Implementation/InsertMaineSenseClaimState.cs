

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

    class InsertMaineSenseClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertMaineSenseClaimState));

 
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetServiceType(drClaim);

            SeparateOutClaimNumberInfo(drClaim);
                      
            SetProviderDetails(drClaim);

            //SetFileDate(drClaim);
        }




        private void SetServiceType(DataRow drClaim)
        {
            string serviceTypeCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            if (!String.IsNullOrEmpty(serviceTypeCode) && serviceTypeCode.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_MAINESENSE_PHARMA))
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        }


        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);

            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                inputClaimNumber.Trim();

                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 11);
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(11,2);

                if (inputClaimNumber.Length > 13)
                {
                    string adjustmentType = inputClaimNumber.Substring(13, 2);
                    drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = adjustmentType;

                    string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

                    if (adjustmentType!=null && adjustmentType.Contains(GDI_Constants.CLAIM_INDICATOR_FOR_MAINESENSE_REIMBURSEMENTTYPE_REVERSAL))
                    {
                        reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                    }
                    else if (adjustmentType != null && adjustmentType.Contains(GDI_Constants.CLAIM_INDICATOR_FOR_MAINESENSE_REIMBURSEMENTTYPE_ADJUSTMENT))
                    {
                        reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                    }
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
                }
            }
        }


        private void SetProviderDetails(DataRow drClaim)
        {
            
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);

            if (String.IsNullOrEmpty(providerLastName))
            {
                string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = DBNull.Value;
            }


            string renderingProviderName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_FIRST_NAME);
            if (!String.IsNullOrEmpty(renderingProviderName))
            {
                string[] renderingProviderNameParts = renderingProviderName.Split(',');
                if (renderingProviderNameParts.Length == 2)
                {
                    drClaim[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_FIRST_NAME] = renderingProviderNameParts[1].Trim();
                    drClaim[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME] = renderingProviderNameParts[0].Trim();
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
        //        string[] fileNameParts = fileName.Split('_');
        //        string dateStr = fileNameParts[1];
        //        DateTime fileDate = DateTime.ParseExact(dateStr, CoreConstants.DATE_FORMAT_YEAR_FIRST, null);
        //        fileDateStr = String.Format("{0:yyyy-MM-dd}", fileDate);
        //    }

        //    return fileDateStr;
        //}
    }
}
