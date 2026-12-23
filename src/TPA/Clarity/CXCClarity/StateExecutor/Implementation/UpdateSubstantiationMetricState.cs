using System;
using System.Data;
using System.Text;
using CXC.Clarity.Utility;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using log4net;

namespace CXC.Clarity.StateExecutor.Implementation
{
    class UpdateSubstantiationMetricState : CXC.PayFlex.StateExecutor.Implementation.UpdateSubstantiationMetricState
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateSubstantiationMetricState));

        protected override void InsertAdditionalCountMetrics(IDataHandler dh)
        {
            DataTable dtCountMetric = DataModelHandler.MakeMetricTable();

            SqlWithParameters sqlWithParameters = Clarity_SQLSource.GenSelectSqlForAdditionalMetricData(this.LifeCycle.TPAId);
            DataTable dtMetricData = dh.GetDataTable(sqlWithParameters);
            dh.FillDataTable(dtMetricData, dtCountMetric);

            MassageData(dtCountMetric);

            long insertCount = dh.InsertBulkData(dtCountMetric);

            StringBuilder processedMsg = new StringBuilder("No. of additional Count Metrics inserted in Metrics Table: ").Append(insertCount);
            Console.WriteLine(processedMsg);
            log.Info(processedMsg);

        }

 


    }
}
