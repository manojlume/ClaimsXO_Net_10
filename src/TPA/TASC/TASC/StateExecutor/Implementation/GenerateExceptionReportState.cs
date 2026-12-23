
namespace CXC.TASC.StateExecutor.Implementation
{
    class GenerateExceptionReportState : CXCCore.StateExecutor.Implementation.GenerateExceptionReportState
    {
        protected override int Run()
        {
            //log = LogManager.GetLogger(this.GetType().Name);

            //Init();

            //bool filterOutCOTPharmaClaims = true;
            //string filterOutCOTPharmaClaimsStr = ParamReader.GetStateParamValue(tpaId, null, state, TASC_Constants.CONFIG_PARAM_FILTER_OUT_COT_PHARMA_CLAIMS, false);

            //if (String.IsNullOrEmpty(filterOutCOTPharmaClaimsStr))
            //{
            //    filterOutCOTPharmaClaims = Convert.ToBoolean(filterOutCOTPharmaClaimsStr);
            //}

          
            //this.selectSql = TASC_SQLSource.GenSelectSqlForExceptionReport(tpaId, filterOutCOTPharmaClaims, noOfDaysOfHistory,processedFlags, serviceTypes, eins, carriers);

            return base.Run();
        }


       
    }
}
