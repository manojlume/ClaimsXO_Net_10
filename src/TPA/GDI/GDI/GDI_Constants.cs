
namespace CXC.GDI
{
    public static class GDI_Constants
    {
        public static readonly string filePathBackslash = "\\";


        #region Claim Indicators in Source File

        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_REIMBURSEMENTTYPE_NEW = "00";
        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_REIMBURSEMENTTYPE_REVERSAL = "01";
        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT = "02";

        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_ISE = "ISE"; //Amisys System
        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_OHI = "OHI"; //OHI System

        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_PAY_THE_PROVIDER_NOT_APPLICABLE = "NOT APPLICABLE";



        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_ME_PHARMA = "RX";
        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_ME_MEDICAL_REIMBURSEMENTTYPE_NEW = "00";
        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_ME_MEDICAL_REIMBURSEMENTTYPE_REVERSAL = "01";
        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_ME_MEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT = "02";


        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENTTYPE_NEW = "O";
        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENTTYPE_REVERSAL = "R";
        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENTTYPE_ADJUSTMENT = "A";


        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_NH_PHARMA = "Y";

        public static readonly string CLAIM_INDICATOR_FOR_AETNA_SERVCICETYPE_DENTAL = "D";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_SERVCICETYPE_PHARMA = "3";



        public static readonly string CLAIM_INDICATOR_FOR_AETNA_REIMBURSEMENTTYPE_REVERSAL = "Y";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_REIMBURSEMENTTYPE_ADJUSTMENT = "A";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_PAYTHEPROVIDER = "P";


        public static readonly string CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_ADJUSTMENT_CODE_O = "O";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_ADJUSTMENT_CODE_A = "A";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REVERSAL_CODE_R = "R";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REVERSAL_CODE_N = "N";


        public static readonly string CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REIMBURSEMENTTYPE_NEW = "O";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REIMBURSEMENTTYPE_NEW_WIH_REVERSAL = "OR";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REIMBURSEMENTTYPE_REVERSAL = "AR";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_MONTHLY_MEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT = "ON";







        public static readonly string CLAIM_INDICATOR_FOR_MAINESENSE_PHARMA = "Y";
        public static readonly string CLAIM_INDICATOR_FOR_MAINESENSE_REIMBURSEMENTTYPE_REVERSAL = "R";
        public static readonly string CLAIM_INDICATOR_FOR_MAINESENSE_REIMBURSEMENTTYPE_ADJUSTMENT = "A";


        public static readonly string CLAIM_INDICATOR_FOR_HEALTHPLANS_PHARMA = "Y";


        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_PHARMA = "Y";

        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_NEW_CLAIM = "1";
        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_REVERSAL_CLAIM = "4";
        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_ADJUSTMENT_CLAIM = "R";


        public static readonly int CLAIM_INDICATOR_FOR_PATADV_NEW_CLAIM = 1;
        public static readonly string CLAIM_INDICATOR_FOR_PATADV_DEPENDENT_NUMBER_SELF = "0";
        public static readonly string CLAIM_INDICATOR_FOR_PATADV_MEDICAL = "MED";
        public static readonly string CLAIM_INDICATOR_FOR_PATADV_HOSPITAL = "HOS";
        public static readonly string CLAIM_INDICATOR_FOR_PATADV_DRUG = "DRU";


        public static readonly string CLAIM_INDICATOR_FOR_CONNECTICARE_PHARMA = "Y";
        public static readonly string CLAIM_INDICATOR_FOR_VALENCE_PHARMA = "Y";
        public static readonly string CLAIM_INDICATOR_FOR_VALENCE_REIMBURSEMENTTYPE_NEW = "00";

        public static readonly string CLAIM_INDICATOR_FOR_UHC_PHARMA = "Y";
        public static readonly string CLAIM_INDICATOR_FOR_UHC_NEW_CLAIM = "N";

        public static readonly string CLAIM_INDICATOR_FOR_FALLON_REIMBURSEMENTTYPE_ADJUSTMENT = "A"; 
        public static readonly string CLAIM_INDICATOR_FOR_FALLON_REIMBURSEMENTTYPE_REVERSAL = "R";

        public static readonly string CLAIM_FILE_INDICATOR_FOR_FALLON_OUT_OF_NETWORK = "_OON";

        public static readonly int CLAIM_INDICATOR_FOR_TUFTS_PHARMA_RECORD_STATUS_PAID = 1;
        public static readonly int CLAIM_INDICATOR_FOR_TUFTS_PHARMA_RECORD_STATUS_REVERSED = 3;

        public static readonly int CLAIM_INDICATOR_FOR_TUFTS_PHARMA_DOC_SEQ_NBR_NEW = 999;
        public static readonly int CLAIM_INDICATOR_FOR_TUFTS_PHARMA_DOC_SEQ_NBR_MIN = 901;
        public static readonly int CLAIM_INDICATOR_FOR_TUFTS_PHARMA_DOC_SEQ_NBR_MAX = 999;

        public static readonly string CLAIM_INDICATOR_FOR_ALLWAYS_MEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT = "A";
        public static readonly string CLAIM_INDICATOR_FOR_ALLWAYS_MEDICAL_REIMBURSEMENTTYPE_REVERSAL = "R";
        public static readonly string CLAIM_INDICATOR_FOR_ALLWAYS_PHARMA_REIMBURSEMENTTYPE_REVERSAL = "X";

        public static readonly string CLAIM_INDICATOR_FOR_CHO_NEW_CLAIM = "N";

        public static readonly string CLAIM_INDICATOR_FOR_HEALTH_PLAN_PHARMA_REIMBURSEMENTTYPE_REVERSAL = "X";


        
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_MEDICAL = "B";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_PHARMA_CLAIM = "C";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_PROVIDER_DETAILS = "A";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_MEMBER_DETAILS = "1";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_SPAN_DETAILS = "2";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_DEPENDENCY_CODE_EMPLOYEE = "01";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_IN_NETWORK_YES = "I";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_MEDICAL_FOR_ORIGINAL = "00"; //in 11th & 12th char in SERV# field -- 01,02 etc for Adjustment and non-first Reversal
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_MEDICAL_FOR_REVERSAL = "91"; //in claim status field -- 02 for New and Adjustment

        public static readonly string CLAIM_INDICATOR_FOR_HEALTH_NEW_ENGLAND_CLAIM_TYPE_MEDICAL = "M";
        public static readonly string CLAIM_INDICATOR_FOR_HEALTH_NEW_ENGLAND_CLAIM_TYPE_PHARMA = "P";
        public static readonly string CLAIM_INDICATOR_FOR_HEALTH_NEW_ENGLAND_REIMBURSEMENTTYPE_NEW = "N";
        public static readonly string CLAIM_INDICATOR_FOR_HEALTH_NEW_ENGLAND_REIMBURSEMENTTYPE_ADJUSTMENT = "Y";

        public static readonly string CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_REVERSAL= "RVRS";
        public static readonly string CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_ADJUSTMENT = "ADJ";

        public static readonly string CLAIM_INDICATOR_FOR_UHC_CDD_MEDICAL_CLAIM_ADJUSTMENT_TYPE = "A";

        public static readonly string CLAIM_INDICATOR_FOR_UHC_PHARMA_PROCESSOR_PAYMENT_CLARIFICATION_CODE_REVERSAL = "X";

        public static readonly string CLAIM_INDICATOR_FOR_UHC_CDD_PHARMA_CLAIM_STATUS_REJECTED_CLAIM = "R";
        public static readonly string CLAIM_INDICATOR_FOR_UHC_CDD_PHARMA_CLAIM_STATUS_REVERSAL_CLAIM = "X";

        public static readonly string CLAIM_INDICATOR_FOR_UB_IN_NETWORK_NO = "O";

        public static readonly string CLAIM_INDICATOR_FOR_MVP_MEDICAL_CLAIM_REIMBURSEMENT_TYPE_NEW = "00";
        public static readonly string CLAIM_INDICATOR_FOR_MVP_MEDICAL_CLAIM_REIMBURSEMENT_TYPE_REVERSAL = "V";

        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_MEDICAL = "100";
        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_PHARMACY = "400";
        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_VISION = "700";
        #endregion Claim Indicators in Source File


        #region In-memory columns
        public static readonly string DBCOLUMN_SERVICE_CATEGORY_CODE = "ServiceCategoryCode";
        public static readonly string DBCOLUMN_EXTERNAL_CLAIM_NUMBER_WITH_SERVICE_CATEGORY_CODE = "ExternalClaimNumberwithServiceCategoryCode";
        public static readonly string DBCOLUMN_CLAIM_DISPOSITION = "ClaimDisposition";
        public static readonly string DBCOLUMN_MERCHANT_PROVIDER_NAME = "MerchantProviderName";
        public static readonly string DBCOLUMN_PATIENT_NAME = "PatientName";
        public static readonly string DBCOLUMN_TPA_ID = "TPAId";
        public static readonly string DBCOLUMN_CLAIMS_CROSSOVER_AUTOPAY = "ClaimsCrossoverAutoPay";

        #endregion In-memory columns

        #region other indicators

        public static readonly string FILTER_INDICATOR_FOR_SERVCICETYPE_MEDICAL = "1";
        public static readonly string FILTER_INDICATOR_FOR_SERVCICETYPE_PHARMA = "2";
        public static readonly string FILTER_INDICATOR_FOR_SERVCICETYPE_BOTH = "3";

        public static readonly string FILTER_INDICATOR_FOR_COVERAGETYPE_EMPLOYEE_AND_ALL_DEPENDANTS = "1";
        public static readonly string FILTER_INDICATOR_FOR_COVERAGETYPE_EMPLOYEE_ONLY = "2";
        public static readonly string FILTER_INDICATOR_FOR_COVERAGETYPE_LISTED_DEPENDANT_ONLY = "3";


        #endregion


        #region Placeholders
        public static readonly string PLACEHOLDER_FILE_DATE = "FILEDATE";
        #endregion Placeholders


        #region Control Files
        public static readonly string CONTROL_FILE_NAME_PATTERN_HPHC = "HarvardPilgrimMacros*.csv";
        #endregion Control Files


        #region Claim column values
        public static readonly string CLAIM_TYPE_DEDUCTIBLE = "D";
        public static readonly string CLAIM_TYPE_COINSURANCE = "C";
        public static readonly string CLAIM_TYPE_COPAY = "P";

        public static readonly string CLAIM_PROGRAM_OUT_OF_NETWORK = "OON";
        public static readonly string CLAIM_PROGRAM_PROVIDER_DISCOUNT = "PROVDISC";
        public static readonly string CLAIM_PROGRAM_PROVIDER_NO_DISCOUNT = "PROVNODISC";

        public static readonly string CLAIM_IN_NETWORK_YES = "1";
        public static readonly string CLAIM_IN_NETWORK_NO = "0";
        public static readonly string CLAIM_IN_NETWORK_Y= "Y";//revist names
        public static readonly string CLAIM_IN_NETWORK_N = "N";

        #endregion Claim column values


        #region Claim default values
        public static readonly string CLAIM_TPAID_GDI = "GDI";
        #endregion Claim default values


        #region Column Names In DB

        //in-memory columns
        public static readonly string DBCOLUMN_CLAIM_ADJUSTMENT_NUMBER = "AdjustmentNumber";
        public static readonly string DBCOLUMN_CLAIM_TYPE = "ClaimType";
        public static readonly string DBCOLUMN_FULL_CLAIM_NUMBER = "FullClaimNumber";
        public static readonly string DBCOLUMN_ORIGINATING_CLAIM_NUMBER = "OriginatingClaimNumber";
        public static readonly string DBCOLUMN_SERVICE_FROM_STR = "ServiceFromStr";
        public static readonly string DBCOLUMN_SERVICE_TO_STR = "ServiceToStr";
        public static readonly string DBCOLUMN_CROSSOVER_DATE_STR = "CrossoverDateStr";
        public static readonly string DBCOLUMN_REIMBURSEMENT_DATE_STR = "ReimbursementDateStr";
        public static readonly string DBCOLUMN_RELATIONSHIP_TO_SUBSCRIBER_DESC = "Relationship_to_Subscriber_Description";

        public static readonly string DBCOLUMN_CLAIM_AMOUNT = "Claim_Amount";
        public static readonly string DBCOLUMN_FILE_DATE = "File_Date";

        public static readonly string DBCOLUMN_EMPLOYER_NAME_IN_CONTROL = "EmployerNameInControl";
        public static readonly string DBCOLUMN_MEMBER_NUMBER = "MEMBER_NUMBER";
        public static readonly string DBCOLUMN_PROVIDER_ID = "PROVIDER_ID";
        public static readonly string DBCOLUMN_PHONE = "PHONE";
        public static readonly string DBCOLUMN_PAYEE_NAME = "PAYEE_NAME";
        public static readonly string DBCOLUMN_PROVIDER_FIRST_NAME = "PROVIDER_FIRSTNAME";
        public static readonly string DBCOLUMN_PROVIDER_NUM = "PROVIDER_NUM";   
        public static readonly string DBCOLUMN_PROVIDER_LAST_NAME = "PROVIDER_LASTNAME";
        public static readonly string DBCOLUMN_PROVIDER_STATUS = "PROVIDER_STATUS";
        public static readonly string DBCOLUMN_CLAIM_PAYMENT_STATUS = "CLAIM_PAYMENT_STATUS";
        public static readonly string DBCOLUMN_MEMBER_YMDBIRTH = "YMDBIRTH";
        public static readonly string DBCOLUMN_DIVISION = "DIVISION_ID";
        public static readonly string DBCOLUMN_CONTRACT_NUMBER = "CONTRACT_NUMBER";
        public static readonly string DBCOLUMN_SERV_NUMBER = "SERV_NUMBER";
        public static readonly string DBCOLUMN_GROUP_NUMBER = "GROUP_NUMBER";
        public static readonly string DBCOLUMN_MEMBER_FIRST_NAME = "MEMBER_FIRSTNAME";
        public static readonly string DBCOLUMN_MEMBER_LASTNAME = "MEMBER_LASTNAME";
        public static readonly string DBCOLUMN_YMDEND = "YMDEND";
        public static readonly string DBCOLUMN_YMDEFF = "YMDEFF";
        #endregion Column Names In DB

        #region Provider Status values
        public static readonly string PROVIDER_STATUS_NO_TAXID_OR_ZIP = "NOTAXIDORZIP";
        #endregion Provider Status values

        #region Config Nodes
        public static readonly string CONFIG_PARAM_UPDATE_COUNT_OF_PATIENTS_PER_BATCH = "UPDATE_COUNT_OF_PATIENTS_PER_BATCH";
        public static readonly string CONFIG_GROUP_PROVIDER_DISCOUNT = "PROVIDER_DISCOUNT";
        public static readonly string CONFIG_PARAM_PROVIDER_TAX_IDS_WITH_PROVIDER_DISCOUNT = "PROVIDER_TAX_IDS_WITH_PROVIDER_DISCOUNT";
        public static readonly string CONFIG_PARAM_NO_OF_INITIAL_CHARS_TO_BE_CONSIDERED_FOR_NAME_MATCH = "NO_OF_INITIAL_CHARS_TO_BE_CONSIDERED_FOR_NAME_MATCH";
        public static readonly string CONFIG_PARAM_MONTHS_TO_GO_BACK_IN_HISTORY_FOR_EMPLOYEENAME_MATCH = "MONTHS_TO_GO_BACK_IN_HISTORY_FOR_EMPLOYEENAME_MATCH";
        public static readonly string CONFIG_PARAM_LIST_OF_UNKNOWN_SSN_FOR_NAME_MATCH = "LIST_OF_UNKNOWN_SSN_FOR_NAME_MATCH";
        public static readonly string CONFIG_PARAM_MINIMUM_AMOUNT_FOR_PAY_THE_PROVIDER = "MINIMUM_AMOUNT_FOR_PAY_THE_PROVIDER";
        public static readonly string CONFIG_PARAM_FILE_NAME_PATTERN_FOR_FLAGGING_REV_ADJ = "FILE_NAME_PATTERN_FOR_FLAGGING_REV_ADJ";
        public static readonly string CONFIG_PARAM_ALG_TARGET_SYSTEM_NAME_IN_CONTROL_FILE = "ALG_TARGET_SYSTEM_NAME_IN_CONTROL_FILE";

        #endregion Config Nodes


        #region Claim Processed Status values
        public static readonly string CLAIM_PROCESSED_INVALID_PLAN = "INVPLAN";
        public static readonly string CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM = "NEG";
        public static readonly string CLAIM_PROCESSED_COPAY_FLAG_NOT_SET = "NOCOPAY";
        public static readonly string CLAIM_PROCESSED_COINSURANCE_FLAG_NOT_SET = "NOCOINS";
        public static readonly string CLAIM_PROCESSED_DEDUCTIBLE_FLAG_NOT_SET = "NODED";
        public static readonly string CLAIM_PROCESSED_SERVICE_DATE_FILTER = "GDISDF";
        public static readonly string CLAIM_PROCESSED_HAS_NO_PHARMACY_FILE = "NOPHARM";
        public static readonly string CLAIM_PROCESSED_REQUIRES_MANUAL_AGGREGATION = "MANAGG";


        public static readonly string CLAIM_PROCESSED_NON_PARTICIPATING_EMPLOYER = "NOTFEED";
        public static readonly string CLAIM_PROCESSED_NO_DEPENDENT_COVERAGE = "NODEPC";
        public static readonly string CLAIM_PROCESSED_NON_PARTICIPANT = "NONPART";

        public static readonly string CLAIM_PROCESSED_COVERED_DEP_TEMP = "COVDEPTEMP";
        public static readonly string CLAIM_PROCESSED_NAME_NOT_MATCHING = "NONMATCH";
        public static readonly string CLAIM_PROCESSED_INVALID_LH1_CODE = "INVLH1CODE";
        public static readonly string CLAIM_PROCESSED_DENIED = "DENIED";
        #endregion Claim Processed Status values


        #region Error Messages
        public static readonly string MSG_INVALID_RECORD_STATUS_CODE = "Record status code in Feed File is invalid";
        public static readonly string MSG_INVALID_DOCUMENT_SEQUENCE_NUMBER = "Document sequence number in Feed File is invalid";
        #endregion Error Messages


        #region Miscellaneous
        public static readonly string PATTERN_REPROCESS = "REPROCESS";
        #endregion Miscellaneous



        #region Employer Rules
        public static readonly string EMPLOYER_ID_ALL = "All";
        public static readonly string CARRIER_ID_ALL = "All";
        public static readonly string EMPLOYER_NAME_ALL = "All";
        public static readonly string EMPLOYER_RULE_NAME_APPLY_PROVIDER_DISCOUNT = "ApplyProviderDiscount";
        public static readonly string EMPLOYER_RULE_NAME_PAY_THE_PARTICIPANT_WITHIN_THRESHOLD_AMT = "PayParticipantsWithinThresholdAmt";
        #endregion EmployerRules



        #region special characters
        public static readonly string REGEX_PATTEN_MIDDLE_WHITE_SPACE = @"\s+";
        #endregion special characters

        #region Error Messages
        public static readonly string MSG_MEMBER_RECORD_NOT_FOUND = "Member record not found";
        public static readonly string MSG_PROVIDER_RECORD_NOT_FOUND = "Provider record not found";
        public static readonly string MSG_SPAN_RECORD_NOT_FOUND = "Span record not found";

        public static readonly string MSG_INCOMPLETE_PROVIDER_INFO = " Incomplete provider Information";
        public static readonly string MSG_MEMBER_FEED_NOT_AVAILABLE = " Member Feed is not available ";
        public static readonly string MSG_CXC_GENERATED_PROVIDER_ID_IS_EMPTY = "CXC Generated Provider ID is empty ";

        #endregion Error Messages

        #region Employer Rules
        public static readonly string EMPLOYER_RULE_NAME_USE_SUB_GROUPS = "UseSubGroups";
        public static readonly string EMPLOYER_RULE_NAME_DO_NOT_RESET_PAY_THE_PROVIDER_BELOW_THRESHOLD_AMOUNT = "DoNotResetPayTheProviderBelowThresholdAmt";
        #endregion EmployerRules

        #region Service Category Code 
        public static readonly string ALG_SERVICE_CATEGORY_CODE_FOR_MEDICAL = "APMED";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_FOR_PHARAMA = "APRX";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_FOR_DENTAL = "APDENTAL";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_FOR_VISION = "APVISION";
        #endregion Service Category Code

        #region ALG Output indicators

        public static readonly string ALG_INDICATOR_FOR_CLAIM_LINE_DEFAULT_VALUE = "001";
        public static readonly string ALG_INDICATOR_FOR_CLAIM_DISPOSITION_TYPE_NEW = "0";
        public static readonly string ALG_INDICATOR_FOR_CLAIM_DISPOSITION_TYPE_REVERSAL = "1";
        public static readonly string ALG_INDICATOR_FOR_CLAIM_DISPOSITION_TYPE_ADJUSTMENT = "5";

        #endregion ALG Output indicators

        #region ALG Output Default Values

        public static readonly string ALG_DEFAULT_VALUE_FOR_TPA_ID = "T01605";
        public static readonly string ALG_DEFAULT_VALUE_FOR_CLAIMS_CROSSOVER_AUTOPAY = "1";

        #endregion ALG Output Default Values
    }
}


