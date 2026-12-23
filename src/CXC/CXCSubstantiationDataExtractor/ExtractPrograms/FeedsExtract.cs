using CXCDataAccess.Source.Implementation;
using CXCSubstantiationDataExtractor.Utility;
using System;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using log4net;
using CXCSubstantiationDataExtractor.Utility.CustomException;

namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class FeedsExtract
    {
        private readonly string _lastExtractDateTimeStr;
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(FeedsExtract));
        private long _sourceCount;
        private long _targetCount;

        public long SourceCount {

            get { return _sourceCount; }    
            set { _sourceCount = value; }  
        }

        public long TargetCount
        {
            get { return _targetCount; }
            set { _targetCount = value; }
        }

        public FeedsExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, DateTime? lastCompleteExtractDateTime, string tpaId)
        {
            _tpaId = tpaId;
            _lastExtractDateTimeStr = Helper.ConvertToString(lastCompleteExtractDateTime);
            _sourceDBDataAccessor = sourceDBDataAccessor;
            _targetDBDataAccessor = targetDBDataAccessor;
            _configurationHelper = configurationHelper;

        }
        public long Run(string targetTableName)
        {
            long insertCount = 0;
             
                DataTable dtSourceFeed = GetDataTable(_sourceDBDataAccessor, SQLSource.GetFeedsInsertedSinceLastExtractDateSql(_lastExtractDateTimeStr, _tpaId));

                if (dtSourceFeed.Rows.Count > 0)
                {
                    Helper.AddMessageToLog(log, String.Concat("No. of records retrieved from Feed table in source: ", dtSourceFeed.Rows.Count));
                    dtSourceFeed.TableName = targetTableName;
                    insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceFeed);
                    Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", targetTableName, " table in target: ", insertCount));
                }
                else
                {
                    Helper.AddMessageToLog(log, "No. of records retrieved from Feed table in source: 0");
                }

                //Check if source counts match with target count, throw an exception with an email if they dont match and come out
                if (!CountsMatch(_sourceDBDataAccessor, _targetDBDataAccessor, _tpaId))
                {                    
                    StringBuilder errorMsg = new StringBuilder("Source DB Feeds count DO NOT MATCH with Target DB Feeds Count.");
                    Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                    
                    throw new CXCSubstantiationDataExtractor.Utility.CustomException.CountsDoNotMatchException(new CXCExceptionContext { EntityName = Constants.TBL_FEEDS, CountInSourceDB = SourceCount, CountInTargetDB = TargetCount });
                }
  
            return insertCount;
        }


        private bool CountsMatch(DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, string tpaId)
        {
            
            DataTable dtSourceFeedsCount = GetDataTable(sourceDBDataAccessor, SQLSource.GetFeedsCountForAudit(tpaId, forSourceDB: true));
            SourceCount = Helper.GetCount(dtSourceFeedsCount);
            Helper.AddMessageToLog(log, "Source DB Feeds Count : " + SourceCount);

            DataTable dtTargetFeedsCount = GetDataTable(targetDBDataAccessor, SQLSource.GetFeedsCountForAudit(tpaId));            
            TargetCount = Helper.GetCount(dtTargetFeedsCount);
            Helper.AddMessageToLog(log, "Target DB Feeds Count : " + TargetCount);
            if (SourceCount == TargetCount)
            {
                Helper.AddMessageToLog(log, "Source DB Feeds count MATCH with Target DB Feeds Count.");
                return true;
            }
            return false;
        }


        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }
    }
}

