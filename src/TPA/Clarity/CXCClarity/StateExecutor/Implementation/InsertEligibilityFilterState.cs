using CXC.Clarity.Utility;
using CXC.PayFlex;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace CXC.Clarity.StateExecutor.Implementation
{
    public class InsertEligibilityFilterState : InsertFilterState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));
        IList<String> listOfAccountTypesToExclude = new List<String>();

        protected override void MassageFilterBeforeInsert(DataRow drFilter)
        {
            drFilter[CoreConstants.DBCOLUMN_FILTER_TYPE] = "Substantiation";

            SetSubscriberSSN(drFilter);
            SetBenefitEffectiveDate(drFilter);
            if (drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE] == DBNull.Value)
            {
                string ein = Convert.ToString(drFilter[CoreConstants.DBCOLUMN_EIN]);
                throw new CXCMissingCoverageStartException(new CXCExceptionContext { EIN = ein });
            }
            SetBenefitTermDate(drFilter);
            drFilter[CoreConstants.DBCOLUMN_GROUP_ID] = drFilter[CoreConstants.DBCOLUMN_EIN];
        }


       
        protected override void MassageFiltersBeforeInsert(IDataHandler dh, DataTable dtEligibilityFilter)
        {

            log.Info(String.Concat("No. of Eligibility rows before filtered: ", dtEligibilityFilter.Rows.Count));

            for (int i = dtEligibilityFilter.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dtEligibilityFilter.Rows[i];
                string accountType = Helper.GetStringValue(dr, CoreConstants.DBCOLUMN_BENEFIT_ID);
                if (listOfAccountTypesToExclude.Contains(accountType))
                    dr.Delete();
            }
            dtEligibilityFilter.AcceptChanges();

            log.Info(String.Concat("No. of Eligibility rows after filtered: ", dtEligibilityFilter.Rows.Count));


        }
                
        
        protected override void MassageFilterAfterInsert(IDataHandler dh, string tpaId, string filterType)
        {
            int updateCount = dh.UpdateData(Clarity_SQLSource.GenUpdateOrgGracePeriodEndDateFromEmployerData(tpaId));
            StringBuilder processedMsg = new StringBuilder("No. of record  for which OrgGracePeriodEndDate was updated after looking up the EmployerData: ").Append(updateCount);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

            updateCount = dh.UpdateData(Clarity_SQLSource.GenUpdateGracePeriodEndDate(tpaId));
            processedMsg = new StringBuilder("No. of record  for which  GracePeriodEndDate was updated: ").Append(updateCount);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

        }


        private void SetSubscriberSSN(DataRow drFilter)
        {

            string employeeSSN = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_MEMBER_SSN); //this field has original employee ssn
            string employeeId = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_MEMBER_ID); //this field has original employee Id
            drFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_SSN] = employeeSSN;
            drFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_ID] = employeeId;
            if (String.IsNullOrEmpty(employeeSSN))
            {
                drFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_SSN] = employeeId;

            }
            else if (!String.IsNullOrEmpty(employeeSSN) && !String.IsNullOrEmpty(employeeId))
            {
                //note: if employee SSN is not numeric but employee Id is numeric
                if (!employeeSSN.Trim().All(char.IsNumber) && employeeId.Trim().All(char.IsNumber))
                {
                    drFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_SSN] = employeeId;
                }

            }
        }


        private void SetBenefitTermDate(DataRow drFilter)
        {
            string terminationDate = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_USER_DEFINED_5);

            if (String.IsNullOrEmpty(terminationDate))
            {
                string coverageEndDate = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_USER_DEFINED_3);

                if (String.IsNullOrEmpty(coverageEndDate))
                {
                    string planEndDate = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_PLAN_END_DATE);
                    drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = planEndDate;
                }
                else
                {
                    drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = Helper.ConvertToDate(coverageEndDate, dateFormatInSourceFile); 
                }
            }
            else
            {
                drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = Helper.ConvertToDate(terminationDate, dateFormatInSourceFile);
            }
        }


        private void SetBenefitEffectiveDate(DataRow drFilter)
        {
            string effectiveDate = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_USER_DEFINED_4);

            if (String.IsNullOrEmpty(effectiveDate))
            {
                string coverageStartDate = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_USER_DEFINED_2);
                if (String.IsNullOrEmpty(coverageStartDate))
                {
                    string planStartDate = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_PLAN_START_DATE);
                    drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE] = planStartDate;
                }
                else
                {
                    drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE] = Helper.ConvertToDate(coverageStartDate, dateFormatInSourceFile);
                }
            }
            else
            {
                drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE] = Helper.ConvertToDate(effectiveDate, dateFormatInSourceFile);
            }
        }


        public override void InitFromConfig()
        {
            base.InitFromConfig();


            string listOfAccountTypesToExcludeStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), PayFlex_Constants.CONFIG_PARAM_MOCK_ACCOUNT_TYPES, false);
            if (!String.IsNullOrEmpty(listOfAccountTypesToExcludeStr))
            {
                listOfAccountTypesToExclude = Helper.ConvertDelimitedStringToList(listOfAccountTypesToExcludeStr);
            }


        }
    }
}
