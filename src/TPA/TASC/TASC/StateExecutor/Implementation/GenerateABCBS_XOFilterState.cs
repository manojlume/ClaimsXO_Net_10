using System;
using System.Text;
using System.Xml;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;
using CXC.TASC.Enterprise.Implementation;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class GenerateABCBS_XOFilterState : LifeCycleStateExecutor
    {
       
        private static string NODE_NAME_ROOT = "SAACrossOverFilter";
        private static string NODE_NAME_PARENT_FILTER = "SAA_CXFilterPayload";
        private static string NODE_NAME_CHILD_FILTER = "CXFilterRecord";
        private static string NODE_NAME_HEADER = "SAAHeader";

        private static string NODE_NAME_TRANSACTION_TYPE = "TransactionType";
        private static string NODE_NAME_UNIQUE_IDENTIFIER = "UniqueIdentifier";
        private static string NODE_NAME_CURRENT_DATE_TIME = "CurrentDateTime";
        private static string NODE_NAME_PROCESS_DETAIL = "ProcessDetail";
        private static string NODE_NAME_SOURCE = "Source";
        private static string NODE_NAME_DESTINATIONS = "Destinations";
        private static string NODE_NAME_DESTINATION = "Destination";

        private static string NODE_NAME_NUMBER_OF_RECORDS = "NumRecords";
        private static string NODE_NAME_TRANSFORMATION_SUCCESS_COUNT = "TransformationSuccessCount";
        private static string NODE_NAME_TRANSFORMATION_FAILURE_COUNT = "TransformationFailureCount";



        private static string NODE_NAME_PLAN_START = "PartEligStartDate";
        private static string NODE_NAME_PLAN_END = "PartEligEndDate";
        private static string NODE_NAME_PAYOR_ID = "PayorIdNum";


        private static string NODE_VALUE_CROSSOVER_FILTER = "CrossOverFilter";
        private static string NODE_VALUE_SUCCESS_COUNT = "-1";
        private static string NODE_VALUE_FAILURE_COUNT = "-1";


        private static readonly ILog log = LogManager.GetLogger(typeof(GenerateABCBS_XOFilterState));

        Security cxcSecurity = new Security();

        protected override int Run()
        {

            int returnStatus = 0;
            IDataHandler dh = DataHandler.Instance;



            DateTime currentDate = DateTime.Today;
            string currentDateStr = currentDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST_WITH_HYPHEN);



            string mapType = this.LifeCycle.MapType;
            string tpaId = this.LifeCycle.TPAId;
            string carrierId = this.LifeCycle.CarrierId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId).Append(", MapType= ").Append(mapType);
            log.Info(msg.ToString());


            string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);

            string targetName = ParamReader.GetStateParamValue(tpaId, carrierId, CoreConstants.CONFIG_STATE_GENERATE_XOF, CoreConstants.CONFIG_PARAM_TARGET_XO_FILE);
            targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATE, currentDateStr);

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new ApplicationException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                if (String.IsNullOrEmpty(mapType))
                {
                    throw new ApplicationException(CoreConstants.MSG_MAPTYPE_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                XmlDocument outputDoc = new XmlDocument();
                XmlDeclaration xdec = outputDoc.CreateXmlDeclaration(CoreConstants.XML_VERSION_1, CoreConstants.XML_ENCODING_UTF_8, null);
                outputDoc.AppendChild(xdec);

                XmlNode rootNode = outputDoc.CreateElement(NODE_NAME_ROOT);
                outputDoc.AppendChild(rootNode);


                XmlNode payloadNode = dh.GenerateXmlFromTableData(fileInstanceId, fileTypeId,
                        mapType, NODE_NAME_CHILD_FILTER, NODE_NAME_PARENT_FILTER, rootNode, TASC_SQLSource.GenSelectSqlForParticipants(tpaId, carrierId));

                int recordCount = 0;
                foreach (XmlNode filterRecordNode in payloadNode.SelectNodes(NODE_NAME_CHILD_FILTER))
                {
                    //TASC_XmlHandler.ProcessNodeForXOF(filterRecordNode);
                    ProcessNodeForXOF(filterRecordNode);

                    recordCount = recordCount + 1;
                }

                string processedMsg = "No. of " + carrierId + " Participants under TPA " + tpaId + " : " + recordCount;
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);

                if (recordCount > 0)
                {
                    XmlNode headerNode = outputDoc.CreateElement(NODE_NAME_HEADER);
                    rootNode.AppendChild(headerNode);
                    AddHeaderDetails(headerNode, recordCount, tpaId, carrierId);

                    rootNode.AppendChild(payloadNode);


                    String targetFileToSave = targetFolder + CoreConstants.filePathBackslash + targetName;
                    outputDoc.Save(targetFileToSave);


                    processedMsg = "Generated outbound XOFilter file";
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);

                }
                else
                {
                    processedMsg = "Filter file for ABCBS was not generated ";
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                    Helper.SendEmailAlertForException(this.GetType().Name, processedMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                }
            }
            catch (Exception ex)
            {
                String errorMsg = "\nError while generating XOFilter for Carrier " + carrierId + " .\n" + ex.Message + "\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);

                returnStatus = -1;
            }

            return returnStatus;

        }


        public void AddHeaderDetails(XmlNode headerNode, int recordCount, string tpaId, string carrierId)
        {
            XmlDocument xmlDoc = headerNode.OwnerDocument;

            #region transaction type
            XmlNode transactionTypeNode = xmlDoc.CreateElement(NODE_NAME_TRANSACTION_TYPE);
            transactionTypeNode.InnerText = NODE_VALUE_CROSSOVER_FILTER;
            headerNode.AppendChild(transactionTypeNode);
            #endregion transaction type


            #region unique identifier
            XmlNode uniqueIdentifierNode = xmlDoc.CreateElement(NODE_NAME_UNIQUE_IDENTIFIER);
            uniqueIdentifierNode.InnerText = System.Guid.NewGuid().ToString();
            headerNode.AppendChild(uniqueIdentifierNode);
            #endregion unique identifier


            #region current datetime
            XmlNode curentDateTimeNode = xmlDoc.CreateElement(NODE_NAME_CURRENT_DATE_TIME);
            DateTime dt = DateTime.Now;
            string dateTimeStr = dt.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN_2);
            curentDateTimeNode.InnerText = dateTimeStr;
            headerNode.AppendChild(curentDateTimeNode);
            #endregion current datetime


            #region process detail
            XmlNode processDetailNode = xmlDoc.CreateElement(NODE_NAME_PROCESS_DETAIL);
            headerNode.AppendChild(processDetailNode);

            #region source
            StringBuilder stateName = new StringBuilder(CoreConstants.CONFIG_STATE_GENERATE_XOF).Append("/").Append(TASC_Constants.CONFIG_PARAM_HEADER);
            string source = ParamReader.GetStateParamValue(tpaId, carrierId, stateName.ToString(), TASC_Constants.CONFIG_PARAM_SOURCE, true);
          
            XmlNode sourceNode = xmlDoc.CreateElement(NODE_NAME_SOURCE);
            sourceNode.InnerText = source;
            processDetailNode.AppendChild(sourceNode);
            #endregion source


            #region destinations
            XmlNode destinationsNode = xmlDoc.CreateElement(NODE_NAME_DESTINATIONS);
            processDetailNode.AppendChild(destinationsNode);

            #region destination
            stateName = new StringBuilder(CoreConstants.CONFIG_STATE_GENERATE_XOF).Append("/").Append(TASC_Constants.CONFIG_PARAM_HEADER);
            string destination = ParamReader.GetStateParamValue(tpaId, carrierId, stateName.ToString(), TASC_Constants.CONFIG_PARAM_DESTINATION, true);
            XmlNode destinationNode = xmlDoc.CreateElement(NODE_NAME_DESTINATION);
            destinationNode.InnerText = destination;
            destinationsNode.AppendChild(destinationNode);
            #endregion destination

            #endregion destinations


            #region record count
            //int recordCount = xmlDoc.GetElementsByTagName(filterRecordTag).Count;
            XmlNode recordCountNode = xmlDoc.CreateElement(NODE_NAME_NUMBER_OF_RECORDS);
            recordCountNode.InnerText = recordCount.ToString();
            processDetailNode.AppendChild(recordCountNode);
            #endregion record count


            #region transformation success count
            XmlNode successCountNode = xmlDoc.CreateElement(NODE_NAME_TRANSFORMATION_SUCCESS_COUNT);
            successCountNode.InnerText = NODE_VALUE_SUCCESS_COUNT;
            processDetailNode.AppendChild(successCountNode);
            #endregion transformation success count


            #region transformation failure count
            XmlNode failureCountNode = xmlDoc.CreateElement(NODE_NAME_TRANSFORMATION_FAILURE_COUNT);
            failureCountNode.InnerText = NODE_VALUE_FAILURE_COUNT;
            processDetailNode.AppendChild(failureCountNode);
            #endregion transformation failure count

            #endregion process detail

            return;
        }


        private void ProcessNodeForXOF(XmlNode recordNode)
        {
            XmlNode startDateNode = recordNode.SelectSingleNode(NODE_NAME_PLAN_START);
            XmlText startDateTextNode = (XmlText)startDateNode.FirstChild;
            DateTime startDate = Convert.ToDateTime(startDateTextNode.Value);
            string startDateStr = String.Format(String.Format("{0:yyyyMMdd}", startDate));
            startDateNode.FirstChild.Value = startDateStr;


            XmlNode endDateNode = recordNode.SelectSingleNode(NODE_NAME_PLAN_END);
            XmlText endDateTextNode = (XmlText)endDateNode.FirstChild;
            DateTime endDate = Convert.ToDateTime(endDateTextNode.Value);
            string endDateStr = String.Format(String.Format("{0:yyyyMMdd}", endDate));
            endDateNode.FirstChild.Value = endDateStr;

            TASC_XmlHandler.UnsecureNode(cxcSecurity, recordNode, NODE_NAME_PAYOR_ID);
            return;
        }

    }


}
