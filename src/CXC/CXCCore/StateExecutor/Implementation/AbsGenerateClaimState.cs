using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCFileWriter;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXCCore.StateExecutor.Implementation
{
    public abstract class AbsGenerateClaimState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(AbsGenerateClaimState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;
        protected string ein = null;
        protected string program = null;
        private string layoutFile = null;
                
        private string sortOrder = "PayorId, PatientSSN, ClaimNumber, ClaimRecordNum";
        protected string targetFileNameTemplate = null;
         
        protected bool setProcessedDateOnly = true;
        protected bool updateProcessedFlags = true;
        protected bool hasImpliedDecimal = true;

        protected string fileFormat = null;
        protected string fileStructure = null;
        protected string fileStyle = null;
        protected HashSet<int> processedClaims = new HashSet<int>();
        
        protected override int Run()
        {
            int genStatus = 0;
            string processedMsg = null;
            IDataHandler dh = DataHandler.Instance;
           

            string targetFolder =Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);

            try
            {

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (!fileFormat.Equals(CXCFileWriter.Constants.FILE_FORMAT_XML) && String.IsNullOrEmpty(mapType))
                {
                    throw new CXCConfigException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (!fileFormat.Equals(CXCFileWriter.Constants.FILE_FORMAT_XML) && String.IsNullOrEmpty(layoutFile))
                {
                    throw new CXCConfigException(CoreConstants.MSG_LAYOUTFILE_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs


                #region perform claim updates, if any, prior to generating output claim file
                SqlWithParameters sqlWithParameters = GetPreGenUpdateSql();
                if (sqlWithParameters!=null)
                {
                    int updatedRecordCount = dh.UpdateData(sqlWithParameters);
                    processedMsg = "Set Processed to " + ClaimConstants.CLAIM_PROCESSED_TOBEDONE + " for " + updatedRecordCount + " claims.";
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                }
                #endregion perform claim updates, if any, prior to generating output claim file



                #region get claim data
                sqlWithParameters = GetSelectSql();
                DataTable dtClaim = GetClaimData(dh, sqlWithParameters);
                processedMsg = "No. of Claims retrieved : " + dtClaim.Rows.Count;
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);
                #endregion get claim data


                #region add additional columns
                AddAdditionalColumns(dtClaim);
                #endregion add additional columns


                if (dtClaim != null && dtClaim.Rows.Count > 0)
                {

                    bool hasIdColumn = dtClaim.Columns.Contains(CoreConstants.DBCOLUMN_ID);

                    #region massage DataRow
                    int recordCount = 0;

                    foreach (DataRow drClaim in dtClaim.Rows)
                    {

                        MassageDataRow(drClaim);
                        ResetDummyEmployerId(drClaim);

                        if (hasIdColumn)
                        {
                            int id = Convert.ToInt32(drClaim[CoreConstants.DBCOLUMN_ID]);
                            processedClaims.Add(id);
                        }

                        recordCount++;
                    }


                    #endregion massage DataRow


                    #region massage Data Table
                    MassageDataTable(dh, dtClaim, processedClaims);

                    if (dtClaim != null && hasImpliedDecimal)
                    {
                        foreach (DataRow drClaim in dtClaim.Rows)
                        {
                            ChangeToImplicitDecimal(drClaim);
                        }
                    }
                    #endregion massage Data Table


                    #region sort Data
                    if (!String.IsNullOrEmpty(sortOrder))
                    {
                        DataView view = dtClaim.DefaultView;
                        view.Sort = sortOrder;
                        dtClaim = view.ToTable();
                        processedMsg = "Sorted Data";
                        log.Info(processedMsg);

                    }
                    #endregion sort Data


                    #region map columns
                    Helper.UnSecureData(dtClaim);
                    dtClaim = MapColumns(dh, dtClaim);
                    #endregion map columns


                    #region determine output filename
                    string targetName = DetermineOutputFileName();
                    #endregion determine output filename


                    #region save to file
                    processedMsg = "No. of rows after massaging data: " + dtClaim.Rows.Count;
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);


                    string layoutFolder = ParamReader.GetCoreParamValue(CoreConstants.PARAM_CATEGORY_PATH, CoreConstants.PARAM_NAME_LAYOUT_PATH);
                    string layoutFileNameWithPath = System.IO.Path.Combine(tpaId, layoutFolder, layoutFile);
                    string outputFileNameWithPath = System.IO.Path.Combine(targetFolder, targetName);
                    SaveToFile(layoutFileNameWithPath, outputFileNameWithPath, dtClaim);
                    processedMsg = "Generated outbound Claim file: " + outputFileNameWithPath;
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);


                    #endregion save to file


                    #region update Checksum table
                    DateTime currentDate = DateTime.Now;
                    DataTable dtCheckSum = GetCheckSumData(outputFileNameWithPath, layoutFileNameWithPath, currentDate);
                    if (dtCheckSum != null && dtCheckSum.Rows.Count > 0)
                    {
                        dh.InsertBulkData(dtCheckSum);
                    }
                    #endregion update Checksum table


                    UpdateProcessedClaims(dh);


                    PerformPostGenUpdate(dh, processedClaims.ToList<int>());

                }
                else
                {
                    processedMsg = CoreConstants.MSG_NO_CLAIMS_TO_PROCESS;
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

               
        protected abstract SqlWithParameters GetSelectSql();

        
        protected virtual SqlWithParameters GetPreGenUpdateSql()
        {
            return null;
        }


        protected virtual void PerformPostGenUpdate(IDataHandler dh, IList<int> processedClaims)
        {
        }

        
        protected virtual void AddAdditionalColumns(DataTable dtClaim)
        {
        }


        protected virtual void MassageDataRow(DataRow drClaim)
        {
        }


        protected virtual void MassageDataTable(IDataHandler dh, DataTable dtClaim, ICollection<int> processedClaims)
        {
            
        }
        

        protected virtual string DetermineOutputFileName()
        {
            string targetFileName = Helper.DetermineOutputFileName(targetFileNameTemplate, tpaId, carrierId, ein, state, program);
            return targetFileName;
        }
                
        
        protected virtual void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            if (fileFormat.Equals(CXCFileWriter.Constants.FILE_FORMAT_TEXT_FIXED_WIDTH) || fileFormat.Equals(CXCFileWriter.Constants.FILE_FORMAT_TEXT_DELIMITED))
            {
                FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, dtPayload, htblHeader, htblTrailer);
            }
            else if (fileFormat.Equals(CXCFileWriter.Constants.FILE_FORMAT_XML))
            {
                IDictionary<string, string> options = SetOptionParamsForOutput(dtPayload);
                FileWriter.Write(fileFormat, fileStructure, fileStyle, fileNameWithPath, dtPayload, options);
            }
            else
            {
                throw new CXCNotImplementedYetException();
            }
        }

            
        protected virtual IDictionary<string, string> SetOptionParamsForOutput(DataTable dtClaim)
        {
            return null;
        }
              
        
        protected virtual DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        {
            return null;
        }


        protected virtual void UpdateProcessedClaims( IDataHandler dh)
        {
            if (updateProcessedFlags)
            {
                if (setProcessedDateOnly)
                {
                    ClaimHelper.UpdateProcessedDateSqlForClaims(dh, tpaId, processedClaims.ToList<int>());
                }
                else
                {
                    ClaimHelper.UpdateProcessedSqlForClaims(dh, tpaId, ClaimConstants.CLAIM_PROCESSED_YES, processedClaims.ToList<int>());
 
                }
            }

        }

        
        protected virtual DataTable MapColumns(IDataHandler dh, DataTable dtClaim)
        {
            return dh.GetMappedColumns(dtClaim, mapType, true);
        }


        protected void ChangeToImplicitDecimal(DataRow drClaim)
        {
            ChangeToImplicitDecimal(drClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);
            ChangeToImplicitDecimal(drClaim, CoreConstants.DBCOLUMN_COPAY);
            ChangeToImplicitDecimal(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            ChangeToImplicitDecimal(drClaim, CoreConstants.DBCOLUMN_COINS);
        }


        private static DataTable GetClaimData(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtClaims = dh.GetDataTable(sqlWithParameters);
            return dtClaims;
        }


        private void ChangeToImplicitDecimal(DataRow drClaim, string columnName)
        {
            if (drClaim.Table.Columns.Contains(columnName) && drClaim[columnName] != DBNull.Value)
            {
                double value = Convert.ToDouble(drClaim[columnName]);
                value = value * 100;

                drClaim[columnName] = value;
            }

        }


        private void ResetDummyEmployerId(DataRow drClaim)
        {
            if (drClaim.Table.Columns.Contains(CoreConstants.DBCOLUMN_EIN))
            {
                string ein = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EIN);
                if (String.Compare(ein, ClaimConstants.EMPLOYER_ID_DUMMY, true) == 0)
                {
                    drClaim[CoreConstants.DBCOLUMN_EIN] = "";
                }
            }
        }


        public override void InitFromConfig()
        {
            /*
            <GENERATE_CLAIM>
            
                    <FILTER>
                       <SERVICE_TYPE/> 
                    </FILTER>
              
                    
                   <TARGET_INFO>
                       <FILE_NAME/> 
                       
                       <SORT_ORDER/> <!-- default: PayorId, PatientSSN, ClaimNumber, ClaimRecordNum -->
                       <FORMAT/> <!-- default: FIXEDWIDTH -->
                       <STRUCTURE/>  <!-- default: FLAT -->
                       <STYLE/> <!-- default: STD -->
                   </TARGET_INFO>
              
                   <FLAGS>
                       <HAS_IMPLIED_DECIMAL/> <!-- default: True --> 
                       <UPDATE_PROCESSED_FLAGS/>  <!-- default: True -->
                       <SET_PROCESSED_DATE_ONLY/>  <!-- default: True -->
                   </FLAGS>
             
                 
           </GENERATE_CLAIM>
           */


            this.state = this.LifeCycle.State;
            this.mapType = this.LifeCycle.MapType;
            this.tpaId = this.LifeCycle.TPAId;
            this.carrierId = this.LifeCycle.CarrierId;
            this.serviceType = this.LifeCycle.ServiceType;
            this.ein = this.LifeCycle.EIN;
            this.program = this.LifeCycle.Program;
            this.layoutFile = this.LifeCycle.ConfigFile;


            #region read FILTER params
            if (String.IsNullOrEmpty(serviceType))
            {
                serviceType = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FILTER), CoreConstants.CONFIG_PARAM_SERVICE_TYPE, false);
            }
            #endregion read FILTER params


            #region read TARGET_INFO params
            string sortOrderStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_SORT_ORDER, false);
            if (!String.IsNullOrEmpty(sortOrderStr))
            {
                sortOrder = sortOrderStr;
            }

            targetFileNameTemplate = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_NAME, true);

            fileFormat = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_FORMAT, false);
            if (String.IsNullOrEmpty(fileFormat))
            {
                fileFormat = CXCFileWriter.Constants.FILE_FORMAT_TEXT_FIXED_WIDTH;
            }
            fileStructure = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_STRUCTURE, false);
            if (String.IsNullOrEmpty(fileStructure))
            {
                fileStructure = CXCFileWriter.Constants.FILE_STRUCTURE_FLAT;
            }
            fileStyle = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_STYLE, false);
            if (String.IsNullOrEmpty(fileStyle))
            {
                fileStyle = CXCFileWriter.Constants.FILE_STYLE_STD;
            }
            #endregion read TARGET_INFO params



            #region read FLAGS params
            string hasImpliedDecimalStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_HAS_IMPLIED_DECIMAL, false);
            if (!String.IsNullOrEmpty(hasImpliedDecimalStr))
            {
                hasImpliedDecimal = Convert.ToBoolean(hasImpliedDecimalStr);
            }

            string updateProcessedFlagsStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_UPDATE_PROCESSED_FLAGS, false);
            if (!String.IsNullOrEmpty(updateProcessedFlagsStr))
            {
                updateProcessedFlags = Convert.ToBoolean(updateProcessedFlagsStr);
            }

            string setProcessedDateOnlyStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), CoreConstants.CONFIG_PARAM_SET_PROCESSED_DATE_ONLY, false);
            if (!String.IsNullOrEmpty(setProcessedDateOnlyStr))
            {
                setProcessedDateOnly = Convert.ToBoolean(setProcessedDateOnlyStr);
            }
            #endregion read FLAGS params


            StringBuilder processedMsg = new StringBuilder("MapType= ").Append(mapType).Append(", TPAId= ").Append(tpaId).Append(", LayoutFile= ").Append(layoutFile);
            if (!String.IsNullOrEmpty(serviceType))
            {
                processedMsg = processedMsg.Append(", ServiceType= ").Append(serviceType);
            }

            log.Info(processedMsg.ToString());

        }
       
    }
}
