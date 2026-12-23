using System.Data;
using CXCCore;
using CXCCore.Utility;
using CXCCore.StateExecutor.Implementation;
using log4net;
using CXCCore.Enterprise.Interface;
using System;
using System.Text;
using CXCCore.Utility.CustomException;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class InsertEligibilityFilterState : InsertFilterState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));

        protected override void MassageFilterBeforeInsert(DataRow drFilter)
        {
            if (drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE] == DBNull.Value)
            {
                string ein =Convert.ToString(drFilter[CoreConstants.DBCOLUMN_EIN]);
                throw new CXCMissingCoverageStartException(new CXCExceptionContext { EIN = ein });
            }

            drFilter[CoreConstants.DBCOLUMN_FILTER_TYPE] = PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION;
            drFilter[CoreConstants.DBCOLUMN_COVERAGE_TYPE] = PayFlex_Constants.ELIGIBILITY_COVERAGE_TYPE_EMPLOYEE_AND_ALL_DEPENDANTS;
            drFilter[CoreConstants.DBCOLUMN_GROUP_ID] = drFilter[CoreConstants.DBCOLUMN_EIN];
            SetSubscriberSSN(drFilter);
            // task # 20083 - Implemented Date changes
            SetEligibilityDates(drFilter);
        }

        protected virtual void SetSubscriberSSN(DataRow drFilter)
        {
        }

        
		protected virtual void SetEligibilityDates(DataRow drFilter)
        {
            
            DateTime benefitEffectiveDate = Convert.ToDateTime(drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE]);
            DateTime benefitTermDate = Convert.ToDateTime(drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE]);
            DateTime planStartDate = Convert.ToDateTime(drFilter[CoreConstants.DBCOLUMN_PLAN_START_DATE]);
            DateTime planEndDate = Convert.ToDateTime(drFilter[CoreConstants.DBCOLUMN_PLAN_END_DATE]);

            drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_2] = benefitEffectiveDate;
            drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_3] = benefitTermDate;


            if (benefitEffectiveDate < planStartDate)
            {
                drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE] = planStartDate;
            }

            if (benefitTermDate > planEndDate)
            {
                drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = planEndDate;
            }


            if (drFilter[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE] == DBNull.Value)
            {
                drFilter[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE] = drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE];
            }
            else
            {
                DateTime gracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE));
                drFilter[CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE] = gracePeriodEndDate;
                if (gracePeriodEndDate < benefitTermDate)
                {                   
                    drFilter[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE] = drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE];
                }

            }

        }
    }
}
