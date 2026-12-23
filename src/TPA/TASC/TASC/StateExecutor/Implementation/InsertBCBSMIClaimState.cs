using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    class InsertBCBSMIClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertBCBSMIClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetReimbursementType(drClaim);

            SetProviderName(drClaim);
        }


        //protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        //{
        //    int updateCountForEIN = dh.UpdateData(SQLSource.GetUpdatePatientNameSqlInClaims(tpaId, carrierId));
        //    StringBuilder processedMsg = new StringBuilder("Updated Patient First Name and Last Name for ").Append(updateCountForEIN).Append(" rows");
        //    log.Info(processedMsg.ToString());
        //    Console.WriteLine(processedMsg.ToString());
        //}


        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementTypeStr = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            int adjustmentNumber = Helper.GetIntValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            if (adjustmentNumber == 0)
            {
                reimbursementTypeStr = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            }
            else if (adjustmentNumber % 2 != 0)
            {
                reimbursementTypeStr = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementTypeStr;
        }


        private void SetProviderName(DataRow drClaim)
        {
            string providerName = null;

            string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
            if (!String.IsNullOrEmpty(providerFirstName))
            {
                providerFirstName = providerFirstName.Trim();
            }

            string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]);
            if (!String.IsNullOrEmpty(providerLastName))
            {
                providerLastName = providerLastName.Trim();
            }

            if (!String.IsNullOrEmpty(providerFirstName) && String.IsNullOrEmpty(providerLastName))
            {
                providerName = providerFirstName;
                providerFirstName = null;
            }

            if (String.IsNullOrEmpty(providerFirstName) && !String.IsNullOrEmpty(providerLastName))
            {
                providerName = providerLastName;
                providerLastName = null;
            }

            drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = providerFirstName;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerLastName;
        }
        
    }
}
