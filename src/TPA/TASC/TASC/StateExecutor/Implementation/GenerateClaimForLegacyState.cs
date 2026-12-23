

using System;
using System.Data;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Utility;



namespace CXC.TASC.StateExecutor.Implementation
{
    public class GenerateClaimForLegacyState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {

        protected override string GetSelectSql()
        {
            string selectSql = SQLSource.GenSelectSqlForClaimGenForTargetSystem(tpaId, ClaimConstants.TARGET_SYSTEM_LEGACY);
            return selectSql;
        }



        protected override DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        {
            DataTable dtClaim = Helper.ConvertClaimToDataTable(outputFileNameWithPath, layoutFileNameWithPath);
            DataTable dtCheckSum = GetCheckSumData(tpaId, ClaimConstants.OUTPUT_CLAIM_FILE_TYPE_AUTOMATED, ClaimConstants.OUTPUT_CLAIM_FILE_SUBTYPE_LEGACY, dtClaim, outputFileNameWithPath, processedDate);
            return dtCheckSum;
        }



        private static DataTable GetCheckSumData(string tpaId, string type, string subtype, DataTable dtClaim, string outputFileNameWithPath, DateTime processedDate)
        {
            double totalAmount = 0;
            string crossoverDateStr = null;
            string outputFileName = System.IO.Path.GetFileName(outputFileNameWithPath);

            if (dtClaim != null)
            {
                foreach (DataRow drClaim in dtClaim.Rows)
                {
                    double amount = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);
                    totalAmount = totalAmount + amount;
                }
                crossoverDateStr = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_CROSSOVER_DATE]);
            }

            
            DataTable dtCheckSum = DataModelHandler.MakeCheckSumTable();
            DataRow drCheckSum = dtCheckSum.NewRow();

            drCheckSum[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drCheckSum[CoreConstants.DBCOLUMN_CARRIER_ID] = null;
            drCheckSum[CoreConstants.DBCOLUMN_SERVICE_TYPE] = null;
            drCheckSum[CoreConstants.DBCOLUMN_TYPE] = type;
            drCheckSum[CoreConstants.DBCOLUMN_SUBTYPE] = subtype;

            drCheckSum[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
            drCheckSum[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = crossoverDateStr;

            drCheckSum[CoreConstants.DBCOLUMN_FILE_NAME] = outputFileName;

            drCheckSum[CoreConstants.DBCOLUMN_ROW_COUNT] = dtClaim.Rows.Count;
            drCheckSum[CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1] = totalAmount;

            dtCheckSum.Rows.Add(drCheckSum);

            dtCheckSum.AcceptChanges();

            return dtCheckSum;

        }

    }
}

