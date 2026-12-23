using System.Collections;
using System.Collections.Generic;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Enterprise.Interface;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class GenerateBCBSMIXOFilterState : GenerateXOFilterState
    {
        protected override IDictionary<int, Hashtable> GetParticipantData(IDataHandler dh)
        {

            string selectSql = SQLSource.GenSelectSqlForDistinctParticipants(tpaId, carrierId, ein);
            IDictionary<int, Hashtable> tableData = dh.GetData(selectSql);
            return tableData;
        }
    }
}
