using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml;
using CXC.TASC.Enterprise.Implementation;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;


namespace CXC.TASC.StateExecutor.Implementation
{
    public class GenerateManualClaimState : LifeCycleStateExecutor
    {
        //private static string mapType = "ClaimGen";
        private static string recordElem = "ServiceRecord";
        private static string recordParentElem = "ServiceRecords";

        private static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualClaimState));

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
                    mapType, recordElem, recordParentElem, SQLSource.GenManualClaimSelectSql(tpaId));

                int countOfClaimsFromDb = 0;
                XmlNodeList serviceRecordNodeList = xmlDoc.GetElementsByTagName(recordElem);
                if (serviceRecordNodeList != null)
                {
                    countOfClaimsFromDb = serviceRecordNodeList.Count;
                    // Replace H with M and re-introduce hyphens for TASC ID
                    foreach (XmlNode claimRecord in serviceRecordNodeList)
                    {
                        //XmlHandler.unSecureNode(cxcSecurity, claimRecord, "TPAParticipantId");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientFirstName");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientMiddleName");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientLastName");

                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientId");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientSSN");
                        TASC_XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "ParticipantSSN");

                        String id = TASC_XmlHandler.ProcessNodeForGenTASCManualClaims(claimRecord);

                        if (!String.IsNullOrEmpty(id))
                            processedClaims.Add(id);
                    }
                }

                log.Info("No of Claims (including denied) retrieved from database: " + countOfClaimsFromDb);
                if (processedClaims.Count > 0)
                {
                    XmlDocument targetXmlDoc = XmlHandler.GenerateCOCClaimXml(xmlDoc, recordElem);
                    int recordCountInXml = targetXmlDoc.GetElementsByTagName(recordElem).Count;

                    string processedMsg = "No of manual Claims (including denied) in the  generated xml: " + recordCountInXml;
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                    if (countOfClaimsFromDb != recordCountInXml)
                    {
                       throw new Exception("Count of Claims in database and generated xml do not match.");
                    }

                    DateTime currentDate = DateTime.Now;
                    string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST);
                
                    string targetFileName = ParamReader.GetStateParamValue(tpaId, null, "GENERATE_CLAIM", "TARGET_FILE_NAME_FOR_MANUAL");
                    targetFileName = targetFileName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
                    string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
                    string targetFileToSave = System.IO.Path.Combine(targetFolder, targetFileName);
                  
                    targetXmlDoc.Save(targetFileToSave);

                    int updateCountForProcessedClaims = dh.UpdateData(SQLSource.GenUpdateProcessedDateSqlForClaims(tpaId, processedClaims));

                    DataTable dtAuditTrail = dh.GetAuditTrailTable(processedClaims, targetFileName, currentDate);
                    long insertCount = dh.InsertBulkData(dtAuditTrail);
                  

                }
                else
                {
                    String processMsg = "Did not find any Manual Claims.";
                    Console.WriteLine(processMsg);
                    log.Info(processMsg);
                }


            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + ".\r\n" + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                genStatus = -1;
            }

            return genStatus;
        }



    }
}
