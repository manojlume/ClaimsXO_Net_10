
using System;
using System.Collections;
using System.Data;
using System.Text;
using CXC.TSP.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXC.TSP.StateExecutor.Implementation
{
    class GenerateExpressScriptsEligState : AbsGenerateFileState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(GenerateExpressScriptsEligState));

        private string customerId=null;
        private string customerName=null;
        private string jobName=null;
        private string recordLength = null;
        private string blockSize = null;
        private string contactPerson = null;
        private string phoneNumber = null;
        private string processMode = null;
        private string versionNumber = null;
        private string releaseNumber = null;
        private string updateType = null;
        private string transmissionNumber = null;



        //private int HEADER_LENGTH_RECORD_TYPE = 1;
        private int HEADER_LENGTH_CUSTOMER_ID = 4;
        private int HEADER_LENGTH_CUSTOMER_NAME = 8;
        private int HEADER_LENGTH_JOB_NAME = 8;

        private int HEADER_LENGTH_RECORD_LENGTH = 5;
        private int HEADER_LENGTH_BLOCK_SIZE = 5;
        //private int HEADER_LENGTH_CURRENT_DATE = 8;
        //private int HEADER_LENGTH_CURRENT_TIME = 8;
        private int HEADER_LENGTH_CONTACT_PERSON = 16;
        private int HEADER_LENGTH_PHONE_NUMBER = 10;
        private int HEADER_LENGTH_PROCESS_MODE = 1;
        private int HEADER_LENGTH_FILLER1 = 2;
        private int HEADER_LENGTH_VERSION_NUMBER = 2;
        private int HEADER_LENGTH_RELEASE_NUMBER = 2;
        private int HEADER_LENGTH_UPDATE_TYPE = 1;
        private int HEADER_LENGTH_GENERATED_TERM_DATE = 8;
        private int HEADER_LENGTH_TRANSMISSION_NUMBER = 5;
        private int HEADER_LENGTH_FILLER2 = 906;


        //private int TRAILER_LENGTH_RECORD_TYPE = 1;
        private int TRAILER_LENGTH_CUSTOMER_ID = 4;
        private int TRAILER_LENGTH_CUSTOMER_NAME = 8;
        private int TRAILER_LENGTH_JOB_NAME = 8;

        private int TRAILER_LENGTH_RECORD_LENGTH = 5;
        private int TRAILER_LENGTH_BLOCK_SIZE = 5;
        //private int TRAILER_LENGTH_CURRENT_DATE = 8;
        //private int TRAILER_LENGTH_CURRENT_TIME = 8;
        private int TRAILER_LENGTH_CONTACT_PERSON = 16;
        private int TRAILER_LENGTH_PHONE_NUMBER = 10;
        private int TRAILER_LENGTH_TOTAL_RECORDS = 9;
        private int TRAILER_LENGTH_FILLER1 = 918;


        private string HEADER_INDICATOR = "H";
        private string TRAILER_INDICATOR = "T";


        private DateTime? lastUpdatedDate = null;


        protected override string GetSelectSql()
        {
            ReadFromConfig();
            return TSP_SQLSource.GenSelectEligSql(tpaId, carrierId, true);
        }


        protected override void MassageDataRow(DataRow drElig)
        {
            string isStatic = Helper.GetStringValue(drElig, CoreConstants.DBCOLUMN_IS_STATIC);
            if (lastUpdatedDate == null && isStatic.Equals(ClaimConstants.IS_STATIC_NO))
            {
                lastUpdatedDate = Convert.ToDateTime(drElig[CoreConstants.DBCOLUMN_LAST_UPDATED_DATE]);
            }

        }

      
        protected override Hashtable GetHeader(DataTable dtClaim)
        {
            StringBuilder header = new StringBuilder(HEADER_INDICATOR);

            string tempCustomerId = null;
            string tempCustomerName = null;
            string tempJobName = null;
            string tempRecordLength = null;
            string tempBlockSize = null;
            string tempContactPerson = null;
            string tempPhoneNumber = null;
            string tempProcessMode = null;
            string tempVersionNumber = null;
            string tempReleaseNumber = null;
            string tempUpdateType = null;
            string tempTransmissionNumber = null;


            if (customerId.Length < HEADER_LENGTH_CUSTOMER_ID)
            {
                tempCustomerId = customerId.PadRight(HEADER_LENGTH_CUSTOMER_ID, ' ');
            }
            else
            {
                tempCustomerId = customerId.Substring(0, HEADER_LENGTH_CUSTOMER_ID);
            }



            if (customerName.Length < HEADER_LENGTH_CUSTOMER_NAME)
            {
                tempCustomerName = customerName.PadRight(HEADER_LENGTH_CUSTOMER_NAME, ' ');
            }
            else
            {
                tempCustomerName = customerName.Substring(0, HEADER_LENGTH_CUSTOMER_NAME);
            }



            if (jobName.Length < HEADER_LENGTH_JOB_NAME)
            {
                tempJobName = jobName.PadRight(HEADER_LENGTH_JOB_NAME, ' ');
            }
            else
            {
                tempJobName = jobName.Substring(0, HEADER_LENGTH_JOB_NAME);
            }

            tempRecordLength = recordLength.PadLeft(HEADER_LENGTH_RECORD_LENGTH, '0');
            tempBlockSize = blockSize.PadLeft(HEADER_LENGTH_BLOCK_SIZE, '0');
            string currentDate = String.Format("{0:yyyyMMdd}", DateTime.Today);
            string currentTime = String.Format("{0:hhmmssff}", DateTime.Now);


            if (contactPerson.Length < HEADER_LENGTH_CONTACT_PERSON)
            {
                tempContactPerson = contactPerson.PadRight(HEADER_LENGTH_CONTACT_PERSON, ' ');
            }
            else
            {
                tempContactPerson = contactPerson.Substring(0, HEADER_LENGTH_CONTACT_PERSON);
            }


            if (phoneNumber.Length < HEADER_LENGTH_PHONE_NUMBER)
            {
                tempPhoneNumber = phoneNumber.PadRight(HEADER_LENGTH_PHONE_NUMBER, ' ');
            }
            else
            {
                tempPhoneNumber = phoneNumber.Substring(0, HEADER_LENGTH_PHONE_NUMBER);
            }




         
            tempProcessMode = processMode.Substring(0, HEADER_LENGTH_PROCESS_MODE);
            


            string filler1 = "";
            filler1 = filler1.PadLeft(HEADER_LENGTH_FILLER1, ' ');

            tempVersionNumber = versionNumber.PadLeft(HEADER_LENGTH_VERSION_NUMBER, '0');
            tempReleaseNumber = releaseNumber.PadLeft(HEADER_LENGTH_RELEASE_NUMBER, '0');


            tempUpdateType = updateType.Substring(0, HEADER_LENGTH_UPDATE_TYPE);
           



            string generatedTermDate = "";
            generatedTermDate = generatedTermDate.PadLeft(HEADER_LENGTH_GENERATED_TERM_DATE, ' ');

            tempTransmissionNumber = "";
            tempTransmissionNumber = tempTransmissionNumber.PadLeft(HEADER_LENGTH_TRANSMISSION_NUMBER, ' ');



            string filler2 = "";
            filler2 = filler2.PadLeft(HEADER_LENGTH_FILLER2, ' ');



      
            header.Append(tempCustomerId);
            header.Append(tempCustomerName);
            header.Append(tempJobName);
            header.Append(tempRecordLength);
            header.Append(tempBlockSize);
            header.Append(currentDate);
            header.Append(currentTime);
            header.Append(tempContactPerson);
            header.Append(tempPhoneNumber);
            header.Append(tempProcessMode);
            header.Append(filler1);

            header.Append(tempVersionNumber);
            header.Append(tempReleaseNumber);
            header.Append(tempUpdateType);
            header.Append(generatedTermDate);
            header.Append(tempTransmissionNumber);
            header.Append(filler2);


            Hashtable htblHeader = new Hashtable();
            htblHeader.Add(CoreConstants.KEY_HEADER_ROW, header.ToString());
            return htblHeader;

        }

        
        protected override Hashtable GetTrailer(DataTable dtClaim)
        {
            StringBuilder trailer = new StringBuilder(TRAILER_INDICATOR);

            string tempCustomerId = null;
            string tempCustomerName = null;
            string tempJobName = null;
            string tempRecordLength = null;
            string tempBlockSize = null;
            string tempContactPerson = null;
            string tempPhoneNumber = null;
           


            if (customerId.Length < TRAILER_LENGTH_CUSTOMER_ID)
            {
                tempCustomerId = customerId.PadRight(TRAILER_LENGTH_CUSTOMER_ID, ' ');
            }
            else
            {
                tempCustomerId = customerId.Substring(0, TRAILER_LENGTH_CUSTOMER_ID);
            }



            if (customerName.Length < TRAILER_LENGTH_CUSTOMER_NAME)
            {
                tempCustomerName = customerName.PadRight(TRAILER_LENGTH_CUSTOMER_NAME, ' ');
            }
            else
            {
                tempCustomerName = customerName.Substring(0, TRAILER_LENGTH_CUSTOMER_NAME);
            }


    
            if (jobName.Length < TRAILER_LENGTH_JOB_NAME)
            {
                tempJobName = jobName.PadRight(TRAILER_LENGTH_JOB_NAME, ' ');
            }
            else
            {
                tempJobName = jobName.Substring(0, TRAILER_LENGTH_JOB_NAME);
            }


            tempRecordLength = recordLength.PadLeft(TRAILER_LENGTH_RECORD_LENGTH, '0');
            tempBlockSize = blockSize.PadLeft(TRAILER_LENGTH_BLOCK_SIZE, '0');

            string currentDate = String.Format("{0:yyyyMMdd}", DateTime.Today);
            string currentTime = String.Format("{0:hhmmssff}", DateTime.Now);


            if (contactPerson.Length < TRAILER_LENGTH_CONTACT_PERSON)
            {
                tempContactPerson = contactPerson.PadRight(TRAILER_LENGTH_CONTACT_PERSON, ' ');
            }
            else
            {
                tempContactPerson = contactPerson.Substring(0, TRAILER_LENGTH_CONTACT_PERSON);
            }


            if (phoneNumber.Length < TRAILER_LENGTH_PHONE_NUMBER)
            {
                tempPhoneNumber = phoneNumber.PadRight(TRAILER_LENGTH_PHONE_NUMBER, ' ');
            }
            else
            {
                tempPhoneNumber = phoneNumber.Substring(0, TRAILER_LENGTH_PHONE_NUMBER);
            }


            int rowCount = 0;
            if (dtClaim != null && dtClaim.Rows != null)
            {
                rowCount = dtClaim.Rows.Count;
            }

            string rowCountStr = rowCount.ToString();
            rowCountStr = rowCountStr.PadLeft(TRAILER_LENGTH_TOTAL_RECORDS, '0');

            string filler1 = "";
            filler1 = filler1.PadLeft(TRAILER_LENGTH_FILLER1, ' ');


            trailer.Append(tempCustomerId);
            trailer.Append(tempCustomerName);
            trailer.Append(tempJobName);
            trailer.Append(tempRecordLength);
            trailer.Append(tempBlockSize);
            trailer.Append(currentDate);
            trailer.Append(currentTime);
            trailer.Append(tempContactPerson);
            trailer.Append(tempPhoneNumber);
            trailer.Append(rowCountStr);
            trailer.Append(filler1);




            Hashtable htblTrailer = new Hashtable();
            htblTrailer.Add(CoreConstants.KEY_TRAILER_ROW, trailer.ToString());
            return htblTrailer;

        }


        protected override DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        {
            if (lastUpdatedDate == null)
            {
                throw new ApplicationException(TSP_Constants.MSG_LAST_UPDATED_DATE_NOT_SET);
            }
            else
            {
                DateTime crossoverDate = lastUpdatedDate.Value;
                DataTable dtElig = Helper.ConvertClaimToDataTable(outputFileNameWithPath, layoutFileNameWithPath);
                string outputFileName = System.IO.Path.GetFileName(outputFileNameWithPath);

                DataTable dtCheckSum = DataModelHandler.MakeCheckSumTable();
                TSP_Helper.PopulateCheckSumData(tpaId, outputFileName, dtElig, crossoverDate, processedDate, dtCheckSum);

                return dtCheckSum;
            }
        }


        private void ReadFromConfig()
        {
            string targetInfoNodePath = Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO);

            #region read TARGET_INFO params

            customerId = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_CUSTOMER_ID, false);
            customerName = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_CUSTOMER_NAME, false);
            jobName = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_JOB_NAME, false);


            recordLength = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_RECORD_LENGTH, false);
            blockSize = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_BLOCK_SIZE, false);
            contactPerson = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_CONTACT_PERSON, false);
            phoneNumber = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_PHONE_NUMBER, false);
            processMode = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_PROCESS_MODE, false);
            versionNumber = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_VERSION_NUMBER, false);
            releaseNumber = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_RELEASE_NUMBER, false);
            updateType = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_UPDATE_TYPE, false);
            transmissionNumber = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(targetInfoNodePath, TSP_Constants.CONFIG_GROUP_HEADER_TRAILER_DEFAULTS), TSP_Constants.CONFIG_PARAM_TRANSMISSION_NUMBER, false);

            #endregion read TARGET_INFO params

        }
    }
}
