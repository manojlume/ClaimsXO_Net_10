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
    public class GenerateClaimState : LifeCycleStateExecutor
    {
        //private static string mapType = "ClaimGen";
        private static string recordElem = "ServiceRecord";
        private static string recordParentElem = "ServiceRecords";

        private static readonly ILog log = LogManager.GetLogger(typeof(GenerateClaimState));

        protected override int Run()
        {
            int genStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            ICollection<String> processedClaims = new HashSet<String>();

            string fileInstanceId = this.fileInstanceId;
            string fileTypeId = this.fileTypeId;

            Security cxcSecurity = new Security();

            string mapType = this.LifeCycle.MapType;
            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", MapType= ").Append(mapType);
            log.Info(msg.ToString());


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
                    mapType, recordElem, recordParentElem, GenClaimSelectSql(tpaId));

                int countOfClaimsFromDb = 0;
                XmlNodeList serviceRecordNodeList = xmlDoc.GetElementsByTagName(recordElem);
                if (serviceRecordNodeList != null)
                {
                    countOfClaimsFromDb = serviceRecordNodeList.Count;

                    // Replace H with M and re-introduce hyphens for TASC ID
                    foreach (XmlNode claimRecord in xmlDoc.GetElementsByTagName(recordElem))
                    {
                        //XmlHandler.unSecureNode(cxcSecurity, claimRecord, "TPAParticipantId");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientFirstName");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientMiddleName");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientLastName");

                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientId");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientSSN");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "ParticipantSSN");

                        String id = TASC_XmlHandler.ProcessNodeForGenTASCClaims(claimRecord);

                        if (!String.IsNullOrEmpty(id))
                            processedClaims.Add(id);
                    }
                }

                log.Info("No of Claims retrieved from database: " + countOfClaimsFromDb);
                if (processedClaims.Count > 0)
                {
                    XmlDocument targetXmlDoc = XmlHandler.GenerateCOCClaimXml(xmlDoc, recordElem);
                    int recordCountInXml = targetXmlDoc.GetElementsByTagName(recordElem).Count;

                    string processedMsg = "No of Claims in the generated xml: " + recordCountInXml;
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                    if (countOfClaimsFromDb != recordCountInXml)
                    {
                        throw new Exception("Count of Claims in database and generated xml do not match.");
                    }


                    DateTime currentDate = DateTime.Now;
                    string targetFileName = DetermineOutputFileName(tpaId);
                   
                    string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
                    string targetFileNameWithPath = System.IO.Path.Combine(targetFolder, targetFileName);
                                        
                    targetXmlDoc.Save(targetFileNameWithPath.ToString());

                    string subType = ClaimConstants.OUTPUT_CLAIM_FILE_SUBTYPE_NEW;
                    if (targetFileName.Contains("ADJ"))
                    {
                        subType = ClaimConstants.OUTPUT_CLAIM_FILE_SUBTYPE_ADJUSTMENT;
                    }

                    DataTable dtCheckSum = TASC_Helper.GetCheckSumData(tpaId, ClaimConstants.OUTPUT_CLAIM_FILE_TYPE_AUTOMATED, subType, targetFileNameWithPath.ToString(), currentDate);
                    if (dtCheckSum != null && dtCheckSum.Rows.Count > 0)
                    {
                        dh.InsertBulkData(dtCheckSum);
                    }

                    int updateCountForProcessedClaims = dh.UpdateData(SQLSource.GenUpdateSqlForProcessedClaims(tpaId, processedClaims));

                    DataTable dtAuditTrail = dh.GetAuditTrailTable(processedClaims, targetFileName, currentDate);
                    long insertCount = dh.InsertBulkData(dtAuditTrail);


                }
                else
                {
                    String processMsg = "Did not find any Claims to process.";
                    Console.WriteLine(processMsg);
                    log.Info(processMsg);
                }


            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + " for TPA " + tpaId + ": " + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                genStatus = -1;
            }

            return genStatus;
        }

     

        protected virtual string GenClaimSelectSql(string tpaId)
        {
            return TASC_SQLSource.GenSelectSqlForNewNonDeniedClaims(tpaId);
        }


        protected virtual string DetermineOutputFileName(string tpaId)
        {
            DateTime currentDate = DateTime.Now;
            string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST);
            string targetFileName = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_GENERATE_CLAIM, CoreConstants.CONFIG_PARAM_TARGET_FILE_NAME);
            targetFileName = targetFileName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
            return targetFileName;

          
        }

    }
}
