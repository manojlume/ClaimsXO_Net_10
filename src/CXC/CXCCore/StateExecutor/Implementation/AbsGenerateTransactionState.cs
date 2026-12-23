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
    public abstract class AbsGenerateTransactionState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(AbsGenerateTransactionState));

        protected string mapType = null;
        protected string tpaId = null;
        protected string state = null;
        protected string targetFileNameTemplate = null;

        protected bool isIncludeNoteDetails = false;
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

                #region get transaction data
                SqlWithParameters sqlWithParameters = GetSelectSql();
                DataTable dtTransactions = GetTransactionsData(dh, sqlWithParameters);
                processedMsg = new StringBuilder("No. of rows retrieved : ").Append(dtTransactions.Rows.Count);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());

                #endregion get transaction data

                if (dtTransactions.Rows.Count > 0)
                {
                    #region add additional columns
                    AddAdditionalColumns(dtTransactions);
                    #endregion add additional columns


                    #region get additional Transaction data
                    GetAdditionalData(dh);
                    #endregion get additional Transaction data

                    #region massage DataRow
                    foreach (DataRow drTransaction in dtTransactions.Rows)
                    {

                        Helper.UnSecureData(drTransaction);
                        MassageDataRow(drTransaction);
                    }


                    #endregion massage DataRow


                    #region massage Data Table

                    MassageDataTable(dh, dtTransactions);

                    #endregion massage Data Table


                    #region sort Data
                    if (!String.IsNullOrEmpty(finalSortOrder))
                    {
                        DataView view = dtTransactions.DefaultView;
                        view.Sort = finalSortOrder;
                        dtTransactions = view.ToTable();
                    }
                    #endregion sort Data


                    #region map columns
                    dtTransactions = MapColumns(dh, dtTransactions);
                    #endregion map columns


                    #region determine output filename
                    string targetName = DetermineOutputFileName();
                    #endregion determine output filename


                    #region save to file
                    processedMsg = new StringBuilder("No. of rows in file: ").Append(dtTransactions.Rows.Count);
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);


                    string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
                    string layoutFileNameWithPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFile);
                    string outputFileNameWithPath = System.IO.Path.Combine(targetFolder, targetName);
                    SaveToFile(layoutFileNameWithPath, outputFileNameWithPath, dtTransactions);
                    processedMsg = new StringBuilder("Generated outbound file: ").Append(outputFileNameWithPath);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());


                    #endregion save to file



                    #region update Checksum table
                    DateTime currentDate = DateTime.Now;
                    DataTable dtCheckSum = GetCheckSumData(outputFileNameWithPath, layoutFileNameWithPath, currentDate);
                    if (dtCheckSum != null && dtCheckSum.Rows.Count > 0)
                    {
                        dh.InsertBulkData(dtCheckSum);
                    }
                    #endregion update Checksum table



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


        protected virtual string DetermineOutputFileName()
        {
            string targetFileName = Helper.DetermineOutputFileName(targetFileNameTemplate, tpaId, this.LifeCycle.CarrierId, this.LifeCycle.EIN, state);
            return targetFileName;
        }


        public override void InitFromConfig()
        {
            this.state = this.LifeCycle.State;
            this.mapType = this.LifeCycle.MapType;
            this.tpaId = this.LifeCycle.TPAId;
            this.layoutFile = this.LifeCycle.ConfigFile;

            StringBuilder msg = new StringBuilder("MapType= ").Append(mapType).Append(", TPAId= ").Append(tpaId).Append(", LayoutFile= ").Append(layoutFile);
            log.Info(msg.ToString());

            this.finalSortOrder = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_SORT_ORDER, false);

            this.targetFileNameTemplate = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_NAME, true);

            string includeNoteDetailsStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_INCLUDE_NOTE_DETAILS, false);
            if (!String.IsNullOrEmpty(includeNoteDetailsStr))
            {
                isIncludeNoteDetails = Convert.ToBoolean(includeNoteDetailsStr);
            }

        }

        protected virtual void AddAdditionalColumns(DataTable dtTransactions)
        {
        }


        protected virtual void GetAdditionalData(IDataHandler dh = null)
        {

        }


        protected virtual DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        {
            return null;
        }

        protected virtual void MassageDataRow(DataRow drTransaction)
        {
        }


        protected virtual void MassageDataTable(IDataHandler dh, DataTable dtTransactions)
        {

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


        private DataTable GetTransactionsData(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtTransactions = dh.GetDataTable(sqlWithParameters);
            return dtTransactions;
        }


        private DataTable MapColumns(IDataHandler dh, DataTable dtTransactions)
        {
            return dh.GetMappedColumns(dtTransactions, this.mapType, true);
        }



    }
}
