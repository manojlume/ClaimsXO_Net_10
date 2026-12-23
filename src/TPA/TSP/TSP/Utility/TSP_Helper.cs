using System;
using System.Data;
using CXCCore;

namespace CXC.TSP.Utility
{
    internal static class TSP_Helper
    {


     



        public static void PopulateCheckSumData(string tpaId, string outputFileName, DataTable dtElig, DateTime lastUpdatedDate, DateTime processedDate, DataTable dtCheckSum)
        {
            DataRow drCheckSum = dtCheckSum.NewRow();
            drCheckSum[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drCheckSum[CoreConstants.DBCOLUMN_CARRIER_ID] = null;
            drCheckSum[CoreConstants.DBCOLUMN_SERVICE_TYPE] = null;
            drCheckSum[CoreConstants.DBCOLUMN_TYPE] = ClaimConstants.OUTPUT_CLAIM_FILE_TYPE_AUTOMATED;
            drCheckSum[CoreConstants.DBCOLUMN_SUBTYPE] = ClaimConstants.OUTPUT_CLAIM_FILE_SUBTYPE_ELIGIBILITY;
            drCheckSum[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
            drCheckSum[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = lastUpdatedDate;

            drCheckSum[CoreConstants.DBCOLUMN_FILE_NAME] = outputFileName;

            drCheckSum[CoreConstants.DBCOLUMN_ROW_COUNT] = dtElig.Rows.Count;
            drCheckSum[CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1] = 0;

            dtCheckSum.Rows.Add(drCheckSum);

            dtCheckSum.AcceptChanges();

        }
    }
}
