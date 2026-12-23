
namespace CXC.FlexCorp
{
    public static class FlexCorp_Constants
    {
        
        #region Claim default values
        public static readonly string CLAIM_TPAID_FLEXCORP = "FlexCorp";
        #endregion Claim default values


        #region Column Names In ResultSet
        public static readonly string DBCOLUMN_SERVICE_FROM_STR = "ServiceFromStr";
        //public static readonly string DBCOLUMN_CLAIM_TYPE = "ClaimType";

        public static readonly string DBCOLUMN_REQUESTED_AMOUNT = "RequestedAmount";
        public static readonly string DBCOLUMN_TOTAL_AMOUNT = "TotalAmount";
        #endregion Column Names In ResultSet


        #region Claim Indicators
        public static readonly string CLAIM_INDICATOR_FOR_KP_REIMBURSEMENTTYPE_NEW = "0";
        #endregion Claim Indicators


        #region Claim Processed Status values
        public static readonly string CLAIM_PROCESSED_NEGATIVE_AMOUNT = "FCNEG";
        #endregion Claim Processed Status values
    
    }
}
