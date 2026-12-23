
namespace CXC.ABG
{
    public class ABG_Constants
    {
        #region Claim Indicators in Source File
        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_ISE = "ISE"; //Amisys System
        public static readonly string CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_OHI = "OHI"; //OHI System

        public static readonly string CLAIM_INDICATOR_FOR_HPHCMEDICAL_GROUP_PRACTICE_CODE_M = "M";

        public static readonly string CLAIM_INDICATOR_FOR_HPHCMEDICAL_NETWORK_INDICATOR_X = "X";
        public static readonly string CLAIM_INDICATOR_FOR_HPHCMEDICAL_NETWORK_INDICATOR_Y = "Y";


        #endregion Claim Indicators in Source File

        #region Claim column values
        public static readonly string CLAIM_IN_NETWORK_YES = "Y";
        public static readonly string CLAIM_IN_NETWORK_NO = "N";

        public static readonly string CLAIM_PAY_THE_PROVIDER_YES = "1";
        public static readonly string CLAIM_PAY_THE_PROVIDER_NO = "0";

        #endregion Claim column values

        #region In-memory columns
        public static readonly string DBCOLUMN_APPROVED_CLAIM_AMOUNT = "ApprovedClaimAmount";
        public static readonly string DBCOLUMN_EXTERNAL_CLAIM_NUMBER = "ExternalClaimNumber";
        public static readonly string DBCOLUMN_SERVICE_CATEGORY_CODE = "ServiceCategoryCode";
        public static readonly string DBCOLUMN_SERVICE_FROM_STR = "ServiceFromStr";
        public static readonly string DBCOLUMN_SERVICE_TO_STR = "ServiceToStr";
        public static readonly string DBCOLUMN_TPA_TPA_ID = "TPATPAId";
        public static readonly string DBCOLUMN_REIMBURSEMENT_METHOD = "ReimbursementMethod";
        public static readonly string DBCOLUMN_ENFORCE_ACCOUNT_EFFECTIVE_DATES = "EnforceAccountEffectiveDates";
        public static readonly string DBCOLUMN_ACCOUNT_TYPE_CODE = "AccountTypeCode";
        public static readonly string DBCOLUMN_ELIGIBLE_FOR_POS_OFFSET = "EligibleForPOSOffset";
        public static readonly string DBCOLUMN_MEMBER_ID = "MemberId";
        public static readonly string DBCOLUMN_CROSSOVER_DATE_STR = "CrossoverDateStr";
        #endregion In-memory columns


        #region Config Nodes

        public static readonly string CONFIG_STATE_ALEGEUS_HEADER = "ALEGEUS_HEADER";
        public static readonly string CONFIG_STATE_ALEGEUS_DATA = "ALEGEUS_DATA";

        public static readonly string CONFIG_PARAM_RECORD_ID = "RECORD_ID";
        public static readonly string CONFIG_PARAM_IMPORT_EXPORT_PASSWORD = "IMPORT_EXPORT_PASSWORD";
        public static readonly string CONFIG_PARAM_IMPORT_EXPORT_TEMPLATE = "IMPORT_EXPORT_TEMPLATE";
        public static readonly string CONFIG_PARAM_RESULT_TEMPLATE_NAME = "RESULT_TEMPLATE_NAME";
        public static readonly string CONFIG_PARAM_EXPORT_TEMPLATE_NAME = "EXPORT_TEMPLATE_NAME";

        public static readonly string CONFIG_PARAM_ABG_INTERNAL_TPA_ID = "ABG_INTERNAL_TPA_ID";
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

    }
}
