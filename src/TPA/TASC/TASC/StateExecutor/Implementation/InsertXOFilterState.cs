using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
    public class InsertXOFilterState : LifeCycleStateExecutor
    {
        //private static string mapType = "XOFilter";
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
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(mapType))
                {
                    throw new ApplicationException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                Security cxcSecurity = new Security();
                string processedMsg = null;

              
                foreach (string sourceXmlFile in Directory.GetFiles(sourceFolder, "*.xml"))
                {
                    processedMsg = "File: " + System.IO.Path.GetFileName(sourceXmlFile);
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);

                    FileInfo fileInfo = new FileInfo(sourceXmlFile);
                    long fileLength = fileInfo.Length;
                    if (fileLength == 0)
                    {
                        log.Warn("File " + sourceXmlFile + " is empty. Ignoring this file.");
                        continue;
                    }


                    XmlDocument sourceDoc = new XmlDocument();
                    sourceDoc.Load(sourceXmlFile);
                    foreach (XmlNode claimRecord in sourceDoc.GetElementsByTagName(recordElem))
                    {
                        TASC_XmlHandler.ProcessNodeForMergeXOF(claimRecord);

                        TASC_XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_PAYORID);
                        TASC_XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_EMPLOYEE_FIRST_NAME);
                        TASC_XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_EMPLOYEE_LAST_NAME);
                        TASC_XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_EMPLOYEE_MIDDLE_INITIAL);
                        TASC_XmlHandler.SecureNode(cxcSecurity, claimRecord, CoreConstants.XML_XOFILTER_PARTICIPANT_PARTIAL_ID);
                    }

                    IDictionary<int, IDictionary<string, object>> tableData = dh.GenerateTableDataFromXml(mapType, sourceDoc, recordElem);

                    long insertCount = dh.InsertBulkData(DataModelHandler.MakeParticipantTable(), tableData, parameters);

                    processedMsg = "No. of Rows inserted: " + insertCount;
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);

                    
                    //Remove Support for SAA Account
                    /*
                    IDictionary<int, Hashtable> tpaParticipantLegacyMap = dh.getData(getSelectSql());

                    foreach (int thisRow in tpaParticipantLegacyMap.Keys)
                    {
                        Hashtable rowData = (Hashtable)tpaParticipantLegacyMap[thisRow];

                        string tpaParticipantId = rowData["TPAParticipantId"].ToString();
                        string legacyId = rowData["LegacyId"].ToString();

                        int updateCount = dh.updateData(getUpdateSql(tpaParticipantId, legacyId));

                    }*/
                }

            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + ".\r\n" + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                insertStatus = -1;
            }

            return insertStatus;
        }

        private string GetUpdateSql(string tpaParticipantId, string legacyId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE PARTICIPANT SET LEGACYID = '");
            updateSql.Append(legacyId);
            updateSql.Append("' where EIN = '710236857'");
            updateSql.Append(" and LegacyId IS NULL");
            updateSql.Append(" and TPAParticipantId = '");
            updateSql.Append(tpaParticipantId);
            updateSql.Append("'");

            return updateSql.ToString();
        }

        private string GetSelectSql()
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT DISTINCT b.TPAParticipantId as TPAParticipantId, a.LegacyId as LegacyId ");
            sql.Append("FROM Participant AS a INNER JOIN ");
            sql.Append("Participant AS b ON a.EIN + '-' + a.ParticipantId + '-' + a.Channel = b.EIN + '-' + b.ParticipantId + '-' + b.Channel ");
            sql.Append("WHERE     (a.LegacyId IS NOT NULL) AND (b.TPAParticipantId IS NOT NULL) ");

            return sql.ToString();
        }
    }
}
