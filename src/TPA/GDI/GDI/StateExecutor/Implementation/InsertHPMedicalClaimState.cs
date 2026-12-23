using System;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertHPMedicalClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertHPMedicalClaimState));

        public static readonly string EIN_NEW_HAMPSHIRE_BANKERS_ASSOCIATION_INSURANCE_TRUST = "C56833";
        public static readonly string DIVISION_NHCDFA = "0586590008";
        public static readonly string EIN_ARC_OF_SOUTH_NORFOLK_AND_LIFEWORK = "C10977";
        public static readonly string[] DIVISION_LIFEWORK =  {"0149710000","0149710001","0893790000","0893790001"};
        public static readonly string[] DIVISION_ARC_OF_SOUTH_NORFOLK = { "0149710002", "0149710003", "0893790002", "0893790003" }; 
        public static readonly string EIN_LIFEWORK = "LIFEWORK";
        public static readonly string EIN_ARCSONOR = "ARCSONOR";

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            //needed for re-processed claims. 
            //Note:  this has to be done before SeparateOutClaimNumberInfo() is called since otherwise Notes column
            //will be overwritten
            string relationshipToSubscriberDesc = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_NOTES);
            if (!String.IsNullOrEmpty(relationshipToSubscriberDesc))
            {
                string[] descParts = relationshipToSubscriberDesc.Split(':');
                if (descParts != null && descParts.Length == 3)
                {
                    //drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME] = descParts[1];

                    drClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = descParts[2];
                }

            }


            //SetFileDate(drClaim);
           

            drClaim[CoreConstants.DBCOLUMN_TPA_PARTICIPANT_ID] = drClaim[CoreConstants.DBCOLUMN_SUBSCRIBER_ID];
            drClaim[CoreConstants.DBCOLUMN_PLAN_ID] = drClaim[CoreConstants.DBCOLUMN_GROUP_ID];
            drClaim[CoreConstants.DBCOLUMN_EMPLOYER_NAME] = drClaim[CoreConstants.DBCOLUMN_EIN]; 
            //drClaim[CoreConstants.DBCOLUMN_EIN] = drClaim[CoreConstants.DBCOLUMN_GROUP_ID];
            SetEIN(drClaim);
            SeparateOutClaimNumberInfo(drClaim);

            SetPayTheProvider(drClaim);
        }





        //TODO: Remove this later
        //private void SeparateOutClaimNumberInfoOld(DataRow drClaim)
        //{
        //    string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0, 12);
        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = claimNumber.Substring(12, 2);
        //    drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = claimNumber.Substring(14, 2);
        //    drClaim[CoreConstants.DBCOLUMN_NOTES] = claimNumber;

        //    int reimbursementType = Convert.ToInt16(claimNumber.Substring(14, 2));
        //    string reimbursementTypeStr = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;

        //    if (reimbursementType == 0)
        //    {
        //        reimbursementTypeStr = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
        //    }
        //    else if (reimbursementType % 2 != 0)
        //    {
        //        reimbursementTypeStr = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
        //    }
        //    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementTypeStr;
        //}
       

      
        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            int reimbursementType = 0;

            string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            string adjusticationSystem = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_LOB]);
            if (!String.IsNullOrEmpty(adjusticationSystem))
            {
                adjusticationSystem = adjusticationSystem.Trim();
                if (adjusticationSystem.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_ISE))
                {
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 12);
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(12, 2);
                    drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = inputClaimNumber.Substring(14, 2);
                    reimbursementType = Convert.ToInt16(inputClaimNumber.Substring(14, 2));
                }
                else if (adjusticationSystem.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_ADJUDICATION_SYSTEM_OHI))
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


        private void SetEIN(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_EIN] = drClaim[CoreConstants.DBCOLUMN_GROUP_ID];

            string ein = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EIN);
            string divisionId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_DIVISION_ID);

            if (String.Compare(ein, EIN_NEW_HAMPSHIRE_BANKERS_ASSOCIATION_INSURANCE_TRUST, true) == 0 && String.Compare(divisionId, DIVISION_NHCDFA, true) == 0)
            {
                drClaim[CoreConstants.DBCOLUMN_EIN] = new StringBuilder(ein).Append("-").Append(divisionId);
            }

            // Task # 19932 - Map Arc of South Norfolk & Lifeworks to different Employer Codes
            if (String.Compare(ein, EIN_ARC_OF_SOUTH_NORFOLK_AND_LIFEWORK, true) == 0 && (Array.Exists(DIVISION_LIFEWORK, element => element == divisionId)))
            {
                drClaim[CoreConstants.DBCOLUMN_EIN] = EIN_LIFEWORK;
            }
            else if (String.Compare(ein, EIN_ARC_OF_SOUTH_NORFOLK_AND_LIFEWORK, true) == 0 && (Array.Exists(DIVISION_ARC_OF_SOUTH_NORFOLK, element => element == divisionId)))
            {
                drClaim[CoreConstants.DBCOLUMN_EIN] = EIN_ARCSONOR;
            }
        }


        private void SetPayTheProvider(DataRow drClaim)
        {
            string providerId=Helper.GetStringValue(drClaim,CoreConstants.DBCOLUMN_PAY_THE_PROVIDER,true);
            if (providerId!=null && providerId.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_HPMEDICAL_PAY_THE_PROVIDER_NOT_APPLICABLE))
            {
                drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER]=DBNull.Value;
            }
        }



        //private void SetFileDate(DataRow drClaim)
        //{
        //    string sourceFileName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);
        //    string fileDateStr = HPHC_Helper.GetFileDateFromFileName(sourceFileName, serviceType).Trim();
        //    try
        //    {
        //        DateTime fileDate = DateTime.Parse(fileDateStr);
        //        drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_DATE] = fileDate;
        //    }
        //    catch { } //do nothing if it is REPROCESS
        //}

    }
}
