
using System;
using System.Data;
using CXC.TSP.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXC.TSP.StateExecutor.Implementation
{
    class GenerateMetLifeEligState : AbsGenerateFileState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(GenerateMetLifeEligState));

        private DateTime? lastUpdatedDate = null;

        protected override string GetSelectSql()
        {
            return TSP_SQLSource.GenSelectEligSql(tpaId, carrierId, true);
        }
        
        protected override void MassageDataRow(DataRow drElig)
        {


            string isStatic = Helper.GetStringValue(drElig, CoreConstants.DBCOLUMN_IS_STATIC);
            if (lastUpdatedDate == null && isStatic.Equals(ClaimConstants.IS_STATIC_NO))
            {
                lastUpdatedDate = Convert.ToDateTime(drElig[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE]);
            }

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
