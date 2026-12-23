
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;
using CXCCore.Utility.CustomException;


namespace CXCCore.StateExecutor.Implementation
{
    public class ProcessWexTransactionLogState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(ProcessWexTransactionLogState));

        protected string state = null;
        protected string mapType = null;
        protected string tpaId = null;
    
        

        private string layoutFile = null;

        private string fileExtension = null;

        protected string dateFormatInSourceFile = null;
        private bool hasImpliedDecimal = false;
        
 
       


        protected override int Run()
        {

            int status = 0;
           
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
                Security cxcSecurity = new Security();
                bool hasProcessedFile = false;
         


              

                foreach (string sourceFile in Directory.EnumerateFiles(sourceFolder, fileExtension))
                {
                    hasProcessedFile = true;

                    string sourceFileName = System.IO.Path.GetFileName(sourceFile);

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


                    #region read log file
                    DataTable dtLog=  GetWexTransactionLog(dh, sourceFile, fileExtension, layoutFile);

                    #endregion read log file


                    string newStatus = ClaimConstants.CLAIM_P2PSTATUS_PAYMENT_COLLECTED;
                    string oldStatus = ClaimConstants.CLAIM_P2PSTATUS_PROVIDER_NOTIFIED;
                    int updatedRecordCount = 0;
                    foreach (DataRow drLog in dtLog.Rows)
                    {
                        string merchantLogStatus = Helper.GetStringValue(drLog, "MerchantLogStatus");
                        if (String.Compare(merchantLogStatus, "RECONCILED", true) == 0)
                        {
                            string merchantLogId = Helper.GetStringValue(drLog, "MerchantLogID");
                            DateTime postingDate = Convert.ToDateTime(drLog["PostingDate"]);
                            string referenceNumber = Helper.GetStringValue(drLog, "ReferenceNumber");
                                                      
                            updatedRecordCount = updatedRecordCount+dh.UpdateData(SQLSource.GetUpdateProcessedSqlForPostedPayments(newStatus, oldStatus, merchantLogId, postingDate, referenceNumber));
                            
                        }


                    }

                    processedMsg = new StringBuilder("Set Status to ").Append(newStatus).Append(" for ").Append(updatedRecordCount).Append(" payments.");
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                    

                   
                    


                }

                if (!hasProcessedFile)
                {
                    processedMsg = new StringBuilder(this.GetType().Name).Append(" did not find any logs to process.");
                    throw new FileNotFoundException(processedMsg.ToString());
                }
               
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                status = -1;
            }

            return status;
        }







        protected virtual DataTable GetWexTransactionLog(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {

            DataTable dtLog = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, null);
            return dtLog;

        }

 

 
  

       


       
        public override void InitFromConfig()
        {

            

            state = this.LifeCycle.State;
            mapType = this.LifeCycle.MapType;
            tpaId = this.LifeCycle.TPAId;
           
            
            layoutFile = this.LifeCycle.ConfigFile;

            #region read SOURCE_INFO params
            fileExtension = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_CLAIM_FILE_EXTENSION, false);
            if (String.IsNullOrEmpty(fileExtension))
            {
                fileExtension = CoreConstants.FILE_EXTN_TXT;
            }
            else
            {
                fileExtension = "*." + fileExtension;
            }
            dateFormatInSourceFile = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_DATE_FORMAT, false);
            if (String.IsNullOrEmpty(dateFormatInSourceFile))
            {
                dateFormatInSourceFile = CoreConstants.DATE_FORMAT_YEAR_FIRST;
            }

            string hasImpliedDecimalStr = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_SOURCE_INFO), CoreConstants.CONFIG_PARAM_HAS_IMPLIED_DECIMAL, false);
            if (!String.IsNullOrEmpty(hasImpliedDecimalStr))
            {
                hasImpliedDecimal = Convert.ToBoolean(hasImpliedDecimalStr);
            }
            #endregion read SOURCE_INFO params






        }


       


        private void ApplyDecimalToAmountColumns(DataRow drClaim)
        {
            List<string> columnNames = new List<string>();
            columnNames.Add(CoreConstants.DBCOLUMN_COPAY);
            columnNames.Add(CoreConstants.DBCOLUMN_DEDUCTIBLE);
            columnNames.Add(CoreConstants.DBCOLUMN_COINS);
            columnNames.Add(CoreConstants.DBCOLUMN_OTHERPR);

            columnNames.Add(CoreConstants.DBCOLUMN_AMOUNT_CHARGED);
            columnNames.Add(CoreConstants.DBCOLUMN_AMOUNT_ALLOWED);
            columnNames.Add(CoreConstants.DBCOLUMN_AMOUNT_PAID);

            double value = 0;
            foreach (string columnName in columnNames)
            {
                if (drClaim[columnName] != DBNull.Value)
                {
                    value = Convert.ToDouble(drClaim[columnName]);
                    if (value != 0)
                    {
                        drClaim[columnName] = value / 100;
                    }

                }
            }

        }


     

        
    }
}
