using System;
using System.Data;
using CXCCore;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    class InsertEligibilityFilterState : InsertFilterState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));

        private static readonly string lastNameHRASuffix = "-HRA";
        private static readonly string lastNameHRASuffixwithSpace = "- HRA";

        protected override void MassageFilterBeforeInsert(DataRow drFilter)
        {
            string payTheProvider = CoreConstants.CLIENT_INDICATOR_IN_DB_FOR_PAYTHEPROVIDER_NO;
            string payTheProviderStr = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_PAYEE_INDICATOR);
            string subscriberLastName = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_SUBSCRIBER_LAST_NAME);
            string memberLastName = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_MEMBER_LAST_NAME);

            
            if (!String.IsNullOrEmpty(payTheProviderStr))
            {
                payTheProviderStr = payTheProviderStr.Trim().ToUpper();

                if (payTheProviderStr.Equals(CoreConstants.CLIENT_INDICATOR_FOR_PAYTHEPROVIDER_YES) || payTheProviderStr.Equals(CoreConstants.CLIENT_INDICATOR_IN_DB_FOR_PAYTHEPROVIDER_YES))
                {
                    payTheProvider = CoreConstants.CLIENT_INDICATOR_IN_DB_FOR_PAYTHEPROVIDER_YES;
                }
            }
            drFilter[CoreConstants.DBCOLUMN_PAYEE_INDICATOR] = payTheProvider;

            drFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_LAST_NAME] = RemoveHRASuffix(subscriberLastName);
            drFilter[CoreConstants.DBCOLUMN_MEMBER_LAST_NAME] = RemoveHRASuffix(memberLastName);

        }


        private string RemoveHRASuffix(string lastName)
        {
            if (!String.IsNullOrEmpty(lastName))
            {
                if (lastName.Trim().EndsWith(lastNameHRASuffix, true, null))
                {
                    lastName = lastName.Substring(0, lastName.Length - 4);
                }

                if (lastName.Trim().EndsWith(lastNameHRASuffixwithSpace, true, null))
                {
                    lastName = lastName.Substring(0, lastName.Length - 5);
                }
            }

            return lastName;
        }
        
    }
}
