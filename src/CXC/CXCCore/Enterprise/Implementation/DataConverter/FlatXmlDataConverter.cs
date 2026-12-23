using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml;
using CXCCore.Enterprise.Interface;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXCCore.Enterprise.Implementation.DataConverter
{
    class FlatXmlDataConverter: IDataConverter
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(FlatXmlDataConverter));

        public object ConvertData(DataTable dtClaim, IDictionary<string, string> options=null)
        {
            string rootNodeName = options[ClaimConstants.KEY_ROOT_NODE];
            string childNodeName = options[ClaimConstants.KEY_CHILD_NODE];
            string serviceRecordCountNodeName = options[ClaimConstants.KEY_SERVICE_RECORD_COUNT_NODE];
            string totalAmountNodeName = options[ClaimConstants.KEY_TOTAL_AMOUNT_NODE];

            XmlDocument targetDoc = new XmlDocument();
            XmlDeclaration targetDocDeclaration = targetDoc.CreateXmlDeclaration("1.0", "utf-8", string.Empty);

            XmlElement claimsRootElem = targetDoc.CreateElement(rootNodeName);
            targetDoc.AppendChild(claimsRootElem);
            targetDoc.InsertBefore(targetDocDeclaration, claimsRootElem);

            XmlNode serviceRecordCountNode = targetDoc.CreateElement(serviceRecordCountNodeName);
            claimsRootElem.AppendChild(serviceRecordCountNode);

            XmlNode totalAmountNode = targetDoc.CreateElement(totalAmountNodeName);
            claimsRootElem.AppendChild(totalAmountNode);



            int numOfServiceRecords = 0;
            double totalPatientLiabilityAcrossAllClaims = 0;


            foreach (DataRow drClaim in dtClaim.Rows)
            {
                XmlElement claimElem = targetDoc.CreateElement(childNodeName);
                claimsRootElem.AppendChild(claimElem);


                foreach (DataColumn dcClaim in dtClaim.Columns)
                {
                    string columnValue = null;

                    if (drClaim[dcClaim] != DBNull.Value)
                    {
                        columnValue = Convert.ToString(drClaim[dcClaim]);
                        columnValue = columnValue.Trim();
                    }

                    claimElem.AppendChild(XmlHandler.GenChildNode(targetDoc, dcClaim.ColumnName, columnValue));
                }

                double totalPatientLiability = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY]);
                totalPatientLiabilityAcrossAllClaims = totalPatientLiabilityAcrossAllClaims + totalPatientLiability;
                numOfServiceRecords++;

            }

            XmlText serviceRecordCountNodeNodeText = targetDoc.CreateTextNode(numOfServiceRecords.ToString());
            serviceRecordCountNode.AppendChild(serviceRecordCountNodeNodeText);

            XmlText totalLiabilityNodeText = targetDoc.CreateTextNode(totalPatientLiabilityAcrossAllClaims.ToString());
            totalAmountNode.AppendChild(totalLiabilityNodeText);


            int recordCountInXml = targetDoc.GetElementsByTagName(childNodeName).Count;

            StringBuilder msg = new StringBuilder("No of Claims in the generated xml: ").Append(recordCountInXml);
            Console.WriteLine(msg.ToString());
            log.Info(msg.ToString());
            if (recordCountInXml != dtClaim.Rows.Count)
            {
                throw new CXCException(new CXCExceptionContext { Comment = CoreConstants.MSG_NO_CLAIMS_DO_NOT_MATCH });
            }


            return targetDoc;
        }
    }
}
