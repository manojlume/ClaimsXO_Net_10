using System;
using System.Collections;
using System.Globalization;
using CXCCore;
using CXCCore.StateExecutor.Implementation;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class GenerateBCBSIL_XOFilterState : GenerateXOFilterState
    {
        private static readonly string KEY_EFFECTIVE_YEAR = "EFFECTIVE-YEAR";
        
        protected override void MassageXOFNodeMore(Hashtable tableRowData)
        {

            string lastUpdatedDateStr = String.Format(String.Format("{0:" + dateFormatInTargetFile + "}", DateTime.Today));
            tableRowData[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE] = lastUpdatedDateStr;
            
          
            object endDateObj = tableRowData[CoreConstants.DBCOLUMN_END_DATE];
           
            DateTime endDate = DateTime.ParseExact(endDateObj.ToString(), "yyMMdd", CultureInfo.CurrentCulture);
            

            tableRowData[KEY_EFFECTIVE_YEAR] = endDate.Year.ToString().Substring(2, 2);

           
        }

        
    }
}
