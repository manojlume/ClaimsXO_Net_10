using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using CXCSecurity.Source.Implementation;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;


namespace CXCCore.StateExecutor.Implementation
{
    public class InsertClientState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertClientState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        private string layoutFileName = null;

        private string clientFileExtension = null;
        private string dateFormatInSourceFile = null;

        //private string targetSystem = null;
        private IList<String> specialCharactersToBeRemovedInEmployerName = null;
        private IList<String> acronymsToBeRemovedInEmployerName = null; //includes acronymns and abbreviations
        private IList<String> retainAcronymsForEmployers = null;
        IList<String> listOfMockAccountTypesToDiscard = null;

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
                            //drClient[CoreConstants.DBCOLUMN_TARGET_SYSTEM] = targetSystem;
                            if (!String.IsNullOrEmpty(carrierId))
                                drClient[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;

                            CleanupEmployerName(drClient);
                            SetPayTheProvider(drClient);
                            MassageClientBeforeInsert(drClient);

                        }

                        DiscardMockAccounts(dtClient);
                        MassageClientsBeforeInsert(dh, dtClient);

                        #region insert to db
                        Helper.SecureData(dtClient);

                        long insertCount = dh.InsertBulkData(dtClient);
                        totalInsertCount = totalInsertCount + insertCount;

                        processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        #endregion insert to db

                        MassageClientAfterInsert(dh, tpaId);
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
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any client file(s) to process. Waiting for client file...");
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
        
       
        protected virtual void MassageClientBeforeInsert(DataRow drClient)
        {
        }

        protected virtual void MassageClientsBeforeInsert(IDataHandler dh, DataTable dtClient)
        {

        }

        protected virtual void MassageClientAfterInsert(IDataHandler dh, string tpaId)
        {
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


        private void CleanupEmployerName(DataRow drClient)
        {
            string employerName = Helper.GetStringValue(drClient, CoreConstants.DBCOLUMN_NAME);
            employerName = Helper.RemoveSubstringsFromString(specialCharactersToBeRemovedInEmployerName, employerName);
            if (retainAcronymsForEmployers == null || !retainAcronymsForEmployers.Contains(employerName, StringComparer.CurrentCultureIgnoreCase))
            {
                employerName = Helper.RemoveSubstringsFromString(acronymsToBeRemovedInEmployerName, employerName, true);
            }
            drClient[CoreConstants.DBCOLUMN_NAME] = employerName;
        }


        private void DiscardMockAccounts(DataTable dtClient)
        {
            if (listOfMockAccountTypesToDiscard != null && listOfMockAccountTypesToDiscard.Count > 0)
            {
                log.Info(String.Concat("No. of Client rows before discarding mock accounts: ", dtClient.Rows.Count));
                for (int i = dtClient.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow dr = dtClient.Rows[i];
                    string accountType = Helper.GetStringValue(dr, CoreConstants.DBCOLUMN_ACCOUNT);
                    if (listOfMockAccountTypesToDiscard.Contains(accountType))
                        dr.Delete();
                }
                dtClient.AcceptChanges();
                log.Info(String.Concat("No. of Client rows after discarding mock accounts: ", dtClient.Rows.Count));
            }
        }


        public override void InitFromConfig()
        {

            /*
               <INSERT_CLIENT>
                 <SOURCE_INFO>
                    <CLAIM_FILE_EXTENSION/> <!-- default: txt -->
                    <DATE_FORMAT/>   <!-- default: yyyyMMdd -->
                    <MOCK_ACCOUNT_TYPES/> 
                 </SOURCE_INFO>
              
                <DEFAULT_VALUES>
                    <TARGET_SYSTEM/>
                </DEFAULT_VALUES>
              
              <FLAGS>
                  <REMOVE_SPECIAL_CHARS_IN_EMPLOYER_NAME/>
                  <REMOVE_ACRONYMS_IN_EMPLOYER_NAME/>
                  <RETAIN_ACRONYMS_FOR_EMPLOYERS/>
              </FLAGS>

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

            string listOfMockAccountTypesToDiscardStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_MOCK_ACCOUNT_TYPES, false);
            if (!String.IsNullOrEmpty(listOfMockAccountTypesToDiscardStr))
            {
                listOfMockAccountTypesToDiscard = Helper.ConvertDelimitedStringToList(listOfMockAccountTypesToDiscardStr);
            }
            #endregion read SOURCE_INFO params


            //#region read DEFAULT_VALUES params
            //targetSystem = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), CoreConstants.CONFIG_PARAM_TARGET_SYSTEM, false);

            //#endregion read DEFAULT_VALUES params


            #region read FLAGS params
            string specialCharactersToBeRemovedInEmployerNameStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_REMOVE_SPECIAL_CHARS_IN_EMPLOYER_NAME, false);
            if (!String.IsNullOrEmpty(specialCharactersToBeRemovedInEmployerNameStr))
            {
                specialCharactersToBeRemovedInEmployerName = new List<String>();
                ((List<String>)specialCharactersToBeRemovedInEmployerName).AddRange(specialCharactersToBeRemovedInEmployerNameStr.Select(c => c.ToString())); ;
            }

            string acronymsToBeRemovedInEmployerNameStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_REMOVE_ACRONYMS_IN_EMPLOYER_NAME, false);
            if (!String.IsNullOrEmpty(acronymsToBeRemovedInEmployerNameStr))
            {
                acronymsToBeRemovedInEmployerName = Helper.ConvertDelimitedStringToList(acronymsToBeRemovedInEmployerNameStr);
            }

            //should be a comma separated list of employer names without special characters comma and dot
            string retainAcronymsForEmployersStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_RETAIN_ACRONYMS_FOR_EMPLOYERS, false);
            if (!String.IsNullOrEmpty(retainAcronymsForEmployersStr))
            {
                retainAcronymsForEmployers = Helper.ConvertDelimitedStringToList(retainAcronymsForEmployersStr);
            }
            
             #endregion read FLAGS params



           
        }

    }
}
