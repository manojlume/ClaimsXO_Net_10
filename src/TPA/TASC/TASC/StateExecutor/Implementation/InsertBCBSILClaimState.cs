using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertBCBSILClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(InsertBCBSILClaimState));

        private static readonly string CLAIM_INDICATOR_FOR_CLAIMLEVEL_ROW = "1";
        private static readonly string CLAIM_LEVEL_LAYOUT_FILENAME = "BCBSIL_ClaimRecord_schema.xml";
        private static readonly string SERVICE_LEVEL_LAYOUT_FILENAME = "BCBSIL_ServiceRecord_schema.xml";

        private static readonly string TEMP_CLAIM_LEVEL_FILENAME = "ClaimLevel_CURRENTDATE.txt";
        private static readonly string TEMP_SERVICE_LEVEL_FILENAME = "ServiceLevel_CURRENTDATE.txt";

        private String[] ircColumnsInServiceLine = new String[] { "SL-IRC-CODE-1","SL-IRC-CODE-2","SL-IRC-CODE-3","SL-IRC-CODE-4","SL-IRC-CODE-5","SL-IRC-CODE-6","SL-IRC-CODE-7","SL-IRC-CODE-8" };
        private String[] deniedIRCCodes = new String[] { "503", "G05", "9998" };

        private static readonly string CLAIM_LEVEL_DCN_NUMBER="CL-DCN-NUMBER";
        private static readonly string CLAIM_LEVEL_TRAN_CODE="CL-TRAN-CODE";
        private static readonly string CLAIM_LEVEL_PATIENT_FIRST="CL-PATIENT-FIRST";
        private static readonly string CLAIM_LEVEL_PATIENT_LAST="CL-PATIENT-LAST";
        private static readonly string CLAIM_LEVEL_GROUP_NUMBER = "CL-GROUP-NUMBER";
        private static readonly string CLAIM_LEVEL_PROVIDER_NAME = "CL-PROVIDER-NAME";
        private static readonly string CLAIM_LEVEL_SYSTEM_CODE = "CL-SYSTEM-CODE";

        private static readonly string SERVICE_LEVEL_DCN_NUMBER = "SL-DCN-NUMBER";
        private static readonly string SERVICE_LEVEL_FSA_TS= "SL-FSA-TS";
        private static readonly string SERVICE_LEVEL_IRC_CODE_1 = "SL-IRC-CODE-1";
        private static readonly string SERVICE_LEVEL_DEDUCTIBLE = "SL-DEDU-DEDUCT";
        private static readonly string SERVICE_LEVEL_DEDUCTIBLE_SIGN = "SL-DEDU-DEDUCT-SIGN";

        private static readonly string SERVICE_LEVEL_COINSURANCE = "SL-CPAY-COINS";
        private static readonly string SERVICE_LEVEL_COINSURANCE_SIGN = "SL-CPAY-COINS-SIGN";

        private static readonly string SERVICE_LEVEL_ELIGIBLE = "SL-ELIGIBLE-AMT";
        private static readonly string SERVICE_LEVEL_ELIGIBLE_SIGN = "SL-ELIGIBLE-SIGN";

        private static readonly string PREFIX_SERVICE_LEVEL_IRC_COLUMN = "SL-IRC-CODE-";
          


        protected override int Run()
        {
            int insertStatus = 0;
            long totalInsertCount = 0;

            string mapType = this.LifeCycle.MapType;
            string tpaId = this.LifeCycle.TPAId;
            string carrierId = this.LifeCycle.CarrierId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId).Append(", MapType= ").Append(mapType);
            log.Info(msg.ToString());


            IDataHandler dh = DataHandler.Instance;
            IDictionary<string, string> stateParams = new Dictionary<string, string>();

            stateParams.Add("FileTypeId", this.fileTypeId);
            stateParams.Add("FileInstanceId", this.fileInstanceId);

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new ApplicationException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(mapType))
                {
                    throw new ApplicationException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                string carrierIds = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(this.LifeCycle.State, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CARRIERS);
                if (String.IsNullOrEmpty(carrierIds))
                {
                    throw new ApplicationException(TASC_Constants.MSG_CARRIERS_NOT_SPECIFIED_IN_CONFIG);
                }   

                // source xml folder
                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);


                Security cxcSecurity = new Security();

                bool hasProcessedFile = false;
                StringBuilder processedMsg = null;
                string layoutFile = this.LifeCycle.ConfigFile;

                foreach (string sourceFile in Directory.EnumerateFiles(sourceFolder, CoreConstants.FILE_EXTN_TXT))
                {
                    hasProcessedFile = true;
                    string sourceFileName = System.IO.Path.GetFileName(sourceFile);

                    processedMsg =new StringBuilder("Input file: ").Append(sourceFileName);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());

                    FileInfo fileInfo = new FileInfo(sourceFile);
                    long fileLength = fileInfo.Length;

                    Dictionary<int, IDictionary<string, object>> tableData = new Dictionary<int, IDictionary<string, object>>();
                    IDictionary<string, object> tableRowData = new Dictionary<string, object>();

                    tableRowData[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                    tableRowData[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
                    tableRowData[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;
                    tableRowData[CoreConstants.DBCOLUMN_TYPE] = CoreConstants.FEED_TYPE_CLAIM;
                    tableRowData[CoreConstants.DBCOLUMN_NAME] = sourceFileName;
                    tableData[0] = tableRowData;
                   

                    if (fileLength == 0)
                    {
                        dh.InsertData("Feed", tableData);
                        processedMsg = new StringBuilder("File ").Append(sourceFile).Append(" is empty. Ignoring this file.");
                        log.Warn(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        continue;
                    }


                    if (ClaimHelper.IsADuplicateClaimFile(dh, sourceFileName))
                    {
                        throw new ApplicationException(new StringBuilder(CoreConstants.MSG_DUPLICATE_CLAIM_FILE).Append(": ").Append(sourceFileName).ToString());
                    }

                    
                    #region read input claim file
                    DataTable dtClaimLevel = null;
                    DataTable dtServiceLine = null;
                    ReadClaimFile(sourceFile, out dtClaimLevel, out dtServiceLine);
                    int noOfServiceLineRows = 0;
                    if (dtClaimLevel != null && dtServiceLine != null)
                    {
                        noOfServiceLineRows = dtServiceLine.Rows.Count;
                    }
                    processedMsg = new StringBuilder("No. of Claims in carrier feed: ").Append(noOfServiceLineRows);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());

                    #endregion read input claim file


                    if (noOfServiceLineRows>0)
                    {
                        AddAdditionalColumnsForInsert(dtServiceLine);

                        MassageClaims(dtClaimLevel, dtServiceLine, sourceFileName);

                        #region prepare for bulk insert
                        dh.GetTableColumns(dtServiceLine, mapType);
                        DataTable dtClaim = null;
                        dtClaim = DataModelHandler.MakeClaimsTable();
                        dh.FillDataTable(dtServiceLine, dtClaim, CoreConstants.DATE_FORMAT_YEAR_FIRST);
                        #endregion prepare for bulk insert


                        #region insert claims
                        Helper.SecureData(dtClaim);

                        long insertCount = dh.InsertBulkData(dtClaim);
                        totalInsertCount = totalInsertCount + insertCount;
                        processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        #endregion insert claims


                        #region update EIN based on Group
                        //Note: Here it is assumed that the GroupId is unique for a given TPA
                        UpdateEINBasedOnGroup(dh, tpaId, carrierId);
                        #endregion update EIN based on Group


                        #region update CarrierId based on EIN
                        UpdateCarrierIdBasedOnEIN(dh, tpaId, carrierId);
                        #endregion  update CarrierId based on EIN

                        List<string> carrierIdList = new List<string>(carrierIds.Split(','));
                        foreach (string tempCarrierId in carrierIdList)
                        {
                            //CheckForDuplicateClaims(dh, sourceFileName, insertCount, tpaId, tempCarrierId);
                            FlagDuplicateClaims(dh, sourceFileName, tpaId, tempCarrierId);
                                              
                            #region update ProcessedDate for flagged claims
                            int noOfRowsFlagged = dh.UpdateData(SQLSource.GenUpdateSqlForProcessedDateForFilteredClaims(tpaId, tempCarrierId));
                            processedMsg = new StringBuilder("No. of Rows flagged for Carrier ").Append(tempCarrierId).Append(" = ").Append(noOfRowsFlagged);
                            log.Info(processedMsg.ToString());
                            Console.WriteLine(processedMsg.ToString());
                            #endregion update ProcessedDate for flagged claims


                            int updateCountFoBSBSILClaims = dh.UpdateData(SQLSource.GetUpdateTPAParticipantIdSqlForClaims(tpaId, tempCarrierId));
                            processedMsg = new StringBuilder("No. of Rows updated with TPAParticipantId for CarrierId ").Append(tempCarrierId).Append(" = ").Append(updateCountFoBSBSILClaims);
                            log.Info(processedMsg.ToString());
                            Console.WriteLine(processedMsg.ToString());
                        }

                        dh.InsertData("Feed", tableData);

                    }

                }

                if (!hasProcessedFile)
                {
                    throw new FileNotFoundException(CoreConstants.MSG_NO_CLAIMS_TO_PROCESS);
                }
                else
                {
                    processedMsg=new StringBuilder("Total no. of rows inserted: ").Append(totalInsertCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    
                }

            }
            catch (Exception ex)
            {
                StringBuilder errorMsg = new StringBuilder("Error in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                log.Error(errorMsg.ToString());
                Console.WriteLine(errorMsg.ToString());
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg.ToString(), this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                insertStatus = -1;
            }

            return insertStatus;
        }


        private static void AddAdditionalColumnsForInsert(DataTable dt)
        {
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_PROCESSED, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_OWNER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_PATIENT_LAST_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_PROVIDER_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_SERVICE_TYPE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_GROUP_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_COPAY, DataModelHandler.DataColumnType.DOUBLETYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_DEDUCTIBLE, DataModelHandler.DataColumnType.DOUBLETYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_COINS, DataModelHandler.DataColumnType.DOUBLETYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_NOT_COVERED, DataModelHandler.DataColumnType.DOUBLETYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_OTHERPR, DataModelHandler.DataColumnType.DOUBLETYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_CROSSOVER_DATE, DataModelHandler.DataColumnType.DATETIMETYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_TPA_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_CARRIER_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_FILE_TYPE_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_FILE_INSTANCE_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dt, CoreConstants.DBCOLUMN_USER_DEFINED_1, DataModelHandler.DataColumnType.STRINGTYPE);
        }


        private static string GetTempClaimLevelFileNameWithPath(string folder)
        {
            string today = String.Format(String.Format("{0:yyyyMMdd}", DateTime.Today));
            string claimLevelFileName = TEMP_CLAIM_LEVEL_FILENAME.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATE, today);
            string claimLevelFileNameWithPath = Path.Combine(folder, claimLevelFileName.ToString());
            return claimLevelFileNameWithPath;
        }


        private static string GetTempServiceLevelFileNameWithPath(string folder)
        {
            string today = String.Format(String.Format("{0:yyyyMMdd}", DateTime.Today));
            string serviceLevelFileName = TEMP_SERVICE_LEVEL_FILENAME.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATE, today);
            string serviceLineLevelFileNameWithPath = Path.Combine(folder, serviceLevelFileName);
            return serviceLineLevelFileNameWithPath;
        }


        private void RemoveTempFiles(string claimLevelFileNameWithPath, string serviceLineLevelFileNameWithPath)
        {
            if (File.Exists(claimLevelFileNameWithPath))
            {
                File.Delete(claimLevelFileNameWithPath);
            }

            if (File.Exists(serviceLineLevelFileNameWithPath))
            {
                File.Delete(serviceLineLevelFileNameWithPath);
            }
        }


        private void ReadClaimFile(string claimFileNameWithPath, out DataTable dtClaimLevel, out DataTable dtServiceLine)
         {
             dtClaimLevel = null;
             dtServiceLine = null;

             string stagingFolder = Path.GetDirectoryName(claimFileNameWithPath);
             string claimLevelFileNameWithPath = GetTempClaimLevelFileNameWithPath(stagingFolder);
             string serviceLineLevelFileNameWithPath = GetTempServiceLevelFileNameWithPath(stagingFolder);

             RemoveTempFiles(claimLevelFileNameWithPath, serviceLineLevelFileNameWithPath);

             using (System.IO.StreamWriter claimLevelStreamWriter = new System.IO.StreamWriter(claimLevelFileNameWithPath),
                    serviceLineLevelStreamWriter = new System.IO.StreamWriter(serviceLineLevelFileNameWithPath))
             {
                 using (StreamReader reader = new StreamReader(claimFileNameWithPath))
                 {
                     int actualLineNumber = 0;
                     string fileRecord = "";

                     bool skiprow = true; // to skip header row
                     bool hasTrailerRow = true; // to skip trailer row

                     while (reader.Peek() != -1)
                     {
                         fileRecord = reader.ReadLine();
                         actualLineNumber += 1;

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

                         if (rowType.Equals(CLAIM_INDICATOR_FOR_CLAIMLEVEL_ROW))
                         {
                             claimLevelStreamWriter.WriteLine(fileRecord);
                         }
                         else
                         {
                             serviceLineLevelStreamWriter.WriteLine(fileRecord);
                         }


                     }
                 }

                 claimLevelStreamWriter.Flush();
                 serviceLineLevelStreamWriter.Flush();
             }


             if (File.Exists(serviceLineLevelFileNameWithPath))
             {
                 dtClaimLevel = Helper.ConvertClaimToDataTable(claimLevelFileNameWithPath, CoreConstants.FILE_EXTN_TXT, CLAIM_LEVEL_LAYOUT_FILENAME, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                 dtServiceLine = Helper.ConvertClaimToDataTable(serviceLineLevelFileNameWithPath, CoreConstants.FILE_EXTN_TXT, SERVICE_LEVEL_LAYOUT_FILENAME, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
             }

             RemoveTempFiles(claimLevelFileNameWithPath, serviceLineLevelFileNameWithPath);

         }

        
        private static string GetRowType(string fileRecord)
        {
             string rowType = fileRecord.Substring(25, 1);
             return rowType;
             
        }
        
       
        private bool IsDeniedClaim(DataRow drServiceLine)
        {
            bool isDenied = false;

            isDenied= ircColumnsInServiceLine.Any(c =>
            {
                string irc = Convert.ToString(drServiceLine[c]);
                if (!String.IsNullOrEmpty(irc) && deniedIRCCodes.Contains(irc))
                {
                    drServiceLine[SERVICE_LEVEL_IRC_CODE_1] = irc; 
                    return true;
                }
                return false;
            });
            
            return isDenied;
        }


        private string GetServiceType(DataRow drClaimLevel)
        {
            string systemCode = Convert.ToString(drClaimLevel[CLAIM_LEVEL_SYSTEM_CODE]);
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            switch (systemCode)
            {
                case "3":
                    serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
                    break;
                case "2":
                case "4":
                    serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
                    break;
            }
            return serviceType;

        }


        private void SetReimbursementType(DataRow drServiceLine, string tranCode)
        {
            string reimburesmentType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

            if (tranCode.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSIL_REIMBURSEMENTTYPE_REVERSAL))
            {
                reimburesmentType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (tranCode.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSIL_REIMBURSEMENTTYPE_ADJUSTMENT))
            {
                reimburesmentType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
            drServiceLine[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimburesmentType;
        }


        private void SetDisallowedReasonCodes(DataRow drServiceLine)
        {
           
            StringBuilder disallowedReasonCodes = new StringBuilder();

            for (int i = 1; i <= 8; i++)
            {
                string irc = Convert.ToString(drServiceLine[PREFIX_SERVICE_LEVEL_IRC_COLUMN + i]);
                if (!String.IsNullOrEmpty(irc))
                {
                    disallowedReasonCodes.Append(irc);
                }
            }
            if (disallowedReasonCodes.Length>0)
            {
                string disallowedReasonCodeValues=disallowedReasonCodes.ToString();
                if (disallowedReasonCodeValues.Length > 30)
                {
                    disallowedReasonCodeValues = disallowedReasonCodeValues.Substring(0, 30);
                }
                drServiceLine[CoreConstants.DBCOLUMN_USER_DEFINED_1] = disallowedReasonCodeValues;
            }
        }


        private void AddConsolidatedClaim(DataTable dtConsolidatedServiceLine, DataRow drServiceRecordForConsoldation, double consolidatedDeductibleAmount, double consolidatedCopayAmount, double consolidatedCoinsAmount)
        {
            int rowCount = dtConsolidatedServiceLine.Rows.Count;
            dtConsolidatedServiceLine.ImportRow(drServiceRecordForConsoldation);
            dtConsolidatedServiceLine.Rows[rowCount][CoreConstants.DBCOLUMN_DEDUCTIBLE] = consolidatedDeductibleAmount;
            dtConsolidatedServiceLine.Rows[rowCount][CoreConstants.DBCOLUMN_COPAY] = consolidatedCopayAmount;
            dtConsolidatedServiceLine.Rows[rowCount][CoreConstants.DBCOLUMN_COINS] = consolidatedCoinsAmount;
            dtConsolidatedServiceLine.Rows[rowCount][CoreConstants.DBCOLUMN_PROCESSED] = DBNull.Value;
            dtConsolidatedServiceLine.Rows[rowCount][CoreConstants.DBCOLUMN_OWNER] = ClaimConstants.CLAIM_OWNER_CXC;
        }


        private void MassageClaims(DataTable dtClaimLevel, DataTable dtServiceLine, string sourceFileName)
        {
            int noOfServiceLineRows = 0;
            if (dtServiceLine != null)
            {
                noOfServiceLineRows = dtServiceLine.Rows.Count;
            }

            if (noOfServiceLineRows > 0)
            {

                #region init variables
                int noOfHSAClaims = 0;
                int noOfClaimsWithOtherPRAmount = 0;
                int noOfDeniedClaims = 0;
                int noOfClaimsWithNoAmount = 0;
                int noOfRowsInsertedForConsolidation = 0;
                int noOfRowsToBeConsolidated = 0;

                int curServiceLineRow = 0;

                int noOfServiceRecordsForClaim = 0;
                string curClaimNumber = null;
                string prevClaimNumber = null;

                DataRow drServiceRecordForConsoldation = null;
                double consolidatedCopayAmount = 0;
                double consolidatedDeductibleAmount = 0;
                double consolidatedCoinsAmount = 0;

                bool hasAmount = false;
                double copayAmount = 0;
                double deductibleAmount = 0;
                double coinsAmount = 0;
                double amount = 0;
                string sign = null;
                string customServiceType = null;

                #endregion init variables


                
                DataTable dtConsolidatedServiceLine = dtServiceLine.Clone();

                DataRow drServiceLine = dtServiceLine.Rows[0];
               
                foreach (DataRow drClaimLevel in dtClaimLevel.Rows)
                {

                    curClaimNumber = Convert.ToString(drClaimLevel[CLAIM_LEVEL_DCN_NUMBER]);

                    
                    if (prevClaimNumber != null && curClaimNumber.Equals(prevClaimNumber)) //second one of the 2-claimlevel records
                    {
                        continue;
                    }

                    if (prevClaimNumber != null && !curClaimNumber.Equals(prevClaimNumber))
                    {
                       
                        if (noOfServiceRecordsForClaim > 1) // has multiple non-zero non-flagged records
                        {
                            #region add Consolidation Row
                            noOfRowsToBeConsolidated = noOfRowsToBeConsolidated + noOfServiceRecordsForClaim;

                            if (consolidatedDeductibleAmount != 0 || consolidatedCopayAmount != 0 || consolidatedCoinsAmount != 0)
                            {
                                AddConsolidatedClaim(dtConsolidatedServiceLine, drServiceRecordForConsoldation, consolidatedDeductibleAmount, consolidatedCopayAmount, consolidatedCoinsAmount);
                                noOfRowsInsertedForConsolidation++;
                            }
                            #endregion add Consolidation Row
                        }
                        else if (noOfServiceRecordsForClaim == 1)
                        {
                            drServiceRecordForConsoldation[CoreConstants.DBCOLUMN_PROCESSED] = DBNull.Value;
                        }
                    }


                    #region re-init claim level vars
                    noOfServiceRecordsForClaim = 0;
                    drServiceRecordForConsoldation = null;
                    consolidatedCopayAmount = 0;
                    consolidatedDeductibleAmount = 0;
                    consolidatedCoinsAmount = 0;

                    string serviceType = GetServiceType(drClaimLevel);
                    string tranCode = Convert.ToString(drClaimLevel[CLAIM_LEVEL_TRAN_CODE]);
                    #endregion re-init claim level vars

                    while (drServiceLine != null && Convert.ToString(drServiceLine[SERVICE_LEVEL_DCN_NUMBER]).Equals(curClaimNumber))
                    {

                        #region re-init service level vars
                        hasAmount = false;
                        copayAmount = 0;
                        deductibleAmount = 0;
                        coinsAmount = 0;
                        amount = 0;
                        customServiceType = Convert.ToString(drServiceLine[SERVICE_LEVEL_FSA_TS]);
                        #endregion re-init service level vars

                        drServiceLine[CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE] = ClaimConstants.CLAIM_DENIED_NO;


                        if (customServiceType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_HSA)) //HSA
                        {
                            #region HSA Claims
                            drServiceLine.Delete();
                            noOfServiceLineRows--;
                            curServiceLineRow--;
                            noOfHSAClaims++;
                            #endregion HSA Claims
                        }
                        else
                        {

                            #region set data from claim record
                            drServiceLine[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
                            drServiceLine[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = drClaimLevel[CLAIM_LEVEL_PATIENT_FIRST];
                            drServiceLine[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = drClaimLevel[CLAIM_LEVEL_PATIENT_LAST];
                            drServiceLine[CoreConstants.DBCOLUMN_GROUP_ID] = drClaimLevel[CLAIM_LEVEL_GROUP_NUMBER];
                            drServiceLine[CoreConstants.DBCOLUMN_PROVIDER_NAME] = drClaimLevel[CLAIM_LEVEL_PROVIDER_NAME];

                            SetDisallowedReasonCodes(drServiceLine);

                            #endregion set data from claim record


                            #region set data from system
                            drServiceLine[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = ClaimConstants.CLAIM_DEFAULT_SERVICE_NUMBER;
                            drServiceLine[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;
                            drServiceLine[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME] = sourceFileName;
                            drServiceLine[CoreConstants.DBCOLUMN_FILE_TYPE_ID] = this.fileTypeId;
                            drServiceLine[CoreConstants.DBCOLUMN_FILE_INSTANCE_ID] = this.fileInstanceId;
                            drServiceLine[CoreConstants.DBCOLUMN_TPA_ID] = this.LifeCycle.TPAId;
                            drServiceLine[CoreConstants.DBCOLUMN_CARRIER_ID] = this.LifeCycle.CarrierId;
                            #endregion set data from system


                            #region set reimbursement type
                            SetReimbursementType(drServiceLine, tranCode);
                            #endregion set reimbursement type


                            #region set amounts
                            if (customServiceType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_OTHER)) //OTHERPR
                            {
                                #region otherpr and denied claims
                                amount = Helper.GetDoubleValue(drServiceLine, SERVICE_LEVEL_ELIGIBLE);
                                sign = Helper.GetStringValue(drServiceLine, SERVICE_LEVEL_ELIGIBLE_SIGN, true);

                                if (amount != 0)
                                {
                                    amount = amount / 100;
                                    if (sign != null && sign.Equals(ClaimConstants.CLAIM_INDICATOR_AMOUNT_NEGATIVE))
                                    {
                                        amount = amount * -1;
                                    }
                                }
                                if (IsDeniedClaim(drServiceLine))
                                {
                                    drServiceLine[CoreConstants.DBCOLUMN_NOT_COVERED] = amount;
                                    //drServiceLine[CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE] = ClaimConstants.CLAIM_DENIED;

                                    // flagging as DENIRC instead of marking it as DENIED so that it does not get included in 
                                    // CXC generated Automated Claim file
                                    drServiceLine[CoreConstants.DBCOLUMN_PROCESSED] = TASC_Constants.CLAIM_PROCESSED_DENIED_IRC;
                                    noOfDeniedClaims++;
                                }
                                else
                                {
                                    drServiceLine[CoreConstants.DBCOLUMN_OTHERPR] = amount;
                                    drServiceLine[CoreConstants.DBCOLUMN_PROCESSED] = ClaimConstants.CLAIM_PROCESSED_OTHERPR;
                                    noOfClaimsWithOtherPRAmount++;
                                }

                                #endregion otherpr and denied claims
                            }
                            else
                            {
                                #region deductible & copay
                                amount = Helper.GetDoubleValue(drServiceLine, SERVICE_LEVEL_DEDUCTIBLE);
                                sign = Helper.GetStringValue(drServiceLine, SERVICE_LEVEL_DEDUCTIBLE_SIGN, true);
                                if (amount != 0)
                                {
                                    amount = amount / 100;
                                    if (sign != null && sign.Equals(ClaimConstants.CLAIM_INDICATOR_AMOUNT_NEGATIVE))
                                    {
                                        amount = amount * -1;
                                    }

                                    if (customServiceType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_DEDUCTIBLE)) // DEDUCTIBLE
                                    {
                                        deductibleAmount = amount;

                                    }
                                    else if (customServiceType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_COPAY) || customServiceType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSIL_SERVICE_TYPE_COPAY_DENTAL)) //COPAY
                                    {
                                        copayAmount = amount;

                                    }
                                    hasAmount = true;
                                }
                                #endregion deductible & copay


                                #region coins
                                amount = Helper.GetDoubleValue(drServiceLine, SERVICE_LEVEL_COINSURANCE);
                                sign = Helper.GetStringValue(drServiceLine, SERVICE_LEVEL_COINSURANCE_SIGN, true);
                                if (amount != 0)
                                {
                                    amount = amount / 100;
                                    if (sign != null && sign.Equals(ClaimConstants.CLAIM_INDICATOR_AMOUNT_NEGATIVE))
                                    {
                                        amount = amount * -1;
                                    }
                                    coinsAmount = amount;

                                    hasAmount = true;
                                }
                                #endregion coins



                                if (!hasAmount)
                                {
                                    #region claims with no amount
                                    //drServiceLine.Delete();
                                    //noOfServiceLineRows--;
                                    drServiceLine[CoreConstants.DBCOLUMN_PROCESSED] = TASC_Constants.CLAIM_PROCESSED_ZERO_AMOUNT;
                                    noOfClaimsWithNoAmount++;
                                    #endregion claims with no amount
                                }
                                else
                                {
                                    #region set amount
                                    drServiceLine[CoreConstants.DBCOLUMN_DEDUCTIBLE] = deductibleAmount;
                                    drServiceLine[CoreConstants.DBCOLUMN_COPAY] = copayAmount;
                                    drServiceLine[CoreConstants.DBCOLUMN_COINS] = coinsAmount;

                                    consolidatedCopayAmount += copayAmount;
                                    consolidatedDeductibleAmount += deductibleAmount;
                                    consolidatedCoinsAmount += coinsAmount;

                                    noOfServiceRecordsForClaim++;
                                    drServiceLine[CoreConstants.DBCOLUMN_PROCESSED] = ClaimConstants.CLAIM_PROCESSED_MERGED;
                                    drServiceRecordForConsoldation = drServiceLine;
                                    #endregion set amount
                                }

                            }
                            #endregion set amounts
                        }

                        curServiceLineRow++;
                        if (curServiceLineRow <= noOfServiceLineRows - 1)
                        {
                            drServiceLine = dtServiceLine.Rows[curServiceLineRow];
                        }
                        else
                        {
                            drServiceLine = null;
                        }

                    }
                    prevClaimNumber = curClaimNumber;

                }


                if (noOfServiceRecordsForClaim > 1)
                {
                    #region add Consolidation Row
                    noOfRowsToBeConsolidated = noOfRowsToBeConsolidated + noOfServiceRecordsForClaim;

                    if (consolidatedDeductibleAmount != 0 || consolidatedCopayAmount != 0 || consolidatedCoinsAmount != 0)
                    {
                        AddConsolidatedClaim(dtConsolidatedServiceLine, drServiceRecordForConsoldation, consolidatedDeductibleAmount, consolidatedCopayAmount, consolidatedCoinsAmount);
                        noOfRowsInsertedForConsolidation++;
                    }
                    #endregion add Consolidation Row
                }
                else if (noOfServiceRecordsForClaim == 1)
                {
                    drServiceRecordForConsoldation[CoreConstants.DBCOLUMN_PROCESSED] = DBNull.Value;
                }
                
            

                #region merge consolidated claims
                if (noOfRowsInsertedForConsolidation > 0)
                {
                    dtServiceLine.Merge(dtConsolidatedServiceLine);
                }
                dtServiceLine.AcceptChanges();
                #endregion merge consolidated claims


                #region write to log
                StringBuilder processedMsg = new StringBuilder("No. of HSA Claims Deleted: ").Append(noOfHSAClaims);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());

                processedMsg = new StringBuilder("No. of Denied (IRC) Claims: ").Append(noOfDeniedClaims);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());


                processedMsg =  new StringBuilder("No. of Claims with OtherPR Amount: ").Append(noOfClaimsWithOtherPRAmount);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());


                processedMsg = new StringBuilder("No. of Claims With No Amount: ").Append(noOfClaimsWithNoAmount);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());


                processedMsg = new StringBuilder("No. of Claims To Be Consolidated: ").Append(noOfRowsToBeConsolidated);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());


                processedMsg = new StringBuilder("No. of Consolidation Claims Added: ").Append(noOfRowsInsertedForConsolidation);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
                #endregion write to log
            }
        }


        //private void CheckForDuplicateClaims(IDataHandler dh, string claimFileName, long noOfRowsInserted, string tpaId, string carrierId)
        //{
        //    DataTable dtDuplicateClaim = dh.GetDataTable(TASC_SQLSource.GenDuplicateBCBSILClaimCountSql(tpaId, carrierId));
        //    if (dtDuplicateClaim != null && dtDuplicateClaim.Rows.Count > 0)
        //    {

        //        StringBuilder processedMsg = new StringBuilder("Found claims in ").Append(claimFileName).Append(" that are duplicates of existing ").Append(carrierId).Append(" claims for TPA ").Append(tpaId);
        //        log.Warn(processedMsg.ToString());

        //        int countOfDeletedRows = dh.UpdateData(SQLSource.GenDeleteDuplicateClaimsSql(tpaId, noOfRowsInserted, carrierId));
        //        processedMsg = new StringBuilder("Removed ").Append(countOfDeletedRows).Append(" duplicate row(s) from Claim Table");
        //        Console.WriteLine(processedMsg.ToString());
        //        log.Info(processedMsg.ToString());

        //        ClaimHelper.SendEmailAlert(claimFileName, tpaId, carrierId);
        //        processedMsg = new StringBuilder("Sent email alert");
        //        log.Info(processedMsg.ToString());

        //    }
        //}




        public static void FlagDuplicateClaims(IDataHandler dh, string claimFileName, string tpaId, string carrierId)
        {
            StringBuilder processedMsg = null;
            int updatedRecordCount = dh.UpdateData(TASC_SQLSource.GetUpdateProcessedSqlForDuplicateBCBSILClaimsOfPastClaims(tpaId, carrierId));
            if (updatedRecordCount > 0)
            {
                processedMsg = new StringBuilder("Found duplicates claims in ").Append(claimFileName).Append(" for past claims.\n");
                processedMsg = processedMsg.Append("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_DUPLICATE_CLAIM).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());
            }



            updatedRecordCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForDuplicateClaimsInSameFile(tpaId, carrierId));
            if (updatedRecordCount > 0)
            {
                processedMsg = new StringBuilder("Found duplicates claims within the claim file ").Append(claimFileName).Append(".\n");
                processedMsg = processedMsg.Append("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_DUPLICATE_CLAIM).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());

            }

        }


        private void UpdateEINBasedOnGroup(IDataHandler dh, string tpaId, string carrierId)
        {
            int updateCountForClaims = dh.UpdateData(SQLSource.UpdateEINBasedOnGroup(tpaId, carrierId));
            StringBuilder processedMsg = new StringBuilder("No. of Rows updated with EIN based on Group: ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

        }


        //This assumes that for a given EIN with a given TPAId, there will be participants from only CarrierI.
        //That is say for e.g. in TASC XOFilter, there will not be participants from one EIN under both BCBSIL and BCBSTX carriers
        private void UpdateCarrierIdBasedOnEIN(IDataHandler dh, string tpaId, string carrierId)
        {
            int updateCountForClaims = dh.UpdateData(SQLSource.UpdateCarrierIdBasedOnEIN(tpaId, carrierId));
            StringBuilder processedMsg = new StringBuilder("No. of Rows updated with CarrierId based on EIN: ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

        }
        
    }
}
