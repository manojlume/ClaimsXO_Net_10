using log4net;
using System;
using System.Text;
using CXCCore.Enterprise.Interface;
using CXC.TASCST.Utility;

namespace CXC.TASCST.StateExecutor.Implementation
{

    public class GenerateSubstantiatedTransactionsState : CXC.PayFlex.StateExecutor.Implementation.GenerateSubstantiatedTransactionsState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateSubstantiatedTransactionsState));


        protected override void GetAdditionalData(IDataHandler dh = null)
        {
            if (isIncludeNoteDetails)
            {
                // Fetch notes information only if include note details config parameter is set true.
                dtSubstantiatedTransactionNotes = dh.GetDataTable(TASCST_SQLSource.GenSelectSqlForSubstantiatedTransactionsNotes(tpaId));


                StringBuilder msg = new StringBuilder("Total no. of Notes records retreived for Substantiated Transactions  : ").Append(dtSubstantiatedTransactionNotes.Rows.Count);
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());

            }

        }
    }
}
