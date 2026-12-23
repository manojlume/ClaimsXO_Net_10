using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.Clarity
{
    public static class Clarity_Constants
    {
        
        #region Column Names In Memory
        public static readonly string COLUMN_ALG_RECORD_ID = "AlegeusRecordId";
        public static readonly string COLUMN_ALG_TPA_ID = "AlegeusTPAId";
        public static readonly string COLUMN_ALG_TRANSACTION_STATUS = "AlegeusTransactionStatus";
        //public static readonly string COLUMN_INELIGIBLE_AMOUNT = "IneligibleAmount";
        //public static readonly string COLUMN_DENIAL_CODE = "DenialCode";
        //public static readonly string COLUMN_AMOUNT = "Amt";

        #endregion

       
        #region ALG column values

        public static readonly string ALG_RECORD_ID_IK = "IK";
        public static readonly string ALG_TRANSACTION_STATUS_APPROVED = "1";

        #endregion ALG column values


        #region Config Nodes


        public static readonly string CONFIG_STATE_ALEGEUS_HEADER = "ALEGEUS_HEADER";
        public static readonly string CONFIG_STATE_ALEGEUS_DATA = "ALEGEUS_DATA";

        public static readonly string CONFIG_PARAM_IMPORT_EXPORT_PASSWORD = "IMPORT_EXPORT_PASSWORD";
        public static readonly string CONFIG_PARAM_IMPORT_EXPORT_TEMPLATE = "IMPORT_EXPORT_TEMPLATE";
        public static readonly string CONFIG_PARAM_RESULT_TEMPLATE_NAME = "RESULT_TEMPLATE_NAME";
        public static readonly string CONFIG_PARAM_EXPORT_TEMPLATE_NAME = "EXPORT_TEMPLATE_NAME";
        public static readonly string CONFIG_PARAM_CLARITY_INTERNAL_TPA_ID = "CLARITY_INTERNAL_TPA_ID";


        #endregion


        #region Metric Names
        public static readonly string METRIC_NAME_MONTHLY_VALID_PARTICIPANTS_WITH_CLAIMS = "MonthlyValidParticipantsWithClaims";
        #endregion Metric Names
    }
}
