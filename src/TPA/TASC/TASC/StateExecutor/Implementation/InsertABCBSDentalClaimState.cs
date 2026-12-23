using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertABCBSDentalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState 
    {
        private new static readonly ILog log = LogManager.GetLogger(typeof(InsertABCBSDentalClaimState));
        

        protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {


            DataTable dt = Helper.ConvertClaimToDataTable(sourceFile, CoreConstants.FILE_EXTN_TXT, layoutFile, tpaId, carrierId);

            DataSet dsData = null;

            if (dt != null)
            {
                dsData = new DataSet();
                dsData.Tables.Add(dt);
            }

            XmlDocument sourceDoc = new XmlDocument();

            List<String> watchElements = new List<String>();
            watchElements.Add(ClaimConstants.XML_CLAIM_NODE_SERVICE_DATE_START);
            watchElements.Add(ClaimConstants.XML_CLAIM_NODE_SERVICE_DATE_END);

            using (Stream memStream = new MemoryStream())
            {
                XmlTextWriter xmlTextWriter = new DsDateFilterXmlTextWriter(memStream, Encoding.UTF8, watchElements);
                dt.WriteXml(xmlTextWriter);


                xmlTextWriter.Flush();
                memStream.Flush();
                memStream.Position = 0;
                sourceDoc.Load(memStream);
            }
            
            
            IDictionary<int, IDictionary<string, object>> tableData = dh.GenerateTableDataFromXml(mapType, sourceDoc, "Claim");
            

            DataTable dtClaim = DataModelHandler.MakeClaimsTable();
            long numberOfRowsAdded = dh.FillDataTable(dtClaim, tableData);

            return dtClaim;

        }



        protected override void UpdateTPAParticipantIdAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {

            int updateCountForClaims = dh.UpdateData(TASC_SQLSource.GenUpdateTPAParticipantIdSqlForDentalClaim(tpaId));

            StringBuilder processedMsg = new StringBuilder("No. of Rows updated with TPAParticipantId for CarrierId ").Append(carrierId).Append(" = ").Append(updateCountForClaims);
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }



        private class DsDateFilterXmlTextWriter : XmlTextWriter
        {
            private List<String> watchElements = null;
            private bool onWatch;


            public DsDateFilterXmlTextWriter(Stream stream, Encoding encoding, List<String> watchElements)
                : base(stream, encoding)
            {
                this.watchElements = watchElements;
            }

            public override void WriteStartElement(string prefix, string localName, string ns)
            {
                base.WriteStartElement(prefix, localName, ns);
                if (watchElements != null && watchElements.Contains(localName))
                {
                    onWatch = true;
                }
            }

            public override void WriteString(string text)
            {
                if (onWatch)
                {
                    try
                    {
                        DateTime dt = DateTime.ParseExact(text, "MMddyyyy", CultureInfo.CurrentCulture);
                        text = dt.ToString("yyyy-MM-dd");
                    }
                    catch (FormatException)
                    {
                        ;
                    }
                    onWatch = false;
                }
                base.WriteString(text);
            }
        }




    }
}
