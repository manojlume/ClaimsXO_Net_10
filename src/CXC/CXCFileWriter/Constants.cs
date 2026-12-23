
namespace CXCFileWriter
{
    public static class Constants
    {
        #region file format
        public static readonly string FILE_FORMAT_XML = "XML";
        public static readonly string FILE_FORMAT_TEXT_FIXED_WIDTH = "FIXEDWIDTH";
        public static readonly string FILE_FORMAT_TEXT_DELIMITED = "DELIMITED";
        public static readonly string FILE_FORMAT_TEXT_ALG = "ALG";
        public static readonly string FILE_FORMAT_TEXT_WEX_HEALTH = "WEXHEALTH";
        public static readonly string FILE_FORMAT_EDI_835 = "EDI835";


        #endregion file format
        

        #region File Structure
        public static readonly string FILE_STRUCTURE_NESTED = "NESTED";
        public static readonly string FILE_STRUCTURE_FLAT = "FLAT";
        public static readonly string FILE_STRUCTURE_LH1 = "LH1";
        #endregion File Structure

        
        #region File Style
        public static readonly string FILE_STYLE_STD = "STD";
        #endregion File Style


        #region Xml Nodes
        public static readonly string NODE_FIELD = "Field";

        public static readonly string NODE_GROUP_HEADER = "Header";
        public static readonly string NODE_GROUP_TRAILER = "Trailer";
        public static readonly string NODE_GROUP_EMPLOYEE_DEMOGRAPHICS = "EmployeeDemographics";
        public static readonly string NODE_GROUP_EMPLOYEE_ACCOUNT = "EmployeeAccount";
        public static readonly string NODE_GROUP_DEPENDENT_DEMOGRAPHICS = "DependentDemographics";
        public static readonly string NODE_GROUP_HR_INFO = "HRInfo";
        public static readonly string NODE_GROUP_MANUAL_CLAIM = "ManualClaim";
        public static readonly string NODE_GROUP_ADMINISTRATOR_PROVIDER = "AdmnistratorProvider";
        public static readonly string NODE_GROUP_ADJUDICATED_TRANSACTION = "AdjudicatedTransaction";
        public static readonly string NODE_GROUP_CLAIM = "Claim";
        #endregion Xml Nodes

        #region Xml Attributes
        public static readonly string ATTR_FILE_FORMAT = "FileFormat";
        public static readonly string ATTR_DELIMITER = "Delimiter";

        public static readonly string ATTR_NAME = "Name";
        public static readonly string ATTR_LENGTH = "Length";
        public static readonly string ATTR_DATA_TYPE = "DataType";
        public static readonly string ATTR_JUSTIFICATION = "Justification";
        public static readonly string ATTR_PAD_CHAR = "PadChar";
        public static readonly string ATTR_NUMBER_AS_TEXT = "NumberAsText";
        public static readonly string ATTR_ADD_LEADING_ZEROS = "AddLeadingZeros";
        public static readonly string ATTR_ADD_LEADING_ZEROS_IF_NOT_EMPTY = "AddLeadingZerosIfNotEmpty";

        public static readonly string ATTR_ROOT_NODE = "RootNode";
        public static readonly string ATTR_HEADER_NODE = "HeaderNode";
        public static readonly string ATTR_TRAILER_NODE = "TrailerNode";

        public static readonly string ATTR_PAYLOAD_GROUP_NODE = "PayloadGroupNode";
        public static readonly string ATTR_PAYLOAD_NODE = "PayloadNode";


        public static readonly string ATTR_HAS_HEADER_ROW = "HasHeaderRow";
        public static readonly string ATTR_HAS_TRAILER_ROW = "HasTrailerRow";

        public static readonly string ATTR_DATE_FORMAT = "DateFormat";
        public static readonly string ATTR_DATETIME_FORMAT = "DateTimeFormat";

        #endregion Xml Attributes
        

        #region Xml Attribute Values
        public static readonly string ATTR_VALUE_JUSTIFICATION_LEFT = "left";
        #endregion Xml Attribute Values

        
        #region Header params
        public static readonly string PARAM_HEADER_ROW = "HEADER_ROW";
        public static readonly string PARAM_TRAILER_ROW = "TRAILER_ROW";
        #endregion Header params


        #region messages
        public static readonly string MSG_INVALID_FILE_FORMAT = "Invalid File Format";
        public static readonly string MSG_NOT_YET_IMPLEMENTED = "Not Implemented Yet";
        public static readonly string MSG_EMPTY_HEADER_DATA = "Header Data is empty";
        public static readonly string MSG_EMPTY_HEADER_LAYOUT = "Header Layout is not specified";

        public static readonly string MSG_MISSING_NODE_META = "Missing Meta node in Layout file";
        public static readonly string MSG_MISSING_ATTR_PAYLOAD = "PayloadNode attribute(s) not specified in Meta section of Layout file";
        public static readonly string MSG_MISSING_ATTR_HEADER = "HeaderNode attribute not specified in Meta section of Layout file";
        public static readonly string MSG_MISSING_ATTR_TRAILER = "TrailerNode attribute not specified in Meta section of Layout file";
        public static readonly string MSG_MISSING_ADMINISTRATOR_CODE = "Administrator Code is empty";
        public static readonly string MSG_MISSING_FILE_VERSION = "File Version is empty";
        #endregion messages


        #region LH1 params
        public static readonly string LH1_PARAM_ACTION_CODE = "ActionCode";
        public static readonly string LH1_PARAM_STATUS = "Status";
        public static readonly string LH1_PARAM_SET_PAID_DATE = "SetPaidDate";

        public static readonly string LH1_PARAM_ADMIN_ALIAS = "AdminAlias";
        public static readonly string LH1_PARAM_ORIGINATOR_NAME = "OriginatorName";
        public static readonly string LH1_PARAM_FILE_DATE_TIME = "FileDateTime";


        public static readonly string LH1_PARAM_EXPENSE_CATEGORY_MEDICAL = "Medical";
        public static readonly string LH1_PARAM_EXPENSE_CATEGORY_PHARMA = "Pharma";
        public static readonly string LH1_PARAM_EXPENSE_CATEGORY_DENTAL = "Dental";
        public static readonly string LH1_PARAM_EXPENSE_CATEGORY_VISION = "Vision";
        public static readonly string LH1_PARAM_EXPENSE_CATEGORY_MEDICARE = "Medicare";

        public static readonly string LH1_PARAM_EXPENSE_TYPE_MEDICAL_COPAY = "MedicalCopay";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_MEDICAL_DEDUCTIBLE = "MedicalDeductible";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_MEDICAL_COINS = "MedicalCoins";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_MEDICAL_TPL  = "MedicalTPL";

        public static readonly string LH1_PARAM_EXPENSE_TYPE_PHARMA_COPAY = "PharmaCopay";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_PHARMA_DEDUCTIBLE = "PharmaDeductible";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_PHARMA_COINS = "PharmaCoins";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_PHARMA_TPL= "PharmaTPL";

        //public static readonly string LH1_PARAM_EXPENSE_TYPE_DENTAL_TOTAL_PATIENT_RESPONSIBILITY = "DentalTPL";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_DENTAL_TPL = "DentalTPL";

        public static readonly string LH1_PARAM_EXPENSE_TYPE_VISION_TPL = "VisionTPL";

        public static readonly string LH1_PARAM_EXPENSE_CATEGORY_OTHER_MEDICAL = "OtherMedical";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_OTHER_MEDICAL_COPAY = "OtherMedicalCopay";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_OTHER_MEDICAL_DEDUCTIBLE = "OtherMedicalDeductible";
        public static readonly string LH1_PARAM_EXPENSE_TYPE_OTHER_MEDICAL_COINS = "OtherMedicalCoins";

       

        internal static readonly string LH1_PARAM_CUSTOM_PROPERTY = "CUSTOM_PROPERTY";

        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_1 = LH1_PARAM_CUSTOM_PROPERTY + "_1";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_2 = LH1_PARAM_CUSTOM_PROPERTY + "_2";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_3 = LH1_PARAM_CUSTOM_PROPERTY + "_3";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_4 = LH1_PARAM_CUSTOM_PROPERTY + "_4";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_5 = LH1_PARAM_CUSTOM_PROPERTY + "_5";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_6 = LH1_PARAM_CUSTOM_PROPERTY + "_6";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_7 = LH1_PARAM_CUSTOM_PROPERTY + "_7";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_8 = LH1_PARAM_CUSTOM_PROPERTY + "_8";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_9 = LH1_PARAM_CUSTOM_PROPERTY + "_9";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_10 = LH1_PARAM_CUSTOM_PROPERTY + "_10";
        public static readonly string LH1_PARAM_CUSTOM_PROPERTY_11 = LH1_PARAM_CUSTOM_PROPERTY + "_11";

        #endregion LH1 params


        #region Data Types
        public static readonly string DATA_TYPE_STRING = "string";
        public static readonly string DATA_TYPE_DATETIME = "datetime";
        public static readonly string DATA_TYPE_DATE = "date";
        #endregion Data Types


        #region EDI 835 Segments
        public static readonly string EDI_SEGMENT_INTERCHANGE_CONTROL_HEADER = "ISA";
        public static readonly string EDI_SEGMENT_FUNCTIONAL_GROUP_HEADER = "GS";
        public static readonly string EDI_SEGMENT_TRANSACTION_SET_HEADER = "ST";

        public static readonly string EDI_SEGMENT_FINANCIAL_INFORMATION = "BPR";
        public static readonly string EDI_SEGMENT_REASSOCIATION_TRACE_NUMBER = "TRN";
        public static readonly string EDI_SEGMENT_RECEIVER_IDENTIFICATION = "REF";
        public static readonly string EDI_SEGMENT_PRODUCTION_DATE = "DTM";

        public static readonly string EDI_SEGMENT_PAYER = "N1";
        public static readonly string EDI_SEGMENT_PAYER_STREET_ADDRESS = "N3";
        public static readonly string EDI_SEGMENT_PAYER_CITY_STATE_ADDRESS = "N4";

        public static readonly string EDI_SEGMENT_PAYEE = "N1";
        public static readonly string EDI_SEGMENT_PAYEE_STREET_ADDRESS = "N3";
        public static readonly string EDI_SEGMENT_PAYEE_CITY_STATE_ADDRESS = "N4";

        public static readonly string EDI_SEGMENT_TRANSACTION_SET_LINE_NUMBER = "LX";

        public static readonly string EDI_SEGMENT_CLAIM_LEVEL_DATA = "CLP";
        public static readonly string EDI_SEGMENT_PATIENT_INFORMATION = "NM1";
        public static readonly string EDI_SEGMENT_RECEIVED_DATE = "DTM";
        public static readonly string EDI_SEGMENT_COVERAGE_AMOUNT = "AMT";

        public static readonly string EDI_SEGMENT_SERVICE_INFORMATION = "SVC";
        public static readonly string EDI_SEGMENT_SERVICE_DATE = "DTM";
        public static readonly string EDI_SEGMENT_CLAIMS_ADJUSTMENT_OTHER = "CAS";
        public static readonly string EDI_SEGMENT_CLAIMS_ADJUSTMENT_PATIENT_RESPONSIBILITY = "CAS";
        public static readonly string EDI_SEGMENT_ALLOWED_AMOUNT = "AMT";

        public static readonly string EDI_SEGMENT_TRANSACTION_SET_TRAILER = "SE";
        public static readonly string EDI_SEGMENT_FUNCTIONAL_GROUP_TRAILER = "GE";
        public static readonly string EDI_SEGMENT_INTERCHANGE_CONTROL_TRAILER = "IEA";

        #endregion EDI 835 Segments


        #region ALG RecordIDs
        public static readonly string ALG_RECORD_ID_HEADER = "IA";
        public static readonly string ALG_RECORD_ID_EMPLOYEE_DEMOGRAPHICS = "IB";
        public static readonly string ALG_RECORD_ID_EMPLOYEE_ACCOUNT = "IC";
        public static readonly string ALG_RECORD_ID_DEPENDENT_DEMOGRAPHICS = "ID";
        public static readonly string ALG_RECORD_ID_HR_INFO = "IZ";
        public static readonly string ALG_RECORD_ID_MANUAL_CLAIM = "II";
        public static readonly string ALG_RECORD_ID_FX_CLAIM = "FX";
        public static readonly string ALG_RECORD_ID_ADMINISTRATOR_PROVIDER = "FP";
        public static readonly string ALG_RECORD_ID_ADJUDICATED_TRANSACTION = "IK";
        #endregion ALG RecordIDs


        #region ALG Header Record Column Names
        public static readonly string ALG_HEADER_RECORD_COLUMN_NAME_NUMBER_OF_RECORDS = "NUMBER_OF_RECORDS";
        public static readonly string ALG_HEADER_RECORD_COLUMN_NAME_IMPORT_EXPORT_PASSWORD = "IMPORT_EXPORT_PASSWORD";
        public static readonly string ALG_HEADER_RECORD_COLUMN_NAME_IMPORT_EXPORT_TEMPLATE = "IMPORT_EXPORT_TEMPLATE";
        public static readonly string ALG_HEADER_RECORD_COLUMN_NAME_RESULT_TEMPLATE_NAME = "RESULT_TEMPLATE_NAME";
        public static readonly string ALG_HEADER_RECORD_COLUMN_NAME_EXPORT_TEMPLATE_NAME = "EXPORT_TEMPLATE_NAME";
        #endregion ALG Header Record Column Names



        #region WEX Health Record Types

        public static readonly string WEX_HEALTH_RECORD_TYPE_PARTICIPANT = "Participant";
        public static readonly string WEX_HEALTH_RECORD_TYPE_ENROLLMENT = "Enrollment";
        public static readonly string WEX_HEALTH_RECORD_TYPE_DEPENDENT = "Dependent";

        #endregion WEX Health Record Types


        #region WEX Health Record Type Values
        public static readonly string WEX_HEALTH_RECORD_TYPE_VALUE_HEADER = "FH";
        public static readonly string WEX_HEALTH_RECORD_TYPE_VALUE_PARTICIPANT = "PT";
        public static readonly string WEX_HEALTH_RECORD_TYPE_VALUE_ENROLLMENT = "EN";
        public static readonly string WEX_HEALTH_RECORD_TYPE_VALUE_DEPENDENT = "DP";
        public static readonly string WEX_HEALTH_RECORD_TYPE_VALUE_FOOTER = "FF";
        #endregion WEX Health Record Type Values



        #region WEX Health Column Names
        public static readonly string WEX_HEALTH_COLUMN_NAME_ADMINISTRATOR_CODE = "AdministratorCode";
        public static readonly string WEX_HEALTH_COLUMN_NAME_EMPLOYER_CODE = "EmployerCode";
        public static readonly string WEX_HEALTH_COLUMN_NAME_FILE_VERSION = "FileVersion";
        public static readonly string WEX_HEALTH_COLUMN_NAME_RECORD_COUNT = "RecordCount";
        public static readonly string WEX_HEALTH_COLUMN_NAME_RECORD_TYPE = "RecordType";
        public static readonly string WEX_HEALTH_COLUMN_NAME_SUBMITTED_DATE = "SubmittedDate";
        public static readonly string WEX_HEALTH_COLUMN_NAME_SUBMITTED_TIME = "SubmittedTime";
        public static readonly string WEX_HEALTH_COLUMN_NAME_SYNCHRONIZE_FLAG = "SynchronizeFlag";
        #endregion WEX Health Column Names


        #region Date Formats
        public static readonly string WEX_HEALTH_FORMAT_FOR_DATE= "yyyy-MM-dd";
        #endregion Date Formats

    }
}
