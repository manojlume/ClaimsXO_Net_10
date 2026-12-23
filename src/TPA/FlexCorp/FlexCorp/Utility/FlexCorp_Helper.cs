


using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
namespace CXC.FlexCorp.Utility
{
    public static class FlexCorp_Helper 
    {


        //public static void PopulateCheckSumDataForPP(string tpaId, string carrierId, string serviceType, string outputFileName, DataTable dtClaim, DateTime processedDate, DataTable dtCheckSum)
        //{
        //    double totalAmount = 0;
        //    if (dtClaim != null)
        //    {
        //        foreach (DataRow drClaim in dtClaim.Rows)
        //        {
        //            double amount = Helper.GetDoubleValue(drClaim, FlexCorp_Constants.DBCOLUMN_REQUESTED_AMOUNT);
        //            totalAmount = totalAmount + amount;
        //        }
        //        totalAmount = totalAmount / 100;
        //    }


        //    string crossoverDateStr = String.Format(String.Format("{0:yyyy-MM-dd}", processedDate));

        //    DataRow drCheckSum = dtCheckSum.NewRow();
        //    drCheckSum[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
        //    drCheckSum[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
        //    drCheckSum[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        //    drCheckSum[CoreConstants.DBCOLUMN_TYPE] = ClaimConstants.OUTPUT_CLAIM_FILE_TYPE_AUTOMATED;
        //    drCheckSum[CoreConstants.DBCOLUMN_SUBTYPE] = ClaimConstants.TARGET_SYSTEM_POWERPLUS;
        //    drCheckSum[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
        //    drCheckSum[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = crossoverDateStr;

        //    drCheckSum[CoreConstants.DBCOLUMN_FILE_NAME] = outputFileName;

        //    drCheckSum[CoreConstants.DBCOLUMN_ROW_COUNT] = dtClaim.Rows.Count;
        //    drCheckSum[CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1] = totalAmount;

        //    dtCheckSum.Rows.Add(drCheckSum);

        //    dtCheckSum.AcceptChanges();
      

        //}




        //public static void PopulateCheckSumDataForBPS(string tpaId, string carrierId, string serviceType, string outputFileName, DataTable dtClaim, DateTime processedDate, DataTable dtCheckSum)
        //{
        //    double totalAmount = 0;
        //    if (dtClaim != null)
        //    {
        //        foreach (DataRow drClaim in dtClaim.Rows)
        //        {
        //            double amount = Helper.GetDoubleValue(drClaim, FlexCorp_Constants.DBCOLUMN_TOTAL_AMOUNT);
        //            totalAmount = totalAmount + amount;
        //        }
        //        totalAmount = totalAmount / 100;
        //    }


        //    string crossoverDateStr = String.Format(String.Format("{0:yyyy-MM-dd}", processedDate));

        //    DataRow drCheckSum = dtCheckSum.NewRow();
        //    drCheckSum[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
        //    drCheckSum[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
        //    drCheckSum[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        //    drCheckSum[CoreConstants.DBCOLUMN_TYPE] = ClaimConstants.OUTPUT_CLAIM_FILE_TYPE_AUTOMATED;
        //    drCheckSum[CoreConstants.DBCOLUMN_SUBTYPE] = ClaimConstants.TARGET_SYSTEM_BPS;
        //    drCheckSum[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
        //    drCheckSum[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = crossoverDateStr;

        //    drCheckSum[CoreConstants.DBCOLUMN_FILE_NAME] = outputFileName;

        //    drCheckSum[CoreConstants.DBCOLUMN_ROW_COUNT] = dtClaim.Rows.Count;
        //    drCheckSum[CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1] = totalAmount;

        //    dtCheckSum.Rows.Add(drCheckSum);

        //    dtCheckSum.AcceptChanges();


        //}
   
       
    }
}
