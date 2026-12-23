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
    public class CarriersExtract
    {
        private readonly string _lastExtractDateTimeStr;
        private readonly string _tpaId;
        private readonly DBDataAccessor _sourceDBDataAccessor;
        private readonly DBDataAccessor _targetDBDataAccessor;
        private readonly ConfigurationHelper _configurationHelper;
        private static readonly ILog log = LogManager.GetLogger(typeof(CarriersExtract));
    

        public CarriersExtract(ConfigurationHelper configurationHelper, DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, DateTime? lastCompleteExtractDateTime, string tpaId)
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
             
                //Get all distinct carrierId from source             
                DataTable dtSourceCarrierIds = GetDataTable(_sourceDBDataAccessor, SQLSource.GetCarrierIdsFromClaimSql(_lastExtractDateTimeStr, _tpaId));

                if (dtSourceCarrierIds.Rows.Count > 0)
                {
                    Helper.AddMessageToLog(log, String.Concat("No. of Carrier records retrieved from Claim table in source: ", dtSourceCarrierIds.Rows.Count));
                    //Get CarrierIds already existing in target db  table CarrierData 
                    DataTable dtTargetCarrierIds = GetDataTable(_targetDBDataAccessor, SQLSource.GetCarrierIdsFromCarrierDataSql(_tpaId));
                    Helper.AddMessageToLog(log, String.Concat("Count of existing Carriers in Target DB: " , Helper.GetRowsCount(dtTargetCarrierIds)));


                    dtSourceCarrierIds = FilterCarrierIdsAlreadyPresentInTargetDB(dtSourceCarrierIds, dtTargetCarrierIds);
                    DataColumn id = dtSourceCarrierIds.Columns.Add(Constants.DBCOLUMN_ID, System.Type.GetType(Constants.DATATYPENAME_INT32));
                    id.SetOrdinal(0);
                    dtSourceCarrierIds.TableName = targetTableName;
                    insertCount = _targetDBDataAccessor.InsertBulkData(dtSourceCarrierIds);
                    Helper.AddMessageToLog(log, String.Concat("No. of rows inserted in ", targetTableName, " table in target: ", insertCount));
                }
                else
                {
                    Helper.AddMessageToLog(log, "No. of Carrier records retrieved from Claim table in source: 0");
                }
                 
            return insertCount;
        }

        private DataTable FilterCarrierIdsAlreadyPresentInTargetDB(DataTable dtSourceCarrierIds, DataTable dtTargetCarrierIds)
        {
            if ( dtTargetCarrierIds.Rows.Count > 0)
            {
                //There are existing carrierIds in target table, we need to insert only the NEW ones at source .

                List<DataRow> rows_to_remove = new List<DataRow>();
                foreach (DataRow row1 in dtSourceCarrierIds.Rows)
                {
                    foreach (DataRow row2 in dtTargetCarrierIds.Rows)
                    {
                        if ((row1[Constants.DBCOLUMN_TPA_ID].ToString() == row2[Constants.DBCOLUMN_TPA_ID].ToString()) && (row1[Constants.DBCOLUMN_CARRIER_ID].ToString() == row2[Constants.DBCOLUMN_CARRIER_ID].ToString()))
                        {
                            rows_to_remove.Add(row1);
                        }
                    }
                }

                int i = 0;
                //remove rows which already exist in target db
                foreach (DataRow row in rows_to_remove)
                {
                    dtSourceCarrierIds.Rows.Remove(row);
                    dtSourceCarrierIds.AcceptChanges();
                    i++;
                }
                Helper.AddMessageToLog(log, String.Concat("No. of source CarrierId records discarded ",  i));

            }
            return dtSourceCarrierIds;
        }

        private DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }
    }
}

