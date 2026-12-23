
namespace CXCCore
{
    public static class CoreConstants
    {
        public static readonly string filePathBackslash = "\\";

        #region Date & Date Time format
        public static readonly string DATE_FORMAT_YEAR_FIRST_WITH_HYPHEN = "yyyy-MM-dd";
        public static readonly string DATE_FORMAT_MONTH_FIRST_WITH_HYPHEN = "MM-dd-yyyy";
        public static readonly string DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN = "yyyy-MM-dd-HH-mm-ss";
        public static readonly string DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN_2 = "yyyy-MM-dd HH:mm:ss";
        public static readonly string DATETIME_FORMAT_YEAR_FIRST = "yyyyMMdd-HH_mm_ss";
        public static readonly string DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH = "MM/dd/yy";
        public static readonly string DATE_FORMAT_FOUR_DIGIT_YEAR_LAST_WITH_SLASH = "MM/dd/yyyy";
        public static readonly string DATETIME_FORMAT_YEAR_FIRST2 = "yyyyMMdd-HHmmss";
        public static readonly string DATETIME_FORMAT_YEAR_FIRST3 = "yyyyMMddHHmmss";


        public static readonly string DATE_FORMAT_YEAR_FIRST = "yyyyMMdd";
        public static readonly string DATE_FORMAT_YEAR_LAST = "MMddyyyy";
        public static readonly string DATE_FORMAT_YEAR_FIRST_WITH_MONTH_NAME = "yyyyMMMdd";
        #endregion Date & Date Time format


        #region Placeholders
        public static readonly string PLACEHOLDER_CURRENT_DATE = "CURRENTDATE";
        public static readonly string PLACEHOLDER_CURRENT_DATETIME = "CURRENTDATETIME";
        public static readonly string PLACEHOLDER_AUDIT_REPORT_DATE = "AUDITREPORTDATE";
        public static readonly string PLACEHOLDER_TPAID = "TPAID";
        public static readonly string PLACEHOLDER_CARRIERID = "CARRIERID";
        public static readonly string PLACEHOLDER_EIN = "EIN";
        public static readonly string PLACEHOLDER_PROGRAM = "PROGRAM";
        #endregion Placeholders


        #region Core Parameters
        public static readonly string PARAM_ARCHIVE_PATH = "Archive";

        public static readonly string PARAM_CATEGORY_PATH = "Path";
        public static readonly string PARAM_NAME_SQLS_PATH = "Sqls";
        public static readonly string PARAM_NAME_LAYOUT_PATH= "Layout";


        public static readonly string PARAM_CATEGORY_SETTING = "Setting";
        public static readonly string PARAM_NAME_ENV_NAME = "EnvName";
        public static readonly string PARAM_NAME_SOLUTION_NAME = "SolutionName";

        public static readonly string PARAM_NAME_ROOT_FOLDER_FOR_PATH_IN_DB = "RootFolderForPathInDB";
        public static readonly string PARAM_NAME_PATH_IN_DB_IS_RELATIVE = "PathInDBIsRelative";
        public static readonly string PARAM_NAME_SUB_FOLDER_TO_PUSH_AUTOMATED_FILES_ON_NUMBERS_MISMATCH = "SubFolderToPushAutomatedFilesToOnNumbersMismatch";



        public static readonly string PARAM_CATEGORY_FTP = "Ftp";
        public static readonly string PARAM_CATEGORY_STAGING = "Staging";
        public static readonly string PARAM_CATEGORY_ARCHIVE = "Archive";

        public static readonly string PARAM_MAX_NO_OF_ITEMS_IN_BATCH_UPDATE = "MaxNoOfItemsInBatchUpdate";

        #endregion


        #region File Type
        public static readonly string FILE_EXTN_XML = "*.xml";
        public static readonly string FILE_EXTN_CSV = "*.csv";
        public static readonly string FILE_EXTN_PSV = "*.psv";
        public static readonly string FILE_EXTN_TXT = "*.txt";
        public static readonly string FILE_EXTN_XLS = "*.xls";
        public static readonly string FILE_EXTN_XLSX = "*.xlsx";
        public static readonly string FILE_EXTN_PRN = "*.prn";
        public static readonly string FILE_EXTN_ZIP = "*.zip";
        public static readonly string FILE_EXTN_MBI = "*.mbi";
        #endregion File Type


        #region Feed Type
        public static readonly string FEED_TYPE_CLAIM = "Claim";
        public static readonly string FEED_TYPE_ELIGIBILITY = "Eligibility";
        public static readonly string FEED_TYPE_APPROVED_AMOUNT = "ApprovedAmount";
        public static readonly string FEED_TYPE_TRANSACTION = "Transaction";
        public static readonly string FEED_TYPE_TPA_FINALIZED_CLAIM = "FinalizedClaim";
        public static readonly string FEED_TYPE_TPA_FINALIZED_TRANSACTION = "FinalizedTransaction";

        #endregion Feed Type


        #region Hashtable Keys
        public static readonly string KEY_HEADER_ROW = "HEADER_ROW";
        public static readonly string KEY_TRAILER_ROW = "TRAILER_ROW";
        #endregion Hashtable Keys


        #region Table Names In DB
        public static readonly string TABLE_NAME_FEED = "Feed";
        #endregion Table Names In DB


        #region Column Names In DB
        public static readonly string DBCOLUMN_FILE_TYPE_ID = "FileTypeId";
        public static readonly string DBCOLUMN_FILE_INSTANCE_ID = "FileInstanceId";
        public static readonly string DBCOLUMN_SOURCE_FILE_NAME = "XOFileName";

        public static readonly string DBCOLUMN_PAYOR_ID = "PayorId";
        public static readonly string DBCOLUMN_PATIENT_ID = "PatientId";
        public static readonly string DBCOLUMN_PATIENT_SSN = "PatientSSN";
        public static readonly string DBCOLUMN_PATIENT_FIRST_NAME = "PatientFirstName";
        public static readonly string DBCOLUMN_PATIENT_MIDDLE_NAME = "PatientMiddleName";
        public static readonly string DBCOLUMN_PATIENT_LAST_NAME = "PatientLastName";
        public static readonly string DBCOLUMN_PATIENT_DEPENDENCY_CODE = "DependencyCode";
        public static readonly string DBCOLUMN_PATIENT_SUFFIX="PatientSuffix";
        public static readonly string DBCOLUMN_PATIENT_DOB = "PatientDOB";

        public static readonly string DBCOLUMN_SUBSCRIBER_ID = "SubscriberId";
        public static readonly string DBCOLUMN_MEMBER_ID = "MemberId";
        public static readonly string DBCOLUMN_MEMBER_SSN = "MemberSSN";

        public static readonly string DBCOLUMN_REIMBURSEMENT_TYPE = "ReimbursementType";
        public static readonly string DBCOLUMN_ORIGINAL_REIMBURSEMENT_TYPE = "OrgReimbursementType";
        public static readonly string DBCOLUMN_SERVICE_FROM = "ServiceFrom";
        public static readonly string DBCOLUMN_SERVICE_TO = "ServiceTo";
        public static readonly string DBCOLUMN_SERVICE_TYPE = "ServiceType";

        public static readonly string DBCOLUMN_CLAIM_NUMBER = "ClaimNumber";
        public static readonly string DBCOLUMN_CLAIM_RECORD_NUMBER = "ClaimRecordNum";
        public static readonly string DBCOLUMN_SERVICE_RECORD_NUM = "ServiceRecordNum";
        public static readonly string DBCOLUMN_CLAIM_ADJ_NUMBER = "AdjClaimNumber";
        public static readonly string DBCOLUMN_HAS_DUMMY_CLAIM_LINE_NUMBER = "HasDummyClaimLineNumber";

        public static readonly string DBCOLUMN_CHANNEL = "Channel";
        public static readonly string DBCOLUMN_TPA_PARTICIPANT_ID = "TPAParticipantId";
        public static readonly string DBCOLUMN_TPA_ID = "TPAId";
        public static readonly string DBCOLUMN_CARRIER_ID = "CarrierId";

        public static readonly string DBCOLUMN_PROVIDER_ID = "ProviderId";
        public static readonly string DBCOLUMN_PROVIDER_NAME = "ProviderName";
        public static readonly string DBCOLUMN_PROVIDER_FIRST_NAME = "ProviderFirstName";
        public static readonly string DBCOLUMN_PROVIDER_LAST_NAME = "ProviderLastName";
        public static readonly string DBCOLUMN_PROVIDER_ADDRESS_1 = "ProviderAddress1";
        public static readonly string DBCOLUMN_PROVIDER_ADDRESS_2 = "ProviderAddress2";
        public static readonly string DBCOLUMN_PROVIDER_CITY = "ProviderCity";
        public static readonly string DBCOLUMN_PROVIDER_STATE = "ProviderState";
        public static readonly string DBCOLUMN_PROVIDER_ZIP = "ProviderZip";
        public static readonly string DBCOLUMN_PROVIDER = "Provider";
        public static readonly string DBCOLUMN_PROVIDER_NUMBER="ProviderNum";


        public static readonly string DBCOLUMN_DISALLOWED_REASON_CODE = "DisallowedReasonCode";
        public static readonly string DBCOLUMN_NOTES = "Notes";
        public static readonly string DBCOLUMN_CLAIM_RECEIPT_TYPE = "ClaimReceiptType";
        public static readonly string DBCOLUMN_LOB = "LOB";


        public static readonly string DBCOLUMN_COPAY = "CoPay";
        public static readonly string DBCOLUMN_COINS = "CoIns";
        public static readonly string DBCOLUMN_DEDUCTIBLE = "Deductible";
        public static readonly string DBCOLUMN_NOT_COVERED = "NotCovered";
        public static readonly string DBCOLUMN_OVER_AND_BEYOND = "OverBeyond";
        public static readonly string DBCOLUMN_TOTAL_PATIENT_LIABILITY = "TotalPatientLiability";
        public static readonly string DBCOLUMN_OTHERPR = "OtherPR";
        public static readonly string DBCOLUMN_AMOUNT_CHARGED = "AmtCharged";
        public static readonly string DBCOLUMN_AMOUNT_PAID = "AmtPaid";
        public static readonly string DBCOLUMN_AMOUNT_ALLOWED = "AmtAllowed";
        public static readonly string DBCOLUMN_REMAINING_AMOUNT = "RemainingAmount";


        public static readonly string DBCOLUMN_OWNER = "Owner";
        public static readonly string DBCOLUMN_PROCESSED = "Processed";
        public static readonly string DBCOLUMN_ID = "Id";
        public static readonly string DBCOLUMN_EIN = "EIN";
        public static readonly string DBCOLUMN_EMPLOYER_CODE = "EmployerCode";
        public static readonly string DBCOLUMN_HAS_EMBEDDED_PLAN = "HasEmbeddedPlan";


        public static readonly string DBCOLUMN_GROUP_ID = "GroupId";
        public static readonly string DBCOLUMN_PLAN_ID = "PlanId";
        public static readonly string DBCOLUMN_DIVISION_ID = "DivisionId";


        public static readonly string DBCOLUMN_TYPE = "Type";
        public static readonly string DBCOLUMN_FILE_NAME = "FileName";

        public static readonly string DBCOLUMN_PROCESSED_DATE = "ProcessedDate";
        public static readonly string DBCOLUMN_CROSSOVER_DATE = "CrossOverDate";

        public static readonly string DBCOLUMN_PROCEDURE_CODE = "ProcedureCode";
        public static readonly string DBCOLUMN_PAY_THE_PROVIDER = "PayTheProvider";
        public static readonly string DBCOLUMN_P2P_STATUS = "P2PStatus";
        public static readonly string DBCOLUMN_PAYEE = "Payee";
        public static readonly string DBCOLUMN_ADJUSTMENT_TYPE = "AdjustmentType";
        public static readonly string DBCOLUMN_PROGRAM = "Program";
        public static readonly string DBCOLUMN_QME = "QME";
        public static readonly string DBCOLUMN_QME_CODE = "QMECode";

        public static readonly string DBCOLUMN_LOCATION = "Location";
        public static readonly string DBCOLUMN_IN_NETWORK = "InNetwork";
        public static readonly string DBCOLUMN_DEPENDENCY_CODE = "DependencyCode";

        public static readonly string DBCOLUMN_PARTICIPANT_ID = "ParticipantId";
        public static readonly string DBCOLUMN_PARTICIPANT_PARTIAL_ID = "ParticipantPartialId";
        public static readonly string DBCOLUMN_START_DATE = "StartDate";
        public static readonly string DBCOLUMN_END_DATE = "EndDate";
        public static readonly string DBCOLUMN_RUN_OUT_DATE = "RunOutDate";
        public static readonly string DBCOLUMN_ACCOUNT = "Account";
        public static readonly string DBCOLUMN_AUTO_REIMBURSEMENT_INDICATOR = "AutoReimbursementInd";


        public static readonly string DBCOLUMN_MINIMUM_CHARGE = "MinimumCharge";
        public static readonly string DBCOLUMN_RATE_PER_PARTICIPANT = "RatePerParticipant";
        public static readonly string DBCOLUMN_PACKAGE = "Package";


        public static readonly string DBCOLUMN_TRACKING_DATE = "TrackingDate";
        public static readonly string DBCOLUMN_PARTICIPANT_COUNT = "ParticipantCount";
        public static readonly string DBCOLUMN_INVOICE_DATE = "InvoiceDate";
        public static readonly string DBCOLUMN_INVOICE_NUMBER = "InvoiceNumber";
        public static readonly string DBCOLUMN_PAYMENT_DUE_DATE = "PaymentDueDate";
        public static readonly string DBCOLUMN_PAYMENT_DATE = "PaymentDate";
        public static readonly string DBCOLUMN_STATUS = "Status";

        public static readonly string DBCOLUMN_NAME = "Name";

        public static readonly string DBCOLUMN_CYCLE_END_POINT = "CycleEndPoint";

        public static readonly string DBCOLUMN_USER_DEFINED_1 = "UserDefined1";
        public static readonly string DBCOLUMN_USER_DEFINED_2 = "UserDefined2";
        public static readonly string DBCOLUMN_USER_DEFINED_3 = "UserDefined3";
        public static readonly string DBCOLUMN_USER_DEFINED_4 = "UserDefined4";
        public static readonly string DBCOLUMN_USER_DEFINED_5 = "UserDefined5";
        public static readonly string DBCOLUMN_USER_DEFINED_6 = "UserDefined6";
        public static readonly string DBCOLUMN_USER_DEFINED_7 = "UserDefined7";
        public static readonly string DBCOLUMN_USER_DEFINED_8 = "UserDefined8";
        public static readonly string DBCOLUMN_USER_DEFINED_9 = "UserDefined9";
        public static readonly string DBCOLUMN_TPA_SUBSCRIBER_ID = "TPASubscriberId";
        public static readonly string DBCOLUMN_FIRST_NAME = "FirstName";
        public static readonly string DBCOLUMN_LAST_NAME = "LastName";
        public static readonly string DBCOLUMN_MIDDLE_NAME = "MiddleName";
        public static readonly string DBCOLUMN_LAST_UPDATED_DATE = "LastUpdatedDate";
        public static readonly string DBCOLUMN_LAST_UPDATED_DATE_TIME = "LastUpdatedDateTime";
        public static readonly string DBCOLUMN_TPA_CODE = "TPACode";
        public static readonly string DBCOLUMN_EMPLOYER_NAME = "EmployerName";

        public static readonly string DBCOLUMN_EMPLOYEE_FIRST_NAME = "EmployeeFirstName";
        public static readonly string DBCOLUMN_EMPLOYEE_MIDDLE_NAME = "EmployeeMiddleName";
        public static readonly string DBCOLUMN_EMPLOYEE_LAST_NAME = "EmployeeLastName";
		
		public static readonly string DBCOLUMN_IS_SENSITIVE = "IsSensitive";

        public static readonly string DBCOLUMN_TARGET_SYSTEM = "TargetSystem";
        public static readonly string DBCOLUMN_SOURCE_FILE_DATE = "SourceFileDate";
        public static readonly string DBCOLUMN_SOURCE_CLAIM_NUMBER = "SourceClaimNumber";
        public static readonly string DBCOLUMN_SOURCE_HAS_DUMMY_CLAIM_LINE_NUMBER = "HasDummyClaimLineNumber";
        public static readonly string DBCOLUMN_RENDERING_PROVIDER_FIRST_NAME = "RenderingProviderFirstName";
        public static readonly string DBCOLUMN_RENDERING_PROVIDER_LAST_NAME = "RenderingProviderLastName";

        public static readonly string DBCOLUMN_SERVICE_CODE = "ServiceCode";
        public static readonly string DBCOLUMN_REIMBURSEMENT_DATE = "ReimbursementDate";
        public static readonly string DBCOLUMN_TOTAL_PATIENT_LIABILITY_ZD = "TotalPatientLiabilityZD";
        public static readonly string DBCOLUMN_CACHE_PARTICIPANT_ID = "CacheParticipantId";
        public static readonly string DBCOLUMN_SERVICE_TYPE_CODE = "ServiceTypeCode";
        public static readonly string DBCOLUMN_TYPE_OF_SERVICE = "TypeOfService";
        public static readonly string DBCOLUMN_REMAINING_AMOUNT_UPDATE_DATE = "RemAmtUpdate";


        public static readonly string DBCOLUMN_LEGACY_ID = "LegacyId";
        public static readonly string DBCOLUMN_SENDER_ID = "SenderId";

        public static readonly string DBCOLUMN_PATTERN = "Pattern";
        public static readonly string DBCOLUMN_DAY_OF_WEEK = "DayOfWeek";
        public static readonly string DBCOLUMN_DAY_OF_MONTH = "DayOfMonth";
        public static readonly string DBCOLUMN_WEEK_FLAG = "WeekFlag";


        public static readonly string DBCOLUMN_DESC = "Desc";
        public static readonly string DBCOLUMN_ON = "On";
        public static readonly string DBCOLUMN_AT = "At";
        public static readonly string DBCOLUMN_COMMAND = "Command";
        public static readonly string DBCOLUMN_ENABLED = "Enabled";


        public static readonly string DBCOLUMN_DESC_FREQUENCY_TYPE = "freq_type";
        public static readonly string DBCOLUMN_DESC_FREQUENCY_INTERVAL = "freq_interval";
        public static readonly string DBCOLUMN_DESC_FREQUENCY_RELATIVE_INTERVAL = "freq_relative_interval";
        public static readonly string DBCOLUMN_DESC_FREQUENCY_RECURRENCE_FACTOR = "freq_recurrence_factor";


        public static readonly string DBCOLUMN_PLAN_NAME = "PlanName";
        public static readonly string DBCOLUMN_PPDB_NUMBER = "PPDBNumber";
        public static readonly string DBCOLUMN_HAS_COINSURANCE = "HasCoinsurance";
        public static readonly string DBCOLUMN_PLAN_BASED_ON_COINSURANCE = "PlanIsBasedOnCoinsurance";
        public static readonly string DBCOLUMN_BASED_ON_DIVISION = "PlanIsBasedOnDivision";
        public static readonly string DBCOLUMN_BASED_ON_COPAY = "PlanIsBasedOnCopay";
        public static readonly string DBCOLUMN_HAS_DEDUCTIBLE = "HasDeductible";
        public static readonly string DBCOLUMN_HAS_MEDICAL_COPAY = "HasMedCopay";
        public static readonly string DBCOLUMN_HAS_PHARMA_COPAY = "HasPharmaCopay";
        public static readonly string DBCOLUMN_SSN_EMBEDDED = "SSNIsEmbedded";
        public static readonly string DBCOLUMN_COPAY_REDUCTION_AMOUNT = "CopayReductionAmount";
        public static readonly string DBCOLUMN_HAS_PHARMACY_FILE = "HasPharmacyFile";


        public static readonly string DBCOLUMN_COVERAGE_TYPE = "CoverageType";
        public static readonly string DBCOLUMN_FILTER_TYPE = "FilterType";
        public static readonly string DBCOLUMN_IS_STATIC = "IsStatic";

        public static readonly string DBCOLUMN_RECORD_TYPE= "RecordType";
        public static readonly string DBCOLUMN_PERSON_NUMBER = "PersonNumber";

        public static readonly string DBCOLUMN_SUBSCRIBER_SSN = "SubscriberSSN";

        public static readonly string DBCOLUMN_SUBSCRIBER_FIRST_NAME = "SubscriberFirstName";
        public static readonly string DBCOLUMN_SUBSCRIBER_LAST_NAME = "SubscriberLastName";
        public static readonly string DBCOLUMN_SUBSCRIBER_MIDDLE_NAME = "SubscriberMiddleName";
        public static readonly string DBCOLUMN_SUBSCRIBER_EMPLOYMENT_DATE = "SubscriberEmploymentDate";
        public static readonly string DBCOLUMN_SUBSCRIBER_RETIREMENT_DATE = "SubscriberRetirementDate";

        public static readonly string DBCOLUMN_MEMBER_FIRST_NAME = "MemberFirstName";
        public static readonly string DBCOLUMN_MEMBER_MIDDLE_NAME = "MemberMiddleName";
        public static readonly string DBCOLUMN_MEMBER_LAST_NAME = "MemberLastName";
        public static readonly string DBCOLUMN_MEMBER_DATE_OF_BIRTH = "MemberDateOfBirth";
        public static readonly string DBCOLUMN_MEMBER_MARITAL_STATUS="MemberMaritalStatus";
        public static readonly string DBCOLUMN_MEMBER_SEX="MemberSex";
        public static readonly string DBCOLUMN_RELATIONSHIP_CODE="RelationshipCode";
        public static readonly string DBCOLUMN_MEMBER_PHONE_NUMBER = "MemberPhoneNumber";

        public static readonly string DBCOLUMN_MAILING_ADDRESS_1="MailingAddress1";
        public static readonly string DBCOLUMN_MAILING_ADDRESS_2="MailingAddress2";
        public static readonly string DBCOLUMN_MAILING_CITY="MailingCity";
        public static readonly string DBCOLUMN_MAILING_STATE="MailingState";
        public static readonly string DBCOLUMN_MAILING_ZIP="MailingZip";

        public static readonly string DBCOLUMN_RESIDENCE_ADDRESS_1="ResidenceAddress1";
        public static readonly string DBCOLUMN_RESIDENCE_ADDRESS_2="ResidenceAddress2";
        public static readonly string DBCOLUMN_RESIDENCE_CITY="ResidenceCity";
        public static readonly string DBCOLUMN_RESIDENCE_STATE="ResidenceState";
        public static readonly string DBCOLUMN_RESIDENCE_ZIP="ResidenceZip";


        public static readonly string DBCOLUMN_PAYEE_SSN="PayeeSSN";
        public static readonly string DBCOLUMN_PAYEE_FIRST_NAME="PayeeFirstName";
        public static readonly string DBCOLUMN_PAYEE_LAST_NAME="PayeeLastName";


        public static readonly string DBCOLUMN_BRANCH_ID="BranchId";
        public static readonly string DBCOLUMN_BENEFIT_ID="BenefitId";
        public static readonly string DBCOLUMN_CATEGORY_ID="CategoryId";


        public static readonly string DBCOLUMN_PLAN_TYPE="PlanType";
        public static readonly string DBCOLUMN_PLAN_START_DATE="PlanStartDate";
        public static readonly string DBCOLUMN_PLAN_END_DATE = "PlanEndDate";
		public static readonly string DBCOLUMN_PLAN_PERIOD = "PlanPeriod";


        public static readonly string DBCOLUMN_BENEFIT_EFFECTIVE_DATE="BenefitEffectiveDate";
        public static readonly string DBCOLUMN_BENEFIT_TERMINATION_DATE="BenefitTermDate";
        public static readonly string DBCOLUMN_BENEFIT_TERMINATION_REASON_CODE="BenefitTermReasonCode";

        public static readonly string DBCOLUMN_COVERAGE_CODE="CoverageCode";

        public static readonly string DBCOLUMN_VERSION_INDICATOR="VersionIndicator";
        public static readonly string DBCOLUMN_PAYEE_INDICATOR="PayeeIndicator";
        public static readonly string DBCOLUMN_STATUS_INDICATOR="StatusIndicator";
        public static readonly string DBCOLUMN_INELIGIBLE_INDICATOR="IneligibleIndicator";
        public static readonly string DBCOLUMN_ENTITLEMENT_INDICATOR="EntitlementIndicator";

        public static readonly string DBCOLUMN_PROVIDER_TAX_ID = "ProviderTaxId";

        public static readonly string DBCOLUMN_FAX_ID = "FaxId";
        public static readonly string DBCOLUMN_TRANSACTION_ID = "TransactionId";
        public static readonly string DBCOLUMN_STATUS_CODE = "StatusCode";

        public static readonly string DBCOLUMN_TPA_APPROVAL_ID = "TPAApprovalId";

        public static readonly string DBCOLUMN_SERVICE_LINE_NUMBER = "ServiceLineNumber";
        public static readonly string DBCOLUMN_TPA_REFERENCE_NUMBER = "TPAReferenceNumber";
        public static readonly string DBCOLUMN_XO_CLAIM_ID = "XOClaimId";
        public static readonly string DBCOLUMN_TPA_APPROVAL_DATE = "ApprovalDate";
        public static readonly string DBCOLUMN_AMT_SUBMITTED = "SubmittedAmt";
        public static readonly string DBCOLUMN_AMT_APPROVED_BY_TPA = "TPAApprovedAmt";
        public static readonly string DBCOLUMN_AMT_APPROVED_BY_TPA_IN_TOTAL = "TotalTPAApprovedAmt";
        public static readonly string DBCOLUMN_AMT_DENIED = "DeniedAmt";

        public static readonly string DBCOLUMN_AMT_DISCOUNT = "DiscountAmt";
        public static readonly string DBCOLUMN_AMT_AFTER_DISCOUNT = "AfterDiscountAmt";
        public static readonly string DBCOLUMN_AMT_FULL_APPROVED = "FullApprovedAmt";
        public static readonly string DBCOLUMN_AMT_PENDING = "PendingAmt";
        public static readonly string DBCOLUMN_AMT_PATIENT_RESPONSIBILITY = "PatientResponsibilityAmt";



        public static readonly string DBCOLUMN_NOTE = "Note";
        public static readonly string DBCOLUMN_LAST_PROCESSED_DATE = "LastProcessedDate";
        public static readonly string DBCOLUMN_PARTICIPANT_FIRST_NAME = "ParticipantFirstName";
        public static readonly string DBCOLUMN_PARTICIPANT_MIDDLE_NAME = "ParticipantMiddleName";
        public static readonly string DBCOLUMN_PARTICIPANT_MIDDLE_INITIAL = "ParticipantMiddleInitial";
        public static readonly string DBCOLUMN_PARTICIPANT_LAST_NAME = "ParticipantLastName";
        public static readonly string DBCOLUMN_RECIPIENT_NAME = "RecipientName";
        public static readonly string DBCOLUMN_EXPENSE_CATEGORY = "ExpenseCategory";
        public static readonly string DBCOLUMN_EXPENSE_TYPE = "ExpenseType";
        public static readonly string DBCOLUMN_IMPORT_FILE_NAME = "ImportFileName";
        public static readonly string DBCOLUMN_SERVICE_START_DATE = "ServiceStartDate";
        public static readonly string DBCOLUMN_SERVICE_END_DATE = "ServiceEndDate";

        public static readonly string DBCOLUMN_BILLING_PROVIDER_ID = "BillingProviderId";
        public static readonly string DBCOLUMN_TAX_ID = "TaxId";
        public static readonly string DBCOLUMN_NPI = "NPI";
        public static readonly string DBCOLUMN_MERCHANT_CODE = "MerchantCode";
        public static readonly string DBCOLUMN_ADDRESS_1 = "Address1";
        public static readonly string DBCOLUMN_ADDRESS_2 = "Address2";
        public static readonly string DBCOLUMN_CITY = "City";
        public static readonly string DBCOLUMN_STATE = "State";
        public static readonly string DBCOLUMN_ZIP = "Zip";
        public static readonly string DBCOLUMN_CONTACT_NAME = "ContactName";
        public static readonly string DBCOLUMN_CONTACT_NUMBER = "ContactNumber";
        public static readonly string DBCOLUMN_CONTACT_EMAIL_ID = "ContactEmailId";
        public static readonly string DBCOLUMN_FAX_NUMBER = "FaxNumber";
        public static readonly string DBCOLUMN_IS_AUTO_PAYMENT = "IsAutoPayment";
        public static readonly string DBCOLUMN_IS_ACTIVE = "IsActive";

        public static readonly string DBCOLUMN_PHONE_NUMBER = "PhoneNumber";
        public static readonly string DBCOLUMN_EMAIL_ID = "EmailId";
        public static readonly string DBCOLUMN_WEB_URL = "WebUrl";

        public static readonly string DBCOLUMN_INVOICE_ID = "InvoiceId";
        public static readonly string DBCOLUMN_INVOICE_LINE_ID = "InvoiceLineId";
        public static readonly string DBCOLUMN_AMOUNT = "Amt";
        public static readonly string DBCOLUMN_TOTAL_AMOUNT = "TotalAmt";

        public static readonly string DBCOLUMN_PAYMENT_ID = "PaymentId";
        public static readonly string DBCOLUMN_CARD_NUMBER = "CardNumber";
        public static readonly string DBCOLUMN_CARD_SECURITY_CODE = "CardSecurityCode";
        public static readonly string DBCOLUMN_CARD_ISSUED_DATE = "CardIssuedDate";
        public static readonly string DBCOLUMN_CARD_EXPIRATION_DATE = "CardExpirationDate";
        public static readonly string DBCOLUMN_PAYMENT_AMOUNT = "PaymentAmt";

        public static readonly string DBCOLUMN_P2P_LAST_PROCESSED_DATE = "P2PLastProcessedDate";


        public static readonly string DBCOLUMN_PAYER_ID = "PayerId";
        public static readonly string DBCOLUMN_BANK_NUMBER = "BankNumber";
        public static readonly string DBCOLUMN_COMPANY_NUMBER = "CompanyNumber";
        public static readonly string DBCOLUMN_USER_ID = "UserId";
        public static readonly string DBCOLUMN_PASSWORD = "Password";
        public static readonly string DBCOLUMN_ORGANIZATION_ID = "OrganizationId";
        public static readonly string DBCOLUMN_NO_OF_DAYS_TO_KEEP_CARD_ACTIVE = "NoOfDaysToKeepCardActive";
        public static readonly string DBCOLUMN_APPLIES_TO = "AppliesTo";



        public static readonly string DBCOLUMN_MEDICAL_EMPLOEE_ONLY = "MedEmployeeOnly";
        public static readonly string DBCOLUMN_MEDICAL_COPAY = "MedCopay";
        public static readonly string DBCOLUMN_MEDICAL_DEDUCTIBLE = "MedDeductible";
        public static readonly string DBCOLUMN_MEDICAL_COINS= "MedCoins";
        public static readonly string DBCOLUMN_PHARMA_EMPLOYEE_ONLY = "PharmaEmployeeOnly";
        public static readonly string DBCOLUMN_PHARMA_COPAY = "PharmaCopay";
        public static readonly string DBCOLUMN_PHARMA_DEDUCTIBLE = "PharmaDeductible";
        public static readonly string DBCOLUMN_PHARMA_COINS = "PharmaCoins";
        public static readonly string DBCOLUMN_DENTAL = "Dental";


        public static readonly string DBCOLUMN_ORIGINAL_COPAY = "OrgCopay";
        public static readonly string DBCOLUMN_ORIGINAL_DEDUCTIBLE = "OrgDeductible";
        public static readonly string DBCOLUMN_ORIGINAL_COINS = "OrgCoins";
        public static readonly string DBCOLUMN_EXPENSE_BUCKET_COVERAGE = "ExpenseBucketCoverage";


        public static readonly string DBCOLUMN_SERVICE_DATE = "ServiceDate";
        public static readonly string DBCOLUMN_TRANSACTION_DATE = "TransactionDate";
        public static readonly string DBCOLUMN_IS_SUBSTANTIATED = "IsSubstantiated";
        public static readonly string DBCOLUMN_BALANCE_AMOUNT = "BalanceAmt";
        public static readonly string DBCOLUMN_TPA_PARENT_TRANSACTION_ID = "TPAParentTransactionId";
        public static readonly string DBCOLUMN_TPA_TRANSACTION_ID = "TPATransactionId";
        public static readonly string DBCOLUMN_CONSOLIDATED_CLAIM_ID = "ConsolidatedClaimId";
        public static readonly string DBCOLUMN_IS_DELETED = "IsDeleted";
        public static readonly string DBCOLUMN_CHANNEL_CODE = "ChannelCode";

        public static readonly string DBCOLUMN_MATCHING_RULE = "MatchingRule";

        public static readonly string DBCOLUMN_SUBSTANTIATION_ORDER = "SubstantiationOrder";

        public static readonly string DBCOLUMN_CREATED_DATE = "CreatedDate";
        public static readonly string DBCOLUMN_TPA_PROVIDER_STATUS = "TPAProviderStatus";
        public static readonly string DBCOLUMN_GENERATED_ID = "GeneratedId";

        public static readonly string DBCOLUMN_YEAR = "Year";
        public static readonly string DBCOLUMN_VALUE = "Value";
        public static readonly string DBCOLUMN_IS_LATEST = "IsLatest";
        public static readonly string DBCOLUMN_AS_ON_DATE = "AsOnDate";
        public static readonly string DBCOLUMN_VALUE_TYPE = "ValueType";

        public static readonly string DBCOLUMN_TPA_EMPLOYER_ID = "TPAEmployerId";
        public static readonly string DBCOLUMN_RULE_NAME = "RuleName";
        public static readonly string DBCOLUMN_RULE_VALUE = "RuleValue";
        public static readonly string DBCOLUMN_ORG_GRACE_PERIOD_END_DATE = "OrgGracePeriodEndDate";


        public static readonly string DBCOLUMN_FINALIZED_TPA_TRANSACTION_ID = "FinalizedTPATransactionId";
        public static readonly string DBCOLUMN_FINALIZED_CONSOLIDATED_CLAIM_ID = "FinalizedConsolidatedClaimId";
        public static readonly string DBCOLUMN_FINALIZED_CLAIM_NUMBER = "FinalizedClaimNumber";

        public static readonly string DBCOLUMN_TRANSACTION_AMOUNT = "TransactionAmt";
        public static readonly string DBCOLUMN_CLAIM_BALANCE_AMOUNT = "ClaimBalanceAmt";
        public static readonly string DBCOLUMN_MATCHED_AMOUNT = "MatchedAmt";

        public static readonly string DBCOLUMN_TRANSACTION_STATUS = "TransactionStatus";
        public static readonly string DBCOLUMN_CLAIM_STATUS = "ClaimStatus";

        public static readonly string DBCOLUMN_SUBSTANTIATION_DATE_TIME = "SubstantiationDateTime";
        public static readonly string DBCOLUMN_REVERSAL_DATE_TIME = "ReversalDateTime";
        public static readonly string DBCOLUMN_CXC_SUBSTANTIATED_TRANSACTION_ID = "CXCSubstantiatedTransactionId";

        public static readonly string DBCOLUMN_TPA_STATUS = "TPAStatus";
        public static readonly string DBCOLUMN_ACCOUNT_TYPE = "AccountType";
        public static readonly string DBCOLUMN_DIVISION = "Division";
        public static readonly string DBCOLUMN_SETTLEMENT_DATE = "SettlementDate";
        public static readonly string DBCOLUMN_PATIENT_GENDER = "PatientGender";
        #endregion


        #region Column Names In ResultSet
        public static readonly string DBCOLUMN_COUNT = "Count";
        public static readonly string DBCOLUMN_PARTICIPANT_SSN = "ParticipantSSN";
        public static readonly string DBCOLUMN_PID = "PID";
        public static readonly string DBCOLUMN_GRACE_PERIOD_END_DATE = "GracePeriodEndDate";
        public static readonly string DBCOLUMN_TPACODE = "TPACode";


        public static readonly string DBCOLUMN_SUBTYPE = "SubType";
        public static readonly string DBCOLUMN_ROW_COUNT = "RowCount";
        public static readonly string DBCOLUMN_TOTAL_AMOUNT_1 = "TotalAmount1";
        public static readonly string DBCOLUMN_TOTAL_AMOUNT_2 = "TotalAmount2";

        public static readonly string DBCOLUMN_INCREMENTAL_CODE="Incrementalcode";
        public static readonly string DBCOLUMN_EOB_NUMBER = "EOBNumber";

        public static readonly string DBCOLUMN_METRIC = "Metric";

        #endregion Column Names In ResultSet


        #region Info type
        public static readonly string INFO_CLAIM = "Claim";
        #endregion Info type


        #region Config Nodes

        public static readonly string CONFIG_STATE_INSERT_CLAIM = "CLAIMDB";
        public static readonly string CONFIG_STATE_VALIDATE_CLAIM = "VALIDATE_CLAIM";
        public static readonly string CONFIG_STATE_GENERATE_XOF = "GENERATE_XOF";
        public static readonly string CONFIG_STATE_GENERATE_CLAIM = "GENERATE_CLAIM";
        public static readonly string CONFIG_STATE_PREPARE_TO_REPROCESS_CLAIM = "PREPARE_TO_REPROCESS_CLAIM";
        public static readonly string CONFIG_STATE_CXCAUDIT_REPROCESS = "CXCAUDIT_REPROCESS";
        public static readonly string CONFIG_STATE_MISSING_CLAIM_FEED = "MISSING_CLAIM_FEED";
        public static readonly string CONFIG_STATE_REQUEST_FOR_PAYMENT = "REQUEST_FOR_PAYMENT";
        public static readonly string CONFIG_STATE_GEN_MANUALEMPLOYEE_WITH_NAME_MATCH = "GEN_MANUALEMPLOYEE_WITH_NAME_MATCH";
        public static readonly string CONFIG_STATE_ALERT_FOR_ERROR_FILES = "ALERT_FOR_ERROR_FILES";

        public static readonly string CONFIG_GROUP_SOURCE_INFO = "SOURCE_INFO";
        public static readonly string CONFIG_GROUP_DEFAULT_VALUES = "DEFAULT_VALUES";
        public static readonly string CONFIG_GROUP_TPA_VALUES = "TPA_VALUES";
        public static readonly string CONFIG_GROUP_FLAGS = "FLAGS";
        public static readonly string CONFIG_GROUP_TARGET_INFO = "TARGET_INFO";
        public static readonly string CONFIG_GROUP_FILTER = "FILTER";
        public static readonly string CONFIG_GROUP_LH1_OPTIONS = "LH1_OPTIONS";
        public static readonly string CONFIG_GROUP_EMAIL = "EMAIL";
        public static readonly string CONFIG_GROUP_FTP = "FTP";


        public static readonly string CONFIG_PARAM_TARGET_FILE_NAME="TARGET_FILE_NAME";
        public static readonly string CONFIG_PARAM_TARGET_EDI835_FILE_NAME = "TARGET_EDI835_FILE_NAME";
        public static readonly string CONFIG_PARAM_FOR_DATE = "FOR_DATE";
        public static readonly string CONFIG_PARAM_START_DATE = "START_DATE";
        public static readonly string CONFIG_PARAM_END_DATE = "END_DATE";
        public static readonly string CONFIG_PARAM_TO_ADDR = "TO_ADDR";
        public static readonly string CONFIG_PARAM_CC_ADDR = "CC_ADDR";
        public static readonly string CONFIG_PARAM_BCC_ADDR = "BCC_ADDR";
        public static readonly string CONFIG_PARAM_LIFECYCLE_FOR_PUSHING_AUTOMATED_FILES = "LIFECYCLE_FOR_PUSHING_AUTOMATED_FILES";
        public static readonly string CONFIG_PUT_OUTPUTS_ON_HOLD_ON_MISMATCH = "PUT_OUTPUTS_ON_HOLD_ON_MISMATCH";
        public static readonly string CONFIG_PARAM_DATE_COLUMN = "DATE_COLUMN";
        public static readonly string CONFIG_PARAM_SUBJECT = "SUBJECT";
        public static readonly string CONFIG_PARAM_BODY = "BODY";
        public static readonly string CONFIG_LIST_CARRIER_FEEDS = "LIST_CARRIER_FEEDS";
        public static readonly string CONFIG_SEND_EMAIL_EVEN_IF_NO_CLAIMS_ARE_PROCESSED = "SEND_EMAIL_EVEN_IF_NO_CLAIMS_ARE_PROCESSED";
        public static readonly string CONFIG_PARAM_SEND_EMAIL_EVEN_IF_NO_FEEDS_ARE_PROCESSED = "SEND_EMAIL_EVEN_IF_NO_FEEDS_ARE_PROCESSED";
        public static readonly string CONFIG_PARAM_TPA_LOGO_URL = "TPA_LOGO_URL";
        public static readonly string CONFIG_PARAM_TPA_LOGO_WIDTH = "TPA_LOGO_WIDTH";
        public static readonly string CONFIG_PARAM_TPA_LOGO_HEIGHT = "TPA_LOGO_HEIGHT";
        public static readonly string CONFIG_PARAM_NOTIFICATION_HEADER="NOTIFICATION_HEADER";

        public static readonly string CONFIG_PARAM_ENABLED = "ENABLED";

        public static readonly string CONFIG_PARAM_BASELINE_DATE = "BASELINE_DATE";
        public static readonly string CONFIG_PARAM_BASELINE_SERVICE_DATE = "BASELINE_SERVICE_DATE";
        public static readonly string CONFIG_PARAM_XOFILTER_BASELINE_DATE = "XOFILTER_BASELINE_DATE";
        public static readonly string CONFIG_PARAM_REPROCESS_CLAIM = "REPROCESS_CLAIM";
        public static readonly string CONFIG_PARAM_WEEKS_IN_HISTORY = "WEEKS_IN_HISTORY";
        public static readonly string CONFIG_PARAM_CARRIER = "CARRIER";
        public static readonly string CONFIG_PARAM_EINS = "EINS";
        public static readonly string CONFIG_PARAM_CHANNELS = "CHANNELS";
        public static readonly string CONFIG_PARAM_PROVIDERS = "PROVIDERS";
        public static readonly string CONFIG_PARAM_PROCESSED_FLAGS = "PROCESSED_FLAGS";
        public static readonly string CONFIG_PARAM_DAYS_IN_HISTORY = "DAYS_IN_HISTORY";
        public static readonly string CONFIG_PARAM_CARRIERS = "CARRIERS";
        public static readonly string CONFIG_PARAM_SORT_ORDER = "SORT_ORDER";
        public static readonly string CONFIG_PARAM_PLAN_END_YEAR = "PLAN_END_YEAR";

        public static readonly string CONFIG_PARAM_CLAIM_FILE_EXTENSION = "CLAIM_FILE_EXTENSION";
        public static readonly string CONFIG_PARAM_FILE_EXTENSION = "FILE_EXTENSION";
        public static readonly string CONFIG_PARAM_DATE_FORMAT = "DATE_FORMAT";
        public static readonly string CONFIG_PARAM_HAS_IMPLIED_DECIMAL = "HAS_IMPLIED_DECIMAL";
        public static readonly string CONFIG_PARAM_HAS_CLAIM_NUMBER = "HAS_CLAIM_NUMBER";
        public static readonly string CONFIG_PARAM_USE_DUMMY_CLAIM_LINE_NUMBER = "USE_DUMMY_CLAIM_LINE_NUMBER";
        public static readonly string CONFIG_PARAM_CLAIM_NUMBER_IS_UNIQUE = "CLAIM_NUMBER_IS_UNIQUE";
        public static readonly string CONFIG_PARAM_EIN = "EIN";
        public static readonly string CONFIG_PARAM_SERVICE_TYPE = "SERVICE_TYPE";
        public static readonly string CONFIG_PARAM_REIMBURSEMENT_TYPE = "REIMBURSEMENT_TYPE";
        public static readonly string CONFIG_PARAM_PAY_THE_PROVIDER = "PAY_THE_PROVIDER";
        public static readonly string CONFIG_PARAM_PROCESSED_FLAG = "PROCESSED_FLAG";
        public static readonly string CONFIG_PARAM_PROVIDER_NAME = "PROVIDER_NAME";
        public static readonly string CONFIG_PARAM_LINE_OF_BUSINESS = "LINE_OF_BUSINESS";
        public static readonly string CONFIG_PARAM_FILE_NAME = "FILE_NAME";
        public static readonly string CONFIG_PARAM_EDI835_FILE_NAME = "EDI835_FILE_NAME";
        public static readonly string CONFIG_PARAM_TARGET_SYSTEM = "TARGET_SYSTEM";
        public static readonly string CONFIG_PARAM_TABLE_NAME = "TABLE_NAME";
        public static readonly string CONFIG_PARAM_COLUMN_NAME = "COLUMN_NAME";
        public static readonly string CONFIG_PARAM_COLUMN_VALUE = "COLUMN_VALUE";
        public static readonly string CONFIG_PARAM_SSN_LENGTH = "SSN_LENGTH";
        public static readonly string CONFIG_PARAM_CLAIM_NUMBER_COLUMN_NAME = "CLAIM_NUMBER_COLUMN_NAME";



        public static readonly string CONFIG_PARAM_CHECK_FOR_DUPLICATES = "CHECK_FOR_DUPLICATES";
        public static readonly string CONFIG_PARAM_LOOKUP_TPAPARTICIPANT_ID = "LOOKUP_TPAPARTICIPANT_ID";
        public static readonly string CONFIG_PARAM_HAS_PARTIAL_PAYOR_ID = "HAS_PARTIAL_PAYOR_ID";
        public static readonly string CONFIG_PARAM_SERVICE_LINE_SPLIT_INTO_MULTIPLE_ROWS = "SERVICE_LINE_SPLIT_INTO_MULTIPLE_ROWS";
        public static readonly string CONFIG_PARAM_UPDATE_EIN_BASED_ON_GROUP = "UPDATE_EIN_BASED_ON_GROUP";
        public static readonly string CONFIG_PARAM_UPDATE_SSN_BASED_ON_MEMBERID = "UPDATE_SSN_BASED_ON_MEMBERID";
        public static readonly string CONFIG_PARAM_SET_UNIQUE_SERVICE_LINE_NUMBER = "SET_UNIQUE_SERVICE_LINE_NUMBER";
        public static readonly string CONFIG_PARAM_UPDATE_PROCESSED_FLAGS = "UPDATE_PROCESSED_FLAGS";
        public static readonly string CONFIG_PARAM_SET_PROCESSED_DATE_ONLY = "SET_PROCESSED_DATE_ONLY";
        public static readonly string CONFIG_PARAM_GENERATE_FILE = "GENERATE_FILE";
        public static readonly string CONFIG_PARAM_PERFORM_CLEANUP = "PERFORM_CLEANUP";
        public static readonly string CONFIG_PARAM_LOOKUP_PATIENT_LAST_NAME = "LOOKUP_PATIENT_LAST_NAME";
        public static readonly string CONFIG_PARAM_REVERSE_GROUP_MAP = "REVERSE_GROUP_MAP";
        public static readonly string CONFIG_PARAM_CONTINUE_TO_NEXT_FEED_ON_CUSTOM_ERROR = "CONTINUE_TO_NEXT_FEED_ON_CUSTOM_ERROR";
        public static readonly string CONFIG_PARAM_ZERO_PREFIX_SSN_FROM_LENGTH_ONWARDS = "ZERO_PREFIX_SSN_FROM_LENGTH_ONWARDS";
        public static readonly string CONFIG_PARAM_DISCARD_AMOUNT_SPLITS = "DISCARD_AMOUNT_SPLITS";
        public static readonly string CONFIG_PARAM_USE_DUMMY_EIN_IF_EMPTY = "USE_DUMMY_EIN_IF_EMPTY";


        public static readonly string CONFIG_PARAM_FILE_FORMAT = "FORMAT";
        public static readonly string CONFIG_PARAM_FILE_STRUCTURE = "STRUCTURE";
        public static readonly string CONFIG_PARAM_FILE_STYLE = "STYLE";
        public static readonly string CONFIG_PARAM_TARGET_XO_FILE = "TARGET_XO_FILE";
        public static readonly string CONFIG_PARAM_FIELD_DELIMITER = "DELIMITER";
        public static readonly string CONFIG_PARAM_DATETIME_FORMAT_IN_FILENAME = "DATETIME_FORMAT_IN_FILENAME";


        public static readonly string CONFIG_PARAM_SEND_EMAIL_ALERT_FOR_DUPLICATE_PARTICIPANTS = "SEND_EMAIL_ALERT_FOR_DUPLICATE_PARTICIPANTS";


        public static readonly string CONFIG_PARAM_DO_CLEANUP = "DO_CLEANUP";
        public static readonly string CONFIG_PARAM_ERROR_FOLDER_RELATIVE = "ERROR_FOLDER_RELATIVE";
        public static readonly string CONFIG_PARAM_MAX_ATTEMPTS_ALLOWED = "MAX_ATTEMPTS_ALLOWED";
        public static readonly string CONFIG_PARAM_DELAY_BEFORE_NEXT_ATTEMPT_IN_SECONDS = "DELAY_BEFORE_NEXT_ATTEMPT_IN_SECONDS";



        public static readonly string CONFIG_PARAM_LH1_ADMIN_ALIAS = "ADMIN_ALIAS";
        public static readonly string CONFIG_PARAM_LH1_ACTION_CODE = "ACTION_CODE";
        public static readonly string CONFIG_PARAM_LH1_STATUS = "STATUS";
        public static readonly string CONFIG_PARAM_LH1_CLAIM_SET_PAID_DATE = "SET_PAID_DATE";

        public static readonly string CONFIG_PARAM_LH1_EXPENSE_CATEGORY_MEDICAL = "EXPENSE_CATEGORY_MEDICAL";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_CATEGORY_OTHER_MEDICAL = "EXPENSE_CATEGORY_OTHER_MEDICAL";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_CATEGORY_PHARMA = "EXPENSE_CATEGORY_PHARMA";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_CATEGORY_DENTAL = "EXPENSE_CATEGORY_DENTAL";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_CATEGORY_VISION = "EXPENSE_CATEGORY_VISION";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_CATEGORY_MEDICARE = "EXPENSE_CATEGORY_MEDICARE";

        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_OTHER_MEDICAL_COPAY = "EXPENSE_TYPE_OTHER_MEDICAL_COPAY";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_OTHER_MEDICAL_DEDUCTIBLE = "EXPENSE_TYPE_OTHER_MEDICAL_DEDUCTIBLE";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_OTHER_MEDICAL_COINS = "EXPENSE_TYPE_OTHER_MEDICAL_COINS";
       

        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_COPAY = "EXPENSE_TYPE_MEDICAL_COPAY";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_DEDUCTIBLE = "EXPENSE_TYPE_MEDICAL_DEDUCTIBLE";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_COINS = "EXPENSE_TYPE_MEDICAL_COINS";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_TPL = "EXPENSE_TYPE_MEDICAL_TPL";

        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_COPAY = "EXPENSE_TYPE_PHARMA_COPAY";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_DEDUCTIBLE = "EXPENSE_TYPE_PHARMA_DEDUCTIBLE";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_COINS = "EXPENSE_TYPE_PHARMA_COINS";
        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_TPL  = "EXPENSE_TYPE_PHARMA_TPL";

        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_DENTAL_TPL  = "EXPENSE_TYPE_DENTAL_TPL";

        public static readonly string CONFIG_PARAM_LH1_EXPENSE_TYPE_VISION_TPL = "EXPENSE_TYPE_VISION_TPL";

        public static readonly string CONFIG_PARAM_IS_DELTA_FILE = "IS_DELTA_FILE";
        public static readonly string CONFIG_PARAM_HAS_DEPENDANTS = "HAS_DEPENDANTS";
        public static readonly string CONFIG_PARAM_FIELD_NAME_DEPENDANT_TYPE = "DEPENDANT_TYPE_FIELD_NAME";
        public static readonly string CONFIG_PARAM_SUBSCRIBER_TYPE_CODE = "SUBSCRIBER_TYPE_CODE";
        public static readonly string CONFIG_PARAM_FIELD_NAME_INCREMENTAL_CODE = "INCREMENTAL_CODE_FIELD_NAME";
        public static readonly string CONFIG_PARAM_INCREMENTAL_CODE_FOR_ADD = "INCREMENTAL_CODE_FOR_ADD";
        public static readonly string CONFIG_PARAM_INCREMENTAL_CODE_FOR_UPDATE = "INCREMENTAL_CODE_FOR_UPDATE";

        public static readonly string CONFIG_PARAM_VIA_FTP = "VIA_FTP";
        public static readonly string CONFIG_PARAM_HOST_NAME = "HOST_NAME";
        public static readonly string CONFIG_PARAM_PORT = "PORT";
        public static readonly string CONFIG_PARAM_USER_ID = "USER_ID";
        public static readonly string CONFIG_PARAM_PASSWORD = "PASSWORD";
        public static readonly string CONFIG_PARAM_RETRY_ATTEMPTS = "RETRY_ATTEMPTS";
        public static readonly string CONFIG_PARAM_FOLDER_DELIMITER = "FOLDER_DELIMITER";

        public static readonly string CONFIG_PARAM_TARGET_FOLDER_OVERRIDE="TARGET_FOLDER_OVERRRIDE";

        public static readonly string CONFIG_PARAM_DATA_TYPE = "DATA_TYPE";
        public static readonly string CONFIG_PARAM_CREATE_DUMMY_CARD = "CREATE_DUMMY_CARD";
        public static readonly string CONFIG_STATE_SEND_PAYMENT_NOTIFICATION = "SEND_PAYMENT_NOTIFICATION";
        public static readonly string CONFIG_PARAM_SEND_EMAIL_TO_TPA = "SEND_EMAIL_TO_TPA";
        public static readonly string CONFIG_PARAM_SEND_FAX_TO_PROVIDER = "SEND_FAX_TO_PROVIDER";

        public static readonly string CONFIG_PARAM_INCLUDE_NOTE_DETAILS = "INCLUDE_NOTE_DETAILS";
        public static readonly string CONFIG_PARAM_ALERT_TPA = "ALERT_TPA";
        public static readonly string CONFIG_PARAM_SEND = "SEND";
        public static readonly string CONFIG_PARAM_REMOVE_SPECIAL_CHARS_IN_EMPLOYER_NAME = "REMOVE_SPECIAL_CHARS_IN_EMPLOYER_NAME";
        public static readonly string CONFIG_PARAM_REMOVE_ACRONYMS_IN_EMPLOYER_NAME = "REMOVE_ACRONYMS_IN_EMPLOYER_NAME";
        public static readonly string CONFIG_PARAM_RETAIN_ACRONYMS_FOR_EMPLOYERS = "RETAIN_ACRONYMS_FOR_EMPLOYERS";

        public static readonly string CONFIG_PARAM_MOCK_ACCOUNT_TYPES = "MOCK_ACCOUNT_TYPES";

        #endregion Config Nodes


        #region Error Files
        public const string ERROR_FILE_SUFFIX_ERROR_LINES = "_ErrorLines";
        public const string ERROR_FILE_SUFFIX_ERROR = "_ERROR";

        #endregion Error Files

        #region Error Messages
        public static readonly string MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE = "TPA ID not specified in LifeCycle";
        public static readonly string MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE = "Carrier ID not specified in LifeCycle";
        public static readonly string MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE = "Map Type not specified in LifeCycle";
        public static readonly string MSG_LAYOUTFILE_NOT_SPECIFIED_IN_LIFECYCLE = "Layout File not specified in LifeCycle";
        public static readonly string MSG_EXECUTOR_NOT_SPECIFIED_IN_CONFIG = "Executor not specified in Config";
        public static readonly string MSG_INVALID_ASSEMBLY_NAME_SPECIFICATION = "Invalid assembly name specification";
        public static readonly string MSG_UNABLE_TO_LOAD_ASSEMBLY = "Unable to load assembly";
        public static readonly string MSG_NO_CLAIMS_TO_PROCESS = "Did not find any claims to process";
        public static readonly string MSG_NO_DATA_TO_PROCESS = "Did not find any data to process";
        public static readonly string MSG_NO_CLAIMS_DO_NOT_MATCH = "No. of Claims retreived and No. of Claims in the generated xml do not match";
        public static readonly string MSG_MISSING_CONFIG_PARAMS = "Some of the required config params are not set";
        public static readonly string MSG_NO_OF_CLAIMS_FOR_RESET_DOES_NOT_MATCH = "No. of Processed Claims to be reset does not match with the number of input claims";
        public static readonly string MSG_ERROR_FAXING = "Unable to send Fax";
        public static readonly string MSG_ERROR_QUERYING_FAX = "Unable to query Fax Status";
        public static readonly string MSG_MISSING_EIN_IN_CLAIM = "EIN is missing in Claim";

        #endregion Error Messages


        #region Xml declarations
        public static readonly string XML_VERSION_1="1.0";
        public static readonly string XML_ENCODING_UTF_8 = "UTF-8";
        #endregion Xml declarations


        #region XOFilter Nodes
        public static readonly string XML_XOFILTER_EIN = "EIN";
        public static readonly string XML_XOFILTER_PAYORID = "ParticipantId";
        public static readonly string XML_XOFILTER_PARTICIPANT_PARTIAL_ID = "ParticipantPartialId";
        public static readonly string XML_XOFILTER_TPAPARTICIPANTID = "TPAParticipantId";

        public static readonly string XML_XOFILTER_EMPLOYEE_FIRST_NAME = "FirstName";
        public static readonly string XML_XOFILTER_EMPLOYEE_LAST_NAME = "LastName";
        public static readonly string XML_XOFILTER_EMPLOYEE_MIDDLE_INITIAL = "MiddleInitial";




        #endregion XOFilter Nodes


        #region Indicators
        public static readonly string CLIENT_INDICATOR_FOR_PAYTHEPROVIDER_YES = "Y";
        public static readonly string CLIENT_INDICATOR_FOR_PAYTHEPROVIDER_NO = "N";

        public static readonly string CLIENT_INDICATOR_IN_DB_FOR_PAYTHEPROVIDER_YES = "1";
        public static readonly string CLIENT_INDICATOR_IN_DB_FOR_PAYTHEPROVIDER_NO = "0";

        public static readonly int CXC_INDICATOR_JOB_ENABLED_YES = 1;
        public static readonly int CXC_INDICATOR_JOB_ENABLED_NO = 0;

        public static readonly int SQL_INDICATOR_JOB_ENABLED_YES = 1;
        #endregion Indicators


        #region Provider Status Values
        public static readonly string PROVIDER_STATUS_EXISTING = "EXISTING";
        public static readonly string PROVIDER_STATUS_PENDING = "PENDING";
        public static readonly string PROVIDER_STATUS_NOTAX_ID = "NOTAXID";
        #endregion Provider Status Values


        #region Flag Applies To
        public static readonly string FLAG_APPLIES_TO_CLAIM = "Claim";
        public static readonly string FLAG_APPLIES_TO_CONSOLIDATED_CLAIM = "ConsolidatedClaim";
        public static readonly string FLAG_APPLIES_TO_TRANSACTION = "Transaction";
        public static readonly string FLAG_APPLIES_TO_SUBSTANTIATED_TRANSACTION = "SubstantiatedTrans";
        #endregion Flag Applies To


        #region Flag Types
        public static readonly string FLAG_TYPE_FILTERED = "Filtered";
        public static readonly string FLAG_TYPE_MANUAL = "Manual";
        public static readonly string FLAG_TYPE_PENDING = "Pending";
        public static readonly string FLAG_TYPE_COMPLETE = "Complete";
        #endregion Flag Types


        #region MetricNames
        public static readonly string METRIC_NAME_TOTAL_FILTERED_TRANSACTIONS = "TotalFilteredTransactions";
        public static readonly string METRIC_NAME_TOTAL_SUBSTANTIATED_TRANSACTIONS = "TotalSubstantiatedTransactions";
        public static readonly string METRIC_NAME_TOTAL_TRANSACTIONS_WITH_NO_CLAIMS = "TotalTransactionsWithNoClaims";
        public static readonly string METRIC_NAME_TOTAL_TRANSACTIONS = "TotalTransactions";
        public static readonly string METRIC_NAME_TOTAL_PARTICIPANTS = "TotalParticipants";
        public static readonly string METRIC_NAME_TOTAL_CLAIMS = "TotalClaims";
        public static readonly string METRIC_NAME_TOTAL_TPA_EMPLOYERS = "TotalTPAEmployers";
        public static readonly string METRIC_NAME_TOTAL_CARRIER_EMPLOYERS = "TotalCarrierEmployers";
        public static readonly string METRIC_NAME_TOTAL_CLAIM_AMOUNT = "TotalClaimAmount";
        public static readonly string METRIC_NAME_TOTAL_VALID_CLAIM_AMOUNT = "TotalValidClaimAmount";
        public static readonly string METRIC_NAME_TOTAL_TRANSACTION_AMOUNT = "TotalTransactionAmount";
        public static readonly string METRIC_NAME_TOTAL_FILTERED_TRANSACTION_AMOUNT = "TotalFilteredTransactionAmount";
        public static readonly string METRIC_NAME_TOTAL_TRANSACTIONS_WITH_NO_CLAIMS_AMOUNT = "TotalNoClaimsTransactionAmount";
        public static readonly string METRIC_NAME_TOTAL_SUBSTANTIATED_TRANSACTIONS_AMOUNT = "TotalSubstantiatedTransactionAmount";
        public static readonly string METRIC_NAME_TOTAL_YET_TO_BE_SUBSTANTIATED_TRANSACTIONS_AMOUNT = "TotalYetToSubstantiatedTransactionAmount";

        #endregion


        #region MetricType
        public static readonly string METRIC_TYPE_DASHBOARD = "DASHBOARD";
        #endregion


        #region miscellaneous
        public static readonly string TABLE_NAME_METRIC = "METRIC";
        public static readonly int METRIC_IS_LATEST_YES = 1;
        public static readonly string METRIC_VALUE_TYPE_INT = "int";
        public static readonly string METRIC_VALUE_TYPE_AMOUNT = "amount";
        #endregion

    }
}


