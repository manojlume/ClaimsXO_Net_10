
namespace CXCSubstantiationDataExtractor
{
    public static class Constants
    {

        #region  TABLE NAMES
        public const string TBL_CLAIM = "ClaimsData";
        public const string TBL_DASHBOARD = "DashboardData";
        public const string TBL_EMPLOYER_REPORT = "EmployerReportData";
        public const string TBL_EMPLOYER_MATCHING_REPORT = "EmployerMatchingReportData";
        public const string TBL_FEEDS = "FeedsData";
        public const string TBL_FLAG = "FlagData";
        public const string TBL_OPERATION_STATE_DATA = "OperationStateData";
        public const string TBL_TRANSACTION = "TransactionsData";
        public const string TBL_SUBSTANTIATED_TRANSACTION = "SubstantiatedTransactionsData";
        public const string TBL_WORKFLOW_IDS_IN_PROGRESS = "WorkflowIdsInProgress";
        public const string TBL_CHECKSUM = "ChecksumData";
        public const string TBL_WORKFLOW_STATE = "WorkflowState";
        public const string TBL_WORKFLOW_MAX_ID_INSERTED = "WorkflowMaxIdInserted";
        public const string TBL_CLAIMS_AUD_RPT_FEEDS = "ClaimsAuditReportFeedsData";
        public const string TBL_CLAIMS_AUD_RPT_CLMS_TO_BE_REVIEWED = "ClaimsAuditReportClaimsToBeReviewedData";
        public const string TBL_TRANSACTIONS_AUD_RPT_FEEDS = "TransactionsAuditReportFeedsData";
        public const string TBL_TRANSACTIONS_AUD_RPT_SUMMARY = "TransactionsAuditReportSummaryData";
        public const string TBL_CARRIER = "CarrierData";

        public const string SOURCE_TBL_CONSOLIDATED_CLAIM = "ConsolidatedClaim";
        public const string SOURCE_TBL_CLAIM = "Claim";
        public const string SOURCE_TBL_TRANSACTION = "DebitcardTransaction";
        public const string SOURCE_TBL_SUBSTANTIATED_TRANSACTION = "SubstantiatedTransaction";
        #endregion TABLE NAMES

        #region  COLUMN NAMES

        public static readonly string DBCOLUMN_ID = "Id";
        public static readonly string DBCOLUMN_TPA_ID = "TPAId";
        public static readonly string DBCOLUMN_CARRIER_ID = "CarrierId";
        public static readonly string DBCOLUMN_LAST_EXTRACT_DATE_TIME = "LastExtractDateTime";
        public static readonly string DBCOLUMN_LAST_EXTRACT_STATUS = "lastExtractStatus";
        public static readonly string DBCOLUMN_ENTITY_NAME = "EntityName";
        public static readonly string DBCOLUMN_CXC_ID = "CXCId";

        public static readonly string DBCOLUMN_MIN_ID = "MinId";
        public static readonly string DBCOLUMN_MAX_ID = "MaxId";

        #endregion

        #region FLAGS
        public static readonly string FLAG_TYPE_MANUAL = "Manual";
        public static readonly string FLAG_TYPE_Filtered = "Filtered";
        #endregion FLAGS

        #region SQL PARAMETERS
        public static readonly string SQL_PARAMETER_LAST_EXTRACT_DATE_TIME = "lastExtractDateTime";
        public static readonly string SQL_PARAMETER_SOURCE_TABLE = "sourceTable";
        public static readonly string SQL_PARAMETER_ENTITY_NAME = "entityName";
        public static readonly string SQL_PARAMETER_TPA_ID = "tpaId";
        public static readonly string SQL_PARAMETER_START_ID = "startId";
        public static readonly string SQL_PARAMETER_END_ID = "endId";
        public static readonly string SQL_PARAMETER_FLAG_TYPE = "type";
        public static readonly string SQL_PARAMETER_FLAG_APPLIES_TO = "appliesTo";
        public static readonly string SQL_PARAMETER_YEAR = "Year";
        public static readonly string SQL_PARAMETER_OPERATION_NAME = "operationName";
        public static readonly string SQL_PARAMETER_STATE = "state";

        #endregion SQL PARAMETERS

        #region CONFIG

        public static readonly string CONFIG_TRANSACTIONS_RETRIEVAL_BATCH_SIZE = "TransactionsRetrievalBatchSize";
        public static readonly string CONFIG_SUBSTANTIATED_TRANSACTIONS_RETRIEVAL_BATCH_SIZE = "SubstantiatedTransactionsRetrievalBatchSize";
        public static readonly string CONFIG_CLAIMS_RETRIEVAL_BATCH_SIZE = "ClaimsRetrievalBatchSize";
        public static readonly string CONFIG_NO_OF_ITERATIONS_TO_BE_EXECUTED_BEFORE_UPDATESTATS_EXECUTION = "NoOfIterationsToBeExecutedBeforeUpdateStatsExecution";
        public static readonly string CONFIG_NO_OF_HOURS_TO_BE_LAPSED_BEFORE_TABLE_IS_REEXTRACTED = "NoOfHoursToBeLapsedBeforeTableIsReExtracted";
        public static readonly string CONFIG_CREATE_TARGET_DB_INDEXES = "CreateTargetDBIndexes";
        public static readonly string CONFIG_DELETE_TARGET_DB_INDEXES = "DeleteTargetDBIndexes";
        public static readonly string CONFIG_KEY_DEFAULT_TO_ADDRESS = "DefaultToAddress";
        public static readonly string CONFIG_KEY_ENV = "Env";
        public static readonly string CONFIG_KEY_SOLUTION_NAME = "SolutionName";
        public static readonly string CONFIG_CONTINUE_TO_EXTRACT_NEXT_ENTITY_IF_CLAIMS_COUNT_NOT_MATCH = "ContinueToExtractNextEntityIfClaimsCountNotMatch";
        public static readonly string CONFIG_DELETE_TARGET_INDEXES_SCRIPT_FILE_NAME = "DeleteTargetIndexesScriptFileName";
        public static readonly string CONFIG_CREATE_TARGET_INDEXES_SCRIPT_FILE_NAME = "CreateTargetIndexesScriptFileName";
        public static readonly string CONFIG_UPDATE_STATS_SCRIPT_FILE_NAME = "UpdateStatsScriptFileName";
        #endregion

        #region DataType
        public static readonly string DATATYPENAME_INT32 = "System.Int32";
        #endregion

        #region AuditReport related
        public static readonly string AUDIT_REPORT_CLAIMS_COUNT = "Claims Count";
        public static readonly string AUDIT_REPORT_TRANSACTIONS_COUNT = "Transactions Count";
        public static readonly string AUDIT_REPORT_SUBSTANTIATED_TRANSACTIONS_COUNT = "Substantiated Transactions Count";
        public static readonly string AUDIT_REPORT_FEEDS_COUNT = "Feeds Count";
        public static readonly string AUDIT_REPORT_EMPLOYER_REPORT_COUNT = "Employer Report Count";
        public static readonly string AUDIT_REPORT_EMPLOYER_MATCHING_REPORT_COUNT = "Employer Matching Report Count";

        public static readonly string TRANSACTION_AUDIT_REPORT_CATEGORY_FILTERED = "FILTERED";
        public static readonly string TRANSACTION_AUDIT_REPORT_CATEGORY_CXC_SUBSTANTIATED = "CXCSUBSTANT";
        public static readonly string TRANSACTION_AUDIT_REPORT_CATEGORY_TPA_SUBSTANTIATED = "TPASUBSTANT";
        public static readonly string TRANSACTION_AUDIT_REPORT_CATEGORY_COULD_NOT_MATCH = "NOMATCH";
        public static readonly string TRANSACTION_AUDIT_REPORT_CATEGORY_NO_CLAIMS_TO_MATCH = "NOCLAIMS";

        #endregion

        #region MISC
        public const string RPT_CLAIMS_AUDIT_REPORT = "ClaimsAuditReportData";
        public const string RPT_TRANSACTION_AUDIT_REPORT = "TransactionsAuditReportData";
        public static readonly string TPAID_CXC = "CXC";
        public static readonly string FLAGS_APPLIES_TO_CONSOLIDATED_CLAIM = "ConsolidatedClaim";
        public static readonly string FLAGS_APPLIES_TO_TRANSACTION = "Transaction";
        public static readonly string PLACEHOLDER_AUDIT_REPORT_DATE = "AUDITREPORTDATE";
        public static readonly string PLACEHOLDER_TPAID = "TPAID";
        public static readonly string KEY_MIN_ID = "MinId";
        public static readonly string KEY_MAX_ID = "MaxId";
        public static readonly string CXC_SUBSTANTIATION_FILE_GEN_OPERATION_NAME = "Generate CXC Substantiation File";
        public static readonly string OPERATION_STATE_COMPLETED = "Completed";
        #endregion
    }
}


