
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Xml;
using System.IO;
using log4net;
using log4net.Config;
using XmlAdapter.Utility;


namespace XmlAdapter
{
    public class ExcelToXmlXOFilterAdapter : IAdapter
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ExcelToXmlXOFilterAdapter));


        public void ConvertToXml(string inputXlsFileNameWithPath, string outputFolder)
        {
            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source = " + inputXlsFileNameWithPath + "; Extended Properties=\"Excel 8.0;HDR=YES;\"");
            try
            {
                OleDbDataAdapter da = new OleDbDataAdapter("select * from [Participant$]", con);
                DataTable dtParticipant = new DataTable();

                DateTime date = DateTime.Now;
                string dateStr = String.Format("{0:yyyy-MM-dd}", date);
                string outputXmlFileName = "XOFilter_" + dateStr + ".xml";
                File.Delete(outputXmlFileName);

                try
                {
                    da.Fill(dtParticipant);
                }
                catch (Exception ex)
                {
                    string errorMsg = "Error reading XOFilter file " + inputXlsFileNameWithPath + ". May be because format is invalid.";
                    log.Info(errorMsg + "\n" + ex.Message + "\n " + ex.StackTrace);
                    throw new ApplicationException("Error reading XOFilter file " + inputXlsFileNameWithPath + ". May be because format is invalid.");
                }
                dtParticipant.TableName = "CXFilterRecord";
                //addColumns(dtParticipant);
                massageData(dtParticipant);
                //deleteColumns(dtParticipant);
                XmlDocument sourcePayloadDoc = getXml(dtParticipant);


                XmlDocument targetDoc = getTargetXml(dtParticipant.Rows.Count);
                mergeXml(sourcePayloadDoc, targetDoc);
                targetDoc.Save(outputFolder + "\\" + outputXmlFileName);

            }
            finally
            {
                con.Close();
                con = null;
            }
        }


        private void massageData(DataTable dtParticipant)
        {

            foreach (DataRow drParticipant in dtParticipant.Rows)
            {
                //string tpaParticipantId = Convert.ToString(drParticipant["SAAContractNumber"]);
                //if (tpaParticipantId.Length == 12)
                //{
                //    tpaParticipantId = tpaParticipantId.Insert(4, "-");
                //    tpaParticipantId = tpaParticipantId.Insert(9, "-");
                //    drParticipant["SAAContractNumber"] = tpaParticipantId;
                //}
                //else
                //{
                //    throw new Exception("Invalid TPA ParticipantID");
                //}


                //DateTime startDate = Convert.ToDateTime(drParticipant["StartDate"]);
                //string startDateStr = String.Format("{0:yyyyMMdd}", startDate);
                //drParticipant["PartEligStartDate"] = startDateStr;


                //DateTime endDate = Convert.ToDateTime(drParticipant["EndDate"]);
                //string endDateStr = String.Format("{0:yyyyMMdd}", endDate);
                //drParticipant["PartEligEndDate"] = endDateStr;

                //DateTime loadDate = Convert.ToDateTime(drParticipant["LoadDate"]);
                //string loadDateStr = String.Format("{0:yyyyMMdd}", loadDate);
                //drParticipant["FileLoadDate"] = loadDateStr;

                drParticipant["AutoReimbursementInd"] = Convert.ToString(drParticipant["AutoReimbursementInd"]).Trim();

                string channel = Convert.ToString(drParticipant["ChannelTypeCd"]).Trim();
                if (channel.Equals("M"))
                {
                    channel = "H";
                }
                drParticipant["ChannelTypeCd"] = channel;

                string senderId = Convert.ToString(drParticipant["SenderId"]).Trim();
                drParticipant["SenderId"] = senderId;

                string payorId = Convert.ToString(drParticipant["PayorIdNum"]);
                payorId = Helper.Decrypt(payorId);
                drParticipant["PayorIdNum"] = payorId;

            }

        }

        private void addColumns(DataTable dtParticipant)
        {
            DataColumn SAAContractNumber = new DataColumn();
            SAAContractNumber.DataType = System.Type.GetType("System.String");
            SAAContractNumber.ColumnName = "SAAContractNumber";
            dtParticipant.Columns.Add(SAAContractNumber);

            DataColumn PartEligStartDate = new DataColumn();
            PartEligStartDate.DataType = System.Type.GetType("System.String");
            PartEligStartDate.ColumnName = "PartEligStartDate";
            dtParticipant.Columns.Add(PartEligStartDate);

            DataColumn PartEligEndDate = new DataColumn();
            PartEligEndDate.DataType = System.Type.GetType("System.String");
            PartEligEndDate.ColumnName = "PartEligEndDate";
            dtParticipant.Columns.Add(PartEligEndDate);

            DataColumn FileLoadDate = new DataColumn();
            FileLoadDate.DataType = System.Type.GetType("System.String");
            FileLoadDate.ColumnName = "FileLoadDate";
            dtParticipant.Columns.Add(FileLoadDate);
        }

        private void deleteColumns(DataTable dtParticipant)
        {
            DataColumn dcTPaParticipantId = dtParticipant.Columns["TPAParticipantId"];
            dtParticipant.Columns.Remove(dcTPaParticipantId);

            DataColumn dcStartDate = dtParticipant.Columns["StartDate"];
            dtParticipant.Columns.Remove(dcStartDate);

            DataColumn dcEndDate = dtParticipant.Columns["EndDate"];
            dtParticipant.Columns.Remove(dcEndDate);

            DataColumn dcLoadDate = dtParticipant.Columns["LoadDate"];
            dtParticipant.Columns.Remove(dcLoadDate);

        }

        private XmlDocument getXml(DataTable dtParticipant)
        {
            System.IO.StringWriter writer = new System.IO.StringWriter();
            dtParticipant.WriteXml(writer, XmlWriteMode.IgnoreSchema, false);
            string xmlFromDataTable = writer.ToString();
            XmlDocument filterPayloadDoc = new XmlDocument();
            filterPayloadDoc.LoadXml(xmlFromDataTable);
            return filterPayloadDoc;
        }

        private XmlDocument getTargetXml(int rowCount)
        {
            string sourceFolder = ParamReader.getCoreParamValue("Folder", "Source");
            XmlDocument targetDoc = new XmlDocument();
            targetDoc.Load(sourceFolder + "\\XOFilter_Template.xml");

            XmlNode uniqueIdentifierNode = targetDoc.DocumentElement.SelectSingleNode("SAAHeader/UniqueIdentifier");
            //XmlNode uniqueIdentifierNode = targetDoc.CreateElement("UniqueIdentifier");
            uniqueIdentifierNode.InnerText = System.Guid.NewGuid().ToString();
            //targetDoc.AppendChild(uniqueIdentifierNode);


            XmlNode curentDateTimeNode = targetDoc.DocumentElement.SelectSingleNode("SAAHeader/CurrentDateTime");
            //XmlNode curentDateTimeNode = targetDoc.CreateElement("CurrentDateTime");
            DateTime dt = DateTime.Now;
            string dateTimeStr = dt.ToString("yyyy-MM-dd HH:mm:ss");
            curentDateTimeNode.InnerText = dateTimeStr;
            //targetDoc.AppendChild(curentDateTimeNode);


            XmlNode rowCountNode = targetDoc.DocumentElement.SelectSingleNode("SAAHeader/ProcessDetail/NumRecords");
            //XmlNode rowCountNode = targetDoc.CreateElement("NumRecords");
            rowCountNode.InnerText = rowCount.ToString();
            //targetDoc.AppendChild(rowCountNode);

            return targetDoc;
        }   
    
        private void mergeXml(XmlDocument sourceDoc, XmlDocument targetDoc)
        {
            XmlNode targetPayloadNode = targetDoc.SelectSingleNode("//SAA_CXFilterPayload");

            foreach (XmlNode filterRecordNode in sourceDoc.SelectNodes("//CXFilterRecord"))
            {
                XmlNode targetRecordNode = targetDoc.ImportNode(filterRecordNode, true);
                targetPayloadNode.AppendChild(targetRecordNode);
            }
        }
    
    }
}
