using CXC.Elevate.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System.Data;
using System.Text;

namespace CXC.Elevate.StateExecutor.Implementation
{
    public class InsertEligibilityFilterState : CXCCore.StateExecutor.Implementation.InsertFilterState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));

        protected override void MassageFilterBeforeInsert(DataRow drFilter)
        {
            drFilter[CoreConstants.DBCOLUMN_EIN] = Elevate_Constants.CLAIM_DEFAULT_EIN;
        }

        protected override void MassageFilterAfterInsert(IDataHandler dh, string tpaId, string filterType)
        {
            int updateRunOutDateCount = dh.UpdateData(Elevate_SQLSource.GenUpdateRunOutDateForEligibilityUsingControlFile(tpaId));
            StringBuilder processedMsg = new StringBuilder("No. of eligbility records for which RunOutDate was set : ").Append(updateRunOutDateCount);
            Helper.LogAndOrWriteToConsole(log, processedMsg);
        }
    }
}