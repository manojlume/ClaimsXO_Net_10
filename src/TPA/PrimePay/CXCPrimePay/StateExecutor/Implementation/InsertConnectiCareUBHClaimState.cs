using log4net;
using System.Data;
using System.IO;
using System;
using System.Collections.Generic;
using CXCCore;
using CXCCore.Utility;
using CXCCore.Enterprise.Interface;
using System.Text;
using CXC.PrimePay.Utility;
using System.Linq;
using CXCCore.Enterprise.Implementation;
using CXCPrimePay.Utility;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    public class InsertConnectiCareUBHClaimState : CXC.PrimePay.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertConnectiCareUBHClaimState));
 
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetEmployeeAndPatientData(drClaim);
            SetInNetwork(drClaim);
            SetCoinsAndCoPayAmount(drClaim);
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE] = PrimePay_Constants.SERVICE_TYPE_CODE_FOR_CTCARE_UBH_CLAIMS;
            CollectProviderInfo(drClaim);
        }

       

        protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            #region Update PatientSSN in Claim Table
            int updateCountForClaims = dh.UpdateData(PrimePay_SQLSource.UpdatePatientSSNBasedOnPatientID(tpaId, carrierId, serviceType));
            StringBuilder processedMsg = new StringBuilder("No. of Employee Claims updated with Patient SSN based on PatientID : ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
            #endregion
        }

       


        #region Massage Claims
        private void SetEmployeeAndPatientData(DataRow drClaim)
        {
            string patientMemberNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_ID);
            string patientDependencyCode = patientMemberNumber.Substring(patientMemberNumber.Length - 2, 2);
            
            //Setting the last two digits in SubscriberID as 01, as we would require SubscriberID for looking up memberData from memberMap table where employee record is represented by a memberid having '01' as suffix.
            drClaim[CoreConstants.DBCOLUMN_SUBSCRIBER_ID] = patientMemberNumber.Substring(0, 9) + PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_DEPENDENCY_CODE_EMPLOYEE;
            drClaim[CoreConstants.DBCOLUMN_DEPENDENCY_CODE] = patientDependencyCode;

            PrimePay_Helper.SeparateMiddleNameFromFirstName(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME, CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME);
            
        }

        private static void SetInNetwork(DataRow drClaim)
        {
            # region Set InNetwork column

            string claimPaidAs = drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_1].ToString();
            //if P1.ClaimPaidAs value contains the string "Non-Par", then treat it as Out of Network, else the claim is in network.
            if (!string.IsNullOrEmpty(claimPaidAs) && claimPaidAs.Contains(PrimePay_Constants.CLAIM_INDICATOR_FOR_UBH_FEED_IN_NETWORK_NO))
            {
                drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = PrimePay_Constants.CLAIM_IN_NETWORK_NO;
            }
            else 
                drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = PrimePay_Constants.CLAIM_IN_NETWORK_YES;
            
            #endregion
        }

        private static void SetCoinsAndCoPayAmount(DataRow drClaim)
        {
            string copayType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_2);

            if (String.Compare(copayType,PrimePay_Constants.CLAIM_INDICATOR_FOR_UBH_EXPENSE_TYPE_COINSURANCE,true)==0)
            {
                drClaim[CoreConstants.DBCOLUMN_COINS] = drClaim[CoreConstants.DBCOLUMN_COPAY];
                drClaim[CoreConstants.DBCOLUMN_COPAY] = DBNull.Value;
            }
        }
        #endregion Massage Claims


    }


}

