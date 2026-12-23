using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCFileWriter;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXCCore.StateExecutor.Implementation
{
    public class GenerateXOFilterState : LifeCycleStateExecutor
    {

        //For Xml File Format
        private static readonly string FIELD_TRANSACTION_TYPE = "TransactionType";
        private static readonly string FIELD_UNIQUE_IDENTIFIER = "UniqueIdentifier";
        private static readonly string FIELD_CURRENT_DATE_TIME = "CurrentDateTime";
        private static readonly string FIELD_NUMBER_OF_RECORDS = "NumRecords";

        private static readonly string FIELD_VALUE_TRANSACTION_TYPE_XOFILTER = "XOFilter";

        private static readonly string FIELD_DOCUMENT_ROOT = "CrossOverFilter";
        private static readonly string FIELD_HEADER_GROUP = "Header";
        private static readonly string FIELD_TRAILER_GROUP = "Trailer";
        private static readonly string FIELD_PAYLOAD_GROUP = "FilterPayload";
        private static readonly string FIELD_PAYLOAD_ITEM = "FilterRecord";


        //For Delmited File Format
        private static readonly string DEFAULT_DELIMITER = ",";



        protected static readonly ILog log = LogManager.GetLogger(typeof(GenerateXOFilterState));

      
        private readonly bool includeHeader = true;
        private readonly bool includeTrailer = false;

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string ein = null;
        protected string serviceType = null;
        private string layoutFileName = null;
        private string fileFormat = CXCFileWriter.Constants.FILE_FORMAT_TEXT_FIXED_WIDTH;
        private string delimiter = DEFAULT_DELIMITER;
        protected string sortOrder = null;
        protected int planEndYear = 0;

        protected string targetFileName = null;
        protected string dateFormatInTargetFile = null;
        private List<string> carrierIdList = null;

        
            
        protected override int Run()
        {
            IDataHandler dh = DataHandler.Instance;

            int returnStatus = 0;
            StringBuilder processedMsg = null;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            if (!String.IsNullOrEmpty(ein))
            {
                msg.Append(", EIN= ").Append(ein);
            }
            msg.Append(", MapType= ").Append(mapType).Append(", LayoutFile= ").Append(layoutFileName);
            log.Info(msg.ToString());

            try
            {
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(mapType))
                {
                    throw new CXCConfigException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(layoutFileName))
                {
                    throw new CXCConfigException(CoreConstants.MSG_LAYOUTFILE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs

             
                #region get xofilter data
                IDictionary<int, Hashtable> htblParticipant = GetParticipantData(dh);
                #endregion get xofilter data
                

                #region massage data 
                int recordCount = 0;

                foreach (int curRow in htblParticipant.Keys)
                {
                    Hashtable tableRowData = htblParticipant[curRow];
                    MassageXOFNode(tableRowData);
                    
                    recordCount++;
                }


                processedMsg = new StringBuilder("No. of ").Append( carrierId).Append( " Participants under TPA " ).Append( tpaId ).Append( " : " ).Append( htblParticipant.Count);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
                #endregion massage data


                if (recordCount > 0)
                {
                    #region map columns
                    htblParticipant = MapColumns(dh, htblParticipant);
                    #endregion map columns


                    #region add header details
                    Hashtable htblHeader = null;
                    if (includeHeader)
                    {
                        htblHeader = GetHeaderDetails(htblParticipant, recordCount);
                    }
                    #endregion add header details


                    #region add trailer details
                    Hashtable htblTrailer = null;
                    if (includeTrailer)
                    {
                        htblTrailer = GetTrailerDetails(htblParticipant, recordCount);
                    }
                    #endregion add header details


                    #region determine output filename
                    string targetName = DetermineOutputFileName();
                    #endregion determine output filename


                    #region save to file
                    string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
                    string layoutFileNameWithPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFileName);
                    string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
                    string outputFileNameWithPath = System.IO.Path.Combine(targetFolder, targetName);

                    SaveToFile(layoutFileNameWithPath, outputFileNameWithPath, htblParticipant, htblHeader, htblTrailer);

                    processedMsg = new StringBuilder("Generated outbound XOFilter file");
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());
                    #endregion save to file
                }
                else
                {
                    StringBuilder errorMsg = new StringBuilder("Filter file for ").Append(carrierId ).Append( " was not generated ");
                    throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() });
                }
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                returnStatus = -1;
            }

            return returnStatus;

        }

        
        public override void InitFromConfig()
        {

            /*
               <GEN_XOF>
                    
                    <TARGET_INFO>
                        <DATE_FORMAT/>   <!-- default: yyMMdd -->
                        <CARRIERS/>
                        <FORMAT/>        <!-- default: FILE_FORMAT_XML -->
                        <DELIMITER/>     <!-- default: , -->  
                        <FILE_NAME/>
                        <SORT_ORDER/>
        
                    </TARGET_INFO>
                 
                    
                  
                </GEN_XOF>
                */


            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
            ein = this.LifeCycle.EIN;
            serviceType = this.LifeCycle.ServiceType;
            layoutFileName = this.LifeCycle.ConfigFile;

            #region read TARGET_INFO params
            dateFormatInTargetFile = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_DATE_FORMAT, false);

            carrierIdList = GetListOfCarrierIdsSupportedForThisClaim(carrierId);

            fileFormat = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_FORMAT, false);

            delimiter = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FIELD_DELIMITER, false);


            if (String.IsNullOrEmpty(dateFormatInTargetFile))
            {
                dateFormatInTargetFile = CoreConstants.DATE_FORMAT_YEAR_FIRST;
            }
            targetFileName = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_NAME, true);

            sortOrder = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_SORT_ORDER, false);

            string planEndYearStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_PLAN_END_YEAR, false);
            if (!String.IsNullOrEmpty(planEndYearStr))
            {
                planEndYear = Convert.ToInt16(planEndYearStr);
            }
            #endregion read TARGET_INFO params
        }


        private List<string> GetListOfCarrierIdsSupportedForThisClaim(string carrierId)
        {
            string carrierIds = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_CARRIERS, false);
            List<string> idList = new List<string>();
            if (!String.IsNullOrEmpty(carrierIds))
            {
                idList = new List<string>(carrierIds.Split(','));
            }
            else
            {
                idList.Add(carrierId);
            }
            return idList;
        }
        

        

        protected virtual IDictionary<int, Hashtable> GetParticipantData(IDataHandler dh)
        {

            SqlWithParameters sqlWithParameters = SQLSource.GenSelectSqlForParticipants(tpaId, carrierIdList, ein, sortOrder, planEndYear);
            IDictionary<int, Hashtable> tableData = dh.GetData(sqlWithParameters);
            return tableData;
        }

        
        protected virtual void MassageXOFNode(Hashtable tableRowData)
        {
            object startDateObj = tableRowData[CoreConstants.DBCOLUMN_START_DATE];
            DateTime startDate = Convert.ToDateTime(startDateObj);
            string startDateStr = String.Format(String.Format("{0:" + dateFormatInTargetFile + "}", startDate));
            tableRowData[CoreConstants.DBCOLUMN_START_DATE] = startDateStr;

            object endDateObj = tableRowData[CoreConstants.DBCOLUMN_END_DATE];
            DateTime endDate = Convert.ToDateTime(endDateObj);
            string endDateStr = String.Format(String.Format("{0:" + dateFormatInTargetFile + "}", endDate));
            tableRowData[CoreConstants.DBCOLUMN_END_DATE] = endDateStr;

            object runOutEndDateObj = tableRowData[CoreConstants.DBCOLUMN_RUN_OUT_DATE];
            DateTime runOutEndDate = Convert.ToDateTime(runOutEndDateObj);
            string runOutEndDateStr = String.Format(String.Format("{0:" + dateFormatInTargetFile + "}", runOutEndDate));
            tableRowData[CoreConstants.DBCOLUMN_RUN_OUT_DATE] = runOutEndDateStr;

            MassageXOFNodeMore(tableRowData);
     
        }


        protected virtual void MassageXOFNodeMore(Hashtable tableRowData)
        {

        }


        protected virtual IDictionary<int, Hashtable> MapColumns(IDataHandler dh, IDictionary<int, Hashtable> htblPayload)
        {
            return dh.GetMappedColumns(htblPayload, mapType,true);
        }


        protected virtual Hashtable GetHeaderDetails(IDictionary<int, Hashtable> htblParticipant, int recordCount)
        {
            Hashtable htblHeader = null;
            if (fileFormat.Equals(CXCFileWriter.Constants.FILE_FORMAT_XML))
            {
                htblHeader = new Hashtable();
             

                htblHeader[FIELD_TRANSACTION_TYPE] = FIELD_VALUE_TRANSACTION_TYPE_XOFILTER;
                htblHeader[FIELD_UNIQUE_IDENTIFIER] = System.Guid.NewGuid().ToString();
                DateTime dt = DateTime.Now;
                string dateTimeStr = dt.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN_2);
                htblHeader[FIELD_CURRENT_DATE_TIME] = dateTimeStr;
                htblHeader[FIELD_NUMBER_OF_RECORDS] = recordCount.ToString();
            }
            return htblHeader;
            
        }


        protected virtual Hashtable GetTrailerDetails(IDictionary<int, Hashtable> htblParticipant, int recordCount)
        {
            return null;
        }


      
        protected virtual string DetermineOutputFileName()
        {
            targetFileName = Helper.DetermineOutputFileName(targetFileName, tpaId, carrierId, ein, state);
            return targetFileName;
        }


        private void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, IDictionary<int, Hashtable> htblPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            if (fileFormat.Equals(CXCFileWriter.Constants.FILE_FORMAT_XML))
            {
                SaveToXmlFile(layoutFileNameWithPath, fileNameWithPath, htblPayload, htblHeader, htblTrailer);
            }
            else if (fileFormat.Equals(CXCFileWriter.Constants.FILE_FORMAT_TEXT_FIXED_WIDTH))
            {
                SaveToFixedLengthFile(layoutFileNameWithPath, fileNameWithPath, htblPayload);
            }
            else if (fileFormat.Equals(CXCFileWriter.Constants.FILE_FORMAT_TEXT_DELIMITED))
            {
                SaveToDelimitedFile(layoutFileNameWithPath, fileNameWithPath, htblPayload, delimiter);
            }
        }


        protected virtual void SaveToFixedLengthFile(string layoutFileNameWithPath, string fileNameWithPath, IDictionary<int, Hashtable> htblPayload)
        {
            FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, htblPayload);
        }


        protected virtual void SaveToXmlFile(string layoutFileNameWithPath, string fileNameWithPath, IDictionary<int, Hashtable> htblPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            CXCFileWriter.XmlWriter.XmlSettings settings = new CXCFileWriter.XmlWriter.XmlSettings();

            settings.RootNodeName= FIELD_DOCUMENT_ROOT;
            settings.HeaderNodeName= FIELD_HEADER_GROUP;
            settings.TrailerNodeName= FIELD_TRAILER_GROUP;
            settings.PayloadGroupNodeName= FIELD_PAYLOAD_GROUP;
            settings.PayloadItemNodeName= FIELD_PAYLOAD_ITEM;
            settings.IncludeHeader=this.includeHeader;
            settings.IncludeTrailer=this.includeTrailer;
       
            CXCFileWriter.XmlWriter.Write(layoutFileNameWithPath, fileNameWithPath, htblPayload, settings, htblHeader, htblTrailer);
        }


        protected virtual void SaveToDelimitedFile(string layoutFileNameWithPath, string fileNameWithPath, IDictionary<int, Hashtable> htblPayload, string delimiter)
        {
            //TODO: Will be implemented in future when a need arises
        }
    }
}
