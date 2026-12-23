
namespace CXCCore
{
    public static class ClaimConstants
    {
        #region Claim Table (in-memory & DB)
        public static readonly string IM_CLAIM_TABLE_NAME = "ClaimUpdteTable";
        public static readonly string IM_CLAIM_COLUMN_NAME = "Claim";
        public static readonly string IM_PROCESSED_COLUMN_NAME = "Processed";

        public static readonly string CLAIM_NUMBER_COLUMN_NAME = "ClaimNumber";
        public static readonly string PROCESSED_COLUMN_NAME = "Processed";
        #endregion


        #region Claim parameter names
        public static readonly string PARAM_CLAIM_NUMBER = "@Claim";
        public static readonly string PARAM_PROCESSED = "@Processed";
        #endregion


        #region Claim column values
        public static readonly string CLAIM_REIMBURSEMENT_TYPE_NEW = "N";
        public static readonly string CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT = "A";
        public static readonly string CLAIM_REIMBURSEMENT_TYPE_REVERSAL = "R";
        public static readonly string CLAIM_REIMBURSEMENT_TYPE_REPLACEMENT = "M";

        public static readonly string CLAIM_DENIED_YES = "DENIED";
        public static readonly string CLAIM_DENIED_NO = "NOT DENIED";

        public static readonly string CLAIM_SERVICE_TYPE_PHARMA = "P";
        public static readonly string CLAIM_SERVICE_TYPE_HEALTH = "H";
        public static readonly string CLAIM_SERVICE_TYPE_OTHER_HEALTH = "OH";
        public static readonly string CLAIM_SERVICE_TYPE_DENTAL = "D";
        public static readonly string CLAIM_SERVICE_TYPE_HEALTH_ALT = "M";
        public static readonly string CLAIM_SERVICE_TYPE_VISION = "V";
        public static readonly string CLAIM_SERVICE_TYPE_DEPENDENT_CARE = "C";
        public static readonly string CLAIM_SERVICE_TYPE_MEDICARE = "MC";
        public static readonly string CLAIM_SERVICE_TYPE_OTHERS = "O";

        public static readonly string CLAIM_SERVICE_TYPEDESC_PHARMA = "Pharma";
        public static readonly string CLAIM_SERVICE_TYPEDESC_HEALTH = "Medical";
        public static readonly string CLAIM_SERVICE_TYPEDESC_OTHER_HEALTH = "OtherMedical";
        public static readonly string CLAIM_SERVICE_TYPEDESC_DENTAL = "Dental";
        public static readonly string CLAIM_SERVICE_TYPEDESC_VISION = "Vision";
        public static readonly string CLAIM_SERVICE_TYPEDESC_DEPENDENT_CARE = "DependentCare";
        public static readonly string CLAIM_SERVICE_TYPEDESC_MEDICARE = "Medicare";

        public static readonly string ACCOUNT_TYPE_MEDICARE = "Medicare";

        public static readonly string CLAIM_OWNER_CXC = "CXC";

        public static readonly string CLAIM_PAYTHEPROVIDER_YES = "1";
        public static readonly string CLAIM_PAYTHEPROVIDER_NO = "0";


        public static readonly string CLAIM_SOURCE_DUMMY_CLAIM_LINE_NUMBER_YES = "1";
        public static readonly string CLAIM_SOURCE_DUMMY_CLAIM_LINE_NUMBER_NO = "0";


        public static readonly string IS_STATIC_YES = "1";
        public static readonly string IS_STATIC_NO = "0";


        public static readonly string CARRIER_ID_DUMMY = "OTHERS";
        public static readonly string EMPLOYER_ID_DUMMY = "NOEIN";

        public static readonly string CLAIM_IN_NETWORK_YES = "1";
        public static readonly string CLAIM_IN_NETWORK_NO = "0";

        public enum ServiceType
        {
            P = 1,
            H = 2,
            D = 4,
            V = 8,
            C = 16
        }

        #endregion Claim column values


        #region Claim default values
        public static readonly string CLAIM_DEFAULT_SERVICE_NUMBER= "001";
        #endregion Claim default values


        #region Claim Processed Status values
        public static readonly string CLAIM_PROCESSED_YES = "Y";
        public static readonly string CLAIM_PROCESSED_TOBEDONE = "TBD";
        public static readonly string CLAIM_PROCESSED_CANCELLED = "C";
        public static readonly string CLAIM_PROCESSED_NOTAUTOREIMBURSEMENT= "NOAUTO";
        public static readonly string CLAIM_PROCESSED_INVALID_PARTICIPANT= "INVPART";
        public static readonly string CLAIM_PROCESSED_INVALID_TPA_PARTICIPANT = "INVTPAP";
        public static readonly string CLAIM_PROCESSED_MISSING_EIN = "NOEIN";
        public static readonly string CLAIM_PROCESSED_NOHISTORY = "NOHIST";
        public static readonly string CLAIM_PROCESSED_SERVICEDATEFILTER = "SDF";
        public static readonly string CLAIM_PROCESSED_NOFSA = "NOFSA";
        public static readonly string CLAIM_PROCESSED_OTHERPR = "OTHERPR";
        public static readonly string CLAIM_PROCESSED_REVERSAL_FOR_DENIED = "REVDEN";
        public static readonly string CLAIM_PROCESSED_ZERO_AMOUNT = "ZEROAMT";
        public static readonly string CLAIM_PROCESSED_DUPLICATE_CLAIM = "DUP";
        public static readonly string CLAIM_PROCESSED_INVALID_PLAN = "INVPLAN";
        public static readonly string CLAIM_PROCESSED_MISSING_PARTICIPANT = "NOPART";
        public static readonly string CLAIM_PROCESSED_MERGED = "MERGED";
        public static readonly string CLAIM_PROCESSED_HANDLED = "HANDLED";

        public static readonly string CLAIM_PROCESSED_INVGRP = "INVGRP";
        public static readonly string CLAIM_PROCESSED_NOT_COVERED = "NOTCOV";
        public static readonly string CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM = "NEG";
        public static readonly string CLAIM_PROCESSED_EXPENSE_NOT_COVERED = "EXPNOTCOV";
        public static readonly string CLAIM_PROCESSED_PROVIDER_NO_DISCOUNT = "PROVNODISC";
        #endregion Claim Processed Status values


        #region Claim P2PStatus values
        public static readonly string CLAIM_P2PSTATUS_OLD_CLAIMS = "OLD_CLAIMS";
        public static readonly string CLAIM_P2PSTATUS_POSTED = "POSTED";

        public static readonly string CLAIM_P2PSTATUS_PENDING = "PENDING";
        public static readonly string CLAIM_P2PSTATUS_ZERO_AMOUNT = "ZEROAMT";
        public static readonly string CLAIM_P2PSTATUS_NO_MATCH = "NOMATCH";
        public static readonly string CLAIM_P2PSTATUS_DUPLICATE = "DUP";
        public static readonly string CLAIM_P2PSTATUS_VALIDATED = "VALIDATED";

        public static readonly string CLAIM_P2PSTATUS_SENT_TO_TPA_FOR_APPROVAL = "SENTTOTPA";
        public static readonly string CLAIM_P2PSTATUS_TPA_APPROVED = "TPAAPPROVED";
        public static readonly string CLAIM_P2PSTATUS_INVALID_PROVIDER = "INVPROV";
        public static readonly string CLAIM_P2PSTATUS_VALID_PROVIDER = "VALPROV";
        public static readonly string CLAIM_P2PSTATUS_CAN_BE_INVOICED = "CANBEINVOICED";
        public static readonly string CLAIM_P2PSTATUS_NO_PROVIDER_FAX = "NOPROVFAX";
        public static readonly string CLAIM_P2PSTATUS_INVOICE_GENERATED = "INVOICEGENERATED";

        public static readonly string CLAIM_P2PSTATUS_INVOICED = "INVOICED";

        public static readonly string CLAIM_P2PSTATUS_RECONCILED = "RECONCILED";
        public static readonly string CLAIM_P2PSTATUS_CARD_ISSUED = "CARDISSUED";
        public static readonly string CLAIM_P2PSTATUS_PAYMENT_COLLECTED = "PAYMENTCOLLECTED";
        public static readonly string CLAIM_P2PSTATUS_PROVIDER_NOTIFIED = "PROVIDERNOTIFIED";
        public static readonly string CLAIM_P2PSTATUS_CANCELED = "CANCELED";

        public static readonly string CLAIM_P2PSTATUS_SUCCESS = "SUCCESS";
        public static readonly string CLAIM_P2PSTATUS_ERROR = "ERROR";
        public static readonly string CLAIM_P2PSTATUS_CLAIM_NOT_READY = "CLAIMNOTREADY";


        #endregion Claim P2PStatus values


        #region Provider Processed Status values
        public static readonly string PROVIDER_STATUS_NOTIFIED = "NOTIFIED";
        #endregion Provider Processed Status values


        #region Output Claim File Type
        public static readonly string OUTPUT_CLAIM_FILE_TYPE_AUTOMATED = "Automated";
        public static readonly string OUTPUT_CLAIM_FILE_TYPE_MANUAL= "Manual";

        public static readonly string OUTPUT_CLAIM_FILE_SUBTYPE_NEW = "New";
        public static readonly string OUTPUT_CLAIM_FILE_SUBTYPE_ADJUSTMENT= "Adjustment";
        public static readonly string OUTPUT_CLAIM_FILE_SUBTYPE_BPS = "BPS";
        public static readonly string OUTPUT_CLAIM_FILE_SUBTYPE_DCS = "DCS";
        public static readonly string OUTPUT_CLAIM_FILE_SUBTYPE_ELIGIBILITY = "Eligibility";
        public static readonly string OUTPUT_CLAIM_FILE_SUBTYPE_LEGACY = "LEGACY";
        #endregion Output Claim File Type


        #region Claim Notes  
        public static readonly string CLAIM_NOTES_FOR_NOHISTORY = "No History";
        public static readonly string CLAIM_NOTES_FOR_OTHERPR = "Has other patient responsibility";
        #endregion Claim Notes


        #region Claim Indicators
        public static readonly string CLAIM_INDICATOR_FOR_ORPHAN = "O";
        public static readonly string CLAIM_INDICATOR_AMOUNT_NEGATIVE = "-";
        #endregion Claim Indicators


        #region Xml Claim Nodes
        public static readonly string XML_CLAIM_NODE_SERVICE_DATE_START = "ServiceDateStart";
        public static readonly string XML_CLAIM_NODE_SERVICE_DATE_END = "ServiceDateEnd";

        public static readonly string XML_CLAIM_ROOT_NODE = "COCClaims";
        public static readonly string XML_CLAIM_CHILD_NODE = "COCClaim";
        public static readonly string XML_CLAIM_SERVICE_RECORD_COUNT_NODE = "ServiceRecordCount";
        public static readonly string XML_CLAIM_TOTAL_AMOUNT_NODE = "TotalAmount";

        public static readonly string XML_CLAIM_SERVICE_RECORD = "ServiceRecord";
        public static readonly string XML_CLAIM_SERVICE_RECORDS = "ServiceRecords";


        #endregion Xml Claim Nodes


        #region Xpath
        public static readonly string XPATH_TO_SERVICE_RECORD_COUNT = "/COCClaims/ServiceRecordCount";
        public static readonly string XPATH_TO_TOTAL_AMOUNT = "/COCClaims/TotalAmount";
        public static readonly string XPATH_TO_CROSSOVER_DATE = "/COCClaims/COCClaim/ClaimRecords/ClaimRecord/ServiceRecords/ServiceRecord/ReimbursementDate";

        #endregion Xpath  


        #region Target System
        public static readonly string TARGET_SYSTEM_BPS = "BPS";
        public static readonly string TARGET_SYSTEM_POWERPLUS = "PP";
        public static readonly string TARGET_SYSTEM_LIGHTHOUSE_1 = "LH1";
        public static readonly string TARGET_SYSTEM_DCS= "DCS";
        public static readonly string TARGET_SYSTEM_LEGACY = "LEGACY";
        public static readonly string TARGET_SYSTEM_ALEGEUS = "ALG";
        #endregion Target System


        #region dictionary keys
        public static readonly string KEY_ROOT_NODE = "RootNodeName";
        public static readonly string KEY_CHILD_NODE = "ChildNodeName";
        public static readonly string KEY_SERVICE_RECORD_COUNT_NODE = "ServiceRecordCountNodeName";
        public static readonly string KEY_TOTAL_AMOUNT_NODE = "TotalAmountNodeName";


        #endregion dictionary keys


        #region ExpenseBucketCoverage value
        public static readonly int BIT_MASK_EXPENSE_COPAY = 1;
        public static readonly int BIT_MASK_EXPENSE_DEDUCTIBLE = 2;
        public static readonly int BIT_MASK_EXPENSE_COINS = 4;
        #endregion ExpenseBucketCoverage value



        #region ExpenseBuckets
        public static readonly string EXPENSE_BUCKET_COPAY = "COPAY";
        public static readonly string EXPENSE_BUCKET_DEDUCTIBLE = "DEDUCTIBLE";
        public static readonly string EXPENSE_BUCKET_COINS = "COINS";
        #endregion ExpenseBuckets

        #region sql parameters
        public static readonly string SQL_PARAMETER_ROW_COUNT = "rowCount";

        public static readonly string SQL_PARAMETER_TPA_ID = "tpaId";
        public static readonly string SQL_PARAMETER_CARRIER_ID = "carrierId";
        public static readonly string SQL_PARAMETER_SERVICE_TYPE = "serviceType";
        public static readonly string SQL_PARAMETER_EIN = "ein";
        public static readonly string SQL_PARAMETER_CLAIM_ID = "claimId";
        public static readonly string SQL_PARAMETER_MEMBER_ID = "memberId";
        public static readonly string SQL_PARAMETER_CLAIM_NUMBER = "claimNumber";
        public static readonly string SQL_PARAMETER_PAYER_ID = "payerId";
        public static readonly string SQL_PARAMETER_INVOICE_ID = "invoiceId";
        public static readonly string SQL_PARAMETER_INVOICE_LINE_ID = "invoiceLineId";
        public static readonly string SQL_PARAMETER_PAYMENT_ID = "paymentId";
        public static readonly string SQL_PARAMETER_FAX_ID = "faxId";
        public static readonly string SQL_PARAMETER_PROVIDER_ID = "providerId";
        public static readonly string SQL_PARAMETER_MAP_ID = "mapId";
        public static readonly string SQL_PARAMETER_TRANSACTION_ID = "transactionId";
        public static readonly string SQL_PARAMETER_CONSOLIDATED_CLAIM_ID = "consolidatedClaimId";
        public static readonly string SQL_PARAMETER_TAX_ID = "taxId";
        public static readonly string SQL_PARAMETER_PARTICIPANT_SSN = "participantSSN";
        public static readonly string SQL_PARAMETER_PATIENT_SSN = "patientSSN";
        public static readonly string SQL_PARAMETER_GROUP_ID = "GroupId";


        public static readonly string SQL_PARAMETER_YEAR = "year";
        public static readonly string SQL_PARAMETER_DATE = "date";
        public static readonly string SQL_PARAMETER_DATE_START = "startDate";
        public static readonly string SQL_PARAMETER_DATE_END = "endDate";
        public static readonly string SQL_PARAMETER_DATE_COLUMN_NAME = "dateColumnName";
        public static readonly string SQL_PARAMETER_FILE_NAME = "fileName";
        public static readonly string SQL_PARAMETER_FLAG = "flag";
        public static readonly string SQL_PARAMETER_FLAG_TYPE = "flagType";
        public static readonly string SQL_PARAMETER_ORDER_BY = "orderBy";
        public static readonly string SQL_PARAMETER_FILTER_TYPE = "filterType";
        public static readonly string SQL_PARAMETER_NAME = "name";
        public static readonly string SQL_PARAMETER_TYPE = "type";
        public static readonly string SQL_PARAMETER_STATUS_CURRENT = "currentStatus";
        public static readonly string SQL_PARAMETER_STATUS_NEW = "newStatus";
        public static readonly string SQL_PARAMETER_STATUS = "status";
        public static readonly string SQL_PARAMETER_STATUS_CODE = "statusCode";
        public static readonly string SQL_PARAMETER_AMOUNT = "amount";
        public static readonly string SQL_PARAMETER_NO_OF_DAYS = "noOfDays";
        public static readonly string SQL_PARAMETER_COUNT = "count";
        public static readonly string SQL_PARAMETER_APPLIES_TO = "appliesTo";
        public static readonly string SQL_PARAMETER_PROGRAM = "program";


        public static readonly string SQL_PARAMETER_WEEKS_TO_GO_BACK_IN_HISTORY = "weeksToGoBackInHistory";
        public static readonly string SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY = "monthsToGoBackInHistory";
        public static readonly string SQL_PARAMETER_NO_OF_DAYS_OF_HISTORY = "noOfDaysOfHistory";
        public static readonly string SQL_PARAMETER_BASELINE_CROSSOVER_DATE = "baselineCrossoverDate";
        public static readonly string SQL_PARAMETER_BASELINE_SERVICE_DATE = "baselineServiceDate";
        public static readonly string SQL_PARAMETER_TARGET_SYSTEM = "targetSystem";
        public static readonly string SQL_PARAMETER_MERTCHANT_LOG_ID = "merchantLogId";
        public static readonly string SQL_PARAMETER_MERTCHANT_CODE = "merchantCode";
        public static readonly string SQL_PARAMETER_REFERENCE_NUMBER = "referenceNumber";
        public static readonly string SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH = "noOfInitialCharactersForFirstNameMatch";
        public static readonly string SQL_PARAMETER_VENDOR_TRANSACTION_ID = "vendortransactionId";
        public static readonly string SQL_PARAMETER_VENDOR_TRANSACTION_PARENT_ID = "vendorParentTransactionId";
        public static readonly string SQL_PARAMETER_ENCRYPTED_LIST_OF_UNKNOWN_SSN = "listOfEncryptedCommaSeparatedUnknownSSNs";
        public static readonly string SQL_PARAMETER_LIST_OF_CARRIERIDS = "listOfCarrierIds";

        public static readonly string SQL_PARAMETER_CARD_NUMBER = "cardNumber";
        public static readonly string SQL_PARAMETER_SECURITY_CODE = "securityCode";
        public static readonly string SQL_PARAMETER_DATE_EXPIRATION = "exipirationDate";
        public static readonly string SQL_PARAMETER_PIN = "emailPIN";
        public static readonly string SQL_PARAMETER_DATE_ISSUED = "issueDate";
        public static readonly string SQL_PARAMETER_REQUEST_ID = "requestId";
        public static readonly string SQL_PARAMETER_SERVER_NAME = "serverName";
        public static readonly string SQL_PARAMETER_TAX_ID_WITH_ZIP = "taxIdWithZip";
        public static readonly string SQL_PARAMETER_BIT_MASK = "bitMask";

        public static readonly string SQL_PARAMETER_CYCLE_NAME = "CycleName";
        public static readonly string SQL_PARAMETER_CYCLE_STATE = "CycleState";

        public static readonly string SQL_PARAMETER_ID = "Id";

        #endregion sql parameters



        #region EmployerRule column values
        public static readonly string EMPLOYER_RULE_VALUE_YES = "Y";
        #endregion EmployerRule column values

        #region Feed Status Values
        public static readonly string FEED_STATUS_EMPTY = "EMPTY";
        public static readonly string FEED_STATUS_ALLERRORS= "ALLERRORS";
        public static readonly string FEED_STATUS_PROCESSED = "Y";
        public static readonly string FEED_STATUS_SOMEERRORS = "SOMEERRORS";

        #endregion
    }
}

