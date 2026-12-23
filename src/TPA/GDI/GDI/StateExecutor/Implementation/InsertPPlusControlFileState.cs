using System;
using System.Data;
using System.IO;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;


namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertPPlusControlFileState : LifeCycleStateExecutor
    {
        protected static ILog log = LogManager.GetLogger(typeof(InsertPPlusControlFileState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        private string layoutFileName = null;

        private string controlFileExtension = CoreConstants.FILE_EXTN_CSV;
        private string dateFormatInSourceFile = CoreConstants.DATE_FORMAT_FOUR_DIGIT_YEAR_LAST_WITH_SLASH;
        private string targetSystem = ClaimConstants.TARGET_SYSTEM_POWERPLUS;

        protected override int Run()
        {

            int insertStatus = 0;
            long totalInsertCount = 0;
            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;

            try
            {

               
                state = this.LifeCycle.State;
                mapType = this.LifeCycle.MapType;
                tpaId = this.LifeCycle.TPAId;
                carrierId = this.LifeCycle.CarrierId;
               
                layoutFileName = this.LifeCycle.ConfigFile;

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                #endregion validate inputs


                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
                Security cxcSecurity = new Security();
                bool hasProcessedFile = false;

         
                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, controlFileExtension))
                {
                    hasProcessedFile = true;

                    string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
      
                    DataTable dtControlFeed = Helper.ConvertClaimToDataTable(sourceFileNameWithPath, controlFileExtension, layoutFileName, tpaId, carrierId);
                    dh.GetTableColumns(dtControlFeed, mapType);
                    DataTable dtControl = DataModelHandler.MakeControlTable();
                    long numberOfRowsAdded = dh.FillDataTable(dtControlFeed, dtControl, dateFormatInSourceFile);

                    foreach (DataRow drClient in dtControl.Rows)
                    {
                        drClient[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                        drClient[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
                        drClient[CoreConstants.DBCOLUMN_TARGET_SYSTEM] = targetSystem;
                    }

                    #region insert to db
                    Helper.SecureData(dtControl);

                    long insertCount = dh.InsertBulkData(dtControl);
                    totalInsertCount = totalInsertCount + insertCount;

                    processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    #endregion insert to db
                }

                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any PPLUS control file(s) to process. Waiting for clien file...");
                    throw new FileNotFoundException(processedMsg.ToString());
                }
            }
            catch (Exception ex)
            {
                StringBuilder errorMsg = new StringBuilder("Error in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg.ToString(), this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                insertStatus = -1;
            }

            return insertStatus;
        }


    
    
    }
}
