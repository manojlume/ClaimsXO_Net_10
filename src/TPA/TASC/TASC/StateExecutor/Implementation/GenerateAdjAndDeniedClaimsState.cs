

using System;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Utility;
using log4net;


namespace CXC.TASC.StateExecutor.Implementation
{
    public class GenerateAdjAndDeniedClaimsState : CXC.TASC.StateExecutor.Implementation.GenerateClaimState
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(GenerateAdjAndDeniedClaimsState));
       
        protected override string GenClaimSelectSql(string tpaId)
        {
            return TASC_SQLSource.GenSelectSqlForAdjAndDeniedClaims(tpaId);
        }


        protected override string DetermineOutputFileName(string tpaId)
        {
            DateTime currentDate = DateTime.Now;
            string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST);
            string targetFileName = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_GENERATE_CLAIM, TASC_Constants.CONFIG_PARAM_TARGET_FILE_NAME_FOR_ADJ_AND_DENIED_CLAIMS);
            targetFileName = targetFileName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
            return targetFileName;
          
        }

    }
}
