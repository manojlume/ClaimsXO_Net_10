using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class InsertDebitCardTransactionState : LifeCycleStateExecutor
    {
        #region global variables

        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertDebitCardTransactionState));

        protected static readonly string FORMAT_SPECIFIER_GUID_NUMERIC = "D";

        protected string state = null;
        protected string tpaId = null;
        protected string mapType = null;
        protected string serviceType = null;
        protected string dateFormatInSourceFile = null;

        private string transactionFileExtension = null;
        private string layoutFileName = null;
        private bool hasImpliedDecimal = false;
        private bool hasTPATransactionId = true;
        private string ein = null;
        private bool checkForDuplicateTrans = true;
        private short zeroPrefixSSNFromLengthOnwards = 0;
        private IList<String> specialCharactersToBeRemovedInEmployerName = null;
        private IList<String> acronymsToBeRemovedInEmployerName = null; //includes acronymns and abbreviations
        private IList<String> retainAcronymsForEmployers = null;
        private string channel = null;
        #endregion


        protected override int Run()
        {

            int insertStatus = 0;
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

                string sourceFolder = Helper.GetLifeCycleEntryFolder(LifeCycle, Helper.FolderType.STAGING);
                bool hasProcessedFile = false;


                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, transactionFileExtension))
                {
                    hasProcessedFile = true;
                    string sourceFileName = Path.GetFileName(sourceFileNameWithPath);
                    processedMsg = new StringBuilder("File: ").Append(sourceFileName);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());

                    try
                    {
                        if (PayFlex_Helper.IsADuplicateTransactionFile(dh, sourceFileName))
                        {
                            throw new CXCDuplicateFeedException(new CXCExceptionContext { FileNameWithPath = sourceFileNameWithPath });
                        }

                        IDictionary<int, IDictionary<string, object>> tableData = new Dictionary<int, IDictionary<string, object>>();
                        IDictionary<string, object> tableRowData = new Dictionary<string, object>()
                        {
                            { CoreConstants.DBCOLUMN_TPA_ID, tpaId },
                            { CoreConstants.DBCOLUMN_CARRIER_ID, "" },
                            { CoreConstants.DBCOLUMN_CHANNEL , "" },
                            { CoreConstants.DBCOLUMN_EIN , ein },
                            { CoreConstants.DBCOLUMN_CROSSOVER_DATE, DateTime.Today },
                            { CoreConstants.DBCOLUMN_TYPE , CoreConstants.FEED_TYPE_TRANSACTION },
                            { CoreConstants.DBCOLUMN_NAME, sourceFileName }

                        };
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


                        DataTable dtTransaction = GetTransactions(dh, sourceFileNameWithPath, transactionFileExtension, layoutFileName);

                        MassageData(dtTransaction, sourceFileName);

                        #region insert to db
                        Helper.SecureData(dtTransaction);

                        long insertCount = dh.InsertBulkData(dtTransaction);
                        totalInsertCount += insertCount;

                        processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        #endregion insert to db

                        dh.InsertData("Feed", tableData);

                        MassageTransactionsAfterInsert(dh, tpaId);

                        #region check for duplicates

                        if (checkForDuplicateTrans)
                        {
                            CheckForDuplicates(dh, sourceFileName, tpaId);
                        }

                        #endregion check for duplicates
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
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any transaction file(s) to process. Waiting for transaction file...");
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
        

        protected virtual void CheckForDuplicates(IDataHandler dh, string sourceFileName, string tpaId)
        {
            PayFlex_Helper.FlagDuplicateTransaction(dh, sourceFileName, tpaId);
        }
     

        protected virtual DataTable GetTransactions(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {

            DataTable dtTransactionFeed = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, null);
            dh.GetTableColumns(dtTransactionFeed, mapType);

            DataTable dtTransaction = DataModelHandler.MakeDebitCardTransactionTable();
            dh.FillDataTable(dtTransactionFeed, dtTransaction, dateFormatInSourceFile);

            return dtTransaction;

        }


        protected virtual void MassageData(DataTable dtTransaction, string sourceFileName)
        {
            foreach (DataRow drTransaction in dtTransaction.Rows)
            {
                SetTransactionFields(drTransaction, sourceFileName);

                if (hasImpliedDecimal)
                {
                    ApplyDecimalToAmountColumns(drTransaction);
                }
                
                SetChannel(drTransaction);
                
                MassageProviderData(drTransaction);

                MassageData(drTransaction);

            }
        }


        protected virtual void SetTransactionFields(DataRow drTransaction, string sourceFileName)
        {
            drTransaction[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;
            drTransaction[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME] = sourceFileName;
            drTransaction[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drTransaction[CoreConstants.DBCOLUMN_IS_SUBSTANTIATED] = 0;

            drTransaction[CoreConstants.DBCOLUMN_PARTICIPANT_SSN] = Helper.CleanupSSN(drTransaction, CoreConstants.DBCOLUMN_PARTICIPANT_SSN, zeroPrefixSSNFromLengthOnwards);

            if (!hasTPATransactionId )
                drTransaction[CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID] = System.Guid.NewGuid().ToString(FORMAT_SPECIFIER_GUID_NUMERIC); //this returns a string of 32 characters wtih digits only

            //needed for Clarity
            string tpaTransactionStatus = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_TPA_STATUS);
            if (!String.IsNullOrEmpty(tpaTransactionStatus) && tpaTransactionStatus.Length > 20)
            {
                drTransaction[CoreConstants.DBCOLUMN_TPA_STATUS] = tpaTransactionStatus.Substring(0, 20);
            }

            CleanupEmployerName(drTransaction);

        }


        protected virtual void MassageData(DataRow drTransaction)
        {
            
        }

       
        protected virtual void MassageTransactionsAfterInsert(IDataHandler dh, string tpaId)
        {
        }


        private void MassageProviderData(DataRow drTransaction)
        {
            string providerName = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_PROVIDER_NAME);
            if (!String.IsNullOrEmpty(providerName))
            {
                providerName = providerName.Replace("\"", string.Empty);
                drTransaction[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
            }
        }


        private void SetChannel(DataRow drTransaction)
        {
            //precedence is read from StateParams if it is specified in StateParams, else massage the channelcode coming in the feed, else use the standard channel values from standard layout
            
            //Channel value from stateparam
            if (!String.IsNullOrEmpty(channel))
            {
                drTransaction[CoreConstants.DBCOLUMN_CHANNEL] = channel;
                return;
            }

            //Reading channelCode from feed
            string channelCode = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_CHANNEL_CODE);
            
            channelCode = channelCode?.ToUpper();

            //Use the standard channel values from standard layout
            if (String.IsNullOrEmpty(channelCode)) return;

            string channelInClaim = string.Empty;
            if (channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_VISION))
            {
                channelInClaim = ClaimConstants.CLAIM_SERVICE_TYPE_VISION;
            }
            if (channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_MEDICAL))
            {
                channelInClaim = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            }
            if (channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_DENTAL) || channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_ORTHODONTICS))
            {
                channelInClaim = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
            if (channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_PHARMA))
            {
                channelInClaim = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            if (channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_OVER_THE_COUNTER)
                || channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_DEPENDENT_CARE)
                || channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_DEDUCTIBLE)
                || channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_PREMIUM)
                || channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_OTHER_HEALTH_CARE)
                || channelCode.Equals(PayFlex_Constants.TRANSACTION_INDICATOR_FOR_CHANNEL_PREVENTITIVE_CARE))
            {
                channelInClaim = ClaimConstants.CLAIM_SERVICE_TYPE_OTHERS;
            }
            drTransaction[CoreConstants.DBCOLUMN_CHANNEL] = channelInClaim;

        }


        private void ApplyDecimalToAmountColumns(DataRow drTransaction)
        {

            List<string> columnNames = new List<string>()
            {
                CoreConstants.DBCOLUMN_AMOUNT
            };
            

            double value;
            foreach (string columnName in columnNames)
            {
                if (drTransaction[columnName] != DBNull.Value)
                {
                    value = Convert.ToDouble(drTransaction[columnName]);
                    if (value != 0)
                    {
                        drTransaction[columnName] = value / 100;
                    }

                }
            }

        }
         

        private void CleanupEmployerName(DataRow drTransaction)
        {
            string employerName = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_EMPLOYER_NAME);
            employerName = Helper.RemoveSubstringsFromString(specialCharactersToBeRemovedInEmployerName, employerName);
            if (retainAcronymsForEmployers == null || !retainAcronymsForEmployers.Contains(employerName, StringComparer.CurrentCultureIgnoreCase))
            {
                employerName = Helper.RemoveSubstringsFromString(acronymsToBeRemovedInEmployerName, employerName, true);
            }
            drTransaction[CoreConstants.DBCOLUMN_EMPLOYER_NAME] = employerName;
        }


        public override void InitFromConfig()
        {

            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            layoutFileName = this.LifeCycle.ConfigFile;
            ein = this.LifeCycle.EIN;

            #region read SOURCE_INFO params
            transactionFileExtension = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(transactionFileExtension))
            {
                transactionFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                transactionFileExtension = "*." + transactionFileExtension;
            }
            string hasImpliedDecimalStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_HAS_IMPLIED_DECIMAL, false);
            if (!String.IsNullOrEmpty(hasImpliedDecimalStr))
            {
                hasImpliedDecimal = Convert.ToBoolean(hasImpliedDecimalStr);
            }

            dateFormatInSourceFile = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_DATE_FORMAT, false);
    
            string hasTPATransactionIdStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO),PayFlex_Constants.CONFIG_PARAM_HAS_TPA_TRANSACTION_ID, false);
            if (!String.IsNullOrEmpty(hasTPATransactionIdStr))
            {
                hasTPATransactionId  = Convert.ToBoolean(hasTPATransactionIdStr);
            }
            #endregion read SOURCE_INFO params

            #region read DEFAULT_VALUES params
            channel = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_DEFAULT_VALUES), PayFlex_Constants.CONFIG_PARAM_CHANNEL, false);

            #endregion read DEFAULT_VALUES params


            #region read FLAGS params

            string checkForDuplicatesStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_CHECK_FOR_DUPLICATES, false);
            if (!String.IsNullOrEmpty(checkForDuplicatesStr))
            {
                checkForDuplicateTrans = Convert.ToBoolean(checkForDuplicatesStr);
            }

            string zeroPrefixSSNFromLengthOnwardsStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_ZERO_PREFIX_SSN_FROM_LENGTH_ONWARDS, false);
            if (!String.IsNullOrEmpty(zeroPrefixSSNFromLengthOnwardsStr))
            {
                zeroPrefixSSNFromLengthOnwards = Convert.ToInt16(zeroPrefixSSNFromLengthOnwardsStr);
            }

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
