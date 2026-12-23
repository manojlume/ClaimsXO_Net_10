using System;
using System.Data;
using System.IO;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    class InsertProviderState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertProviderState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        private string layoutFileName = null;
        private string providerFileExtension = null;
        private string dateFormatInSourceFile = null;
        private string targetSystem = null;

        protected override int Run()
        {

            int insertStatus = 0;
            long totalInsertCount = 0;
            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;

            try
            {

                tpaId = this.LifeCycle.TPAId;
                carrierId = this.LifeCycle.CarrierId;
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                #endregion validate inputs


                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
               
                bool hasProcessedFile = false;


                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, providerFileExtension))
                {
                    try
                    {
                        hasProcessedFile = true;

                        DataTable dtProviderMasterFeed = Helper.ConvertClaimToDataTable(sourceFileNameWithPath, providerFileExtension, layoutFileName, tpaId, carrierId);
                        dh.GetTableColumns(dtProviderMasterFeed, mapType);

                        DataTable dtProviderMaster = DataModelHandler.MakeProviderMasterTable();

                        dh.FillDataTable(dtProviderMasterFeed, dtProviderMaster, dateFormatInSourceFile);
                        string taxid = string.Empty;
                        foreach (DataRow drProviderMaster in dtProviderMaster.Rows)
                        {
                            drProviderMaster[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                            drProviderMaster[CoreConstants.DBCOLUMN_CREATED_DATE] = DateTime.Now;
                            drProviderMaster[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE] = DateTime.Now;
                            taxid = Convert.ToString(drProviderMaster[CoreConstants.DBCOLUMN_TAX_ID]);
                            if (String.IsNullOrEmpty(taxid))
                            {
                                drProviderMaster[CoreConstants.DBCOLUMN_STATUS] = CoreConstants.PROVIDER_STATUS_NOTAX_ID;
                            }
                            else
                            {
                                drProviderMaster[CoreConstants.DBCOLUMN_STATUS] = CoreConstants.PROVIDER_STATUS_EXISTING;

                            }

                        }

                        #region insert to db
                        Helper.SecureData(dtProviderMaster);
                        long insertCount = dh.InsertBulkData(dtProviderMaster);
                        totalInsertCount = totalInsertCount + insertCount;

                        processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());

                        #endregion insert to db

                    } 
                    catch (CXCClientException ex)
                    {
                        ex.ExceptionContext.FileNameWithPath = sourceFileNameWithPath;
                        Helper.TakeActionOnClientException(log, ex, this.LifeCycle);
                        insertStatus = -1;
                    }
                }

                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any providermaster file(s) to process. Waiting for providerMaster file...");
                    throw new FileNotFoundException(processedMsg.ToString());
                }
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                insertStatus = -1;
            }

            return insertStatus;
        }



        public override void InitFromConfig()
        {

            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
            layoutFileName = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            providerFileExtension = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(providerFileExtension))
            {
                providerFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                providerFileExtension = "*." + providerFileExtension;
            }
            dateFormatInSourceFile = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_DATE_FORMAT, false);
            if (String.IsNullOrEmpty(dateFormatInSourceFile))
            {
                dateFormatInSourceFile = CoreConstants.DATE_FORMAT_YEAR_FIRST;
            }
            #endregion read SOURCE_INFO params


            #region read DEFAULT_VALUES params
            targetSystem = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_TARGET_SYSTEM, false);

            #endregion read DEFAULT_VALUES params


        }

    }
}
