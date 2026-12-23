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


namespace CXCCore.StateExecutor.Implementation
{
    public class InsertTPAApprovedClaimState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertTPAApprovedClaimState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string channel = null;

        private string layoutFile = null;

        private string claimFileExtension = null;
        protected string dateFormatInSourceFile = null;
        private bool hasImpliedDecimal = false;
        private bool useDummyClaimLineNumber = false;
       

        private bool checkForDuplicateClaimFeed = true;


        protected override int Run()
        {

            int insertStatus = 0;
            long totalInsertCount = 0;
            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;

            try
            {

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(mapType))
                {
                    throw new CXCConfigException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs

                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
                Security cxcSecurity = new Security();
                bool hasProcessedFile = false;
         


              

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
                                        
                        if (checkForDuplicateClaimFeed && IsADuplicateClaimFile(dh, sourceFileName, tpaId))
                        {
                            throw new CXCDuplicateFeedException(new CXCExceptionContext { FileNameWithPath = sourceFileNameWithPath });
                        }
                    

                        processedMsg = new StringBuilder("File: ").Append(sourceFileName);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());


                        IDictionary<int, IDictionary<string, object>> tableData = new Dictionary<int, IDictionary<string, object>>();
                        IDictionary<string, object> tableRowData = new Dictionary<string, object>();

                        tableRowData[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                        tableRowData[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;

                        tableRowData[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;
                        tableRowData[CoreConstants.DBCOLUMN_TYPE] = CoreConstants.FEED_TYPE_APPROVED_AMOUNT;
                        tableRowData[CoreConstants.DBCOLUMN_NAME] = sourceFileName;
                        tableData[0] = tableRowData;


                        FileInfo fileInfo = new FileInfo(sourceFileNameWithPath);
                        long fileLength = fileInfo.Length;
                        if (fileLength == 0)
                        {
                            dh.InsertData("Feed", tableData);

                            processedMsg = new StringBuilder("File ").Append(sourceFileNameWithPath).Append(" is empty. Ignoring this file.");
                            log.Warn(processedMsg.ToString());
                            Console.WriteLine(processedMsg.ToString());
                            continue;
                        }


                        #region read input claim file
                        DataTable dtClaim = GetApprovedClaims(dh, sourceFileNameWithPath, claimFileExtension, layoutFile);
                        AddAdditionalColumns(dtClaim);
                        #endregion read input claim file

                        IntilializeDependencies(sourceFileNameWithPath, dtClaim, dh);

                        #region massage data before insert
                        foreach (DataRow dr in dtClaim.Rows)
                        {
                            SetClaimFields(dr, sourceFileName);

                            if (hasImpliedDecimal)
                            {
                                ApplyDecimalToAmountColumns(dr);
                            }

                            MassageClaimBeforeInsert(dr);


                        }
                        #endregion massage data before insert

                    
                        MassageClaimsBeforeInsert(dh, dtClaim);

                        #region insert to db

                        Helper.SecureData(dtClaim);

                        long insertCount = dh.InsertBulkData(dtClaim);
                        totalInsertCount = totalInsertCount + insertCount;

                        processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        #endregion insert to db

                        dh.InsertData("Feed", tableData);

                        MassageClaimsAfterInsert(dh, tpaId, carrierId, null, null);

                    }
                    catch (CXCClientException ex)
                    {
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

                    #region massage data after insert
                    MassageClaimsBeforeExit(dh, tpaId, carrierId, null, null);
                    #endregion massage data after insert
                    
                }
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log,  ex, this.LifeCycle);
                insertStatus = -1;
                
            }

            return insertStatus;
        }


     

        protected virtual bool IsClaimFile(string sourceFileNameWithPath)
        {
            return true;
        }


  

        protected virtual DataTable GetApprovedClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {

            DataTable dtClaimFeed = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, carrierId);
            dh.GetTableColumns(dtClaimFeed, mapType);

            DataTable dtClaim = DataModelHandler.MakeApprovalTable();
            long numberOfRowsAdded = dh.FillDataTable(dtClaimFeed, dtClaim, dateFormatInSourceFile);

            return dtClaim;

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


        protected virtual void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string channel, string ein)
        {
        }


        protected virtual void MassageClaimsBeforeExit(IDataHandler dh, string tpaId, string carrierId, string channel, string ein)
        {
        }


       
        public override void InitFromConfig()
        {

            /*
               <INSERT_CLAIM>
                    
                    <SOURCE_INFO>
                        <CLAIM_FILE_EXTENSION/> <!-- default: txt -->
                        <DATE_FORMAT/>   <!-- default: yyyyMMdd -->
                        <HAS_IMPLIED_DECIMAL/> <!-- default: False -->
                        <USE_DUMMY_CLAIM_LINE_NUMBER/> <!-- default: False -->
                    </SOURCE_INFO>
              
                    <DEFAULT_VALUES>
                        <SERVICE_TYPE/>
                    </DEFAULT_VALUES>
               
                    <FLAGS>
                        <CHECK_FOR_DUPLICATES/> <!-- default: True -->
                    </FLAGS>
                  
                </INSERT_CLAIM>
                */


            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;

            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;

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

            string useDummyClaimLineNumberStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_USE_DUMMY_CLAIM_LINE_NUMBER, false);
            if (!String.IsNullOrEmpty(useDummyClaimLineNumberStr))
            {
                useDummyClaimLineNumber = Convert.ToBoolean(useDummyClaimLineNumberStr);
            }
            #endregion read SOURCE_INFO params


            #region read DEFAULT_VALUES params
            if (String.IsNullOrEmpty(channel))
            {
                channel = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_SERVICE_TYPE, false);
            }
            #endregion read DEFAULT_VALUES params


            #region read FLAGS params

            string checkForDuplicatesStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_CHECK_FOR_DUPLICATES, false);
            if (!String.IsNullOrEmpty(checkForDuplicatesStr))
            {
                checkForDuplicateClaimFeed = Convert.ToBoolean(checkForDuplicatesStr);
            }

                      
            #endregion read FLAGS params

        }


        private void SetClaimFields(DataRow drClaim, string sourceFileName)
        {
            drClaim[CoreConstants.DBCOLUMN_STATUS] = ClaimConstants.CLAIM_P2PSTATUS_PENDING;

            drClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Today;

            drClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME] = sourceFileName;

            drClaim[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drClaim[CoreConstants.DBCOLUMN_CHANNEL] = channel;
            
            if (useDummyClaimLineNumber)
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_LINE_NUMBER] = ClaimConstants.CLAIM_DEFAULT_SERVICE_NUMBER;
            }

           
        }


     


        private void ApplyDecimalToAmountColumns(DataRow drClaim)
        {
            List<string> columnNames = new List<string>();
            columnNames.Add(CoreConstants.DBCOLUMN_AMT_APPROVED_BY_TPA);
            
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


        



        private static bool IsADuplicateClaimFile(IDataHandler dh, string sourceFileName, string tpaId)
        {
            bool isDuplicateClaimFile = false;
            DataTable dtFeed = dh.GetDataTable(SQLSource.GetFeedCountSql(sourceFileName, CoreConstants.FEED_TYPE_APPROVED_AMOUNT, tpaId));
            if (dtFeed != null && dtFeed.Rows.Count > 0)
            {
                int claimCount = Helper.GetIntValue(dtFeed.Rows[0], CoreConstants.DBCOLUMN_COUNT);
                if (claimCount > 0)
                {
                    isDuplicateClaimFile = true;
                }
            }
            return isDuplicateClaimFile;
        }


        
    }
}
