using System;
using System.Collections;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class UpdateMetricState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateMetricState));
        private static readonly string sortOrder = "Year, ValueType, Name";

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;



            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                StringBuilder processedMsg = null;




                int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateIsLatestSqlForMetricData(tpaId));
                processedMsg = new StringBuilder("Set IsLatest to 0 for ").Append(updatedRecordCount).Append(" metrics.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                InsertCountMetrics(dh);

                InsertAmountMetrics(dh);


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
        }

        private bool CheckIfAmountColumn(string metricName)
        {
            if (metricName.ToLower().EndsWith(CoreConstants.METRIC_VALUE_TYPE_AMOUNT))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        protected virtual void MassageData(DataTable dtMetric)
        {
            bool isAmountColumn = false;

            foreach (DataRow drMetric in dtMetric.Rows)
            {
                drMetric[CoreConstants.DBCOLUMN_TPA_ID] = this.LifeCycle.TPAId;
                drMetric[CoreConstants.DBCOLUMN_TYPE] = CoreConstants.METRIC_TYPE_DASHBOARD;
                drMetric[CoreConstants.DBCOLUMN_IS_LATEST] = CoreConstants.METRIC_IS_LATEST_YES;
                drMetric[CoreConstants.DBCOLUMN_AS_ON_DATE] = System.DateTime.Now;

                isAmountColumn = CheckIfAmountColumn(Convert.ToString(drMetric[CoreConstants.DBCOLUMN_NAME]));

                if (isAmountColumn)
                {
                    drMetric[CoreConstants.DBCOLUMN_VALUE_TYPE] = CoreConstants.METRIC_VALUE_TYPE_AMOUNT;
                }
                else
                {
                    drMetric[CoreConstants.DBCOLUMN_VALUE_TYPE] = CoreConstants.METRIC_VALUE_TYPE_INT;
                }

            }

        }


        protected virtual void InsertCountMetrics(IDataHandler dh)
        {
            DataTable dtCountMetric = DataModelHandler.MakeMetricTable();

            SqlWithParameters sqlWithParameters = GenSelectSqlForCountMetricsData();
            DataTable dtMetricData = dh.GetDataTable(sqlWithParameters);
            dh.FillDataTable(dtMetricData, dtCountMetric);

            MassageData(dtCountMetric);

            DataView view = dtCountMetric.DefaultView;
            view.Sort = sortOrder;
            dtCountMetric = view.ToTable();
            dtCountMetric.DefaultView.Sort = sortOrder;

            long insertCount = dh.InsertBulkData(dtCountMetric);

            StringBuilder processedMsg = new StringBuilder("No. of Count Metrics inserted in Metrics Table: ").Append(insertCount);
            Console.WriteLine(processedMsg);
            log.Info(processedMsg);
        }


        protected virtual void InsertAmountMetrics(IDataHandler dh)
        {
        }


        protected virtual SqlWithParameters GenSelectSqlForCountMetricsData()
        {
            return SQLSource.GenSelectSqlForMetricData(this.LifeCycle.TPAId);
            
        }
    }
}
