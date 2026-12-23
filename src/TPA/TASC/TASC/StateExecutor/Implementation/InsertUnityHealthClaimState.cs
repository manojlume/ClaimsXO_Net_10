using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;


namespace CXC.TASC.StateExecutor.Implementation
{
    class InsertUnityHealthClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertUnityHealthClaimState));

        private static readonly string PROVIDER_ID_PREFIX_FOR_MEDICAL_CLAIMS = "UH";

        #region init vars

        private static readonly string PATTERN_CLAIMFILE = "ClaimsFile";
        private static readonly string PATTERN_MEMBERFILE = "EligibilityFile";
                
        protected static string SCHEMA_MEMBER_FILE = "UnityHealthMember_schema.xml";

        private static readonly string MEMBERSFILE_PAYORID = "ParticipantId";
        private static readonly string MEMBERSFILE_EIN = "ClientFederalId";
        private static readonly string MEMBERSFILE_PATIENTFIRSTNAME = "FirstName";
        private static readonly string MEMBERSFILE_PATIENTLASTNAME = "LastName";
        private static readonly string MEMBERSFILE_PATIENTMIDDLEINITIAL = "MiddleName";
        private static readonly string MEMBERSFILE_DEPENDANTID = "DependantId";
     
        
        private DataTable dtMember = null;
        #endregion init vars


        protected override bool IsClaimFile(string sourceFileNameWithPath)
        {

            bool isClaimFile = false;
            string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
            if (sourceFileName.Contains(PATTERN_CLAIMFILE))
            {
                isClaimFile = true;
            }
            return isClaimFile;
        }


        protected override void IntilializeDependencies(string claimFileNameWithPath, DataTable dtClaim, IDataHandler dh = null)
        {
            string folder = System.IO.Path.GetDirectoryName(claimFileNameWithPath);


            string sourceMemberFileName = null;
            sourceMemberFileName = claimFileNameWithPath.Replace(PATTERN_CLAIMFILE, PATTERN_MEMBERFILE);
            dtMember = GetMemberTable(sourceMemberFileName, folder, tpaId, carrierId);


        }

        
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetServiceType(drClaim);
            SetEIN(drClaim);

            SplitClaimNumber(drClaim);

           
            SetReimbursementType(drClaim);
            SetAmount(drClaim);
            
            SetPatientDetails(drClaim, dtMember);

            SetProviderId(drClaim);
        }

        
        protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            #region update ProcessedDate for flagged claims
            int noOfRowsFlagged = dh.UpdateData(SQLSource.GenUpdateSqlForProcessedDateForFilteredClaims(tpaId, carrierId));
            StringBuilder processedMsg = new StringBuilder("No. of Rows flagged  = ").Append(noOfRowsFlagged);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
            #endregion update ProcessedDate for flagged claims
        }


        private void SetProviderId(DataRow drClaim)
        {
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);
            string vendorId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_2);

            string providerId = null;
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH) && !String.IsNullOrEmpty(vendorId))
            {
                providerId = new StringBuilder(PROVIDER_ID_PREFIX_FOR_MEDICAL_CLAIMS).Append(vendorId.Trim()).ToString();
            }
            else
            {
                providerId = vendorId;
            }
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID] = providerId;
        }


        private void SetServiceType(DataRow drClaim)
        {
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;

            string serviceAndAmountType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_1);

            if (serviceAndAmountType.ToUpper().Equals(TASC_Constants.CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_PHARMA_DEDUCTIBLE) || serviceAndAmountType.ToUpper().Equals(TASC_Constants.CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_PHARMA_COPAY))
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        }

        private void SetEIN(DataRow drClaim)
        {
            string planTypeId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PLAN_ID);
            string[] planTypeIdParts = planTypeId.Split('-');
            string ein = planTypeIdParts[0].Trim();
            drClaim[CoreConstants.DBCOLUMN_EIN] = ein;
        }
        
        
        private void SetReimbursementType(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            if (adjustmentType.Equals(TASC_Constants.CLAIM_INDICATOR_UNITY_REIMBURSEMENT_TYPE_REVERSAL))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }
        
     
        private void SetAmount(DataRow drClaim)
        {
            double copay = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
            double deductible=0;
            double coins = 0; 

         
            string serviceAndAmountType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_1);

            if (serviceAndAmountType.ToUpper().Equals(TASC_Constants.CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_MEDICAL_DEDUCTIBLE) || serviceAndAmountType.ToUpper().Equals(TASC_Constants.CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_PHARMA_DEDUCTIBLE))
            {
                deductible = copay;
                copay = 0;
            }
            else if (serviceAndAmountType.ToUpper().Equals(TASC_Constants.CLAIM_INDICATOR_UNITY_AMOUNT_TYPE_MEDCICAL_COINSURANCE))
            {
                coins = copay;
                copay = 0;
            }

            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
            {
                copay = copay * -1;
                deductible = deductible * -1;
                coins = coins * -1;
            }


            drClaim[CoreConstants.DBCOLUMN_COPAY] = copay;
            drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = deductible;
            drClaim[CoreConstants.DBCOLUMN_COINS] = coins;

        }

        
        private DataTable GetMemberTable(string memberFileName, string folderName, string tpaId, string carrierId)
        {

            string memberFileNameWithPath = System.IO.Path.Combine(folderName, memberFileName);

            DataTable dtMember = Helper.ConvertClaimToDataTable(memberFileNameWithPath, CoreConstants.FILE_EXTN_TXT, SCHEMA_MEMBER_FILE, tpaId, carrierId);
            
            foreach (DataRow drMember in dtMember.Rows)
            {
                drMember[MEMBERSFILE_EIN] = Helper.RemoveHyphensAndSpaces(Convert.ToString(drMember[MEMBERSFILE_EIN]));
                drMember[MEMBERSFILE_PAYORID] = Helper.RemoveHyphensAndSpaces(Convert.ToString(drMember[MEMBERSFILE_PAYORID]));
                string dependantId = Helper.RemoveHyphensAndSpaces(Convert.ToString(drMember[MEMBERSFILE_DEPENDANTID]));

                if (String.IsNullOrEmpty(dependantId))
                {
                    drMember[MEMBERSFILE_DEPENDANTID]=drMember[MEMBERSFILE_PAYORID] ;
                }
            }

            DataColumn[] keys = new DataColumn[1];
            DataColumn dcDependantId = dtMember.Columns[MEMBERSFILE_DEPENDANTID];
            keys[0] = dcDependantId;
            dtMember.PrimaryKey = keys;

            return dtMember;
        }


        private void SplitClaimNumber(DataRow drClaim)
        {
          
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);

            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                string claimNumber=Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                string claimRecordNumber = claimNumber.Substring(claimNumber.Length -5, 5);
                claimNumber= claimNumber.Substring(0,claimNumber.Length-5);
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = Helper.RemoveHyphensAndSpaces(claimNumber);
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = claimRecordNumber;
            }

        }


        private void SetPatientDetails(DataRow drClaim, DataTable dtMember)
        {
             string patientId = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PATIENT_ID]);
        
            if (!String.IsNullOrEmpty(patientId))
            {
                string[] keys = new string[1] { patientId };

                DataRow drMember = dtMember.Rows.Find(keys);

                if (drMember != null)
                {
                    drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = drMember[MEMBERSFILE_PATIENTFIRSTNAME];
                    drClaim[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = drMember[MEMBERSFILE_PATIENTLASTNAME];
                    drClaim[CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME] = drMember[MEMBERSFILE_PATIENTMIDDLEINITIAL];
                }

                else
                {
                    StringBuilder errorMsg = new StringBuilder("Did not find matching ");
                    errorMsg.Append("MEMBER_ID(=").Append(patientId).Append(") ");
                    errorMsg.Append("in Members File");
                    throw new ApplicationException(errorMsg.ToString());
                }

            }
            else
            {
                StringBuilder errorMsg = new StringBuilder("Unable to lookup Patient Info. ");
                errorMsg.Append("MEMBER_ID(=").Append(patientId).Append(") ");
                errorMsg.Append("is null in input Claim file ");
                throw new ApplicationException(errorMsg.ToString());
            }

        }

    }
}


