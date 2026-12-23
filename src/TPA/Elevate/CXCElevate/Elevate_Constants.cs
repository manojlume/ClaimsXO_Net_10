using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.Elevate
{
    public static class Elevate_Constants
    {


        #region Claim default values
        public static readonly string CLAIM_DEFAULT_EIN = "ALLEIN";
        #endregion Claim default values


        #region Claim Processed Status values
        public static readonly string CLAIM_PROCESSED_INVALID_LH1_CODE = "INVLH1CODE";
        public static readonly string CLAIM_PROCESSED_SERVICE_DATE_FILTER = "SDF";
        #endregion Claim Processed Status values

        public static readonly string CONFIG_PARAM_RECORD_TYPE = "RECORD_TYPE";
        public static readonly string CONFIG_PARAM_SUBMITTER_ID = "SUBMITTER_ID";
        public static readonly string CONFIG_PARAM_ID_SOURCE = "ID_SOURCE";
        public static readonly string CONFIG_PARAM_PROVIDER_BILLING_COUNTRY = "PROVIDER_BILLING_COUNTRY";


        #region In-memory columns
        public static readonly string DBCOLUMN_SERVICE_FROM_STR = "ServiceFromStr";
        public static readonly string DBCOLUMN_SERVICE_TO_STR = "ServiceToStr";
        public static readonly string DBCOLUMN_CROSSOVER_DATE_STR = "CrossoverDateStr";
        public static readonly string DBCOLUMN_RECORD_TYPE = "Record Type";
        public static readonly string DBCOLUMN_SUMMITTER_ID = "Submitter ID";
        public static readonly string DBCOLUMN_TPA_PARTNER_ID = "TPA/Partner ID";
        public static readonly string DBCOLUMN_SUBSCRIBER_EMPLOYER_EMPLOYEE_ID = "Subscriber Employer Employee ID";
        public static readonly string DBCOLUMN_SUBSCRIBER_PARTNER_EMPLOYEE_ID = "Subscriber Partner Employee ID";
        public static readonly string DBCOLUMN_ID_SOURCE = "ID Source";
        public static readonly string DBCOLUMN_SUBSCRIBER_SUFFIX = "Subscriber Suffix";
        public static readonly string DBCOLUMN_SUBSCRIBER_DATE_OF_BIRTH = "Subscriber Date of Birth";
        public static readonly string DBCOLUMN_PATIENT_SUFFIX = "Patient Suffix";
        public static readonly string DBCOLUMN_TOTAL_CLAIM_AMOUNT = "Total Claim Amount";
        public static readonly string DBCOLUMN_PROVIDER_COUNTRY = "Provider Country";
        public static readonly string DBCOLUMN_PROVIDER_BILLING_COUNTRY = "Provider Billing Country";
        public static readonly string DBCOLUMN_PROVIDER_BANK_NAME = "Provider Bank Name";
        public static readonly string DBCOLUMN_PROVIDER_BANK_ROUTING_NUMBER = "Provider Bank Routing Number";
        public static readonly string DBCOLUMN_PROVIDER_BANK_ACCOUNT_NUMBER = "Provider Bank Account Number";
        public static readonly string DBCOLUMN_PROVIDER_BANK_ACCOUNT_TYPE = "Provider Bank Account Type";

        #endregion In-memory columns

        #region Claim Indicators in Source File
        public static readonly string CLAIM_INDICATOR_FOR_EXCELLUS_MEDICAL_REIMBURSEMENT_TYPE_NEW = "00";
        #endregion Claim Indicators in Source File
    }


}
