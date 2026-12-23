using System;
using System.Data;
using System.IO;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class Insert_MMOHClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        private static readonly string DELIMITER = ";";

        private static readonly string TEMP_HEADER_FILENAME = "CARRIERID_Header_CURRENTDATE.txt";
        private static readonly string TEMP_DETAIL_FILENAME = "CARRIERID_Detail_CURRENTDATE.txt";

   
        private static readonly string INDICATOR_CLAIM_RECORD = "ClaimRecord";
        private static readonly string INDICATOR_SERVICE_RECORD = "ServiceRecord";


        private static readonly int MAX_ROW_LENGTH_HEADER_ROW = 2116;
        private static readonly int MAX_ROW_LENGTH_DETAIL_ROW = 262;


        private static readonly string FTP_REVENUE_LINE_COUNT = "FTP-REVENUE-LINE-COUNT";
        private static readonly string FTP_CLAIM_NUMBER ="FTP-CLAIM-NUMBER";
        private static readonly string FTP_PAID_AS_GROUP_NUMBER = "FTP-PAID-AS-GROUP-NUMBER";
        private static readonly string FTP_SUB_ID_NUMBER = "FTP-SUB-ID-NUMBER";
        private static readonly string FTP_SUB_FIRST_NAME = "FTP-SUB-FIRST-NAME";
        private static readonly string FTP_SUB_LAST_NAME = "FTP-SUB-LAST-NAME";
        private static readonly string FTP_PATIENT_FIRST_NAME = "FTP-PATIENT-FIRST-NAME";
        private static readonly string FTP_PATIENT_LAST_NAME ="FTP-PATIENT-LAST-NAME";
        private static readonly string FTP_PATIENT_RELATIONSHIP = "FTP-PATIENT-RELATIONSHIP";
        private static readonly string FTP_PAYEE_NAME = "FTP-PAYEE-NAME";
        private static readonly string FTP_PAYEE_PROV_NUMBER = "FTP-PAYEE-PROV-NUMBER";
        private static readonly string FTP_PAYEE_PROV_ST_ADDR_LINE_1 = "FTP-PAYEE-PROV-ST-ADDR-LINE-1";
        private static readonly string FTP_PAYEE_PROV_ST_ADDR_LINE_2 = "FTP-PAYEE-PROV-ST-ADDR-LINE-2";
        private static readonly string FTP_PAYEE_PROVIDER_CITY = "FTP-PAYEE-PROVIDER-CITY";
        private static readonly string FTP_PAYEE_PROVIDER_STATE = "FTP-PAYEE-PROVIDER-STATE";
        private static readonly string FTP_PAYEE_ZIP_CODE = "FTP-PAYEE-ZIP-CODE";
        private static readonly string FTP_DATE_PROCESSED = "FTP-DATE-PROCESSED";
        private static readonly string FTP_DISPOSITION_CODE = "FTP-DISPOSITION-CODE";


        protected new static ILog log = LogManager.GetLogger(typeof(Insert_MMOHClaimState));



        protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {

            #region read input claim file
            DataTable dtClaimLevel = null;
            DataTable dtServiceLine = null;
            ReadClaimFile(sourceFile, this.LifeCycle.CarrierId, out dtClaimLevel, out dtServiceLine);
            int noOfServiceLineRows = 0;
            if (dtClaimLevel != null && dtServiceLine != null)
            {
                noOfServiceLineRows = dtServiceLine.Rows.Count;
            }
            StringBuilder processedMsg = new StringBuilder("No. of Claims in carrier feed: ").Append(noOfServiceLineRows);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
            #endregion read input claim file


            #region consolidate header and detail
            DataTable dtClaimFeed=ConsolidateClaim(dtClaimLevel, dtServiceLine);
            dh.GetTableColumns(dtClaimFeed, mapType);

            DataTable dtClaim = DataModelHandler.MakeClaimsTable();
            long numberOfRowsAdded = dh.FillDataTable(dtClaimFeed, dtClaim, dateFormatInSourceFile);

            #endregion consolidate header and detail

            return dtClaim;
        }

              

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetPayorId(drClaim);

            SetDeductibleOrCopay(drClaim);

            SetReimbursementType(drClaim);

            MassageEIN(drClaim);

        }



        protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            //int updateCountForClaims = dh.UpdateData(SQLSource.GenUpdateReversalAmountsFromNewClaim(tpaId, carrierId));
            //StringBuilder processedMsg = new StringBuilder("No. of Reversal Rows updated for amounts : ").Append(updateCountForClaims);
            //log.Info(processedMsg.ToString());
            //Console.WriteLine(processedMsg.ToString());

            int updateCountForClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlFoZeroAmtClaims(this.LifeCycle.TPAId, this.LifeCycle.CarrierId));
            StringBuilder processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT).Append(" for ").Append(updateCountForClaims).Append(" claims.");
            Console.WriteLine(processedMsg);
            log.Info(processedMsg);
        }



        private void SetPayorId(DataRow drClaim)
        {
            string payorId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID);
            if (!String.IsNullOrEmpty(payorId))
            {
                payorId = payorId.Trim();
                payorId = payorId.Substring(payorId.Length - 4, 4);
                drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = payorId;
            }

        }



        private void SetDeductibleOrCopay(DataRow drClaim)
        {
            double deductibleOrCopayAmt1 = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            double deductibleOrCopayAmt2 = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
            double deductibleOrCopayAmt = deductibleOrCopayAmt1 + deductibleOrCopayAmt2;


            drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = DBNull.Value;
            drClaim[CoreConstants.DBCOLUMN_COPAY] = DBNull.Value;


            string amountType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_1);
            if (!String.IsNullOrEmpty(amountType) && amountType.Equals(TASC_Constants.CLAIM_INDICATOR_MMOH_AMOUNT_TYPE_DEDUCTIBLE))
            {
                drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = deductibleOrCopayAmt;
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_COPAY] = deductibleOrCopayAmt;
            }

        }
        


        private void SetReimbursementType(DataRow drClaim)
        {
            string dispositionCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            if (dispositionCode.Equals(TASC_Constants.CLAIM_INDICATOR_MMOH_REIMBURSEMENT_TYPE_REVERSAL))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (dispositionCode.Equals(TASC_Constants.CLAIM_INDICATOR_MMOH_REIMBURSEMENT_TYPE_ADJUSTMENT))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }



        private void MassageEIN(DataRow drClaim)
        {
            string groupId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EIN);
            if (!String.IsNullOrEmpty(groupId))
            {
                groupId = groupId.Trim();
                groupId = groupId.Substring(0, groupId.Length -3);
                drClaim[CoreConstants.DBCOLUMN_EIN] = groupId;
            }

        }



        private void ReadClaimFile(string claimFileNameWithPath, string carrierId, out DataTable dtHeaderClaim, out DataTable dtDetailClaim)
        {
            dtHeaderClaim = null;
            dtDetailClaim = null;

            string stagingFolder = Path.GetDirectoryName(claimFileNameWithPath);
         
            string tempHeaderFileNameWithPath = GetHeaderFileNameWithPath(stagingFolder, carrierId);
            string tempDetailFileNameWithPath = GetDetailFileNameWithPath(stagingFolder, carrierId);

            DeleteFile(tempHeaderFileNameWithPath);
            DeleteFile(tempDetailFileNameWithPath);

            using (System.IO.StreamWriter headerStreamWriter = new System.IO.StreamWriter(tempHeaderFileNameWithPath), detailStreamWriter = new System.IO.StreamWriter(tempDetailFileNameWithPath))
            {
                using (StreamReader reader = new StreamReader(claimFileNameWithPath))
                {
                    int actualLineNumber = 0;
                    string fileRecord = "";

                    while (reader.Peek() != -1)
                    {
                        fileRecord = reader.ReadLine();
                        actualLineNumber += 1;

                        string rowType = GetRowType(fileRecord);

                        if (rowType.Equals(DELIMITER))
                        {
                            fileRecord = fileRecord.Substring(0, MAX_ROW_LENGTH_DETAIL_ROW);
                            detailStreamWriter.WriteLine(fileRecord); 
                        }
                        else
                        {
                            fileRecord = fileRecord.Substring(0, MAX_ROW_LENGTH_HEADER_ROW);
                            headerStreamWriter.WriteLine(fileRecord);
                        }
                    }
                }

                headerStreamWriter.Flush();
                detailStreamWriter.Flush();
                
            }


            if (File.Exists(tempHeaderFileNameWithPath) && File.Exists(tempDetailFileNameWithPath))
            {
                dtHeaderClaim = Helper.ConvertClaimToDataTable(tempHeaderFileNameWithPath, CoreConstants.FILE_EXTN_TXT, this.LifeCycle.ConfigFile.Replace(INDICATOR_SERVICE_RECORD, INDICATOR_CLAIM_RECORD), this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                dtDetailClaim = Helper.ConvertClaimToDataTable(tempDetailFileNameWithPath, CoreConstants.FILE_EXTN_TXT, this.LifeCycle.ConfigFile, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
            }

            DeleteFile(tempHeaderFileNameWithPath);
            DeleteFile(tempDetailFileNameWithPath);
     
            
        }



        private static string GetHeaderFileNameWithPath(string folder, string carrierId)
        {
            string today = String.Format(String.Format("{0:yyyyMMdd}", DateTime.Today));
            string claimLevelFileName = TEMP_HEADER_FILENAME.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATE, today);
            claimLevelFileName = claimLevelFileName.Replace(CoreConstants.PLACEHOLDER_CARRIERID, carrierId);
            string claimLevelFileNameWithPath = Path.Combine(folder, claimLevelFileName.ToString());
            return claimLevelFileNameWithPath;
        }



        private static string GetDetailFileNameWithPath(string folder, string carrierId)
        {
            string today = String.Format(String.Format("{0:yyyyMMdd}", DateTime.Today));
            string claimLevelFileName = TEMP_DETAIL_FILENAME.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATE, today);
            claimLevelFileName = claimLevelFileName.Replace(CoreConstants.PLACEHOLDER_CARRIERID, carrierId);
            string claimLevelFileNameWithPath = Path.Combine(folder, claimLevelFileName.ToString());
            return claimLevelFileNameWithPath;
        }



        private void DeleteFile(string fileNameWithPath)
        {
            if (File.Exists(fileNameWithPath))
            {
                File.Delete(fileNameWithPath);
            }

           
        }
         


        private static string GetRowType(string fileRecord)
        {
            string rowType = fileRecord.Substring(2, 1);
            return rowType;

        }

        
  
        private static void AddAdditionalColumnsToServiceLevel(DataTable dtClaim)
        {
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_EIN, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PAYOR_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME, DataModelHandler.DataColumnType.STRINGTYPE);

            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_LAST_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_DEPENDENCY_CODE, DataModelHandler.DataColumnType.STRINGTYPE);
                                
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_CITY, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_STATE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PROVIDER_ZIP, DataModelHandler.DataColumnType.STRINGTYPE);

            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_DATE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE, DataModelHandler.DataColumnType.STRINGTYPE);
        }

        

        private static DataTable ConsolidateClaim(DataTable dtClaimLevel, DataTable dtServiceLine)
        {
            AddAdditionalColumnsToServiceLevel(dtServiceLine);

            int serviceRecordRowIndex = 0;
            foreach (DataRow drClaimLevel in dtClaimLevel.Rows)
            {
                int serviceLineCount = Helper.GetIntValue(drClaimLevel, FTP_REVENUE_LINE_COUNT);
                

                for (int i = 0; i < serviceLineCount; i++)
                {
                    DataRow drServiceLine = dtServiceLine.Rows[serviceRecordRowIndex];
                    drServiceLine[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = drClaimLevel[FTP_CLAIM_NUMBER];

                    drServiceLine[CoreConstants.DBCOLUMN_EIN] = drClaimLevel[FTP_PAID_AS_GROUP_NUMBER];
                    drServiceLine[CoreConstants.DBCOLUMN_PAYOR_ID] = drClaimLevel[FTP_SUB_ID_NUMBER];
                    drServiceLine[CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME] = drClaimLevel[FTP_SUB_FIRST_NAME];
                    drServiceLine[CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME] = drClaimLevel[FTP_SUB_LAST_NAME];

                    drServiceLine[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = drClaimLevel[FTP_PATIENT_FIRST_NAME];
                    drServiceLine[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = drClaimLevel[FTP_PATIENT_LAST_NAME];
                    drServiceLine[CoreConstants.DBCOLUMN_DEPENDENCY_CODE] = drClaimLevel[FTP_PATIENT_RELATIONSHIP];

                    drServiceLine[CoreConstants.DBCOLUMN_PROVIDER_NAME] = drClaimLevel[FTP_PAYEE_NAME];
                    drServiceLine[CoreConstants.DBCOLUMN_PROVIDER_ID] = drClaimLevel[FTP_PAYEE_PROV_NUMBER];
                    drServiceLine[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = drClaimLevel[FTP_PAYEE_PROV_ST_ADDR_LINE_1];
                    drServiceLine[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] =drClaimLevel[FTP_PAYEE_PROV_ST_ADDR_LINE_2];
                    drServiceLine[CoreConstants.DBCOLUMN_PROVIDER_CITY] = drClaimLevel[FTP_PAYEE_PROVIDER_CITY];
                    drServiceLine[CoreConstants.DBCOLUMN_PROVIDER_STATE] = drClaimLevel[FTP_PAYEE_PROVIDER_STATE];
                    drServiceLine[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = drClaimLevel[FTP_PAYEE_ZIP_CODE];

                    drServiceLine[CoreConstants.DBCOLUMN_REIMBURSEMENT_DATE] = drClaimLevel[FTP_DATE_PROCESSED];
                    drServiceLine[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = drClaimLevel[FTP_DISPOSITION_CODE];

                    serviceRecordRowIndex++;

                }
            }

            return dtServiceLine;
        }

    }
}