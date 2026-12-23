using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Xml;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Model;
using CXCCore.Utility;



namespace CXC.TASC.Utility
{
    public static class TASC_Helper 
    {

     

        private static void ConsolidateAllLists(IDictionary<int, IDictionary<string, object>> tableData, int rowNumber, string tpaId, string carrierId, IDictionary<string, object> xoFileList, IDictionary<string, object> companyList, IDictionary<string, object> fileList, IDictionary<string, object> claimRecordList, IDictionary<string, object> serviceLineRecordList)
        {
            IDictionary<string, object> newList = new Dictionary<string, object>();

            Helper.CopyItems(xoFileList, newList);
            Helper.CopyItems(companyList, newList);
            Helper.CopyItems(fileList, newList);
            Helper.CopyItems(claimRecordList, newList);
            Helper.CopyItems(serviceLineRecordList, newList);
            newList[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
            newList[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            tableData.Add(rowNumber, newList);
       }


       private static void ConsolidateAllListsFromBCBSMAXml(IDictionary<int, IDictionary<string, object>> tableData, int rowNumber, string tpaId, string carrierId, IDictionary<string, object> claimRecordList, IDictionary<string, object> serviceLineRecordList, IDictionary<string, object> detfinsmList)
       {
            IDictionary<string, object> newList = new Dictionary<string, object>();
            Helper.CopyItems(claimRecordList, newList);
            Helper.CopyItems(serviceLineRecordList, newList);
            Helper.CopyItems(detfinsmList, newList);
            newList[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
            newList[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            tableData.Add(rowNumber, newList);
        }

        
        public static IDictionary<int, IDictionary<string, object>> GenerateTableDataFromABCBSXml(string mapType, XmlDocument doc, string tpaId, string carrierId)
        {
           
            IDictionary<int, IDictionary<string, object>> tableData = new Dictionary<int, IDictionary<string, object>>();
           
            XmlColumnMap xcm = DataHandler.Instance.GetColumnMap(mapType);

            XmlDocument generatedXml = new XmlDocument();

            XmlNode rootNode = doc.DocumentElement;
            XmlNodeList xoFileNodesList = doc.DocumentElement.ChildNodes;
          

            XmlNamespaceManager namespaceManager = new XmlNamespaceManager(doc.NameTable);
            namespaceManager.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");

            string rootNodeName = doc.DocumentElement.Name;

             int rowNumber = 0;

             IDictionary<string, object> xoFileList = new Dictionary<string, object>();
             Helper.PopulateList(xcm, rootNode, xoFileList, rootNodeName);
             foreach (XmlNode companyNode in doc.DocumentElement.SelectNodes("Company", namespaceManager))
             {
                IDictionary<string, object> companyList = new Dictionary<string, object>();
                Helper.PopulateList(xcm, companyNode, companyList, rootNodeName);



                foreach (XmlNode fileNode in companyNode.SelectNodes("File835", namespaceManager))
                {
                    IDictionary<string, object> fileList = new Dictionary<string, object>();
                    Helper.PopulateList(xcm, fileNode, fileList, rootNodeName);
                    MassageFileData(fileList);


                    foreach (XmlNode claimRecordNode in fileNode.SelectNodes("ClaimRecord", namespaceManager))
                    {
                        

                        IDictionary<string, object> claimRecordList = new Dictionary<string, object>();
                        Helper.PopulateList(xcm, claimRecordNode, claimRecordList, rootNodeName);

                        XmlNode patientNode = claimRecordNode.SelectSingleNode("Patient", namespaceManager);
                        Helper.PopulateList(xcm, patientNode, claimRecordList, rootNodeName);

                        XmlNode patientNameNode = patientNode.SelectSingleNode("Name", namespaceManager);
                        Helper.PopulateList(xcm, patientNameNode, claimRecordList, rootNodeName);

                        XmlNode crossOverNode = patientNode.SelectSingleNode("CrossoverInfo", namespaceManager);
                        Helper.PopulateList(xcm, crossOverNode, claimRecordList, rootNodeName);



                        XmlNode insuredNode = claimRecordNode.SelectSingleNode("Insured", namespaceManager);
                        Helper.PopulateList(xcm, insuredNode, claimRecordList, rootNodeName);


                        XmlNode serviceProviderNode = claimRecordNode.SelectSingleNode("ServiceProvider",namespaceManager);
                        Helper.PopulateList(xcm, serviceProviderNode, claimRecordList, rootNodeName);

                        XmlNode serviceProviderNameNode = serviceProviderNode.SelectSingleNode("Name", namespaceManager);
                        Helper.PopulateList(xcm, serviceProviderNameNode, claimRecordList, rootNodeName);


                        foreach (XmlNode serviceLineRecordNode in claimRecordNode.SelectNodes("ServiceLineRecord",namespaceManager))
                        {
                            IDictionary<string, object> serviceLineRecordList = new Dictionary<string, object>();
                            Helper.PopulateList(xcm, serviceLineRecordNode, serviceLineRecordList, rootNodeName);
                            MassageSLRData(serviceLineRecordList);


                            XmlNode procedureInfoNode = serviceLineRecordNode.SelectSingleNode("ProcedureInfo",namespaceManager);
                            if (procedureInfoNode != null)
                            {
                                Helper.PopulateList(xcm, procedureInfoNode, serviceLineRecordList, rootNodeName);
                            }

                            XmlNode otherPRNode = serviceLineRecordNode.SelectSingleNode("OtherPR", namespaceManager);
                            if (otherPRNode != null)
                            {
                                Helper.PopulateList(xcm, otherPRNode, serviceLineRecordList, rootNodeName);
                            }

                            ConsolidateAllLists(tableData, rowNumber, tpaId, carrierId, xoFileList, companyList, fileList, claimRecordList, serviceLineRecordList);
                            rowNumber++;
                                                 

                        }

                      
                    }


                }
            }


           

            return tableData;
        }


        public static IDictionary<int, IDictionary<string, object>> GenerateTableDataFromBCBSMAXml(string mapType, XmlDocument doc, string tpaId, string carrierId)
        {

            IDictionary<int, IDictionary<string, object>> tableData = new Dictionary<int, IDictionary<string, object>>();

            XmlColumnMap xcm = DataHandler.Instance.GetColumnMap(mapType);

            XmlDocument generatedXml = new XmlDocument();

            XmlNode rootNode = doc.DocumentElement;
            XmlNodeList xoFileNodesList = doc.DocumentElement.ChildNodes;


            XmlNamespaceManager namespaceManager = new XmlNamespaceManager(doc.NameTable);
            namespaceManager.AddNamespace("tsd", "http://namespaces.softwareag.com/tamino/TaminoSchemaDefinition");
            namespaceManager.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
            

            int rowNumber = 0;
            string rootNodeName = doc.DocumentElement.Name;

            IDictionary<string, object> xoFileList = new Dictionary<string, object>();
            Helper.PopulateList(xcm, rootNode, xoFileList, rootNodeName);
            XmlNode extractNode = doc.DocumentElement.SelectSingleNode("extract", namespaceManager);
    

            foreach (XmlNode claimRecordNode in extractNode.SelectNodes("clmrec", namespaceManager))
            {
                IDictionary<string, object> claimRecordList = new Dictionary<string, object>();
                Helper.PopulateList(xcm, claimRecordNode, claimRecordList, rootNodeName);
                MassageClaimRecordDataForBCBSMAXml(claimRecordList);
                string reimbursementType = (String)claimRecordList[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE];

                foreach (XmlNode serviceLineRecordNode in claimRecordNode.SelectNodes("detln", namespaceManager))
                {
                    IDictionary<string, object> serviceLineRecordList = new Dictionary<string, object>();
                    Helper.PopulateList(xcm, serviceLineRecordNode, serviceLineRecordList, rootNodeName);
      
                    IDictionary<string, object> detfinsmList = null;
                    foreach (XmlNode detfinsmNode in serviceLineRecordNode.SelectNodes("detfinsm", namespaceManager))
                    {
                        detfinsmList = new Dictionary<string, object>();
                        Helper.PopulateList(xcm, detfinsmNode, detfinsmList, rootNodeName);
                        double copay = Convert.ToDouble(detfinsmList[CoreConstants.DBCOLUMN_COPAY]);
                        double coins = Convert.ToDouble(detfinsmList[CoreConstants.DBCOLUMN_COINS]);
                        double deductible = Convert.ToDouble(detfinsmList[CoreConstants.DBCOLUMN_DEDUCTIBLE]);
                        if(copay!=0 || coins!=0 || deductible!=0)
                        {
                            //massageDetfinsmDataForBCBSMAXml(detfinsmList, reimbursementType);
                            break;
                        }
                    }

                    ConsolidateAllListsFromBCBSMAXml(tableData, rowNumber, tpaId, carrierId, claimRecordList, serviceLineRecordList, detfinsmList);
                    rowNumber++;
                }

            }
            return tableData;
        }


        public static DataTable GetCheckSumData(string tpaId, string type, string subtype, string outputFileNameWithPath, DateTime processedDate)
        {

            XmlDocument targetXmlDoc = new XmlDocument();
            targetXmlDoc.Load(outputFileNameWithPath);

            string serviceRecordCount = XmlHandler.GetNodeTextValue(targetXmlDoc.SelectSingleNode(ClaimConstants.XPATH_TO_SERVICE_RECORD_COUNT));
            string totalAmount = XmlHandler.GetNodeTextValue(targetXmlDoc.SelectSingleNode(ClaimConstants.XPATH_TO_TOTAL_AMOUNT));
            string reimbursementDateStr = null;

            XmlNode reimbursementDateNode = targetXmlDoc.SelectSingleNode(ClaimConstants.XPATH_TO_CROSSOVER_DATE);
            if (reimbursementDateNode != null)
            {
                reimbursementDateStr = XmlHandler.GetNodeTextValue(reimbursementDateNode);
            }

            string outputFileName = System.IO.Path.GetFileName(outputFileNameWithPath);

            DataTable dtCheckSum = DataModelHandler.MakeCheckSumTable();

            DataRow drCheckSum = dtCheckSum.NewRow();
            drCheckSum[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drCheckSum[CoreConstants.DBCOLUMN_CARRIER_ID] = null;
            drCheckSum[CoreConstants.DBCOLUMN_SERVICE_TYPE] = null;
            drCheckSum[CoreConstants.DBCOLUMN_TYPE] = type;
            drCheckSum[CoreConstants.DBCOLUMN_SUBTYPE] = subtype;

            drCheckSum[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
            drCheckSum[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = reimbursementDateStr;

            drCheckSum[CoreConstants.DBCOLUMN_FILE_NAME] = outputFileName;

            drCheckSum[CoreConstants.DBCOLUMN_ROW_COUNT] = serviceRecordCount;
            drCheckSum[CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1] = totalAmount;

            dtCheckSum.Rows.Add(drCheckSum);


            dtCheckSum.AcceptChanges();

            return dtCheckSum;
        }
   

        private static void MassageClaimRecordDataForBCBSMAXml(IDictionary<string, object> claimRecordList)
        {

            string icn = (String)claimRecordList[CoreConstants.DBCOLUMN_CLAIM_NUMBER];


            #region determine ServiceType
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            if (icn.Substring(0, 1).Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSMA_SERVICETYPE_PHARMA))
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            claimRecordList[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
            #endregion determine ServiceType


            #region determine ClaimNumber, ClaimAdjNum
            if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                string claimAdjNumber = icn.Substring(icn.Length - 2);
                icn = icn.Substring(0, icn.Length - 2);
                claimRecordList[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER] = claimAdjNumber;
                claimRecordList[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = icn;
            }
            #endregion determine ClaimNumber, ClaimAdjNum


            #region determine ReimbursementType
            string reimbursementType = (String)claimRecordList[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE];
            if (reimbursementType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSMA_REIMBURSEMENTTYPE_NEW))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            }
            else if (reimbursementType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSMA_REIMBURSEMENTTYPE_REVERSAL))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (reimbursementType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSMA_REIMBURSEMENTTYPE_ADJUSTMENT))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
            claimRecordList[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
            #endregion determine ReimbursementType


            #region determine PayTheProvider
            object payTheProviderObj = null;
            claimRecordList.TryGetValue(CoreConstants.DBCOLUMN_PAY_THE_PROVIDER, out payTheProviderObj);

            string payTheProvider = ClaimConstants.CLAIM_PAYTHEPROVIDER_NO;

            if (!serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA) && payTheProviderObj != null)
            {
                payTheProvider = Convert.ToString(payTheProviderObj);
                if (payTheProvider.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSMA_PAYTHEPROVIDER_YES))
                {
                    payTheProvider = ClaimConstants.CLAIM_PAYTHEPROVIDER_YES;
                }
                else if (payTheProvider.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_BCBSMA_PAYTHEPROVIDER_NO))
                {
                    payTheProvider = ClaimConstants.CLAIM_PAYTHEPROVIDER_NO;
                }
            }
            claimRecordList[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = payTheProvider;
            #endregion determine PayTheProvider


            claimRecordList[CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE] = ClaimConstants.CLAIM_DENIED_NO;

        }


        private static void MassageSLRData(IDictionary<string, object>  serviceLineRecordList)
        {
            /*string reimbursementType = (String)serviceLineRecordList[CoreConstants.DBColumn_ReimbursementType];
            if (reimbursementType.ToUpper().Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
            {
                serviceLineRecordList[CoreConstants.DBColumn_ReimbursementType] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }*/

            /*if (serviceLineRecordList.ContainsKey(CoreConstants.DBColumn_DisallowedReasonCode))
            {
                string diallowedReasonCode = (String)serviceLineRecordList[CoreConstants.DBColumn_DisallowedReasonCode];
                if (diallowedReasonCode.ToUpper().Equals(ClaimConstants.CLAIM_DENIED))
                {
                    serviceLineRecordList[CoreConstants.DBColumn_ClaimReceiptType] = ClaimConstants.CLAIM_DENIED;
                }
            }*/
            
        }
        

        private static void MassageFileData(IDictionary<string, object> fileList)
        {
            string serviceType = (String)fileList[CoreConstants.DBCOLUMN_SERVICE_TYPE];
            if (serviceType.ToUpper().Equals("MED"))
            {
                fileList[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            }
            else if (serviceType.ToUpper().Equals("PHAR"))
            {
                fileList[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }

        }


    }
}
