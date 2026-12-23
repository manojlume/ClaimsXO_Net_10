using System;
using System.Data;
using System.Text;
using CXC.PayFlex.Utility;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using log4net;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class UpdateSubstantiationMetricState : UpdateMetricState
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateSubstantiationMetricState));
        private readonly string sortOrder = "Year, ValueType, Name";
        private readonly int maxLengthOfColumnInDB = 40;

        protected override void InsertCountMetrics(IDataHandler dh)
        {
            DataTable dtCountMetric = DataModelHandler.MakeMetricTable();

            SqlWithParameters sqlWithParameters = PayFlex_SQLSource.GenSelectSqlForMetricData(this.LifeCycle.TPAId);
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

            InsertAdditionalCountMetrics(dh);

        }


        protected virtual void InsertAdditionalCountMetrics(IDataHandler dh)
        {

        }
  


    protected override void InsertAmountMetrics(IDataHandler dh)
        {
            DataTable dtAmountMetric = DataModelHandler.MakeMetricTable();

            SqlWithParameters sqlForTotalAmountForClaimsWithParameters = PayFlex_SQLSource.GenSelectSqlForTotalAmountForClaims(this.LifeCycle.TPAId);
            DataTable dtTotalAmountForClaimsData = dh.GetDataTable(sqlForTotalAmountForClaimsWithParameters);
            dtTotalAmountForClaimsData.Columns[0].MaxLength = maxLengthOfColumnInDB;

            SqlWithParameters sqlForTotalAmountForValidClaimsWithParameters = PayFlex_SQLSource.GenSelectSqlForTotalAmountForValidClaims(this.LifeCycle.TPAId);
            DataTable dtTotalAmountForValidClaimsData = dh.GetDataTable(sqlForTotalAmountForValidClaimsWithParameters);
            dtTotalAmountForValidClaimsData.Columns[0].MaxLength = maxLengthOfColumnInDB;
            dtTotalAmountForClaimsData.Merge(dtTotalAmountForValidClaimsData);

            SqlWithParameters sqlForTotalAmountForTransactionsWithParameters = PayFlex_SQLSource.GenSelectSqlForTotalAmountForTransactions(this.LifeCycle.TPAId);
            DataTable dtTotalAmountForTransactionsData = dh.GetDataTable(sqlForTotalAmountForTransactionsWithParameters);
            dtTotalAmountForTransactionsData.Columns[0].MaxLength = maxLengthOfColumnInDB;
            dtTotalAmountForClaimsData.Merge(dtTotalAmountForTransactionsData);

            SqlWithParameters sqlForTotalAmountForFilteredTransactionsWithParameters = PayFlex_SQLSource.GenSelectSqlForTotalAmountForFilteredTransactions(this.LifeCycle.TPAId);
            DataTable dtTotalAmountForFilteredTransactionsData = dh.GetDataTable(sqlForTotalAmountForFilteredTransactionsWithParameters);
            dtTotalAmountForFilteredTransactionsData.Columns[0].MaxLength = maxLengthOfColumnInDB;
            dtTotalAmountForClaimsData.Merge(dtTotalAmountForFilteredTransactionsData);

            SqlWithParameters sqlForTotalAmountForTransactionsWithNoClaimsWithParameters = PayFlex_SQLSource.GenSelectSqlForTotalAmountForTransactionsWithNoClaims(this.LifeCycle.TPAId);
            DataTable dtTotalAmountForTransactionsWithNoClaimsData = dh.GetDataTable(sqlForTotalAmountForTransactionsWithNoClaimsWithParameters);
            dtTotalAmountForTransactionsWithNoClaimsData.Columns[0].MaxLength = maxLengthOfColumnInDB;
            dtTotalAmountForClaimsData.Merge(dtTotalAmountForTransactionsWithNoClaimsData);

            SqlWithParameters sqlForTotalAmountForSubstantiatedTransactionsWithParameters = PayFlex_SQLSource.GenSelectSqlForTotalAmountForSubstantiatedTransactions(this.LifeCycle.TPAId);
            DataTable dtTotalAmountForSubstantiatedTransactionsData = dh.GetDataTable(sqlForTotalAmountForSubstantiatedTransactionsWithParameters);
            dtTotalAmountForSubstantiatedTransactionsData.Columns[0].MaxLength = maxLengthOfColumnInDB;
            dtTotalAmountForClaimsData.Merge(dtTotalAmountForSubstantiatedTransactionsData);

            SqlWithParameters sqlForTotalAmountForTransactionsYetToBeSubstantiatedWithParameters = PayFlex_SQLSource.GenSelectSqlForTotalAmountForTransactionsYetToBeSubstantiated(this.LifeCycle.TPAId);
            DataTable dtTotalAmountForTransactionsYetToBeSubstantiatedData = dh.GetDataTable(sqlForTotalAmountForTransactionsYetToBeSubstantiatedWithParameters);
            dtTotalAmountForTransactionsYetToBeSubstantiatedData.Columns[0].MaxLength = maxLengthOfColumnInDB;
            dtTotalAmountForClaimsData.Merge(dtTotalAmountForTransactionsYetToBeSubstantiatedData);


            dh.FillDataTable(dtTotalAmountForClaimsData, dtAmountMetric);


            MassageData(dtAmountMetric);

            DataView view = dtAmountMetric.DefaultView;
            view.Sort = sortOrder;
            dtAmountMetric = view.ToTable();
            dtAmountMetric.DefaultView.Sort = sortOrder;

            long insertCount = dh.InsertBulkData(dtAmountMetric);

            StringBuilder processedMsg = new StringBuilder("No. of Amount Metrics inserted in Metrics Table: ").Append(insertCount);
            Console.WriteLine(processedMsg);
            log.Info(processedMsg);
        }

    }
}
