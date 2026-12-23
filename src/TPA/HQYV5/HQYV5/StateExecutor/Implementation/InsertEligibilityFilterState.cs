using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CXC.HQYV5.StateExecutor.Implementation
{
    class InsertEligibilityFilterState : CXC.PayFlex.StateExecutor.Implementation.InsertEligibilityFilterState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertEligibilityFilterState));

        protected override void InsertFeedRecord(IDataHandler dh, string sourceFileName)
        {
            IDictionary<int, IDictionary<string, object>> feedInfo = new Dictionary<int, IDictionary<string, object>>();
            IDictionary<string, object> tableRowData = new Dictionary<string, object> {
                                                                                            { CoreConstants.DBCOLUMN_TPA_ID, tpaId },
                                                                                            { CoreConstants.DBCOLUMN_CROSSOVER_DATE, DateTime.Now },
                                                                                            { CoreConstants.DBCOLUMN_TYPE, CoreConstants.FEED_TYPE_ELIGIBILITY },
                                                                                            { CoreConstants.DBCOLUMN_NAME, sourceFileName },
                                                                                       };

            feedInfo[0] = tableRowData;
            dh.InsertData(CoreConstants.TABLE_NAME_FEED, feedInfo);
        }

        protected override void SetSubscriberSSN(DataRow drFilter)
        {
            drFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_SSN] = drFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_ID];
        }

        protected override void SetEligibilityDates(DataRow drFilter)
        {
            DateTime benefitEffectiveDate = Convert.ToDateTime(drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE]);
            DateTime benefitTermDate = Convert.ToDateTime(Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE));
            DateTime gracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE));


            //NOTE: Treat GracePeriod End as Coverage End if GP End is earlier than Coverage End 
            if (gracePeriodEndDate != DateTime.MinValue && benefitTermDate != DateTime.MinValue && gracePeriodEndDate < benefitTermDate)
            {
                string participantId = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_SUBSCRIBER_ID);
                StringBuilder msg = new StringBuilder("Grace Period End Date is earlier than Coverage End Date. ")
                    .Append("Subscriber ID= ").Append(participantId)
                    .Append(", OCE= ").Append(benefitTermDate.ToShortDateString())
                    .Append(", OGP= ").Append(gracePeriodEndDate.ToShortDateString());
                log.Warn(msg.ToString());

                drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_7] = drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE];
                benefitTermDate = gracePeriodEndDate;
            }

            drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_2] = benefitEffectiveDate == DateTime.MinValue ? DBNull.Value : benefitEffectiveDate;
            drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_3] = benefitTermDate == DateTime.MinValue ? DBNull.Value : benefitTermDate;
            drFilter[CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE] = gracePeriodEndDate == DateTime.MinValue ? DBNull.Value : gracePeriodEndDate; ;
            drFilter[CoreConstants.DBCOLUMN_STATUS_INDICATOR] = HQYV5_Constants.RECORD_INTERNAL_STATUS_FROM_FEED;


        }




    }
}
