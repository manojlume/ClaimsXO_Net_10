using CXCCore.StateExecutor.Implementation;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertDayspringDentalClaimState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(InsertDayspringDentalClaimState));
        //private static string mapType = "DayspringDentalClaim";

        protected override int Run()
        {
            //We do not receive Dayspring claims anymore. So Instead of deleting this StateExecutor, the original Run method
            // is replaced with an empty implementation, in case we need the original one in future.
            return 0;
        }

        //protected override int Run()
        //{


        //    int insertStatus = 0;
        //    IDataHandler dh = DataHandler.Instance;
        //    IDictionary<string, string> stateParams = new Dictionary<string, string>();
            

        //    string mapType = this.LifeCycle.MapType;
        //    string tpaId = this.LifeCycle.TPAId;
        //    string carrierId = this.LifeCycle.CarrierId;
        //    string ein = TASC_Constants.CLAIM_EIN_DAYSPRING;
        //    StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId).Append(", MapType= ").Append(mapType);
        //    msg.Append(", EIN=").Append(ein);
        //    log.Info(msg.ToString());


        //    stateParams.Add(CoreConstants.DBCOLUMN_FILE_TYPE_ID, this.fileTypeId);
        //    stateParams.Add(CoreConstants.DBCOLUMN_FILE_INSTANCE_ID, this.fileInstanceId);
        //    string configFile = this.LifeCycle.ConfigFile;

        //    try
        //    {
        //        if (String.IsNullOrEmpty(tpaId))
        //        {
        //            throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
        //        }
        //        if (String.IsNullOrEmpty(carrierId))
        //        {
        //            throw new ApplicationException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
        //        }
        //        if (String.IsNullOrEmpty(mapType))
        //        {
        //            throw new ApplicationException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
        //        }

        //        // source folder
        //        string sourceFolder = this.LifeCycle.EntryPoint;

        //        Security cxcSecurity = new Security();

        //        bool hasProcessedFile = false;
        //        string processedMsg = null;

        //        foreach (string sourceFile in Directory.EnumerateFiles(sourceFolder, CoreConstants.FILE_EXTN_CSV))
        //        {
        //            hasProcessedFile = true;

        //            string sourceFileName = System.IO.Path.GetFileName(sourceFile);
        //            processedMsg = "File: " + sourceFileName;
        //            log.Info(processedMsg);
        //            Console.WriteLine(processedMsg);

        //            FileInfo fileInfo = new FileInfo(sourceFile);
        //            long fileLength = fileInfo.Length;
        //            if (fileLength == 0)
        //            {
        //                log.Warn("File " + sourceFile + " is empty. Ignoring this file.");
        //                continue;
        //            }

        //            XmlDocument sourceDoc = Helper.ConvertClaimToXml(sourceFile, CoreConstants.FILE_EXTN_CSV, configFile, tpaId,carrierId);

        //            IDictionary<int, IDictionary<string, object>> tableData = dh.GenerateTableDataFromXml(mapType, sourceDoc, "Claim");

        //            DataTable dtClaim = DataModelHandler.MakeClaimsTable();
        //            long numberOfRowsAdded = dh.FillDataTable(dtClaim, tableData);

        //            foreach (DataRow dr in dtClaim.Rows)
        //            {
        //                dr[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME] = sourceFileName;
        //                dr[CoreConstants.DBCOLUMN_FILE_TYPE_ID] = stateParams[CoreConstants.DBCOLUMN_FILE_TYPE_ID];
        //                dr[CoreConstants.DBCOLUMN_FILE_INSTANCE_ID] = stateParams[CoreConstants.DBCOLUMN_FILE_INSTANCE_ID];
        //                dr[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;

        //                dr[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;

        //                dr[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
        //                dr[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = ClaimConstants.CLAIM_DEFAULT_SERVICE_NUMBER;

        //                dr[CoreConstants.DBCOLUMN_EIN] = ein;
        //                dr[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;

        //                dr[CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE] = ClaimConstants.CLAIM_DENIED_NO;

        //                string providerName = Convert.ToString(dr[CoreConstants.DBCOLUMN_PROVIDER_NAME]);
        //                if (!String.IsNullOrEmpty(providerName))
        //                {
        //                    providerName = providerName.Trim();
        //                    dr[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
        //                }

        //                dr[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;

        //                dr[CoreConstants.DBCOLUMN_EIN] = Helper.RemoveHyphensAndSpaces(Convert.ToString(dr[CoreConstants.DBCOLUMN_EIN]));
        //                dr[CoreConstants.DBCOLUMN_PAYOR_ID] = Helper.RemoveHyphensAndSpaces(Convert.ToString(dr[CoreConstants.DBCOLUMN_PAYOR_ID]));

        //            }


        //            #region insert to db
        //            Helper.SecureData(dtClaim);

        //            long insertCount = dh.InsertBulkData(dtClaim);
        //            processedMsg = "No. of Rows inserted: " + insertCount;
        //            log.Info(processedMsg);
        //            Console.WriteLine(processedMsg);

        //            ClaimHelper.CheckForDuplicateClaims(dh, sourceFileName, insertCount, tpaId, carrierId, ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL);

        //            int updateCountForDentalClaims = dh.UpdateData(TASC_SQLSource.GenUpdateTPAParticipantIdSqlForDentalClaim(tpaId));
        //            #endregion insert to db




        //        }

        //        if (!hasProcessedFile)
        //        {
        //            throw new FileNotFoundException(this.GetType().Name + " did not find any claim file(s) to process. Waiting for claim file...");
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        String errorMsg = "Error in " + this.GetType().Name + ".\r\n" + ex.Message + "\r\n" + ex.StackTrace;
        //        Console.WriteLine(errorMsg);
        //        log.Error(errorMsg);
        //        Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
        //        insertStatus = -1;
        //    }

        //    return insertStatus;
        //}







    }
}
