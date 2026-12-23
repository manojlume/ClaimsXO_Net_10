using System;
using CXCCore;
using CXCCore.Utility;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using log4net;
using System.Data;
using System.Linq;
using System.Text;
using System.IO;
using CXCCore.StateExecutor.Implementation;
using System.Collections.Generic;
using CXC.PayFlex.Utility;
using CXCCore.Utility.CustomException;


namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class ProcessChannelOnlyFilterState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(ProcessChannelOnlyFilterState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        private string layoutFile = null;
        private string fileExtension = null;


        protected override int Run()
        {

            int insertStatus = 0;

            StringBuilder processedMsg = null;
            IDataHandler dh = DataHandler.Instance;

            try
            {

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                #endregion validate inputs

                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);

                bool hasProcessedFile = false;


                foreach (string sourceFile in Directory.EnumerateFiles(sourceFolder, fileExtension))
                {
                    hasProcessedFile = true;

                    string sourceFileName = System.IO.Path.GetFileName(sourceFile);

                    #region reset channel-specific info
                    int resetRecordCount = dh.UpdateData(PayFlex_SQLSource.GenResetEmployerSqlForChannelOnlyFilter(tpaId));
                    log.Info("Reset PlanType in Eligibility table for " + resetRecordCount + " claim rows");
                    Console.WriteLine("Reset PlanType in Eligibility table for " + resetRecordCount + " claim rows");
                    #endregion reset channel-specific info

                    processedMsg = new StringBuilder("File: ").Append(sourceFileName);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());


                    FileInfo fileInfo = new FileInfo(sourceFile);
                    long fileLength = fileInfo.Length;
                    if (fileLength == 0)
                    {
                        processedMsg = new StringBuilder("File ").Append(sourceFile).Append(" is empty. Ignoring this file.");
                        log.Warn(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        continue;
                    }

                    #region read input filter file
                    DataTable dtChannelOnlyFilter = Helper.ConvertClaimToDataTable(sourceFile, fileExtension, layoutFile, tpaId, carrierId);
                    processedMsg = new StringBuilder("No. of rows in source file : ").Append(dtChannelOnlyFilter.Rows.Count);
                    Console.WriteLine(processedMsg.ToString());
                    log.Info(processedMsg.ToString());
                    if (dtChannelOnlyFilter.Rows.Count == 0)
                    {
                        continue;
                    }
                    #endregion read input filter file

                    
                    #region massage data
                    HashSet<String> einsInChannelOnlyFilter = new HashSet<String>();
                    foreach (DataRow drChannelOnlyFilter in dtChannelOnlyFilter.Rows)
                    {
                        einsInChannelOnlyFilter.Add(drChannelOnlyFilter.Field<string>(CoreConstants.DBCOLUMN_EIN));
                    }

                    if (einsInChannelOnlyFilter != null)
                    {
                        int updatedRecordCount = dh.UpdateData(PayFlex_SQLSource.GenUpdateEmployerSqlForChannelOnlyFilter(tpaId, einsInChannelOnlyFilter.ToList<String>()));
                        log.Info("Updated PlanType in Eligibility table for " + updatedRecordCount + " claim rows");
                        Console.WriteLine("Updated PlanType in Eligibility table for " + updatedRecordCount + " claim rows");
                    }
                    #endregion massage data

                }

                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" Did not find any feed to process.");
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
            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;

            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            fileExtension = ParamReader.GetStateParamValue(tpaId, string.Empty, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(fileExtension))
            {
                fileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                fileExtension = "*." + fileExtension;
            }
            #endregion read SOURCE_INFO params
        }
    }
}
