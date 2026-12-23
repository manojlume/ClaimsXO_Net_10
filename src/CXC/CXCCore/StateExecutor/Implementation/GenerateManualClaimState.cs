using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;
using CXCCore.Utility.CustomException;



namespace CXCCore.StateExecutor.Implementation
{
    public class GenerateManualClaimState : LifeCycleStateExecutor
    {
        private static string recordElem = "ServiceRecord";
        private static string recordParentElem = "ServiceRecords";

        private static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualClaimState));

        protected override int Run()
        {
            int genStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            ICollection<int> processedClaims = new HashSet<int>();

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
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(mapType))
                {
                    throw new CXCConfigException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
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
                        
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientFirstName");
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientMiddleName");
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientLastName");

                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientId");
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientSSN");
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "ParticipantSSN");

                        String id = XmlHandler.ProcessNodeForManualClaims(claimRecord);
                        processedClaims.Add(Convert.ToInt32(id));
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
                        throw new CXCException(new CXCExceptionContext { Comment = "Count of Claims in database and generated xml do not match." });
                    }

                    DateTime currentDate = DateTime.Now;
                    string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN);
                    string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
                    string targetFileName = ParamReader.GetStateParamValue(tpaId, null, "GENERATE_CLAIM", "TARGET_FILE_NAME_FOR_MANUAL");
                    targetFileName = targetFileName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
                    String targetFileToSave = targetFolder + CoreConstants.filePathBackslash + targetFileName;
                    targetXmlDoc.Save(targetFileToSave);

                    int updateCountForProcessedClaims = dh.UpdateData(SQLSource.GenUpdateProcessedDateSqlForClaims(tpaId, processedClaims.ToList<int>()));
                    msg = new StringBuilder("No. of Claims whose ProcessedDate was updated: ").Append(updateCountForProcessedClaims.ToString());
                    Console.WriteLine(msg.ToString());
                    log.Info(msg.ToString());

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
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                genStatus = -1;
            }

            return genStatus;
        }

      
        
    }
}
