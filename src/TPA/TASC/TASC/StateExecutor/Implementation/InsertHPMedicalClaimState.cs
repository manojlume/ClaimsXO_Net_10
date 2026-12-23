using System;
using System.Data;
using System.Text;
using CXCCore;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertHPMedicalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertHPMedicalClaimState));
      

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetReimbursementType(drClaim);
            SetPayTheProvider(drClaim);
        }
     
        private void SetPayTheProvider(DataRow drClaim)
        {
            string groupPracticeCode = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER]);
            string payTheProvider = ClaimConstants.CLAIM_PAYTHEPROVIDER_YES;

            if (!String.IsNullOrEmpty(groupPracticeCode))
            {
                if (groupPracticeCode.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_GROUP_PRACTICE_CODE))
                {
                    payTheProvider = ClaimConstants.CLAIM_PAYTHEPROVIDER_NO;
                }
            }
            drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = payTheProvider;
        }
        
        
        private void SetReimbursementType(DataRow drClaim)
        {
            int reimbursementType = 0;

            string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            string adjusticationSystem = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_LOB]);
            if (!String.IsNullOrEmpty(adjusticationSystem))
            {
                adjusticationSystem = adjusticationSystem.Trim();
                if (adjusticationSystem.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_ISE))
                {
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 12);
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(12, 2);
                    drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = inputClaimNumber.Substring(14, 2);
                    reimbursementType = Convert.ToInt16(inputClaimNumber.Substring(14, 2));
                }
                else if (adjusticationSystem.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_OHI))
                {
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 14);
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(14, 4);
                    drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = inputClaimNumber.Substring(18, 4);
                    reimbursementType = Convert.ToInt16(inputClaimNumber.Substring(18, 4));
                }
                else
                {
                    StringBuilder errorMsg = new StringBuilder("Invalid Adjudication System in Claim File: ").Append(adjusticationSystem).Append(" for inputClaimNumber= ").Append(inputClaimNumber);
                    Console.WriteLine(errorMsg.ToString());
                    log.Error(errorMsg.ToString());
                    throw new ApplicationException(TASC_Constants.MSG_INVALID_ADJUDICATION_SYSTEM);
                }
            }
            else
            {
                StringBuilder errorMsg = new StringBuilder("Missing Adjudication System in Claim File for inputClaimNumber= ").Append(inputClaimNumber);
                Console.WriteLine(errorMsg.ToString());
                log.Error(errorMsg.ToString());
                throw new ApplicationException(TASC_Constants.MSG_MISSING_ADJUDICATION_SYSTEM);
            }

            drClaim[CoreConstants.DBCOLUMN_NOTES] = inputClaimNumber;
           
            string reimbursementTypeStr = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;

            if (reimbursementType == 0)
            {
                reimbursementTypeStr = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            }
            else if (reimbursementType % 2 != 0)
            {
                reimbursementTypeStr = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementTypeStr;

        }


    }
}
