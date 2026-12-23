using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Data;
using System.IO;
using System.Linq;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class InsertCollectiveHealthClaimState : CXC.HSABank.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertCollectiveHealthClaimState));


        private static readonly string LAYOUT_FILENAME_CLAIM_RECORD = "CollectiveHealthClaimRecord_schema.xml";
        private static readonly string LAYOUT_FILENAME_CLAIM_LINE_RECORD = "CollectiveHealthClaimLineRecord_schema.xml";

        private static readonly string TEMP_FILENAME_CLAIM = "CollectiveHealthTempClaim_CURRENTDATE.txt";
        private static readonly string TEMP_FILENAME_CLAIM_RECORD = "CollectiveHealthTempClaimLine_CURRENTDATE.txt";

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetChannel(drClaim);
            SetReimbursementType(drClaim, HSABank_Constants.CLAIM_INDICATOR_FOR_COLLHLTH_REIMBURSEMENT_TYPE_ADJUSTMENT);
            SetInNetwork(drClaim);
        }


        protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
            #region read input claim file
            ReadClaimFile(sourceFile, out DataTable dtClaimRecordFromFeed, out DataTable dtClaimLineRecordFromFeed);
            dh.GetTableColumns(dtClaimLineRecordFromFeed, mapType);
            dh.GetTableColumns(dtClaimRecordFromFeed, mapType);
            #endregion read input claim fileg


            DataTable dtClaim = null;

            if (dtClaimLineRecordFromFeed.Rows.Count > 0)
            {
                dtClaim = DataModelHandler.MakeClaimsTable();
                dh.FillDataTable(dtClaimLineRecordFromFeed, dtClaim, dateFormatInSourceFile);


                foreach (DataRow drClaim in dtClaim.Rows)//Note: drClaim has ClaimLine data at this point.
                {
                    string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                    string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
                    DataRow drClaimRecordFromFeed;
                    try
                    {
                        drClaimRecordFromFeed = dtClaimRecordFromFeed.AsEnumerable().Where(c => c.Field<String>(CoreConstants.DBCOLUMN_CLAIM_NUMBER) == claimNumber && c.Field<String>(CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE) == adjustmentType).Single();

                    }
                    catch (Exception ex)
                    {
                        throw new CXCException(new CXCExceptionContext { ClaimNumber = claimNumber, Comment = HSABank_Constants.MSG_CLAIM_RECORD_NOT_FOUND }, ex);
                    }
                    FillWithClaimData(drClaim, drClaimRecordFromFeed);
                }
                dtClaim.AcceptChanges();
            }
            return dtClaim;
        }


        private static void FillWithClaimData(DataRow drClaim, DataRow drClaimRecordFromFeed)
        {
            drClaim[CoreConstants.DBCOLUMN_PATIENT_ID] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PATIENT_ID];
            drClaim[CoreConstants.DBCOLUMN_SUBSCRIBER_ID] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_SUBSCRIBER_ID];
            drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PAYOR_ID];
            drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME];
            drClaim[CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME];
            drClaim[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME];
            drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_2] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_USER_DEFINED_2];
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_ID] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PROVIDER_ID];
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PROVIDER_NAME];
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1];
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2];
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PROVIDER_CITY];
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PROVIDER_STATE];
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PROVIDER_ZIP];
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_NUMBER] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PROVIDER_NUMBER];
            drClaim[CoreConstants.DBCOLUMN_PROVIDER] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_PROVIDER];
            drClaim[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME];
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE];
            drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = drClaimRecordFromFeed[CoreConstants.DBCOLUMN_IN_NETWORK];


        }


        private static void SetChannel(DataRow drClaim)
        {
            //determine Channel
            string claimType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);

            string channel = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            if (String.Compare(claimType, HSABank_Constants.CLAIM_INDICATOR_FOR_COLLHLTH_CHANNEL_PHARMA, true) == 0) //pharma claims may never come. adding this check, just in case
            {
                channel = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            else if (String.Compare(claimType, HSABank_Constants.CLAIM_INDICATOR_FOR_COLLHLTH_CHANNEL_DENTAL, true) == 0)
            {
                channel = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
            else if (String.Compare(claimType, HSABank_Constants.CLAIM_INDICATOR_FOR_COLLHLTH_CHANNEL_VISION, true) == 0)
            {
                channel = ClaimConstants.CLAIM_SERVICE_TYPE_VISION;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = channel;
        }


        private static void SetInNetwork(DataRow drClaim)
        {
            //set InNetwork
            string networkStatus = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_IN_NETWORK);
            string inNetwork = null;
            if (String.Compare(networkStatus, HSABank_Constants.CLAIM_INDICATOR_FOR_COLLHLTH_NETWORK_STATUS_IN, true) == 0)
            {
                inNetwork = ClaimConstants.CLAIM_IN_NETWORK_YES;
            }
            else if (String.Compare(networkStatus, HSABank_Constants.CLAIM_INDICATOR_FOR_COLLHLTH_NETWORK_STATUS_OUT, true) == 0)
            {
                inNetwork = ClaimConstants.CLAIM_IN_NETWORK_NO;
            }
            drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = inNetwork;
        }

        #region Read Feeds
        private void ReadClaimFile(string claimFileNameWithPath, out DataTable dtClaimRecord, out DataTable dtClaimLineRecord)
        {
            dtClaimRecord = null;
            dtClaimLineRecord = null;

            string stagingFolder = Path.GetDirectoryName(claimFileNameWithPath);

            string tempClaimRecordsFileNameWithPath = GetTempFileNameWithPath(stagingFolder, TEMP_FILENAME_CLAIM);
            string tempClaimLineRecordsFileNameWithPath = GetTempFileNameWithPath(stagingFolder, TEMP_FILENAME_CLAIM_RECORD);


            RemoveTempFiles(tempClaimRecordsFileNameWithPath, tempClaimLineRecordsFileNameWithPath);

            using (StreamWriter claimRecordsStreamWriter = new(tempClaimRecordsFileNameWithPath), claimLineRecordsStreamWriter = new(tempClaimLineRecordsFileNameWithPath))
            {
                using (StreamReader reader = new(claimFileNameWithPath))
                {
                    string fileRecord = "";

                    while (reader.Peek() != -1)
                    {
                        fileRecord = reader.ReadLine();
                        string rowType = GetRowType(fileRecord);

                        if (rowType.Equals(HSABank_Constants.CLAIM_FEED_TRAILER_ROW))
                        {
                            break;
                        }
                        else if (rowType.Equals(HSABank_Constants.CLAIM_INDICATOR_FOR_COLLHLTH_RECORD_TYPE_CLAIM))
                        {
                            claimRecordsStreamWriter.WriteLine(fileRecord);
                        }
                        else if (rowType.Equals(HSABank_Constants.CLAIM_INDICATOR_FOR_COLLHLTH_RECORD_TYPE_CLAIM_LINE))
                        {
                            claimLineRecordsStreamWriter.WriteLine(fileRecord);
                        }

                    }
                }

                claimRecordsStreamWriter.Flush();
                claimLineRecordsStreamWriter.Flush();
            }

            dtClaimRecord = GetDataTable(tempClaimRecordsFileNameWithPath, LAYOUT_FILENAME_CLAIM_RECORD);
            dtClaimLineRecord = GetDataTable(tempClaimLineRecordsFileNameWithPath, LAYOUT_FILENAME_CLAIM_LINE_RECORD);

            RemoveTempFiles(tempClaimRecordsFileNameWithPath, tempClaimLineRecordsFileNameWithPath);
        }


        private DataTable GetDataTable(string tempFileNameWithPath, string layoutFileName)
        {
            DataTable dtEntity = null;
            if (File.Exists(tempFileNameWithPath))
            {
                dtEntity = Helper.ConvertClaimToDataTable(tempFileNameWithPath, CoreConstants.FILE_EXTN_TXT, layoutFileName, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
            }
            return dtEntity;
        }


        private static string GetRowType(string fileRecord)
        {
            return fileRecord.Substring(0, 1);
        }


        private static string GetTempFileNameWithPath(string folder, string fileName)
        {
            string today = String.Format("{0:" + CoreConstants.DATE_FORMAT_YEAR_FIRST + "}", DateTime.Today);
            string tempFileName = fileName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATE, today);
            return Path.Combine(folder, tempFileName);
        }


        private static void RemoveTempFiles(string claimRecordsFileNameWithPath = null, string claimLineRecordsFileNameWithPath = null)
        {
            if (File.Exists(claimRecordsFileNameWithPath))
            {
                File.Delete(claimRecordsFileNameWithPath);
            }
            if (File.Exists(claimLineRecordsFileNameWithPath))
            {
                File.Delete(claimLineRecordsFileNameWithPath);
            }

        }

        #endregion Read Feeds
    }
}
