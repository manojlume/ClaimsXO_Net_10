using System;
using System.Data;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;


namespace CXC.GDI.StateExecutor.Implementation
{
    class GenerateAggReportState : CXCCore.StateExecutor.Implementation.AbsGenerateReportState
    {

        private new static readonly ILog log = LogManager.GetLogger(typeof(GenerateAggReportState));

        private DateTime reportDate = DateTime.Today;
        //DateTime? fileDate = null;


        protected override SqlWithParameters GetSelectSql()
        {
            string dateColumnName = CoreConstants.DBCOLUMN_CROSSOVER_DATE; ;
            string dateColumnNameParam = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, this.LifeCycle.State, CoreConstants.CONFIG_PARAM_DATE_COLUMN, false);
            if (!String.IsNullOrEmpty(dateColumnNameParam))
            {
                dateColumnName = dateColumnNameParam;
            }

            SqlWithParameters sqlWithParameters = GDI_SQLSource.GenSelectSqlForAggClaims(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, reportDate, dateColumnName);
            return sqlWithParameters;
        }


        protected override void AddAdditionalColumns(DataTable dtReport)
        {
            DataModelHandler.AddColumn(dtReport, GDI_Constants.DBCOLUMN_SERVICE_FROM_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtReport, GDI_Constants.DBCOLUMN_CROSSOVER_DATE_STR, DataModelHandler.DataColumnType.STRINGTYPE);

            dtReport.Columns[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY].ReadOnly=false;
        }


        protected override void MassageDataRow(DataRow drReport)
        {
            string serviceType = Convert.ToString(drReport[CoreConstants.DBCOLUMN_SERVICE_TYPE]);

            DateTime serviceFromDate = Convert.ToDateTime(drReport[CoreConstants.DBCOLUMN_SERVICE_FROM]);
            string serviceFromDateStr = serviceFromDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drReport[GDI_Constants.DBCOLUMN_SERVICE_FROM_STR] = serviceFromDateStr;

           
            DateTime crossoverDate = Convert.ToDateTime(drReport[CoreConstants.DBCOLUMN_CROSSOVER_DATE]);
            string crossoverDateStr = crossoverDate.ToString(CoreConstants.DATE_FORMAT_TWO_DIGIT_YEAR_LAST_WITH_SLASH);
            drReport[GDI_Constants.DBCOLUMN_CROSSOVER_DATE_STR] = crossoverDateStr;

            //SetPatientSSN(drReport);
            RemoveTrailingZeroesFromAmounts(drReport);
        }



        protected override void MassageDataTable(IDataHandler dh, DataTable dtReport)
        {
            dtReport.Columns.Remove(CoreConstants.DBCOLUMN_CROSSOVER_DATE);

            //fileDate = GDI_Helper.GetFileDate(dtReport);
         
        }



        //protected override string DetermineOutputFileName()
        //{
        //    DateTime currentDate = DateTime.Now;
        //    string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST2);

        //    //string formattedfileDateStr = GDI_Constants.PATTERN_REPROCESS;
        //    //if (fileDate != null)
        //    //{
        //    //    formattedfileDateStr = String.Format(String.Format("{0:yyyyMMdd}", fileDate));
        //    //}


        //    string targetName = ParamReader.GetStateParamValue(tpaId, this.LifeCycle.CarrierId, state, CoreConstants.CONFIG_PARAM_TARGET_FILE_NAME);
        //    //targetName = targetName.Replace(GDI_Constants.PLACEHOLDER_FILE_DATE, formattedfileDateStr);
        //    targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);

        //    if (!String.IsNullOrEmpty(this.LifeCycle.CarrierId))
        //    {
        //        targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CARRIERID, this.LifeCycle.CarrierId.ToUpper());
        //    }

        //    return targetName;
        //}



        //private static void SetPatientSSN(DataRow drClaim)
        //{
        //    string patientSSN = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN]);
        //    if (patientSSN != null && patientSSN.Equals(HPHC_Helper.SSN_UNKNOWN))
        //    {
        //        int isPatientSSNEmbedded = Convert.ToInt16(drClaim[GDI_Constants.DBCOLUMN_PATIENT_SSN_EMBEDDED]);
        //        if ((isPatientSSNEmbedded > 0))
        //        {
        //            drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN] = DBNull.Value;
        //        }
        //        else
        //        {
        //            drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN] = drClaim[CoreConstants.DBCOLUMN_PAYOR_ID];
        //        }
        //    }
        //}


        public static void RemoveTrailingZeroesFromAmounts(DataRow drReport)
        {
            double value = 0;
            if (drReport[CoreConstants.DBCOLUMN_DEDUCTIBLE] != DBNull.Value)
            {
                value = Convert.ToDouble(drReport[CoreConstants.DBCOLUMN_DEDUCTIBLE]);
                if (value != 0)
                {
                    drReport[CoreConstants.DBCOLUMN_DEDUCTIBLE] = (value / 100)*100;
                }
            }

            if (drReport[CoreConstants.DBCOLUMN_COPAY] != DBNull.Value)
            {
                value = Convert.ToDouble(drReport[CoreConstants.DBCOLUMN_COPAY]);
                if (value != 0)
                {
                    drReport[CoreConstants.DBCOLUMN_COPAY] = (value / 100) * 100;
                }
            }


            if (drReport[CoreConstants.DBCOLUMN_COINS] != DBNull.Value)
            {
                value = Convert.ToDouble(drReport[CoreConstants.DBCOLUMN_COINS]);
                if (value != 0)
                {
                    drReport[CoreConstants.DBCOLUMN_COINS] = (value / 100) * 100;
                }
            }


            if (drReport[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] != DBNull.Value)
            {
                value = Convert.ToDouble(drReport[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY]);
                if (value != 0)
                {
                    drReport[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = (value / 100) * 100;
                }
            }
        }

    }
}
