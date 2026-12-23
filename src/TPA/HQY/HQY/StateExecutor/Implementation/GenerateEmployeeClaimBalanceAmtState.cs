using CXC.HQY.Utility;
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
using System.Collections;
using System.Xml.Linq;
using CXC.PayFlex.Utility;
using CXCFileWriter;
using CXC.PayFlex;

namespace CXC.HQY.StateExecutor.Implementation
{
    class GenerateEmployeeClaimBalanceAmtState : CXC.PayFlex.StateExecutor.Implementation.GenerateEmployeeClaimBalanceAmtState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateEmployeeClaimBalanceAmtState));


        protected override SqlWithParameters GetSelectSql()
        {
            string reportRunDate = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_PARAM_GEN_EMPLOYEECLAIM_BALANCEAMT, CoreConstants.CONFIG_PARAM_FOR_DATE, false);
            return HQY_SQLSource.GenSelectSqlForEmployeeClaimBalAmount(tpaId, reportRunDate);
        }


    }
}



