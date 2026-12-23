
using System;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class PopulateNewProvidersState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(PopulateNewProvidersState));
        protected string tpaId = null;
        protected override int Run()
        {
            int status = 0;
            IDataHandler dh = DataHandler.Instance;
            StringBuilder processedMsg = null;

            try
            {
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

          
                #endregion validate inputs

                #region get claim data
                SqlWithParameters sqlWithParameters = GetSelectSql();
                DataTable dtNewProvider = GetNewProviderData(dh, sqlWithParameters);
                processedMsg = new StringBuilder("No. of providers retrieved : ").Append(dtNewProvider.Rows.Count);
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);
                #endregion get claim data

                DataTable dtProvider = DataModelHandler.MakeProviderTable();
                long numberOfRowsAdded = dh.FillDataTable(dtNewProvider, dtProvider);

                foreach (DataRow drProvider in dtProvider.Rows)
                {
                    drProvider[CoreConstants.DBCOLUMN_IS_AUTO_PAYMENT] = "1";
                    drProvider[CoreConstants.DBCOLUMN_IS_ACTIVE] = "1";
                    drProvider[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE] = DateTime.Now;
                    drProvider[CoreConstants.DBCOLUMN_STATUS] = ClaimConstants.CLAIM_P2PSTATUS_PENDING;
                }

                #region insert to db
                long insertCount = dh.InsertBulkData(dtProvider);
                processedMsg = new StringBuilder("No. of Rows inserted in BillingProvider: ").Append(insertCount);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
                #endregion insert to db
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                status = -1;
            }

            return status;
        }



        public override void InitFromConfig()
        {
            this.tpaId = this.LifeCycle.TPAId;
        }


        protected SqlWithParameters GetSelectSql()
        {
            return SQLSource.GenSelectSqlForNewProvidersInClaims(tpaId);
        }

        private static DataTable GetNewProviderData(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtProvider = dh.GetDataTable(sqlWithParameters);
            return dtProvider;
        }
    }
}
