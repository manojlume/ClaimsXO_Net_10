using System;
using System.Collections;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCFileWriter;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXCCore.StateExecutor.Implementation
{
    public abstract class AbsGenerateReportState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(AbsGenerateReportState));

        protected string mapType = null;
        protected string tpaId = null;
        protected string state = null;
        protected string targetFileNameTemplate = null;

        private string layoutFile = null;
        private string finalSortOrder = null;



        protected override int Run()
        {
            int genStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            StringBuilder processedMsg = null;
            string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);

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


                #region get exception data
                SqlWithParameters sqlWithParameters = GetSelectSql();
                DataTable dtReport = GetReportData(dh, sqlWithParameters);
                processedMsg = new StringBuilder("No. of rows retrieved : ").Append(dtReport.Rows.Count);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
                #endregion get exception data


                if (dtReport.Rows.Count > 0)
                {
                    #region add additional columns
                    AddAdditionalColumns(dtReport);
                    #endregion add additional columns

                    #region massage DataRow
                    foreach (DataRow drReport in dtReport.Rows)
                    {

                        Helper.UnSecureData(drReport);
                        MassageDataRow(drReport);
                    }


                    #endregion massage DataRow


                    #region massage Data Table

                    MassageDataTable(dh, dtReport);

                    #endregion massage Data Table


                    #region sort Data
                    if (!String.IsNullOrEmpty(finalSortOrder))
                    {
                        DataView view = dtReport.DefaultView;
                        view.Sort = finalSortOrder;
                        dtReport = view.ToTable();
                    }
                    #endregion sort Data


                    #region map columns
                    dtReport = MapColumns(dh, dtReport);
                    #endregion map columns


                    #region determine output filename
                    string targetName = DetermineOutputFileName();
                    #endregion determine output filename


                    #region save to file
                    processedMsg = new StringBuilder("No. of rows in Report: ").Append(dtReport.Rows.Count);
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);


                    string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
                    string layoutFileNameWithPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFile);
                    string outputFileNameWithPath = System.IO.Path.Combine(targetFolder, targetName);
                    SaveToFile(layoutFileNameWithPath, outputFileNameWithPath, dtReport);
                    processedMsg = new StringBuilder("Generated outbound Report file: ").Append(outputFileNameWithPath);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());


                    #endregion save to file

                    UpdateDataBeforeExit(dh, tpaId);
                }


            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                genStatus = -1;
            }

            return genStatus;
        }


        

        
        protected abstract SqlWithParameters GetSelectSql();


        public override void InitFromConfig()
        {
            this.state = this.LifeCycle.State;
            this.mapType = this.LifeCycle.MapType;
            this.tpaId = this.LifeCycle.TPAId;
            this.layoutFile = this.LifeCycle.ConfigFile;

            StringBuilder msg = new StringBuilder("MapType= ").Append(mapType).Append(", TPAId= ").Append(tpaId).Append(", LayoutFile= ").Append(layoutFile);
            log.Info(msg.ToString());

            this.targetFileNameTemplate = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_NAME, true);
            this.finalSortOrder = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_SORT_ORDER, false);

        }


        protected virtual void AddAdditionalColumns(DataTable dtReport)
        {
        }


        protected virtual void MassageDataRow(DataRow drReport)
        {
        }


        protected virtual void MassageDataTable(IDataHandler dh, DataTable dtReport)
        {

        }


        protected virtual string DetermineOutputFileName()
        {
            string targetFileName = Helper.DetermineOutputFileName(targetFileNameTemplate, tpaId, this.LifeCycle.CarrierId, this.LifeCycle.EIN, state);
            return targetFileName;
        }


        protected virtual void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            string fileType = "*" + System.IO.Path.GetExtension(fileNameWithPath);

            if (fileType.Equals(CoreConstants.FILE_EXTN_CSV) || fileType.Equals(CoreConstants.FILE_EXTN_PSV) || fileType.Equals(CoreConstants.FILE_EXTN_TXT) || fileType.Equals(CoreConstants.FILE_EXTN_PRN) || fileType.Equals(CoreConstants.FILE_EXTN_MBI))
            {
                FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, dtPayload, htblHeader, htblTrailer);
            }
            else
            {
                throw new CXCNotImplementedYetException();
            }
        }


        protected virtual void UpdateDataBeforeExit(IDataHandler dh, string tpaId)
        {
        }


        private DataTable GetReportData(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtReport = dh.GetDataTable(sqlWithParameters);
            return dtReport;
        }


        private DataTable MapColumns(IDataHandler dh, DataTable dtReport)
        {
            return dh.GetMappedColumns(dtReport, this.mapType, true);
        }

    }
}
