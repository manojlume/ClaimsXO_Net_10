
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
    class GenerateManualClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualClaimState));

        DataTable dtSplitClaim = null;


        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = GDI_SQLSource.GenSelectSqlForManualClaims(this.LifeCycle.TPAId, this.carrierId, this.serviceType);
            return sqlWithParameters;
        }

        
        protected override void AddAdditionalColumns(DataTable dtClaim)
        {

            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_CLAIM_TYPE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_FULL_CLAIM_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, DataModelHandler.DataColumnType.DOUBLETYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_ORIGINATING_CLAIM_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_SERVICE_FROM_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_SERVICE_TO_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_CROSSOVER_DATE_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_CLAIM_ADJUSTMENT_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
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


            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {

                string adjusticationSystem = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_LOB]).TrimEnd();
                if (adjusticationSystem.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_OHI))
                {
                    string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                    string claimRecordNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER]);
                    string adjustmentType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);


                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0, 12);
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = claimRecordNumber.Substring(2, 2);
                    drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = adjustmentType.Substring(2, 2);
                }
                

                drClaim[GDI_Constants.DBCOLUMN_CLAIM_ADJUSTMENT_NUMBER] = drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE];
                drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = DBNull.Value;
            }
            else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA))
            {
                    string adjClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER]);
                    if (!String.IsNullOrEmpty(adjClaimNumber) && !adjClaimNumber.Equals("0"))
                    {
                        string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                        string originatingClaimNumber = claimNumber;
                        claimNumber = adjClaimNumber;

                        drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber;
                        drClaim[GDI_Constants.DBCOLUMN_ORIGINATING_CLAIM_NUMBER] = originatingClaimNumber;
                    }

                
                   
            }

            string hasDummyClaimRecordNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SOURCE_HAS_DUMMY_CLAIM_LINE_NUMBER]).TrimEnd();
            if (hasDummyClaimRecordNumber.Equals(ClaimConstants.CLAIM_SOURCE_DUMMY_CLAIM_LINE_NUMBER_YES))
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = DBNull.Value;
            }


            drClaim[GDI_Constants.DBCOLUMN_FULL_CLAIM_NUMBER] = drClaim[CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER];

            string employerNameInControl = Convert.ToString(drClaim[GDI_Constants.DBCOLUMN_EMPLOYER_NAME_IN_CONTROL]);
            if (String.IsNullOrEmpty(employerNameInControl))
            {
                drClaim[GDI_Constants.DBCOLUMN_EMPLOYER_NAME_IN_CONTROL] = drClaim[CoreConstants.DBCOLUMN_EMPLOYER_NAME];
            }

            GDI_Helper.SetProviderInfo(drClaim);

            bool isSensitive = Helper.GetBooleanValue(drClaim, CoreConstants.DBCOLUMN_IS_SENSITIVE);
            if (isSensitive)
            {
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = DBNull.Value;
            }

            GDI_Helper.SplitClaim(drClaim, dtSplitClaim);

        }


        protected override void MassageDataTable(IDataHandler dh, DataTable dtClaim, ICollection<int> processedClaims)
        {
            if ((dtClaim != null && dtClaim.Rows.Count > 0) && (dtSplitClaim != null && dtSplitClaim.Rows.Count > 0))
            {
                StringBuilder msg = new StringBuilder("No. of rows added as part of Split: ").Append(dtSplitClaim.Rows.Count);
                Console.WriteLine(msg.ToString());
                log.Info(msg.ToString());
                dtClaim.Merge(dtSplitClaim);
            }
        }
    }
}





