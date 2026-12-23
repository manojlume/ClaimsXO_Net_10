
using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Interface;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class TestInsertClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertHealthPlusMedicalClaimState));

        //protected override int Run( )
        //{
        //    log=LogManager.GetLogger(typeof(TestInsertClaimState));
        //    Init(CoreConstants.FILE_EXTN_TXT, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH, null, false,true);
        //    return base.Run();
        //}



        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetReimbursementType(drClaim);

            //ApplyImpliedDecimal(drClaim);
        }


        protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            //int updateEINCountForClaims = dh.updateData("update claim set EIN='222785165' where CarrierId='HPHC' and EIN='450254909591' ");
            //log.Info("No of Rows for which EIN is updated to 222785165 =" + updateEINCountForClaims);

        }



        private void SetProviderName(DataRow drClaim)
        {
            string providerFacility = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME]);
            if (String.IsNullOrEmpty(providerFacility))
            {

                string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
                StringBuilder provider = new StringBuilder();
                if (!String.IsNullOrEmpty(providerFirstName))
                {
                    provider.Append(providerFirstName);
                }

                string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]);
                if (!String.IsNullOrEmpty(providerLastName))
                {
                    provider.Append(" ").Append(providerLastName);
                }

                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = provider.ToString();
            }

        }
        
        private void SetReimbursementType(DataRow drClaim)
        {
            string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 12);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(12, 2);

            string reimbursementTypeCode = inputClaimNumber.Substring(14, 2);
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            if (reimbursementTypeCode.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_REIMBURSEMENTTYPE_REVERSAL))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (reimbursementTypeCode.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_REIMBURSEMENTTYPE_ADJUSTMENT))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

        }

        //private void ApplyImpliedDecimal(DataRow drClaim)
        //{

        //    double value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = value / 100;
        //    }

        //    value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_COPAY]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_COPAY] = value / 100;
        //    }

        //    value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_COINS]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_COINS] = value / 100;
        //    }
        //}
    }
}
