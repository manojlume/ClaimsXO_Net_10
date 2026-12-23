using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
    public class InsertXOFilterState : LifeCycleStateExecutor
    {
        private static string recordElem = "CXFilterRecord";

        private static readonly ILog log = LogManager.GetLogger(typeof(InsertXOFilterState));

        protected override int Run()
        {
            int insertStatus = 0;
            IDataHandler dh = DataHandler.Instance;
            IDictionary<string, string> parameters = new Dictionary<string, string>();

            string mapType = this.LifeCycle.MapType;
            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", MapType= ").Append(mapType);
            log.Info(msg.ToString());

            string sourceFolder = Helper.GetLifeCycleEntryFolder(this.LifeCycle, Helper.FolderType.STAGING);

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

                Security cxcSecurity = new Security();
                string processedMsg = null;
                foreach (string sourceXmlFileNameWithPath in Directory.GetFiles(sourceFolder, "*.xml"))
                {
                    processedMsg = "File: " + System.IO.Path.GetFileName(sourceXmlFileNameWithPath);
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);

                    try
                    {

                        FileInfo fileInfo = new FileInfo(sourceXmlFileNameWithPath);
                        long fileLength = fileInfo.Length;
                        if (fileLength == 0)
                        {
                            log.Warn("File " + sourceXmlFileNameWithPath + " is empty. Ignoring this file.");
                            continue;
                        }

                        XmlDocument sourceDoc = new XmlDocument();
                        sourceDoc.Load(sourceXmlFileNameWithPath);


                        foreach (XmlNode claimRecord in sourceDoc.GetElementsByTagName(recordElem))
                        {
                            XmlHandler.ProcessNodeForMergeXOF(claimRecord);

                            XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_PAYORID);
                            XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_EMPLOYEE_FIRST_NAME);
                            XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_EMPLOYEE_LAST_NAME);
                            XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_EMPLOYEE_MIDDLE_INITIAL);
                            XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_PARTICIPANT_PARTIAL_ID);
                        }

                        IDictionary<int, IDictionary<string, object>> tableData = dh.GenerateTableDataFromXml(mapType, sourceDoc, recordElem);

                        long insertCount = dh.InsertBulkData(DataModelHandler.MakeParticipantTable(), tableData, parameters);

                        processedMsg = "No. of Rows inserted: " + insertCount;
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);
                    } 
                    catch (CXCClientException ex)
                    {
                        ex.ExceptionContext.FileNameWithPath = sourceXmlFileNameWithPath;
                        Helper.TakeActionOnClientException(log, ex, this.LifeCycle);
                        insertStatus = -1;
                    }
                }

            }
           
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                insertStatus = -1;
            }

            return insertStatus;
        }

       
 
    }
}
