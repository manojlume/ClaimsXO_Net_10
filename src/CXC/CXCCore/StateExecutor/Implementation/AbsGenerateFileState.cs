using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using CXCFileWriter;
using log4net;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;


namespace CXCCore.StateExecutor.Implementation
{
    public abstract class AbsGenerateFileState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(AbsGenerateFileState));
        private static readonly string IN_MEMORY_TABLE_NAME_DATA= "Data";

     
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;
        protected string state = null;

        
        protected DateTime? forCrossoverDate = null;
        protected DateTime? forBaselineCrossoverDate = null;
        protected DateTime? forBaselineServiceDate = null;
        protected int weeksToGoBackInHistory = 0;

        private string layoutFile = null;
        private string mapType = null;
        
        private string processedFlags = null;
        private string targetFileNameTemplate = null;
        private bool generateFile = true;
        private string sortOrder = null;
        private bool hasImpliedDecimal = true;
        private bool performCleanup = true;

        private readonly IList<int> idList = new List<int>();


        protected override int Run()
        {
            int genStatus = 0;
            IDataHandler dh = DataHandler.Instance;
            StringBuilder msg = null;
             


            string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);

            if (!generateFile)
            {
                return genStatus;
            }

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
                if (String.IsNullOrEmpty(layoutFile))
                {
                    throw new CXCConfigException(CoreConstants.MSG_LAYOUTFILE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs


                msg = new StringBuilder("\nPreparing to Generate File :");
                if (!String.IsNullOrEmpty(serviceType))
                {
                    msg.Append("\n\t for ServiceType= ").Append(serviceType);
                }
                if (forCrossoverDate != null)
                {
                    msg.Append("\n\t for CrossoverDate: ").Append(String.Format(String.Format("{0:MM-dd-yyyy}", forCrossoverDate)));
                }
                else if (forBaselineCrossoverDate != null)
                {
                    msg.Append("\n\t for Crossover Date On or After: ").Append(String.Format(String.Format("{0:MM-dd-yyyy}", forBaselineCrossoverDate)));
                    if (weeksToGoBackInHistory > 0)
                    {
                        msg.Append("\n\tNo. of Weeks To Go Back In History: ").Append(weeksToGoBackInHistory);
                    }
                }
                if (!String.IsNullOrEmpty(processedFlags))
                {
                    msg.Append("\n\tProcessed Flags: ").Append(processedFlags);
                }

                Console.WriteLine(msg);
                log.Info(msg);


                #region get data
                DataTable dtData = GetData(dh, GetSelectSql(processedFlags.ToStringList()));
                msg = new StringBuilder("No. of rows retrieved : ").Append(dtData.Rows.Count);
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());
                #endregion get data



                if (dtData != null && dtData.Rows.Count > 0)
                {
                    #region add additional columns
                    AddAdditionalColumns(dtData);
                    #endregion add additional columns

                    bool hasIdColumn = dtData.Columns.Contains(CoreConstants.DBCOLUMN_ID);

                    #region massage DataRow
                    foreach (DataRow drData in dtData.Rows)
                    {

                        MassageDataRow(drData);

                        if (hasImpliedDecimal)
                        {
                            IList<String> columnNameList = GetNamesOfDecimalColumns();
                            ChangeToImpliedDecimal(drData, columnNameList);
                        }

                        if (hasIdColumn)
                        {
                            idList.Add(Helper.GetIntValue(drData, CoreConstants.DBCOLUMN_ID));
                        }

                        Helper.UnSecureData(drData);
                    }


                    #endregion massage DataRow


                    #region massage Data Table

                    MassageDataTable(dh, dtData);
                    
                    #endregion massage Data Table


                    #region sort Data
                    if (!String.IsNullOrEmpty(sortOrder))
                    {
                        DataView view = dtData.DefaultView;
                        view.Sort = sortOrder;
                        dtData = view.ToTable();
                    }
                    #endregion sort Data


                    #region map columns
                    dtData = MapColumns(dh, dtData);
                    #endregion map columns


                    #region get header and trailer
                    DataTable dtHeader = GetHeader(dtData);
                    DataTable dtTrailer = GetTrailer(dtData);
                    #endregion get header and trailer


                    #region determine output filename
                    string targetName = DetermineOutputFileName();
                    #endregion determine output filename


                    #region save to file
                    int finalDataRowCount = dtData.Rows.Count;
                    msg = new StringBuilder("No. of rows after massaging data: ").Append(finalDataRowCount);
                    log.Info(msg);
                    Console.WriteLine(msg);


                    string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
                    string layoutFileNameWithPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFile);
                    string outputFileNameWithPath = System.IO.Path.Combine(targetFolder, targetName);
                    SaveToFile(layoutFileNameWithPath, outputFileNameWithPath, dtData, dtHeader, dtTrailer);
                    msg = new StringBuilder("Generated file: ").Append(outputFileNameWithPath);
                    log.Info(msg.ToString());
                    Console.WriteLine(msg.ToString());


                    #endregion save to file
                    

                    #region update Checksum table
                    DateTime currentDate = DateTime.Now;
                    DataTable dtCheckSum = GetCheckSumData(outputFileNameWithPath, layoutFileNameWithPath, currentDate, finalDataRowCount);
                    if (dtCheckSum != null && dtCheckSum.Rows.Count > 0)
                    {
                        dh.InsertBulkData(dtCheckSum);
                    }
                    #endregion update Checksum table


                    if (performCleanup)
                    {
                        PerformCleanup(dh);
                    }

                    PerformPostGenUpdate(dh, idList);
                }
                else
                {
                    string processedMsg = CoreConstants.MSG_NO_DATA_TO_PROCESS;
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                }


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                genStatus = -1;
            }

            return genStatus;
        }


        public override void InitFromConfig()
        {
            /*
            <GENERATE_REPORT>
                <FILTER>
                    <SERVICE_TYPE/> 
                    <FOR_DATE/>  <!-- default: null --> 
                    <BASELINE_DATE/>  <!-- default: null --> 
                    <WEEKS_IN_HISTORY/>  <!-- default: 0 --> 
                    <PROCESSED_FLAGS/> 
                    <SORT_ORDER/>
                </FILTER>
             
                
          
                <FLAGS>
                  <GENERATE_FEED/> <!-- default: True --> 
                  <HAS_IMPLIED_DECIMAL/> <!-- default: True --> 
                  <PERFORM_CLEANUP/> <!-- default: True --> 
                </FLAGS>
            
                <TARGET_INFO>
                    <FILE_NAME/>
                </TARGET_INFO>
                            
           </GENERATE_REPORT>
           */


            this.state = this.LifeCycle.State;
            this.mapType = this.LifeCycle.MapType;
            this.tpaId = this.LifeCycle.TPAId;
            this.carrierId = this.LifeCycle.CarrierId;
            this.layoutFile = this.LifeCycle.ConfigFile;


            #region read FILTER params

            serviceType = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FILTER), CoreConstants.CONFIG_PARAM_SERVICE_TYPE, false);

            string forDateStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FILTER), CoreConstants.CONFIG_PARAM_FOR_DATE, false);
            if (!String.IsNullOrEmpty(forDateStr))
            {
                forCrossoverDate = Convert.ToDateTime(forDateStr);
            }


            string baselineCrossoverDateStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FILTER), CoreConstants.CONFIG_PARAM_BASELINE_DATE, false);
            if (!String.IsNullOrEmpty(baselineCrossoverDateStr))
            {
                forBaselineCrossoverDate = Convert.ToDateTime(baselineCrossoverDateStr);
            }


            string baselineServiceDateStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FILTER), CoreConstants.CONFIG_PARAM_BASELINE_SERVICE_DATE, false);
            if (!String.IsNullOrEmpty(baselineServiceDateStr))
            {
                forBaselineServiceDate = Convert.ToDateTime(baselineServiceDateStr);
            }

            string weeksToGoBackInHistoryStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FILTER), CoreConstants.CONFIG_PARAM_WEEKS_IN_HISTORY, false);
            if (!String.IsNullOrEmpty(weeksToGoBackInHistoryStr))
            {
                weeksToGoBackInHistory = Convert.ToInt32(weeksToGoBackInHistoryStr);
            }
            if (String.IsNullOrEmpty(weeksToGoBackInHistoryStr) || weeksToGoBackInHistory <= 0)
            {
                weeksToGoBackInHistory = 0;
            }
            processedFlags = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FILTER), CoreConstants.CONFIG_PARAM_PROCESSED_FLAGS, false);



            string sortOrderStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_SORT_ORDER, false);
            if (!String.IsNullOrEmpty(sortOrderStr))
            {
                sortOrder = sortOrderStr;
            }
            #endregion read FILTER params


            #region read FLAGS params

            string hasImpliedDecimalStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_HAS_IMPLIED_DECIMAL, false);
            if (!String.IsNullOrEmpty(hasImpliedDecimalStr))
            {
                hasImpliedDecimal = Convert.ToBoolean(hasImpliedDecimalStr);
            }


            string generateFileStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_GENERATE_FILE, false);
            if (!String.IsNullOrEmpty(generateFileStr))
            {
                generateFile = Convert.ToBoolean(generateFileStr);
            }


            string performCleanupStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_PERFORM_CLEANUP, false);
            if (!String.IsNullOrEmpty(performCleanupStr))
            {
                performCleanup = Convert.ToBoolean(performCleanupStr);
            }
            #endregion read FLAGS params


            #region read TARGET_INFO params
            targetFileNameTemplate = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_NAME, true);
            #endregion read TARGET_INFO params


            StringBuilder msg = new StringBuilder("MapType= ").Append(mapType).Append(", TPAId= ").Append(tpaId).Append(", LayoutFile= ").Append(layoutFile);


            log.Info(msg.ToString());

            if (generateFile && String.IsNullOrEmpty(processedFlags))
            {
                msg = new StringBuilder("ProcessedFlags config param is not set");
                Console.WriteLine(msg.ToString());
                log.Info(msg.ToString());
                throw new CXCConfigException(CoreConstants.MSG_MISSING_CONFIG_PARAMS);
            }


        }


        protected abstract SqlWithParameters GetSelectSql(IList<String> processedFlags);


        protected virtual void PerformPostGenUpdate(IDataHandler dh, IList<int> idList)
        {
        }


        protected virtual void AddAdditionalColumns(DataTable dtData)
        {
        }


       

        
        protected virtual void MassageDataRow(DataRow dtData)
        {
        }


        protected virtual void MassageDataTable(IDataHandler dh, DataTable dtData)
        {

        }


        protected virtual string DetermineOutputFileName()
        {
            string targetFileName = Helper.DetermineOutputFileName(targetFileNameTemplate, tpaId, this.LifeCycle.CarrierId, this.LifeCycle.EIN, state);
            return targetFileName;
        }


       
        protected virtual void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtData, DataTable dtHeader = null, DataTable dtTrailer = null)
        {
            DataTable[] eligibilityPayLoad = new DataTable[3];
            eligibilityPayLoad[0] = dtHeader;
            eligibilityPayLoad[1] = dtData;
            eligibilityPayLoad[2] = dtTrailer;

            FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, eligibilityPayLoad);
        
        }


        protected virtual void PerformCleanup(IDataHandler dh)
        {
        }


        protected virtual DataTable GetHeader(DataTable dtData)
        {
            return null;
        }


        protected virtual DataTable GetTrailer(DataTable dtData)
        {
            return null;
        }


        protected virtual DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate, int recordCount)
        {
            return null;
        }


        protected virtual IList<String> GetNamesOfDecimalColumns()
        {
            return null;
        }

        private DataTable GetData(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtData = dh.GetDataTable(sqlWithParameters);
            dtData.TableName = IN_MEMORY_TABLE_NAME_DATA;
            return dtData;
        }


        private DataTable MapColumns(IDataHandler dh, DataTable dtData)
        {
            return dh.GetMappedColumns(dtData, this.mapType, true);

        }


        protected void ChangeToImpliedDecimal(DataRow drData, IList<String> columnNameList)
        {
            if (columnNameList != null)
            {
                foreach (string columnName in columnNameList)
                {
                    Helper.ChangeToImpliedDecimal(drData, columnName);
                }
            }
        }
    }
}
