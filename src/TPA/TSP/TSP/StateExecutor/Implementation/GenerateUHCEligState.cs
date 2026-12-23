
using System;
using System.Collections;
using System.Data;
using System.Text;
using CXC.TSP.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXC.TSP.StateExecutor.Implementation
{
    class GenerateUHCEligState : AbsGenerateFileState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(GenerateUHCEligState));

        private static readonly string DBCOLUMN_PERMANENT_COUNTRY_CODE = "PermanentCountryCode";
        private static readonly string DBCOLUMN_ROW_DELIMITER = "RowDelimiter";

        private static readonly string COUNTRY_CODE_US = "US";

        private int HEADER_LENGTH_FILLER = 19;
        private int HEADER_LENGTH_RECORD_COUNT = 8;
        private string ROW_DELIMITER = "|";

        private DateTime? lastUpdatedDate = null;

        protected override string GetSelectSql()
        {
            return TSP_SQLSource.GenSelectEligSql(tpaId, carrierId, true);
        }

        protected override void AddAdditionalColumns(DataTable dtElig)
        {
            DataModelHandler.AddColumn(dtElig, DBCOLUMN_PERMANENT_COUNTRY_CODE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtElig, DBCOLUMN_ROW_DELIMITER, DataModelHandler.DataColumnType.STRINGTYPE);
          
        }
                        
        protected override void MassageDataRow(DataRow drElig)
        {

            drElig[DBCOLUMN_PERMANENT_COUNTRY_CODE] = COUNTRY_CODE_US;
            drElig[DBCOLUMN_ROW_DELIMITER] = ROW_DELIMITER;

            string isStatic = Helper.GetStringValue(drElig, CoreConstants.DBCOLUMN_IS_STATIC);
            if (lastUpdatedDate == null && isStatic.Equals(ClaimConstants.IS_STATIC_NO))
            {
                lastUpdatedDate = Convert.ToDateTime(drElig[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE]);
            }

        }
        
        protected override Hashtable GetHeader(DataTable dtClaim)
        {
            int rowCount = 0;
           
            string headerFiller = "";
            string rowCountStr = "0";

            headerFiller=headerFiller.PadLeft(HEADER_LENGTH_FILLER, ' ');
            if (dtClaim != null && dtClaim.Rows != null)
            {
                rowCount = dtClaim.Rows.Count;
            }

            rowCountStr = rowCount.ToString();
            rowCountStr=rowCountStr.PadLeft(HEADER_LENGTH_RECORD_COUNT, '0');


            StringBuilder header = new StringBuilder(headerFiller);
            header.Append(rowCountStr).Append(ROW_DELIMITER);
            Hashtable htblHeader = new Hashtable();
            htblHeader.Add(CoreConstants.KEY_HEADER_ROW, header.ToString());
            return htblHeader;

        }
        
        protected override DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        {
            if (lastUpdatedDate == null)
            {
                throw new ApplicationException(TSP_Constants.MSG_LAST_UPDATED_DATE_NOT_SET);
            }
            else
            {
                DateTime crossoverDate = lastUpdatedDate.Value;
                DataTable dtElig = Helper.ConvertClaimToDataTable(outputFileNameWithPath, layoutFileNameWithPath);
                string outputFileName = System.IO.Path.GetFileName(outputFileNameWithPath);

                DataTable dtCheckSum = DataModelHandler.MakeCheckSumTable();
                TSP_Helper.PopulateCheckSumData(tpaId, outputFileName, dtElig, crossoverDate, processedDate, dtCheckSum);

                return dtCheckSum;
            }
        }
    }
     
}
