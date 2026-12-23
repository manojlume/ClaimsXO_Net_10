
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using log4net; 
using CXCCore.Utility;
 

namespace CXC.GDI.StateExecutor.Implementation
{
    class GenerateManualEmployeeWithNameMatchState : CXCCore.StateExecutor.Implementation.AbsGenerateReportState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualEmployeeWithNameMatchState));        
        protected int noOfInitialCharactersForFirstNameMatch=4;
        protected int monthsToGoBackInHistory = 15;


        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = GDI_SQLSource.GenSelectSqlForEmployeeNameMatchReport(this.LifeCycle.TPAId,  noOfInitialCharactersForFirstNameMatch, monthsToGoBackInHistory);
            return sqlWithParameters;
        }

        public override void InitFromConfig()
        {
            base.InitFromConfig();

            string strNoOfInitialCharactersForFirstNameMatch = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, this.LifeCycle.State, GDI_Constants.CONFIG_PARAM_NO_OF_INITIAL_CHARS_TO_BE_CONSIDERED_FOR_NAME_MATCH, false);

            if (!String.IsNullOrEmpty(strNoOfInitialCharactersForFirstNameMatch))
            {
                noOfInitialCharactersForFirstNameMatch = Convert.ToInt16(strNoOfInitialCharactersForFirstNameMatch);
            }


            string strmonthsToGoBackInHistory = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, this.LifeCycle.State, GDI_Constants.CONFIG_PARAM_MONTHS_TO_GO_BACK_IN_HISTORY_FOR_EMPLOYEENAME_MATCH, false);

            if (!String.IsNullOrEmpty(strmonthsToGoBackInHistory))
            {
                monthsToGoBackInHistory = Convert.ToInt16(strmonthsToGoBackInHistory);
            }

        }
    }
}





