using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CXC.PrimePay.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCPrimePay.Utility;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXC.PrimePay.StateExecutor.Implementation
{
    public class InsertConnectiCareClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        #region global variables

        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertConnectiCareClaimState));

        private static readonly string MEDICAL_CLAIM_LAYOUT_FILENAME = "ConnectiCare_MedicalClaimRecord_schema.xml";
        private static readonly string PHARMA_CLAIM_LAYOUT_FILENAME = "ConnectiCare_PharmacyClaimRecord_schema.xml";
        private static readonly string PROVIDER_DETAILS_LAYOUT_FILENAME = "ConnectiCare_ProviderRecord_schema.xml";
        private static readonly string MEMBER_DETAILS_LAYOUT_FILENAME = "ConnectiCare_MemberRecord_schema.xml";
        private static readonly string SPAN_DETAILS_LAYOUT_FILENAME = "ConnectiCare_SpanRecord_schema.xml";

        private static readonly string TEMP_MEDICAL_CLAIM_FILENAME = "CtCare_Temp_MedicalClaim_CURRENTDATE.txt";
        private static readonly string TEMP_PHARMA_CLAIM_FILENAME = "CtCare_Temp_PharmaClaim_CURRENTDATE.txt";
        private static readonly string TEMP_PROVIDER_DETAIL_FILENAME = "CtCare_Temp_ProviderDetail_CURRENTDATE.txt";
        private static readonly string TEMP_MEMBER_DETAILS_FILENAME = "CtCare_Temp_MemberDetails_CURRENTDATE.txt";
        private static readonly string TEMP_SPAN_DETAIL_FILENAME = "CtCare_Temp_SpanDetail_CURRENTDATE.txt";



        private static readonly string PATTERN_CLAIM_FILE = "PRIMEP2_";
        private static readonly string PATTERN_MEMBER_FILE = "PRIMEP1_";

        private DataTable dtProvider = null;
        private DataTable dtMember = null;
        private DataTable dtEmployee = null;
        private DataTable dtSpan = null;

        private string tempMedicalClaimslFileNameWithPath = null;
        private string tempPharmaClaimsFileNameWithPath = null;
        private string tempProviderDetailsFileNameWithPath = null;
        private string tempMemberFileNameWithPath = null;
        private string tempSpanFileNameWithPath = null;

        #endregion global variables

        protected override bool IsClaimFile(string sourceFileNameWithPath)
        {
            bool isClaimFile = false;
            string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
            if (sourceFileName.Contains(PATTERN_CLAIM_FILE))
            {
                isClaimFile = true;
            }
            return isClaimFile;
        }


        protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {

            #region read input claim file
            DataTable dtMedicalClaim = null;
            DataTable dtPharmaClaim = null;

            ReadClaimFile(sourceFile, out dtMedicalClaim, out dtPharmaClaim, out dtProvider);
            #endregion read input claim file


            #region Populate provider master
            if (dtMedicalClaim.Rows.Count > 0)
            {
                PopulateProviderMaster(dh, dtProvider);
            }

            #endregion Provider Workflow


            DataTable dtClaims = null;

            if (dtMedicalClaim.Rows.Count > 0 || dtPharmaClaim.Rows.Count > 0)
            {
                dtClaims = DataModelHandler.MakeClaimsTable();

                if (dtMedicalClaim.Rows.Count > 0)
                {
                    dh.GetTableColumns(dtMedicalClaim, mapType);
                    dh.FillDataTable(dtMedicalClaim, dtClaims, dateFormatInSourceFile);
                }

                if (dtPharmaClaim.Rows.Count > 0)
                {
                    dh.GetTableColumns(dtPharmaClaim, mapType);
                    dh.FillDataTable(dtPharmaClaim, dtClaims, dateFormatInSourceFile);
                }
            }




            return dtClaims;

        }


        protected override void IntilializeDependencies(string claimFileNameWithPath, DataTable dtClaims, IDataHandler dh)
        {
            string folder = System.IO.Path.GetDirectoryName(claimFileNameWithPath);
            string sourceMemberFileName = claimFileNameWithPath.Replace(PATTERN_CLAIM_FILE, PATTERN_MEMBER_FILE);
            string memberFileNameWithPath = System.IO.Path.Combine(folder, sourceMemberFileName);
            ReadMemberFile(memberFileNameWithPath, out dtMember, out dtSpan);

            var drEmployees = dtMember.AsEnumerable().Where(x => x.Field<string>(PrimePay_Constants.DBCOLUMN_ALT_DEP_CODE) == PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_DEPENDENCY_CODE_EMPLOYEE);
            dtEmployee = drEmployees.CopyToDataTable();

            DeleteMemberMap(dh);

            if (dtEmployee.Rows.Count > 0)
                PopulateMemberMap(dh);
        }


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetEmployeeInfo(drClaim);

            SetPatientInfo(drClaim); //Note: this should be called after SetEmployeeInfo() so that PayorId is already set

            SetEmployerInfo(drClaim);

            SetServiceType(drClaim);

            RemoveSpacesInAmounts(drClaim);

            if (String.Compare(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE), ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH) == 0)
            {
                SetProviderData(drClaim);
                SeparateOutClaimNumberInfo(drClaim);
                SetReimbursementType(drClaim);

                drClaim[CoreConstants.DBCOLUMN_SOURCE_HAS_DUMMY_CLAIM_LINE_NUMBER] = ClaimConstants.CLAIM_SOURCE_DUMMY_CLAIM_LINE_NUMBER_NO; //ResetHasDummyClaimLineNumber
            }
            else if (String.Compare(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE), ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA) == 0)
            {
                //Set inNetwork column to Y in case of Pharma Claims.
                drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = PrimePay_Constants.CLAIM_IN_NETWORK_YES;
            }

        }


        #region Member Map
        private void DeleteMemberMap(IDataHandler dh)
        {
            int deleteRecordCount = dh.DeleteData(PrimePay_SQLSource.GenDeleteSqlForMembers(tpaId, carrierId));
            StringBuilder processedMsg =
                new StringBuilder("No. of rows deleted from MemberMap table = ").Append(deleteRecordCount);
            Console.WriteLine(processedMsg);
            log.Info(processedMsg);
        }


        private void PopulateMemberMap(IDataHandler dh)
        {
            long numberOfMemberRowsAdded = 0;
            DataTable dtMemberMap = DataModelHandler.MakeMemberMapTable();



            foreach (DataRow drEmployee in dtEmployee.Rows)
            {

                string memberNumber = Helper.GetStringValue(drEmployee, PrimePay_Constants.DBCOLUMN_MEMBER_NUMBER);
                DataRow drSpan = GetSpan(dtSpan, memberNumber);

                if (drSpan != null)
                {
                    DataRow drMemberMap = dtMemberMap.NewRow();
                    drMemberMap[CoreConstants.DBCOLUMN_TPA_ID] = this.LifeCycle.TPAId;
                    drMemberMap[CoreConstants.DBCOLUMN_CARRIER_ID] = this.LifeCycle.CarrierId;
                    drMemberMap[CoreConstants.DBCOLUMN_MEMBER_ID] = String.Concat(Helper.GetStringValue(drEmployee, PrimePay_Constants.DBCOLUMN_ALT_KEY), Helper.GetStringValue(drEmployee, PrimePay_Constants.DBCOLUMN_ALT_DEP_CODE));
                    drMemberMap[CoreConstants.DBCOLUMN_MEMBER_SSN] =  drEmployee[PrimePay_Constants.DBCOLUMN_PAYOR_ID];
                    drMemberMap[CoreConstants.DBCOLUMN_EIN] =  drSpan[PrimePay_Constants.DBCOLUMN_EIN];

                    drMemberMap[CoreConstants.DBCOLUMN_FIRST_NAME] =drEmployee[PrimePay_Constants.DBCOLUMN_MEMBER_FIRST_NAME];
                    drMemberMap[CoreConstants.DBCOLUMN_LAST_NAME] = drEmployee[PrimePay_Constants.DBCOLUMN_MEMBER_LASTNAME];
                    PrimePay_Helper.SeparateMiddleNameFromFirstName(drMemberMap, CoreConstants.DBCOLUMN_FIRST_NAME, CoreConstants.DBCOLUMN_MIDDLE_NAME);

                    dtMemberMap.Rows.Add(drMemberMap);
                    dtMemberMap.AcceptChanges();
                }
                else
                {
                    //Exception is thrown in case no Span record is found for the member number,hence stop claim processing
                    StringBuilder msg = new StringBuilder(PrimePay_Constants.MSG_SPAN_RECORD_NOT_FOUND);
                    msg.Append(" for Member Number: ").Append(memberNumber);
                    throw new CXCException(new CXCExceptionContext { Comment = msg.ToString() });

                }
            }

            Helper.SecureData(dtMemberMap);
            if (dtMemberMap.Rows.Count > 0)
                numberOfMemberRowsAdded = dh.InsertBulkData(dtMemberMap);


            StringBuilder processedMsg = new StringBuilder("No. Of Member Rows Inserted: ").Append(numberOfMemberRowsAdded);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

        }
        #endregion Member Map


        #region Read Feeds

        private void ReadClaimFile(string claimFileNameWithPath, out DataTable dtMedicalClaim, out DataTable dtPharmaClaim, out DataTable dtProvider)
        {
            dtMedicalClaim = null;
            dtPharmaClaim = null;
            dtProvider = null;

            string stagingFolder = Path.GetDirectoryName(claimFileNameWithPath);

            tempMedicalClaimslFileNameWithPath = GetTempFileNameWithPath(stagingFolder, TEMP_MEDICAL_CLAIM_FILENAME);
            tempPharmaClaimsFileNameWithPath = GetTempFileNameWithPath(stagingFolder, TEMP_PHARMA_CLAIM_FILENAME);
            tempProviderDetailsFileNameWithPath = GetTempFileNameWithPath(stagingFolder, TEMP_PROVIDER_DETAIL_FILENAME);

            RemoveTempFiles(tempMedicalClaimslFileNameWithPath, tempPharmaClaimsFileNameWithPath, tempProviderDetailsFileNameWithPath);

            using (StreamWriter medicalClaimsStreamWriter = new StreamWriter(tempMedicalClaimslFileNameWithPath), pharmaClaimsStreamWriter = new StreamWriter(tempPharmaClaimsFileNameWithPath), providerDetailsStreamWriter = new StreamWriter(tempProviderDetailsFileNameWithPath))
            {
                using (StreamReader reader = new StreamReader(claimFileNameWithPath))
                {
                    string fileRecord = "";
                    bool skiprow = true; // to skip header row


                    while (reader.Peek() != -1)
                    {
                        fileRecord = reader.ReadLine();
                        if (skiprow) //skip header row
                        {
                            skiprow = false;
                            continue;
                        }
                        if (reader.Peek() == -1) // skip trailer row
                        {
                            break;
                        }
                        string rowType = GetRowType(fileRecord);

                        if (rowType.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_MEDICAL))
                        {
                            medicalClaimsStreamWriter.WriteLine(fileRecord);
                        }
                        else if (rowType.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_PHARMA_CLAIM))
                        {
                            pharmaClaimsStreamWriter.WriteLine(fileRecord);
                        }
                        else if (rowType.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_PROVIDER_DETAILS))
                        {
                            providerDetailsStreamWriter.WriteLine(fileRecord);
                        }
                    }
                }

                medicalClaimsStreamWriter.Flush();
                pharmaClaimsStreamWriter.Flush();
                providerDetailsStreamWriter.Flush();

            }

            if (File.Exists(tempMedicalClaimslFileNameWithPath))
            {
                dtMedicalClaim = Helper.ConvertClaimToDataTable(tempMedicalClaimslFileNameWithPath, CoreConstants.FILE_EXTN_TXT, MEDICAL_CLAIM_LAYOUT_FILENAME, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
            }
            if (File.Exists(tempPharmaClaimsFileNameWithPath))
            {
                dtPharmaClaim = Helper.ConvertClaimToDataTable(tempPharmaClaimsFileNameWithPath, CoreConstants.FILE_EXTN_TXT, PHARMA_CLAIM_LAYOUT_FILENAME, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);

            }
            if (File.Exists(tempProviderDetailsFileNameWithPath))
            {
                dtProvider = Helper.ConvertClaimToDataTable(tempProviderDetailsFileNameWithPath, CoreConstants.FILE_EXTN_TXT, PROVIDER_DETAILS_LAYOUT_FILENAME, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);

            }

            RemoveTempFiles(tempMedicalClaimslFileNameWithPath, tempPharmaClaimsFileNameWithPath, tempProviderDetailsFileNameWithPath);
        }


        private void ReadMemberFile(string memberFileNameWithPath, out DataTable dtMember, out DataTable dtSpan)
        {
            dtMember = null;
            dtSpan = null;

            string stagingFolder = Path.GetDirectoryName(memberFileNameWithPath);
            tempMemberFileNameWithPath = GetTempFileNameWithPath(stagingFolder, TEMP_MEMBER_DETAILS_FILENAME);
            tempSpanFileNameWithPath = GetTempFileNameWithPath(stagingFolder, TEMP_SPAN_DETAIL_FILENAME);

            RemoveTempFiles(tempMemberFileNameWithPath, tempSpanFileNameWithPath);

            using (StreamWriter memberStreamWriter = new StreamWriter(tempMemberFileNameWithPath), spanStreamWriter = new StreamWriter(tempSpanFileNameWithPath))
            {
                using (StreamReader reader = new StreamReader(memberFileNameWithPath))
                {
                    string fileRecord = "";
                    bool skiprow = true; // to skip header row
                    bool hasTrailerRow = true; // to skip trailer row
                    while (reader.Peek() != -1)
                    {
                        fileRecord = reader.ReadLine();

                        if (skiprow) //skip header row
                        {
                            skiprow = false;
                            continue;
                        }
                        if (reader.Peek() == -1 && hasTrailerRow) // skip trailer row
                        {
                            break;
                        }

                        string rowType = GetRowType(fileRecord);

                        if (rowType.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_MEMBER_DETAILS))
                        {
                            memberStreamWriter.WriteLine(fileRecord);
                        }
                        else if (rowType.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_SPAN_DETAILS))
                        {
                            spanStreamWriter.WriteLine(fileRecord);
                        }

                    }
                }

                memberStreamWriter.Flush();
                spanStreamWriter.Flush();


            }

            if (File.Exists(tempMemberFileNameWithPath))
            {
                dtMember = Helper.ConvertClaimToDataTable(tempMemberFileNameWithPath, CoreConstants.FILE_EXTN_TXT, MEMBER_DETAILS_LAYOUT_FILENAME, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
            }
            if (File.Exists(tempSpanFileNameWithPath))
            {
                dtSpan = Helper.ConvertClaimToDataTable(tempSpanFileNameWithPath, CoreConstants.FILE_EXTN_TXT, SPAN_DETAILS_LAYOUT_FILENAME, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);

            }

            RemoveTempFiles(tempMemberFileNameWithPath, tempSpanFileNameWithPath);
        }


        private static string GetRowType(string fileRecord)
        {
            return fileRecord.Substring(0, 1);
        }


        private static string GetTempFileNameWithPath(string folder, string fileName)
        {
            string today = String.Format("{0:yyyyMMdd}", DateTime.Today);
            string tempFileName = fileName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATE, today);
            return Path.Combine(folder, tempFileName);
        }


        private void RemoveTempFiles(string medicalClaimFileNameWithPath = null, string pharmaClaimFileNameWithPath = null, string providerDetailsFileNameWithPath = null, string memberDetailsFileNameWithPath = null, string spanDetailsFileNameWithPath = null)
        {
            if (File.Exists(medicalClaimFileNameWithPath))
            {
                File.Delete(medicalClaimFileNameWithPath);
            }
            if (File.Exists(pharmaClaimFileNameWithPath))
            {
                File.Delete(pharmaClaimFileNameWithPath);
            }
            if (File.Exists(providerDetailsFileNameWithPath))
            {
                File.Delete(providerDetailsFileNameWithPath);
            }
            if (File.Exists(memberDetailsFileNameWithPath))
            {
                File.Delete(memberDetailsFileNameWithPath);
            }
            if (File.Exists(spanDetailsFileNameWithPath))
            {
                File.Delete(spanDetailsFileNameWithPath);
            }
        }

        #endregion Read Feeds


        #region Populate ProviderMaster

        private void PopulateProviderMaster(IDataHandler dh, DataTable dtProvider)
        {
            long numberOfProviderRowsAdded = 0;
            DataTable dtNewProvider = PrimePay_Helper.ConstructNewProviderMasterRecords(dh, tpaId, dtProvider);

            if (dtNewProvider.Rows.Count > 0)
                numberOfProviderRowsAdded = dh.InsertBulkData(dtNewProvider);

            StringBuilder processedMsg = new StringBuilder("No. Of Provider Rows Inserted: ").Append(numberOfProviderRowsAdded);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }

        #endregion Populate ProviderMaster


        #region Massage Claims

        private void SetServiceType(DataRow drClaim)
        {
            string recordType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;

            if (String.Compare(recordType, PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_RECORD_TYPE_PHARMA_CLAIM) == 0)
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }

            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;

        }


        private void RemoveSpacesInAmounts(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_COPAY] = Regex.Replace(Convert.ToString(drClaim[CoreConstants.DBCOLUMN_COPAY]), PrimePay_Constants.REGEX_PATTEN_MIDDLE_WHITE_SPACE, "");
            drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = Regex.Replace(Convert.ToString(drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE]), PrimePay_Constants.REGEX_PATTEN_MIDDLE_WHITE_SPACE, "");

        }


        private void SetProviderData(DataRow drClaim)
        {



            DataRow drProvider = GetProvider(drClaim);

            if (drProvider != null)
            {
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = drProvider[CoreConstants.DBCOLUMN_ADDRESS_1];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] = drProvider[CoreConstants.DBCOLUMN_ADDRESS_2];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY] = drProvider[CoreConstants.DBCOLUMN_CITY];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = drProvider[PrimePay_Constants.DBCOLUMN_PROVIDER_FIRST_NAME];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = drProvider[PrimePay_Constants.DBCOLUMN_PROVIDER_LAST_NAME];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NUMBER] = drProvider[PrimePay_Constants.DBCOLUMN_PROVIDER_NUM];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = drProvider[CoreConstants.DBCOLUMN_STATE];


                string providerId = Helper.GetStringValue(drProvider, PrimePay_Constants.DBCOLUMN_PROVIDER_ID);
                string providerName = Helper.GetStringValue(drProvider, PrimePay_Constants.DBCOLUMN_PAYEE_NAME);
                string providerZip = Helper.GetStringValue(drProvider, CoreConstants.DBCOLUMN_ZIP);
                string providerStatus = Helper.GetStringValue(drProvider, PrimePay_Constants.DBCOLUMN_PROVIDER_STATUS);
                string providerFirstName = Helper.GetStringValue(drProvider, PrimePay_Constants.DBCOLUMN_PROVIDER_FIRST_NAME);
                string providerLastName = Helper.GetStringValue(drProvider, PrimePay_Constants.DBCOLUMN_PROVIDER_LAST_NAME);

                //Check if provider name is not available - Throw an application exception.
                if (string.IsNullOrEmpty(providerName) && string.IsNullOrEmpty(providerFirstName) && string.IsNullOrEmpty(providerLastName))
                {
                    StringBuilder msg = new StringBuilder(PrimePay_Constants.MSG_INCOMPLETE_PROVIDER_INFO);
                    msg.Append(" for Claim Number: ").Append(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER));
                    log.Error(msg.ToString());
                    throw new CXCMissingProviderException(new CXCExceptionContext { Comment = msg.ToString() });

                }
                else
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID] = providerId;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = providerZip;
                    drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = GetNetworkIndicator(providerStatus);
                    drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_8] = providerStatus;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = providerFirstName;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerLastName;
                }





            }

        }


        private string GetNetworkIndicator(string providerStatus)
        {
            if (!string.IsNullOrEmpty(providerStatus))
            {
                if (providerStatus.Equals(PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_IN_NETWORK_YES))
                {
                    return PrimePay_Constants.CLAIM_IN_NETWORK_YES;
                }
            }
            return PrimePay_Constants.CLAIM_IN_NETWORK_NO;
        }


        private DataRow GetProvider(DataRow drClaim)
        {
            string memberNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_ID);
            string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);

            DataRow drProvider = null;
            try
            {
                drProvider = dtProvider.AsEnumerable().First(provider => provider.Field<string>(PrimePay_Constants.DBCOLUMN_MEMBER_NUMBER) == memberNumber && provider.Field<string>(PrimePay_Constants.DBCOLUMN_CLAIM_NUMBER) == claimNumber);
            }
            catch (Exception ex)
            {
                StringBuilder warnMsg = new StringBuilder("\r\n").Append(PrimePay_Constants.MSG_PROVIDER_RECORD_NOT_FOUND);
                warnMsg.Append(" for MemberNumber = ").Append(memberNumber);
                warnMsg.Append(" and claimNumber = ").Append(claimNumber);
                Console.WriteLine(warnMsg.ToString());
                log.Warn(warnMsg.ToString());
               

                warnMsg = new StringBuilder("Error in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                Console.WriteLine(warnMsg);
                log.Warn(warnMsg);
                
            }

            return drProvider;
        }


        private DataRow GetMember(string memberNumber)
        {
            DataRow drMember;

            try
            {
                drMember = dtMember.AsEnumerable().First(member => member.Field<string>(PrimePay_Constants.DBCOLUMN_MEMBER_NUMBER) == memberNumber);
            }
            catch (Exception ex)
            {

                StringBuilder msg = new StringBuilder(PrimePay_Constants.MSG_MEMBER_RECORD_NOT_FOUND);
                msg.Append(" for Member Number: ").Append(memberNumber);
                log.Warn(msg.ToString());
                Console.WriteLine(msg.ToString());

                throw new CXCException(new CXCExceptionContext { Comment = PrimePay_Constants.MSG_MEMBER_RECORD_NOT_FOUND }, ex);
            }

            return drMember;
        }


        private void SetPatientInfo(DataRow drClaim)
        {
            string patientMemberNumber= Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_ID);
            DataRow drPatientMember = GetMember(patientMemberNumber);

            string dependencyCode = patientMemberNumber.Substring(patientMemberNumber.Length - 2, 2);
            bool isADependentClaim = (String.Compare(dependencyCode, PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_DEPENDENCY_CODE_EMPLOYEE) == 0) ? false : true;
            if (!isADependentClaim)
            {
                drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN] = drClaim[CoreConstants.DBCOLUMN_PAYOR_ID];
            }
            drClaim[CoreConstants.DBCOLUMN_DEPENDENCY_CODE] = dependencyCode;

            drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = drPatientMember[PrimePay_Constants.DBCOLUMN_MEMBER_FIRST_NAME];
            drClaim[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = drPatientMember[PrimePay_Constants.DBCOLUMN_MEMBER_LASTNAME];
            PrimePay_Helper.SeparateMiddleNameFromFirstName(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME, CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME);

            drClaim[CoreConstants.DBCOLUMN_PATIENT_DOB] = DateTime.ParseExact(Convert.ToString(drPatientMember[PrimePay_Constants.DBCOLUMN_MEMBER_YMDBIRTH]), "yyyyMMdd", CultureInfo.CurrentCulture);

        }


        private void SetEmployeeInfo(DataRow drClaim)
        {
            string patientMemberNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_ID);
            string dependencyCode = patientMemberNumber.Substring(patientMemberNumber.Length - 2, 2);

            string subscriberId = String.Concat(patientMemberNumber.Substring(0, 9), PrimePay_Constants.CLAIM_INDICATOR_FOR_CTCARE_DEPENDENCY_CODE_EMPLOYEE);

            DataRow drEmployeeMember = GetMember(subscriberId);
            string payorid = Helper.GetStringValue(drEmployeeMember, PrimePay_Constants.DBCOLUMN_PAYOR_ID).Trim();

            drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = payorid;
            drClaim[CoreConstants.DBCOLUMN_SUBSCRIBER_ID] = subscriberId;

            drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME] = drEmployeeMember[PrimePay_Constants.DBCOLUMN_MEMBER_FIRST_NAME];
            drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME] = drEmployeeMember[PrimePay_Constants.DBCOLUMN_MEMBER_LASTNAME];
            PrimePay_Helper.SeparateMiddleNameFromFirstName(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME, CoreConstants.DBCOLUMN_EMPLOYEE_MIDDLE_NAME);
        }


        private void SetEmployerInfo(DataRow drClaim)
        {

            string serviceDateStr = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_FROM);


            string memberNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_ID);

            DataRow drSpan = GetSpan(dtSpan, memberNumber, serviceDateStr);

            if (drSpan != null)
            {
                drClaim[CoreConstants.DBCOLUMN_DIVISION_ID] = drSpan[PrimePay_Constants.DBCOLUMN_DIVISION];

                if (drSpan[PrimePay_Constants.DBCOLUMN_EIN].ToString() != "" && drSpan[PrimePay_Constants.DBCOLUMN_EIN] != null)
                {
                    drClaim[CoreConstants.DBCOLUMN_EIN] = drSpan[PrimePay_Constants.DBCOLUMN_EIN];
                }
                else
                {
                    drClaim[CoreConstants.DBCOLUMN_EIN] = String.Empty;
                }
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_EIN] = String.Empty;
            }
        }


        private DataRow GetSpan(DataTable dtSpan, string memberNumber, string serviceDateStr = null)
        {

            DataRow drSpan = null;
            try
            {
                if (!string.IsNullOrEmpty(serviceDateStr))
                {
                    DateTime ServiceDate = DateTime.ParseExact(Convert.ToDateTime(serviceDateStr).ToString("yyyyMMdd"), "yyyyMMdd", CultureInfo.CurrentCulture);
                    drSpan = dtSpan.AsEnumerable().First(span => span.Field<string>(PrimePay_Constants.DBCOLUMN_MEMBER_NUMBER) == memberNumber && DateTime.ParseExact(span.Field<String>("YMDEFF"), "yyyyMMdd", CultureInfo.CurrentCulture) <= ServiceDate && DateTime.ParseExact(span.Field<String>("YMDEND"), "yyyyMMdd", CultureInfo.CurrentCulture) >= ServiceDate);
                }
                else
                {

                    drSpan = dtSpan.AsEnumerable().First(member => member.Field<string>(PrimePay_Constants.DBCOLUMN_MEMBER_NUMBER).Equals(memberNumber));

                }
            }
            catch (Exception ex)
            {
                StringBuilder warnMsg = new StringBuilder("\r\n").Append(PrimePay_Constants.MSG_SPAN_RECORD_NOT_FOUND);
                warnMsg.Append(" for memberNumber = ").Append(memberNumber);
                if (!string.IsNullOrEmpty(serviceDateStr))
                {
                    warnMsg.Append(" and ServiceDate = ").Append(String.Format("{0:yyyyMMdd}", serviceDateStr));
                }
                Console.WriteLine(warnMsg.ToString());
                log.Warn(warnMsg.ToString());
                

                warnMsg = new StringBuilder("Error in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                Console.WriteLine(warnMsg);
                log.Warn(warnMsg);
            }

            return drSpan;

        }


        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);

            try
            {
                int claimNumberLength = claimNumber.Length;
                drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = claimNumber.Substring(claimNumberLength - 2, 2);
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = claimNumber.Substring(claimNumberLength - 4, 2);
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0, claimNumberLength - 4);

            }
            catch (Exception ex)
            {
                throw new CXCException(new CXCExceptionContext { Comment = new StringBuilder("Error parsing ClaimNumber ").Append(claimNumber).ToString() }, ex);
            }


        }


        private void SetReimbursementType(DataRow drClaim)
        {

            int adjustmentType = Helper.GetIntValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            if (adjustmentType > 0)
            {
                reimbursementType = adjustmentType % 2 == 0 ? ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT : ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;

            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

        }



        #endregion Massage Claims


    }
}
