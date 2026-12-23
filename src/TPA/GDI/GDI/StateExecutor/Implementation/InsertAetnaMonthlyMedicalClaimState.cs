using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.GDI.StateExecutor.Implementation
{

    class InsertAetnaMonthlyMedicalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAetnaMonthlyMedicalClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            RemoveLeadingZeroes(drClaim);

            //SeparateOutClaimNumberInfo(drClaim);
            SetReimbursementType(drClaim);
            SetFileDate(drClaim);
        }


        //private void SeparateOutClaimNumberInfo(DataRow drClaim)
        //{
        //    string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
        //    inputClaimNumber = inputClaimNumber.Trim();

        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 9);
        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(9, 2);
        //}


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
            string adjustmentCode = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
            string reversalCode = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_1]);

            StringBuilder combinedCode = new StringBuilder(adjustmentCode.Trim());
            if (!String.IsNullOrEmpty(reversalCode))
            {
                combinedCode.Append(reversalCode.Trim());
            }

            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            if (combinedCode.ToString().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
            else if (combinedCode.ToString().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REIMBURSEMENTTYPE_REVERSAL))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (!combinedCode.ToString().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REIMBURSEMENTTYPE_NEW) &&
                !combinedCode.ToString().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REIMBURSEMENTTYPE_NEW_WIH_REVERSAL))
            {
                string sourceClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER]);
                StringBuilder processedMsg = new StringBuilder("For claim number").Append(sourceClaimNumber).Append(" encountered unexpected AdjusmentCode and ReversalCode combination: ").Append(combinedCode.ToString());
                processedMsg.Append(" . Treating it as New claim for now. ");
                log.Warn(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
            }

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }



        public static string GetFileDateFromFileName(string sourceFileName)
        {
            //Carrier Feed Name example: UMED_CLMDATA__20100801_20100831.txt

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