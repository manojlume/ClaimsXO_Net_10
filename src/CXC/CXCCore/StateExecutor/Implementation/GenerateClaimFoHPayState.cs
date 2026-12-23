using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Enterprise.Implementation;

namespace CXCCore.StateExecutor.Implementation
{
    class GenerateClaimForHPayState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateClaimForHPayState));


        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = SQLSource.GenSelectSqlForClaimsToHPay(this.LifeCycle.TPAId, this.carrierId, this.serviceType, this.ein);
            return sqlWithParameters;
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



        protected override void PerformPostGenUpdate(IDataHandler dh, IList<int> processedClaims)
        {

            SqlWithParameters sqlWithParameters = SQLSource.GetP2PStatusUpdateToPostedToHPaySql(tpaId, processedClaims);
            if (!String.IsNullOrEmpty(sqlWithParameters.Sql))
            {
                int updatedRecordCount = dh.UpdateData(sqlWithParameters);
                StringBuilder processedMsg = new StringBuilder("Set P2PStatus to ").Append(ClaimConstants.CLAIM_P2PSTATUS_POSTED).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());
            }
        }

      
    }
}
