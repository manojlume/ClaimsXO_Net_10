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
   
    class InsertAetnaWeeklyClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAetnaWeeklyClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetServiceType(drClaim);
            SeparateOutClaimNumberInfo(drClaim);

            string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                SetReimbursementType(drClaim);
                SetOverBeyondAmountForReversalClaims(drClaim);
            }
            //else
            //{
            //    SetDeductibleAmountForClaims(drClaim);
            //}
            
            //SetFileDate(drClaim);
        }

        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);

            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 11);
        }


        private void SetServiceType(DataRow drClaim)
        {

            string claimCategory = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE]);

            string servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;

            if (claimCategory.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_AETNA_SERVCICETYPE_PHARMA))
            {
                servicetype = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = servicetype;
        }


        //private void SetDeductibleAmountForClaims(DataRow drClaim)
        //{
        //    drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY];
        //    drClaim[CoreConstants.DBCOLUMN_COPAY] = DBNull.Value;
        //    drClaim[CoreConstants.DBCOLUMN_COINS] = DBNull.Value;
        //    drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = DBNull.Value;
        //    drClaim[CoreConstants.DBCOLUMN_AMOUNT_ALLOWED] = DBNull.Value;
        //}

        
        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            string adjustmentType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
            if (!String.IsNullOrEmpty(adjustmentType) && adjustmentType.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_AETNA_REIMBURSEMENTTYPE_ADJUSTMENT))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
            else if (!String.IsNullOrEmpty(adjustmentType) && adjustmentType.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_AETNA_REIMBURSEMENTTYPE_REVERSAL))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }
        
        
        //public static string GetFileDateFromFileName(string sourceFileName)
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


        //private void SetFileDate(DataRow drClaim)
        //{
        //    string sourceFileName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);
        //    string fileDateStr = GetFileDateFromFileName(sourceFileName).Trim();
        //    try
        //    {
        //        DateTime fileDate = DateTime.Parse(fileDateStr);
        //        drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_DATE] = fileDate;
        //    }
        //    catch { } //do nothing if it is REPROCESS

        //}


        private void SetOverBeyondAmountForReversalClaims(DataRow drClaim)
        {
            //Note: Per Gail, for these claims, copay, deductible and coins will be 0 in claim feed.
            //To avoid these getting flagged as ZEROAMT, we give it some temporary value for OverAndBeyond, so that get flagged as MANAGG
            //Once they are flagged as MANAGG we will revert the amount back to its original value

            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);
            if (reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
            {
                double overAndBeyondAmount = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND);
                drClaim[CoreConstants.DBCOLUMN_OVER_AND_BEYOND] = overAndBeyondAmount + 100;
            }
            
        }

    }
}