using System.Xml;
using CXCCore;

namespace CXC.TASC.Enterprise.Implementation
{
    public class TASC_XmlHandler : CXCCore.Enterprise.Implementation.XmlHandler
    {

        private TASC_XmlHandler():base ()
        {
        }


        public static string ProcessNodeForGenTASCClaims(XmlNode recordNode)
        {
            XmlNode serviceTypeNode = recordNode.SelectSingleNode(TASC_Constants.COLUMN_SERVICE_TYPE);

            string serviceType = GetNodeTextValue(serviceTypeNode);
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                serviceTypeNode.FirstChild.Value = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH_ALT;
            }

            XmlNode tascId = recordNode.SelectSingleNode(TASC_Constants.COLUMN_TPA_PARTICIPANT_ID);

            string textToReplace2 = GetNodeTextValue(tascId);
            if (textToReplace2.Length == 12)
            {
                textToReplace2 = textToReplace2.Insert(4, "-");
                textToReplace2 = textToReplace2.Insert(9, "-");
                tascId.FirstChild.Value = textToReplace2;
            }


            XmlDocument xmlDoc = recordNode.OwnerDocument;
            XmlElement notesNode = xmlDoc.CreateElement(TASC_Constants.COLUMN_CXC_NOTES);
            recordNode.AppendChild(notesNode);


            XmlNode IdNode = recordNode.SelectSingleNode(TASC_Constants.COLUMN_CXC_ID);
            string idText = GetNodeTextValue(IdNode);



            //if (!serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            //{
            //    ResetProviderInfo(recordNode);
            //}

            return idText;
        }


        public static string ProcessNodeForGenTASCManualClaims(XmlNode recordNode, bool addOrphanIndicator=true)
        {
            XmlNode serviceTypeNode = recordNode.SelectSingleNode(TASC_Constants.COLUMN_SERVICE_TYPE);

            string serviceType = GetNodeTextValue(serviceTypeNode);
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                serviceTypeNode.FirstChild.Value = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH_ALT;
            }

            XmlNode tascId = recordNode.SelectSingleNode(TASC_Constants.COLUMN_TPA_PARTICIPANT_ID);

            string textToReplace2 = GetNodeTextValue(tascId);
            if (textToReplace2.Length == 12)
            {
                textToReplace2 = textToReplace2.Insert(4, "-");
                textToReplace2 = textToReplace2.Insert(9, "-");
                tascId.FirstChild.Value = textToReplace2;
            }

            XmlNode processedNode = recordNode.SelectSingleNode(TASC_Constants.COLUMN_PROCESSED); ;
            string processedFlag = GetNodeTextValue(processedNode);

            #region set CXC Notes
            string notesValue = GetCXCNotes(processedFlag);
            XmlDocument xmlDoc = recordNode.OwnerDocument;
            XmlElement notesNode = GenChildNode(xmlDoc, TASC_Constants.COLUMN_CXC_NOTES, notesValue);
            recordNode.AppendChild(notesNode);
            #endregion set CXC Notes

            if (addOrphanIndicator)
            {
                XmlNode reimbursementTypeNode = recordNode.SelectSingleNode(TASC_Constants.COLUMN_REIMBURSEMENT_TYPE);
                string reimbursementType = GetNodeTextValue(reimbursementTypeNode);
                UpdateTextValue(reimbursementTypeNode, reimbursementType + ClaimConstants.CLAIM_INDICATOR_FOR_ORPHAN);
            }


            XmlNode IdNode = recordNode.SelectSingleNode(TASC_Constants.COLUMN_CXC_ID);
            string id = GetNodeTextValue(IdNode);


            XmlNode targetSystemNode = recordNode.SelectSingleNode(TASC_Constants.COLUMN_TARGET_SYSTEM); ;
            string targetSystem = GetNodeTextValue(targetSystemNode);

            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA) && targetSystem != null && targetSystem.Equals(ClaimConstants.TARGET_SYSTEM_BPS)) 
            {
                ResetProviderInfo(recordNode);
            }

            recordNode.RemoveChild(processedNode);
            return id;
        }


        private static void ResetProviderInfo(XmlNode recordNode)
        {
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER_ID);
            //ResetNodeValue(recordNode, "ProviderNum");
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER);
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER_NAME);
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER_FIRST_NAME);
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER_LAST_NAME);
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER_ADDRESS_1);
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER_ADDRESS_2);
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER_CITY);
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER_STATE);
            ResetNodeValue(recordNode, TASC_Constants.COLUMN_PROVIDER_ZIP);

        }


        private static void ResetNodeValue(XmlNode recordNode, string nodeName)
        {
            XmlNode fieldNode = recordNode.SelectSingleNode(nodeName);
            if (fieldNode != null && fieldNode.FirstChild!=null)
            {
                fieldNode.FirstChild.Value = null;
            }
            
        }


        private static string GetCXCNotes(string processedFlag)
        {
            string notesValue = TASC_Constants.CLAIM_NOTES_FOR_SAAID;

            if (processedFlag.Equals(ClaimConstants.CLAIM_PROCESSED_NOHISTORY))
            {
                notesValue = ClaimConstants.CLAIM_NOTES_FOR_NOHISTORY;
            }
            else if (processedFlag.Equals(TASC_Constants.CLAIM_PROCESSED_SENTTOTAR))
            {
                notesValue = TASC_Constants.CLAIM_NOTES_FOR_TOTAR;
            }
            else if (processedFlag.Equals(TASC_Constants.CLAIM_PROCESSED_NOTSENTTOTWI))
            {
                notesValue = TASC_Constants.CLAIM_NOTES_FOR_NOTSENTTOTWI;
            }
            else if (processedFlag.Equals(ClaimConstants.CLAIM_PROCESSED_OTHERPR))
            {
                notesValue = ClaimConstants.CLAIM_NOTES_FOR_OTHERPR;
            }

            return notesValue;
        }

    
    }

}
