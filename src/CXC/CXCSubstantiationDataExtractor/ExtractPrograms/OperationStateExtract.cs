using CXCDataAccess.Source.Implementation;
using CXCSubstantiationDataExtractor.Utility;
using System;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using log4net;
namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class OperationStateExtract
    {
        private readonly string _lastExtractDateTimeStr;
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(OperationStateExtract));

        public OperationStateExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, DateTime? lastCompleteExtractDateTime, string tpaId)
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
  
                DataTable dtSourceOperationStateData = GetDataTable(_sourceDBDataAccessor, SQLSource.GetOperationStateDataSql(_lastExtractDateTimeStr, _tpaId));
                if (dtSourceOperationStateData.Rows.Count > 0)
                {
                    Helper.AddMessageToLog(log,String.Concat("No. of records retreived from OperationState in source: ", dtSourceOperationStateData.Rows.Count));
                    DataColumn id = dtSourceOperationStateData.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                    id.SetOrdinal(0);

                    dtSourceOperationStateData.TableName = targetTableName;
                    insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceOperationStateData);
                    Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", targetTableName, " table in target: ", insertCount));
                }
                else
                {
                    Helper.AddMessageToLog(log, "No. of records retreived from OperationState in source: 0");
                }
             
            return insertCount;
        }

        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }
    }
}

