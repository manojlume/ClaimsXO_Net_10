using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Utility;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CXCCore.Enterprise.Interface;
using CXC.HQY.Utility;

namespace CXC.HQY.StateExecutor.Implementation
{

    public class GenerateSubstantiatedTransactionsState : CXC.PayFlex.StateExecutor.Implementation.GenerateSubstantiatedTransactionsState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateSubstantiatedTransactionsState));


        protected override void GetAdditionalData(IDataHandler dh = null)
        {
            if (isIncludeNoteDetails)
            {
                // Fetch notes information only if include note details config parameter is set true.
                dtSubstantiatedTransactionNotes = dh.GetDataTable(HQY_SQLSource.GenSelectSqlForSubstantiatedTransactionsNotes(tpaId));


                StringBuilder msg = new StringBuilder("Total no. of Notes records retreived for Substantiated Transactions  : ").Append(dtSubstantiatedTransactionNotes.Rows.Count);
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());

            }

        }
    }
}
