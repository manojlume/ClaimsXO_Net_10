using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using CXCDataAccess.Source.Implementation;
using CXCDataAccess.Source.Interface;
using CXCNotifier.Source.Interface;
using CXCSubstantiationDataExtractor.Utility;
using CXCSubstantiationDataExtractor.ExtractPrograms;
using CXCSubstantiationDataExtractor;
using System.Configuration;
using log4net;
using log4net.Config;
using System.IO;
using CXCNotifier.Source.Implementation;
using System.Collections.Specialized;
using CXCSubstantiationDataExtractor.Utility.CustomException;


namespace CXCSubstantiationDataExtractor
{


    public static class DataExtract
    {


        private static readonly ILog log = LogManager.GetLogger(typeof(DataExtract));
        private static readonly string AUDIT_REPORT_EMAIL_SUBJECT = "AUDITREPORTDATE TPAID DBExtract Audit Report :  ";
        private static readonly ConfigurationHelper configurationHelper;

        static DataExtract()
        {
            configurationHelper = new Startup().ConfigurationHelper;
        }


        static int Main(string[] args)
        {
            
            int result = 0;
            string msg;
            string tpaId;

            InitLogger();
 

            if (args != null && args.Length > 0)
            {
                tpaId = args[0];
                try
                {
                    System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                    msg = String.Concat("\n Initiating Data Extract for TPA: ", tpaId);
                    Helper.AddMessageToLog(log, msg);

                    DBDataAccessor sourceDBDataAccessor = GetSourceDataAccessor();
                    DBDataAccessor targetDBDataAccessor = GetTargetDataAccessor();
                    DateTime? lastCompleteExtractDateTime = GetLastCompleteExtractDateTime(targetDBDataAccessor, tpaId);

                    DataTable dtTargetOperationState = GetWorkflowState(targetDBDataAccessor, tpaId);
                    if (dtTargetOperationState == null || dtTargetOperationState.Rows.Count == 0)
                    {
                        Helper.AddMessageToLog(log, "MetaData needs to be inserted in WorkflowState table in target database.Run the Process after inserting the same.", isErrorMsg: true);
                        result = -1;
                    }
                    else
                    { 
                        InitiateDataExtract(sourceDBDataAccessor, targetDBDataAccessor, dtTargetOperationState, lastCompleteExtractDateTime, tpaId);                        
                    }
                    watch.Stop();
                    long elapsedMs = watch.ElapsedMilliseconds;
                    Helper.AddMessageToLog(log, "Total Time taken for Process in Minutes: " + TimeSpan.FromMilliseconds(elapsedMs).TotalMinutes);

                }
                catch (Exception ex)
                {
                    StringBuilder errorMsg = new StringBuilder("Error in ").Append(ex.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                    if (ex.InnerException != null)
                    {
                        errorMsg = errorMsg.Append("\r\n").Append(ex.InnerException.GetType().Name).Append(".\r\n").Append(ex.InnerException.Message).Append("\r\n").Append(ex.InnerException.StackTrace);
                    }

                    if (ex is CXCException && ((CXCException)ex).ExceptionContext != null)
                    {
                        errorMsg = errorMsg.Append("\r\n").Append(((CXCException)ex).ExceptionContext.ToString());                        
                    }

                    Helper.AddMessageToLog(log, errorMsg.ToString(), isErrorMsg: true);
                    Helper.SendEmailAlertForException(configurationHelper, errorMsg.ToString(), tpaId);
                    result = -1;
                }
            }
            else
            {
                Helper.AddMessageToLog(log, "TPAId needs to be provided as command line argument to initiate Data Extract.", isErrorMsg: true);
                result = -1;
            } 

           if (result == -1)
           {
               return 1;
           }
           else
           {
               return 0;
           }
             
        }

        private static void InitiateDataExtract(DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, DataTable dtTargetOperationState, DateTime? lastCompleteExtractDateTime, string tpaId)
        {
            bool dataNeedsToBeExtracted = IsDataExtractRequired(targetDBDataAccessor, lastCompleteExtractDateTime, tpaId);

            if (dataNeedsToBeExtracted)
            {
                PerformPreExtractSteps(targetDBDataAccessor);
                ExtractData(sourceDBDataAccessor, targetDBDataAccessor, dtTargetOperationState, tpaId, lastCompleteExtractDateTime);
                UpdateExtractStatusOnCompletion(targetDBDataAccessor);
                GenerateAuditReport(sourceDBDataAccessor, targetDBDataAccessor, tpaId);
                PerformPostExtractSteps(targetDBDataAccessor);
                Helper.AddMessageToLog(log, "Data Extract Completed Successfully!");
            }
            else
            {
                Helper.AddMessageToLog(log, "DataExtract is not being run since no Substantiation file has been generated at source successfully since last run");              
                throw new CXCMissingCXCSubstantiationFile();
            }

        }


        private static bool IsDataExtractRequired(DBDataAccessor targetDBDataAccessor, DateTime? lastCompleteExtractDateTime, string tpaId)
        {
            if (lastCompleteExtractDateTime == null)
            {
                return true;
            }
            else
            {
                string lastCompleteExtractDateTimeStr = Helper.ConvertToString(lastCompleteExtractDateTime);

                //We need to run the DataExtract only when the latest Substantiation Process was successfull and we have relevant entries in OperationStateData table in target for that.
                //For ensuring this,we can check if there has been a 'CXC Substantion File successfully generated' entry in target OperationStateData table since last data extract run.This table is populated manually before the extract is run so it should have that entry.
                //This can be done by checking if there is an entry in target operationStateData table for Operation name as 'Generate CXC Substantiation File' and state as "Completed for records inserted after last dataExtract run.

                DataTable dtTargetOperationStateRecordsForSuccessfullyGeneratedSubstantiationFile = GetDataTable(targetDBDataAccessor, SQLSource.GetTargetOperationStateRecordInsertedAfterLastDataExtractRun(tpaId, Constants.CXC_SUBSTANTIATION_FILE_GEN_OPERATION_NAME, lastCompleteExtractDateTimeStr, Constants.OPERATION_STATE_COMPLETED));
                if (dtTargetOperationStateRecordsForSuccessfullyGeneratedSubstantiationFile != null && dtTargetOperationStateRecordsForSuccessfullyGeneratedSubstantiationFile.Rows.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static void PerformPreExtractSteps(DBDataAccessor targetDBDataAccessor)
        {
            //Get the configuration ( to delete indexes on target db or not)
            bool deleteTargetDBIndexes = Convert.ToBoolean(configurationHelper.GetValue(Constants.CONFIG_DELETE_TARGET_DB_INDEXES));

            if (deleteTargetDBIndexes)
            {
                string fileName = configurationHelper.GetValue(Constants.CONFIG_DELETE_TARGET_INDEXES_SCRIPT_FILE_NAME);
                ManageIndexes(targetDBDataAccessor, fileName);
            }
        }


        private static void PerformPostExtractSteps(DBDataAccessor targetDBDataAccessor)
        {
            //Get the configuration ( to create indexes on target db or not)
            bool createTargetDBIndexes = Convert.ToBoolean(configurationHelper.GetValue(Constants.CONFIG_CREATE_TARGET_DB_INDEXES));

            if (createTargetDBIndexes)
            {
                string fileName = configurationHelper.GetValue(Constants.CONFIG_CREATE_TARGET_INDEXES_SCRIPT_FILE_NAME);
                ManageIndexes(targetDBDataAccessor, fileName);
            }

            UpdateStats(targetDBDataAccessor);
        }


        private static DBDataAccessor GetSourceDataAccessor()
        {
            string sourceConnectionString = configurationHelper.GetValue("ConnectionStrings", "sourceConnectionString");

            short commandTimeOut = Convert.ToInt16(configurationHelper.GetValue("commandTimeOut"));

            DBDataAccessor sourceDBDataAccessor = new DBDataAccessor(sourceConnectionString, commandTimeOut);
            return sourceDBDataAccessor;
        }


        private static DBDataAccessor GetTargetDataAccessor()
        {

            string targetConnectionString = configurationHelper.GetValue("ConnectionStrings", "targetConnectionString");

            short commandTimeOut = Convert.ToInt16(configurationHelper.GetValue("commandTimeOut"));

            DBDataAccessor targetDBDataAccessor = new DBDataAccessor(targetConnectionString, commandTimeOut);
            return targetDBDataAccessor;
        }

        private static void GenerateAuditReport(DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, string tpaId)
        {
            long sourceClaimCount;
            long sourceFeedCount;
            long sourceTransactionsCount;
            long sourceSubstantiatedTransactionsClaimCount;
            long sourceEmployerReportCount = 0;
            long sourceEmployerMatchingReportCount = 0;

            long targetClaimCount;
            long targetFeedCount;
            long targetTransactionsCount;
            long targetSubstantiatedTransactionsClaimCount;
            long targetEmployerReportCount;
            long targetEmployerMatchingReportCount;


            IList<KeyValuePair<string, long>> sourceStatistics = new List<KeyValuePair<string, long>>();
            IList<KeyValuePair<string, long>> targetStatistics = new List<KeyValuePair<string, long>>();

            Helper.AddMessageToLog(log,"Generating Audit Report..");

            #region Fetch Source stats
            DataTable dtSourceClaimsCount = GetDataTable(sourceDBDataAccessor, SQLSource.GetClaimCountForAudit(tpaId, forSourceDB: true));
            DataTable dtSourceTransactionsCount = GetDataTable(sourceDBDataAccessor, SQLSource.GetTransactionsCountForAudit(tpaId, forSourceDB: true));
            DataTable dtSourceSubstantiatedTransactionCount = GetDataTable(sourceDBDataAccessor, SQLSource.GetSubstantiatedTransactionsCountForAudit(tpaId, forSourceDB: true));
            DataTable dtSourceFeedsCount = GetDataTable(sourceDBDataAccessor, SQLSource.GetFeedsCountForAudit(tpaId, forSourceDB: true));
            DataTable dtSourceEmployerReportCount = GetDataTable(sourceDBDataAccessor, SQLSource.GetSourceEmployerReportCountForAudit(tpaId));
            DataTable dtSourceEmployerMatchingReportCount = GetDataTable(sourceDBDataAccessor, SQLSource.GetSourceEmployerMatchingReportCountForAudit(tpaId));
            #endregion
            sourceClaimCount = Helper.GetCount(dtSourceClaimsCount);
            sourceTransactionsCount = Helper.GetCount(dtSourceTransactionsCount);
            sourceSubstantiatedTransactionsClaimCount = Helper.GetCount(dtSourceSubstantiatedTransactionCount);
            sourceFeedCount = Helper.GetCount(dtSourceFeedsCount);
            if (dtSourceEmployerReportCount != null && dtSourceEmployerReportCount.Rows.Count > 0)
            {
                sourceEmployerReportCount = dtSourceEmployerReportCount.Rows.Count;
            }
            if (dtSourceEmployerMatchingReportCount != null && dtSourceEmployerMatchingReportCount.Rows.Count > 0)
            {
                sourceEmployerMatchingReportCount = dtSourceEmployerMatchingReportCount.Rows.Count;
            }

            sourceStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_CLAIMS_COUNT, sourceClaimCount));
            sourceStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_TRANSACTIONS_COUNT, sourceTransactionsCount));
            sourceStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_SUBSTANTIATED_TRANSACTIONS_COUNT, sourceSubstantiatedTransactionsClaimCount));
            sourceStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_FEEDS_COUNT, sourceFeedCount));
            sourceStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_EMPLOYER_REPORT_COUNT, sourceEmployerReportCount));
            sourceStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_EMPLOYER_MATCHING_REPORT_COUNT, sourceEmployerMatchingReportCount));

            //Fetch Target stats
            #region Fetch Target stats
            DataTable dtTargetClaimsCount = GetDataTable(targetDBDataAccessor, SQLSource.GetClaimCountForAudit(tpaId));
            DataTable dtTargetTransactionsCount = GetDataTable(targetDBDataAccessor, SQLSource.GetTransactionsCountForAudit(tpaId));
            DataTable dtTargetSubstantiatedTransactionCount = GetDataTable(targetDBDataAccessor, SQLSource.GetSubstantiatedTransactionsCountForAudit(tpaId));
            DataTable dtTargetFeedsCount = GetDataTable(targetDBDataAccessor, SQLSource.GetFeedsCountForAudit(tpaId));
            DataTable dtTargetEmployerReportCount = GetDataTable(targetDBDataAccessor, SQLSource.GetTargetEmployerReportCountForAudit(tpaId));
            DataTable dtTargetEmployerMatchingReportCount = GetDataTable(targetDBDataAccessor, SQLSource.GetTargetEmployerMatchingReportCountForAudit(tpaId));

            #endregion

            targetClaimCount = Helper.GetCount(dtTargetClaimsCount);
            targetTransactionsCount = Helper.GetCount(dtTargetTransactionsCount);
            targetSubstantiatedTransactionsClaimCount = Helper.GetCount(dtTargetSubstantiatedTransactionCount);
            targetFeedCount = Helper.GetCount(dtTargetFeedsCount);
            targetEmployerReportCount = Helper.GetCount(dtTargetEmployerReportCount);
            targetEmployerMatchingReportCount = Helper.GetCount(dtTargetEmployerMatchingReportCount);

            targetStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_CLAIMS_COUNT, targetClaimCount));
            targetStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_TRANSACTIONS_COUNT, targetTransactionsCount));
            targetStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_SUBSTANTIATED_TRANSACTIONS_COUNT, targetSubstantiatedTransactionsClaimCount));
            targetStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_FEEDS_COUNT, targetFeedCount));
            targetStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_EMPLOYER_REPORT_COUNT, targetEmployerReportCount));
            targetStatistics.Add(new KeyValuePair<string, long>(Constants.AUDIT_REPORT_EMPLOYER_MATCHING_REPORT_COUNT, targetEmployerMatchingReportCount));
            SendAuditReport(sourceStatistics, targetStatistics, tpaId);

        }

        private static bool IsAMatch(IList<KeyValuePair<string, long>> sourceStats, IList<KeyValuePair<string, long>> targetStats)
        {
            bool countsMatch = true;
            for (int i = 0; i < sourceStats.Count; i++)
            {
                if (sourceStats[i].Value != targetStats[i].Value)
                {
                    countsMatch = false;

                }
            }
            return countsMatch;
        }

        private static void UpdateStats(DBDataAccessor targetDBDataAccessor)
        {
            Helper.AddMessageToLog(log,"Updatings Stats..");
            string fileName = configurationHelper.GetValue(Constants.CONFIG_UPDATE_STATS_SCRIPT_FILE_NAME);

            string path = Path.Combine(Environment.CurrentDirectory, fileName);
            string targetConnectionString = configurationHelper.GetValue("ConnectionStrings", "targetConnectionString");
            string dbname = GetDBName(targetConnectionString);
            string script = File.ReadAllText(path);

            script = script.Replace("$(DBName)", dbname);
            targetDBDataAccessor.UpdateData(script, null);
            Helper.AddMessageToLog(log, "Updated Stats");
        }

        private static void UpdateExtractStatusForEntity(DBDataAccessor targetDBDataAccessor, string entityName, string tpaId)
        {
            SqlWithParameters sqlWithParameters = SQLSource.GetUpdateLastExtractStatusAndDateForEntitySql(entityName, tpaId);
            targetDBDataAccessor.UpdateData(sqlWithParameters.Sql, sqlWithParameters.Parameters);
            string msg = String.Concat("Set status of ", entityName, " to extracted.");
            Helper.AddMessageToLog(log, msg);
        }

        private static void UpdateExtractStatusOnCompletion(DBDataAccessor targetDBDataAccessor)
        {
            targetDBDataAccessor.UpdateData("Update WorkflowState Set lastExtractstatus = 0  ", null);
            string msg = "Reset status of all other Entities on extract completion.";
            Helper.AddMessageToLog(log, msg);
        }


        private static void ExtractData(DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, DataTable dtTargetOperationState, string tpaId, DateTime? lastCompleteExtractDateTime)
        {

            #region extract data & update status for each entity
            int entityIndex = 0;
            foreach (DataRow drTargetOperationState in dtTargetOperationState.Rows)
            {

                string entityName = Helper.GetStringValue(drTargetOperationState, Constants.DBCOLUMN_ENTITY_NAME);
                Helper.AddMessageToLog(log, String.Concat("Entity: ", entityName));

                bool tableNeedsToBeExtracted = IsTableExtractRequired(drTargetOperationState);
                Helper.AddMessageToLog(log, String.Concat("Entity needs to be extracted: ", tableNeedsToBeExtracted));
                if (tableNeedsToBeExtracted)
                {
                    ExtractDataForEntity(sourceDBDataAccessor, targetDBDataAccessor, entityName, lastCompleteExtractDateTime, tpaId);
                    UpdateExtractStatusForEntity(targetDBDataAccessor, entityName, tpaId);
                    if (String.Equals(entityName, Constants.TBL_CLAIM) || String.Equals(entityName, Constants.TBL_TRANSACTION) || String.Equals(entityName, Constants.TBL_SUBSTANTIATED_TRANSACTION))
                    {
                        UpdateData(targetDBDataAccessor, SQLSource.ResetSuccessfulExtractIdSql(tpaId));
                    }

                }


                //Note: We reset the WorkflowMaxIdInserted for claims and transactions only after the status of the Entity has been updated to true in WorkFlowState table.
                //In case there is an exception (resource related or else) after all records were extracted for claims/transactions/ST but before the lastExtractStatus 
                //is updated, WorkflowMaxIdInserted does not reset
                //Therefore a  re-run of process would again try to extract the same records unneccessarily. So we need to reset WorkflowMaxIdInserted.
                //So during first entity (feed) extract, if the number of hours lapsed, since the last extract of Feed, is more than the configured value (NoOfHoursToBeLapsedBeforeTableIsReExtracted), 
                //we reset MaxId in WorkFlowMaxIdInserted 
                if (entityIndex.Equals(0)) //to ensure we do it just once
                {
                    int numOfHoursToBeLapsedBeforeTableIsReExtracted = Convert.ToInt32(configurationHelper.GetValue(Constants.CONFIG_NO_OF_HOURS_TO_BE_LAPSED_BEFORE_TABLE_IS_REEXTRACTED));
                    if (GetNumberOfHoursLapsedSinceLastExtract(drTargetOperationState) > numOfHoursToBeLapsedBeforeTableIsReExtracted)
                    {
                        UpdateData(targetDBDataAccessor, SQLSource.ResetSuccessfulExtractIdSql(tpaId));
                    }
                }
                entityIndex += 1;
            }
            #endregion extract data & update status for each entity
        }

        private static void ExtractDataForEntity(DBDataAccessor sourceDBDataAccessor, DBDataAccessor targetDBDataAccessor, string EntityName, DateTime? lastCompleteExtractDateTime, string tpaId)
        {            
            long insertCount = 0;
            switch (EntityName)
            {
                case CXCSubstantiationDataExtractor.Constants.TBL_CARRIER:                   
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_CARRIER, " table.."));
                    CarriersExtract carriersExtract = new CarriersExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, lastCompleteExtractDateTime, tpaId);
                    insertCount = carriersExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_CARRIER);
                    DisplayMessageBasedOnInsertedRows(insertCount, Constants.TBL_CARRIER);
                    break;

                case CXCSubstantiationDataExtractor.Constants.TBL_CLAIM:                    
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_CLAIM, " table.."));
                    ClaimsExtract claimExtract = new ClaimsExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, lastCompleteExtractDateTime, tpaId);
                    insertCount = claimExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_CLAIM);
                    DisplayMessageBasedOnInsertedRows(insertCount, Constants.TBL_CLAIM);
                    break;

                case CXCSubstantiationDataExtractor.Constants.TBL_DASHBOARD:                    
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_DASHBOARD, " table.."));
                    DashBoardExtract dashBoardExtract = new DashBoardExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, tpaId);
                    insertCount = dashBoardExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_DASHBOARD);
                    DisplayMessageBasedOnInsertedRows(insertCount, Constants.TBL_DASHBOARD);
                    break;

                case CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTION:                    
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTION, " table.."));
                    TransactionsExtract transactionsExtract = new TransactionsExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, lastCompleteExtractDateTime, tpaId);
                    insertCount = transactionsExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_TRANSACTION);
                    DisplayMessageBasedOnInsertedRows(insertCount, Constants.TBL_TRANSACTION);
                    break;

                case CXCSubstantiationDataExtractor.Constants.TBL_SUBSTANTIATED_TRANSACTION:
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_SUBSTANTIATED_TRANSACTION, " table.."));
                    SubstantiatedTransactionsExtract substantiatedTransactionsExtract = new SubstantiatedTransactionsExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, lastCompleteExtractDateTime, tpaId);
                    insertCount = substantiatedTransactionsExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_SUBSTANTIATED_TRANSACTION);
                    DisplayMessageBasedOnInsertedRows(insertCount, Constants.TBL_SUBSTANTIATED_TRANSACTION);
                    break;

                case CXCSubstantiationDataExtractor.Constants.TBL_FEEDS:
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_FEEDS, " table.."));
                    FeedsExtract feedsExtract = new FeedsExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, lastCompleteExtractDateTime, tpaId);
                    insertCount = feedsExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_FEEDS);
                    DisplayMessageBasedOnInsertedRows(insertCount, Constants.TBL_FEEDS);
                    break;

                case CXCSubstantiationDataExtractor.Constants.TBL_EMPLOYER_REPORT:
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_EMPLOYER_REPORT, " table.."));
                    EmployerReportExtract employerReportExtract = new EmployerReportExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, tpaId);
                    insertCount = employerReportExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_EMPLOYER_REPORT);
                    DisplayMessageBasedOnInsertedRows(insertCount, Constants.TBL_EMPLOYER_REPORT);
                    break;

                case CXCSubstantiationDataExtractor.Constants.TBL_EMPLOYER_MATCHING_REPORT:
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_EMPLOYER_MATCHING_REPORT, " table.."));
                    EmployerMatchingReportExtract employerMatchingReportExtract = new EmployerMatchingReportExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, tpaId);
                    insertCount = employerMatchingReportExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_EMPLOYER_MATCHING_REPORT);
                    DisplayMessageBasedOnInsertedRows(insertCount, Constants.TBL_EMPLOYER_MATCHING_REPORT);
                    break;

                case CXCSubstantiationDataExtractor.Constants.TBL_FLAG:
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_FLAG, " table.."));
                    FlagsExtract flagsExtract = new FlagsExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, tpaId);
                    insertCount = flagsExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_FLAG);
                    DisplayMessageBasedOnInsertedRows(insertCount, Constants.TBL_FLAG);
                    break;
                     
                case CXCSubstantiationDataExtractor.Constants.RPT_CLAIMS_AUDIT_REPORT:
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.RPT_CLAIMS_AUDIT_REPORT, " table.."));
                    ClaimsAuditReportExtract claimsAuditReportExtract = new ClaimsAuditReportExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, tpaId);
                    insertCount = claimsAuditReportExtract.Run(CXCSubstantiationDataExtractor.Constants.RPT_CLAIMS_AUDIT_REPORT);
                    if (insertCount > 0) Helper.AddMessageToLog(log, "Data successfully extracted for Claims Audit Report" + "\n");
                    break;

                case CXCSubstantiationDataExtractor.Constants.RPT_TRANSACTION_AUDIT_REPORT:
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.RPT_TRANSACTION_AUDIT_REPORT, " table.."));
                    TransactionsAuditReportExtract transactionsAuditReportExtract = new TransactionsAuditReportExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, tpaId);
                    insertCount = transactionsAuditReportExtract.Run(CXCSubstantiationDataExtractor.Constants.RPT_TRANSACTION_AUDIT_REPORT);
                    if (insertCount > 0) Helper.AddMessageToLog(log, "Data successfully extracted for Transaction Audit Report" + "\n");
                    break;

                case CXCSubstantiationDataExtractor.Constants.TBL_CHECKSUM:
                    Helper.AddMessageToLog(log, String.Concat("Populating ", CXCSubstantiationDataExtractor.Constants.TBL_CHECKSUM, " table.."));
                    ChecksumExtract checksumExtract = new ChecksumExtract(configurationHelper, sourceDBDataAccessor, targetDBDataAccessor, lastCompleteExtractDateTime, tpaId);
                    insertCount = checksumExtract.Run(CXCSubstantiationDataExtractor.Constants.TBL_CHECKSUM);
                    if (insertCount > 0) Helper.AddMessageToLog(log, "Data successfully extracted for ChecksumData " + "\n");
                    break;

            }


        }

        private static void DisplayMessageBasedOnInsertedRows(long rowsCount, string tableName)
        {
            if (rowsCount > 0)
            {
                StringBuilder msg = new StringBuilder(tableName + " table successfully populated.");
                Helper.AddMessageToLog(log, msg.ToString());
            }
        }


        private static double GetNumberOfHoursLapsedSinceLastExtract(DataRow drTargetOperationStateData)
        {
            DateTime lastTableExtractDateTime;
            if (Helper.GetDateValue(drTargetOperationStateData, Constants.DBCOLUMN_LAST_EXTRACT_DATE_TIME).HasValue)
            {
                lastTableExtractDateTime = Helper.GetDateValue(drTargetOperationStateData, Constants.DBCOLUMN_LAST_EXTRACT_DATE_TIME).Value;
                Helper.AddMessageToLog(log, String.Concat("Last Extract DateTime for this Entity: ", lastTableExtractDateTime.ToString())); 
                Helper.AddMessageToLog(log, String.Concat("No. of hours lapsed since last Extract DateTime: ", DateTime.Now.Subtract(lastTableExtractDateTime).TotalHours));
                return DateTime.Now.Subtract(lastTableExtractDateTime).TotalHours;
            }
            return 0;
        }

        private static bool IsTableExtractRequired(DataRow drTargetOperationStateData)
        {
            bool tableNeedsToBeExtracted = false;

            bool tableWasExtractedButWorkflowHadFailed = Helper.GetBooleanValue(drTargetOperationStateData, Constants.DBCOLUMN_LAST_EXTRACT_STATUS);
            Helper.AddMessageToLog(log, String.Concat("LastExtractStatus for this Entity: ", ((tableWasExtractedButWorkflowHadFailed)? "1" : "0"))); 
            if (tableWasExtractedButWorkflowHadFailed)
            {
                //note: lastTableExtractDateTime will definitely have a value if table was extracted anytime in the past         
                int numOfHoursToBeLapsedBeforeTableIsReExtracted = Convert.ToInt32(configurationHelper.GetValue(Constants.CONFIG_NO_OF_HOURS_TO_BE_LAPSED_BEFORE_TABLE_IS_REEXTRACTED));
                Helper.AddMessageToLog(log, String.Concat("Configured No. of hours that should have lapsed before Entity is ReExtracted: ", numOfHoursToBeLapsedBeforeTableIsReExtracted));

                if (GetNumberOfHoursLapsedSinceLastExtract(drTargetOperationStateData) > numOfHoursToBeLapsedBeforeTableIsReExtracted)
                {
                    Helper.AddMessageToLog(log, "No. of hours lapsed since last Extract time is greater than no. of hours that should have lapsed before Entity is ReExtracted");

                    //re-extract the table because source db could have changed by now since it is now more than 24 hrs since workflow had last failed
                    tableNeedsToBeExtracted = true;
                }
            }
            else //table was never ever extracted, or table was extracted & workflow had completed the last time
            {
                tableNeedsToBeExtracted = true;
            }

            return tableNeedsToBeExtracted;
        }

        private static DateTime? GetLastCompleteExtractDateTime(DBDataAccessor targetDBDataAccessor, string tpaId)
        {
            DateTime? lastCompleteExtractDateTime = null;
            DataTable dtWorkflowState = GetDataTable(targetDBDataAccessor, SQLSource.GetCompleteProcessLastExtractDateSql(tpaId));
            if (dtWorkflowState != null && dtWorkflowState.Rows.Count == 1)
            {
                lastCompleteExtractDateTime = Helper.GetDateValue(dtWorkflowState.Rows[0], Constants.DBCOLUMN_LAST_EXTRACT_DATE_TIME);
            }

            if (lastCompleteExtractDateTime.HasValue)
            {                
                Helper.AddMessageToLog(log, "This is a Subsequent run. Last Data Extract was on - " + Helper.ConvertToString(lastCompleteExtractDateTime));
            }
            else
            {
                Helper.AddMessageToLog(log, "This is an Initial Run.");
            }
            return lastCompleteExtractDateTime;
        }

        private static DataTable GetWorkflowState(DBDataAccessor targetDBDataAccessor, string tpaId)
        {
            DataTable dtWorkflowState = GetDataTable(targetDBDataAccessor, SQLSource.GetWorkflowStateSql(tpaId));

            return dtWorkflowState;

        }

        private static void InitLogger()
        {
            try
            {
                XmlConfigurator.Configure(new System.IO.FileInfo("config\\cxclog.xml"));
            }
            catch (Exception ex)
            {             
                Helper.AddMessageToLog(log, "Error initializing logger.\n" + ex.Message, isErrorMsg: true);
                throw;
            }
        }

        private static void ManageIndexes(DBDataAccessor targetDBDataAccessor, string scriptFileName)
        {
            string msg = String.Concat("Running ", scriptFileName, "....");
            Helper.AddMessageToLog(log, msg);

            string path = Path.Combine(Environment.CurrentDirectory,scriptFileName);                      
            string script = File.ReadAllText(path);

            targetDBDataAccessor.UpdateData(script, null);

            msg = String.Concat(scriptFileName, ": Executed");
            Helper.AddMessageToLog(log, msg);
        }

        private static string GetDBName(string connectionString)
        {
            string dbname;
            string connStr = connectionString.Remove(0, connectionString.IndexOf("Initial Catalog"));
            connStr = connStr.Remove(connStr.IndexOf(";"));
            connStr = connStr.Remove(0, connStr.IndexOf("=") + 1);
            dbname = connStr;
            return dbname;


        }

        private static DataTable GetDataTable(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            return dataAccessor.GetDataTable(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }

        private static void UpdateData(DBDataAccessor dataAccessor, SqlWithParameters sqlWithParameters)
        {
            dataAccessor.UpdateData(sqlWithParameters.Sql, sqlWithParameters.Parameters);
        }


        private static void SendAuditReport(IList<KeyValuePair<string, long>> sourceStats, IList<KeyValuePair<string, long>> targetStats, string tpaId)
        {
            IEmail email = new Email();

            StringBuilder subject = new StringBuilder(AUDIT_REPORT_EMAIL_SUBJECT);



            string auditReportDateStr = DateTime.Today.ToString("MM-dd-yyyy");

            subject = subject.Replace(Constants.PLACEHOLDER_TPAID, tpaId);
            subject = subject.Replace(Constants.PLACEHOLDER_AUDIT_REPORT_DATE, auditReportDateStr);


            if (IsAMatch(sourceStats, targetStats))
            {
                subject.Append(" : Counts MATCH ");
                Helper.AddMessageToLog(log, " Counts in the Source DB MATCH with counts in target db.");
            }
            else
            {
                subject.Append(" : Counts DO NOT MATCH ");
                Helper.AddMessageToLog(log, " Counts in the Source DB DO NOT MATCH with counts in  target db.");
            }


            string subjectPrefix = Helper.GetEmailSubjectPrefix(configurationHelper);
            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject);
            }


            email.subject(subject.ToString());
            Helper.AddMessageToLog(log, "Audit Report Email Subject : " + subject.ToString());
            email.bodyHtml = true;
            email.body(GenerateEmailContent(sourceStats, targetStats).ToString());

            email.recipient(configurationHelper.GetValue(Constants.CONFIG_KEY_DEFAULT_TO_ADDRESS));

            email.send();

        }

        private static string GenerateEmailContent(IList<KeyValuePair<string, long>> sourceStats, IList<KeyValuePair<string, long>> targetStats)
        {

            StringBuilder emailContent = new StringBuilder("<html><body>");
            emailContent.Append(new StringBuilder("<br/><b>").Append("Source DataBase Statistics").Append("</b>"));
            emailContent.Append("<table  border = '1' >");
            for (int i = 0; i < sourceStats.Count(); i++)
            {

                emailContent.Append(GenerateHtmlRow(sourceStats[i].Key, sourceStats[i].Value.ToString(), addHtmlColumnOnlyIfValueIsNotEmpty: true));

            }
            emailContent.Append("</table>");

            emailContent.Append(new StringBuilder("<br/><b>").Append("Target DataBase Statistics").Append("</b>"));
            emailContent.Append("<table  border = '1' >");
            for (int i = 0; i < targetStats.Count(); i++)
            {
                emailContent.Append(GenerateHtmlRow(targetStats[i].Key, targetStats[i].Value.ToString(), addHtmlColumnOnlyIfValueIsNotEmpty: true));

            }
            emailContent.Append("</table>");
            emailContent.Append("<br/>");
            emailContent.Append("<br/>");

            emailContent.Append("</body></html>");
            Helper.AddMessageToLog(log, "Audit Report Email Body : " + emailContent.ToString());
            return emailContent.ToString();

        }


        private static string GenerateHtmlRow(string column1, string column2, bool isRowBold = false, bool addHtmlColumnOnlyIfValueIsNotEmpty = false)
        {
            StringBuilder htmlRow = new StringBuilder("<tr>");

            #region 1st column
            if (String.IsNullOrEmpty(column1))
            {
                if (!addHtmlColumnOnlyIfValueIsNotEmpty)
                {
                    htmlRow.Append("<td/>");
                }

            }
            else
            {
                htmlRow.Append("<td>");
                if (isRowBold)
                {
                    htmlRow.Append("<b>").Append(column1).Append("</td>");
                }
                else
                {
                    htmlRow.Append(column1);
                }
                htmlRow.Append("</td>");
            }
            #endregion 1st column


            #region 2nd column
            if (String.IsNullOrEmpty(column2))
            {
                if (!addHtmlColumnOnlyIfValueIsNotEmpty)
                {
                    htmlRow.Append("<td/>");
                }
            }
            else
            {
                htmlRow.Append("<td>");
                if (isRowBold)
                {
                    htmlRow.Append("<b>").Append(column2).Append("</b>");
                }
                else
                {
                    htmlRow.Append(column2);
                }
                htmlRow.Append("</td>");
            }
            #endregion 2nd column

            htmlRow.Append("</tr>");
            return htmlRow.ToString();
        }


    }

}
