using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertHPPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertHPPharmaClaimState));

        public static readonly string EIN_NEW_HAMPSHIRE_BANKERS_ASSOCIATION_INSURANCE_TRUST = "C56833";
        public static readonly string DIVISION_NHCDFA = "0586590008";
        public static readonly string EIN_ARC_OF_SOUTH_NORFOLK_AND_LIFEWORK = "C10977";
        public static readonly string[] DIVISION_LIFEWORK = { "0149710000", "0149710001", "0893790000", "0893790001" };
        public static readonly string[] DIVISION_ARC_OF_SOUTH_NORFOLK = { "0149710002", "0149710003", "0893790002", "0893790003" }; 
        public static readonly string EIN_LIFEWORK = "LIFEWORK";
        public static readonly string EIN_ARCSONOR = "ARCSONOR";

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {

            //needed for re-processed claims. 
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

            //drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            //drClaim[CoreConstants.DBCOLUMN_SERVICE_TO] = drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM];
            //drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = ClaimConstants.CLAIM_DEFAULT_SERVICE_NUMBER;

            SetClaimNumber(drClaim);

            SetReimbursementType(drClaim);
            if (HasNegativeAmounts(drClaim))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }

        }
     
        
        /// <summary>
        /// Note: 
        /// For AdjustmentType 1 (N), input Cliam# is the the original claim number, RefClaim# is blank
        /// For AdjustmentType 2 (N), input Claim# is a new claim number, RefClaim# refers to Reversal Claim #
        /// For AdjustmentType 3 (R), input Claim# is the Reversal Claim #, RefClaim # is the original (1) or the new claim number (2)
        /// For AdjustmentType 4 (R), input Claim# is the original claim number, RefClaim# refers to Reversal Claim #
        /// For AdjustmentType 5 (A), input Claim# is the original claim number, RefClaim# refers to Reversal Claim #
        /// So for only Claims with AdjustmentType 3, is there a need to swap Claim# and RefClaim#
        /// </summary>
        /// <param name="drClaim"></param>
        private void SetClaimNumber(DataRow drClaim)
        {
            int adjustmentType = Convert.ToInt16(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);

            switch (adjustmentType)
            {
                
                case 3:
               
                    string claimRefNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER]);
                    string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                    
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimRefNumber;
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER] = claimNumber;
                    drClaim[CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER] = drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER];
                    break;

                default:
                    break;
            }
            drClaim[CoreConstants.DBCOLUMN_NOTES] = DBNull.Value;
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


        private void SetReimbursementType(DataRow drClaim)
        {
            int adjustmentType = Convert.ToInt16(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
            string reimbursementType = null;
            switch (adjustmentType)
            {
                case 1:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                    break;
                case 2:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                    break;
                case 3:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                    break;
                case 4:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                    break;
                case 5:
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                    break;
                default:
                    break;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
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
