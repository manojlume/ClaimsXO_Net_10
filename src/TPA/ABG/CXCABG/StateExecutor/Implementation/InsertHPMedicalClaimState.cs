using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.ABG.StateExecutor.Implementation
{
    class InsertHPMedicalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertHPMedicalClaimState));
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_TPA_PARTICIPANT_ID] = drClaim[CoreConstants.DBCOLUMN_SUBSCRIBER_ID];
            drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_1] = drClaim[CoreConstants.DBCOLUMN_IN_NETWORK];
            drClaim[CoreConstants.DBCOLUMN_EIN] = drClaim[CoreConstants.DBCOLUMN_GROUP_ID];
            SeparateOutClaimNumberInfo(drClaim);
            SetPayTheProvider(drClaim);
            SetInNetwork(drClaim);

        }

        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            string adjusticationSystem = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_LOB]);
            int reimbursementType;
            if (!String.IsNullOrEmpty(adjusticationSystem))
            {
                adjusticationSystem = adjusticationSystem.Trim();
                if (adjusticationSystem.Equals(ABG_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_ISE))
                {
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 12);
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(12, 2);
                    drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = inputClaimNumber.Substring(14, 2);
                    reimbursementType = Convert.ToInt16(inputClaimNumber.Substring(14, 2));
                }
                else if (adjusticationSystem.Equals(ABG_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_OHI))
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
                    throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() });
                }
            }
            else
            {
                StringBuilder errorMsg = new StringBuilder("Missing Adjudication System in Claim File for inputClaimNumber= ").Append(inputClaimNumber);
                Console.WriteLine(errorMsg.ToString());
                log.Error(errorMsg.ToString());
                throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() });
            }

            //drClaim[CoreConstants.DBCOLUMN_NOTES] = inputClaimNumber;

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


        private void SetPayTheProvider(DataRow drClaim)
        {
            string providerId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAY_THE_PROVIDER, true);

            if (!String.IsNullOrEmpty(providerId))
            {
                if (providerId.Equals(ABG_Constants.CLAIM_INDICATOR_FOR_HPHCMEDICAL_GROUP_PRACTICE_CODE_M))
                {
                    drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = ABG_Constants.CLAIM_PAY_THE_PROVIDER_NO;
                }
            }

            drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = ABG_Constants.CLAIM_PAY_THE_PROVIDER_YES;
        }

        private void SetInNetwork(DataRow drClaim)
        {
            string inNetwork = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_IN_NETWORK, true);
            if (!String.IsNullOrEmpty(inNetwork))
            {
                if (inNetwork.Equals(ABG_Constants.CLAIM_INDICATOR_FOR_HPHCMEDICAL_NETWORK_INDICATOR_X) || inNetwork.Equals(ABG_Constants.CLAIM_INDICATOR_FOR_HPHCMEDICAL_NETWORK_INDICATOR_Y))
                {
                    drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = ABG_Constants.CLAIM_IN_NETWORK_YES;
                }
                else
                {
                    drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = ABG_Constants.CLAIM_IN_NETWORK_NO;
                }
            }
        }
    }
}
