
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using CXCCore.Model;
using CXCSecurity.Source.Implementation;
namespace CXCCore.Enterprise.Implementation
{
    public class XmlHandler
    {
        protected XmlHandler()
        {
        }


        
        public static XmlNode ProcessNodeForMergeXOF(XmlNode recordNode)
        {
            XmlNode channelType = recordNode.SelectSingleNode("Channel");

            string textToReplace = string.Empty;

            if (channelType != null && channelType.FirstChild.GetType() == typeof(System.Xml.XmlText))
            {
                XmlText nodeValue = (XmlText)channelType.FirstChild;
                textToReplace = nodeValue.Value;
                if (textToReplace.Equals("M"))
                {
                    channelType.FirstChild.Value = "H";
                }
            }

            ProcessNodeToRemoveHyphensFromTPAParticipantId(recordNode);

            RemoveHyphens(recordNode, CoreConstants.XML_XOFILTER_EIN);
            RemoveHyphens(recordNode, CoreConstants.XML_XOFILTER_PAYORID);

            XmlDocument xmlDoc = recordNode.OwnerDocument;

            #region set IdTypeCd
            string idTypeCd = "C";
            XmlElement idTypeCdNode = GenChildNode(xmlDoc, "IdTypeCd", idTypeCd);
            recordNode.AppendChild(idTypeCdNode);
            #endregion set IdTypeCd


            #region set FileLoadDate
            string fileLoadDate = String.Format("{0:yyyyMMdd}", DateTime.Today);
            XmlElement fileLoadDateNode = GenChildNode(xmlDoc, "FileLoadDate", fileLoadDate);
            recordNode.AppendChild(fileLoadDateNode);
            #endregion set FileLoadDate


            #region set ParticipantPartialId
            XmlNode participantIdNode = recordNode.SelectSingleNode("ParticipantId");
            if (participantIdNode != null)
            {
                string participantId = GetNodeTextValue(participantIdNode);
                if (!String.IsNullOrEmpty(participantId))
                {
                    participantId = participantId.Trim();
                    int len = participantId.Length;
                    string partialParticipantId = participantId.Substring(len - 4, 4);
                    XmlElement partialParticipantIdNode = GenChildNode(xmlDoc, "ParticipantPartialId", partialParticipantId);
                    recordNode.AppendChild(partialParticipantIdNode);
                }
            }
            #endregion set ParticipantPartialId

            return recordNode;
        }
        

        public static XmlNode ProcessNodeToRemoveHyphensFromTPAParticipantId(XmlNode recordNode)
        {
            XmlNode tpaParticipantId = recordNode.SelectSingleNode(CoreConstants.XML_XOFILTER_TPAPARTICIPANTID); 

            string textToReplace2 = string.Empty;

            if (tpaParticipantId != null && tpaParticipantId.FirstChild.GetType() == typeof(System.Xml.XmlText))
            {
                XmlText nodeValue = (XmlText)tpaParticipantId.FirstChild;
                textToReplace2 = nodeValue.Value.Trim();
                if (textToReplace2.Length == 14
                    && textToReplace2.IndexOf('-') == 4
                    && textToReplace2.LastIndexOf('-') == 9)
                {
                    textToReplace2 = textToReplace2.Remove(4, 1);
                    textToReplace2 = textToReplace2.Remove(8, 1);
                        
                }
                tpaParticipantId.FirstChild.Value = textToReplace2;
            }

            return recordNode;
        }

        
        public static string ProcessNodeForGenClaims(XmlNode recordNode)
        {
            XmlNode tpaParticipantId = recordNode.SelectSingleNode("TPAParticipantId");

            string textToReplace2 = GetNodeTextValue(tpaParticipantId);
            if (textToReplace2.Length == 12)
            {
                textToReplace2 = textToReplace2.Insert(4, "-");
                textToReplace2 = textToReplace2.Insert(9, "-");
                tpaParticipantId.FirstChild.Value = textToReplace2;
            }


            XmlDocument xmlDoc = recordNode.OwnerDocument;
            XmlElement notesNode = xmlDoc.CreateElement("CXC_Notes");
            recordNode.AppendChild(notesNode);


            XmlNode IdNode = recordNode.SelectSingleNode("CXCId");
            string idText = GetNodeTextValue(IdNode);

            return idText;
        }


        public static string ProcessNodeForManualClaims(XmlNode recordNode, bool addOrphanIndicator=true)
        {
            XmlNode channelType = recordNode.SelectSingleNode("ServiceType");

            string textToReplace = GetNodeTextValue(channelType);
            if (textToReplace.Equals("H"))
            {
                channelType.FirstChild.Value = "M";
            }

            XmlNode tascId = recordNode.SelectSingleNode("TPAParticipantId");

            string textToReplace2 = GetNodeTextValue(tascId);
            if (textToReplace2.Length == 12)
            {
                textToReplace2 = textToReplace2.Insert(4, "-");
                textToReplace2 = textToReplace2.Insert(9, "-");
                tascId.FirstChild.Value = textToReplace2;
            }

            XmlNode processedNode = recordNode.SelectSingleNode("Processed");
            string processedFlag = GetNodeTextValue(processedNode);

            #region set CXC Notes
            string notesValue = GetCXCNotes(processedFlag);
            XmlDocument xmlDoc = recordNode.OwnerDocument;
            XmlElement notesNode = GenChildNode(xmlDoc, "CXC_Notes", notesValue);
            recordNode.AppendChild(notesNode);
            #endregion set CXC Notes

            if (addOrphanIndicator)
            {
                XmlNode reimbursementTypeNode = recordNode.SelectSingleNode("ReimbursementType");
                string reimbursementType = GetNodeTextValue(reimbursementTypeNode);
                UpdateTextValue(reimbursementTypeNode, reimbursementType + ClaimConstants.CLAIM_INDICATOR_FOR_ORPHAN);
            }


            XmlNode IdNode = recordNode.SelectSingleNode("CXCId");
            string id = GetNodeTextValue(IdNode);

            recordNode.RemoveChild(processedNode);
            return id;
        }


        private static string GetCXCNotes(string processedFlag)
        {
            string notesValue = processedFlag;

            return notesValue;
        }


        public static XmlDocument GenerateCOCClaimXml(XmlDocument xmlDoc, string recordElem, string groupByColumnName = "TPAParticipantId")
        {
            string[] parameters = { "PatientFirstName", "PatientLastName" };
            XmlDocument targetDoc = new XmlDocument();
            XmlDeclaration targetDocDeclaration = targetDoc.CreateXmlDeclaration("1.0", "utf-8", string.Empty);

            XmlElement rootElemOfSourceDoc = xmlDoc.DocumentElement;

            XmlElement claimsRootElem = targetDoc.CreateElement("COCClaims");
            targetDoc.AppendChild(claimsRootElem);

            targetDoc.InsertBefore(targetDocDeclaration, claimsRootElem);

            XmlNode serviceRecordCountNode = targetDoc.CreateElement("ServiceRecordCount");
            claimsRootElem.AppendChild(serviceRecordCountNode);

            XmlNode totalAmountNode = targetDoc.CreateElement("TotalAmount");
            claimsRootElem.AppendChild(totalAmountNode);

            ISet<string> participantIDs = GetNodeTextValues(xmlDoc.GetElementsByTagName(groupByColumnName));

            int numOfServiceRecords = 0;
            double totalPatientLiabilityAcrossAllClaims = 0;

            foreach (string participantID in participantIDs)
            {
                XmlNodeList participantIDNodes = rootElemOfSourceDoc.SelectNodes(recordElem + "[" + groupByColumnName + " = \"" + participantID + "\"]");

                string tpaParticipantId = GetNodeTextValue(participantIDNodes[0].SelectSingleNode("TPAParticipantId"));
                string participantSSN = GetNodeTextValue(participantIDNodes[0].SelectSingleNode("ParticipantSSN"));
                string employerName = GetNodeTextValue(participantIDNodes[0].SelectSingleNode("EmployerName"));
                IDictionary<string, Patient> patients = GetNodesTextValue(participantIDNodes, parameters);

                foreach (Patient patient in patients.Values)
                {
                    string firstName = patient.FirstName;
                    string lastName = patient.LastName;

                    XmlNodeList nodesForPatient = rootElemOfSourceDoc.SelectNodes(recordElem + "[" + groupByColumnName + " = \"" + participantID + "\" and PatientFirstName = \"" + firstName + "\" and PatientLastName = \"" + lastName + "\"]");

                    ISet<string> claimNumbers = GetNodeTextValuesForChild(nodesForPatient, "ClaimNumber");

                    XmlElement claimElem = targetDoc.CreateElement("COCClaim");
                    claimsRootElem.AppendChild(claimElem);

                    claimElem.AppendChild(GenChildNode(targetDoc, "TPAParticipantId", tpaParticipantId));
                    claimElem.AppendChild(GenChildNode(targetDoc, "ParticipantSSN", participantSSN));
                    claimElem.AppendChild(GenChildNode(targetDoc, "EmployerName", employerName));
                    claimElem.AppendChild(GenChildNode(targetDoc, "PatientLastName", lastName));
                    claimElem.AppendChild(GenChildNode(targetDoc, "PatientFirstName", firstName));

                    ImportAndAddChildNode(targetDoc, nodesForPatient[0], claimElem, "PatientMiddleName");
                    ImportAndAddChildNode(targetDoc, nodesForPatient[0], claimElem, "PatientSuffix");
                    ImportAndAddChildNode(targetDoc, nodesForPatient[0], claimElem, "PatientSSN");
                    ImportAndAddChildNode(targetDoc, nodesForPatient[0], claimElem, "PatientId");
                    ImportAndAddChildNode(targetDoc, nodesForPatient[0], claimElem, "DependencyCode");


                    XmlElement claimRecordsElem = targetDoc.CreateElement("ClaimRecords");
                    claimElem.AppendChild(claimRecordsElem);

                    foreach (string claimNumber in claimNumbers)
                    {
                        XmlNodeList nodesForThisClaimNumber = rootElemOfSourceDoc.SelectNodes(recordElem + "[PatientFirstName = \"" + firstName + "\" and PatientLastName = \"" + lastName + "\" and ClaimNumber= \"" + claimNumber + "\"]");


                        double totalPatientLiability = 0;

                        XmlElement claimRecordElem = targetDoc.CreateElement("ClaimRecord");
                        claimRecordsElem.AppendChild(claimRecordElem);

                        XmlElement serviceRecordRootElem = targetDoc.CreateElement("ServiceRecords");
                        claimRecordElem.AppendChild(serviceRecordRootElem);

                        foreach (XmlNode nodeForThisClaimNumber in nodesForThisClaimNumber)
                        {

                            XmlElement serviceRecordElem = targetDoc.CreateElement("ServiceRecord");
                            serviceRecordRootElem.AppendChild(serviceRecordElem);

                            string totalPatientLiabilityStr = GetNodeTextValue(nodeForThisClaimNumber.SelectSingleNode("TotalPatientLiability"));

                            if (!String.IsNullOrEmpty(totalPatientLiabilityStr))
                            {
                                double currTotalPatientLiability = Double.Parse(totalPatientLiabilityStr);
                                totalPatientLiability += currTotalPatientLiability;
                                totalPatientLiabilityAcrossAllClaims = totalPatientLiabilityAcrossAllClaims + currTotalPatientLiability;
                            }

                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceNumber");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceType");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ReimbursementType");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceDateStart");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceDateEnd");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceDescription");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ProcedureCode");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ReimbursementDate");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "TotalPatientLiability");

                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "AmountCoInsurance");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "AmountDeductible");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "AmountCoPay");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "AmountOverAndBeyond");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "AmountNotCovered");

                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "AmountCharged");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "AmountAllowed");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "AmountPaid");

                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProviderTaxID");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProviderCompName");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProviderFirstName");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProviderLastName");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProviderAddress1");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProviderAddress2");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProviderCity");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProviderState");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProviderZip");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "ServiceProvider");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "PayTheProvider");

                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "DisallowedReasonCode");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "QMEValid");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "QMEId");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "CXC_Notes");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "CarrierId");

                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "CXCId");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "InNetwork");
                            ImportAndAddChildNode(targetDoc, nodeForThisClaimNumber, serviceRecordElem, "Location");


                            numOfServiceRecords++;
                        }

                        claimRecordElem.AppendChild(GenChildNode(targetDoc, "ClaimNumber", claimNumber));
                        claimRecordElem.AppendChild(GenChildNode(targetDoc, "ClaimTotalRemainingLiability", totalPatientLiability.ToString()));
                    }


                }

            }

            XmlText serviceRecordCountNodeNodeText = targetDoc.CreateTextNode(numOfServiceRecords.ToString());
            serviceRecordCountNode.AppendChild(serviceRecordCountNodeNodeText);

            XmlText totalLiabilityNodeText = targetDoc.CreateTextNode(totalPatientLiabilityAcrossAllClaims.ToString());
            totalAmountNode.AppendChild(totalLiabilityNodeText);


            return targetDoc;
        }

        
        public static XmlNode RemoveHyphens(XmlNode recordNode, string elementName)
        {
            XmlNode elementNode = recordNode.SelectSingleNode(elementName);

            string textToReplace2 = string.Empty;

            if (elementNode != null && elementNode.FirstChild.GetType() == typeof(System.Xml.XmlText))
            {
                XmlText nodeValue = (XmlText)elementNode.FirstChild;
                textToReplace2 = nodeValue.Value.Trim();

                textToReplace2=textToReplace2.Replace("-", "");
                elementNode.FirstChild.Value = textToReplace2;
            }

            return recordNode;
        }
        

        public static string GetNodeTextValue(XmlNode node)
        {
            string textValue = string.Empty;

            if (node != null && node.FirstChild != null && node.FirstChild.GetType() == typeof(System.Xml.XmlText))
            {
                XmlText nodeValue = (XmlText)node.FirstChild;
                textValue = nodeValue.Value;
            }
            
            return textValue;
        }


        public static ISet<string> GetNodeTextValues(XmlNodeList nodeList)
        {
            ISet<string> textValues = new HashSet<string>();

            foreach (XmlNode tpaParticipantNodes in nodeList)
            {
                string nodeTextValue = GetNodeTextValue(tpaParticipantNodes);
                if (!string.IsNullOrEmpty(nodeTextValue))
                    textValues.Add(nodeTextValue);
            }

            return textValues;
        }

        
        private static IDictionary<string, Patient> GetNodesTextValue(XmlNodeList nodeList, string[] parameters)
        {
            IDictionary<string, Patient> nodesTextValue = new Dictionary<string, Patient>();

            foreach (XmlNode node in nodeList)
            {
                string firstParamValue = GetNodeTextValue(node.SelectSingleNode(parameters[0]));
                string secondParamValue = GetNodeTextValue(node.SelectSingleNode(parameters[1]));


                if (!string.IsNullOrEmpty(firstParamValue) && !string.IsNullOrEmpty(secondParamValue))
                {
                    StringBuilder sb = new StringBuilder(firstParamValue);
                    sb.Append("|").Append(secondParamValue);

                    if (!nodesTextValue.ContainsKey(sb.ToString()))
                    {
                        Patient patient = new Patient(firstParamValue, secondParamValue);
                        nodesTextValue.Add(sb.ToString(), patient);
                    }
                }
            }

            return nodesTextValue;
        }
        

        public static XmlElement GenChildNode(XmlDocument xDoc, string elemName, string textValue)
        {
            XmlElement childNode = xDoc.CreateElement(elemName);
            XmlText childNodeText = xDoc.CreateTextNode(textValue);
            childNode.AppendChild(childNodeText);

            return childNode;
        }


        private static void ImportAndAddChildNode(XmlDocument targetDocument, XmlNode fromNode, XmlElement toElem, string xpath)
        {
            XmlNode fromSelectedNode = fromNode.SelectSingleNode(xpath);
            if (fromSelectedNode != null)
            {
                XmlNode recordNode = targetDocument.ImportNode(fromSelectedNode, true);
                if (recordNode != null)
                    toElem.AppendChild(recordNode);
            }
        }


        private static ISet<string> GetNodeTextValuesForChild(XmlNodeList nodes, string elemName)
        {
            ISet<string> nodeTextValues = new HashSet<string>();

            foreach (XmlNode node in nodes)
            {
                nodeTextValues.Add(GetNodeTextValue(node.SelectSingleNode(elemName)));
            }

            return nodeTextValues;
        }


        public static void UpdateTextValue(XmlNode node, string textValue)
        {
            if (node.FirstChild != null && node.FirstChild.GetType() == typeof(System.Xml.XmlText))
            {
                node.FirstChild.InnerText = textValue;
            }
        }


        public static void SecureNode(Security cxcSecurity, XmlNode parentNode, String nodeToBeSecured)
        {
            XmlNode nodeToBeModified = parentNode.SelectSingleNode(nodeToBeSecured);
            string decryptedValue = XmlHandler.GetNodeTextValue(nodeToBeModified);
            if (!String.IsNullOrEmpty(decryptedValue))
            {
                String encryptedValue = cxcSecurity.Encrypt(decryptedValue.Trim().ToUpper());
                XmlHandler.UpdateTextValue(nodeToBeModified, encryptedValue);
            }
        }


        public static void UnsecureNode(Security cxcSecurity, XmlNode parentNode, String nodeToBeUnSecured)
        {
            XmlNode nodeToBeModified = parentNode.SelectSingleNode(nodeToBeUnSecured);

            string encryptedValue = XmlHandler.GetNodeTextValue(nodeToBeModified);
            if (!String.IsNullOrEmpty(encryptedValue))
            {
                String decryptedValue = cxcSecurity.Decrypt(encryptedValue);
                XmlHandler.UpdateTextValue(nodeToBeModified, decryptedValue);
            }
        }


        public static bool HasChildNodes(XmlNode node)
        {
            bool hasChildNodes = false;
            if (node != null)
            {
                XmlNodeList childNodeList = node.SelectNodes("*");
                if (childNodeList != null && childNodeList.Count > 0)
                {
                    hasChildNodes = true;
                }
            }

            return hasChildNodes;
        }

    }
}
