using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using log4net;

namespace CXC.GDI.StateExecutor.Implementation
{
    class GenerateManualPharmaClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {

        protected new static ILog log = LogManager.GetLogger(typeof(GenerateManualPharmaClaimState));

        DataTable dtSplitClaim = null;
        DateTime? fileDate = null;


        //protected override int Run()
        //{
        //    log = LogManager.GetLogger(this.GetType().Name);

        //    string selectSql = GDI_SQLSource.GenSelectSqlForManualClaims(this.LifeCycle.TPAId, ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA);
        //    string finalSortOrder = "ServiceType, Processed, PlanId, PayorId, PatientSSN, ClaimNumber, ClaimType desc, ServiceFrom";
        //    Init(selectSql, finalSortOrder, null, false);

        //    return base.Run();
        //}


        protected override string GetSelectSql()
        {
            string selectSql = GDI_SQLSource.GenSelectSqlForManualClaims(this.LifeCycle.TPAId, this.carrierId, this.serviceType);
            return selectSql;
        }


        protected override void AddAdditionalColumns(DataTable dtClaim)
        {

            HPHC_Helper.AddAdditionalColumns(dtClaim);

            dtSplitClaim = dtClaim.Clone();
        }


        protected override void MassageDataRow(DataRow drClaim)
        {
            string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);

            DateTime serviceFromDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
            string serviceFromDateStr = serviceFromDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drClaim[GDI_Constants.DBCOLUMN_SERVICE_FROM_STR] = serviceFromDateStr;

            DateTime serviceToDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_TO]);
            string serviceToDateStr = serviceToDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drClaim[GDI_Constants.DBCOLUMN_SERVICE_TO_STR] = serviceToDateStr;

            DateTime crossoverDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE]);
            string crossoverDateStr = crossoverDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drClaim[GDI_Constants.DBCOLUMN_CROSSOVER_DATE_STR] = crossoverDateStr;

            string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            string adjClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER]);
            string originatingClaimNumber = null;


            if (!String.IsNullOrEmpty(adjClaimNumber) && !adjClaimNumber.Equals("0"))
            {
                originatingClaimNumber = claimNumber;
                claimNumber = adjClaimNumber;
            }

            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;
            drClaim[GDI_Constants.DBCOLUMN_ORIGINATING_CLAIM_NUMBER] = originatingClaimNumber;
            drClaim[GDI_Constants.DBCOLUMN_FULL_CLAIM_NUMBER] = drClaim[CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER];
            drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = DBNull.Value;

            HPHC_Helper.SplitClaim(drClaim, dtSplitClaim);

        }


        protected override void MassageDataTable(IDataHandler dh, DataTable dtClaim, ICollection<int> processedClaims)
        {
            if (dtClaim != null && dtClaim.Rows.Count > 0)
            {
                //string sourceFileName = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);
                //string serviceType = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SERVICE_TYPE]);
                //fileDateStr = HPHC_Helper.GetFileDateFromFileName(sourceFileName, serviceType).Trim();

                //fileDateStr = Convert.ToString(dtClaim.Rows[0][GDI_Constants.DBCOLUMN_FILE_DATE_STRING]);

                fileDate = GDI_Helper.GetFileDate(dtClaim);

                if (dtSplitClaim != null && dtSplitClaim.Rows.Count > 0)
                {
                    StringBuilder msg = new StringBuilder("No. of rows added as part of Split: ").Append(dtSplitClaim.Rows.Count);
                    Console.WriteLine(msg.ToString());
                    log.Info(msg.ToString());
                    dtClaim.Merge(dtSplitClaim);
                }


            }
        }


        protected override string DetermineOutputFileName()
        {
            DateTime currentDate = DateTime.Now;
            string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST);

            string formattedfileDateStr = GDI_Constants.PATTERN_REPROCESS;
            if (fileDate != null)
            {
                formattedfileDateStr = String.Format(String.Format("{0:yyyyMMdd}", fileDate));
            }


            //string targetName = ParamReader.GetStateParamValue(tpaId, this.LifeCycle.CarrierId, GDI_Constants.CONFIG_STATE_GENERATE_MANUAL_PHARMA_CLAIM, CoreConstants.CONFIG_PARAM_TARGET_FILE_NAME);
            string targetName = targetFileNameTemplate;
            targetName = targetName.Replace(GDI_Constants.PLACEHOLDER_FILE_DATE, formattedfileDateStr);
            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId);
            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CARRIERID, carrierId.ToUpper());
            return targetName;
        }


    }
}

