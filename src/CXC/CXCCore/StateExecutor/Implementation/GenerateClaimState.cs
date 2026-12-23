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
    public class GenerateClaimState : LifeCycleStateExecutor
    {
        private static string recordElem = "ServiceRecord";
        private static string recordParentElem = "ServiceRecords";

        private static readonly ILog log = LogManager.GetLogger(typeof(GenerateClaimState));

        protected override int Run()
        {
            int genStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            ICollection<int> processedClaims = new HashSet<int>();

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
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(mapType))
                {
                    throw new CXCConfigException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                XmlDocument xmlDoc = dh.GenerateXmlFromTableData(fileInstanceId, fileTypeId,
                    mapType, recordElem, recordParentElem, SQLSource.GenClaimSelectSql(tpaId));

                int countOfClaimsFromDb = 0;
                XmlNodeList serviceRecordNodeList = xmlDoc.GetElementsByTagName(recordElem);
                if (serviceRecordNodeList != null)
                {
                    countOfClaimsFromDb = serviceRecordNodeList.Count;
              
                    foreach (XmlNode claimRecord in xmlDoc.GetElementsByTagName(recordElem))
                    {
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientFirstName");
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientMiddleName");
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientLastName");

                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientId");
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "PatientSSN");
                        XmlHandler.UnsecureNode(cxcSecurity, claimRecord, "ParticipantSSN");

                        int id = Convert.ToInt32(XmlHandler.ProcessNodeForGenClaims(claimRecord));
                        processedClaims.Add(id);
                    }
                }

                log.Info("No of Claims (including denied) retrieved from database: " + countOfClaimsFromDb);
                if (processedClaims.Count > 0)
                {
                    XmlDocument targetXmlDoc = XmlHandler.GenerateCOCClaimXml(xmlDoc, recordElem);
                    int recordCountInXml = targetXmlDoc.GetElementsByTagName(recordElem).Count;

                    string processedMsg = "No of Claims (including denied) in the generated xml: " + recordCountInXml;
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                    if (countOfClaimsFromDb != recordCountInXml)
                    {
                        throw new CXCException(new CXCExceptionContext { Comment = "Count of Claims in database and generated xml do not match." });
                    }

                    DateTime currentDate = DateTime.Now;
                    string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST);
                    string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);                    
                    string targetFileName = ParamReader.GetStateParamValue(tpaId, null, "GENERATE_CLAIM", "TARGET_FILE_NAME");
                    targetFileName = targetFileName.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId);
                    targetFileName = targetFileName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
                    String targetFileToSave = targetFolder + CoreConstants.filePathBackslash + targetFileName;
                    targetXmlDoc.Save(targetFileToSave);

                    int updateCountForProcessedClaims = dh.UpdateData(SQLSource.GenUpdateSqlForProcessedClaims(tpaId, processedClaims.ToList<int>()));
                    msg = new StringBuilder("No. of Claims whose status was set to Y: ").Append(updateCountForProcessedClaims.ToString());
                    Console.WriteLine(msg.ToString());
                    log.Info(msg.ToString());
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
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                genStatus = -1;
            }

            return genStatus;
        }

        
        
    }
}
