namespace CXC.HSABank
{
    public static class HSABank_Constants
    {

        #region Claim Indicators
        public static readonly string CLAIM_INDICATOR_FOR_COLLHLTH_RECORD_TYPE_CLAIM = "C";
        public static readonly string CLAIM_INDICATOR_FOR_COLLHLTH_RECORD_TYPE_CLAIM_LINE = "L";

        public static readonly string CLAIM_INDICATOR_FOR_COLLHLTH_REIMBURSEMENT_TYPE_ADJUSTMENT = "Adjustment";

        public static readonly string CLAIM_INDICATOR_FOR_COLLHLTH_CHANNEL_PHARMA = "Rx";
        public static readonly string CLAIM_INDICATOR_FOR_COLLHLTH_CHANNEL_DENTAL = "Dental";
        public static readonly string CLAIM_INDICATOR_FOR_COLLHLTH_CHANNEL_VISION = "Vision";

        public static readonly string CLAIM_INDICATOR_FOR_COLLHLTH_NETWORK_STATUS_IN = "InNetwork";
        public static readonly string CLAIM_INDICATOR_FOR_COLLHLTH_NETWORK_STATUS_OUT = "OutOfNetwork";


        public static readonly string CLAIM_INDICATOR_FOR_DELTADENTALVA_REIMBURSEMENT_TYPE_ADJUSTMENT = "Y";

        public static readonly string CLAIM_INDICATOR_FOR_AETNA_REIMBURSEMENT_TYPE_ADJUSTMENT = "A";

        public static readonly string CLAIM_INDICATOR_FOR_AETNA_SERVCICETYPE_DENTAL = "D";

        public static readonly string CLAIM_INDICATOR_FOR_UHC_REIMBURSEMENT_TYPE_ADJUSTMENT = "A";

        public static readonly string CLAIM_INDICATOR_FOR_CAREFIRST_CHANNEL_PHARMA = "PHA";
        public static readonly string CLAIM_INDICATOR_FOR_CAREFIRST_CHANNEL_DENTAL = "DEN";
        public static readonly string CLAIM_INDICATOR_FOR_CAREFIRST_CHANNEL_VISION = "VIS";

        public static readonly string CLAIM_INDICATOR_FOR_KAISER_REIMBURSEMENT_TYPE_ADJUSTMENT = "A";

        public static readonly string CLAIM_INDICATOR_FOR_KAISER_SERVICETYPE_MEDICAL = "Medical";
        public static readonly string CLAIM_INDICATOR_FOR_KAISER_SERVICETYPE_PHARMACY = "Pharmacy";

        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_MEDICAL = "100";
        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_PHARMACY = "400";
        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_VISION = "700";
        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_ORTHODONTIA = "500";
        public static readonly string CLAIM_INDICATOR_FOR_CIGNA_SERVICETYPE_DETAL = "600";

        public static readonly string CLAIM_INDICATOR_FOR_MEDICA_REIMBURSEMENT_TYPE_ADJUSTMENT = "ADJ";

        public static readonly string CLAIM_INDICATOR_FOR_DELTADENTALMN_REIMBURSEMENT_TYPE_ADJUSTMENT = "1";

        public static readonly string CLAIM_INDICATOR_FOR_DELTADENTALMI_REIMBURSEMENT_TYPE_ADJUSTMENT = "Y";

        public static readonly string CLAIM_INDICATOR_FOR_LUMINARE_SERVICETYPE_DENTAL = "D";
        public static readonly string CLAIM_INDICATOR_FOR_LUMINARE_SERVICETYPE_VISION = "V";

        public static readonly string CLAIM_INDICATOR_FOR_DELTA_DENTALMA_REIMBURSEMENT_TYPE_ADJUSTMENT = "X";
        public static readonly string CLAIM_INDICATOR_FOR_DELTA_DENTALMA_REIMBURSEMENT_TYPE_REVERSAL = "V";

        public static readonly string CLAIM_INDICATOR_FOR_BCBSMN_REIMBURSEMENT_TYPE_ADJUSTMENT = "J";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSMN_REIMBURSEMENT_TYPE_REVERSAL = "V";

        public static readonly string CLAIM_INDICATOR_FOR_DELTADENTALKS_SERVICE_TYPE_DENTAL = "DELTADENTALKS";
        public static readonly string CLAIM_INDICATOR_FOR_DELTADENTALKS_SERVICE_TYPE_VISION = "SURENCY";
        public static readonly string CLAIM_INDICATOR_FOR_DELTADENTALKS_REIMBURSEMENT_TYPE_ADJUSTMENT = "Y";

        public static readonly string CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_NEW = "ORIG";
        public static readonly string CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_REVERSAL = "RVRS";
        public static readonly string CLAIM_INDICATOR_FOR_UHC_MEDICAL_CLAIM_EVENT_TYPE_CODE_ADJUSTMENT = "ADJ";

        public static readonly string CLAIM_INDICATOR_FOR_BCBSKC_REIMBURSEMENT_TYPE_ADJUSTMENT = "Y";

        public static readonly string CLAIM_INDICATOR_FOR_BCBSSC_REIMBURSEMENT_TYPE_NEW = "99";

        public static readonly string CLAIM_INDICATOR_FOR_BCBSRI_CLAIM_STATUS_PAID = "Paid";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSRI_CLAIM_STATUS_DENIED = "Denied";
        public static readonly string CLAIM_INDICATOR_FOR_BCBSRI_CLAIM_STATUS_ADJUSTMENT = "Adjustment";

        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENT_TYPE_REVERSAL = "V";
        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENT_TYPE_ADJUSTMENT = "A";
        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_REIMBURSEMENT_TYPE_DENIED = "D";
        public static readonly string CLAIM_INDICATOR_FOR_ANTHEM_SERVICE_TYPE_DENTAL = "D";

        #endregion Claim Indicators


        #region Eligibiility Indicators
        public static readonly string CLAIM_INDICATOR_FOR_PLAN_NAME_HSA = "Health Savings Account";
        #endregion Eligibiility Indicators


        #region Error Messages
        public static readonly string MSG_EIN_COULD_BE_DETERMINED = "EIN could not be determined";
        public static readonly string MSG_CLAIM_RECORD_NOT_FOUND = "Claim record not found";
        #endregion Error Messages


        #region Claim default values
        public static readonly string CLAIM_DEFAULT_EIN = "ALLEIN";
        #endregion Claim default values


        #region Metrics
        public static readonly string METRIC_NAME_TOTAL_PARTICIPANTS_WITH_ONLY_HSA_PLANS = "TotalParticipantsWithOnlyHSAPlans";
        public static readonly string METRIC_NAME_TOTAL_PARTICIPANTS_WITH_NOTIONAL_PLANS = "TotalParticipantsWithNotionalPlans";
        #endregion Metrics


        #region Config Nodes
        public static readonly string CONFIG_PARAM_LIST_OF_CARRIERS_EXCLUDED_FOR_PHARMA_CLAIMS_FILTER = "CARRIERS_EXCLUDED_FOR_PHARMA_CLAIMS_FILTER";
        public static readonly string CONFIG_PARAM_LIST_OF_GROUP_IDS_INCLUDE_FOR_GENERATE_TRIGGER_FILE = "INLCUDE_GROUP_IDS_FOR_TRIGGER_FILE";
        #endregion Config Nodes

        #region Config Nodes
        public static readonly string CONFIG_STATE_GENERATE_TRIGGER_FILE = "GEN_TRIGGER_FILE";
        #endregion Config Nodes

        #region Claim Feed Row Type
        public static readonly string CLAIM_FEED_TRAILER_ROW = "T";
        #endregion Claim Feed Row Type


        #region Column Names In DB
        //in-memory columns
        
        public static readonly string DBCOLUMN_FSAX_EFFECTIVE_YEAR = "FSAXEffectiveYear";
        public static readonly string DBCOLUMN_FSAX_SECTION_NUMBER = "FSAXSectionNumber";
        public static readonly string DBCOLUMN_FSAX_MIDDLE_INITIAL = "FSAXMiddleInitial";
        public static readonly string DBCOLUMN_FSAX_DIRECTORY = "FSAXDirectory";
        public static readonly string DBCOLUMN_FSAX_SYSTEM_CODE = "FSAXSystemCode";
        public static readonly string DBCOLUMN_FSAX_FILLER = "FSAXFiller";
        public static readonly string DBCOLUMN_FSAX_DLC = "FSAXDLC";
        public static readonly string DBCOLUMN_FSAX_EOB_EFFECTIVE_DATE = "FSAXEOBEffectiveDate";

        #endregion Column Names In DB

        #region Trigger File Default Values
        public static readonly string FSAX_DIRECTORY_DEFAULT = "49";
        #endregion Trigger File Default Values
    }


}
