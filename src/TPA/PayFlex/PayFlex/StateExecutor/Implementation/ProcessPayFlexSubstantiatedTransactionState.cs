using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class ProcessPayFlexSubstantiatedTransactionState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ProcessPayFlexSubstantiatedTransactionState));
        protected string state = null;
        protected string tpaId = null;
        protected string carrierId = null;
        private string substantiationFileExtension = null;
        private string layoutFileName = null;

        protected override int Run()
        {
            int insertStatus = 0;
            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                string sourceFolder = Helper.GetLifeCycleEntryFolder(LifeCycle, Helper.FolderType.STAGING);
                bool hasProcessedFile = false;

                foreach (string sourceFile in Directory.EnumerateFiles(sourceFolder, substantiationFileExtension))
                {
                    hasProcessedFile = true;
                    string sourceFileName = Path.GetFileName(sourceFile);

                    processedMsg = new StringBuilder("File: ").Append(sourceFileName);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());


                    IDictionary<int, IDictionary<string, object>> feedInfo = new Dictionary<int, IDictionary<string, object>>();
                    IDictionary<string, object> tableRowData = new Dictionary<string, object>();

                    tableRowData[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                    tableRowData[CoreConstants.DBCOLUMN_CARRIER_ID] = "";
                    tableRowData[CoreConstants.DBCOLUMN_CHANNEL] = "";
                    tableRowData[CoreConstants.DBCOLUMN_EIN] = "";
                    tableRowData[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;
                    tableRowData[CoreConstants.DBCOLUMN_TYPE] = CoreConstants.FEED_TYPE_TPA_FINALIZED_TRANSACTION;
                    tableRowData[CoreConstants.DBCOLUMN_NAME] = sourceFileName;
                    feedInfo[0] = tableRowData;


                    #region read input Substantiation file

                    DataTable dtSubstantiation = Helper.ConvertClaimToDataTable(sourceFile, substantiationFileExtension, layoutFileName, tpaId, carrierId);
                    processedMsg = new StringBuilder("No. of rows: ").Append(dtSubstantiation.Rows.Count);
                    log.Info(processedMsg.ToString());

                    int totalUpdatedRecordCountForTpaSubstant = 0;
                    int totalUpdatedRecordCountForDeletedSubstantiatedTransaction = 0;
                    int tpaSubstantiatedTxnCounter = 0;

                    foreach (DataRow drSubstantiation in dtSubstantiation.Rows)
                    {
                        tpaSubstantiatedTxnCounter++;
                        string transactionId = Helper.GetStringValue(drSubstantiation, PayFlex_Constants.COLUMN_TRANSACTION_ID);

                        int updatedRecordCountForTpaSubstant = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForTPASubstantTransactions(LifeCycle.TPAId, transactionId));
                        processedMsg = new StringBuilder("Updated ").Append(updatedRecordCountForTpaSubstant).Append(" rows in DebitCardTransaction table for Transaction Id ").Append(transactionId);
                        log.Debug(processedMsg.ToString());
                        totalUpdatedRecordCountForTpaSubstant = totalUpdatedRecordCountForTpaSubstant + updatedRecordCountForTpaSubstant;

                        int updatedRecordCountForDeletedSubstantiatedTransaction = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcesseSqlForDeletedSubstantiatedTransaction(LifeCycle.TPAId, transactionId));
                        processedMsg = new StringBuilder("Updated ").Append(updatedRecordCountForDeletedSubstantiatedTransaction).Append(" rows in SubstantiatedTransactions table for Transaction Id ").Append(transactionId);
                        log.Debug(processedMsg.ToString());
                        totalUpdatedRecordCountForDeletedSubstantiatedTransaction = totalUpdatedRecordCountForDeletedSubstantiatedTransaction + updatedRecordCountForDeletedSubstantiatedTransaction;

                        if ((tpaSubstantiatedTxnCounter % 1000) == 0)
                        {
                            processedMsg = new StringBuilder("Updated based on ").Append(tpaSubstantiatedTxnCounter).Append(" TPA Substantiated Transactions so far...");
                            log.Info(processedMsg.ToString());
                        }

                    }

                    processedMsg = new StringBuilder("Completed updating based on all ").Append(tpaSubstantiatedTxnCounter).Append(" TPA Substantiated Transactions");
                    log.Info(processedMsg.ToString());

                    processedMsg = new StringBuilder("Set Processed to ").Append(PayFlex_Constants.TRANSACTION_STATUS_TPA_SUBSTANTIATED).Append(" for ").Append(totalUpdatedRecordCountForTpaSubstant).Append(" transactions.");
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);

                    processedMsg = new StringBuilder("Set IsDeleted to 1").Append(" for ").Append(totalUpdatedRecordCountForDeletedSubstantiatedTransaction).Append(" Substantiated transactions.");
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);

                    #endregion read input Substantiation file


                    dh.InsertData("Feed", feedInfo);
                }

                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any Substantiation file(s) to process. Waiting for Substantiation file...");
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
            tpaId = this.LifeCycle.TPAId;
            layoutFileName = this.LifeCycle.ConfigFile;
            state = this.LifeCycle.State;

            #region read SOURCE_INFO params
            substantiationFileExtension = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), PayFlex_Constants.CONFIG_PARAM_SUBSTANTIATION_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(substantiationFileExtension))
            {
                substantiationFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                substantiationFileExtension = "*." + substantiationFileExtension;
            }

            #endregion read SOURCE_INFO params

        }
    }
}