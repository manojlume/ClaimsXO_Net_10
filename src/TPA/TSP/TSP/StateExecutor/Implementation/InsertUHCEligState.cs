
using System;
using System.Data;
using System.IO;
using System.Text;
using CXC.TSP.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;


namespace CXC.TSP.StateExecutor.Implementation
{
    class InsertUHCEligState : LifeCycleStateExecutor
    {

        protected static ILog log = LogManager.GetLogger(typeof(InsertUHCEligState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        private string layoutFile = null;

        private string srcFileExtension = null;
        protected string dateFormatInSourceFile = null;

    

        protected override int Run()
        {

            int returnStatus = 0;
            long totalInsertCount = 0;
            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;

            try
            {
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new ApplicationException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(mapType))
                {
                    throw new ApplicationException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs

                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
                Security cxcSecurity = new Security();
                bool hasProcessedFile = false;


                string[] feedFiles = Directory.GetFiles(sourceFolder, srcFileExtension);
                if (feedFiles != null && feedFiles.Length > 0)
                {
                    string deleteSql = TSP_SQLSource.GenDeleteEligSql(tpaId, carrierId);

                    int deleteCount = dh.DeleteData(deleteSql);

                    processedMsg = new StringBuilder("No. of Rows deleted: ").Append(deleteCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                }



                foreach (string sourceFile in Directory.EnumerateFiles(sourceFolder, srcFileExtension))
                {
                    hasProcessedFile = true;

                    string sourceFileName = System.IO.Path.GetFileName(sourceFile);
                    
                    #region read input  file
                    DataTable dtFeed = Helper.ConvertFeedToDataTable(sourceFile, srcFileExtension, layoutFile, tpaId, carrierId);
                    dh.GetTableColumns(dtFeed, mapType);

                    DataTable dtElig = DataModelHandler.MakeEligibilityTable();
                    long numberOfRowsAdded = dh.FillDataTable(dtFeed, dtElig, dateFormatInSourceFile);
                    #endregion read input  file

                    #region Massasge Data

                    foreach (DataRow drElig in dtElig.Rows)
                    {
                        drElig[CoreConstants.DBCOLUMN_SOURCE_FILE_NAME] = sourceFileName;
                        drElig[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                        drElig[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
                        drElig[CoreConstants.DBCOLUMN_ACCOUNT] = ClaimConstants.ACCOUNT_TYPE_MEDICARE;
                        drElig[CoreConstants.DBCOLUMN_IS_STATIC] = ClaimConstants.IS_STATIC_NO;
                        drElig[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE] = DateTime.Now;

                        drElig[CoreConstants.DBCOLUMN_CHANNEL] = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;

                        SetToUpper(drElig, CoreConstants.DBCOLUMN_MEMBER_FIRST_NAME);
                        SetToUpper(drElig, CoreConstants.DBCOLUMN_MEMBER_LAST_NAME);
                        SetToUpper(drElig, CoreConstants.DBCOLUMN_RESIDENCE_ADDRESS_1);
                        SetToUpper(drElig, CoreConstants.DBCOLUMN_RESIDENCE_ADDRESS_2);
                        SetToUpper(drElig, CoreConstants.DBCOLUMN_RESIDENCE_CITY);
                        SetToUpper(drElig, CoreConstants.DBCOLUMN_RESIDENCE_STATE);
                        SetToUpper(drElig, CoreConstants.DBCOLUMN_RESIDENCE_ZIP);
                        SetToUpper(drElig, CoreConstants.DBCOLUMN_PAYEE_FIRST_NAME);
                        SetToUpper(drElig, CoreConstants.DBCOLUMN_PAYEE_LAST_NAME);
                    }

                    #endregion Massasge Data

                    #region insert to db
                    Helper.SecureData(dtElig);

                    long insertCount = dh.InsertBulkData(dtElig);
                    totalInsertCount = totalInsertCount + insertCount;

                    processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    #endregion insert to db
                }


                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any feed to process.");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    returnStatus = -1;
                }
                else
                {
                    processedMsg = new StringBuilder("Total no. of rows inserted =").Append(totalInsertCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                }

                
            }

            catch (Exception ex)
            {
                StringBuilder errorMsg = new StringBuilder("Error in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg.ToString(), this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                returnStatus = -1;
            }
            return returnStatus;
        }



        public override void InitFromConfig()
        {

            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            srcFileExtension = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(srcFileExtension))
            {
                srcFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                srcFileExtension = "*." + srcFileExtension;
            }
            #endregion read SOURCE_INFO params

        }


         private void SetToUpper(DataRow drElig, string columnName)
        {
            string value = Helper.GetStringValue(drElig, columnName);

            if (!String.IsNullOrEmpty(value))
            {
                drElig[columnName] = value.ToUpper();
            }
        }
    }

}
