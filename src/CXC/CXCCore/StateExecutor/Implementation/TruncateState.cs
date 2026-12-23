using System;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class TruncateState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(TruncateState));

        protected string pattern = null;
        protected string state = null;
        protected string tpaId = null;
        protected string carrierId = null;

        protected string tableName = null;
        protected string columnName = null;
        protected string columnValue = null;

        protected override int Run()
        {
            int truncateStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());
 
            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                int deleteCount = dh.DeleteData(GetDeleteSQL());
                StringBuilder processedMsg = new StringBuilder("Deleted ").Append(deleteCount).Append(" ").Append(tpaId);
                if (!String.IsNullOrEmpty(columnValue))
                {
                    processedMsg.Append(" ").Append(columnValue);
                }
                processedMsg.Append(" rows from ").Append(tableName).Append(" Table");
                

                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                truncateStatus = -1;
            }

            return truncateStatus;
        }


        private SqlWithParameters GetDeleteSQL()
        {
            return SQLSource.GenDeleteSql(tableName, tpaId, carrierId, columnName, columnValue);
        }

        public override void InitFromConfig()
        {

             /*
               <TRUNCATE>
                    
                    <TABLE_NAME/>
                  
                </TRUNCATE>
                */

            pattern = this.LifeCycle.Pattern;
            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;


            tableName = ParamReader.GetStateParamValue(tpaId, carrierId, String.IsNullOrEmpty(pattern)?state:Helper.GetCombinedNodeName(state, pattern), CoreConstants.CONFIG_PARAM_TABLE_NAME, true);
            columnName = ParamReader.GetStateParamValue(tpaId, carrierId, String.IsNullOrEmpty(pattern)?state:Helper.GetCombinedNodeName(state, pattern), CoreConstants.CONFIG_PARAM_COLUMN_NAME, false);
            columnValue = ParamReader.GetStateParamValue(tpaId, carrierId, String.IsNullOrEmpty(pattern) ? state : Helper.GetCombinedNodeName(state, pattern), CoreConstants.CONFIG_PARAM_COLUMN_VALUE, false);
            
        }
    }
}
