using System;
using System.Data;
using System.Text;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertAmeritasDentalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertAmeritasDentalClaimState));

        //private int rowNumberInFeed = 0;

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //drClaim[CoreConstants.DBCOLUMN_TARGET_SYSTEM] = TASC_Constants.CLAIM_PROCESSED_DCS;
            //SetClaimNumber(drClaim);
            //SetClaimRecordNumber(drClaim);
            SplitProviderName(drClaim);
            SetDeniedAmount(drClaim);
        }

        protected override void IntilializeDependencies(string sourceFile, DataTable dtClaim, IDataHandler dh = null)
        {
           // rowNumberInFeed = 0;
        }



        protected override void MassageClaimsBeforeExit(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            #region  flag  claims

  

            //int noOfRowsFlagged = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlForUnclearAmeritasReversalClaims(tpaId, carrierId, serviceType));
            //StringBuilder processedMsg = new StringBuilder("No. of VO & RE Rows flagged ").Append(TASC_Constants.CLAIM_PROCESSED_UNCLEAR_REVERSAL_CODE).Append("= ").Append(noOfRowsFlagged);
            //log.Info(processedMsg.ToString());
            //Console.WriteLine(processedMsg.ToString());



            //noOfRowsFlagged = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlForAmeritasClaimsWithDuplicateProcedure(tpaId, carrierId, serviceType));
            //processedMsg = new StringBuilder("No. of DP Rows flagged ").Append(TASC_Constants.CLAIM_PROCESSED_DUPLICATE_PROCEDURE).Append("= ").Append(noOfRowsFlagged);
            //log.Info(processedMsg.ToString());
            //Console.WriteLine(processedMsg.ToString());


            // set processed flag since these claims need to included in DCS manual file
            int noOfRowsUpdated = dh.UpdateData(TASC_SQLSource.GenUpdateProcessedSqlFoDCSClaims(carrierId, ClaimConstants.CLAIM_PROCESSED_TOBEDONE));
            StringBuilder processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append(" for ").Append(noOfRowsUpdated).Append(" DCS claims.");
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
            

            #endregion  flag  claims

        }


        //private void SetClaimNumber(DataRow drClaim)
        //{
        //    string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER, true);
          
        //    string dateStr= String.Format("{0:yyMMdd}", DateTime.Today);
        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber + "_" + dateStr;

        //    rowNumberInFeed++;

        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = rowNumberInFeed;
        //}



        //private void SetClaimRecordNumber(DataRow drClaim)
        //{

        //    rowNumberInFeed++;

        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = rowNumberInFeed;
        //}


        private void  SetDeniedAmount(DataRow  drClaim)
        {
            double val = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_1);
            drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_1]=val/100;
        }


        private void SplitProviderName(DataRow drClaim)
        {
            string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);

            if (!String.IsNullOrEmpty(providerName) && providerName.Contains(","))
            {
                string[] providerNameParts = providerName.Split(',');
                string providerFirstName = providerNameParts[1];
                string providerLastName = providerNameParts[0];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = providerFirstName;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerLastName;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = DBNull.Value;
            }

        }

    }
}
