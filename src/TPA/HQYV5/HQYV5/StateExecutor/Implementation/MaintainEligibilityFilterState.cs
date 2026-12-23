using CXC.HQYV5.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Threading;

namespace CXC.HQYV5.StateExecutor.Implementation
{
    class MaintainEligibilityFilterState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(MaintainEligibilityFilterState));
        protected string tpaId = null;


        private readonly IDataHandler dh = DataHandler.Instance;
        private bool deleteFromFeedElig = true;
        private int maxSpenddownPeriodInMonths = 24;

        protected override int Run()
        {
            int updateStatus = 0;
            try
            {
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs

                DeleteCXCGeneratedEligibilityForPreviousErrorRun();


                DeleteFromFeedTrueDuplicates();
                //DeleteFromFeedDuplicates();


                DataTable dtFromFeedEligibility = GetFromFeedEligibility(dh);
                DataTable dtCXCGeneratedEligibility = DetermineCXCGeneratedCoverages(dtFromFeedEligibility);
                #region insert CXC Generated Coverages to db 
                long insertCount = dh.InsertBulkData(dtCXCGeneratedEligibility); //Note: No need to secure since it is already encrypted
                Helper.LogAndOrWriteToConsole(log, String.Concat("No. of CXC Generated rows inserted: ", insertCount));
                #endregion insert CXC Generated Coverages to db 

                using (SqlConnection sqlConnection = dh.GetNewConnection())
                {
                    SqlTransaction transaction = dh.BeginNewTransactionForConnection(sqlConnection);
                    try
                    {

                        //SetLatestEligibilityToOld(sqlConnection, transaction);

                        SetCXCGeneratedEligibilityToLatest(sqlConnection, transaction);

                        //ResetOldEligibilityToLatest(sqlConnection, transaction);

                        //deleteFromFeedElig = false; //uncomment this when debugging/troublehooting
                        if (deleteFromFeedElig)
                        {
                            DeleteFromFeedEligibility(sqlConnection, transaction);
                        }

                        DeleteTrueDuplicatesAmongLatest(sqlConnection, transaction);
                        //DeleteDuplicatesAmongLatest(sqlConnection, transaction);


                        DeleteFullCoverageForTerminatedCoverages(sqlConnection, transaction); //this will delete a full CURRENT if there is a corresponding termed CURRENT, and a full PRIOR if there is a corresponding termed PRIOR

                        ////DeleteSqlToDeleteCoveragesWithALaterTerminationDateForCoveragesWithAModifiedTerminationDate(sqlConnection, transaction);
                        //DeleteSqlToDeleteEarlierInsertedTerminatedCoverageForCoveragesWithAModifiedTerminationDate(sqlConnection, transaction); //TODO: uncomment this later. Will do this step manually for now


                        ////DeleteSqlToDeleteCoveragesWithALaterOrNoTerminationDateForCoveragesWithAModified0315TerminationDate(sqlConnection, transaction);
                        //DeleteSqlToDeleteEarlierInsertedCoveragesWithALaterOrNoTerminationDateForCoveragesWithAModified0315TerminationDate(sqlConnection, transaction); //TODO: uncomment this later. Will do this step manually for now

                        transaction.Commit();

                    }
                    catch
                    {
                        StringBuilder processedMsg = new("Rolling back because an exception was encountered...");
                        log.Error(processedMsg);
                        Console.WriteLine(processedMsg.ToString());

                        transaction.Rollback();
                        Thread.Sleep(60);
                        Helper.LogAndOrWriteToConsole(log, "Rolled back complete");
                        throw;
                    }
                }

            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }
            return updateStatus;
        }


        private DataTable DetermineCXCGeneratedCoverages(DataTable dtFromFeedEligibility)
        {


            Helper.LogAndOrWriteToConsole(log, String.Concat("Total No. of FROMFEED rows in Eligibility file: ", dtFromFeedEligibility.Rows.Count));

            IList<String> partipantsInFromFeedEligibility = new List<String>();
            DataTable dtPriorCoverageFilter = dtFromFeedEligibility.Clone();
            foreach (DataRow drFilter in dtFromFeedEligibility.Rows)
            {
                string participantId = Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_SUBSCRIBER_ID);

                log.Info(" ");
                log.Info("Subscriber ID: " + Helper.Decrypt(participantId));

                if (!String.IsNullOrEmpty(participantId))
                {
                    DateTime unrestrictedBenefitTermDate = Convert.ToDateTime(Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE)); //as it came in the feed
                    DateTime restrictedBenefitTermDate = DateTime.MinValue;

                    if (IsAMidYearVoluntaryRetirementCoverage(drFilter))
                    {
                        restrictedBenefitTermDate = new DateTime(DateTime.Today.Year, 12, 31);
                        drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_7] = drFilter[CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE]; //preserve OGP                        
                        drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_6] = unrestrictedBenefitTermDate; //preserve OCE
                        drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_3] = restrictedBenefitTermDate; //save restricted OCE  
                        drFilter[CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE] = restrictedBenefitTermDate;  //save restricted OCE  
                        drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = restrictedBenefitTermDate;  
                        drFilter[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE] = restrictedBenefitTermDate;
                        log.Info("RestrictedBenefitTermDate for a Mid Year Voluntary Retirement Coverage: " + restrictedBenefitTermDate.ToShortDateString());
                    }
                    else
                    {
                        restrictedBenefitTermDate = GetRestrictedBenefitTermDate(drFilter);    
                       
                        if (restrictedBenefitTermDate != DateTime.MinValue && restrictedBenefitTermDate != unrestrictedBenefitTermDate)
                        {
                            drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_6] = unrestrictedBenefitTermDate;
                            drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = restrictedBenefitTermDate;
                            drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_3] = drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE];
                        }
                    }
                    ValidateInputEligibility(drFilter);
                    if (!partipantsInFromFeedEligibility.Contains(participantId))
                    {
                        partipantsInFromFeedEligibility.Add(participantId);
                    }

                    DateTime planStartDate = Convert.ToDateTime(drFilter[CoreConstants.DBCOLUMN_PLAN_START_DATE]); //as it came in the feed
                    DateTime benefitEffectiveDate = Convert.ToDateTime(drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE]); //as it came in the feed
                    DateTime benefitTermDate = Convert.ToDateTime(Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE)); //as it came in the feed
                    DateTime gracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drFilter, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE)); //as it came in the feed
                    DateTime orgBenefitEffectiveDate = benefitEffectiveDate;
                    DateTime orgBenefitTermDate = benefitTermDate;
                    DateTime orgGracePeriodEndDate = gracePeriodEndDate;




                    if (benefitTermDate != DateTime.MinValue)
                    {
                        if (gracePeriodEndDate == DateTime.MinValue
                            || !((benefitTermDate.Month == 12 && benefitTermDate.Day == 31) || (benefitTermDate.Month == 3 && benefitTermDate.Day == 15))
                            || ((benefitTermDate.Month == 3 && benefitTermDate.Day == 15) && (gracePeriodEndDate.Month == 12 && gracePeriodEndDate.Day == 31) && gracePeriodEndDate.Year == benefitTermDate.Year)
                            || ((benefitTermDate.Month == 3 && benefitTermDate.Day == 15) && (gracePeriodEndDate.Month == 03 && gracePeriodEndDate.Day == 15) && gracePeriodEndDate.Year == benefitTermDate.Year + 1)
                            )
                        {
                            gracePeriodEndDate = benefitTermDate;
                        }

                    }

                    // Note - this is for open-ended or 12 month
                    if (CoverageIs12MonthMidYearPlan(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate) 
                        || (CoverageIs12MonthMidYearPlanBasedOnPlanStart(planStartDate, orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate) && orgBenefitEffectiveDate.Year == DateTime.Today.Year && gracePeriodEndDate.Year == DateTime.Today.Year + 2)
                        )
                    {

                        if (!CoverageIs12MonthMidYearPlan(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate))
                        {
                                //New Hire in CY with a Mid-year 12-month Plan with OGP in CY+2. New Hire is after Plan Start date in CY
                                string msg = "New Hire in current year with a Mid-year 12-month Plan with OGP in current year + 2: ";
                                msg = String.Concat(msg, "PS= ", planStartDate.ToShortDateString() , ", OCS= " , orgBenefitEffectiveDate.ToShortDateString() , ", OCE= " , orgBenefitTermDate.ToShortDateString() , ", OGP= " , orgGracePeriodEndDate.ToShortDateString());
                                log.Info(msg);
 
                        }
                        benefitEffectiveDate = GetBenefitEffectiveDateInLatestCoverageFor12MonthMidYearPlans(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate, gracePeriodEndDate);
                        gracePeriodEndDate = DetermineGracePeriodEndDateFor12MonthMidYearCurrentCoverage(orgBenefitTermDate, orgGracePeriodEndDate, benefitEffectiveDate);
                    }
                    //if (orgGracePeriodEndDate == DateTime.MinValue)
                    else
                    {
                        if (gracePeriodEndDate == DateTime.MinValue)
                        {
                            //if OGP is a blank and OCE is not an actual termination date
                            benefitEffectiveDate = GetBenefitEffectiveDateInLatestCoverageForOpenEndedPlan(orgBenefitEffectiveDate, gracePeriodEndDate);
                            gracePeriodEndDate = DetermineGracePeriodEndDateForCurrentCoverage(orgBenefitEffectiveDate, benefitEffectiveDate, gracePeriodEndDate);
                        }
                        else //OGP is specified, or if OCE is an actual termination date
                        {
                            //gracePeriodEndDate = GetRestrictedBenefitTermDateForCalPlanWithNoTerminationDate(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate, gracePeriodEndDate);
                            benefitEffectiveDate = GetBenefitEffectiveDateInLatestCoverageForPlansWithGracePeriodEndDate(orgBenefitEffectiveDate, gracePeriodEndDate);
                        }


                        //if (benefitEffectiveDate.Year == DateTime.Today.Year && gracePeriodEndDate == new DateTime(DateTime.Today.Year + 1, 12, 31))
                        //{
                        //    gracePeriodEndDate = new DateTime(DateTime.Today.Year, 12, 31);
                        //}
                        if (benefitEffectiveDate.Year < DateTime.Today.Year + 1 && gracePeriodEndDate.Year == DateTime.Today.Year + 1 && !(gracePeriodEndDate.Month == 3 && gracePeriodEndDate.Day == 15)) // CCS is CY or earlier and CGP is in next year and is not 03/15 (happens when OCE is 12/31/CY+1 or OCE is a term date in CY +1)
                        {
                            gracePeriodEndDate = new DateTime(DateTime.Today.Year, 12, 31);
                        }
                        else if (benefitEffectiveDate.Year == DateTime.Today.Year && gracePeriodEndDate.Year == DateTime.Today.Year + 2 && (gracePeriodEndDate.Month == 3 && gracePeriodEndDate.Day == 15))// CCS is CY and  CGP is in year after next and is 03/15 (happens when OCE is 12/31/CY+1 and OGP is 03/15/CY+2)
                        {
                            gracePeriodEndDate = gracePeriodEndDate.AddYears(-1);
                        }
                    }

                    //for current coverage
                    drFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE] = benefitEffectiveDate;
                    drFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = gracePeriodEndDate;
                    drFilter[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE] = gracePeriodEndDate;
                    drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_5] = drFilter[CoreConstants.DBCOLUMN_ID];

                    bool addedPriorCoverage;
                    if (CoverageIs12MonthMidYearPlan(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate) || (CoverageIs12MonthMidYearPlanBasedOnPlanStart(planStartDate, orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate) && orgBenefitEffectiveDate.Year == DateTime.Today.Year && gracePeriodEndDate.Year == DateTime.Today.Year + 2))
                    {
                        addedPriorCoverage = Determine12MonthMidYearPriorCoverage(dtPriorCoverageFilter, drFilter, orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate);
                    }
                    else
                    {
                        //for prior coverage
                        addedPriorCoverage = DeterminePriorCoverage(dtPriorCoverageFilter, drFilter, orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate);
                    }


                    //for current coverage
                    drFilter[CoreConstants.DBCOLUMN_USER_DEFINED_4] = HQYV5_Constants.ELIGIBILITY_RECORD_TYPE_CURRENT;
                    drFilter[CoreConstants.DBCOLUMN_STATUS_INDICATOR] = HQYV5_Constants.RECORD_INTERNAL_STATUS_CXC_GENERATED;
                    drFilter[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE] = DateTime.Now;
                    drFilter[CoreConstants.DBCOLUMN_ID] = DBNull.Value;


                    VerifyCXCGeneratedCoverages(drFilter, dtPriorCoverageFilter, addedPriorCoverage);
                }
            }
            Helper.LogAndOrWriteToConsole(log, String.Concat("Total No. of CXC Generated PriorCoverages : ", dtPriorCoverageFilter.Rows.Count));
            dtFromFeedEligibility.Merge(dtPriorCoverageFilter);
            Helper.LogAndOrWriteToConsole(log, String.Concat("Total No. of rows after Merge: ", dtFromFeedEligibility.Rows.Count));
            Helper.LogAndOrWriteToConsole(log, String.Concat("Total No. distinct participants in FROMFEED Eligibilty: ", partipantsInFromFeedEligibility.Count));

            return dtFromFeedEligibility;

        }

        private static bool CoverageIs12MonthMidYearPlan(DateTime orgBenefitEffectiveDate, DateTime orgBenefitTermDate, DateTime orgGracePeriodEndDate)
        {
            bool coverageIs12MonthMidYearPlan = false;
            if (!(orgBenefitEffectiveDate.Month == 1 && orgBenefitEffectiveDate.Day == 1))
            {
                if (orgBenefitTermDate == DateTime.MinValue && orgGracePeriodEndDate == DateTime.MinValue)
                {
                    coverageIs12MonthMidYearPlan = false;
                }
                else
                {
                    for (int i = 12; i <= 96; i += 12)
                    {
                        if ((orgBenefitEffectiveDate.AddMonths(i).AddMonths(2).AddDays(15).AddDays(-1) == orgGracePeriodEndDate) || (orgBenefitEffectiveDate.AddMonths(i).AddDays(-1) == orgGracePeriodEndDate))
                        {
                            coverageIs12MonthMidYearPlan = true;
                            break;
                        }
                        else if ((orgBenefitEffectiveDate.AddMonths(i).AddMonths(2).AddDays(15).AddDays(-1) == orgBenefitTermDate) || (orgBenefitEffectiveDate.AddMonths(i).AddDays(-1) == orgBenefitTermDate))
                        {
                            coverageIs12MonthMidYearPlan = true;
                            break;
                        }
                    }
                }
            }
            return coverageIs12MonthMidYearPlan;
        }


        private static bool CoverageIs12MonthMidYearPlanBasedOnPlanStart(DateTime planStartDate, DateTime orgBenefitEffectiveDate, DateTime orgBenefitTermDate, DateTime orgGracePeriodEndDate)
        {
            bool coverageIs12MonthMidYearPlan = false;
            if (!(planStartDate.Month == 1 && planStartDate.Day == 1))
            {
                if (orgBenefitTermDate == DateTime.MinValue && orgGracePeriodEndDate == DateTime.MinValue)
                {
                    coverageIs12MonthMidYearPlan = false;
                }
                else
                {
                    for (int i = 12; i <= 96; i += 12)
                    {
                        if ((planStartDate.AddMonths(i).AddMonths(2).AddDays(15).AddDays(-1) == orgGracePeriodEndDate) || (planStartDate.AddMonths(i).AddDays(-1) == orgGracePeriodEndDate))
                        {
                            coverageIs12MonthMidYearPlan = true;
                            break;
                        }
                        else if ((planStartDate.AddMonths(i).AddMonths(2).AddDays(15).AddDays(-1) == orgBenefitTermDate) || (planStartDate.AddMonths(i).AddDays(-1) == orgBenefitTermDate))
                        {
                            coverageIs12MonthMidYearPlan = true;
                            break;
                        }
                    }
                }
            }

            //if (coverageIs12MonthMidYearPlan == true)
            //{
            //    log.Info("Mid year new hire future OrgGracePeriodEndDate.");

            //    StringBuilder processedMsg = new("PlanStartDate: " + planStartDate.ToShortDateString() + ", OrgBenefitEffectiveDate: " + orgBenefitEffectiveDate.ToShortDateString() + ", OrgBenefitTermDate: " + orgBenefitTermDate.ToShortDateString() + ", OrgGracePeriodEndDate: " + orgGracePeriodEndDate.ToShortDateString());
            //    log.Info(processedMsg);
            //}

            return coverageIs12MonthMidYearPlan;
        }


        private static bool Determine12MonthMidYearPriorCoverage(DataTable dtPriorCoverageFilter, DataRow drCurrentCoverageFilter, DateTime orgBenefitEffectiveDate, DateTime orgBenefitTermDate, DateTime orgGracePeriodEndDate)
        {
            bool addedPriorCoverage = false;
            DateTime curBenefitEffectiveDate = Convert.ToDateTime(drCurrentCoverageFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE]);
            DateTime curGracePeriodEndDate = Convert.ToDateTime(drCurrentCoverageFilter[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE]);

            DateTime priorBenefitEffectiveDate = curBenefitEffectiveDate.AddYears(-1);

            if (priorBenefitEffectiveDate >= orgBenefitEffectiveDate)
            {
                DataRow drPriorCoverageFilter = dtPriorCoverageFilter.NewRow();
                drPriorCoverageFilter.ItemArray = drCurrentCoverageFilter.ItemArray;

                DateTime priorGracePeriodEndDate = curGracePeriodEndDate.AddYears(-1);
                if (orgGracePeriodEndDate != DateTime.MinValue && orgGracePeriodEndDate > orgBenefitTermDate)
                {
                    priorGracePeriodEndDate = orgGracePeriodEndDate.AddYears(-1);
                }
                if (priorGracePeriodEndDate.Year >= DateTime.Today.Year - 1)
                {
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE] = priorBenefitEffectiveDate;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = priorGracePeriodEndDate;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE] = priorGracePeriodEndDate;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_USER_DEFINED_4] = HQYV5_Constants.ELIGIBILITY_RECORD_TYPE_PRIOR;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_STATUS_INDICATOR] = HQYV5_Constants.RECORD_INTERNAL_STATUS_CXC_GENERATED;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE] = DateTime.Now;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_USER_DEFINED_5] = drCurrentCoverageFilter[CoreConstants.DBCOLUMN_USER_DEFINED_5];
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_ID] = DBNull.Value;
                    dtPriorCoverageFilter.Rows.Add(drPriorCoverageFilter);
                    addedPriorCoverage = true;
                }
            }
            return addedPriorCoverage;
        }

        private static bool DeterminePriorCoverage(DataTable dtPriorCoverageFilter, DataRow drCurrentCoverageFilter, DateTime orgBenefitEffectiveDate, DateTime orgBenefitTermDate, DateTime orgGracePeriodEndDate)
        {
            bool addedPriorCoverage = false;
            DateTime curBenefitEffectiveDate = Convert.ToDateTime(drCurrentCoverageFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE]);
            DateTime curGracePeriodEndDate = Convert.ToDateTime(drCurrentCoverageFilter[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE]);

            DateTime priorBenefitEffectiveDate = curBenefitEffectiveDate.AddYears(-1);
            if (!(orgBenefitEffectiveDate.Month == 1 && orgBenefitEffectiveDate.Day == 1)) //mid year plan
            {
                if (priorBenefitEffectiveDate.Year == orgBenefitEffectiveDate.Year) // first year of midyear plan
                {
                    priorBenefitEffectiveDate = new DateTime(priorBenefitEffectiveDate.Year, orgBenefitEffectiveDate.Month, orgBenefitEffectiveDate.Day);
                }
                else
                {
                    priorBenefitEffectiveDate = new DateTime(priorBenefitEffectiveDate.Year, 1, 1);
                }
            }


            if (priorBenefitEffectiveDate >= orgBenefitEffectiveDate)
            {
                DataRow drPriorCoverageFilter = dtPriorCoverageFilter.NewRow();
                drPriorCoverageFilter.ItemArray = drCurrentCoverageFilter.ItemArray;


                DateTime priorGracePeriodEndDate;
                if (orgBenefitTermDate.Year == DateTime.Today.Year + 1 && (orgGracePeriodEndDate.Month == 3 && orgGracePeriodEndDate.Day == 15)) //if actual termination date is in future year and has GP
                {
                    priorGracePeriodEndDate = new DateTime(DateTime.Today.Year, 03, 15);
                }
                else if (!(curGracePeriodEndDate.Month == 12 && curGracePeriodEndDate.Day == 31) && !(curGracePeriodEndDate.Month == 3 && curGracePeriodEndDate.Day == 15))  //if it has a termination date , then PGP should be 15-Mar of current cov year if TD>=03/15 and has GP, else 31 Dec of prev year
                {
                    if ((curGracePeriodEndDate >= new DateTime(curGracePeriodEndDate.Year, 03, 15)) && orgGracePeriodEndDate.Month == 3 && orgGracePeriodEndDate.Day == 15)
                    {
                        priorGracePeriodEndDate = new DateTime(curGracePeriodEndDate.AddYears(-1).Year, 12, 31).AddMonths(2).AddDays(15); //apply grace period
                    }
                    else
                    {
                        priorGracePeriodEndDate = new DateTime(curGracePeriodEndDate.Year - 1, 12, 31);
                    }

                }
                else if (orgBenefitEffectiveDate.Month == 1 && orgBenefitEffectiveDate.Day == 1) // cal plan with no termination date
                {
                    if ((curGracePeriodEndDate.Month == 12 && curGracePeriodEndDate.Day == 31) || (curGracePeriodEndDate.Month == 3 && curGracePeriodEndDate.Day == 15))
                    {
                        priorGracePeriodEndDate = curGracePeriodEndDate.AddYears(-1);
                    }
                    else
                    {
                        priorGracePeriodEndDate = new DateTime(curGracePeriodEndDate.AddYears(-1).Year, 12, 31).AddMonths(2).AddDays(15);
                    }
                }
                else  //mid year plan with no termination date
                {
                    if (curGracePeriodEndDate.Month == 3 && curGracePeriodEndDate.Day == 15)
                    {
                        if (curGracePeriodEndDate.Year > curBenefitEffectiveDate.Year)
                        {
                            priorGracePeriodEndDate = new DateTime(curGracePeriodEndDate.AddYears(-1).Year, 3, 15);
                        }
                        else
                        {
                            priorGracePeriodEndDate = new DateTime(curGracePeriodEndDate.Year, 03, 15);
                        }
                    }
                    else
                    {
                        priorGracePeriodEndDate = new DateTime(curGracePeriodEndDate.AddYears(-1).Year, 12, 31);
                        if (curGracePeriodEndDate.Year > curBenefitEffectiveDate.Year)
                        {
                            priorGracePeriodEndDate = new DateTime(curGracePeriodEndDate.AddYears(-2).Year, 12, 31);
                        }
                    }
                }



                if (priorGracePeriodEndDate.Year >= DateTime.Today.Year - 1)
                {
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE] = priorBenefitEffectiveDate;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_BENEFIT_TERMINATION_DATE] = priorGracePeriodEndDate;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE] = priorGracePeriodEndDate;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_USER_DEFINED_4] = HQYV5_Constants.ELIGIBILITY_RECORD_TYPE_PRIOR;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_STATUS_INDICATOR] = HQYV5_Constants.RECORD_INTERNAL_STATUS_CXC_GENERATED;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE] = DateTime.Now;
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_USER_DEFINED_5] = drCurrentCoverageFilter[CoreConstants.DBCOLUMN_USER_DEFINED_5];
                    drPriorCoverageFilter[CoreConstants.DBCOLUMN_ID] = DBNull.Value;
                    dtPriorCoverageFilter.Rows.Add(drPriorCoverageFilter);
                    addedPriorCoverage = true;
                }
            }
            return addedPriorCoverage;

        }

        //private static DateTime GetRestrictedBenefitTermDateForMidYear12M(DataRow drFromFeedEligibility)
        //{
        //    DateTime orgBenefitEffectiveDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_USER_DEFINED_2));
        //    DateTime orgBenefitTermDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_USER_DEFINED_3));
        //    DateTime orgGracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE));

        //    DateTime restrictedBenefitTermDate = orgBenefitTermDate;

        //    if (CoverageIs12MonthMidYearPlan(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate))
        //    {
        //        DateTime gracePeriodEndDate = orgGracePeriodEndDate == DateTime.MinValue ? orgBenefitTermDate : orgGracePeriodEndDate;

        //        if (gracePeriodEndDate.Year == DateTime.Today.Year + 1)
        //        {
        //            if (!(gracePeriodEndDate.Month == 01 && gracePeriodEndDate.Day == 15) && !(gracePeriodEndDate.Month == 02 && gracePeriodEndDate.Day == 15))
        //            {
        //                restrictedBenefitTermDate = gracePeriodEndDate.AddYears(-1);
        //                log.Info("restrictedBenefitTermDate : " + restrictedBenefitTermDate.ToShortDateString());
        //            }

        //        }
        //    }

        //    return restrictedBenefitTermDate;
        //}

        private DateTime GetRestrictedBenefitTermDate(DataRow drFromFeedEligibility)
        {
            // We restrict/shrink BenefitTermDate only if all of the following conditions are satisfied:
            //  orgBenefitTermDate is later than next year
            //  orgGracePeriodEndDate is blank.
            //  orgBenefitEffectiveDate is less than equal to current year 
            //  orgBenefitTermDate = 12/31 or 03/15 in CurrentYear+2, or any date > CurrentYear+2  

            // Note: This method will impact only Cal Year Plans and MidYEar YearEnd Plans.
            // For MidYear 12M plans, orgBenefitTermDate will never be 12/31 or 03/15. So this method will not have any effect on MidYear 12M plans.
            // Also note that for a MidYear 12M Plan with actual termination date of 12/31 or 03/15, the OCEY will never be > CY+1. So even in this case this method will not have any effect on MidYear 12M plans.

            // We have got really future dates today for both Cal-Year Plan and Mid-Year Plan. Really future dates received till date: 20301231, 20991231, 20990101, 20251231. Max orgBenefitTermDate otherwise received is 20241231
            // Note: In 2023, if we get an orgBenefitTermDate which is a non-12/15 and a non-03/15 of 2026 or later we restrict.
            //   But in 2023, if we get an orgBenefitTermDate which is a non-12/15 and a non-03/15 of 2025 we will not restrict for now since we want it to fail during input validation so that we can do further analysis, since we are not expecting this scenario to happen.

            DateTime orgBenefitEffectiveDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_USER_DEFINED_2));
            DateTime orgBenefitTermDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_USER_DEFINED_3));
            DateTime orgGracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE));

            DateTime restrictedBenefitTermDate = orgBenefitTermDate;

            if (CoverageHasSpenddownPeriod(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate) && orgBenefitTermDate.Year == DateTime.Today.Year + 2)
            {
                restrictedBenefitTermDate = new DateTime(DateTime.Today.Year, 12, 31);
                log.Info("RestrictedBenefitTermDate for a SpendDown Period: " + restrictedBenefitTermDate.ToShortDateString());
            }
            else if (orgBenefitTermDate.Year > DateTime.Today.Year + 1 && orgBenefitEffectiveDate.Year <= DateTime.Today.Year && orgGracePeriodEndDate == DateTime.MinValue) 
            {
                //if ((orgBenefitTermDate.Month == 12 && orgBenefitTermDate.Day == 31) || (orgBenefitTermDate.Month == 03 && orgBenefitTermDate.Day == 15)) // It is not a term date as it cannot be in a really future year
                //{
                    // assumption here is it is either a cal plan or a mid year YE plan in this case because it cannot be a mid yar 12M plan
                    if (orgBenefitTermDate.Month == 12 && orgBenefitTermDate.Day == 31)
                    {
                        restrictedBenefitTermDate = new DateTime(DateTime.Today.Year, 12, 31);
                        log.Info("RestrictedBenefitTermDate for a Very Future End Date: " +  restrictedBenefitTermDate.ToShortDateString());
                    }
                    else if (orgBenefitTermDate.Month == 03 && orgBenefitTermDate.Day == 15)
                    {
                        restrictedBenefitTermDate = new DateTime(DateTime.Today.Year + 1, 3, 15);
                        log.Info("RestrictedBenefitTermDate for a Very Future End Date: " + restrictedBenefitTermDate.ToShortDateString());
                    }
                    //else if (orgBenefitEffectiveDate.Month == 01 && orgBenefitEffectiveDate.Day == 01 && orgBenefitTermDate.Year == DateTime.Today.Year + 2) //Only for Cal-Year Plans
                    //{
                    //    restrictedBenefitTermDate = new DateTime(DateTime.Today.Year + 1, 3, 15);
                    //    log.Info("restrictedBenefitTermDate : " + restrictedBenefitTermDate.ToShortDateString());
                    //}
                    else if (orgBenefitTermDate.Year > DateTime.Today.Year + 2) 
                    {
                        restrictedBenefitTermDate = new DateTime(DateTime.Today.Year, 12, 31);
                        log.Info("RestrictedBenefitTermDate for a Very Future End Date: " + restrictedBenefitTermDate.ToShortDateString());
                    }

            }

            return restrictedBenefitTermDate;
        }



      

        private bool IsAMidYearVoluntaryRetirementCoverage(DataRow drFromFeedEligibility)
        {
            //For a coverage to be treated as MidYearVoluntaryRetirementCoverage , it has to satisfy all the below conditions
            //OCEY > CY + 1 end date is a future date (not next year)
            //OCSY <= CY (current year is the same as start year or later)
            //OGP = OCE  (end date and grace period end are the same)
            //OCS is not 01/01 (mid year plan)
            //OGP > CD (current date is earlier than end date/grace period end)
            

            bool isAMidYearVoluntaryRetirementCoverage = false;
            DateTime orgBenefitEffectiveDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_USER_DEFINED_2));
            DateTime orgBenefitTermDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_USER_DEFINED_3));
            DateTime orgGracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE));

            if (orgBenefitTermDate.Year > DateTime.Today.Year + 1 && orgBenefitEffectiveDate.Year <= DateTime.Today.Year && orgGracePeriodEndDate == orgBenefitTermDate) //very future end date but with OGP=OCE
            {
                //MidYear Plan, with a future end date, with GP
                //--PlanStart: 20201001
                //--PlanEnd: 20300930
                //--Coverage Start: 20201001
                //--Coverage End: 20300930
                //--Grace Period End: 20300930
                //--Current Date  : 20260526
                log.Info("Very Future end date but with OGP");
                if (!(orgBenefitEffectiveDate.Month == 1 && orgBenefitEffectiveDate.Day == 1) && orgGracePeriodEndDate > DateTime.Today) // MidYear Plan
                {
                    log.Info("Is a Mid Year Plan and Current Date is earlier than End Date / Grace Period");
                    log.Info("IsAMidYearVoluntaryRetirementCoverage: True");
                    isAMidYearVoluntaryRetirementCoverage = true;
                }

            }

            return isAMidYearVoluntaryRetirementCoverage;
        }






        //private static DateTime GetRestrictedBenefitTermDateForCalPlanWithNoTerminationDate(DateTime orgBenefitEffectiveDate, DateTime orgBenefitTermDate, DateTime orgGracePeriodEndDate, DateTime gracePeriodEndDate)
        //{
        //    // we restrict the BenefitTermDate for Cal plan with no termination date and orgBenefitTermDate is later than next year and orgGracePeriodEndDate is blank.
        //    // And orgBenefitEffectiveDate is less than equal to current year only then it will restrict it.
        //    DateTime restrictedBenefitTermDate = gracePeriodEndDate;
        //    if (orgBenefitEffectiveDate.Month == 1 && orgBenefitEffectiveDate.Day == 1 && orgBenefitEffectiveDate.Year <= DateTime.Today.Year)
        //    {
        //        if (orgBenefitTermDate.Year > DateTime.Today.Year + 1)
        //        {
        //            if (orgGracePeriodEndDate == DateTime.MinValue)
        //            {
        //                if (orgBenefitTermDate.Month == 12 && orgBenefitTermDate.Day == 31)
        //                {
        //                    restrictedBenefitTermDate = new DateTime(DateTime.Today.Year, 12, 31);
        //                }
        //                else if (orgBenefitTermDate.Month == 03 && orgBenefitTermDate.Day == 15)
        //                {
        //                    restrictedBenefitTermDate = new DateTime(DateTime.Today.Year + 1, 3, 15);
        //                }
        //            }
        //            else
        //            {
        //                // TODO - we may have to support this in future.
        //            }
        //        }
        //    }
        //    return restrictedBenefitTermDate;
        //}


        private static DateTime GetBenefitEffectiveDateInLatestCoverageForOpenEndedPlan(DateTime orgBenefitEffectiveDate, DateTime gracePeriodEndDate)
        {
            log.Info("Inside GetBenefitEffectiveDateInLatestCoverageForOpenEndedPlan() ");
            //if OGP is a blank and OCE is not an actual termination date
            //Note: gracePeriodEndDate at this point will be blank

            DateTime benefitEffectiveDate = orgBenefitEffectiveDate;
            if (gracePeriodEndDate != DateTime.MinValue && gracePeriodEndDate < DateTime.Today.AddYears(-1)) // very old GP, should never happen //TODO: is this required? will not gracePeriodEndDate be min value at this point?
            {
                log.Warn("Very old Original Coverage End or Original Grace Period End date. GracePeriodEndDate :" + (gracePeriodEndDate == DateTime.MinValue ? "" : gracePeriodEndDate.ToShortDateString()));
            }
            else if (orgBenefitEffectiveDate > DateTime.Today) // CS will never be a future date
            {
                log.Warn("Original Coverage Start date is a future date. Original BenefitEffectiveDate :" + orgBenefitEffectiveDate.ToShortDateString());
            }
            else if (orgBenefitEffectiveDate.Year == DateTime.Today.Year) // CS year is current year
            {
                //do nothing
            }
            else if (orgBenefitEffectiveDate.Month == 1 && orgBenefitEffectiveDate.Day == 1) // CS of Cal Plan is a past year  
            {
                benefitEffectiveDate = new DateTime(DateTime.Today.Year, 1, 1);
            }
            else // CS of mid year plan is a past year
            {
                log.Info("In mid-year plan block of GetBenefitEffectiveDateInLatestCoverageForOpenEndedPlan() ");
                if (orgBenefitEffectiveDate.Year < DateTime.Today.Year) // CS of mid year plan is earlier than last year
                {
                    benefitEffectiveDate = new DateTime(DateTime.Today.Year, 1, 1);
                }
                else //TODO: will it ever come here? can we remove this?
                {
                    benefitEffectiveDate = orgBenefitEffectiveDate;
                }
            }

            return benefitEffectiveDate;
        }


        private static DateTime GetBenefitEffectiveDateInLatestCoverageFor12MonthMidYearPlans(DateTime orgBenefitEffectiveDate, DateTime orgBenefitTermDate, DateTime orgGracePeriodEndDate, DateTime gracePeriodEndDate)
        {
            log.Info("Inside GetBenefitEffectiveDateInLatestCoverageFor12MonthMidYearPlans() ");

            // Note - it will only come in this method if it is a 12 month or 14 month mid-year plan
            DateTime benefitEffectiveDate = orgBenefitEffectiveDate;
            if (gracePeriodEndDate != DateTime.MinValue && gracePeriodEndDate < DateTime.Today.AddYears(-1)) // very old GP, should never happen
            {
                log.Warn("Very old Original Coverage End or Original Grace Period End date. GracePeriodEndDate :" + (gracePeriodEndDate == DateTime.MinValue ? "" : gracePeriodEndDate.ToShortDateString()));
            }
            else if (orgBenefitEffectiveDate > DateTime.Today) // OCS will never be a future date
            {
                log.Warn("Original Coverage Start date is a future date.  Original BenefitEffectiveDate :" + orgBenefitEffectiveDate.ToShortDateString());
            }
            else if (gracePeriodEndDate == DateTime.MinValue)
            {
                benefitEffectiveDate = new(DateTime.Today.Year, orgBenefitEffectiveDate.Month, orgBenefitEffectiveDate.Day);
            }
            else
            {
                //FromFeed Coverage: 7 / 1 / 2015 thru 6 / 30 / 2023 with GP
                //CXC generated Current Coverage: 7 / 1 / 2015 thru 6 / 30 / 2023

                //FromFeed Coverage: 7 / 1 / 2020 thru 9 / 15 / 2022 with GP 9 / 15 / 2022
                //CXC generated Current Coverage: 7 / 1 / 2020 thru 9 / 15 / 2022
                log.Info("In the calculation block of GetBenefitEffectiveDateInLatestCoverageFor12MonthMidYearPlans() ");
                DateTime potentialCurrentYearCoverageStart = orgBenefitEffectiveDate;//new(DateTime.Today.Year, orgBenefitEffectiveDate.Month, orgBenefitEffectiveDate.Day);
                do
                {
                    //if (orgGracePeriodEndDate == DateTime.MinValue && potentialCurrentYearCoverageStart.AddMonths(12).AddDays(-1) == orgBenefitTermDate)
                    //{
                    //    benefitEffectiveDate = potentialCurrentYearCoverageStart;
                    //    break;
                    //}
                    //else if (potentialCurrentYearCoverageStart.AddMonths(12).AddDays(-1) == orgGracePeriodEndDate || potentialCurrentYearCoverageStart.AddMonths(14).AddDays(15).AddDays(-1) == orgGracePeriodEndDate)
                    if (potentialCurrentYearCoverageStart.AddMonths(12).AddDays(-1) == gracePeriodEndDate || potentialCurrentYearCoverageStart.AddMonths(14).AddDays(15).AddDays(-1) == gracePeriodEndDate)
                    {
                        //potentialCurrentYearCoverageStart = potentialCurrentYearCoverageStart.AddYears(-1);
                        benefitEffectiveDate = potentialCurrentYearCoverageStart;
                        break;
                    }
                    else if (potentialCurrentYearCoverageStart.AddMonths(12).AddDays(-1) == orgGracePeriodEndDate || potentialCurrentYearCoverageStart.AddMonths(14).AddDays(15).AddDays(-1) == orgGracePeriodEndDate)
                    {
                        //FromFeed Coverage: 20210701  thru 20240531 with GP 20240630
                        //FromFeed Coverage: 20210701  thru 20240531 with GP 20240915
                        //FromFeed Coverage: 20210701  thru 20230531 with GP 20230630
                        //FromFeed Coverage: 20210701  thru 20230531 with GP 20230915

                        benefitEffectiveDate = potentialCurrentYearCoverageStart;
                        if(gracePeriodEndDate != DateTime.MinValue && benefitEffectiveDate > gracePeriodEndDate)
                        {
                            //FromFeed Coverage: 7 / 1 / 2022 thru 1 / 31 / 2023 with GP 6 / 30 / 2024
                            //FromFeed Coverage: 7 / 1 / 2022 thru 10 / 31 / 2022 with GP 6 / 30 / 2024

                            benefitEffectiveDate = benefitEffectiveDate.AddYears(benefitEffectiveDate.Year == gracePeriodEndDate.Year ? -1 : -(benefitEffectiveDate.Year - gracePeriodEndDate.Year));
                        }
                        break;
                    }
                    else
                    {
                        potentialCurrentYearCoverageStart = potentialCurrentYearCoverageStart.AddYears(1);
                    }
                } while (potentialCurrentYearCoverageStart.Year <= DateTime.Today.Year);
            }
            return benefitEffectiveDate;
        }



        private static DateTime GetBenefitEffectiveDateInLatestCoverageForPlansWithGracePeriodEndDate(DateTime orgBenefitEffectiveDate, DateTime gracePeriodEndDate)
        {
            log.Info("Inside GetBenefitEffectiveDateInLatestCoverageForPlansWithGracePeriodEndDate() ");
            //OGP is specified, or if OCE is an actual termination date
            //Note: gracePeriodEndDate at this point will have the actual termination date (if there is one) or else OGP

            DateTime benefitEffectiveDate = orgBenefitEffectiveDate;
            if (gracePeriodEndDate < DateTime.Today.AddYears(-1)) // very old GP, should never happen
            {
                log.Warn("Very old Original Coverage End or Original Grace Period End date. GracePeriodEndDate :" + (gracePeriodEndDate == DateTime.MinValue ? "" : gracePeriodEndDate.ToShortDateString()));
            }
            else if (orgBenefitEffectiveDate > DateTime.Today) // OCS will never be a future date
            {
                log.Warn("Original Coverage Start date is a future date.  Original BenefitEffectiveDate :" + orgBenefitEffectiveDate.ToShortDateString());
            }
            else if (orgBenefitEffectiveDate.Year == DateTime.Today.Year) // CS year is current year
            {
                //do nothing
            }
            else if (orgBenefitEffectiveDate.Month == 1 && orgBenefitEffectiveDate.Day == 1)  // CS of Cal Plan is in a past year 
            {
                log.Info("CS of Cal Plan is in a past year ");

                DateTime potentialCurrentYearCoverageStart = new(DateTime.Today.Year, 1, 1);
                if ((gracePeriodEndDate.Month == 03 && gracePeriodEndDate.Day == 15) && gracePeriodEndDate.Year == DateTime.Today.Year)
                {
                    benefitEffectiveDate = potentialCurrentYearCoverageStart.AddYears(-1);
                }
                else if ((gracePeriodEndDate.Month == 03 && gracePeriodEndDate.Day == 15) && gracePeriodEndDate.Year >= DateTime.Today.Year + 1) // GP is next year or year after next
                {
                    benefitEffectiveDate = potentialCurrentYearCoverageStart;
                }
                else if ((gracePeriodEndDate.Month == 03 && gracePeriodEndDate.Day == 15) && gracePeriodEndDate.Year == DateTime.Today.Year - 1)
                {
                    //note: if OCE=03/15/CY-1 and OGP is blank or 12/31/CY-1, then this will result in CCSY=CY-2 which is incorrect. But we will never get data for this scenario where OCE is 03/15 of a past year. So we should be fine.
                    benefitEffectiveDate = potentialCurrentYearCoverageStart.AddYears(-2); ;
                }
                else if (gracePeriodEndDate.Year >= DateTime.Today.Year)
                {
                    //benefitEffectiveDate = new(gracePeriodEndDate.Year, 1, 1);
                    benefitEffectiveDate = new DateTime(DateTime.Today.Year, 1, 1);
                }
                else if (gracePeriodEndDate >= DateTime.Today)
                {
                    benefitEffectiveDate = new(DateTime.Today.Year, 1, 1);
                }
                else
                {
                    benefitEffectiveDate = new(DateTime.Today.Year - 1, 1, 1);
                }
            }
            else // CS of mid year plan is a past year
            {

                //DateTime potentialCurrentYearCoverageStart = new(DateTime.Today.Year, orgBenefitEffectiveDate.Month, orgBenefitEffectiveDate.Day);
                DateTime potentialCurrentYearCoverageStart = GetPotentialCurrentYearCoverageStart(orgBenefitEffectiveDate);
                if ((gracePeriodEndDate.Month == 12 && gracePeriodEndDate.Day == 31) && gracePeriodEndDate.Year == DateTime.Today.Year - 1)
                {
                    benefitEffectiveDate = potentialCurrentYearCoverageStart.AddYears(-1);
                }
                else if ((gracePeriodEndDate.Month == 03 && gracePeriodEndDate.Day == 15) && gracePeriodEndDate.Year == DateTime.Today.Year)
                {
                    benefitEffectiveDate = potentialCurrentYearCoverageStart.AddYears(-1);
                }
                else if ((gracePeriodEndDate.Month == 12 && gracePeriodEndDate.Day == 31) && gracePeriodEndDate.Year == DateTime.Today.Year)
                {
                    benefitEffectiveDate = potentialCurrentYearCoverageStart;
                }
                else if ((gracePeriodEndDate.Month == 03 && gracePeriodEndDate.Day == 15) && gracePeriodEndDate.Year == DateTime.Today.Year + 1)
                {
                    benefitEffectiveDate = potentialCurrentYearCoverageStart;
                }
                else if ((gracePeriodEndDate.Month == 03 && gracePeriodEndDate.Day == 15) && gracePeriodEndDate.Year == DateTime.Today.Year + 2)
                {
                    benefitEffectiveDate = potentialCurrentYearCoverageStart.AddYears(1);
                }
                else if ((gracePeriodEndDate.Month == 12 && gracePeriodEndDate.Day == 31) && gracePeriodEndDate.Year == DateTime.Today.Year + 1)
                {
                    benefitEffectiveDate = potentialCurrentYearCoverageStart;
                }
                else if ((gracePeriodEndDate.Month == 03 && gracePeriodEndDate.Day == 15) || (gracePeriodEndDate.Month == 12 && gracePeriodEndDate.Day == 31)) //  03/15 of prior year or earlier or 12/31 of past year
                {
                    log.Warn("Very old Coverage End or Grace Period End date. GracePeriodEndDate :" + (gracePeriodEndDate == DateTime.MinValue ? "" : gracePeriodEndDate.ToShortDateString()));
                }
                else //term date (not 03/15 and not 12/31)
                {
                    if (orgBenefitEffectiveDate.Year == DateTime.Today.Year) //first year
                    {
                        // do nothing  
                    }
                    else
                    {
                        //if OGPY == OCSY  then OCS else OGPY < CY then 1 / 1 / OGPY  else if PCSY > OCSY, then 01 / 01 / PSCY
                        if (gracePeriodEndDate.Year == orgBenefitEffectiveDate.Year) //both OCS and OGP are in same year
                        {
                            // do nothing
                        }
                        else //else GP year is later than OCS year
                        {
                            if (gracePeriodEndDate.Year < DateTime.Today.Year)
                            {
                                benefitEffectiveDate = new DateTime(gracePeriodEndDate.Year, 1, 1);
                            }
                            else
                            {
                                benefitEffectiveDate = new DateTime(DateTime.Today.Year, 1, 1);
                            }
                        }
                    }
                }

                if (benefitEffectiveDate > DateTime.Today)
                {
                    benefitEffectiveDate = new DateTime(DateTime.Today.Year, 1, 1);
                }
                else if (benefitEffectiveDate.Year > orgBenefitEffectiveDate.Year)
                {
                    benefitEffectiveDate = new DateTime(benefitEffectiveDate.Year, 1, 1);
                }


            }
            return benefitEffectiveDate;
        }


        private DataTable GetFromFeedEligibility(IDataHandler dh)
        {

            DataTable dtFromFeedEligibility = dh.GetDataTable(HQYV5_SQLSource.GetSelectSqlForFromFeedEligibilityData(tpaId));
            Helper.LogAndOrWriteToConsole(log, String.Concat("No. of FROMFEED rows: ", dtFromFeedEligibility.Rows.Count));
            DataTable dtEligibility = DataModelHandler.MakeEligibilityTable();

            dh.FillDataTable(dtFromFeedEligibility, dtEligibility);

            return dtEligibility;

        }


        private void DeleteCXCGeneratedEligibilityForPreviousErrorRun()
        {
            int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteCXCGeneratedEligibilityForPreviousErrorRun(tpaId));
            Helper.LogAndOrWriteToConsole(log, String.Concat("No. of CXCGEN rows (left behind from previous error run) deleted: ", deleteCount));
        }

        private void DeleteFromFeedTrueDuplicates()
        {
            int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteFromFeedTrueDuplicates(tpaId));
            Helper.LogAndOrWriteToConsole(log, String.Concat("No. of duplicate FROMFEED rows with matching OCS, OCE, OGP and MemberAccountId deleted: ", deleteCount));
        }



        //private void DeleteFromFeedDuplicates()
        //{
        //    int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteFromFeedDuplicates(tpaId));
        //    Helper.LogAndOrWriteToConsole(log, String.Concat("No. of duplicate FROMFEED rows with matching MemberAccountId deleted: ", deleteCount));
        //}



        //private void SetLatestEligibilityToOld(SqlConnection sqlConnection, SqlTransaction transaction)
        //{

        //    int updateCount = dh.UpdateData(HQYV5_SQLSource.GetUpdateSqlToSetLatestEligibilityToOld(tpaId), sqlConnection, transaction);
        //    Helper.LogAndOrWriteToConsole(log, String.Concat("No. of LATEST rows updated to OLD: ", updateCount));
        //}


        private void SetCXCGeneratedEligibilityToLatest(SqlConnection sqlConnection, SqlTransaction transaction)
        {

            int updateCount = dh.UpdateData(HQYV5_SQLSource.GetUpdateSqlToSetCXCGeneatedEligibilityToLatest(tpaId), sqlConnection, transaction);
            Helper.LogAndOrWriteToConsole(log, String.Concat("No. of CXCGEN rows updated to LATEST: ", updateCount));
        }


        private void DeleteFromFeedEligibility(SqlConnection sqlConnection, SqlTransaction transaction)
        {
            int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteFromFeedEligibility(tpaId), sqlConnection, transaction);
            Helper.LogAndOrWriteToConsole(log, String.Concat("No. of FROMFEED rows deleted: ", deleteCount));
        }


        //private void ResetOldEligibilityToLatest(SqlConnection sqlConnection, SqlTransaction transaction)
        //{

        //    int updateCount = dh.UpdateData(HQYV5_SQLSource.GetUpdateSqlToResetOldEligibilityToLatest(tpaId), sqlConnection, transaction);
        //    Helper.LogAndOrWriteToConsole(log, String.Concat("No. of OLD rows reset to LATEST: ", updateCount));
        //}


        private void DeleteTrueDuplicatesAmongLatest(SqlConnection sqlConnection, SqlTransaction transaction)
        {
            int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteTrueDuplicatesAmongLatest(tpaId), sqlConnection, transaction);
            Helper.LogAndOrWriteToConsole(log, String.Concat("No. of duplicate existing LATEST and newly crossed over LATEST rows with matching OCS, OCE, OGP, CXC determined CS, CXC determined GP and MemberAccountId deleted: ", deleteCount));
        }


        private void DeleteFullCoverageForTerminatedCoverages(SqlConnection sqlConnection, SqlTransaction transaction)
        {
            int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteFullCoverageForTerminatedCoverages(tpaId), sqlConnection, transaction);
            Helper.LogAndOrWriteToConsole(log, String.Concat("No. of Full Coverages which has a corresponding Terminated Coverage deleted: ", deleteCount));
        }


        ////private void DeleteSqlToDeleteCoveragesWithALaterTerminationDateForCoveragesWithAModifiedTerminationDate(SqlConnection sqlConnection, SqlTransaction transaction)
        ////{
        ////    int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteCoveragesWithALaterTerminationDateForCoveragesWithAModifiedTerminationDate(tpaId), sqlConnection, transaction);
        ////    Helper.LogAndOrWriteToConsole(log, String.Concat("No. of Coverages with a later Termination Date (for Coverages with a modified Termination date of not 03/15) deleted: ", deleteCount));
        ////}


        //private void DeleteSqlToDeleteEarlierInsertedTerminatedCoverageForCoveragesWithAModifiedTerminationDate(SqlConnection sqlConnection, SqlTransaction transaction)
        //{
        //    int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteEarlierInsertedTerminatedCoverageForCoveragesWithAModifiedTerminationDate(tpaId), sqlConnection, transaction);
        //    Helper.LogAndOrWriteToConsole(log, String.Concat("No. of Terminated Coverages inserted earlier (for Coverages with a modified Termination date) deleted: ", deleteCount));
        //}




        ////private void DeleteSqlToDeleteCoveragesWithALaterOrNoTerminationDateForCoveragesWithAModified0315TerminationDate(SqlConnection sqlConnection, SqlTransaction transaction)
        ////{
        ////    int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteCoveragesWithALaterOrNoTerminationDateForCoveragesWithAModified0315TerminationDate(tpaId), sqlConnection, transaction);
        ////    Helper.LogAndOrWriteToConsole(log, String.Concat("No. of Coverages with a later Termination Date (for Coverages with a modified Termination date of 03/15) deleted: ", deleteCount));
        ////}



        //private void DeleteSqlToDeleteEarlierInsertedCoveragesWithALaterOrNoTerminationDateForCoveragesWithAModified0315TerminationDate(SqlConnection sqlConnection, SqlTransaction transaction)
        //{
        //    int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteEarlierInsertedCoveragesWithALaterOrNoTerminationDateForCoveragesWithAModified0315TerminationDate(tpaId), sqlConnection, transaction);
        //    Helper.LogAndOrWriteToConsole(log, String.Concat("No. of Coverages inserted earlier (for Coverages with a modified Termination date of 03/15) deleted: ", deleteCount));
        //}


        //private void DeleteDuplicatesAmongLatest(SqlConnection sqlConnection, SqlTransaction transaction)
        //{
        //    int deleteCount = dh.UpdateData(HQYV5_SQLSource.GetDeleteSqlToDeleteDuplicatesAmongLatest(tpaId), sqlConnection, transaction);
        //    Helper.LogAndOrWriteToConsole(log, String.Concat("No. of duplicate existing LATEST and newly crossed over LATEST rows with matchng MemberAccountId deleted: ", deleteCount));
        //}

        private static DateTime DetermineGracePeriodEndDateFor12MonthMidYearCurrentCoverage(DateTime orgBenefitTermDate, DateTime orgGracePeriodEndDate, DateTime curBenefitEffectiveDate)
        {

            //DateTime gracePeriodEndDate = orgBenefitTermDate;
            //if (orgBenefitTermDate == DateTime.MinValue && orgGracePeriodEndDate == DateTime.MinValue)
            //{
            //    gracePeriodEndDate = curBenefitEffectiveDate.AddMonths(14).AddDays(15).AddDays(-1);
            //}
            //FromFeed Coverage: 7 / 1 / 2015 thru 6 / 30 / 2023 with GP 9 / 15 / 2023
            //CXC generated Current Coverage: 7 / 1 / 2022 thru 6 / 30 / 2023
            //CXC generated Prior Coverage: 7 / 1 / 2021 thru 9 / 15 / 2022
            ////else if (orgGracePeriodEndDate != DateTime.MinValue && (curBenefitEffectiveDate.AddMonths(12).AddDays(-1) == orgBenefitTermDate )
            //{
            //    gracePeriodEndDate = orgGracePeriodEndDate;
            //}




            //Note: It will never be openended. If it is  openended, then it is treated as MidYear YearEnd (And not as MidYear 12M)
            // We restrict / shrink BenefitTermDate only if all of the following conditions are satisfied:
            // orgBenefitEffectiveDate is less than equal to current year 
            // orgBenefitTermDate or orgGracePeriodEndDate is the year after next
            // orgBenefitTermDate and orgGracePeriodEndDate is not 01/05 and is not 02/15  
            DateTime gracePeriodEndDate = orgGracePeriodEndDate == DateTime.MinValue ? orgBenefitTermDate : orgGracePeriodEndDate;
            if (curBenefitEffectiveDate.Year <= DateTime.Today.Year &&  (orgGracePeriodEndDate.Year == DateTime.Today.Year + 2 || orgBenefitTermDate.Year == DateTime.Today.Year + 2))
            {

                if (!(gracePeriodEndDate.Month == 01 && gracePeriodEndDate.Day == 15) && !(gracePeriodEndDate.Month == 02 && gracePeriodEndDate.Day == 15))
                {
                    gracePeriodEndDate = gracePeriodEndDate.AddYears(-1);
                }

            }

        
            if (orgBenefitTermDate != DateTime.MinValue && orgBenefitTermDate <= DateTime.Today.AddYears(1)  && curBenefitEffectiveDate.AddMonths(14).AddDays(15).AddDays(-1) != orgBenefitTermDate && curBenefitEffectiveDate.AddMonths(12).AddDays(-1) != orgBenefitTermDate) //or if it is a term date
            {
                gracePeriodEndDate = orgBenefitTermDate;
            }

            return gracePeriodEndDate;
        }

        private static DateTime DetermineGracePeriodEndDateForCurrentCoverage(DateTime orgBenefitEffectiveDate, DateTime curBenefitEffectiveDate, DateTime gracePeriodEndDate)
        {
            //this method will be called only for current coverage
            //this method will be only if OGP is a blank and OCE is not an actual termination date
            //gracePeriodEndDate at this point will be blank

            if (gracePeriodEndDate == DateTime.MinValue) // when both the OCE and OGP are both min value //TODO: is this required? wouldn't gracePeriodEndDate  be always min value at this point?
            {
                if (orgBenefitEffectiveDate.Month == 1 && orgBenefitEffectiveDate.Day == 1) // cal year plan
                {
                    gracePeriodEndDate = curBenefitEffectiveDate.AddMonths(14).AddDays(15).AddDays(-1);
                }
                else // mid year plan
                {
                    gracePeriodEndDate = new DateTime(curBenefitEffectiveDate.Year, 12, 31).AddMonths(2).AddDays(15);
                }
            }

            return gracePeriodEndDate;
        }


        private static void ValidateInputEligibility (DataRow drFromFeedEligibility)
        {
            DateTime planStartDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_PLAN_START_DATE));
            DateTime orgBenefitEffectiveDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_USER_DEFINED_2));
            DateTime orgBenefitTermDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_USER_DEFINED_3));
            DateTime orgGracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE));

            if (orgBenefitTermDate != DateTime.MinValue && orgBenefitTermDate < orgBenefitEffectiveDate)
            {
                string subscriberSSN = Helper.Decrypt(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_SUBSCRIBER_SSN));

                log.Info(" ");
                log.Info("subscriberSSN: " + subscriberSSN);
                log.Info("FromFeed Coverage: " + orgBenefitEffectiveDate.ToShortDateString() + " thru " + orgBenefitTermDate.ToShortDateString() + " with Grace Period End Date " + orgGracePeriodEndDate.ToShortDateString());

                throw new ApplicationException("Original Coverage End Date is earlier than Original Coverage Start Date in TPA Eligibility Feed");
            }

            DateTime gracePeriodEndDate = orgGracePeriodEndDate == DateTime.MinValue ? orgBenefitTermDate : orgGracePeriodEndDate;

            if (!(CoverageIs12MonthMidYearPlan(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate) && orgBenefitEffectiveDate.Year == DateTime.Today.Year && gracePeriodEndDate.Year == DateTime.Today.Year + 2)
                && !(CoverageIs12MonthMidYearPlanBasedOnPlanStart(planStartDate, orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate) && orgBenefitEffectiveDate.Year == DateTime.Today.Year && gracePeriodEndDate.Year == DateTime.Today.Year + 2)
                //&& !CoverageHasSpenddownDate(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate)
                )
            {

                if (orgBenefitTermDate != DateTime.MinValue && orgBenefitTermDate.Year > DateTime.Today.Year + 1)
                {
                    string subscriberSSN = Helper.Decrypt(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_SUBSCRIBER_SSN));

                    log.Info(" ");
                    log.Info("subscriberSSN: " + subscriberSSN);
                    log.Info("FromFeed Coverage: " + orgBenefitEffectiveDate.ToShortDateString() + " thru " + orgBenefitTermDate.ToShortDateString() + " with Grace Period End Date " + orgGracePeriodEndDate.ToShortDateString());

                    throw new ApplicationException("Original Coverage End Date is later than next year in TPA Eligibility Feed");

                    //if (orgGracePeriodEndDate != DateTime.MinValue || !(orgBenefitEffectiveDate.Month == 1 && orgBenefitEffectiveDate.Day == 1) || orgBenefitEffectiveDate.Year > DateTime.Today.Year) // TODO: we may have to support this scenario in future
                    //{
                    //}
                }
                if (orgGracePeriodEndDate != DateTime.MinValue && (orgGracePeriodEndDate.Year > DateTime.Today.Year + 1 && orgGracePeriodEndDate > new DateTime(orgGracePeriodEndDate.Year, 03, 15)))
                {
                    string subscriberSSN = Helper.Decrypt(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_SUBSCRIBER_SSN));

                    log.Info(" ");
                    log.Info("subscriberSSN: " + subscriberSSN);
                    log.Info("FromFeed Coverage: " + orgBenefitEffectiveDate.ToShortDateString() + " thru " + orgBenefitTermDate.ToShortDateString() + " with Grace Period End Date " + orgGracePeriodEndDate.ToShortDateString());

                    throw new ApplicationException("Original Grace Period End Date is later than next year in TPA Eligibility Feed");
                }
            }
            if (orgGracePeriodEndDate != DateTime.MinValue && orgGracePeriodEndDate < orgBenefitEffectiveDate)
            {
                string subscriberSSN = Helper.Decrypt(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_SUBSCRIBER_SSN));

                log.Info(" ");
                log.Info("subscriberSSN: " + subscriberSSN);
                log.Info("FromFeed Coverage: " + orgBenefitEffectiveDate.ToShortDateString() + " thru " + orgBenefitTermDate.ToShortDateString() + " with Grace Period End Date " + orgGracePeriodEndDate.ToShortDateString());

                throw new ApplicationException("Original Grace Period End Date is earlier than Original Coverage Start Date in TPA Eligibility Feed");
            }
            if (orgBenefitTermDate != DateTime.MinValue && orgGracePeriodEndDate != DateTime.MinValue && orgBenefitTermDate > orgGracePeriodEndDate)
            {
                string subscriberSSN = Helper.Decrypt(Helper.GetStringValue(drFromFeedEligibility, CoreConstants.DBCOLUMN_SUBSCRIBER_SSN));

                log.Info(" ");
                log.Info("subscriberSSN: " + subscriberSSN);
                log.Info("FromFeed Coverage: " + orgBenefitEffectiveDate.ToShortDateString() + " thru " + orgBenefitTermDate.ToShortDateString() + " with Grace Period End Date " + orgGracePeriodEndDate.ToShortDateString());

                throw new ApplicationException("Original Coverage End Date is later than Original GracePeriod End Date in TPA Eligibility Feed");
            }
        }


        private static void VerifyCXCGeneratedCoverages(DataRow drCurrentCoverage, DataTable dtPriorCoverageFilter, bool addedPriorCoverage)
        {
            //string subscriberId = Helper.Decrypt(Helper.GetStringValue(drCurrentCoverage, CoreConstants.DBCOLUMN_SUBSCRIBER_ID));
            //string subscriberSSN = Helper.Decrypt(Helper.GetStringValue(drCurrentCoverage, CoreConstants.DBCOLUMN_SUBSCRIBER_SSN));
            DateTime orgBenefitEffectiveDate = Convert.ToDateTime(Helper.GetStringValue(drCurrentCoverage, CoreConstants.DBCOLUMN_USER_DEFINED_2));
            DateTime orgBenefitTermDate = Convert.ToDateTime(Helper.GetStringValue(drCurrentCoverage, CoreConstants.DBCOLUMN_USER_DEFINED_3));
            DateTime orgGracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drCurrentCoverage, CoreConstants.DBCOLUMN_ORG_GRACE_PERIOD_END_DATE));
            DateTime orgUnrestrictedBenefitTermDate = Convert.ToDateTime(Helper.GetStringValue(drCurrentCoverage, CoreConstants.DBCOLUMN_USER_DEFINED_6));

            DateTime curBenefitEffectiveDate = Convert.ToDateTime(Helper.GetStringValue(drCurrentCoverage, CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE));
            DateTime curGracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drCurrentCoverage, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE));

            DateTime priorBenefitEffectiveDate = DateTime.MinValue;
            DateTime priorGracePeriodEndDate = DateTime.MinValue;


            //log.Info(" ");
            //log.Info("subscriberSSN: " + subscriberSSN);
            //log.Info("FromFeed Coverage: " + orgBenefitEffectiveDate.ToShortDateString() + " thru " + (orgBenefitTermDate == DateTime.MinValue ? "" : orgBenefitTermDate.ToShortDateString()) + " with GP " + (orgGracePeriodEndDate == DateTime.MinValue ? "" : orgGracePeriodEndDate.ToShortDateString()));

            //log.Info(" ");
            //log.Info("Subscriber ID: " + subscriberId);
            StringBuilder msg = new StringBuilder("OCS= ").Append(orgBenefitEffectiveDate.ToShortDateString()).Append(", ")
                .Append("OCE= ").Append((orgBenefitTermDate == DateTime.MinValue ? "" : orgBenefitTermDate.ToShortDateString())).Append(", ")
                .Append("OGP= ").Append((orgGracePeriodEndDate == DateTime.MinValue ? "" : orgGracePeriodEndDate.ToShortDateString())).Append(", ")
                .Append("UserDefined6= ").Append((orgUnrestrictedBenefitTermDate == DateTime.MinValue ? "" : orgUnrestrictedBenefitTermDate.ToShortDateString()));
            log.Info("FromFeed Coverage: " + msg.ToString());





            log.Info("CXC generated Current Coverage: " + curBenefitEffectiveDate.ToShortDateString() + " thru " + curGracePeriodEndDate.ToShortDateString());


            DataRow drPriorCoverage;
            if (addedPriorCoverage)
            {
                int rowCountofPriorCoverages = dtPriorCoverageFilter.Rows.Count;
                drPriorCoverage = dtPriorCoverageFilter.Rows[rowCountofPriorCoverages - 1];

                priorBenefitEffectiveDate = Convert.ToDateTime(Helper.GetStringValue(drPriorCoverage, CoreConstants.DBCOLUMN_BENEFIT_EFFECTIVE_DATE));
                priorGracePeriodEndDate = Convert.ToDateTime(Helper.GetStringValue(drPriorCoverage, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE));
                log.Info("CXC generated Prior Coverage: " + priorBenefitEffectiveDate.ToShortDateString() + " thru " + priorGracePeriodEndDate.ToShortDateString());

            }
            else
            {
                log.Info("CXC generated Prior Coverage: No Prior Coverage");
            }
            //FromFeed Coverage: 7 / 1 / 2015 thru with GP
            //CXC generated Current Coverage: 7 / 1 / 2023 thru 9 / 15 / 2024
            //CXC generated Prior Coverage: 7 / 1 / 2022 thru 9 / 15 / 2023
            bool isIncorrect = false;
            if ((curBenefitEffectiveDate > DateTime.Today && orgBenefitEffectiveDate < DateTime.Today && orgGracePeriodEndDate != DateTime.MinValue && orgGracePeriodEndDate.Year <= DateTime.Today.Year) ||
                curBenefitEffectiveDate > curGracePeriodEndDate ||
                (curBenefitEffectiveDate < orgBenefitEffectiveDate && !(orgBenefitEffectiveDate.Month == 2 && orgBenefitEffectiveDate.Day == 29)) ||
                (orgGracePeriodEndDate != DateTime.MinValue && curGracePeriodEndDate > orgGracePeriodEndDate) ||
                //(curGracePeriodEndDate.Year > DateTime.Today.Year - 1 && (curGracePeriodEndDate.Year > curBenefitEffectiveDate.Year  && curGracePeriodEndDate != new DateTime(curBenefitEffectiveDate.Year + 1, 3, 15)))
                (curGracePeriodEndDate > curBenefitEffectiveDate.AddMonths(14).AddDays(15).AddDays(-1) && curGracePeriodEndDate.AddMonths(12) >= DateTime.Today)
                )
            {
                isIncorrect = true;
            }
            else if (addedPriorCoverage)
            {
                if (priorBenefitEffectiveDate > curBenefitEffectiveDate || 
                    priorBenefitEffectiveDate > priorGracePeriodEndDate || 
                    priorBenefitEffectiveDate < orgBenefitEffectiveDate ||
                    //(priorGracePeriodEndDate.Year > priorBenefitEffectiveDate.Year && priorGracePeriodEndDate != new DateTime(priorBenefitEffectiveDate.Year + 1, 3, 15))
                    (priorGracePeriodEndDate > priorBenefitEffectiveDate.AddMonths(14).AddDays(15).AddDays(-1))
                    //&& !CoverageHasSpenddownDate(orgBenefitEffectiveDate, orgBenefitTermDate, orgGracePeriodEndDate)
                    )
                {
                    isIncorrect = true;
                }
            }

            if (isIncorrect)
            {
                throw new ApplicationException("CXC Generated Coverages is/are incorrect.");
            }
        }


        private bool CoverageHasSpenddownPeriod(DateTime orgBenefitEffectiveDate, DateTime orgBenefitTermDate, DateTime orgGracePeriodEndDate)
        {
            //logic
            // should not have GP, and
            // OCEY <= CY + 2 (i.e. not a very future date), and
            // OCE + 12M > CD ( i.e. not a past coverage), and
            // OCE >= OCS + 14.5M (i.e. Coverage end after grace period) , and
            // OCEY <= CD +  24M   (i.e. Current Date is later than CXC inferred Termination Date where CXC inferred Termination Date = OCE minus SpendDown Period. SpendDown Period (in months) is configurable in StateParams, Default value is 24 months)


            bool hasSpenddownPeriod = false;
            DateTime currentDate = DateTime.Today;

            StringBuilder msg = new StringBuilder("OCS= ").Append(orgBenefitEffectiveDate.ToShortDateString()).Append(", ")
                .Append("OCE= ").Append((orgBenefitTermDate == DateTime.MinValue ? "" : orgBenefitTermDate.ToShortDateString())).Append(", ")
                .Append("OGP= ").Append((orgGracePeriodEndDate == DateTime.MinValue ? "" : orgGracePeriodEndDate.ToShortDateString())).Append(", ");
            log.Info("FromFeed Coverage: " + msg.ToString());


            if (orgGracePeriodEndDate == DateTime.MinValue //no GP
                && orgBenefitTermDate.Year <= currentDate.Year + 2 //not a really future date
                && orgBenefitTermDate.AddMonths(12) > currentDate // not a past coverage
                && orgBenefitTermDate >= orgBenefitEffectiveDate.AddMonths(14).AddDays(15) // coverage end is after GP
                && orgBenefitTermDate <= currentDate.AddMonths(maxSpenddownPeriodInMonths) // current date is latern than CXC inferred Termination Date where CXC inferred Termination Date
               )
            {
                hasSpenddownPeriod = true;
            }

            log.Info("HasSpenddownPeriod = " + hasSpenddownPeriod);

            return hasSpenddownPeriod;
        }


        private static DateTime GetPotentialCurrentYearCoverageStart (DateTime orgBenefitEffectiveDate)
        {
            DateTime potentialCurrentYearCoverageStart;

            if (orgBenefitEffectiveDate.Month == 2 && orgBenefitEffectiveDate.Day == 29)
            {
                potentialCurrentYearCoverageStart = new(DateTime.Today.Year, 2, 28);
            }
            else 
            {
                potentialCurrentYearCoverageStart = new(DateTime.Today.Year, orgBenefitEffectiveDate.Month, orgBenefitEffectiveDate.Day);
            }

            return potentialCurrentYearCoverageStart;

        }

        public override void InitFromConfig()
        {
            
            base.InitFromConfig();
            tpaId = this.LifeCycle.TPAId;

            string deleteFromFeedEligStr = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, HQYV5_Constants.CONFIG_PARAM_DELETE_FROM_FEED_RECORDS, false); 
            if (!String.IsNullOrEmpty(deleteFromFeedEligStr))
            {
                deleteFromFeedElig = Convert.ToBoolean(deleteFromFeedEligStr);
            }


            string maxSpenddownPeriodInMonthsStr = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, HQYV5_Constants.CONFIG_PARAM_MAX_SPENDDOWN_PERIOD_IN_MONTHS, false);
            if (!String.IsNullOrEmpty(maxSpenddownPeriodInMonthsStr))
            {
                maxSpenddownPeriodInMonths = Convert.ToInt16(maxSpenddownPeriodInMonthsStr);
            }

        }
    }
}
