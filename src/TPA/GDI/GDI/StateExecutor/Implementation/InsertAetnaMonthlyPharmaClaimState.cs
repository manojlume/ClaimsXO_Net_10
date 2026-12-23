
using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.GDI.StateExecutor.Implementation
{

    class InsertAetnaMonthlyPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAetnaMonthlyPharmaClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            RemoveLeadingZeroes(drClaim);
            //SeparateOutClaimNumberInfo(drClaim);
            SetReimbursementType(drClaim);
            SetFileDate(drClaim);
        }


        ////private void SeparateOutClaimNumberInfo(DataRow drClaim)
        ////{
        ////    string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
        ////    inputClaimNumber = inputClaimNumber.Trim();

        ////    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 12);
         
        ////}





        private void RemoveLeadingZeroes(DataRow drClaim)
        {
            string payorId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID);
            payorId = payorId.Substring(2);
            drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = payorId;

            string patientSSN = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_SSN);
            patientSSN = patientSSN.Substring(2);
            drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN] = patientSSN;
        }



        private void SetReimbursementType(DataRow drClaim)
        {
            //TODO: Waiting for Gail to provide us the requirements
        }
    
    
    
       public static string GetFileDateFromFileName(string sourceFileName)
        {
            //Carrier Feed Name example: Aetna_Monthly_RX_20120731.txt

            string fileDateStr = null;
            string fileName = System.IO.Path.GetFileNameWithoutExtension(sourceFileName);

            if (fileName.ToUpper().Contains(GDI_Constants.PATTERN_REPROCESS))
            {
                fileDateStr = GDI_Constants.PATTERN_REPROCESS;
            }
            else
            {
                string[] fileNameParts = fileName.Split('_');
                string dateStr = fileNameParts[3];
                string currentYear= DateTime.Today.Year.ToString();

                DateTime fileDate = DateTime.ParseExact(dateStr, CoreConstants.DATE_FORMAT_YEAR_FIRST, null);
                fileDateStr = String.Format("{0:yyyy-MM-dd}", fileDate);
            }

            return fileDateStr;
        }


       private void SetFileDate(DataRow drClaim)
       {

           string sourceFileName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);
           string fileDateStr = GetFileDateFromFileName(sourceFileName).Trim();
           try
           {
               DateTime fileDate = DateTime.Parse(fileDateStr);
               drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_DATE] = fileDate;
           }
           catch { } //do nothing if it is REPROCESS

       }
    
    
    }
}