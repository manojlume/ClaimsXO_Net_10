using CXC.PayFlex;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;

namespace CXC.Clarity.StateExecutor.Implementation
{
    public class InsertClientState : CXCCore.StateExecutor.Implementation.InsertClientState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertClientState));
        IList<String> listOfAccountTypesToExclude = new List<String>();

        protected override void MassageClientsBeforeInsert(IDataHandler dh, DataTable dtClient)
        {

            log.Info(String.Concat("No. of Client rows before filtered: ", dtClient.Rows.Count));
            for (int i = dtClient.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dtClient.Rows[i];
                string accountType = Helper.GetStringValue(dr, CoreConstants.DBCOLUMN_ACCOUNT);
                if (listOfAccountTypesToExclude.Contains(accountType))
                    dr.Delete();
            }
            dtClient.AcceptChanges();
            log.Info(String.Concat("No. of Client rows after filtered: ", dtClient.Rows.Count));

        }

        public override void InitFromConfig()
        {
            base.InitFromConfig();
            
            string listOfAccountTypesToExcludeStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), PayFlex_Constants.CONFIG_PARAM_MOCK_ACCOUNT_TYPES, false);
            if (!String.IsNullOrEmpty(listOfAccountTypesToExcludeStr))
            {
                listOfAccountTypesToExclude = Helper.ConvertDelimitedStringToList(listOfAccountTypesToExcludeStr);
            }

        }
    }
}
