using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

namespace CXCCore.StateExecutor.Implementation
{
    public class InsertFilterState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertFilterState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;

        private string layoutFile = null;

        private string srcFileExtension = null;

        protected string filterType = null;
        protected string dateFormatInSourceFile = null;

        private short zeroPrefixSSNFromLengthOnwards=0;


        protected override int Run()
        {

            int returnStatus = 0;
            long totalInsertCount = 0;
            StringBuilder processedMsg;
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
                bool hasProcessedFile = false;


                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, srcFileExtension))
                {
                    hasProcessedFile = true;
                    string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);

                    try
                    { 

                        if (ClaimHelper.IsADuplicateFeed(dh, CoreConstants.FEED_TYPE_ELIGIBILITY, sourceFileName, tpaId))
                        {
                            throw new CXCCore.Utility.CustomException.CXCDuplicateFeedException(new CXCExceptionContext { FileNameWithPath = sourceFileNameWithPath });
                        }


                        #region read input  file
                        DataTable dtFeed = Helper.ConvertFeedToDataTable(sourceFileNameWithPath, srcFileExtension, layoutFile, tpaId, null);
                    
                        dh.GetTableColumns(dtFeed, mapType);

                        DataTable dtEligibilityFilter = DataModelHandler.MakeEligibilityTable();
                        dh.FillDataTable(dtFeed, dtEligibilityFilter, dateFormatInSourceFile);
                        #endregion read input  file


                        #region Massasge Data

                        foreach (DataRow drEligibilityFilter in dtEligibilityFilter.Rows)
                        {
                            MassageData(drEligibilityFilter, sourceFileName);
                        }

                        MassageFiltersBeforeInsert(dh, dtEligibilityFilter);

                        #endregion Massasge Data


                        #region insert to db
                        Helper.SecureData(dtEligibilityFilter);

                        long insertCount = dh.InsertBulkData(dtEligibilityFilter);
                        totalInsertCount += insertCount;

                        processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        #endregion insert to db

                        InsertFeedRecord(dh, sourceFileName); //Note: This is a virtual method

                        MassageFilterAfterInsert(dh, tpaId, filterType);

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
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any feed to process.");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    throw new FileNotFoundException(processedMsg.ToString());
                }
                else
                {
                    processedMsg = new StringBuilder("Total no. of rows inserted =").Append(totalInsertCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                }

                
            }

            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                returnStatus = -1;
            }
            return returnStatus;
        }


     

        protected virtual void MassageFilterBeforeInsert(DataRow drFilter)
        {
        }

        protected virtual void MassageFiltersBeforeInsert(IDataHandler dh, DataTable dtClaim)
        {
        }

        protected virtual void MassageFilterAfterInsert(IDataHandler dh, string tpaId, string filterType)
        {
        }

        protected virtual void InsertFeedRecord(IDataHandler dh, string sourceFileName)
        {
        }
       
        private void MassageData(DataRow drEligibilityFilter, string sourceFileName)
        {
            drEligibilityFilter[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME] = sourceFileName;
            drEligibilityFilter[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;

            drEligibilityFilter[CoreConstants.DBCOLUMN_IS_STATIC] = ClaimConstants.IS_STATIC_NO;
            drEligibilityFilter[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE] = DateTime.Now;

            drEligibilityFilter[CoreConstants.DBCOLUMN_FILTER_TYPE] = filterType;

          
            MassageFilterBeforeInsert(drEligibilityFilter);

            drEligibilityFilter[CoreConstants.DBCOLUMN_SUBSCRIBER_SSN] = Helper.CleanupSSN(drEligibilityFilter, CoreConstants.DBCOLUMN_SUBSCRIBER_SSN, zeroPrefixSSNFromLengthOnwards);
            drEligibilityFilter[CoreConstants.DBCOLUMN_MEMBER_SSN] = Helper.CleanupSSN(drEligibilityFilter, CoreConstants.DBCOLUMN_MEMBER_SSN, zeroPrefixSSNFromLengthOnwards);

        }
 

       


        public override void InitFromConfig()
        {

            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            srcFileExtension = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(srcFileExtension))
            {
                srcFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                srcFileExtension = "*." + srcFileExtension;
            }


            dateFormatInSourceFile = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_DATE_FORMAT, false);
            filterType = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_DATA_TYPE, false);
            #endregion read SOURCE_INFO params


            #region read FLAGS params
            string zeroPrefixSSNFromLengthOnwardsStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_ZERO_PREFIX_SSN_FROM_LENGTH_ONWARDS, false);
            if (!String.IsNullOrEmpty(zeroPrefixSSNFromLengthOnwardsStr))
            {
                zeroPrefixSSNFromLengthOnwards = Convert.ToInt16(zeroPrefixSSNFromLengthOnwardsStr);
            }

            #endregion read FLAGS params

        }


       
    }
}
