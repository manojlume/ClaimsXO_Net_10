
namespace CXC.TASC
{
    public static class TASC_Constants
    {
        public static readonly string filePathBackslash = "\\";

        #region Date & Date Time format
        //public static readonly string dateTimeFormatForTASCClaim = "yyyyMMdd-HH_mm_ss";
        #endregion Date & Date Time format

      

        #region Claim default values
        //public static readonly string CLAIM_EIN_DAYSPRING = "360950820";
        public static readonly string CLAIM_TPAID_TASC = "TASC";
        #endregion Claim default values
        

       
        #region Claim Indicators

        public static readonly string CLAIM_INDICATOR_FOR_BCBSMA_REIMBURSEMENTTYPE_NEW = "1";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSMA_REIMBURSEMENTTYPE_REVERSAL = "3";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSMA_REIMBURSEMENTTYPE_ADJUSTMENT = "4";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSMA_SERVICETYPE_PHARMA = "9";

        public static readonly string CLAIM_INDICATOR_FOR_BCBSMA_PAYTHEPROVIDER_YES = "N";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSMA_PAYTHEPROVIDER_NO = "S";


        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_REIMBURSEMENTTYPE_NEW = "00";
        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_REIMBURSEMENTTYPE_REVERSAL = "01";
        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT = "02";

        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_GROUP_PRACTICE_CODE = "M";

        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_ISE = "ISE"; //Amisys System
        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_OHI = "OHI"; //OHI System


        public static readonly string CLAIM_INDICATOR_FOR_PPMEDICAL_PAYTHEPROVIDER_YES = "0";
        public static readonly string CLAIM_INDICATOR_FOR_PPMEDICAL_PAYTHEPROVIDER_NO = "1";


        public static readonly string CLAIM_INDICATOR_FOR_COVENTRY_REIMBURSEMENTTYPE_NEW = "O";
        public static readonly string CLAIM_INDICATOR_FOR_COVENTRY_REIMBURSEMENTTYPE_REVERSAL = "B";
        public static readonly string CLAIM_INDICATOR_FOR_COVENTRY_REIMBURSEMENTTYPE_REPLACEMENT = "R";
        
        public static readonly string CLAIM_INDICATOR_FOR_COVENTRY_PAYTHEPROVIDER_YES = "P";
        public static readonly string CLAIM_INDICATOR_FOR_COVENTRY_PAYTHEPROVIDER_NO = "M";

        public static readonly string CLAIM_INDICATOR_FOR_COVENTRY_SERVICETYPE_PHARMA = "PRESCRIPTION";

        public static readonly string CLAIM_INDICATOR_FOR_COVENTRY_COVERED_YES = "Y";
        public static readonly string CLAIM_INDICATOR_FOR_COVENTRY_COVERED_NO = "N";


        public static readonly string CLAIM_INDICATOR_FOR_UHCRV_REIMBURSEMENTTYPE_NEW = "O";
        public static readonly string CLAIM_INDICATOR_FOR_UHCRV_REIMBURSEMENTTYPE_REVERSAL = "B";
        public static readonly string CLAIM_INDICATOR_FOR_UHCRV_REIMBURSEMENTTYPE_ADJUSTMENT = "A";
        

        public static readonly string CLAIM_INDICATOR_FOR_HEALTHPLUS_SUMMARY_ROW = "001";
        

        public static readonly string CLAIM_INDICATOR_FOR_IHS_SERVICETYPE_PHARMA = "1";
        public static readonly string CLAIM_INDICATOR_FOR_IHS_SERVICETYPE_DEPENDENT_CARE = "2";


        public static readonly string CLAIM_INDICATOR_FOR_BCBSIL_REIMBURSEMENTTYPE_NEW = "1";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSIL_REIMBURSEMENTTYPE_REVERSAL = "2";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSIL_REIMBURSEMENTTYPE_ADJUSTMENT = "3";

        public static readonly string CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_DEDUCTIBLE = "01";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_COPAY = "02";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_COPAY_DENTAL = "08";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_OTHER = "12";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_HSA = "20";
        

        public static readonly string CLAIM_INDICATOR_FOR_ABCBS_LOB_BA = "U";


        public static readonly string CLAIM_INDICATOR_MMOH_REIMBURSEMENT_TYPE_NEW = "1";
        public static readonly string CLAIM_INDICATOR_MMOH_REIMBURSEMENT_TYPE_REVERSAL = "3";
        public static readonly string CLAIM_INDICATOR_MMOH_REIMBURSEMENT_TYPE_ADJUSTMENT = "2";

        public static readonly string CLAIM_INDICATOR_MMOH_AMOUNT_TYPE_DEDUCTIBLE = "M";


        public static readonly string CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_MEDICAL_DEDUCTIBLE="MEDICALDEDUCTIBLE";
        public static readonly string CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_MEDICAL_COPAY="MEDICALCOPAY";
        public static readonly string CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_MEDCICAL_COINSURANCE="MEDICALCOINSURANCE";
        public static readonly string CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_PHARMA_DEDUCTIBLE="PHARMACYDEDUCTIBLE";
        public static readonly string CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_PHARMA_COPAY="PHARMACYCOPAY";

        public static readonly string CLAIM_INDICATOR_UNITY_REIMBURSEMENT_TYPE_NEW = "1";
        public static readonly string CLAIM_INDICATOR_UNITY_REIMBURSEMENT_TYPE_REVERSAL = "2";

        public static readonly string CLAIM_INDICATOR_GHC_SERVICE_TYPE_PHARMA = "_RX_";


        public static readonly string CLAIM_INDICATOR_COXHEALTH_REIMBURSEMENTTYPE_REVERSAL = "R";
        public static readonly string CLAIM_INDICATOR_COXHEALTH_REIMBURSEMENTTYPE_ADJUSTMENT = "A";

        public static readonly string CLAIM_INDICATOR_HUMANA_MEDICAL_REIMBURSEMENTTYPE_REVERSAL = "1";
        public static readonly string CLAIM_INDICATOR_HUMANA_MEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT = "2";

        public static readonly string CLAIM_INDICATOR_WELLMRK_PAYTHEPROVIDER = "Prov";

        public static readonly string CLAIM_INDICATOR_HUMANA_PHARMA_REIMBURSEMENTTYPE_REVERSAL = "4";

        public static readonly string CLAIM_INDICATOR_BCSTN_ADJUSTMENT_TYPE_REVERSAL = "3";


        #endregion Claim Indicators



        #region Claim Notes
        public static readonly string CLAIM_NOTES_FOR_SAAID = "Please go look up SAAID";
        public static readonly string CLAIM_NOTES_FOR_TOTAR = "Original claim was sent to Legacy System";
        public static readonly string CLAIM_NOTES_FOR_NOTSENTTOTWI = "Original claim was sent to Legacy System";
        #endregion Claim Notes



        #region Claim Processed Status values
        public static readonly string CLAIM_PROCESSED_SAAID = "SAAID";
        public static readonly string CLAIM_PROCESSED_ACH = "ACH";
        public static readonly string CLAIM_PROCESSED_SENTTOTAR = "TOTAR";
        public static readonly string CLAIM_PROCESSED_NOTSENTTOTWI = "NOTSENT";
        //public static readonly string CLAIM_PROCESSED_BPS = "BPS";
        //public static readonly string CLAIM_PROCESSED_DCS = "DCS";
        //public static readonly string CLAIM_PROCESSED_LEGACY = "Legacy";

        public static readonly string CLAIM_PROCESSED_ZERO_AMOUNT = "ZEROAMT";
        //public static readonly string CLAIM_PROCESSED_DENIED_HSA = "DENHSA";
        public static readonly string CLAIM_PROCESSED_DENIED_IRC = "DENIRC";
        //public static readonly string CLAIM_PROCESSED_DUPLICATE_PROCEDURE = "DUPPROC";
        //public static readonly string CLAIM_PROCESSED_UNCLEAR_REVERSAL_CODE = "REVCODE";
        //public static readonly string CLAIM_PROCESSED_UNCLEAR_ADJUSTMENT_CODE = "ADJCODE";
        #endregion Claim Processed Status values


        #region Config Nodes

        public static readonly string CONFIG_PARAM_TARGET_FILE_NAME_FOR_ADJ_AND_DENIED_CLAIMS = "TARGET_FILE_NAME_FOR_ADJ_AND_DENIED";

        public static readonly string CONFIG_PARAM_HEADER = "HEADER";
        public static readonly string CONFIG_PARAM_DESTINATION = "DESTINATION";
        public static readonly string CONFIG_PARAM_SOURCE = "SOURCE";
        #endregion Config Nodes


        #region In-memory columns
        public static readonly string COLUMN_SERVICE_TYPE = "ServiceType";
        public static readonly string COLUMN_TPA_PARTICIPANT_ID = "TPAParticipantId";
        public static readonly string COLUMN_CXC_NOTES = "CXC_Notes";
        public static readonly string COLUMN_CXC_ID = "CXCId";
        public static readonly string COLUMN_PAY_THE_PROVIDER = "PayTheProvider";
        public static readonly string COLUMN_PROCESSED = "Processed";
        public static readonly string COLUMN_REIMBURSEMENT_TYPE = "ReimbursementType";

        public static readonly string COLUMN_PROVIDER_ID = "ServiceProviderTaxID";
        public static readonly string COLUMN_PROVIDER = "ServiceProvider";
        public static readonly string COLUMN_PROVIDER_NAME = "ServiceProviderCompName";
        public static readonly string COLUMN_PROVIDER_FIRST_NAME = "ServiceProviderFirstName";
        public static readonly string COLUMN_PROVIDER_LAST_NAME = "ServiceProviderLastName";
        public static readonly string COLUMN_PROVIDER_ADDRESS_1 = "ServiceProviderAddress1";
        public static readonly string COLUMN_PROVIDER_ADDRESS_2 = "ServiceProviderAddress2";
        public static readonly string COLUMN_PROVIDER_CITY = "ServiceProviderCity";
        public static readonly string COLUMN_PROVIDER_STATE = "ServiceProviderState";
        public static readonly string COLUMN_PROVIDER_ZIP = "ServiceProviderZip";

        public static readonly string COLUMN_TARGET_SYSTEM = "TargetSystem";


        #endregion In-memory columns

        #region Error Messages
        public static readonly string MSG_MISSING_ADJUDICATION_SYSTEM = "Missing Adjudication System";
        public static readonly string MSG_INVALID_ADJUDICATION_SYSTEM = "Invalid Adjudication System";
        public static readonly string MSG_CARRIERS_NOT_SPECIFIED_IN_CONFIG = "Carriers param is not specified in Config";
        #endregion Error Messages
    }
}
