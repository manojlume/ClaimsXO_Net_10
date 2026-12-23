
namespace CXC.PrimePay
{
    public class PrimePay_Constants
    {

        #region Claim Indicators
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_MEDICAL = "B";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_PHARMA_CLAIM  = "C";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_PROVIDER_DETAILS = "A";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_MEMBER_DETAILS = "1";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_SPAN_DETAILS = "2";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_DEPENDENCY_CODE_EMPLOYEE = "01";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_IN_NETWORK_YES = "I";
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_MEDICAL_FOR_ORIGINAL= "00"; //in 11th & 12th char in SERV# field -- 01,02 etc for Adjustment and non-first Reversal
        public static readonly string CLAIM_INDICATOR_FOR_CTCARE_MEDICAL_FOR_REVERSAL = "91"; //in claim status field -- 02 for New and Adjustment
        

        public static readonly string CLAIM_INDICATOR_FOR_UBH_DEPENDENCY_CODE_EMPLOYEE = "00";
        public static readonly string CLAIM_INDICATOR_FOR_UBH_EXPENSE_TYPE_COINSURANCE = "Coinsurance";
        public static readonly string CLAIM_INDICATOR_FOR_UBH_FEED_IN_NETWORK_NO = "Non-Par";

        public static readonly string CLAIM_INDICATOR_FOR_EXCELLUS_ADJUSTMENT_TYPE_NEW = "00";

        public static readonly string CLAIM_INDICATOR_FOR_OXFORD_IN_NETWORK_NO = "O";
        public static readonly string CLAIM_INDICATOR_FOR_OXFORD_IN_NETWORK_YES = "I";

        public static readonly string CLAIM_INDICATOR_FOR_HIGHMARK_ADJUSTMENT_TYPE_ORIGINAL = "A";
        public static readonly string CLAIM_INDICATOR_FOR_HIGHMARK_ADJUSTMENT_TYPE_ADJUSTED = "J";
        public static readonly string CLAIM_INDICATOR_FOR_HIGHMARK_ADJUSTMENT_TYPE_VOID = "V";
        public static readonly string CLAIM_INDICATOR_FOR_HIGHMARK_IN_NETWORK_YES = "Y";

        #endregion Claim Indicators


        #region In-memory columns
        public static readonly string DBCOLUMN_SERVICE_FROM_STR = "ServiceFromStr";
        public static readonly string DBCOLUMN_SERVICE_TO_STR = "ServiceToStr";
        public static readonly string DBCOLUMN_CROSSOVER_DATE_STR = "CrossoverDateStr";

        public static readonly string DBCOLUMN_MEMBER_NUMBER = "MEMBER_NUMBER";
        public static readonly string DBCOLUMN_CLAIM_NUMBER = "CLAIM_NUMBER";
        public static readonly string DBCOLUMN_PAYOR_ID = "PAYOR_ID";
        public static readonly string DBCOLUMN_MEMBER_FIRST_NAME = "MEMBER_FIRSTNAME";
        public static readonly string DBCOLUMN_MEMBER_LASTNAME = "MEMBER_LASTNAME";
        public static readonly string DBCOLUMN_MEMBER_YMDBIRTH = "YMDBIRTH";
        public static readonly string DBCOLUMN_PROVIDER_NUM = "PROVIDER_NUM";
        public static readonly string DBCOLUMN_PROVIDER_ID = "PROVIDER_ID";
        public static readonly string DBCOLUMN_PROVIDER_FIRST_NAME = "PROVIDER_FIRSTNAME";
        public static readonly string DBCOLUMN_PROVIDER_LAST_NAME = "PROVIDER_LASTNAME";
        public static readonly string DBCOLUMN_PHONE = "PHONE";
        public static readonly string DBCOLUMN_PROVIDER_STATUS = "PROVIDER_STATUS";
        public static readonly string DBCOLUMN_CLAIM_PAYMENT_STATUS = "CLAIM_PAYMENT_STATUS";
        public static readonly string DBCOLUMN_PAYEE_NAME = "PAYEE_NAME";
        public static readonly string DBCOLUMN_DIVISION = "DIVISION_ID";
        public static readonly string DBCOLUMN_EIN = "EXTERNAL_ACCOUNT_ID";
        public static readonly string DBCOLUMN_ALT_KEY = "ALT-KEY";
        public static readonly string DBCOLUMN_EXTERNAL_CLAIM_NUMBER = "ExternalClaimNumber";
        public static readonly string DBCOLUMN_SERVICE_CATEGORY_CODE = "ServiceCategoryCode";
        public static readonly string DBCOLUMN_APPROVED_CLAIM_AMOUNT = "ApprovedClaimAmount";
        public static readonly string DBCOLUMN_REIMBURSEMENT_METHOD = "ReimbursementMethod";
        public static readonly string DBCOLUMN_NEW_PROVIDER = "NewProvider";
        public static readonly string DBCOLUMN_RECORD_ID = "RecordId";
        public static readonly string DBCOLUMN_TPA_TPA_ID = "TPATPAId";
        public static readonly string DBCOLUMN_REPORT_ID = "ReportID";
        public static readonly string DBCOLUMN_ALT_DEP_CODE = "ALT-DEP-CODE";
        public static readonly string DBCOLUMN_CXC_GENERATED_ID = "GeneratedId";
        public static readonly string DBCOLUMN_ACCOUNT_TYPE_CODE = "AccountTypeCode";
        public static readonly string DBCOLUMN_ENFORCE_ACCOUNT_EFFECTIVE_DATES = "EnforceAccountEffectiveDates";
        public static readonly string DBCOLUMN_ELIGIBLE_FOR_POS_OFFSET = "EligibleForPOSOffset";
        public static readonly string DBCOLUMN_CONTRACT_NUMBER = "CONTRACT_NUMBER";
        public static readonly string DBCOLUMN_SERV_NUMBER = "SERV_NUMBER";
        public static readonly string DBCOLUMN_GROUP_NUMBER = "GROUP_NUMBER";
        public static readonly string DBCOLUMN_YMDEND = "YMDEND";
        public static readonly string DBCOLUMN_YMDEFF = "YMDEFF";
        #endregion In-memory columns


        #region Provider Id related
        public static readonly string ID_PREFIX_CXC_GENERATED_PROVIDER_ID = "XC";
        public static readonly int PROVIDER_ID_FORMATTER_LENGTH = 6;
        public static readonly int START_NUMBER_PROVIDER_MASTER_PROVIDER_ID = 1000;
        #endregion Provider Id related


        #region special characters
        public static readonly string REGEX_PATTEN_MIDDLE_WHITE_SPACE = @"\s+";
        #endregion special characters

   
        #region Claim column values
        public static readonly string CLAIM_IN_NETWORK_YES = "Y";
        public static readonly string CLAIM_IN_NETWORK_NO = "N";
        public static readonly string CLAIM_PAY_THE_PROVIDER_YES = "1";

        public static readonly string SERVICE_TYPE_CODE_FOR_CTCARE_UBH_CLAIMS = "UBH";
        public static readonly string CLAIM_OXFORD_MEDICAL_CLAIM_NUMBER_PREFIX = "R";
        #endregion Claim column values


        #region Claim Processed Status values
        public static readonly string CLAIM_PROCESSED_NOPROV = "NOPROV";
        public static readonly string CLAIM_PROCESSED_SUBSTANT = "SUBSTANT";
        public static readonly string CLAIM_PROCESSED_SPECIAL = "SPECIAL";
        public static readonly string CLAIM_PROCESSED_INVALID_ELIGIBILITY_RECORD = "INVELIG";
        public static readonly string CLAIM_PROCESSED_POSITIVE_ADJUSTMENT = "ADJ";
        #endregion Claim Processed Status values
        

        #region Provider Status values
        public static readonly string PROVIDER_STATUS_NO_TAXID_OR_ZIP = "NOTAXIDORZIP";
        #endregion Provider Status values


        #region Error Messages
        public static readonly string MSG_MEMBER_RECORD_NOT_FOUND = "Member record not found";
        public static readonly string MSG_PROVIDER_RECORD_NOT_FOUND = "Provider record not found";
        public static readonly string MSG_SPAN_RECORD_NOT_FOUND = "Span record not found";
        public static readonly string MSG_INCOMPLETE_PROVIDER_INFO = " Incomplete provider Information";
        public static readonly string MSG_MEMBER_FEED_NOT_AVAILABLE = " Member Feed is not available ";
        public static readonly string MSG_CXC_GENERATED_PROVIDER_ID_IS_EMPTY = "CXC Generated Provider ID is empty ";

        #endregion Error Messages


        #region Category ID

        public static readonly string CATEGORY_MED_COPAY_IN_NETWORK = "XINMEDCOP";
        public static readonly string CATEGORY_MED_DED_IN_NETWORK = "XINMEDDED";
        public static readonly string CATEGORY_MED_COINS_IN_NETWORK = "XINMEDCOIN";

        public static readonly string CATEGORY_MED_COPAY_OUT_NETWORK = "XOUMEDCOP";
        public static readonly string CATEGORY_MED_DED_OUT_NETWORK = "XOUMEDDED";
        public static readonly string CATEGORY_MED_COINS_OUT_NETWORK = "XOUMEDCOIN";

        public static readonly string CATEGORY_RX_COPAY_IN_NETWORK = "XINRXCOP";
        public static readonly string CATEGORY_RX_DED_IN_NETWORK = "XINRXDED";
        public static readonly string CATEGORY_RX_COINS_IN_NETWORK = "XINRXCOIN";

        #endregion
     

        #region Config Nodes

        public static readonly string CONFIG_STATE_ALEGEUS_HEADER = "ALEGEUS_HEADER";
        public static readonly string CONFIG_STATE_ALEGEUS_DATA = "ALEGEUS_DATA";

        public static readonly string CONFIG_PARAM_RECORD_ID = "RECORD_ID";
        public static readonly string CONFIG_PARAM_IMPORT_EXPORT_PASSWORD = "IMPORT_EXPORT_PASSWORD";
        public static readonly string CONFIG_PARAM_IMPORT_EXPORT_TEMPLATE = "IMPORT_EXPORT_TEMPLATE";
        public static readonly string CONFIG_PARAM_RESULT_TEMPLATE_NAME = "RESULT_TEMPLATE_NAME";
        public static readonly string CONFIG_PARAM_EXPORT_TEMPLATE_NAME = "EXPORT_TEMPLATE_NAME";

        public static readonly string CONFIG_PARAM_PRIMEPAY_INTERNAL_TPA_ID = "PRIMEPAY_INTERNAL_TPA_ID";
        public static readonly string CONFIG_PARAM_ALEGEUS_REPORT_ID = "REPORT_ID";
       
        
        #endregion


        #region ALG column values

        public static readonly string ALG_REIMBURSEMENT_METHOD_NONE = "0";
        public static readonly string ALG_REIMBURSEMENT_METHOD_CHECK = "1";
        public static readonly string ALG_PAY_THE_PROVIDER_NO = "0";
        public static readonly string ALG_PAY_THE_PROVIDER_YES = "1";
        public static readonly string ALG_ENFORCE_ACCOUNT_EFFECTIVE_DATES_YES = "1";
        public static readonly string ALG_AUTO_CROSSOVER_YES = "1";
        public static readonly string ALG_ACCOUNT_TYPE_CODE_NONE = "";
        public static readonly string ALG_ELIGIBLE_FOR_POS_OFFSET = "1";

        public static readonly string ALG_SERVICE_CATEGORY_CODE_PART_PREFIX = "X";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_PART_IN_NETWORK_YES = "IN";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_PART_IN_NETWORK_NO = "OU";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_PART_CHANNEL_HEALTH = "MED";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_PART_CHANNEL_PHARMA = "RX";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_PART_EXPENSE_TYPE_COPAY = "COP";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_PART_EXPENSE_TYPE_DEDUCTIBLE = "DED";
        public static readonly string ALG_SERVICE_CATEGORY_CODE_PART_EXPENSE_TYPE_COINSURANCE = "COIN";
        #endregion ALG column values


        #region Employer Rules
        public static readonly string EMPLOYER_RULE_NAME_USE_SUB_GROUPS = "UseSubGroups";
        #endregion EmployerRules


    }
}
