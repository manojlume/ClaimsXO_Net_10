using System;
using System.Data;
using System.IO;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXCCore.StateExecutor.Implementation
{
    public class InsertGroupMapState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertGroupMapState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        private string layoutFile = null;
        private string groupMapFileExtension = null;
         

        protected override int Run()
        {

            int insertStatus = 0;
            long totalInsertCount = 0;
       
            StringBuilder processedMsg = null;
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

                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
               
                bool hasProcessedFile = false;

                 
                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, groupMapFileExtension))
                {
                    try
                    {
                        hasProcessedFile = true;

                        string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
                     
                        processedMsg = new StringBuilder("File: ").Append(sourceFileName);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());


                        FileInfo fileInfo = new FileInfo(sourceFileNameWithPath);
                        long fileLength = fileInfo.Length;
                        if (fileLength == 0)
                        {
                            processedMsg = new StringBuilder("File ").Append(sourceFileNameWithPath).Append(" is empty. Ignoring this file.");
                            log.Warn(processedMsg.ToString());
                            Console.WriteLine(processedMsg.ToString());
                            continue;
                        }

                        #region read input groupmap file
                        DataTable dtGroupMap = GetGroupMap(dh, sourceFileNameWithPath, groupMapFileExtension, layoutFile);
                        processedMsg = new StringBuilder("No. of rows in source file : ").Append(dtGroupMap.Rows.Count);
                        Console.WriteLine(processedMsg.ToString());
                        log.Info(processedMsg.ToString());
                        if (dtGroupMap.Rows.Count == 0)
                        {
                            continue;
                        }
                        #endregion read input groupmap file


                        #region massage data before insert
                        foreach (DataRow drGroupMap in dtGroupMap.Rows)
                        {
                            drGroupMap[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                        }
                        #endregion massage data before insert
                    
                        #region insert to db

                        long insertCount = dh.InsertBulkData(dtGroupMap);
                        totalInsertCount = totalInsertCount + insertCount;

                        processedMsg = new StringBuilder("No. of rows inserted in GroupMap = ").Append(insertCount);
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
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" Did not find any feed to process.");
                    throw new FileNotFoundException(processedMsg.ToString());
                }
                else
                {

                    processedMsg = new StringBuilder("Total no. of rows inserted in GroupMap = ").Append(totalInsertCount);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                }


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                insertStatus = -1;
            }

            return insertStatus;
        }

  
        protected virtual DataTable GetGroupMap(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
            DataTable dtGroupMapFeed = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, carrierId);
            
            dh.GetTableColumns(dtGroupMapFeed, mapType);
             
            DataTable dtGroupMap = DataModelHandler.MakeGroupMapTable();
            long numberOfRowsAdded = dh.FillDataTable(dtGroupMapFeed, dtGroupMap);
            return dtGroupMap;
        }
         

         public override void InitFromConfig()
        {

        

            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;

            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            groupMapFileExtension = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(groupMapFileExtension))
            {
                groupMapFileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                groupMapFileExtension = "*." + groupMapFileExtension;
            }
             

            #endregion read SOURCE_INFO params


        }

  
    }
}
