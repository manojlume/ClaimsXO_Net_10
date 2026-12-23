using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXC.FlexCorp.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;

namespace CXC.FlexCorp.StateExecutor.Implementation
{
    class GeneratePowerPlusClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {

        private static readonly string COLUMN_PLAN_TYPE="PlanType";
        private static readonly string COLUMN_FSA_TRANSACTION_CODE = "FSATransactionCode";
        private static readonly string COLUMN_CLAIM_RELEASE_FLAG = "ClaimReleaseFlag";

        private static readonly string PLAN_TYPE_HRD = "8";
        private static readonly string FSA_TRANSACTION_CODE_HRD = "HRD";
        private static readonly string CLAIM_RELEASE_FLAG_R = "R";
        

        DataTable dtSplitClaim = null;
        //string fileDateStr = null;


        //protected override int Run()
        //{
        //    log = LogManager.GetLogger(this.GetType().Name);

        //    string selectSql = SQLSource.GenClaimSelectSql(this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
        //    string finalSortOrder = "PlanId, PayorId, PatientSSN, ClaimNumber, ClaimType desc, ServiceFrom";
        //    Init(selectSql, finalSortOrder, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH, true, false);

        //    return base.Run();
        //}


        protected override string GetSelectSql()
        {
            return SQLSource.GenClaimSelectSql(this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
        }


        protected override void AddAdditionalColumns(DataTable dtClaim)
        {

            //DataColumn dcClaimType = new DataColumn();
            //dcClaimType.DataType = System.Type.GetType("System.String");
            //dcClaimType.ColumnName = FlexCorp_Constants.DBCOLUMN_CLAIM_TYPE;
            //dtClaim.Columns.Add(dcClaimType);

         
            DataColumn dcServiceFromStr = new DataColumn();
            dcServiceFromStr.DataType = System.Type.GetType("System.String");
            dcServiceFromStr.ColumnName = FlexCorp_Constants.DBCOLUMN_SERVICE_FROM_STR;
            dtClaim.Columns.Add(dcServiceFromStr);


            DataColumn dcPlanType = new DataColumn();
            dcPlanType.DataType = System.Type.GetType("System.String");
            dcPlanType.ColumnName = COLUMN_PLAN_TYPE;
            dtClaim.Columns.Add(dcPlanType);

            DataColumn dcFSATransactionCode = new DataColumn();
            dcFSATransactionCode.DataType = System.Type.GetType("System.String");
            dcFSATransactionCode.ColumnName = COLUMN_FSA_TRANSACTION_CODE;
            dtClaim.Columns.Add(dcFSATransactionCode);

            DataColumn dcClaimReleaseFlag = new DataColumn();
            dcClaimReleaseFlag.DataType = System.Type.GetType("System.String");
            dcClaimReleaseFlag.ColumnName = COLUMN_CLAIM_RELEASE_FLAG;
            dtClaim.Columns.Add(dcClaimReleaseFlag);
            
            dtSplitClaim = dtClaim.Clone();
        }


        protected override void MassageDataRow(DataRow drClaim)
        {
            DateTime serviceFromDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
            string serviceFromDateStr = serviceFromDate.ToString(CoreConstants.DATE_FORMAT_YEAR_LAST);
            drClaim[FlexCorp_Constants.DBCOLUMN_SERVICE_FROM_STR] = serviceFromDateStr;

            //DateTime serviceToDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_TO]);
            //string serviceToDateStr = serviceToDate.ToString(CoreConstants.DATE_FORMAT_YEAR_LAST);
            //drClaim[FlexCorp_Constants.DBCOLUMN_SERVICE_TO_STR] = serviceToDateStr;


            //DateTime crossoverDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE]);
            //string crossoverDateStr = crossoverDate.ToString(CoreConstants.DATE_FORMAT_YEAR_LAST);
            //drClaim[FlexCorp_Constants.DBCOLUMN_CROSSOVER_DATE_STR] = crossoverDateStr;

            //string claimNumber =Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            //string claimRecordNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER]);
            //string adjustmentType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
            //claimNumber = claimNumber + claimRecordNumber + adjustmentType;

            //drClaim[FlexCorp_Constants.DBCOLUMN_FULL_CLAIM_NUMBER] = claimNumber;
            //drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;

            //SetProviderInfo(drClaim);
                       

            drClaim[COLUMN_PLAN_TYPE] = PLAN_TYPE_HRD;
            drClaim[COLUMN_FSA_TRANSACTION_CODE] = FSA_TRANSACTION_CODE_HRD;
            drClaim[COLUMN_CLAIM_RELEASE_FLAG] = CLAIM_RELEASE_FLAG_R;

            string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME,true);
            if (!String.IsNullOrEmpty(providerName))
            {
                providerName = providerName.Substring(0, 20);
            }
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerName;


            SplitClaim(drClaim, dtSplitClaim);
        }


        protected override void MassageDataTable(IDataHandler dh, DataTable dtClaim, ICollection<int> processedClaims)
        {
            if (dtClaim != null && dtClaim.Rows.Count > 0)
            {
                //string fileName = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);

                //string sourceFileName = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);
                //string serviceType = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SERVICE_TYPE]);
                //fileDateStr = HPHC_Helper.GetFileDateFromFileName(sourceFileName, serviceType).Trim();

                //HPHC_Helper.MassageDataTable(dh, dtClaim, processedClaims, tpaId);

                if (dtSplitClaim != null && dtSplitClaim.Rows.Count > 0)
                {
                    StringBuilder msg = new StringBuilder("No. of rows added as part of Split: ").Append(dtSplitClaim.Rows.Count);
                    Console.WriteLine(msg.ToString());
                    log.Info(msg.ToString());
                    dtClaim.Merge(dtSplitClaim);
                }
            }

        }



        //protected override DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        //{

        //    DataTable dtClaim = Helper.ConvertClaimToDataTable(outputFileNameWithPath, layoutFileNameWithPath);
        //    string outputFileName = System.IO.Path.GetFileName(outputFileNameWithPath);

        //    DataTable dtCheckSum = DataModelHandler.MakeCheckSumTable();
        //    FlexCorp_Helper.PopulateCheckSumDataForPP(tpaId, carrierId, serviceType, outputFileName, dtClaim, processedDate, dtCheckSum);

        //    return dtCheckSum;
        //}




        
        //protected override string DetermineOutputFileName()
        //{
           

        //    DateTime currentDate = DateTime.Now;
        //    string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST);

        //    string targetName = ParamReader.GetStateParamValue(tpaId, this.LifeCycle.CarrierId, CoreConstants.CONFIG_STATE_GENERATE_CLAIM, CoreConstants.CONFIG_PARAM_TARGET_FILE_NAME);
        //    //targetName = targetName.Replace(FlexCorp_Constants.PLACEHOLDER_FILE_DATE, fileDateStr);
        //    targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
           
        //    return targetName;
        //}


        //private void SetProviderInfo(DataRow drClaim)
        //{
        //    string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
        //    string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]);
        //    string[] providerFirstNames = providerFirstName.Split(' ');
        //    string[] providerLastNames = providerLastName.Split(' ');

        //    StringBuilder providerName = new StringBuilder();
        //    foreach (string name in providerFirstNames)
        //    {
        //        if (!String.IsNullOrEmpty(name))
        //        {
        //            if (providerName.Length > 0)
        //            {
        //                providerName.Append(" ");
        //            }
        //            providerName.Append(name);
        //        }
        //    }
        //    foreach (string name in providerLastNames)
        //    {
        //        if (!String.IsNullOrEmpty(name))
        //        {
        //            if (providerName.Length > 0)
        //            {
        //                providerName.Append(" ");
        //            }
        //            providerName.Append(name);
        //        }
        //    }
        //    drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName.ToString().Substring(0,20);
        //}
        

        private void SplitClaim(DataRow drClaim, DataTable dtSplitClaim)
        {
            //bool hasCopay = SetCopay(drClaim, dtSplitClaim);
            //bool hasDeductible = SetDeductible(drClaim, dtSplitClaim, hasCopay);
            //bool hasCoins = SetCoinsurance(drClaim, dtSplitClaim, hasDeductible, hasCopay);
            bool hasDeductible = SetDeductible(drClaim, dtSplitClaim, false);
        }


        //private bool SetCopay(DataRow drClaim, DataTable dtSplitClaim)
        //{
        //    bool hasCopay = false;

        //    double copay = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
        //    if (copay != 0)
        //    {
        //        drClaim[FlexCorp_Constants.DBCOLUMN_CLAIM_TYPE] = FlexCorp_Constants.CLAIM_TYPE_COPAY;
        //        drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = copay * 100;
        //        hasCopay = true;
        //    }
        //    return hasCopay;
        //}


        private bool SetDeductible(DataRow drClaim, DataTable dtSplitClaim, bool hasCopay)
        {
            bool hasDeductible = false;

            double deductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            if (deductible != 0)
            {
                DataRow drDeductibleRow = drClaim;
                if (hasCopay)
                {
                    dtSplitClaim.ImportRow(drClaim);
                    drDeductibleRow = dtSplitClaim.Rows[dtSplitClaim.Rows.Count - 1];
                }

                //drDeductibleRow[FlexCorp_Constants.DBCOLUMN_CLAIM_TYPE] = FlexCorp_Constants.CLAIM_TYPE_DEDUCTIBLE;
                drDeductibleRow[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = deductible;

                hasDeductible = true;
            }
            return hasDeductible;
        }


        //private bool SetCoinsurance(DataRow drClaim, DataTable dtSplitClaim, bool hasCopay, bool hasDeductible)
        //{
        //    bool hasCoins = false;

        //    double coins =Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
        //    if (coins != 0)
        //    {
        //            DataRow drCoinsRow = drClaim;
        //            if (hasCopay | hasDeductible)
        //            {
        //                dtSplitClaim.ImportRow(drClaim);
        //                drCoinsRow = dtSplitClaim.Rows[dtSplitClaim.Rows.Count - 1];
        //            }

        //            drCoinsRow[FlexCorp_Constants.DBCOLUMN_CLAIM_TYPE] = FlexCorp_Constants.CLAIM_TYPE_COINSURANCE;
        //            drCoinsRow[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = coins * 100;
        //            hasCoins = true;
        //    }

        //    return hasCoins;
        //}


        //private void ApplyImpliedDecimal(DataRow drClaim)
        //{
        //    List<string> columnNames = new List<string>();
        //    columnNames.Add(CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);
            

        //    double value = 0;
        //    foreach (string columnName in columnNames)
        //    {
        //        if (drClaim[columnName] != DBNull.Value)
        //        {
        //            value = Convert.ToDouble(drClaim[columnName]);
        //            if (value != 0)
        //            {
        //                drClaim[columnName] = value * 100;
        //            }

        //        }
        //    }

        //}

    }
}
