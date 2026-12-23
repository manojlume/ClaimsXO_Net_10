using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using CXCSecurity.Source.Implementation;
using log4net;
using System;
using System.Data;
using System.IO;
using System.Text;


namespace CXC.ABG.StateExecutor.Implementation
{
    class InsertEmployerPlanState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertEmployerPlanState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        private string layoutFileName = null;

        private string clientFileExtension = null;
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

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                #endregion validate inputs


                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
                Security cxcSecurity = new Security();
                bool hasProcessedFile = false;


                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, clientFileExtension))
                {
                    hasProcessedFile = true;
                    string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);

                    try
                    {
                        DataTable dtClientFeed = Helper.ConvertClaimToDataTable(sourceFileNameWithPath, clientFileExtension, layoutFileName, tpaId, carrierId);
                        dh.GetTableColumns(dtClientFeed, mapType);
                        DataTable dtClient = DataModelHandler.MakeClientTable();
                        long numberOfRowsAdded = dh.FillDataTable(dtClientFeed, dtClient, dateFormatInSourceFile);

                        foreach (DataRow drClient in dtClient.Rows)
                        {
                            drClient[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                            drClient[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
                            drClient[CoreConstants.DBCOLUMN_TARGET_SYSTEM] = targetSystem;                      

                        }

                        #region insert to db
                        Helper.SecureData(dtClient);

                        long insertCount = dh.InsertBulkData(dtClient);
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
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any EmployerPlan file  to process. Waiting for EmployerPlan file...");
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

            /*
               <INSERT_CLIENT>
                 <SOURCE_INFO>
                    <CLAIM_FILE_EXTENSION/> <!-- default: txt -->
                    <DATE_FORMAT/>   <!-- default: yyyyMMdd -->
                 </SOURCE_INFO>
              
                <DEFAULT_VALUES>
                    <TARGET_SYSTEM/>
                </DEFAULT_VALUES>

               </INSERT_CLIENT>
            */


            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
            layoutFileName = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            clientFileExtension = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(clientFileExtension))
            {
                clientFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                clientFileExtension = "*." + clientFileExtension;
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

        protected virtual void SetPayTheProvider(DataRow drClient)
        {
            string payTheProvider = CoreConstants.CLIENT_INDICATOR_IN_DB_FOR_PAYTHEPROVIDER_NO;
            string payTheProviderStr = Helper.GetStringValue(drClient, CoreConstants.DBCOLUMN_PAY_THE_PROVIDER);
            if (!String.IsNullOrEmpty(payTheProviderStr))
            {
                payTheProviderStr = payTheProviderStr.Trim().ToUpper();

                if (payTheProviderStr.Equals(CoreConstants.CLIENT_INDICATOR_FOR_PAYTHEPROVIDER_YES) || payTheProviderStr.Equals(CoreConstants.CLIENT_INDICATOR_IN_DB_FOR_PAYTHEPROVIDER_YES))
                {
                    payTheProvider = CoreConstants.CLIENT_INDICATOR_IN_DB_FOR_PAYTHEPROVIDER_YES;
                }
            }
            drClient[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = payTheProvider;
        }
    }
}
