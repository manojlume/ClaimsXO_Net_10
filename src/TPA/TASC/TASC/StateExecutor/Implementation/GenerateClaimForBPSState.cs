using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml;
using CXC.TASC.Enterprise.Implementation;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;


namespace CXC.TASC.StateExecutor.Implementation
{
    public class GenerateClaimForBPSState : LifeCycleStateExecutor
    {
        private static string recordElem = "ServiceRecord";
        private static string recordParentElem = "ServiceRecords";

        private static readonly ILog log = LogManager.GetLogger(typeof(GenerateClaimForBPSState));

        protected override int Run()
        {
            int genStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            ICollection<String> processedClaims = new HashSet<String>();

            string mapType = this.LifeCycle.MapType;
            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", MapType= ").Append(mapType);
            log.Info(msg.ToString());

            string fileInstanceId = this.fileInstanceId;
            string fileTypeId = this.fileTypeId;

            Security cxcSecurity = new Security();

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(mapType))
                {
                    throw new ApplicationException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                XmlDocument xmlDoc = dh.GenerateXmlFromTableData(fileInstanceId, fileTypeId,
                    mapType, recordElem, recordParentElem, SQLSource.GenSelectSqlForClaimGenForTargetSystem(tpaId, ClaimConstants.TARGET_SYSTEM_BPS));

                int countOfClaimsFromDb = 0;
                XmlNodeList serviceRecordNodeList = xmlDoc.GetElementsByTagName(recordElem);
                if (serviceRecordNodeList != null)
                {
                    countOfClaimsFromDb = serviceRecordNodeList.Count;
                   
                    foreach (XmlNode claimRecord in serviceRecordNodeList)
                    {
                        Helper.UnSecureData(claimRecord);


                        String id = TASC_XmlHandler.ProcessNodeForGenTASCManualClaims(claimRecord, false);

                        if (!String.IsNullOrEmpty(id))
                            processedClaims.Add(id);
                    }
                }

                msg = new StringBuilder("No of Claims retrieved from database: ").Append(countOfClaimsFromDb);
                log.Info(msg.ToString());
                if (processedClaims.Count > 0)
                {
                    XmlDocument targetXmlDoc = XmlHandler.GenerateCOCClaimXml(xmlDoc, recordElem, CoreConstants.DBCOLUMN_PARTICIPANT_SSN);
                    int recordCountInXml = targetXmlDoc.GetElementsByTagName(recordElem).Count;

                    msg = new StringBuilder("No of Claims in the  generated xml: ").Append(recordCountInXml);
                    Console.WriteLine(msg.ToString());
                    log.Info(msg.ToString());
                    if (countOfClaimsFromDb != recordCountInXml)
                    {
                        throw new Exception("Count of Claims in database and generated xml do not match.");
                    }

                    DateTime currentDate = DateTime.Now;
                    string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST);
                   
                    string targetFileName = ParamReader.GetStateParamValue(tpaId, null, "GENERATE_CLAIM", "TARGET_FILE_NAME_FOR_BPS");
                    targetFileName = targetFileName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
                    string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
                    string targetFileToSave = System.IO.Path.Combine(targetFolder, targetFileName);
                    targetXmlDoc.Save(targetFileToSave.ToString());


                    DataTable dtCheckSum = TASC_Helper.GetCheckSumData(tpaId, ClaimConstants.OUTPUT_CLAIM_FILE_TYPE_AUTOMATED, ClaimConstants.OUTPUT_CLAIM_FILE_SUBTYPE_BPS, targetFileToSave.ToString(), currentDate);
                    if (dtCheckSum != null && dtCheckSum.Rows.Count > 0)
                    {
                        dh.InsertBulkData(dtCheckSum);
                    }


                    //int countOfClaimsForWhichTargetSystemIsSet = dh.UpdateData(SQLSource.GenUpdateTargetSystemFromProcessedInClaim(tpaId, TASC_Constants.CLAIM_PROCESSED_BPS, processedClaims));
                    //msg = new StringBuilder("No of Claims for which TargetSystem is set: ").Append(countOfClaimsForWhichTargetSystemIsSet);
                    //Console.WriteLine(msg.ToString());
                    //log.Info(msg.ToString());


                    int updateCountForProcessedClaims = dh.UpdateData(SQLSource.GenUpdateSqlForProcessedClaims(tpaId, processedClaims));

                    DataTable dtAuditTrail = dh.GetAuditTrailTable(processedClaims, targetFileName, currentDate);
                    long insertCount = dh.InsertBulkData(dtAuditTrail);

                  
                   
                }
                else
                {
                    String processMsg = "Did not find any Claims.";
                    Console.WriteLine(processMsg);
                    log.Info(processMsg);
                }


            }
            catch (Exception ex)
            {
                StringBuilder errorMsg = new StringBuilder("Error in ").Append(this.GetType().Name).Append(".\r\n").Append(ex.Message).Append("\r\n").Append(ex.StackTrace);
                Console.WriteLine(errorMsg.ToString());
                log.Error(errorMsg.ToString());
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg.ToString(), this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                genStatus = -1;
            }

            return genStatus;
        }



    }
}
