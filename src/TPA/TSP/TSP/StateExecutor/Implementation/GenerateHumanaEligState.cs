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
    class GenerateHumanaEligState : AbsGenerateFileState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(GenerateHumanaEligState));

        private static readonly string DBCOLUMN_FILE_CREATION_DATE = "FileCreationDate";
        private static readonly string DBCOLUMN_FILE_CREATION_TIME = "FileCreationTime";
        private static readonly string DBCOLUMN_TRANSACTION_CREATION_DATE = "TransactionCreationDate";
        private static readonly string DBCOLUMN_TRANSACTION_CREATION_TIME = "TransactionCreationTime";

        private DateTime creationDateTime = DateTime.Now;
        private DateTime ?lastUpdatedDate = null;
 

        protected override string GetSelectSql()
        {
            
            return TSP_SQLSource.GenSelectEligSql(tpaId, carrierId);


        }

        
        protected override void AddAdditionalColumns(DataTable dtElig)
        {

            DataModelHandler.AddColumn(dtElig, DBCOLUMN_FILE_CREATION_DATE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtElig, DBCOLUMN_FILE_CREATION_TIME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtElig, DBCOLUMN_TRANSACTION_CREATION_DATE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtElig, DBCOLUMN_TRANSACTION_CREATION_TIME, DataModelHandler.DataColumnType.STRINGTYPE);

            if (creationDateTime.Day <= 5)
            {
                creationDateTime = new DateTime(creationDateTime.Year, creationDateTime.Month, 5, creationDateTime.Hour, creationDateTime.Minute, creationDateTime.Second);
            }
            else
            {
                creationDateTime = new DateTime(creationDateTime.Year, creationDateTime.Month, 20, creationDateTime.Hour, creationDateTime.Minute, creationDateTime.Second);
            }
        }

        
        protected override void MassageDataRow(DataRow drElig)
        {
            string nowStr = String.Format("{0:hh-mm-ss}", creationDateTime);
            drElig[DBCOLUMN_FILE_CREATION_DATE] = creationDateTime;
            drElig[DBCOLUMN_FILE_CREATION_TIME] = nowStr;
            drElig[DBCOLUMN_TRANSACTION_CREATION_DATE] = creationDateTime;
            drElig[DBCOLUMN_TRANSACTION_CREATION_TIME] = nowStr;

            string  isStatic = Helper.GetStringValue(drElig, CoreConstants.DBCOLUMN_IS_STATIC);
            if (lastUpdatedDate==null && isStatic.Equals(ClaimConstants.IS_STATIC_NO))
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
