using System;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;


namespace CXC.GDI.StateExecutor.Implementation
{
    class GenerateCarrierFeedState : CXCCore.StateExecutor.Implementation.AbsGenerateFileState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(GenerateCarrierFeedState));
 

        protected override string GetSelectSql()
        {
            string selectSql = GDI_SQLSource.GenSelectClaimsFoReprocessingSql(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, serviceType, forCrossoverDate, forBaselineCrossoverDate, forBaselineServiceDate, processedFlags);
            return selectSql;  
        }


        protected override void AddAdditionalColumns(DataTable dtClaim)
        {
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_SERVICE_FROM_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_SERVICE_TO_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_REIMBURSEMENT_DATE_STR, DataModelHandler.DataColumnType.STRINGTYPE);
        }

        
        protected override void MassageDataRow(DataRow drClaim)
        {

            //Note: This has to done before overwriting Notes column
            SetClaimNumber(drClaim);

            SetOriginalCopay(drClaim);

            DateTime crossoverDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE]);
            StringBuilder fileNameCrossoverDateStr = new StringBuilder(":").Append(drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]).Append(":").Append(crossoverDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST_WITH_HYPHEN));
            drClaim[CoreConstants.DBCOLUMN_NOTES] = fileNameCrossoverDateStr.ToString();

           
            DateTime serviceFromDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
            string serviceFromDateStr = serviceFromDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST_WITH_HYPHEN);
            drClaim[GDI_Constants.DBCOLUMN_SERVICE_FROM_STR] = serviceFromDateStr;

            DateTime serviceToDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_TO]);
            string serviceToDateStr = serviceToDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST_WITH_HYPHEN);
            drClaim[GDI_Constants.DBCOLUMN_SERVICE_TO_STR] = serviceToDateStr;

            DateTime reimbursementDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_DATE]);
            string reimbursementDateStr = reimbursementDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST_WITH_HYPHEN);
            drClaim[GDI_Constants.DBCOLUMN_REIMBURSEMENT_DATE_STR] = reimbursementDateStr;

            string ein = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EIN);
            int indexOfHypheninEin=ein.IndexOf("-");
            if (indexOfHypheninEin>0)
            {
                ein = ein.Substring(0, indexOfHypheninEin);
                drClaim[CoreConstants.DBCOLUMN_EIN] = ein;
            }


        }
        

        protected override void MassageDataTable(IDataHandler dh, DataTable dtClaim)
        {

            dtClaim.Columns.Remove(CoreConstants.DBCOLUMN_SERVICE_FROM);
            dtClaim.Columns.Remove(CoreConstants.DBCOLUMN_SERVICE_TO);
            dtClaim.Columns.Remove(CoreConstants.DBCOLUMN_REIMBURSEMENT_DATE);

            dtClaim.Columns[GDI_Constants.DBCOLUMN_SERVICE_FROM_STR].ColumnName=CoreConstants.DBCOLUMN_SERVICE_FROM;
            dtClaim.Columns[GDI_Constants.DBCOLUMN_SERVICE_TO_STR].ColumnName=CoreConstants.DBCOLUMN_SERVICE_TO;
            dtClaim.Columns[GDI_Constants.DBCOLUMN_REIMBURSEMENT_DATE_STR].ColumnName = CoreConstants.DBCOLUMN_REIMBURSEMENT_DATE;

        }
              

        protected override void PerformCleanup(IDataHandler dh)
        {
            
              int insertRecordCount = dh.UpdateData(GDI_SQLSource.GenInsertClaimsToArchiveSql(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, serviceType,  forCrossoverDate, forBaselineCrossoverDate, weeksToGoBackInHistory, processedFlags));
              StringBuilder msg = new StringBuilder("Archived ").Append(insertRecordCount).Append(" claims to ClaimArchive table.");
              Console.WriteLine(msg.ToString());
              log.Info(msg.ToString());


              int deleteRecordCount = dh.UpdateData(GDI_SQLSource.GenDeleteArchivedClaims(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, serviceType, forCrossoverDate, forBaselineCrossoverDate, weeksToGoBackInHistory, processedFlags));
              msg = new StringBuilder("Deleted ").Append(deleteRecordCount).Append(" claims from Claim table.");
              Console.WriteLine(msg.ToString());
              log.Info(msg.ToString());

        }


        private void SetClaimNumber(DataRow drClaim)
        {
           

            string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = drClaim[CoreConstants.DBCOLUMN_NOTES];
            }
            else
            {
                int adjustmentType = Convert.ToInt16(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
                string claimRefNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER);
                string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);

                switch (adjustmentType)
                {
                    case 3:
                        drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimRefNumber;
                        drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER] = claimNumber;
                        break;

                    default:
                        break;
                }
            }
        }


        private void SetOriginalCopay(DataRow drClaim)
        {
            double copayReduction = Helper.GetDoubleValue(drClaim, GDI_Constants.DBCOLUMN_COPAY_REDUCTION_AMOUNT);
            if (copayReduction >0)
            {
                double copay = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
                if (copay >0)
                {
                    copay = copay + copayReduction;
                    drClaim[CoreConstants.DBCOLUMN_COPAY]=copay;
                }
            }

        }
       
    }
  
}
