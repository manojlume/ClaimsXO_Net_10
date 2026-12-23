using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Implementation.DataConverter;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    class GenerateClaimForNonStdTargetState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(GenerateClaimForNonStdTargetState));


        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        

        protected string serviceTypes = null;
        protected string processedFlags = null;
        protected string eins = null;
        protected string carriers = null;

        
        protected string dateColumnName = CoreConstants.DBCOLUMN_CROSSOVER_DATE;
        protected string targetFileNameTemplate = null;


        private string layoutFile = null;
        private string finalSortOrder = null;
        private DateTime reportDate = DateTime.Today;
        private string fileFormat = CXCFileWriter.Constants.FILE_FORMAT_XML;
        private string fileStructure = CXCFileWriter.Constants.FILE_STRUCTURE_FLAT;
        private string fileStyle = CXCFileWriter.Constants.FILE_STYLE_STD;



        protected override int Run()
        {
            int genStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            ICollection<int> processedClaims = new HashSet<int>();

            StringBuilder msg = null;

            try
            {

                if (this.state == null) //this check is added so that if this class is subclassed, and Init() is called within subclasses's Run(), it does not get executed again when base.Run() is invoked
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
                #endregion validate inputs


                #region retrieve claims

                 
                DataTable dtClaim = GetClaims(dh, GetSelectSql());
                int countOfClaims  = 0;
                if (dtClaim != null)
                {
                    countOfClaims = dtClaim.Rows.Count;
                }
                log.Info("No of Claims were retrieved from database: " + countOfClaims);
                #endregion retrieve claims


                if (dtClaim != null)
                {
                    #region massage claims
                    
                    foreach (DataRow drClaim in dtClaim.Rows)
                    {
                        Helper.UnSecureData(drClaim);

                        string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
                        if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPEDESC_HEALTH))
                        {
                            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH_ALT;
                        }


                        string tpaParticipantId = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_TPA_PARTICIPANT_ID]);
                        if (tpaParticipantId.Length == 12)
                        {
                            tpaParticipantId = tpaParticipantId.Insert(4, "-");
                            tpaParticipantId = tpaParticipantId.Insert(9, "-");
                            drClaim[CoreConstants.DBCOLUMN_TPA_PARTICIPANT_ID] = tpaParticipantId;
                        }

                        int id = Helper.GetIntValue( drClaim, CoreConstants.DBCOLUMN_ID);

                        processedClaims.Add(id);

                        MassageClaim(drClaim);
                    }

                    MassageClaims(dtClaim);
                    countOfClaims = dtClaim.Rows.Count;
                    log.Info("No of Claims after massaging: " + countOfClaims);
                    #endregion massage claims


                    #region generate claim file
                    if (countOfClaims > 0)
                    {
                                              
                        #region map db columns to output columns
                        dh.GetMappedColumns(dtClaim, mapType, false);
                        #endregion map db columns to output columns


                        #region sort Data
                        if (!String.IsNullOrEmpty(finalSortOrder))
                        {
                            DataView view = dtClaim.DefaultView;
                            view.Sort = finalSortOrder;
                            dtClaim = view.ToTable();
                            log.Info("Sorted Data");
                        }
                        #endregion sort Data


                        #region generate COC claim xml
                        dtClaim.Columns[CoreConstants.DBCOLUMN_PROCESSED].ColumnName = "CXC_Notes";
                        Object claimData = GenerateCOCFile(this.fileFormat, this.fileStructure, this.fileStyle, dtClaim);
                        #endregion generate COC claim xml

                        
                        #region determine target filename
                        string targetFileName = DetermineOutputFileName();
                        #endregion determine target filename

                        
                        #region save to file
                        string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
                        string targetFileNameWithPath = new StringBuilder(targetFolder).Append(CoreConstants.filePathBackslash).Append(targetFileName).ToString();
                        SaveToFile(this.fileFormat, claimData, targetFileNameWithPath);
                        #endregion save to file


                        #region update ProcessedDate
                        int updateCountForProcessedClaims = dh.UpdateData(SQLSource.GenUpdateProcessedDateSqlForClaims(tpaId, processedClaims.ToList<int>()));
                        msg = new StringBuilder("No. of Claims whose ProcessedDate was updated: ").Append(updateCountForProcessedClaims.ToString());
                        Console.WriteLine(msg.ToString());
                        log.Info(msg.ToString());
                        #endregion update ProcessedDate

                    }
                    #endregion generate claim file
                }
                else
                {
                    msg = new StringBuilder("Did not find any claims.");
                    Console.WriteLine(msg.ToString());
                    log.Info(msg.ToString());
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

            string serviceTypesStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_CHANNELS, false);
            string processedFlagsStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_PROCESSED_FLAGS, true);
            string einsStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_EINS, false);
            string carriersStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_CARRIERS, false);
            string finalSortOrderStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_SORT_ORDER, false);
            string dateColumnNameParam = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_DATE_COLUMN, false);
            string reportDateStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_FOR_DATE, false);
           
            string fileFormatStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_FILE_FORMAT, false);
            string fileStructureStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_FILE_STRUCTURE, false);
            string fileStyleStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_FILE_STYLE, false);

            this.serviceTypes = serviceTypesStr;
            this.processedFlags = processedFlagsStr;
            this.eins = einsStr;
            this.carriers = carriersStr;

            if (String.IsNullOrEmpty(processedFlags))
            {
                throw new CXCConfigException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
            }
            if (!String.IsNullOrEmpty(dateColumnNameParam))
            {
                dateColumnName = dateColumnNameParam;
            }

            if (!String.IsNullOrEmpty(reportDateStr))
            {
                reportDate = Convert.ToDateTime(reportDateStr);
            }
           


            this.fileFormat = fileFormatStr;
            this.fileStructure = fileStructureStr;
            this.fileStyle = fileStyleStr;
            this.finalSortOrder = finalSortOrderStr;
                   

            this.targetFileNameTemplate = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_NAME, true);
           
        }

               
        protected virtual void MassageClaim(DataRow drClaim)
        {
        }


        protected virtual void MassageClaims(DataTable dtClaim)
        {

        }

 
        protected virtual object GenerateCOCFile(string fileFormat, string fileStructure, string fileStyle, DataTable dtClaim)
       {
           object claimData = null;
           IDictionary<string, string> options = new Dictionary<string, string>();

          
           options[ClaimConstants.KEY_ROOT_NODE] = ClaimConstants.XML_CLAIM_ROOT_NODE;
           options[ClaimConstants.KEY_CHILD_NODE] = ClaimConstants.XML_CLAIM_CHILD_NODE;
           options[ClaimConstants.KEY_SERVICE_RECORD_COUNT_NODE] = ClaimConstants.XML_CLAIM_SERVICE_RECORD_COUNT_NODE;
           options[ClaimConstants.KEY_TOTAL_AMOUNT_NODE] = ClaimConstants.XML_CLAIM_TOTAL_AMOUNT_NODE;



           IDataConverter dataConverter = DataConverterFactory.GetDataConverter(fileFormat, fileStructure, fileStyle);
           claimData = dataConverter.ConvertData(dtClaim, options);

           return claimData;
       }


        protected virtual string DetermineOutputFileName()
        {
            string targetFileName = Helper.DetermineOutputFileName(targetFileNameTemplate, tpaId, state);
            return targetFileName;
        }



        protected virtual void SaveToFile(string fileFormat, object claimData, string targetFileNameWithPath)
        {
            switch (fileFormat.ToUpper())
            {
                case "XML":
                    SaveToXmlFile(claimData, targetFileNameWithPath);
                    break;
                default:
                    throw new CXCNotImplementedYetException();
                    
            }
        }


        protected virtual SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = SQLSource.GenSelectSqlForClaims(tpaId, dateColumnName, reportDate, processedFlags.ToStringList(), serviceTypes.ToStringList(), eins.ToStringList(), carriers.ToStringList());
            return sqlWithParameters;
        }


        private static DataTable GetClaims(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtException = dh.GetDataTable(sqlWithParameters);
            return dtException;
        }


        private void SaveToXmlFile(object claimData, string targetFileNameWithPath)
        {
            XmlDocument targetXmlDoc = (XmlDocument)claimData;

            string fileType = "*" + System.IO.Path.GetExtension(targetFileNameWithPath);

            if (fileType.Equals(CoreConstants.FILE_EXTN_XML))
            {
                targetXmlDoc.Save(targetFileNameWithPath);
            }
            else
            {
                throw new CXCNotImplementedYetException();
            }
        }


    }

}
