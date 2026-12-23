using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class InsertEmployerRuleState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(InsertEmployerRuleState));

        protected string carrierId = null;
        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        private string layoutFile = null;
        private string srcFileExtension = null;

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
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(mapType))
                {
                    throw new CXCConfigException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs

                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
                bool hasProcessedFile = false;


                foreach (string sourceFileNameWithPath in Directory.EnumerateFiles(sourceFolder, srcFileExtension))
                {
                    try
                    {
                        hasProcessedFile = true;

                        #region read input  file
                        DataTable dtFeed = Helper.ConvertFeedToDataTable(sourceFileNameWithPath, srcFileExtension, layoutFile, tpaId, null);

                        dh.GetTableColumns(dtFeed, mapType);

                        DataTable dtEmployerRule = DataModelHandler.MakeEmployerRuleTable();
                        dh.FillDataTable(dtFeed, dtEmployerRule);
                        #endregion read input  file

                        #region Massasge Data

                        foreach (DataRow drEmployerRule in dtEmployerRule.Rows)
                        {
                            drEmployerRule[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                            drEmployerRule[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = DateTime.Now;
                            drEmployerRule[CoreConstants.DBCOLUMN_RULE_VALUE] = ClaimConstants.EMPLOYER_RULE_VALUE_YES;
                            MassageRuleBeforeInsert(drEmployerRule);
                        }



                        #endregion Massasge Data

                        #region insert to db
                        long insertCount = dh.InsertBulkData(dtEmployerRule);
                        totalInsertCount = totalInsertCount + insertCount;

                        processedMsg = new StringBuilder("No. of Rows inserted: ").Append(insertCount);
                        log.Info(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        #endregion insert to db

                    } 
                    catch (CXCClientException ex)
                    {
                        ex.ExceptionContext.FileNameWithPath = sourceFileNameWithPath;
                        Helper.TakeActionOnClientException(log, ex, this.LifeCycle);
                        returnStatus = -1;
                    }


                }


                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any feed to process.");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    throw new FileNotFoundException(processedMsg.ToString());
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
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                returnStatus = -1;
            }
            return returnStatus;
        }

        protected virtual void MassageRuleBeforeInsert(DataRow drFilter)
        {
        }


        public override void InitFromConfig()
        {

            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            srcFileExtension = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(srcFileExtension))
            {
                srcFileExtension = CoreConstants.FILE_EXTN_PSV;
            }
            else
            {
                srcFileExtension = "*." + srcFileExtension;
            }
            #endregion read SOURCE_INFO params

        }
    }
}
