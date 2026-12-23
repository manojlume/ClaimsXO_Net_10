
namespace CXC.PayFlex
{
    public static class PayFlex_Constants
    {

        #region Column Names In Memory
        public static readonly string COLUMN_DEBIT_CARD_SUBSTANTIATION = "DebitCardSubstantiation";
        public static readonly string COLUMN_Participant_Id = "ParticipantId";
        public static readonly string COLUMN_TRANSACTION_ID = "TransactionId";
        public static readonly string COLUMN_CLAIM_ID = "ClaimId";
        public static readonly string COLUMN_ACAS_PATIENT_RESP_AMT = "ACAS-PATIENT-RESP-AMT";
        public static readonly string COLUMN_FSA_PATIENT_RESP_AMT = "FSA-Patient-Resp-AMT";
        public static readonly string COLUMN_FSA_TOTAL_BILL_CHARGE = "FSA-TOTAL-BILL-CHARGE";
        public static readonly string COLUMN_FSA_TOTAL_BENEFIT_PAID_AMOUNT = "FSA-TOTAL-BENE-PAID-AMT";
        public static readonly string COLUMN_FSA_TOTAL_CLAIM_DEDUCTIBLE = "FSA-Total-CLAIM-DEDUCTIBLE";
        public static readonly string COLUMN_FSA_TOTAL_COPAY = "FSA-TOTAL-CLAIM-COPAY";
        public static readonly string COLUMN_FSA_TOTAL_COINS = "FSA-TOTAL-CLAIM-COINS";
        public static readonly string COLUMN_FSA_COVERAGE_TYPE = "FSA-COVERAGE-TYPE";
        public static readonly string COLUMN_TRANSACTION_TYPE = "TransactionType";
        public static readonly string COLUMN_NOTE_DETAILS = "NoteDetails";
        public static readonly string COLUMN_SERVICE_FROM_STR = "ServiceFromStr";
        public static readonly string COLUMN_CROSSOVER_DATE_STR = "CrossoverDateStr";
        public static readonly string COLUMN_BENEFIT_TERMINATION_DATE_STR = "BenefitTermDateStr";
        public static readonly string COLUMN_GRACE_PERIOD_END_DATE_STR = "GracePeriodEndDateStr";
        public static readonly string COLUMN_TPA_TRANSACTION_ID = "TPATransactionId";
        public static readonly string COLUMN_TOTAL_CLAIM_AMOUNT = "TotalClaimAmount";
        public static readonly string COLUMN_AMOUNT = "Amt";
        public static readonly string COLUMN_CONSOLIDATED_CLAIM_ID = "ConsolidatedClaimId";

        #endregion


        #region Eligibility Indicators

        public static readonly string ELIGIBILITY_INDICATOR_DEBIT_CARD_SUBSTANTIATION_TRUE = "T";


        #endregion Eligibility Indicators


        #region Claim Indicators
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_TRAD_CHANNEL_HEALTH = "MED";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_TRAD_CHANNEL_DENTAL = "DEN";
        public static readonly string CLAIM_INDICATOR_FOR_AETNA_TRAD_ADJUSTMENT_TYPE_YES = "Y";
        public static readonly string CLAIM_INDICATOR_FOR_DELTADENTAL_ADJUSTMENT_TYPE_YES = "Y";
        public static readonly string CLAIM_INDICATOR_FOR_DELTADENTAL_ADJUSTMENT_TYPE_TRUE = "T";
        public static readonly string CLAIM_INDICATOR_FOR_HCSC_ADJUSTMENT_TYPE_ORIGINAL = "1";
        public static readonly string CLAIM_INDICATOR_FOR_HCSC_CHANNEL_HEALTH = "MEDICAL";
        public static readonly string CLAIM_INDICATOR_FOR_HCSC_CHANNEL_DENTAL = "DENT";
        public static readonly string CLAIM_INDICATOR_FOR_HCSC_CHANNEL_VISION = "VISION";
        public static readonly string CLAIM_INDICATOR_FOR_HCSC_CHANNEL_PHARMA = "RX";
        public static readonly string CLAIM_INDICATOR_FOR_CHANNEL_DENTAL = "DENTAL";
        public static readonly string CLAIM_INDICATOR_FOR_CHANNEL_MEDICAL = "MEDICAL";
        public static readonly string CLAIM_INDICATOR_FOR_CHANNEL_VISION = "VISION";
        public static readonly string CLAIM_INDICATOR_FOR_CHANNEL_PHARMA = "PRESCRIPTION";


        #endregion


        #region Transaction Indicators

        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_MEDICAL = "MED";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_DENTAL = "DEN";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_ORTHODONTICS = "ORT";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_VISION = "VIS";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_OVER_THE_COUNTER = "OTC";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_PHARMA = "RX";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_DEPENDENT_CARE = "DC";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_DEDUCTIBLE = "DED";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_PREMIUM = "PRM";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_OTHER_HEALTH_CARE = "OTH";
        public static readonly string TRANSACTION_INDICATOR_FOR_CHANNEL_PREVENTITIVE_CARE = "PRV";


        #endregion Transaction Indicators


        #region Eligibility Column Values
        public static readonly string ELIGIBILITY_COVERAGE_TYPE_EMPLOYEE_AND_ALL_DEPENDANTS = "2";
        public static readonly string ELIGIBILITY_PLAN_TYPE_CHANNEL_SPECIFIC = "CHANSPEC";
        #endregion Eligibility Column Values


        #region Claim Processed Status values
        public static readonly string CLAIM_PROCESSED_CONSOLIDATED = "CONSOLIDATED";
        public static readonly string CLAIM_PROCESSED_PARTICIPANT_SSN_MISSING = "NOPART";
        public static readonly string CLAIM_PROCESSED_ISREVERSAL = "NEG";
        public static readonly string CLAIM_PROCESSED_ISADJUSTMENT = "ADJ";
        #endregion Claim Processed Status values


        #region ConsolidatedClaim Processed Status values
        public static readonly string CONSOLIDATED_CLAIM_STATUS_INVALID_GROUP = "INVGRP";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_NOT_ELIGIBLE_FOR_MATCHING = "NOSUBSTANT";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_CLAIM_HAS_ONLY_COPAY = "ONLYCOPAY";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_NOT_NEW = "NOTNEW";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED = "TOBEMATCHED";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_MATCHED = "MATCHED";

        public static readonly string CONSOLIDATED_CLAIM_STATUS_X_INVALID_GROUP = "XINVGRP";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_X_NOT_ELIGIBLE_FOR_MATCHING = "XNOSUBSTANT";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_X_TO_BE_MATCHED = "XTOBEMATCHED";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_X_MATCHED = "XMATCHED";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_OLD = "OLD";

        public static readonly string CONSOLIDATED_CLAIM_STATUS_XX_TO_BE_MATCHED = "XXTOBEMATCHED";
        public static readonly string CONSOLIDATED_CLAIM_STATUS_XX_MATCHED = "XXMATCHED";

        public static readonly string CONSOLIDATED_CLAIM_STATUS_LOCKED = "LOCKED";

        #endregion ConsolidatedClaim  Processed Status values


        #region Transaction Processed Status values
        public static readonly string TRANSACTION_STATUS_DUPLICATE_TRANSACTION = "DUP";
        public static readonly string TRANSACTION_STATUS_SERVICEDATEFILTER = "SDF";
        public static readonly string TRANSACTION_STATUS_INVALID_GROUP = "INVGRP";
        public static readonly string TRANSACTION_STATUS_INVALID_CHANNEL = "INVCHNL";
        public static readonly string TRANSACTION_STATUS_INVALID_ELIGIBLE_CHANNEL = "INELIGCHNL";
        public static readonly string TRANSACTION_STATUS_NOT_ELIGIBLE_FOR_SUBSTANTIATION = "NOSUBSTANT";

        public static readonly string TRANSACTION_STATUS_CXC_SUBSTANTIATED = "CXCSUBSTANT";
        public static readonly string TRANSACTION_STATUS_TPA_SUBSTANTIATED = "TPASUBSTANT";


        public static readonly string TRANSACTION_STATUS_TO_BE_SUBSTANTIATED = "TOBESUBSTANTIATED";
        public static readonly string TRANSACTION_STATUS_COULD_NOT_MATCH = "NOMATCH";
        public static readonly string TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH = "NOCLAIMS";
        public static readonly string TRANSACTION_STATUS_OLD_TRANSACTION = "OLDTRAN";

        public static readonly string TRANSACTION_STATUS_X_COULD_NOT_MATCH = "XNOMATCH";
        public static readonly string TRANSACTION_STATUS_X_NO_CLAIMS_TO_MATCH = "XNOCLAIMS";
        public static readonly string TRANSACTION_STATUS_X_CXC_SUBSTANTIATED = "XCXCSUBSTANT";
        public static readonly string TRANSACTION_STATUS_X_INVALID_GROUP = "XINVGRP";
        public static readonly string TRANSACTION_STATUS_X_NOT_ELIGIBLE_FOR_SUBSTANTIATION = "XNOSUBSTANT";

        public static readonly string TRANSACTION_STATUS_XX_NO_CLAIMS_TO_MATCH = "XXNOCLAIMS";
        public static readonly string TRANSACTION_STATUS_XX_COULD_NOT_MATCH = "XXNOMATCH";

        public static readonly string TRANSACTION_STATUS_LOCKED = "LOCKED";
        #endregion Transaction Processed Status values


        #region Substantiated Transaction Processed Status values
        public static readonly string SUBSTANTIATED_TRANSACTION_STATUS_TOBEDONE = "TBD";
        public static readonly string SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES = "Y";
        #endregion Substantiated Transaction Processed Status values


        #region Finalized Claims/Txns Status values
        public static readonly string FINALIZED_ENTITY_STATUS_TOBEDONE = "TBD";
        public static readonly string FINALIZED_ENTITY_STATUS_DUPLICATE = "DUPLICATE";
        public static readonly string FINALIZED_ENTITY_STATUS_INELIGIBLE = "INELIGIBLE";
        public static readonly string FINALIZED_ENTITY_STATUS_XINELIGIBLE = "XINELIGIBLE";
        public static readonly string FINALIZED_ENTITY_STATUS_FLAGGED= "FLAGGED";
        public static readonly string FINALIZED_ENTITY_STATUS_MISSING = "MISSING";
        public static readonly string FINALIZED_ENTITY_STATUS_MUTLIPLE = "MULTIPLE"; //applicable only for Claims not for Txns
        public static readonly string FINALIZED_ENTITY_STATUS_YES = "Y";
        public static readonly string FINALIZED_ENTITY_STATUS_PLAN_ENDED = "PLANENDED";
        
        #endregion Finalized Claims/Txns Status values


        #region Config Nodes
        public static readonly string CONFIG_STATE_MATCH_CLAIM = "MATCH_CLAIM";
        public static readonly string CONFIG_STATE_APPLY_PLAN_END = "APPLY_PLAN_END";
        public static readonly string CONFIG_STATE_ARCHIVE_DATA = "ARCHIVE_DATA";
        public static readonly string CONFIG_STATE_CXC_CLAIM_AUDIT_REPROCESS = "CXCCLAIMAUDIT_REPROCESS";
        public static readonly string CONFIG_STATE_CONSOLIDATE_CLAIM = "CONSOLIDATE_CLAIM";

        public static readonly string CONFIG_PARAM_SUBSTANTIATION_FILE_EXTENSION = "SUBSTANTIATION_FILE_EXTENSION";
        public static readonly string CONFIG_FLAG_FOR_ONLY_COPAY = "FLAG_FOR_ONLY_COPAY";
        public static readonly string CONFIG_FLAG_FOR_IGNORE_COPAY = "IGNORE_COPAY";
        public static readonly string CONFIG_PARAM_MATCH_RULES = "RULES";
        public static readonly string CONFIG_PARAM_MATCH_SEQUENTIALLY = "SEQUENTIALLY";
        public static readonly string CONFIG_PARAM_MAX_THREAD_COUNT = "MAX_THREAD_COUNT";
        public static readonly string CONFIG_PARAM_MAX_PARTICIPANT_COUNT = "MAX_PARTICIPANT_COUNT";
        public static readonly string CONFIG_PARAM_EIN = "EIN";
        public static readonly string CONFIG_PARAM_NOT_IN_EINS = "NOT_IN_EINS";
        public static readonly string CONFIG_PARAM_CHANNEL = "CHANNEL";
        public static readonly string CONFIG_PARAM_PARTICIPANT_SSN = "PARTICIPANT_SSN";
        public static readonly string CONFIG_PARAM_TPA_TRANSACTION_ID = "TPA_TRANSACTION_ID";
        public static readonly string CONFIG_PARAM_RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS = "RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS";
        public static readonly string CONFIG_PARAM_GEN_SUBSTANT_TRANSACTION = "GEN_SUBSTANT_TRANSACTION";
        public static readonly string CONFIG_PARAM_TRANSACTION_TYPE = "TRANSACTION_TYPE";
        public static readonly string CONFIG_PARAM_SHOW_SUBSTANTIATION_PERCENT = "SHOW_SUBSTANTIATION_PERCENT";
        public static readonly string CONFIG_PARAM_UPDATE_COUNT_OF_EMPLOYEES_PER_BATCH = "UPDATE_COUNT_OF_EMPLOYEES_PER_BATCH";
        public static readonly string CONFIG_PARAM_UPDATE_COUNT_OF_TRANSACTIONS_PER_BATCH = "UPDATE_COUNT_OF_TRANSACTIONS_PER_BATCH";
        public static readonly string CONFIG_PARAM_RULE_DAYS_INCREMENT = "RULE_DAYS_INCREMENT";
        public static readonly string CONFIG_PARAM_PLAN_END_RULE_CATEGORIES = "PLAN_END_RULE_CATEGORIES";
        public static readonly string CONFIG_PARAM_DAYS_AFTER_COVERAGE_PERIOD = "DAYS_AFTER_COVERAGE_PERIOD";
        public static readonly string CONFIG_PARAM_XOUT_INVGRP_AND_NOSUBSTANT_DAYS_AFTER_SERVICE_DATE = "XOUT_INVGRP_AND_NOSUBSTANT_DAYS_AFTER_SERVICE_DATE";
        public static readonly string CONFIG_PARAM_GEN_EMPLOYEECLAIM_BALANCEAMT = "GEN_EMPLOYEECLAIM_BALANCEAMT";
        public static readonly string CONFIG_PARAM_BEFORE_COVERAGEEND_RUN_UNTIL_RULEPERIOD = "BEFORE_COVERAGEEND_RUN_UNTIL_RULEPERIOD";
        public static readonly string CONFIG_PARAM_HAS_TPA_TRANSACTION_ID = "HAS_TPA_TRANSACTION_ID";
        public static readonly string CONFIG_PARAM_MOCK_ACCOUNT_TYPES = "MOCK_ACCOUNT_TYPES";
        #endregion Config Nodes


        #region File Type
        public static readonly string FILE_EXTN_PSV = "*.psv";
        #endregion File Type


        #region filterType values
        public static readonly string ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION = "Substantiation";
        #endregion filterType values


        #region Messages
        public static readonly string MSG_MATCHING_ERROR_NEGATIVE_BALANCE_AMOUNT = "Balance Amount after Matching is negative";
        public static readonly string MSG_MATCHING_RULES_NOT_SPECIFIED = "Matching Rules have not been specified";
        #endregion Messages

        #region Target System
        public static readonly string TARGET_SYSTEM_SUBSTANTIATION = "Substantiation";
        #endregion Target System


        #region Plan Type
        public static readonly string PLAN_TYPE_CHANNEL_SPECIFIC = "CHANSPEC";
        #endregion Plan Type

        #region Carrier ID
        public static readonly string HCSC_CARRIER_ID = "HCSC";
        #endregion



        #region miscellaneous
        public static readonly string EMPLOYER_RULE_NAME_CHANNEL_SPECIFIC = "ChannelSpecific";
        public static readonly string EMPLOYER_RULE_VALUE_YES = "Y";
        #endregion
    }
}


