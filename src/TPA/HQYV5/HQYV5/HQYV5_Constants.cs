
namespace CXC.HQYV5
{
    public static class HQYV5_Constants
    {


        #region Internal Type of Record
        public static readonly string ELIGIBILITY_RECORD_TYPE_CURRENT = "CURRENT";
        public static readonly string ELIGIBILITY_RECORD_TYPE_PRIOR= "PRIOR";
        #endregion  Internal Type of Record



        #region Config Nodes
        public static readonly string CONFIG_PARAM_DELETE_FROM_FEED_RECORDS = "DELETE_FROM_FEED_RECORDS";
        //public static readonly string CONFIG_PARAM_DELETE_COUNT_OF_PARTICIPANTS_PER_BATCH = "DELETE_COUNT_OF_PARTICIPANTS_PER_BATCH";
        public static readonly string CONFIG_PARAM_DEFAULT_COVERAGE_PERIOD_INCLUDING_GRACE_PERIOD_IN_MONTHS = "DEFAULT_COVERAGE_PERIOD_INCLUDING_GRACE_PERIOD_IN_MONTHS";
        public static readonly string CONFIG_PARAM_MAX_SPENDDOWN_PERIOD_IN_MONTHS = "MAX_SPENDDOWN_PERIOD_IN_MONTHS";
        #endregion Config Nodes


        #region Internal Status of Record
        public static readonly string RECORD_INTERNAL_STATUS_LATEST = "LATEST";
        public static readonly string RECORD_INTERNAL_STATUS_OLD = "OLD";
        public static readonly string RECORD_INTERNAL_STATUS_FROM_FEED = "FROMFEED";
        public static readonly string RECORD_INTERNAL_STATUS_CXC_GENERATED = "CXCGEN";
        #endregion Internal Status of Record

    }
}


