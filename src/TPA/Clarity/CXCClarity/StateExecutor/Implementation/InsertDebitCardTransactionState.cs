using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXC.Clarity.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using log4net;
using CXCCore.Utility;
using System.Data;


namespace CXC.Clarity.StateExecutor.Implementation
{
    public class InsertDebitCardTransactionState : CXC.PayFlex.StateExecutor.Implementation.InsertDebitCardTransactionState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertDebitCardTransactionState));


        protected override void MassageData(DataRow drTransaction)
        {
            string tpaTransactionId = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID);
            drTransaction[CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID] = String.Concat(String.Format("{0:yyyyMMdd}", drTransaction[CoreConstants.DBCOLUMN_SETTLEMENT_DATE]), tpaTransactionId);
        }
        



    }
}
