using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using CXCCore.Enterprise.Interface;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;
using System.Linq;
using System.Configuration;
using CXCCore.Enterprise.Implementation;

namespace CXCCore.Utility
{
    public static class ClaimHelper
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ClaimHelper));


        public static void UpdateProcessedSqlForClaims(IDataHandler dh, string tpaId, string status, IList<int> claimIds, bool doNotUpdateProcessedDate = false)
        {
            if (claimIds!=null && claimIds.Count > 0)
            {
                StringBuilder processedMsg = null;
                string maxNoOfItemsInBatchUpdateStr =  ConfigurationHelper.GetValue(CoreConstants.PARAM_MAX_NO_OF_ITEMS_IN_BATCH_UPDATE);
                int maxNoOfItemsInBatchUpdate = String.IsNullOrEmpty(maxNoOfItemsInBatchUpdateStr)? 0 : Convert.ToInt16(maxNoOfItemsInBatchUpdateStr);
                 

                if (maxNoOfItemsInBatchUpdate>0 && claimIds.Count > maxNoOfItemsInBatchUpdate)
                {
                    int currentPosition = 0;
                    int totalNoOfClaimsUpdated = 0;
                    IList<int> claimIdsInThisBatch = null;

                    while (currentPosition < claimIds.Count)
                    {
                        int itemsInThisBatch = (claimIds.Count - currentPosition) < maxNoOfItemsInBatchUpdate ? claimIds.Count - currentPosition : maxNoOfItemsInBatchUpdate;
                        claimIdsInThisBatch = claimIds.Skip(currentPosition).Take(itemsInThisBatch).ToList();

                        int updateCountForToBeProcessedClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, status, claimIdsInThisBatch, doNotUpdateProcessedDate));
                        processedMsg = new StringBuilder("Set Processed to ").Append(status).Append(" for ").Append(updateCountForToBeProcessedClaims).Append(" Claims in this batch.");
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);

                        currentPosition = currentPosition + maxNoOfItemsInBatchUpdate;
                        totalNoOfClaimsUpdated = totalNoOfClaimsUpdated + updateCountForToBeProcessedClaims;
                    }

                    processedMsg = new StringBuilder("Set Processed to ").Append(status).Append(" for ").Append(totalNoOfClaimsUpdated).Append(" Claims in total.");
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }
                else
                {
                    int updateCountForToBeProcessedClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, status, claimIds.ToList<int>(), doNotUpdateProcessedDate));
                    processedMsg = new StringBuilder("Set Processed to ").Append(status).Append(" for ").Append(updateCountForToBeProcessedClaims).Append(" Claims.");
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }
              }
        }


 
        public static void UpdateProcessedDateSqlForClaims(IDataHandler dh, string tpaId, IList<int> claimIds)
        {
            if (claimIds != null && claimIds.Count > 0)
            {
                StringBuilder processedMsg = null;

                string maxNoOfItemsInBatchUpdateStr = ConfigurationHelper.GetValue(CoreConstants.PARAM_MAX_NO_OF_ITEMS_IN_BATCH_UPDATE);
                int maxNoOfItemsInBatchUpdate = String.IsNullOrEmpty(maxNoOfItemsInBatchUpdateStr) ? 0 : Convert.ToInt16(maxNoOfItemsInBatchUpdateStr);

                if (maxNoOfItemsInBatchUpdate > 0 && claimIds.Count > maxNoOfItemsInBatchUpdate)
                {
                    int currentPosition = 0;
                    int totalNoOfClaimsUpdated = 0;
                    IList<int> claimIdsInThisBatch = null;

                    while (currentPosition < claimIds.Count)
                    {
                        int itemsInThisBatch = (claimIds.Count - currentPosition) < maxNoOfItemsInBatchUpdate ? claimIds.Count - currentPosition : maxNoOfItemsInBatchUpdate;
                        claimIdsInThisBatch = claimIds.Skip(currentPosition).Take(itemsInThisBatch).ToList();

                        int updateCountForToBeProcessedClaims = dh.UpdateData(SQLSource.GenUpdateSqlForProcessedDateClaims(tpaId, claimIdsInThisBatch));
                        processedMsg = new StringBuilder("Updated Processed Date for ").Append(updateCountForToBeProcessedClaims).Append(" Claims in this batch.");
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);

                        currentPosition = currentPosition + maxNoOfItemsInBatchUpdate;
                        totalNoOfClaimsUpdated = totalNoOfClaimsUpdated + updateCountForToBeProcessedClaims;
                    }

                    processedMsg = new StringBuilder("Updated Processed Date for ").Append(totalNoOfClaimsUpdated).Append(" Claims in total.");
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }
                else
                {
                    int updateCountForToBeProcessedClaims = dh.UpdateData(SQLSource.GenUpdateSqlForProcessedDateClaims(tpaId, claimIds));
                    processedMsg = new StringBuilder("Updated Processed Date for ").Append(updateCountForToBeProcessedClaims).Append(" Claims.");
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }
            }
        }



      
        public static IDictionary<string,SqlParameter> GenSqlParamsForProcessedClaim()
        {
            IDictionary<string, SqlParameter> sqlParams = new Dictionary<string, SqlParameter>();

            sqlParams.Add("INS", new SqlParameter(ClaimConstants.PARAM_PROCESSED, SqlDbType.Char, 1, ClaimConstants.PROCESSED_COLUMN_NAME));
            sqlParams.Add("DEL", new SqlParameter(ClaimConstants.PARAM_CLAIM_NUMBER, SqlDbType.NVarChar, 50, ClaimConstants.CLAIM_NUMBER_COLUMN_NAME));

            return sqlParams;
        }

        public static String GenUpdateSqlForProcessedClaim()
        {
            StringBuilder parameterisedUpdateSql = new StringBuilder();

            parameterisedUpdateSql.Append("UPDATE Claim SET ");
            parameterisedUpdateSql.Append(ClaimConstants.PROCESSED_COLUMN_NAME + "=" + ClaimConstants.PARAM_PROCESSED + " WHERE ");
            parameterisedUpdateSql.Append(ClaimConstants.CLAIM_NUMBER_COLUMN_NAME + "=" + ClaimConstants.PARAM_CLAIM_NUMBER + ";");

            return parameterisedUpdateSql.ToString();
        }

        public static String GenInsertSqlForUpdatingProcessedClaim()
        {
            StringBuilder parameterisedInsertSql = new StringBuilder();

            parameterisedInsertSql.Append("INSERT INTO Claim (");
            parameterisedInsertSql.Append(ClaimConstants.PROCESSED_COLUMN_NAME);
            parameterisedInsertSql.Append(") VALUES (");
            parameterisedInsertSql.Append(ClaimConstants.PARAM_PROCESSED);
            parameterisedInsertSql.Append(");");

            return parameterisedInsertSql.ToString();
        }

        public static String GenDeleteSqlForUpdatingProcessedClaim()
        {
            StringBuilder parameterisedDeleteSql = new StringBuilder();

            parameterisedDeleteSql.Append("DELETE FROM Claim WHERE ");
            parameterisedDeleteSql.Append(ClaimConstants.CLAIM_NUMBER_COLUMN_NAME + "=" + ClaimConstants.PARAM_CLAIM_NUMBER + ";");

            return parameterisedDeleteSql.ToString();
        }

             

        public static void FlagDuplicateClaims(IDataHandler dh, string tpaId, string carrierId, string serviceType = null)
        {
            StringBuilder processedMsg = null;


            processedMsg = new StringBuilder("Finding duplicates of past claims for carrier: ").Append(carrierId).Append("\n");
            Console.WriteLine(processedMsg.ToString());
            log.Info(processedMsg.ToString());

            int updatedRecordCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForDuplicateClaimsOfPastClaims(tpaId, carrierId, serviceType));
            if (updatedRecordCount > 0)
            {
                processedMsg = new StringBuilder("Found duplicates of past claims.\n");
                processedMsg = processedMsg.Append("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_DUPLICATE_CLAIM).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());
            }
            else
            {
                processedMsg = new StringBuilder("Did not find duplicates of past claims.\n");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());
            }


            processedMsg = new StringBuilder("Finding duplicates among unprocessed claims: ").Append(carrierId).Append("\n");
            Console.WriteLine(processedMsg.ToString());
            log.Info(processedMsg.ToString());
            updatedRecordCount = dh.UpdateData(SQLSource.GetUpdateProcessedSqlForDuplicateClaimsInSameFile(tpaId, carrierId, serviceType));
            if (updatedRecordCount > 0)
            {
                processedMsg = new StringBuilder("Found duplicates among unprocessed claims.\n");
                processedMsg = processedMsg.Append("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_DUPLICATE_CLAIM).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());

            }
            else
            {
                processedMsg = new StringBuilder("Did not find duplicates among unprocessed claims.\n");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());
            }
        }


        public static bool IsADuplicateFeed(IDataHandler dh, string feedType, string sourceFileName, string tpaId, string carrierId=null)
        {
            bool IsADuplicateFeed = false; 
            DataTable dtFeed = dh.GetDataTable(SQLSource.GetFeedCountSql(sourceFileName, feedType, tpaId, carrierId));
            if (dtFeed != null && dtFeed.Rows.Count > 0)
            {
                int feedCount = Helper.GetIntValue(dtFeed.Rows[0], CoreConstants.DBCOLUMN_COUNT);
                if (feedCount > 0)
                {
                    IsADuplicateFeed = true;
                }
            }
            return IsADuplicateFeed;              
        }


        public static bool IsADuplicateFinalizedClaimFile(IDataHandler dh, string sourceFileName, string tpaId)
        {
            bool isDuplicateFinalizedClaimClaimFile = false;
            DataTable dtFeed = dh.GetDataTable(SQLSource.GetFeedCountSql(sourceFileName, CoreConstants.FEED_TYPE_TPA_FINALIZED_CLAIM, tpaId));
            if (dtFeed != null && dtFeed.Rows.Count > 0)
            {
                int feedCount = Helper.GetIntValue(dtFeed.Rows[0], CoreConstants.DBCOLUMN_COUNT);
                if (feedCount > 0)
                {
                    isDuplicateFinalizedClaimClaimFile = true;
                }
            }
            return isDuplicateFinalizedClaimClaimFile;
        }


        public static bool IsADuplicateFinalizedTransactionFile(IDataHandler dh, string sourceFileName, string tpaId)
        {
            bool isDuplicateFinalizedTransactionFile = false;
            DataTable dtFeed = dh.GetDataTable(SQLSource.GetFeedCountSql(sourceFileName, CoreConstants.FEED_TYPE_TPA_FINALIZED_TRANSACTION, tpaId));
            if (dtFeed != null && dtFeed.Rows.Count > 0)
            {
                int feedCount = Helper.GetIntValue(dtFeed.Rows[0], CoreConstants.DBCOLUMN_COUNT);
                if (feedCount > 0)
                {
                    isDuplicateFinalizedTransactionFile = true;
                }
            }
            return isDuplicateFinalizedTransactionFile;
        }


        public static void SendEmailAlert(string claimFileName, string tpaId, string carrierId)
        {

            string emailContent = GenerateEmailContent(claimFileName, carrierId);

            ISet<string> toAddresses = ParamReader.GetStateParamValues(tpaId, carrierId, "DUPLICATE_CLAIM", "TO_ADDR");
            string ccAddress = ParamReader.GetStateParamValue(tpaId, carrierId, "DUPLICATE_CLAIM", "CC_ADDR", false);
            string bccAddress = ParamReader.GetStateParamValue(tpaId, carrierId, "DUPLICATE_CLAIM", "BCC_ADDR", false);

            IEmail email = new Email();

            string subject = ParamReader.GetStateParamValue(tpaId, carrierId, "DUPLICATE_CLAIM", "SUBJECT");
            string subjectPrefix = Helper.GetEmailSubjectPrefix();

            if (!String.IsNullOrEmpty(subjectPrefix))
            {
                subject = new StringBuilder(subjectPrefix).Append(": ").Append(subject).Append(carrierId).Append(" for TPA ").Append(tpaId).ToString();
            }


            email.subject(subject);
            email.bodyHtml = true;
            email.body(emailContent);

            email.recipients(toAddresses);
            if (!String.IsNullOrEmpty(ccAddress))
            {
                email.cc(ccAddress);
            }
            if (!String.IsNullOrEmpty(bccAddress))
            {
                email.bcc(bccAddress);
            }

            email.send();

        }


        private static string GenerateEmailContent(string claimFileName, string carrierId)
        {
            StringBuilder emailContent = new StringBuilder("<html><body>");
            emailContent.Append("CXC found claims in ").Append(claimFileName).Append(" that may be duplicates of existing ").Append(carrierId).Append(" claims. All claims from this file have been deleted. Please review and reprocess if necessary."); 
            return emailContent.ToString();

        }



        public static Payer GetPayer(IDataHandler dh, string tpaId)
        {
            #region get Payer data
            SqlWithParameters sqlWithParameters = SQLSource.GenSelectSqlForPayer(tpaId);
            DataTable dtPayer = dh.GetDataTable(sqlWithParameters);
            StringBuilder processedMsg = new StringBuilder("No. of Payers retrieved : ").Append(dtPayer.Rows.Count);
            log.Info(processedMsg);
            Console.WriteLine(processedMsg);
            #endregion get Payer data

            Payer payer = new Payer();
            payer.PayerId = Helper.GetIntValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_PAYER_ID);
            payer.TPAId = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_TPA_ID);
            payer.BankNumber = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_BANK_NUMBER);
            payer.CompanyNumber = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_COMPANY_NUMBER);
            payer.UserId = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_USER_ID);
            payer.Password = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_PASSWORD);
            payer.OrganizationId = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_ORGANIZATION_ID);

            payer.Name = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_NAME);
            payer.Address1 = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_ADDRESS_1);
            payer.Address2 = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_ADDRESS_2);
            payer.City = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_CITY);
            payer.State = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_STATE);
            payer.Zip = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_ZIP);
            payer.PhoneNumber = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_PHONE_NUMBER);
            payer.FaxNumber = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_FAX_NUMBER);
            payer.EmailId = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_EMAIL_ID);
            payer.WebUrl = Helper.GetStringValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_WEB_URL);


            payer.NoOfDaysToKeepCardActive = Helper.GetIntValue(dtPayer.Rows[0], CoreConstants.DBCOLUMN_NO_OF_DAYS_TO_KEEP_CARD_ACTIVE);
            return payer;
        }
    }

    public class Payer
    {

        internal int PayerId = 0;
        internal string TPAId = null;
        internal string BankNumber = null;
        internal string CompanyNumber = null;
        internal string OrganizationId = null;
        internal string UserId = null;
        internal string Password = null;
        internal string Name = null;
        internal string Address1 = null;
        internal string Address2 = null;
        internal string City = null;
        internal string State = null;
        internal string Zip = null;
        internal string PhoneNumber = null;
        internal string FaxNumber = null;
        internal string EmailId = null;
        internal string WebUrl = null;
        internal int NoOfDaysToKeepCardActive = 0;

    }
}
