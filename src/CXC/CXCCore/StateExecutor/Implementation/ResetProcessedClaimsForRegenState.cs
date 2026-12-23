using System;
using System.Collections.Generic;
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
   
    class ResetProcessedClaimsForRegenState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ResetProcessedClaimsForRegenState));

        protected string state = null;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;
        private string layoutFile = null;

        private string claimFileExtension = null;
        private string claimNumberColumnName = null;

        protected override int Run()
        {
            IDataHandler dh = DataHandler.Instance;

            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
            this.carrierId = this.LifeCycle.CarrierId;
            this.serviceType = this.LifeCycle.ServiceType;
            StringBuilder processedMsg = null;

            processedMsg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            log.Info(processedMsg.ToString());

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
                #endregion validate inputs

               
                string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);
          
                List<String> claimNumbers = new List<String>();

               
                foreach (string sourceFile in Directory.EnumerateFiles(sourceFolder, claimFileExtension))
                {
                    string sourceFileName = System.IO.Path.GetFileName(sourceFile);
                    processedMsg = new StringBuilder("File: ").Append(sourceFileName);
                    log.Info(processedMsg.ToString());
                    Console.WriteLine(processedMsg.ToString());

                    #region validate input file
                    FileInfo fileInfo = new FileInfo(sourceFile);
                    long fileLength = fileInfo.Length;
                    if (fileLength == 0)
                    {
                        processedMsg = new StringBuilder("File ").Append(sourceFile).Append(" is empty. Ignoring this file.");
                        log.Warn(processedMsg.ToString());
                        Console.WriteLine(processedMsg.ToString());
                        continue;
                    }
                    #endregion validate input file


                    #region read input file
                    DataTable dtClaim = GetClaims(dh, sourceFile, claimFileExtension, layoutFile);
                    #endregion read input file


                    #region collect the claim numbers
                    if (dtClaim!=null)
                    {
                        foreach (DataRow drClaim in dtClaim.Rows)
                        {
                            string claimNumber = Helper.GetStringValue(drClaim, claimNumberColumnName);
                            claimNumbers.Add(claimNumber);
                        }
                    }
                    int claimCount = claimNumbers.Count;
            
                    processedMsg = new StringBuilder("No. of Processed Claims to be reset = ").Append(claimCount);
                    Console.WriteLine(processedMsg.ToString());
                    log.Info(processedMsg.ToString());
                    #endregion collect the claim numbers

                    
                    #region reset claims
                    if (claimCount > 0)
                    {
                        int recordsToBeUpdatedCount = 0;
                        DataTable dtClaims = dh.GetDataTable(SQLSource.GetSqlForProcessedClaimsToBeReset(tpaId, carrierId, claimNumbers, serviceType));
                        recordsToBeUpdatedCount = dtClaims != null ? dtClaims.Rows.Count : 0;

                        if (recordsToBeUpdatedCount != claimCount)
                        {
                            throw new CXCException(new CXCExceptionContext { Comment = CoreConstants.MSG_NO_OF_CLAIMS_FOR_RESET_DOES_NOT_MATCH });
                        }


                        int updatedRecordCount = dh.UpdateData(SQLSource.GetUpdateSqlToResetProcessedClaimsForRegen(tpaId, carrierId, claimNumbers, serviceType));
                        processedMsg = new StringBuilder("No. of Processed Claims that are reset = ").Append(updatedRecordCount);
                        Console.WriteLine(processedMsg.ToString());
                        log.Info(processedMsg.ToString());
                    }
                    #endregion reset claims

                }
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                status = -1;

            }
            return status;
        }




        public override void InitFromConfig()
        {

            /*
               <RESET_PROCESSED_CLAIMS>
                    
                    <SOURCE_INFO>
                        <CLAIM_FILE_EXTENSION/> <!-- default: csv -->
                        <CLAIM_NUMBER_COLUMN_NAME/>   <!-- default: ClaimNumber -->
                    </SOURCE_INFO>
                 
                </RESET_PROCESSED_CLAIMS>
                */


            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
            serviceType = this.LifeCycle.ServiceType;
            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            claimFileExtension = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(claimFileExtension))
            {
                claimFileExtension = CoreConstants.FILE_EXTN_CSV;
            }
            else
            {
                claimFileExtension = "*." + claimFileExtension;
            }
            claimNumberColumnName = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_NUMBER_COLUMN_NAME, false);
            if (String.IsNullOrEmpty(claimNumberColumnName))
            {
                claimNumberColumnName = CoreConstants.DBCOLUMN_CLAIM_NUMBER;
            }
            #endregion read SOURCE_INFO params





        }



        protected virtual DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
            DataTable dtClaim = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, carrierId);
            return dtClaim;
        }

    }
}
