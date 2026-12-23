using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;
using CXCCore.Utility.CustomException;
using System.Linq;

namespace CXCCore.StateExecutor.Implementation
{
    public class InsertClaimState : LifeCycleStateExecutor
    {
        //Insert Claims
        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertClaimState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        protected List<string> carrierIdList = null;
        protected string serviceType = null;
        private string orgServiceType = null;
        private string layoutFile = null;

        private string claimFileExtension = null;
        protected string dateFormatInSourceFile = null;
        private bool hasImpliedDecimal = false;
        private bool hasClaimNumber = true;
        private bool useDummyClaimLineNumber = false;
        private bool claimNumberIsUnique = true;
       
        private bool serviceLineIsSplitIntoMultipleRowsInFeed = false;

        private string ein = null;
       
        private string reimbursementType = null;
        private bool payTheProvider = false;
        private string processedFlag = null;
        private string providerName = null;
        private string lineOfBusiness = null;
        private string targetSystem = null;
        
        private bool checkForDuplicateClaims = true;
        private bool lookupTPAParticipantId = false;
        private bool hasPartialPayorId = false;
        private bool updateEINBasedOnGroup = false;
        private bool reverseGroupMap = false;
        private bool updateSSNBasedOnMemberId = false;
        private bool lookupPatientLastName = false;
        private bool setUniqueServiceLineNumber = false;
        private short zeroPrefixSSNFromLengthOnwards = 0;
        private bool discardAmountSplits = false;
        private bool useDummyEINIfEmpty = false;

        private int lastClaimNumberSuffix = 0;
        private const string ERROR_FILE_SUBFOLDER = "log";
        private const string ERROR_EMAIL_SUBJECT__SUFFIX = " Claim feed(s)";
        private List<string> errorFileNames = null;

        
        protected override int Run()
        {

            int insertStatus = 0;
            long totalInsertCount = 0;
            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;
            errorFileNames = new List<string>();
            try
            {

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(mapType))
                {
                    throw new CXCConfigException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs

                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
                bool hasProcessedFile = false;
                orgServiceType = serviceType;

                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, claimFileExtension))
                {
                        
                    hasProcessedFile = true;
                    string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
                    if (!IsClaimFile(sourceFileName))
                    {
                        continue;
                    }

                    try
                    {
                        if (ClaimHelper.IsADuplicateFeed(dh, CoreConstants.FEED_TYPE_CLAIM, sourceFileName, tpaId, carrierId))
                        {
                            throw new CXCCore.Utility.CustomException.CXCDuplicateFeedException(new CXCExceptionContext { FileNameWithPath = sourceFileNameWithPath });
                        }
                     
 
                        processedMsg = new StringBuilder("File: ").Append(sourceFileName);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());


                        IDictionary<int, IDictionary<string, object>> feedInfo = new Dictionary<int, IDictionary<string, object>>();
                        IDictionary<string, object> tableRowData = new Dictionary<string, object>();

                        tableRowData[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                        tableRowData[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
                        tableRowData[CoreConstants.DBCOLUMN_CHANNEL] = serviceType;
                        tableRowData[CoreConstants.DBCOLUMN_EIN] = ein;
                        tableRowData[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;
                        tableRowData[CoreConstants.DBCOLUMN_TYPE] = CoreConstants.FEED_TYPE_CLAIM;
                        tableRowData[CoreConstants.DBCOLUMN_NAME] = sourceFileName;

                        feedInfo[0] = tableRowData;


                        FileInfo fileInfo = new FileInfo(sourceFileNameWithPath);
                        long fileLength = fileInfo.Length;
                        if (fileLength == 0)
                        {
                            feedInfo[0][CoreConstants.DBCOLUMN_STATUS] = ClaimConstants.FEED_STATUS_EMPTY;//Set Status as Empty as the file is empty
                            dh.InsertData("Feed", feedInfo);

                            processedMsg = new StringBuilder("File ").Append(sourceFileNameWithPath).Append(" is empty. Ignoring this file.");
                            log.Warn(processedMsg.ToString());
                            Console.WriteLine(processedMsg.ToString());
                            continue;
                        }

                   
                        #region read input claim file
                        DataTable dtClaim = GetClaims(dh, sourceFileNameWithPath, claimFileExtension, layoutFile);
                        #endregion read input claim file

                        if (dtClaim == null || dtClaim.Rows.Count == 0)
                        {
                            dh.InsertData("Feed", feedInfo);

                            if (ErrorFeedExists(sourceFileName))  //this means that there were records in the feed and all of them were faulty and hence included in the error feed 
                            {
                                AddSuffixToErrorFeedName(sourceFileName);                               
                                UpdateStatusForFeed(dh, sourceFileName, ClaimConstants.FEED_STATUS_ALLERRORS); //Update status for the feed in feed table to ALLERRORS                            
                            }
                            else //this would state that the feed had no records.So Update the status for feed as EMPTY
                            {  
                                UpdateStatusForFeed(dh, sourceFileName, ClaimConstants.FEED_STATUS_EMPTY);
                            }
                        }
                        else
                        {
                            AddAdditionalColumns(dtClaim);
                            IntilializeDependencies(sourceFileNameWithPath, dtClaim, dh);

                            bool isFirstRecord = true;

                            #region massage data before insert
                            foreach (DataRow dr in dtClaim.Rows)
                            {
                                SetClaimFields(dr, sourceFileName, isFirstRecord);

                                isFirstRecord = false;

                                if (hasImpliedDecimal)
                                {
                                    ApplyDecimalToAmountColumns(dr);
                                }

                                MassageProviderDataBeforeInsert(dr);

                                MassageClaimBeforeInsert(dr);

                                SetClaimReceiptType(dr);

                                SetClaimNumber(dr);

                                string einInClaimRow = Helper.GetStringValue(dr, CoreConstants.DBCOLUMN_EIN);
                                if (String.IsNullOrEmpty(einInClaimRow))
                                {
                                    string claimNumberInClaimRow = Helper.GetStringValue(dr, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                                    StringBuilder errorMsg = new StringBuilder(CoreConstants.MSG_MISSING_EIN_IN_CLAIM).Append(" for Claim Number ").Append(claimNumberInClaimRow);
                                    log.Error(errorMsg);
                                    Console.WriteLine(errorMsg.ToString());
                                    throw new CXCCore.Utility.CustomException.CXCMissingEINException(new CXCExceptionContext { FileNameWithPath = sourceFileNameWithPath, ClaimNumber = claimNumberInClaimRow });
                                }

                            }

                            feedInfo[0][CoreConstants.DBCOLUMN_CARRIER_ID] = this.carrierId;

                            #endregion massage data before insert

                            if (serviceLineIsSplitIntoMultipleRowsInFeed)
                            {
                                ConsolidateServiceLineRows(dtClaim);
                            }


                            MassageClaimsBeforeInsert(dh, dtClaim);

                            #region insert to db

                            CheckIfServiceDateIsSet(dtClaim);

                            Helper.SecureData(dtClaim);

                            long insertCount = dh.InsertBulkData(dtClaim);
                            totalInsertCount = totalInsertCount + insertCount;

                            processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                            log.Info(processedMsg.ToString());
                            Console.WriteLine(processedMsg.ToString());
                            #endregion insert to db

                            dh.InsertData("Feed", feedInfo);

                            if (setUniqueServiceLineNumber)
                            {
                                SetUniqueServiceLineNumber(dh, sourceFileName, tpaId, carrierId, serviceType, ein);
                            }


                            if (updateEINBasedOnGroup)
                            {
                                #region update EIN based on Group  - Group Mapping

                                //Note: Here it is assumed that the GroupId is unique for a given TPA
                                UpdateEINBasedOnGroup(dh, sourceFileName, tpaId, carrierId, serviceType);

                                #endregion update EIN based on Group
                            }
                            else
                            {
                                if (reverseGroupMap)
                                {
                                    #region update Group based on EIN - Reverse Group Mapping

                                    ReverseGroupMapEIN(dh, sourceFileName, tpaId, carrierId, serviceType);

                                    #endregion update Group based on EIN

                                }
                            }


                            #region update SSN based on SubscriberID
                            if (updateSSNBasedOnMemberId)
                            {
                                UpdateSSNBasedOnMemberId(dh, tpaId, carrierId, serviceType);
                            }
                            #endregion update SSN based on SubscriberID


                            MassageClaimsAfterInsert(dh, tpaId, carrierId, serviceType, ein);


                            #region update CarrierId based on EIN
                            if (carrierIdList != null && carrierIdList.Count > 1)
                            {
                                UpdateCarrierIdBasedOnEIN(dh, tpaId, carrierId);
                            }
                            #endregion  update CarrierId based on EIN

                            if (ErrorFeedExists(sourceFileName))//This states that there were a few rows which were included in the error feed.
                            {                             
                                AddSuffixToErrorFeedName(sourceFileName);
                                UpdateStatusForFeed(dh, sourceFileName, ClaimConstants.FEED_STATUS_SOMEERRORS);//Update Status for feed in feed table as SOMEERRORS
                            }
                            else
                            {
                                //No error feed exists.This means that all the rows in the feed got successfully processed.
                                //Hence update the status as Y in feed table
                                UpdateStatusForFeed(dh, sourceFileName, ClaimConstants.FEED_STATUS_PROCESSED);
                            }
                        }

                    }
                    catch (CXCClientException ex)
                    {
                        AddSuffixToErrorFeedName(sourceFileName);
                        ex.ExceptionContext.FileNameWithPath = sourceFileNameWithPath;
                        Helper.TakeActionOnClientException(log, ex, this.LifeCycle);
                        if (!Helper.ContinueToNextFeed(ex, this.LifeCycle))
                        {
                            throw;
                        }
                    }

                  
                }

                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any claim file(s) to process. Waiting for claim file...");
                    throw new FileNotFoundException(processedMsg.ToString());
                }
                else
                {
                    processedMsg = new StringBuilder("Total no. of rows inserted =").Append(totalInsertCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());

                    serviceType = orgServiceType;

                    #region check for zero amt claims

                    int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlFoZeroAmtClaims(this.LifeCycle.TPAId));
                    processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);

                    #endregion check for zero amt claims

                    #region check for duplicates
                    if (checkForDuplicateClaims)
                    {
                        foreach (string tempCarrierId in carrierIdList)
                        {
                            CheckForDuplicates(dh, tpaId, tempCarrierId, serviceType, null);
                        }
                    }
                    #endregion check for duplicates



                    #region massage data after insert
                    UpdateTPAParticipantId(dh, tpaId, carrierId, serviceType, ein);
                    UpdatePatientLastName(dh, tpaId, carrierId, serviceType, ein);



                    MassageClaimsBeforeExit(dh, tpaId, carrierId, serviceType, ein);
                    #endregion massage data after insert


                    #region Send Email Alert for any error files created
                  
                    if (errorFileNames.Count>0)
                    {
                        string subjectSuffix = carrierId + ERROR_EMAIL_SUBJECT__SUFFIX;
                        Helper.SendEmailAlertForErrorFeeds(errorFileNames, this.LifeCycle , subjectSuffix);                       
                    }
                         
                    #endregion
                }
            }
           
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                insertStatus = -1;
            }

            return insertStatus;
        }

               
        protected virtual bool IsClaimFile(string sourceFileNameWithPath)
        {
            return true;
        }


        protected virtual DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
            
                
                DataTable dtClaimFeed = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, carrierId);
                dh.GetTableColumns(dtClaimFeed, mapType);


                DataTable dtClaim = DataModelHandler.MakeClaimsTable();
                AddAdditionalColumnsBeforeFill(dtClaim);
                dh.FillDataTable(dtClaimFeed, dtClaim, dateFormatInSourceFile);

                return dtClaim;

        }


        protected virtual void AddAdditionalColumnsBeforeFill(DataTable dtClaim)
        {
        }



        protected virtual void AddAdditionalColumns(DataTable dtClaim)
        {
        }


        protected virtual void IntilializeDependencies(string claimFileNameWithPath, DataTable dtClaim, IDataHandler dh=null)
        {
        }


        protected virtual void MassageClaimBeforeInsert(DataRow drClaim)
        {
        }


        protected virtual void MassageClaimsBeforeInsert(IDataHandler dh, DataTable dtClaim)
        {
        }
                 

        protected virtual void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
        }


        protected virtual void MassageClaimsBeforeExit(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
        }
        
        
        protected virtual void UpdateEINBasedOnGroup(IDataHandler dh, string sourceFileName, string tpaId, string carrierId, string serviceType)
        {

            int updateCountForClaims = dh.UpdateData(SQLSource.UpdateEINBasedOnGroup(sourceFileName, tpaId, carrierId, serviceType));
            StringBuilder processedMsg = new StringBuilder("No. of Rows updated with EIN based on Group: ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

        }


        protected virtual void ReverseGroupMapEIN(IDataHandler dh, string sourceFileName, string tpaId, string carrierId, string serviceType)
        {
            string carrierIdToUse = carrierId;
            if (String.Compare(carrierIdToUse, ClaimConstants.CARRIER_ID_DUMMY, true) == 0)
            {
                carrierIdToUse = null;
            }
            int updateCountForClaims = dh.UpdateData(SQLSource.ReverseGroupMapEIN(sourceFileName, tpaId, carrierIdToUse, serviceType));
           
            StringBuilder processedMsg = new StringBuilder("No. of Rows updated with Group based on EIN: ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

        }


        protected virtual void UpdateSSNBasedOnMemberId(IDataHandler dh, string tpaId, string carrierId, string serviceType)
        {

            int updateCountForClaims = dh.UpdateData(SQLSource.UpdateEmployeeBasedOnEmployeeMemberId(tpaId, carrierId, serviceType));
            StringBuilder processedMsg = new StringBuilder("No. of Rows updated with SSN based on Member ID: ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }


        //This assumes that for a given EIN with a given TPAId, there will be participants from only CarrierId.
        //That is, say for e.g. in TASC XOFilter, there will not be participants from the same EIN under both BCBSIL and BCBSTX carriers
        protected void UpdateCarrierIdBasedOnEIN(IDataHandler dh, string tpaId, string carrierId)
        {
            int updateCountForClaims = dh.UpdateData(SQLSource.UpdateCarrierIdBasedOnEIN(tpaId, carrierId));
            StringBuilder processedMsg = new StringBuilder("No. of Rows updated with CarrierId based on EIN: ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }


        protected virtual void CheckForDuplicates(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            ClaimHelper.FlagDuplicateClaims(dh, tpaId, carrierId, serviceType);
        }


        protected virtual void UpdateTPAParticipantIdAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            int updateCountForClaims = dh.UpdateData(SQLSource.GetUpdateTPAParticipantIdSqlForClaims(tpaId, carrierId, serviceType, ein));
            StringBuilder processedMsg = new StringBuilder("No. of Rows updated with TPAParticipantId for CarrierId ").Append(carrierId).Append(" = ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }

        
        protected virtual void ConsolidateServiceLineRows(DataTable dtClaim)
        {
            StringBuilder processedMsg = null;


            StringBuilder sortExp = new StringBuilder(CoreConstants.DBCOLUMN_CLAIM_NUMBER).Append(", ").Append(CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER);
            sortExp.Append(", ").Append(CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);
            DataRow[] drClaims = dtClaim.Select(null, sortExp.ToString());


            List<DataRow> drPrevClaimList = new List<DataRow>();
            DataTable dtConsolidatedClaim = dtClaim.Clone();


            int noOfClaimsToBeConsolidated = 0;
            string prevClaim = null;
            string currClaim = null;

            double copay = 0;
            double deductible = 0;
            double coins = 0;
            double overAndBeyond = 0;
            double notCovered = 0;

            foreach (DataRow drClaim in drClaims)
            {
                string currClaimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                string currClaimRecordNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER);
                string currClaimReimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

                currClaim = new StringBuilder(currClaimNumber).Append("-").Append(currClaimRecordNumber).Append("-").Append(currClaimReimbursementType).ToString();

                if (prevClaim != null && !currClaim.Equals(prevClaim))
                {
                    if (noOfClaimsToBeConsolidated > 1)
                    {
                        int rowsCountInConsolidatedTable = dtConsolidatedClaim.Rows.Count;
                        dtConsolidatedClaim.ImportRow(drPrevClaimList[drPrevClaimList.Count - 1]);
                        DataRow drConsolidatedClaim = dtConsolidatedClaim.Rows[rowsCountInConsolidatedTable];
                        drConsolidatedClaim[CoreConstants.DBCOLUMN_COPAY] = copay;
                        drConsolidatedClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = deductible;
                        drConsolidatedClaim[CoreConstants.DBCOLUMN_COINS] = coins;
                        drConsolidatedClaim[CoreConstants.DBCOLUMN_OVER_AND_BEYOND] = overAndBeyond;
                        drConsolidatedClaim[CoreConstants.DBCOLUMN_NOT_COVERED] = notCovered;
                        drConsolidatedClaim[CoreConstants.DBCOLUMN_OWNER] = ClaimConstants.CLAIM_OWNER_CXC;
                    }
                    else if (noOfClaimsToBeConsolidated == 1)
                    {
                        drPrevClaimList.RemoveAt(drPrevClaimList.Count - 1);
                    }

                    noOfClaimsToBeConsolidated = 0;
                    copay = 0;
                    deductible = 0;
                    coins = 0;
                    overAndBeyond = 0;
                    notCovered = 0;
                }

                copay = copay + Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
                deductible = deductible + Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
                coins = coins + Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
                overAndBeyond = overAndBeyond + Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND);
                notCovered = notCovered + Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_NOT_COVERED);

                noOfClaimsToBeConsolidated++;

                prevClaim = currClaim;
                drPrevClaimList.Add(drClaim);
            }

            if (noOfClaimsToBeConsolidated > 1)
            {
                int rowsCountInConsolidatedTable = dtConsolidatedClaim.Rows.Count;
                dtConsolidatedClaim.ImportRow(drPrevClaimList[drPrevClaimList.Count - 1]);
                DataRow drConsolidatedClaim = dtConsolidatedClaim.Rows[rowsCountInConsolidatedTable];
                drConsolidatedClaim[CoreConstants.DBCOLUMN_COPAY] = copay;
                drConsolidatedClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = deductible;
                drConsolidatedClaim[CoreConstants.DBCOLUMN_COINS] = coins;
                drConsolidatedClaim[CoreConstants.DBCOLUMN_OVER_AND_BEYOND] = overAndBeyond;
                drConsolidatedClaim[CoreConstants.DBCOLUMN_NOT_COVERED] = notCovered;
                drConsolidatedClaim[CoreConstants.DBCOLUMN_OWNER] = ClaimConstants.CLAIM_OWNER_CXC;
            }
            else if (noOfClaimsToBeConsolidated == 1)
            {
                drPrevClaimList.RemoveAt(drPrevClaimList.Count - 1);
            }


            processedMsg = new StringBuilder("No. of Rows To be Merged: ").Append(drPrevClaimList.Count);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());


            int noOfRowsInsertedForConsolidation = dtConsolidatedClaim.Rows.Count;
            processedMsg = new StringBuilder("No. of Rows Generated for Consolidation: ").Append(dtConsolidatedClaim.Rows.Count);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

            if (noOfRowsInsertedForConsolidation > 0)
            {
                dtClaim.Merge(dtConsolidatedClaim);
            }
            dtClaim.AcceptChanges();

            foreach (DataRow drPrevClaim in drPrevClaimList)
            {
                drPrevClaim[CoreConstants.DBCOLUMN_PROCESSED] = ClaimConstants.CLAIM_PROCESSED_MERGED;
            }
        }


        protected bool HasNegativeAmounts(DataRow drClaim)
        {
            bool hasNegative = false;

            List<string> columnNames = new List<string>();
            columnNames.Add(CoreConstants.DBCOLUMN_COPAY);
            columnNames.Add(CoreConstants.DBCOLUMN_DEDUCTIBLE);
            columnNames.Add(CoreConstants.DBCOLUMN_COINS);
            columnNames.Add(CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);


            double value = 0;
            foreach (string columnName in columnNames)
            {
                if (drClaim[columnName] != DBNull.Value)
                {
                    value = Convert.ToDouble(drClaim[columnName]);
                    if (value < 0)
                    {
                        hasNegative = true;
                        break;
                    }

                }
            }
            return hasNegative;

        }


        protected virtual void SetUniqueServiceLineNumber(IDataHandler dh, string sourceFileName, string tpaId, string carrierId, string serviceType, string ein)
        {

            int noOfRowsUpdated = dh.UpdateData(SQLSource.GetUpdateWithUniqueServiceLineNumSqlForClaims(sourceFileName, tpaId, carrierId, serviceType));

            StringBuilder processedMsg = new StringBuilder("No. of Rows updated with unique Service Line Number: ").Append(noOfRowsUpdated);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }


        private void SetClaimFields(DataRow drClaim, string sourceFileName, bool isFirstRecord)
        {
            drClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;

            drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME] = sourceFileName;

            drClaim[CoreConstants.DBCOLUMN_FILE_TYPE_ID] = this.fileTypeId;
            drClaim[CoreConstants.DBCOLUMN_FILE_INSTANCE_ID] = this.fileInstanceId;


            drClaim[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;

            string carrierIdInClaimRow = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CARRIER_ID);

            if (String.IsNullOrEmpty(carrierIdInClaimRow))
            {
                drClaim[CoreConstants.DBCOLUMN_CARRIER_ID] = this.carrierId;
            }
            else
            {
                if (isFirstRecord)
                {
                    this.carrierId = carrierIdInClaimRow;    
                }
            }

            drClaim[CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER] = drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER];

            
            if (!String.IsNullOrEmpty(ein))
            {
                drClaim[CoreConstants.DBCOLUMN_EIN] = ein;
            }
            else
            {
                string einInClaim = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EIN);
                if (!String.IsNullOrEmpty(einInClaim))
                {
                    drClaim[CoreConstants.DBCOLUMN_EIN] = Helper.RemoveHyphensAndSpaces(einInClaim);
                }
                else if (useDummyEINIfEmpty)
                {
                    drClaim[CoreConstants.DBCOLUMN_EIN] = ClaimConstants.EMPLOYER_ID_DUMMY;
                }
                
            }

            if (!String.IsNullOrEmpty(serviceType))
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
            }

            drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = Helper.CleanupSSN(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID, zeroPrefixSSNFromLengthOnwards);
            drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN] = Helper.CleanupSSN(drClaim, CoreConstants.DBCOLUMN_PATIENT_SSN, zeroPrefixSSNFromLengthOnwards);
           

            if (drClaim[CoreConstants.DBCOLUMN_SERVICE_TO] == DBNull.Value)
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TO] = drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM];
            }


            if (!String.IsNullOrEmpty(reimbursementType))
            {
                // set reimbursement type only if drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] is null or empty. 
                if (drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] == DBNull.Value || String.IsNullOrEmpty(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE].ToString()))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
                }
                if (HasNegativeAmounts(drClaim))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
            }


            if (payTheProvider)
            {
                drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = ClaimConstants.CLAIM_PAYTHEPROVIDER_YES;
            }

            
            if (drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] == DBNull.Value)
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = ClaimConstants.CLAIM_DEFAULT_SERVICE_NUMBER;
            }

            if (useDummyClaimLineNumber)
            {
                drClaim[CoreConstants.DBCOLUMN_SOURCE_HAS_DUMMY_CLAIM_LINE_NUMBER] = ClaimConstants.CLAIM_SOURCE_DUMMY_CLAIM_LINE_NUMBER_YES;
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_SOURCE_HAS_DUMMY_CLAIM_LINE_NUMBER] = ClaimConstants.CLAIM_SOURCE_DUMMY_CLAIM_LINE_NUMBER_NO;
            }

            if (!String.IsNullOrEmpty(processedFlag))
            {
                drClaim[CoreConstants.DBCOLUMN_PROCESSED] = processedFlag;
            }


            if (!String.IsNullOrEmpty(providerName))
            {
                if (drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] == DBNull.Value)
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
                }
            }

            if (!String.IsNullOrEmpty(lineOfBusiness))
            {
                if (drClaim[CoreConstants.DBCOLUMN_LOB] == DBNull.Value)
                {
                    drClaim[CoreConstants.DBCOLUMN_LOB] = lineOfBusiness;
                }
            }


            if (!String.IsNullOrEmpty(targetSystem))
            {
                if (drClaim[CoreConstants.DBCOLUMN_TARGET_SYSTEM] == DBNull.Value)
                {
                    drClaim[CoreConstants.DBCOLUMN_TARGET_SYSTEM] = targetSystem;
                }
            }



            if (discardAmountSplits)
            {
                drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COPAY] = drClaim[CoreConstants.DBCOLUMN_COPAY];
                drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COINS] = drClaim[CoreConstants.DBCOLUMN_COINS];
                drClaim[CoreConstants.DBCOLUMN_ORIGINAL_DEDUCTIBLE] = drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE];

                drClaim[CoreConstants.DBCOLUMN_COPAY] = 0;
                drClaim[CoreConstants.DBCOLUMN_COINS] = 0;
                drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = 0;
            }

        }
        

        private void MassageProviderDataBeforeInsert(DataRow drClaim)
        {
            string providerNameInClaim = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);
            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            string renderingProviderFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_FIRST_NAME);
            string renderingProviderLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME);

            if (!String.IsNullOrEmpty(providerNameInClaim))
            {
                providerNameInClaim = providerNameInClaim.Replace("\"", string.Empty);
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerNameInClaim;
            }

            if (!String.IsNullOrEmpty(providerFirstName))
            {
                providerFirstName = providerFirstName.Replace("\"", string.Empty);
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = providerFirstName;
            }

            if (!String.IsNullOrEmpty(providerLastName))
            {
                providerLastName = providerLastName.Replace("\"", string.Empty);
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerLastName;
            }

            if (!String.IsNullOrEmpty(renderingProviderFirstName))
            {
                renderingProviderFirstName = renderingProviderFirstName.Replace("\"", string.Empty);
                drClaim[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_FIRST_NAME] = renderingProviderFirstName;
            }

            if (!String.IsNullOrEmpty(renderingProviderLastName))
            {
                renderingProviderLastName = renderingProviderLastName.Replace("\"", string.Empty);
                drClaim[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME] = renderingProviderLastName;
            }
        }


        private List<string> GetListOfCarrierIdsSupportedForThisClaim(string carrierId)
        {
            string carrierIds = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CARRIERS, false);
            List<string> idList = new List<string>();
            if (!String.IsNullOrEmpty(carrierIds))
            {
                idList = new List<string>(carrierIds.Split(','));
                for (int i = 0; i < idList.Count; i++)
                {
                    idList[i] = idList[i].Trim();
                }
            }
            else
            {
                idList.Add(carrierId);
            }
            return idList;
        }


        private void ApplyDecimalToAmountColumns(DataRow drClaim)
        {
            List<string> columnNames = new List<string>();
            columnNames.Add(CoreConstants.DBCOLUMN_COPAY);
            columnNames.Add(CoreConstants.DBCOLUMN_DEDUCTIBLE);
            columnNames.Add(CoreConstants.DBCOLUMN_COINS);
            columnNames.Add(CoreConstants.DBCOLUMN_NOT_COVERED);
            columnNames.Add(CoreConstants.DBCOLUMN_OVER_AND_BEYOND);
            columnNames.Add(CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);
            columnNames.Add(CoreConstants.DBCOLUMN_OTHERPR);
            columnNames.Add(CoreConstants.DBCOLUMN_AMOUNT_CHARGED);
            columnNames.Add(CoreConstants.DBCOLUMN_AMOUNT_ALLOWED);
            columnNames.Add(CoreConstants.DBCOLUMN_AMOUNT_PAID);

            double value = 0;
            foreach (string columnName in columnNames)
            {
                if (drClaim[columnName] != DBNull.Value)
                {
                    value = Convert.ToDouble(drClaim[columnName]);
                    if (value != 0)
                    {
                        drClaim[columnName] = value / 100;
                    }

                }
            }

        }

        private void SetClaimReceiptType(DataRow drClaim)
        {
            string claimReceiptType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE);
            if (String.IsNullOrEmpty(claimReceiptType) || !String.Equals(claimReceiptType, ClaimConstants.CLAIM_DENIED_YES, StringComparison.CurrentCultureIgnoreCase))
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE] = ClaimConstants.CLAIM_DENIED_NO;
            }
        }

        private void SetClaimNumber(DataRow drClaim)
        {
            if (hasClaimNumber)
            {
                if (!claimNumberIsUnique)
                {
                    StringBuilder claimNumber = new StringBuilder(Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]));
                    DateTime serviceFrom = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
                    claimNumber.Append(String.Format("{0:MMddyyyy}", serviceFrom));

                    string procedureCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROCEDURE_CODE);
                    if (!String.IsNullOrEmpty(procedureCode))
                    {
                        claimNumber.Append(procedureCode);
                    }

                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.ToString();
                }

            }
            else
            {
                //Generated ClaimNumber would be servicetype + row number in claim file + "_"+ primary name of claim file
                lastClaimNumberSuffix++;
                string claimNumberSuffix = lastClaimNumberSuffix.ToString().PadLeft(5, '0');

                string sourceFileName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
                string primaryNameOfSourceFile = System.IO.Path.GetFileNameWithoutExtension(sourceFileName).ToUpper();

                string servicetype = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
                StringBuilder claimNumber = new StringBuilder(servicetype).Append(claimNumberSuffix).Append("_").Append(primaryNameOfSourceFile);

                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.ToString();

            }

            CleanUpClaimNumber(drClaim);

        }


        private void UpdateTPAParticipantId(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            if (lookupTPAParticipantId)
            {
                if (hasPartialPayorId)
                {
                    foreach (string tempCarrierId in carrierIdList)
                    {
                        UpdateTPAParticipantIdUsingParticipantPartialId(dh, tpaId, tempCarrierId, serviceType, ein);
                    }
                }
                else
                {
                    foreach (string tempCarrierId in carrierIdList)
                    {
                        UpdateTPAParticipantIdAfterInsert(dh, tpaId, tempCarrierId, serviceType, ein);
                    }
                }
            }

        }

        
        private void UpdatePatientLastName(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            if (lookupPatientLastName)
            {
                foreach (string tempCarrierId in carrierIdList)
                {
                    int updateCountForClaims = dh.UpdateData(SQLSource.GetUpdatePatientLastNameSqlForClaims(tpaId, carrierId, serviceType, ein));
                    StringBuilder processedMsg = new StringBuilder("No. of Rows updated with Patient Last Name for CarrierId ").Append(carrierId).Append(" = ").Append(updateCountForClaims);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                }
            }

        }

     
        private void UpdateTPAParticipantIdUsingParticipantPartialId(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            int updateCountForClaims = dh.UpdateData(SQLSource.GetUpdateTPAParticipantIdUsingPartialParticipantIdSqlForClaims(tpaId, carrierId, serviceType, ein));
            StringBuilder processedMsg = new StringBuilder("No. of Rows with PartialPayorId updated with TPAParticipantId for CarrierId ").Append(carrierId).Append(" = ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }
        

        private void CheckIfServiceDateIsSet(DataTable dtClaim)
        {
            
            StringBuilder filter = new StringBuilder(CoreConstants.DBCOLUMN_SERVICE_FROM).Append(" is null or ").Append(CoreConstants.DBCOLUMN_SERVICE_TO).Append(" is null ");
            DataView dvClaim = dtClaim.AsDataView();
            dvClaim.RowFilter = filter.ToString();
            if (dvClaim.Count > 0)
            {
                string claimNumber =Convert.ToString(dvClaim[0][CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                throw new CXCCore.Utility.CustomException.CXCMissingServiceDateException(new CXCExceptionContext { ClaimNumber = claimNumber} );
            }
        }


        private bool ErrorFeedExists(string sourceFileName )
        {

            string errorFeedPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ERROR_FILE_SUBFOLDER);
            string errorFileName  = String.Concat(System.IO.Path.GetFileNameWithoutExtension(sourceFileName), CoreConstants.ERROR_FILE_SUFFIX_ERROR_LINES, System.IO.Path.GetExtension(sourceFileName));
           
            string[] files = System.IO.Directory.GetFiles(errorFeedPath, errorFileName, System.IO.SearchOption.TopDirectoryOnly);
            if (files.Length > 0)
            {
                errorFileNames.Add(errorFileName);
                return true;
            }
            return false;
        }

      
        private void AddSuffixToErrorFeedName(string sourceFileName)
        {
            string errorFileName = String.Concat(System.IO.Path.GetFileNameWithoutExtension(sourceFileName), CoreConstants.ERROR_FILE_SUFFIX_ERROR_LINES, System.IO.Path.GetExtension(sourceFileName));
            string errorFileNameWithPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ERROR_FILE_SUBFOLDER, errorFileName);
            if (File.Exists(errorFileNameWithPath))
            {
                string newFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ERROR_FILE_SUBFOLDER, (tpaId + "_" + errorFileName));

                File.Move(errorFileNameWithPath, newFileName);

            }
        }


        private void UpdateStatusForFeed(IDataHandler dh,string fileName,string status)
        {

            int updateCountForFeed = dh.UpdateData(SQLSource.GenUpdateStatusSqlForFeed(tpaId, fileName, status));
            StringBuilder processedMsg = new StringBuilder("Updated Status as : ").Append(status).Append(" for feed ").Append(fileName);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

        }


        private void CleanUpClaimNumber(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);

            if (!String.IsNullOrEmpty(claimNumber))
            {
                if (Helper.HasOnlyValidCharacters(claimNumber))
                {
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = Helper.RemoveSpecialCharacters(claimNumber);
                }
                else
                {
                    throw new CXCInvalidClaimNumberException(new CXCExceptionContext { ClaimNumber = claimNumber });
                }

            }
        }

        public override void InitFromConfig()
        {

            /*
               <INSERT_CLAIM>
                    
                    <SOURCE_INFO>
                        <CLAIM_FILE_EXTENSION/> <!-- default: txt -->
                        <DATE_FORMAT/>   <!-- default: yyyyMMdd -->
                        <HAS_IMPLIED_DECIMAL/> <!-- default: False -->
                        <CARRIERS/>
                        <HAS_CLAIM_NUMBER/> <!-- default: True -->
                        <USE_DUMMY_CLAIM_LINE_NUMBER/> <!-- default: False -->
                        <CLAIM_NUMBER_IS_UNIQUE/> <!-- default: True -->
                        <HAS_PARTIAL_PAYOR_ID/> <!-- default: False --> 
                        <SERVICE_LINE_SPLIT_INTO_MULTIPLE_ROWS> <!-- default: False --> 
                    </SOURCE_INFO>
                 
                    <DEFAULT_VALUES>
                        <EIN/>
                        <SERVICE_TYPE/>
                        <REIMBURSEMENT_TYPE/>
                        <PAY_THE_PROVIDER/>
                        <PROCESSED_FLAG/>
                        <PROVIDER_NAME/> <!-- will be set only if it is null in claim feed-->
                        <LINE_OF_BUSINESS/>
                        <TARGET_SYSTEM/>
                    </DEFAULT_VALUES>
                 
                    <FLAGS>
                        <CHECK_FOR_DUPLICATES/> <!-- default: True -->
                        <LOOKUP_TPAPARTICIPANT_ID/> <!-- default: True -->
                        <UPDATE_EIN_BASED_ON_GROUP/> <!-- default: False -->
                        <UPDATE_SSN_BASED_ON_MEMBERID/> <!-- default: False -->
                        <LOOKUP_PATIENT_LAST_NAME/> <!-- default: False -->
                        <SET_UNIQUE_SERVICE_LINE_NUMBER/> <!-- default: False -->
                        <CONTINUE_TO_NEXT_FEED_ON_CUSTOM_ERROR/> <!-- default: False -->
                        <ZERO_PREFIX_SSN_FROM_LENGTH_ONWARDS/> <!-- default: 0 -->
                        <DISCARD_AMOUNT_SPLITS/> <!-- default: False -->
                        <USE_DUMMY_EIN_IF_EMPTY/> <!-- default: False -->
                    </FLAGS>
                  
                </INSERT_CLAIM>
                */


            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
            serviceType = this.LifeCycle.ServiceType;
            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            claimFileExtension = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(claimFileExtension))
            {
                claimFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                claimFileExtension = "*." + claimFileExtension;
            }
            dateFormatInSourceFile = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_DATE_FORMAT, false);
            if (String.IsNullOrEmpty(dateFormatInSourceFile))
            {
                dateFormatInSourceFile = CoreConstants.DATE_FORMAT_YEAR_FIRST;
            }

            string hasImpliedDecimalStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_HAS_IMPLIED_DECIMAL, false);
            if (!String.IsNullOrEmpty(hasImpliedDecimalStr))
            {
                hasImpliedDecimal = Convert.ToBoolean(hasImpliedDecimalStr);
            }

            string hasClaimNumberStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_HAS_CLAIM_NUMBER, false);
            if (!String.IsNullOrEmpty(hasClaimNumberStr))
            {
                hasClaimNumber = Convert.ToBoolean(hasClaimNumberStr);
            }

            string useDummyClaimLineNumberStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_USE_DUMMY_CLAIM_LINE_NUMBER, false);
            if (!String.IsNullOrEmpty(useDummyClaimLineNumberStr))
            {
                useDummyClaimLineNumber = Convert.ToBoolean(useDummyClaimLineNumberStr);
            }

            string claimNumberIsUniqueStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_NUMBER_IS_UNIQUE, false);
            if (!String.IsNullOrEmpty(claimNumberIsUniqueStr))
            {
                claimNumberIsUnique = Convert.ToBoolean(claimNumberIsUniqueStr);
            }


            carrierIdList = GetListOfCarrierIdsSupportedForThisClaim(carrierId);


            string hasPartialPayorIdStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_HAS_PARTIAL_PAYOR_ID, false);
            if (!String.IsNullOrEmpty(hasPartialPayorIdStr))
            {
                hasPartialPayorId = Convert.ToBoolean(hasPartialPayorIdStr);
            }

            string serviceLineIsSplitIntoMultipleRowsInFeedStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_SERVICE_LINE_SPLIT_INTO_MULTIPLE_ROWS, false);
            if (!String.IsNullOrEmpty(serviceLineIsSplitIntoMultipleRowsInFeedStr))
            {
                serviceLineIsSplitIntoMultipleRowsInFeed = Convert.ToBoolean(serviceLineIsSplitIntoMultipleRowsInFeedStr);
            }

            #endregion read SOURCE_INFO params


            #region read DEFAULT_VALUES params
            ein = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_EIN, false);
            if (String.IsNullOrEmpty(serviceType))
            {
                serviceType = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_SERVICE_TYPE, false);
            }


            reimbursementType = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_REIMBURSEMENT_TYPE, false);
            string payTheProviderStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_PAY_THE_PROVIDER, false);
            if (!String.IsNullOrEmpty(payTheProviderStr))
            {
                payTheProvider = Convert.ToBoolean(payTheProviderStr);
            }
            processedFlag = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_PROCESSED_FLAG, false);

            providerName = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_PROVIDER_NAME, false);
            lineOfBusiness = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_LINE_OF_BUSINESS, false);

            targetSystem = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_TARGET_SYSTEM, false);

            #endregion read DEFAULT_VALUES params


            #region read FLAGS params

            string checkForDuplicatesStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_CHECK_FOR_DUPLICATES, false);
            if (!String.IsNullOrEmpty(checkForDuplicatesStr))
            {
                checkForDuplicateClaims = Convert.ToBoolean(checkForDuplicatesStr);
            }
            string lookupTPAParticipantIdStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_LOOKUP_TPAPARTICIPANT_ID, false);
            if (!String.IsNullOrEmpty(lookupTPAParticipantIdStr))
            {
                lookupTPAParticipantId = Convert.ToBoolean(lookupTPAParticipantIdStr);
            }

            string updateEINBasedOnGroupStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_UPDATE_EIN_BASED_ON_GROUP, false);
            if (!String.IsNullOrEmpty(updateEINBasedOnGroupStr))
            {
                updateEINBasedOnGroup = Convert.ToBoolean(updateEINBasedOnGroupStr);
            }

            string reverseGroupMapStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_REVERSE_GROUP_MAP, false);
            if (!String.IsNullOrEmpty(reverseGroupMapStr))
            {
                reverseGroupMap = Convert.ToBoolean(reverseGroupMapStr);
            }


            string updateSSNBasedOnMemberIdStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_UPDATE_SSN_BASED_ON_MEMBERID, false);
            if (!String.IsNullOrEmpty(updateSSNBasedOnMemberIdStr))
            {
                updateSSNBasedOnMemberId = Convert.ToBoolean(updateSSNBasedOnMemberIdStr);
            }

            string lookupPatientLastNameStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_LOOKUP_PATIENT_LAST_NAME, false);
            if (!String.IsNullOrEmpty(lookupPatientLastNameStr))
            {
                lookupPatientLastName = Convert.ToBoolean(lookupPatientLastNameStr);
            }

            string setUniqueServiceLineNumberStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_SET_UNIQUE_SERVICE_LINE_NUMBER, false);
            if (!String.IsNullOrEmpty(setUniqueServiceLineNumberStr))
            {
                setUniqueServiceLineNumber = Convert.ToBoolean(setUniqueServiceLineNumberStr);
            }


            string zeroPrefixSSNFromLengthOnwardsStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_ZERO_PREFIX_SSN_FROM_LENGTH_ONWARDS, false);
            if (!String.IsNullOrEmpty(zeroPrefixSSNFromLengthOnwardsStr))
            {
                zeroPrefixSSNFromLengthOnwards = Convert.ToInt16(zeroPrefixSSNFromLengthOnwardsStr);
            }


            string discardAmountSplitsStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_DISCARD_AMOUNT_SPLITS, false);
            if (!String.IsNullOrEmpty(discardAmountSplitsStr))
            {
                discardAmountSplits = Convert.ToBoolean(discardAmountSplitsStr);
            }

            string useDummyEINIfEmptyStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_USE_DUMMY_EIN_IF_EMPTY, false);
            if (!String.IsNullOrEmpty(useDummyEINIfEmptyStr))
            {
                useDummyEINIfEmpty = Convert.ToBoolean(useDummyEINIfEmptyStr);
            }

            #endregion read FLAGS params


        }

        
    }
}
