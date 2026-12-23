using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;

namespace CXCCore.Enterprise.Implementation
{
    public static class DataModelHandler
    {
        private static readonly string TABLE_NAME_CLAIM = "Claim";
        private static readonly string TABLE_NAME_PARTICIPANT = "Participant";
        private static readonly string TABLE_NAME_AUDIT_TRAIL = "AuditTrail";
        private static readonly string TABLE_NAME_CHECK_SUM = "CheckSum";
        private static readonly string TABLE_NAME_CLIENT = "Client";
        private static readonly string TABLE_NAME_CONTROL = "Control";
        private static readonly string TABLE_NAME_MEMBERMAP = "MemberMap";
        private static readonly string TABLE_NAME_JOB = "Job";
        private static readonly string TABLE_NAME_ELIGIBLITY = "ELIGIBILITY";
        private static readonly string TABLE_NAME_FEED = "Feed";
        private static readonly string TABLE_NAME_APPROVAL = "Approval";
        private static readonly string TABLE_NAME_PROVIDER = "Provider";
        private static readonly string TABLE_NAME_PROVIDERMASTER = "ProviderMaster";
        private static readonly string TABLE_NAME_FINALIZED_CLAIM = "FinalizedClaim";
        private static readonly string TABLE_NAME_FINALIZED_TRANSACTION = "FinalizedTransaction";


        private static readonly string TABLE_NAME_DEBIT_CARD_TRANSACTION = "DebitCardTransaction";
        private static readonly string TABLE_NAME_SUBSTANTIATED_TRANSACTION = "SubstantiatedTransaction";
        private static readonly string TABLE_NAME_CONSOLIDATED_CLAIM = "ConsolidatedClaim";
        private static readonly string TABLE_NAME_GROUP_MAP = "GroupMap";
        private static readonly string TABLE_NAME_METRIC = "Metric";
        private static readonly string TABLE_NAME_EMPLOYER_RULE = "EmployerRule";
        private static readonly string TABLE_NAME_REVERSAL_HISTORY = "ReversalHistory";


        private static readonly string DATATYPENAME_STRING = "System.String";
        private static readonly string DATATYPENAME_INT32 = "System.Int32";
        private static readonly string DATATYPENAME_INT64 = "System.Int64";
        private static readonly string DATATYPENAME_DOUBLE = "System.Double";
        private static readonly string DATATYPENAME_DATETIME = "System.DateTime";
        private static readonly string DATATYPENAME_BOOLEAN = "System.Boolean";

        public enum DataColumnType
        {
            STRINGTYPE,
            INT32TYPE,
            INT64TYPE,
            DOUBLETYPE,
            DATETIMETYPE,
            BOOLEAN
        }


        private static IDictionary<DataColumnType, Type> DataColumnTypeList = new Dictionary<DataColumnType, Type>();


        static DataModelHandler()
        {
            DataColumnTypeList.Add(DataColumnType.STRINGTYPE, System.Type.GetType(DATATYPENAME_STRING));
            DataColumnTypeList.Add(DataColumnType.INT32TYPE, System.Type.GetType(DATATYPENAME_INT32));
            DataColumnTypeList.Add(DataColumnType.INT64TYPE, System.Type.GetType(DATATYPENAME_INT64));
            DataColumnTypeList.Add(DataColumnType.DOUBLETYPE, System.Type.GetType(DATATYPENAME_DOUBLE));
            DataColumnTypeList.Add(DataColumnType.DATETIMETYPE, System.Type.GetType(DATATYPENAME_DATETIME));
            DataColumnTypeList.Add(DataColumnType.BOOLEAN, System.Type.GetType(DATATYPENAME_BOOLEAN));
        }


        public static DataTable MakeParticipantTable()
        {
            DataTable dtParticipant = new DataTable(TABLE_NAME_PARTICIPANT);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_PARTICIPANT_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_LEGACY_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_TPA_PARTICIPANT_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_START_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_END_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_ACCOUNT, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_CHANNEL, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_AUTO_REIMBURSEMENT_INDICATOR, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_SENDER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_USER_DEFINED_1, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_USER_DEFINED_2, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_PID, DataColumnType.INT32TYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_RUN_OUT_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_LAST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_MIDDLE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_EMPLOYER_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_GROUP_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_TPACODE, DataColumnType.STRINGTYPE);
            AddColumn(dtParticipant, CoreConstants.DBCOLUMN_PARTICIPANT_PARTIAL_ID, DataColumnType.STRINGTYPE);
            return dtParticipant;
        }


        public static DataTable MakeClaimsTable()
        {
            DataTable dtClaim = new DataTable(TABLE_NAME_CLAIM);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_FILE_TYPE_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_FILE_INSTANCE_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PLAN_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_GROUP_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SUBSCRIBER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SERVICE_FROM, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SERVICE_TO, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SERVICE_CODE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_COPAY, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_COINS, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_NOT_COVERED, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_NOTES, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_TPA_PARTICIPANT_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_SSN, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_LAST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_SUFFIX, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PAYOR_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_QME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_QME_CODE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_LOB, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROGRAM, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROCEDURE_CODE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_AMOUNT_CHARGED, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_AMOUNT_ALLOWED, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_AMOUNT_PAID, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_CITY, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_STATE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_ZIP, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PAY_THE_PROVIDER, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_DISALLOWED_REASON_CODE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY_ZD, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_CACHE_PARTICIPANT_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_REMAINING_AMOUNT, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROCESSED, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_TYPE_OF_SERVICE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_REMAINING_AMOUNT_UPDATE_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_OWNER, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROCESSED_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_DIVISION_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_DEPENDENCY_CODE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_LOCATION, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_IN_NETWORK, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE, DataColumnType.STRINGTYPE);


            AddUserDefinedColumns(dtClaim);

            AddColumn(dtClaim, CoreConstants.DBCOLUMN_OTHERPR, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_USER_DEFINED_9, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtClaim, CoreConstants.DBCOLUMN_TARGET_SYSTEM, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_SOURCE_HAS_DUMMY_CLAIM_LINE_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtClaim, CoreConstants.DBCOLUMN_EMPLOYER_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_ORIGINAL_REIMBURSEMENT_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_DOB, DataColumnType.DATETIMETYPE);

            AddColumn(dtClaim, CoreConstants.DBCOLUMN_P2P_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PAYEE, DataColumnType.STRINGTYPE);

            AddColumn(dtClaim, CoreConstants.DBCOLUMN_P2P_LAST_PROCESSED_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_INVOICE_LINE_ID, DataColumnType.INT64TYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_BILLING_PROVIDER_ID, DataColumnType.INT64TYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_AMT_APPROVED_BY_TPA, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_AMT_APPROVED_BY_TPA_IN_TOTAL, DataColumnType.DOUBLETYPE);


            AddColumn(dtClaim, CoreConstants.DBCOLUMN_ORIGINAL_COPAY, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_ORIGINAL_DEDUCTIBLE, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_ORIGINAL_COINS, DataColumnType.DOUBLETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_EXPENSE_BUCKET_COVERAGE, DataColumnType.INT32TYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_EMPLOYEE_MIDDLE_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtClaim, CoreConstants.DBCOLUMN_IS_SENSITIVE, DataColumnType.BOOLEAN);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_GENDER, DataColumnType.STRINGTYPE);

            return dtClaim;
        }


        public static DataTable MakeMemberMapTable()
        {
            DataTable dtMemberMap = new DataTable(TABLE_NAME_MEMBERMAP);

            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_MEMBER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_MEMBER_SSN, DataColumnType.STRINGTYPE);

            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_LAST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);




            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtMemberMap, CoreConstants.DBCOLUMN_MIDDLE_NAME, DataColumnType.STRINGTYPE);
            return dtMemberMap;
        }



        private static void AddUserDefinedColumns(DataTable dtClaim)
        {
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_USER_DEFINED_1, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_USER_DEFINED_2, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_USER_DEFINED_3, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_USER_DEFINED_4, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_USER_DEFINED_5, DataColumnType.STRINGTYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_USER_DEFINED_6, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_USER_DEFINED_7, DataColumnType.DATETIMETYPE);
            AddColumn(dtClaim, CoreConstants.DBCOLUMN_USER_DEFINED_8, DataColumnType.STRINGTYPE);
        }


        public static void AddColumn(DataTable dtTable, string columnName, DataColumnType type)
        {
            using (DataColumn dcTableColumn = new DataColumn())
            {
                dcTableColumn.DataType = DataColumnTypeList[type];
                dcTableColumn.ColumnName = columnName;
                dtTable.Columns.Add(dcTableColumn);
            }
        }


        public static DataTable MakeAuditTrailTable()
        {

            DataTable dtAuditTrail = new DataTable(TABLE_NAME_AUDIT_TRAIL);
            AddColumn(dtAuditTrail, CoreConstants.DBCOLUMN_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtAuditTrail, CoreConstants.DBCOLUMN_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtAuditTrail, CoreConstants.DBCOLUMN_FILE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtAuditTrail, CoreConstants.DBCOLUMN_PROCESSED_DATE, DataColumnType.STRINGTYPE);
            return dtAuditTrail;

        }


        public static DataTable MakeCheckSumTable()
        {

            DataTable dtCheckSum = new DataTable(TABLE_NAME_CHECK_SUM);

            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_SERVICE_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_SUBTYPE, DataColumnType.STRINGTYPE);

            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_PROCESSED_DATE, DataColumnType.STRINGTYPE);
            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataColumnType.STRINGTYPE);


            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_FILE_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_ROW_COUNT, DataColumnType.INT32TYPE);
            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1, DataColumnType.DOUBLETYPE);
            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_TOTAL_AMOUNT_2, DataColumnType.DOUBLETYPE);
            AddColumn(dtCheckSum, CoreConstants.DBCOLUMN_USER_DEFINED_1, DataColumnType.DOUBLETYPE);

            return dtCheckSum;

        }



        public static DataTable MakeClientTable()
        {

            DataTable dtClient = new DataTable(TABLE_NAME_CLIENT);

            AddColumn(dtClient, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_SERVICE_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_ACCOUNT, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_GROUP_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_PLAN_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_START_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_END_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_RUN_OUT_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_TARGET_SYSTEM, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_PAY_THE_PROVIDER, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_EMPLOYER_CODE, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_PAYEE, DataColumnType.STRINGTYPE);

            AddColumn(dtClient, CoreConstants.DBCOLUMN_MEDICAL_EMPLOEE_ONLY, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_MEDICAL_COPAY, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_MEDICAL_DEDUCTIBLE, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_MEDICAL_COINS, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_PHARMA_EMPLOYEE_ONLY, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_PHARMA_COPAY, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_PHARMA_DEDUCTIBLE, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_PHARMA_COINS, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_DENTAL, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_TPA_STATUS, DataColumnType.STRINGTYPE);


            return dtClient;
        }





        public static DataTable MakeControlTable()
        {
            DataTable dtControl = new DataTable(TABLE_NAME_CONTROL);

            AddColumn(dtControl, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_SERVICE_TYPE, DataColumnType.STRINGTYPE);

            AddColumn(dtControl, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_EMPLOYER_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_DIVISION_ID, DataColumnType.STRINGTYPE);

            AddColumn(dtControl, CoreConstants.DBCOLUMN_PLAN_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_PLAN_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_PPDB_NUMBER, DataColumnType.STRINGTYPE);

            AddColumn(dtControl, CoreConstants.DBCOLUMN_START_DATE, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_RUN_OUT_DATE, DataColumnType.STRINGTYPE);

            AddColumn(dtControl, CoreConstants.DBCOLUMN_HAS_COINSURANCE, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_PLAN_BASED_ON_COINSURANCE, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_BASED_ON_DIVISION, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_BASED_ON_COPAY, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_HAS_DEDUCTIBLE, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_HAS_MEDICAL_COPAY, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_HAS_PHARMA_COPAY, DataColumnType.STRINGTYPE);

            AddColumn(dtControl, CoreConstants.DBCOLUMN_SSN_EMBEDDED, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_COPAY_REDUCTION_AMOUNT, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_PAY_THE_PROVIDER, DataColumnType.STRINGTYPE);
            AddColumn(dtControl, CoreConstants.DBCOLUMN_HAS_PHARMACY_FILE, DataColumnType.STRINGTYPE);

            AddColumn(dtControl, CoreConstants.DBCOLUMN_TARGET_SYSTEM, DataColumnType.STRINGTYPE);

            return dtControl;
        }




        public static DataTable MakeJobTable()
        {

            DataTable dtClient = new DataTable(TABLE_NAME_JOB);


            AddColumn(dtClient, CoreConstants.DBCOLUMN_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_DESC, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_ON, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_AT, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_COMMAND, DataColumnType.STRINGTYPE);
            AddColumn(dtClient, CoreConstants.DBCOLUMN_ENABLED, DataColumnType.STRINGTYPE);

            return dtClient;
        }



        public static DataTable MakeEligibilityTable()
        {
            DataTable dtElig = new DataTable(TABLE_NAME_ELIGIBLITY);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_CHANNEL, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_ACCOUNT, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_COVERAGE_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_IS_STATIC, DataColumnType.STRINGTYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_RECORD_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_PERSON_NUMBER, DataColumnType.INT32TYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_SUBSCRIBER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_SUBSCRIBER_SSN, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_SUBSCRIBER_EMPLOYMENT_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_SUBSCRIBER_RETIREMENT_DATE, DataColumnType.DATETIMETYPE);


            AddColumn(dtElig, CoreConstants.DBCOLUMN_MEMBER_SSN, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MEMBER_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MEMBER_MIDDLE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MEMBER_LAST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MEMBER_DATE_OF_BIRTH, DataColumnType.DATETIMETYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MEMBER_MARITAL_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MEMBER_SEX, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_RELATIONSHIP_CODE, DataColumnType.STRINGTYPE);



            AddColumn(dtElig, CoreConstants.DBCOLUMN_MAILING_ADDRESS_1, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MAILING_ADDRESS_2, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MAILING_CITY, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MAILING_STATE, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MAILING_ZIP, DataColumnType.STRINGTYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_RESIDENCE_ADDRESS_1, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_RESIDENCE_ADDRESS_2, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_RESIDENCE_CITY, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_RESIDENCE_STATE, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_RESIDENCE_ZIP, DataColumnType.STRINGTYPE);


            AddColumn(dtElig, CoreConstants.DBCOLUMN_PAYEE_SSN, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_PAYEE_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_PAYEE_LAST_NAME, DataColumnType.STRINGTYPE);


            AddColumn(dtElig, CoreConstants.DBCOLUMN_GROUP_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_DIVISION_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_BRANCH_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_BENEFIT_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_CATEGORY_ID, DataColumnType.STRINGTYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_PLAN_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_PLAN_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_PLAN_START_DATE, DataColumnType.DATETIMETYPE);


            AddColumn(dtElig, CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_REASON_CODE, DataColumnType.STRINGTYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_COVERAGE_CODE, DataColumnType.STRINGTYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_VERSION_INDICATOR, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_PAYEE_INDICATOR, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_STATUS_INDICATOR, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_INELIGIBLE_INDICATOR, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_ENTITLEMENT_INDICATOR, DataColumnType.STRINGTYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE, DataColumnType.DATETIMETYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_USER_DEFINED_1, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_USER_DEFINED_2, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_USER_DEFINED_3, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_USER_DEFINED_4, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_USER_DEFINED_5, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_USER_DEFINED_6, DataColumnType.DATETIMETYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_USER_DEFINED_7, DataColumnType.DATETIMETYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_FILTER_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_SUBSCRIBER_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_SUBSCRIBER_LAST_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_EMPLOYER_CODE, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_EMPLOYER_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_HAS_EMBEDDED_PLAN, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MEMBER_PHONE_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_EXPENSE_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_MEMBER_ID, DataColumnType.STRINGTYPE);


            AddColumn(dtElig, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_RUN_OUT_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_SUBSCRIBER_MIDDLE_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtElig, CoreConstants.DBCOLUMN_PLAN_END_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_TPA_SUBSCRIBER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE, DataColumnType.DATETIMETYPE);


            AddColumn(dtElig, CoreConstants.DBCOLUMN_TARGET_SYSTEM, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_PLAN_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtElig, CoreConstants.DBCOLUMN_PLAN_PERIOD, DataColumnType.STRINGTYPE);
            

            return dtElig;
        }



        public static DataTable MakeFeedTable()
        {
            DataTable dtFeed = new DataTable(TABLE_NAME_FEED);

            AddColumn(dtFeed, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtFeed, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtFeed, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtFeed, CoreConstants.DBCOLUMN_CHANNEL, DataColumnType.STRINGTYPE);
            AddColumn(dtFeed, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);
            AddColumn(dtFeed, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtFeed, CoreConstants.DBCOLUMN_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtFeed, CoreConstants.DBCOLUMN_NAME, DataColumnType.STRINGTYPE);

            return dtFeed;
        }



        public static DataTable MakeApprovalTable()
        {
            DataTable dtApproval = new DataTable(TABLE_NAME_APPROVAL);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_TPA_APPROVAL_ID, DataColumnType.INT32TYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataColumnType.DATETIMETYPE);


            AddColumn(dtApproval, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_CHANNEL, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);


            AddColumn(dtApproval, CoreConstants.DBCOLUMN_CLAIM_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_SERVICE_LINE_NUMBER, DataColumnType.STRINGTYPE);

            AddColumn(dtApproval, CoreConstants.DBCOLUMN_TPA_REFERENCE_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_XO_CLAIM_ID, DataColumnType.INT32TYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_TPA_APPROVAL_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_AMT_SUBMITTED, DataColumnType.DOUBLETYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_AMT_APPROVED_BY_TPA, DataColumnType.DOUBLETYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_AMT_DENIED, DataColumnType.DOUBLETYPE);

            AddColumn(dtApproval, CoreConstants.DBCOLUMN_NOTE, DataColumnType.STRINGTYPE);

            AddColumn(dtApproval, CoreConstants.DBCOLUMN_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_LAST_PROCESSED_DATE, DataColumnType.DATETIMETYPE);

            AddColumn(dtApproval, CoreConstants.DBCOLUMN_PARTICIPANT_SSN, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_PARTICIPANT_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_PARTICIPANT_MIDDLE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_PARTICIPANT_LAST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_RECIPIENT_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_EXPENSE_CATEGORY, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_EXPENSE_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_IMPORT_FILE_NAME, DataColumnType.STRINGTYPE);


            AddColumn(dtApproval, CoreConstants.DBCOLUMN_AMT_DISCOUNT, DataColumnType.DOUBLETYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_AMT_AFTER_DISCOUNT, DataColumnType.DOUBLETYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_AMT_FULL_APPROVED, DataColumnType.DOUBLETYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_AMT_PENDING, DataColumnType.DOUBLETYPE);
            AddColumn(dtApproval, CoreConstants.DBCOLUMN_AMT_PATIENT_RESPONSIBILITY, DataColumnType.DOUBLETYPE);


            return dtApproval;

        }



        public static DataTable MakeProviderTable()
        {
            DataTable dtProvider = new DataTable(TABLE_NAME_PROVIDER);


            AddColumn(dtProvider, CoreConstants.DBCOLUMN_PROVIDER_ID, DataColumnType.INT32TYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_TAX_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_NPI, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_MERCHANT_CODE, DataColumnType.STRINGTYPE);

            AddColumn(dtProvider, CoreConstants.DBCOLUMN_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_LAST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_ADDRESS_1, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_ADDRESS_2, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_CITY, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_STATE, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_ZIP, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_CONTACT_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_CONTACT_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_CONTACT_EMAIL_ID, DataColumnType.STRINGTYPE);


            AddColumn(dtProvider, CoreConstants.DBCOLUMN_IS_AUTO_PAYMENT, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_IS_ACTIVE, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE, DataColumnType.DATETIMETYPE);


            AddColumn(dtProvider, CoreConstants.DBCOLUMN_FAX_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtProvider, CoreConstants.DBCOLUMN_STATUS, DataColumnType.STRINGTYPE);


            return dtProvider;
        }

        public static DataTable MakeProviderMasterTable()
        {
            DataTable dtProviderMaster = new DataTable(TABLE_NAME_PROVIDERMASTER);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_PROVIDER_ID, DataModelHandler.DataColumnType.INT32TYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_GENERATED_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_TPA_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_ADDRESS_1, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_ADDRESS_2, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_CITY, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_STATE, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_ZIP, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_PHONE_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_TAX_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_TPA_PROVIDER_STATUS, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_STATUS, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_CREATED_DATE, DataModelHandler.DataColumnType.DATETIMETYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE, DataModelHandler.DataColumnType.STRINGTYPE);
            AddColumn(dtProviderMaster, CoreConstants.DBCOLUMN_USER_DEFINED_1, DataModelHandler.DataColumnType.STRINGTYPE);

            return dtProviderMaster;


        }


        public static DataTable MakeDebitCardTransactionTable()
        {

            DataTable dtTransaction = new DataTable(TABLE_NAME_DEBIT_CARD_TRANSACTION);

            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_TPA_PARENT_TRANSACTION_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID, DataColumnType.STRINGTYPE);


            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataColumnType.DATETIMETYPE);

            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_CHANNEL, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_SERVICE_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_TRANSACTION_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_AMOUNT, DataColumnType.DOUBLETYPE);

            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_EMPLOYER_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_PROVIDER_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_PARTICIPANT_SSN, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_PARTICIPANT_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_PARTICIPANT_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_PARTICIPANT_MIDDLE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_PARTICIPANT_LAST_NAME, DataColumnType.STRINGTYPE);


            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_IS_SUBSTANTIATED, DataColumnType.BOOLEAN);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_CHANNEL_CODE, DataColumnType.STRINGTYPE);

            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_TPA_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_ACCOUNT_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_DIVISION, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_USER_DEFINED_1, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_USER_DEFINED_2, DataColumnType.STRINGTYPE);
            AddColumn(dtTransaction, CoreConstants.DBCOLUMN_SETTLEMENT_DATE, DataColumnType.DATETIMETYPE);


            return dtTransaction;
        }



        public static DataTable MakeSubstantiatedTransactionTable()
        {

            DataTable dtSubstantiatedTransaction = new DataTable(TABLE_NAME_SUBSTANTIATED_TRANSACTION);

            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);

            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);

            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_TRANSACTION_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_TPA_PARENT_TRANSACTION_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID, DataColumnType.STRINGTYPE);

            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);// TODO: Is this required
            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_CHANNEL, DataColumnType.STRINGTYPE);
            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);

            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_CONSOLIDATED_CLAIM_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_CLAIM_NUMBER, DataColumnType.STRINGTYPE);

            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_AMOUNT, DataColumnType.DOUBLETYPE);

            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_IS_DELETED, DataColumnType.BOOLEAN);


            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE, DataColumnType.DATETIMETYPE);

            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_MATCHING_RULE, DataColumnType.STRINGTYPE);
            AddColumn(dtSubstantiatedTransaction, CoreConstants.DBCOLUMN_SUBSTANTIATION_ORDER, DataColumnType.INT32TYPE);

            return dtSubstantiatedTransaction;
        }


        public static DataTable MakeConsolidatedClaimTable()
        {
            DataTable dtConsolidatedClaim = new DataTable(TABLE_NAME_CONSOLIDATED_CLAIM);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataColumnType.DATETIMETYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_SERVICE_FROM, DataColumnType.DATETIMETYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_SERVICE_TO, DataColumnType.DATETIMETYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_CHANNEL, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);


            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE, DataColumnType.STRINGTYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_COPAY, DataColumnType.DOUBLETYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE, DataColumnType.DOUBLETYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_COINS, DataColumnType.DOUBLETYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_OTHERPR, DataColumnType.DOUBLETYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_BALANCE_AMOUNT, DataColumnType.DOUBLETYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE, DataColumnType.DATETIMETYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PARTICIPANT_SSN, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PARTICIPANT_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PARTICIPANT_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PARTICIPANT_MIDDLE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PARTICIPANT_LAST_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PATIENT_SSN, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PATIENT_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PATIENT_LAST_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PROVIDER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME, DataColumnType.STRINGTYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PROVIDER_CITY, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_PROVIDER_STATE, DataColumnType.STRINGTYPE);

            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_GROUP_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtConsolidatedClaim, CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER, DataColumnType.STRINGTYPE);
            return dtConsolidatedClaim;
        }



        public static DataTable MakeGroupMapTable()
        {
            DataTable dtGroupMap = new DataTable(TABLE_NAME_GROUP_MAP);

            AddColumn(dtGroupMap, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtGroupMap, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtGroupMap, CoreConstants.DBCOLUMN_GROUP_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtGroupMap, CoreConstants.DBCOLUMN_EIN, DataColumnType.STRINGTYPE);
            return dtGroupMap;
        }

        public static DataTable MakeFinalizedClaimTable()
        {
            DataTable dtFinalizedClaim = new DataTable(TABLE_NAME_FINALIZED_CLAIM);

            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER, DataColumnType.STRINGTYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE_TIME, DataColumnType.DATETIMETYPE);
            return dtFinalizedClaim;
        }


        public static DataTable MakeFinalizedTransactionTable()
        {
            DataTable dtFinalizedClaim = new DataTable(TABLE_NAME_FINALIZED_TRANSACTION);

            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtFinalizedClaim, CoreConstants.DBCOLUMN_LAST_UPDATED_DATE_TIME, DataColumnType.DATETIMETYPE);
            return dtFinalizedClaim;
        }

        public static DataTable MakeTable(String tableName, OrderedDictionary columnNameTypeMap)
        {
            DataTable theNewTable = new DataTable(tableName);

            foreach (string colName in columnNameTypeMap.Keys)
            {
                string colType = columnNameTypeMap[colName].ToString();

                DataColumn newColumn = new DataColumn();
                newColumn.DataType = System.Type.GetType(colType);
                newColumn.ColumnName = colName;
                theNewTable.Columns.Add(newColumn);
            }

            return theNewTable;
        }

        public static DataTable MakeMetricTable()
        {
            DataTable dtMetric = new DataTable(TABLE_NAME_METRIC);

            AddColumn(dtMetric, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtMetric, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtMetric, CoreConstants.DBCOLUMN_TYPE, DataColumnType.STRINGTYPE);
            AddColumn(dtMetric, CoreConstants.DBCOLUMN_YEAR, DataColumnType.STRINGTYPE);
            AddColumn(dtMetric, CoreConstants.DBCOLUMN_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtMetric, CoreConstants.DBCOLUMN_VALUE, DataColumnType.STRINGTYPE);
            AddColumn(dtMetric, CoreConstants.DBCOLUMN_IS_LATEST, DataColumnType.BOOLEAN);
            AddColumn(dtMetric, CoreConstants.DBCOLUMN_AS_ON_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtMetric, CoreConstants.DBCOLUMN_VALUE_TYPE, DataColumnType.STRINGTYPE);

            return dtMetric;
        }

        public static DataTable MakeEmployerRuleTable()
        {
            DataTable dtEmployerRule = new DataTable(TABLE_NAME_EMPLOYER_RULE);

            AddColumn(dtEmployerRule, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtEmployerRule, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtEmployerRule, CoreConstants.DBCOLUMN_TPA_EMPLOYER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtEmployerRule, CoreConstants.DBCOLUMN_EMPLOYER_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtEmployerRule, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataColumnType.DATETIMETYPE);
            AddColumn(dtEmployerRule, CoreConstants.DBCOLUMN_RULE_NAME, DataColumnType.STRINGTYPE);
            AddColumn(dtEmployerRule, CoreConstants.DBCOLUMN_RULE_VALUE, DataColumnType.STRINGTYPE);
            AddColumn(dtEmployerRule, CoreConstants.DBCOLUMN_CARRIER_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtEmployerRule, CoreConstants.DBCOLUMN_PROVIDER_ID, DataColumnType.STRINGTYPE);

            return dtEmployerRule;
        }


        public static DataTable MakeReversalHistoryTable()
        {
            DataTable dtReversalHistory = new DataTable(TABLE_NAME_REVERSAL_HISTORY);

            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_ID, DataColumnType.INT32TYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_TPA_ID, DataColumnType.STRINGTYPE);

            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_FINALIZED_TPA_TRANSACTION_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_FINALIZED_CONSOLIDATED_CLAIM_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_FINALIZED_CLAIM_NUMBER, DataColumnType.STRINGTYPE);

            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_CONSOLIDATED_CLAIM_ID, DataColumnType.STRINGTYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_CLAIM_NUMBER, DataColumnType.STRINGTYPE);


            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_TRANSACTION_AMOUNT, DataColumnType.DOUBLETYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_CLAIM_BALANCE_AMOUNT, DataColumnType.DOUBLETYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_MATCHED_AMOUNT, DataColumnType.DOUBLETYPE);


            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_MATCHING_RULE, DataColumnType.STRINGTYPE);

            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_TRANSACTION_STATUS, DataColumnType.STRINGTYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_CLAIM_STATUS, DataColumnType.STRINGTYPE);

            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_SUBSTANTIATION_DATE_TIME, DataColumnType.DATETIMETYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_REVERSAL_DATE_TIME, DataColumnType.DATETIMETYPE);

            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_CXC_SUBSTANTIATED_TRANSACTION_ID, DataColumnType.INT32TYPE);
            AddColumn(dtReversalHistory, CoreConstants.DBCOLUMN_TRANSACTION_ID, DataColumnType.INT32TYPE);

            return dtReversalHistory;
        }


    }


}

