using System;
using CXCCore.Utility;
using log4net;
using CXCCore.Enterprise.Implementation;

namespace CXCCore.StateExecutor.Implementation
{
    public class GenerateProviderReportState : AbsGenerateReportState
    {
        protected override SqlWithParameters GetSelectSql()
        {
            return SQLSource.GenSelectSqlForProviders();
        }
    }
}
