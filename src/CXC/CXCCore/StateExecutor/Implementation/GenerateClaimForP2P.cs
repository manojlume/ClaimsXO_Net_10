using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXCCore.StateExecutor.Implementation
{
    class GenerateClaimForP2P : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(GenerateClaimForP2P));

        
        protected override string GetSelectSql()
        {
            string selectSql = SQLSource.GenSelectSqlForPendingClaimsToP2P(this.LifeCycle.TPAId, this.carrierId, this.serviceType, this.ein);
            return selectSql;
        }



        protected override void MassageDataRow(DataRow drClaim)
        {
            string providerName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME]);
            if (!String.IsNullOrEmpty(providerName))
            {
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = DBNull.Value;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerName;
            }
            else
            {
                string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
                string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]);
                if (String.IsNullOrEmpty(providerLastName) && !String.IsNullOrEmpty(providerFirstName))
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = DBNull.Value;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerFirstName;
                }

            }
        }



        protected override string DetermineOutputFileName()
        {
            DateTime currentDate = DateTime.Now;
            string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST2);


            //string formattedfileDateStr = GDI_Constants.PATTERN_REPROCESS;
            //if (fileDate != null)
            //{
            //    formattedfileDateStr = String.Format(String.Format("{0:yyyyMMdd}", fileDate));
            //}


            //string targetName = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_TARGET_FILE_NAME);
            string targetName = targetFileNameTemplate;
            //targetName = targetName.Replace(GDI_Constants.PLACEHOLDER_FILE_DATE, formattedfileDateStr);
            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId);

            return targetName;
        }




        protected override void PerformPostGenUpdate(IDataHandler dh, ICollection<int> processedClaims)
        {
            //int updateCountForProcessedClaims = dh.UpdateData(GDI_SQLSource.GenUpdateSqlPendingClaimsToP2P(this.LifeCycle.TPAId, this.carrierId, this.serviceType));
            //log.Info("Updated P2PStatus to " + "POSTEDTOP2P" + " for " + updateCountForProcessedClaims + " claim rows");


            string postGenUpdateSql = SQLSource.GetP2PStatusUpdateSql(tpaId, processedClaims);
            if (!String.IsNullOrEmpty(postGenUpdateSql))
            {
                int updatedRecordCount = dh.UpdateData(postGenUpdateSql);
                StringBuilder processedMsg = new StringBuilder("Set P2PStatus to ").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());
            }
        }

      
    }
}
