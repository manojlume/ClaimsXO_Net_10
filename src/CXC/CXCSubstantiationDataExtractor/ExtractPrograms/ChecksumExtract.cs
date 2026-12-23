using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXCDataAccess.Source.Implementation;
using CXCSubstantiationDataExtractor.Utility;
using System.Data;
using log4net;

namespace CXCSubstantiationDataExtractor.ExtractPrograms
{
    public class ChecksumExtract
    {
        private readonly string _lastExtractDateTimeStr;
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(ChecksumExtract));

        public ChecksumExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, DateTime? lastCompleteExtractDateTime, string tpaId)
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

            
                DataTable dtSourceChecksumData = GetDataTable(_sourceDBDataAccessor, SQLSource.GetChecksumDataSql(_tpaId, _lastExtractDateTimeStr));

                if (dtSourceChecksumData.Rows.Count > 0)
                {
                    Helper.AddMessageToLog(log, String.Concat("No. of records retrieved from Checksum table in source: ", dtSourceChecksumData.Rows.Count));
                    dtSourceChecksumData.TableName = targetTableName;
                    insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceChecksumData);
                    Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", targetTableName, " table in target: ", insertCount));
                }
                else
                {
                    Helper.AddMessageToLog(log, "No. of records retrieved from Checksum table in source: 0 ");
                }
             
            return insertCount;
        }

        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }
    }
}

