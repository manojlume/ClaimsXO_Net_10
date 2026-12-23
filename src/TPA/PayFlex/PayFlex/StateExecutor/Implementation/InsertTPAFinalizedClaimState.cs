using System;
using System.Data;
using System.IO;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.StateExecutor.Implementation;
using CXCCore;
using System.Collections.Generic;
using CXC.PayFlex.Utility;
using CXCCore.Utility.CustomException;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class InsertTPAFinalizedClaimState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertTPAFinalizedClaimState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        private string layoutFile = null;
        private string feedFileExtension = null;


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
                bool hasProcessedFile = false;
                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, feedFileExtension))
                {
                    hasProcessedFile = true;
                    string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
                    processedMsg = new StringBuilder("File: ").Append(sourceFileName);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);

                    try
                    {
                        if (ClaimHelper.IsADuplicateFinalizedClaimFile(dh, sourceFileName, tpaId))
                        {
                            throw new CXCCore.Utility.CustomException.CXCDuplicateFeedException(new CXCExceptionContext { FileNameWithPath = sourceFileNameWithPath });
                        }

                        if (FileIsEmpty(sourceFileNameWithPath))
                        {
                            InsertFeedRecord(dh, sourceFileNameWithPath);
                            continue;
                        }

                        #region read input Finalized claim file
                        DataTable dtFinalizedClaim = GetFinalizedData(dh, sourceFileNameWithPath, feedFileExtension, layoutFile);
                        #endregion read input Finalized claim file

                        if (dtFinalizedClaim != null && dtFinalizedClaim.Rows.Count > 0)
                        {
                            processedMsg = new StringBuilder("No. of rows in source file : ").Append(dtFinalizedClaim.Rows.Count);
                            Helper.LogAndOrWriteToConsole(log, processedMsg);

                            #region massage data before insert
                            foreach (DataRow drFinalizedClaim in dtFinalizedClaim.Rows)
                            {
                                MassageData(drFinalizedClaim, sourceFileName);
                            }
                            #endregion massage data before insert

                            #region insert to db
                            long insertCount = dh.InsertBulkData(dtFinalizedClaim);
                            processedMsg = new StringBuilder("No. of rows inserted in FinalizedClaim table = ").Append(insertCount);
                            Helper.LogAndOrWriteToConsole(log, processedMsg);
                            totalInsertCount = totalInsertCount + insertCount;
                            #endregion insert to db
                        }

                        InsertFeedRecord(dh, sourceFileName);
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
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" Did not find any feed to process.");
                    throw new FileNotFoundException(processedMsg.ToString());
                }
                else
                {
                    processedMsg = new StringBuilder("Total no. of rows inserted in FinalizedClaim table = ").Append(totalInsertCount);
                    Helper.LogAndOrWriteToConsole(log, processedMsg);
                }


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                insertStatus = -1;
            }

            return insertStatus;
        }





        protected virtual DataTable GetFinalizedData(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
            DataTable dtClaimFeed = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, null);

            dh.GetTableColumns(dtClaimFeed, mapType);

            DataTable dtClaim = DataModelHandler.MakeFinalizedClaimTable();
            dh.FillDataTable(dtClaimFeed, dtClaim);
            return dtClaim;
        }


        public override void InitFromConfig()
        {

            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;

            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            feedFileExtension = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(feedFileExtension))
            {
                feedFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                feedFileExtension = "*." + feedFileExtension;
            }


            #endregion read SOURCE_INFO params


        }

        private void FormatClaimNumber(DataRow drClaim)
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

        private void InsertFeedRecord(IDataHandler dh, string fileName)
        {
            IDictionary<int, IDictionary<string, object>> feedInfo = new Dictionary<int, IDictionary<string, object>>();
            IDictionary<string, object> tableRowData = new Dictionary<string, object>();

            tableRowData[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            tableRowData[CoreConstants.DBCOLUMN_CARRIER_ID] = "";
            tableRowData[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;
            tableRowData[CoreConstants.DBCOLUMN_TYPE] = CoreConstants.FEED_TYPE_TPA_FINALIZED_CLAIM;
            tableRowData[CoreConstants.DBCOLUMN_NAME] = fileName;

            feedInfo[0] = tableRowData;
            dh.InsertData("Feed", feedInfo);
        }


        private bool FileIsEmpty(string fileNameWithPath)
        {
            bool isEmpty = false;
            if (new FileInfo(fileNameWithPath).Length == 0)
            {

                StringBuilder processedMsg = new StringBuilder("File ").Append(fileNameWithPath).Append(" is empty. Ignoring this file.");
                log.Warn(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
                isEmpty = true;
                 
            }
            return isEmpty;
        }

        private void MassageData(DataRow drFinalizedClaim, string sourceFileName)
        {
            drFinalizedClaim[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drFinalizedClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;
            drFinalizedClaim[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME] = sourceFileName;
            FormatClaimNumber(drFinalizedClaim);
        }
    }
}
