using System;
using System.Collections;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCFileWriter;
using CXCSecurity.Source.Implementation;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXCCore.StateExecutor.Implementation
{
    public class GenerateExceptionReportState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(GenerateExceptionReportState));


        private static readonly int DEFAULT_NO_OF_DAYS_OF_HISTORY=7;
        private static readonly string DEFAULT_FLAGS_TO_CONSIDER = "INVPART, INVTPAP";
        private static readonly string DEFAULT_SORT_ORDER = "ServiceType, CarrierId, Employer";

       

        protected string mapType = null;
        protected string tpaId = null;
        protected string state = null;
        private string layoutFile = null;
        

        protected string selectSql = null;
        private string finalSortOrder = DEFAULT_SORT_ORDER;

        protected string serviceTypes = null;
        protected string processedFlags = DEFAULT_FLAGS_TO_CONSIDER;
        protected int noOfDaysOfHistory=DEFAULT_NO_OF_DAYS_OF_HISTORY;
        protected string eins = null;
        protected string carriers = null;
        protected string targetFileNameTemplate=null;


        protected override int Run()
        {
            int genStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            StringBuilder processedMsg = null;
            string fileInstanceId = this.fileInstanceId;
            string fileTypeId = this.fileTypeId;
   
            Security cxcSecurity = new Security();
            

            try
            {
                if (this.state == null) //this check is added so that if this class is subclassed, and Init() is called within subclasses's Run(), it does not get executed again
                {
                    Init();
                }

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


                #region get exception data
                SqlWithParameters sqlWithParameters = SQLSource.GenSelectSqlForExceptionReport(tpaId, noOfDaysOfHistory, processedFlags.ToStringList(), serviceTypes.ToStringList(), eins.ToStringList(), carriers.ToStringList());

                DataTable dtException = GetExceptionData(dh, sqlWithParameters);
                processedMsg = new StringBuilder("No. of rows retrieved : ").Append(dtException.Rows.Count);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
                #endregion get exception data

                                
                #region add additional columns
                AddAdditionalColumns(dtException);
                #endregion add additional columns


                if (dtException.Rows.Count > 0)
                {

                    #region massage DataRow
                    foreach (DataRow drException in dtException.Rows)
                    {

                        Helper.UnSecureData(drException);
                        MassageDataRow(drException);
                    }


                    #endregion massage DataRow


                    #region massage Data Table
                    
                    MassageDataTable(dh, dtException);

                    #endregion massage Data Table


                    #region sort Data
                    if (!String.IsNullOrEmpty(finalSortOrder))
                    {
                        DataView view = dtException.DefaultView;
                        view.Sort = finalSortOrder;
                        dtException = view.ToTable();
                    }
                    #endregion sort Data


                    #region map columns
                    dtException = MapColumns(dh, dtException);
                    #endregion map columns


                    #region determine output filename
                    string targetName = DetermineOutputFileName();
                    #endregion determine output filename


                    #region save to file
                    processedMsg = new StringBuilder("No. of rows in Exception Report: ").Append(dtException.Rows.Count);
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);


                    string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
                    string layoutFileNameWithPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFile);

                    string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
                    string outputFileNameWithPath = System.IO.Path.Combine(targetFolder, targetName);
                    SaveToFile(layoutFileNameWithPath, outputFileNameWithPath, dtException);
                    processedMsg = new StringBuilder("Generated outbound Exception file: ").Append(outputFileNameWithPath);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());


                    #endregion save to file

                }      


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                genStatus = -1;
            }

            return genStatus;
        }




        protected virtual void Init()
        {
            this.state = this.LifeCycle.State;
            this.mapType = this.LifeCycle.MapType;
            this.tpaId = this.LifeCycle.TPAId;
            this.layoutFile = this.LifeCycle.ConfigFile;

            StringBuilder msg = new StringBuilder("MapType= ").Append(mapType).Append(", TPAId= ").Append(tpaId).Append(", LayoutFile= ").Append(layoutFile);
            log.Info(msg.ToString());


            string noOfDaysOfHistoryStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_DAYS_IN_HISTORY, false);
            int noOfDaysOfHistory = DEFAULT_NO_OF_DAYS_OF_HISTORY;
            if (!String.IsNullOrEmpty(noOfDaysOfHistoryStr))
            {
                noOfDaysOfHistory = Convert.ToInt32(noOfDaysOfHistoryStr);
            }
            string serviceTypesStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_CHANNELS, false);
            string processedFlagsStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_PROCESSED_FLAGS, false);
            string einsStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_EINS, false);
            string carriersStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_CARRIERS, false);
            string finalSortOrder = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_SORT_ORDER, false);
            
          
            this.serviceTypes = serviceTypesStr;
            this.processedFlags = String.IsNullOrEmpty(processedFlagsStr) ? DEFAULT_FLAGS_TO_CONSIDER : processedFlagsStr;
            this.noOfDaysOfHistory = noOfDaysOfHistory <= 0 ? DEFAULT_NO_OF_DAYS_OF_HISTORY : noOfDaysOfHistory;
            this.eins = einsStr;
            this.carriers = carriersStr;


            this.finalSortOrder = String.IsNullOrEmpty(finalSortOrder) ? DEFAULT_SORT_ORDER : finalSortOrder;

            this.targetFileNameTemplate = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_NAME, true);
            
        }



        protected virtual void AddAdditionalColumns(DataTable dtException)
        {
        }


        protected virtual void MassageDataRow(DataRow drException)
        {
        }


        protected virtual void MassageDataTable(IDataHandler dh, DataTable dtException)
        {

        }


        protected virtual string DetermineOutputFileName()
        {
            string targetFileName = Helper.DetermineOutputFileName(targetFileNameTemplate, tpaId, state);
            return targetFileName;
        }



        protected virtual void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            string fileType = "*" + System.IO.Path.GetExtension(fileNameWithPath); ;

            if (fileType.Equals(CoreConstants.FILE_EXTN_CSV) || fileType.Equals(CoreConstants.FILE_EXTN_TXT) || fileType.Equals(CoreConstants.FILE_EXTN_PRN))
            {
                FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, dtPayload, htblHeader, htblTrailer);
            }
            else
            {
                throw new CXCNotImplementedYetException();
            }
        }


        private DataTable GetExceptionData(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtException = dh.GetDataTable(sqlWithParameters);
            return dtException;
        }


        private DataTable MapColumns(IDataHandler dh, DataTable dtException)
        {
            return dh.GetMappedColumns(dtException, this.mapType, true);
        }

    }
}
