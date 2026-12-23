
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml;
using log4net;

namespace CXCFileWriter
{
    public static class LH1Writer
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(LH1Writer));

        private const string NAMESPACE_DEFAULT = "http://www.lighthouse1.com/LH1OnDemand/ClaimsExchange/2008/10/01/";
        private const string NAMESPACE_XSI= "http://www.w3.org/2001/XMLSchema-instance";
        private const string NAMESPACE_XSD = "http://www.w3.org/2001/XMLSchema";
        

        private const string NODE_ROOT="LH1StandardClaimsExchange";
        private const string NODE_CLAIM="Claim";
        private const string NODE_PARTICIPANT="Participant";
        private const string NODE_PROVIDER="Provider";
        private const string NODE_MAILING_ADDRESS="MailingAddress";
        private const string NODE_CLAIM_DETAIL="ClaimDetail";
        private const string NODE_CUSTOM_PROPERTIES = "CustomProperties";

        private const string ATTR_ADMIN_ALIAS="AdminAlias";
        private const string ATTR_ORIGNATOR_NAME="OriginatorName";

        public const string ATTR_TOTAL_PAYMENT_AMOUNT="TotalPaymentAmount";
        public const string ATTR_TOTAL_CLAIMS_COUNT = "TotalClaimsCount";
        public const string ATTR_CREATED_DATE_TIME = "CreatedDateTime";
        public const string ATTR_FILE_DATE_TIME = "FileDateTime";



        private const string ATTR_ACTION_CODE="ActionCode";
        private const string ATTR_STATUS="Status";
        private const string ATTR_RECIPIENT_ID = "RecipientId";
        private const string ATTR_RECIPIENT_NAME="RecipientName";
        private const string ATTR_FIRST_NAME="FirstName";
        private const string ATTR_MIDDLE_NAME="MiddleName";
        private const string ATTR_LAST_NAME="LastName";
        private const string ATTR_SSN="SSN";
        private const string ATTR_PROVIDER_NAME="ProviderName";
        private const string ATTR_EXTERNAL_CLAIM_NUMBER="ExternalClaimNumber";
        private const string ATTR_CLAIM_AMOUNT="ClaimAmount";
        private const string ATTR_PAID_DATE="PaidDate";
        private const string ATTR_SERVICE_START_DATE="ServiceStartDate";
        private const string ATTR_SERVICE_END_DATE="ServiceEndDate";
        private const string ATTR_EXPENSE_CATEGORY="ExpenseCategory";
        private const string ATTR_EXPENSE_TYPE="ExpenseType";


        private const string ATTR_PAYEE_TYPE = "ClaimPayeeType";
        private const string ATTR_PROVIDER_ADDRESS1="AddressLine1";
        private const string ATTR_PROVIDER_ADDRESS2="AddressLine2";
        private const string ATTR_PROVIDER_CITY="City";
        private const string ATTR_PROVIDER_STATE="StateCode";
        private const string ATTR_PROVIDER_ZIP="ZipCode";
        private const string ATTR_PROVIDER_COUNTRY="CountryCode";




        private const string ATTR_KEY_NAME = "KeyName";
        private const string ATTR_KEY_VALUE = "KeyValue";


        private const string COLUMN_PATIENT_SSN = "PatientSSN";
        private const string COLUMN_PATIENT_FIRST_NAME = "PatientFirstName";
        private const string COLUMN_PATIENT_LAST_NAME = "PatientLastName";
        private const string COLUMN_EMPLOYEE_FIRST_NAME = "EmployeeFirstName";
        private const string COLUMN_EMPLOYEE_LAST_NAME = "EmployeeLastName";
        private const string COLUMN_PAYOR_ID = "PayorId";
        private const string COLUMN_PROVIDER_FIRST_NAME = "ProviderFirstName";
        private const string COLUMN_PROVIDER_LAST_NAME = "ProviderLastName";
        private const string COLUMN_PROVIDER_NAME = "ProviderName";
        private const string COLUMN_COPAY = "CoPay";
        private const string COLUMN_DEDUCTIBLE = "Deductible";
        private const string COLUMN_COINS = "CoIns";
        private const string COLUMN_TOTAL_PATIENT_LIABILITY = "TotalPatientLiability";
        private const string COLUMN_SERVICE_TYPE = "ServiceType";
        private const string COLUMN_CLAIM_NUMBER = "ClaimNumber";
        private const string COLUMN_REIMBURSEMENT_DATE = "ReimbursementDate";
        private const string COLUMN_SERVICE_FROM = "ServiceFrom";
        private const string COLUMN_SERVICE_TO = "ServiceTo";
        private const string COLUMN_EXPENSE_TYPE = "ExpenseType";


        private const string COLUMN_PAY_THE_PROVIDER = "PayTheProvider";
        private const string COLUMN_PROVIDER_ADDRESS_1 = "ProviderAddress1";
        private const string COLUMN_PROVIDER_ADDRESS_2 = "ProviderAddress2";
        private const string COLUMN_PROVIDER_CITY = "ProviderCity";
        private const string COLUMN_PROVIDER_STATE = "ProviderState";
        private const string COLUMN_PROVIDER_ZIP = "ProviderZip";
        private const string COLUMN_PROVIDER_COUNTRY = "ProviderCountry";

        public const string CLAIM_SERVICE_TYPE_PHARMA = "P";
        public const string CLAIM_SERVICE_TYPE_HEALTH = "H";
        public const string CLAIM_SERVICE_TYPE_OTHER_HEALTH = "OH";
        public const string CLAIM_SERVICE_TYPE_DENTAL = "D";
        public const string CLAIM_SERVICE_TYPE_VISION = "V";
        public const string CLAIM_SERVICE_TYPE_MEDICARE = "MC";

        public const string PAY_THE_PROVIDER_YES = "1";
        public const string PROVIDER_COUNTRY_CODE_US = "US";
        public const string PAYEE_TYPE_PTP = "PTP";
        public const int MAX_ALLOWED_CUSTOM_PROPERTY_ELEMENT = 11;


        public static void Write(string outputFileNameWithPath, DataTable dtPayload, IDictionary<string, string> options)
        {
            XmlDocument targetDoc = new XmlDocument();
            XmlDeclaration targetDocDeclaration = targetDoc.CreateXmlDeclaration("1.0", "utf-8", string.Empty);
         
            XmlElement rootElement = GetRootElement(options, targetDoc);
            targetDoc.AppendChild(rootElement);
            targetDoc.InsertBefore(targetDocDeclaration, rootElement);
            
            string actionCode = options[Constants.LH1_PARAM_ACTION_CODE];
            string status = options[Constants.LH1_PARAM_STATUS];

            int claimCount = 0;
            double totalAmount = 0;
            bool payloadHasPayTheProviderField=dtPayload.Columns.Contains(COLUMN_PAY_THE_PROVIDER);
         
            foreach (DataRow drClaim in dtPayload.Rows)
            {
                XmlElement claimElement = targetDoc.CreateElement(NODE_CLAIM);
           
                claimElement.SetAttribute(ATTR_ACTION_CODE, actionCode);
                claimElement.SetAttribute(ATTR_STATUS, status);
                claimElement.SetAttribute(ATTR_RECIPIENT_ID, Helper.GetStringValue(drClaim, COLUMN_PATIENT_SSN));
                claimElement.SetAttribute(ATTR_RECIPIENT_NAME, GetPatientName(drClaim));
            
                XmlElement participantElement = GetParticipantElement(drClaim, options, targetDoc);
                claimElement.AppendChild(participantElement);
                
                XmlElement providerElement = GetProviderElement(drClaim, options, targetDoc);
                claimElement.AppendChild(providerElement);
                string providerName = providerElement.GetAttribute(ATTR_PROVIDER_NAME);
                
                if (payloadHasPayTheProviderField && !String.IsNullOrEmpty(providerName))
                {
                    string payTheProvider = Helper.GetStringValue(drClaim, COLUMN_PAY_THE_PROVIDER);
                    if (!String.IsNullOrEmpty(payTheProvider) && payTheProvider.Trim().Equals(PAY_THE_PROVIDER_YES))
                    {
                        claimElement.SetAttribute(ATTR_PAYEE_TYPE, PAYEE_TYPE_PTP);
                        
                        XmlNode providerNodeForMailingAddress = GetMailingAddressNode(drClaim, options, targetDoc, providerElement);
                        if (providerNodeForMailingAddress != null)
                        {
                            providerElement.AppendChild(providerNodeForMailingAddress);
                        }
                    }
                }
                
                claimElement.SetAttribute("xmlns", "");
                
                XmlNode claimNodeForCopay = GetAmountSpecificClaimNode(drClaim, COLUMN_COPAY, options, targetDoc, claimElement, ref claimCount, ref  totalAmount);
                if (claimNodeForCopay != null)
                {
                    rootElement.AppendChild(claimNodeForCopay);
                }

                XmlNode claimNodeForDeductible = GetAmountSpecificClaimNode(drClaim, COLUMN_DEDUCTIBLE, options, targetDoc, claimElement, ref claimCount, ref  totalAmount);
                if (claimNodeForDeductible != null)
                {
                    rootElement.AppendChild(claimNodeForDeductible);
                }
                
                XmlNode claimNodeForCoins = GetAmountSpecificClaimNode(drClaim, COLUMN_COINS, options, targetDoc, claimElement, ref claimCount, ref  totalAmount);
                if (claimNodeForCoins != null)
                {
                    rootElement.AppendChild(claimNodeForCoins);
                }
                
                XmlNode claimNodeForTotalPatientLiability = GetAmountSpecificClaimNode(drClaim, COLUMN_TOTAL_PATIENT_LIABILITY, options, targetDoc, claimElement, ref claimCount, ref  totalAmount);
                if (claimNodeForTotalPatientLiability != null)
                {
                    rootElement.AppendChild(claimNodeForTotalPatientLiability);
                }

            }

            rootElement.SetAttribute(ATTR_TOTAL_CLAIMS_COUNT, claimCount.ToString());
            rootElement.SetAttribute(ATTR_TOTAL_PAYMENT_AMOUNT, totalAmount.ToString());
            rootElement.SetAttribute(ATTR_CREATED_DATE_TIME, GetDateStringInLH1Format(DateTime.Now));

            StringBuilder msg = new StringBuilder("No of Claims in the generated xml: ").Append(claimCount);
            Console.WriteLine(msg.ToString());
            log.Info(msg.ToString());
            
            targetDoc.Save(outputFileNameWithPath);
        }


        private static void AddCustomPropertyElements(DataRow drClaim, IDictionary<string, string> options, XmlDocument targetDoc, XmlNode claimNode)
        {
            for (int i=1; i<=MAX_ALLOWED_CUSTOM_PROPERTY_ELEMENT; i++)
            {
                string optionParamName = Constants.LH1_PARAM_CUSTOM_PROPERTY + "_" + i;
                if (options.ContainsKey(optionParamName))
                {
                    string keyName = options[optionParamName];
                    string keyValue = Helper.GetStringValue(drClaim,keyName);

                    if ( !String.IsNullOrEmpty(keyValue))
                    {
                        XmlElement customPropertiesElement = GetCustomPropertiesElement(keyName, keyValue, targetDoc);
                        claimNode.AppendChild(customPropertiesElement);
                    }
                }
            }
        }
        

        private static XmlElement GetRootElement(IDictionary<string, string> options, XmlDocument targetDoc)
        {

            XmlElement rootElement= targetDoc.CreateElement(NODE_ROOT);
       
            string adminAlias = options[Constants.LH1_PARAM_ADMIN_ALIAS];
            string originatorName = options[Constants.LH1_PARAM_ORIGINATOR_NAME];

            string fileDate = GetDateStringInLH1Format(options[Constants.LH1_PARAM_FILE_DATE_TIME]);

            rootElement.SetAttribute(ATTR_ADMIN_ALIAS, adminAlias);
            rootElement.SetAttribute(ATTR_ORIGNATOR_NAME, originatorName);

            rootElement.SetAttribute(ATTR_FILE_DATE_TIME, fileDate);

            rootElement.SetAttribute("xmlns:xsi", NAMESPACE_XSI);
            rootElement.SetAttribute("xmlns:xsd", NAMESPACE_XSD);
            rootElement.SetAttribute("xmlns", NAMESPACE_DEFAULT);

            return rootElement;
        }


        private static XmlElement GetParticipantElement(DataRow drClaim, IDictionary<string, string> options, XmlDocument targetDoc)
        {

            XmlElement participantElement = targetDoc.CreateElement(NODE_PARTICIPANT);
           
            string employeeFirstName = Helper.GetStringValue(drClaim, COLUMN_EMPLOYEE_FIRST_NAME);
            string employeeLastName = Helper.GetStringValue(drClaim, COLUMN_EMPLOYEE_LAST_NAME);
            string payorId = Helper.GetStringValue(drClaim, COLUMN_PAYOR_ID);


            string[] employeeFirstNameParts = employeeFirstName.Split(' ');
            string employeeMiddleName = null;
            if (employeeFirstNameParts.Length > 1)
            {
                employeeMiddleName = employeeFirstNameParts[employeeFirstNameParts.Length - 1];

                StringBuilder employeeFirstNameNew = new StringBuilder();
                for (int i = 0; i < employeeFirstNameParts.Length - 1; i++)
                {
                    employeeFirstNameNew.Append(employeeFirstNameParts[i]).Append(" ");
                }
                employeeFirstName = employeeFirstNameNew.ToString().Trim();
            }
            participantElement.SetAttribute(ATTR_FIRST_NAME, employeeFirstName);
            participantElement.SetAttribute(ATTR_MIDDLE_NAME, employeeMiddleName);
            participantElement.SetAttribute(ATTR_LAST_NAME, employeeLastName);
            participantElement.SetAttribute(ATTR_SSN, payorId);


            return participantElement;

        }


        private static XmlElement GetProviderElement(DataRow drClaim, IDictionary<string, string> options, XmlDocument targetDoc)
        {

            string providerFirstName = Helper.GetStringValue(drClaim, COLUMN_PROVIDER_FIRST_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, COLUMN_PROVIDER_LAST_NAME);
            string providerName = Helper.GetStringValue(drClaim, COLUMN_PROVIDER_NAME);

            if (String.IsNullOrEmpty(providerName))
            {
                if (String.IsNullOrEmpty(providerFirstName))
                {
                    providerName = new StringBuilder(providerLastName).ToString();
                }
                else
                {
                    providerName = new StringBuilder(providerFirstName).Append(" ").Append(providerLastName).ToString();
                }
            }

            if (!String.IsNullOrEmpty(providerName))
            {
                providerName=providerName.Trim();
            }

            XmlElement providerElement = targetDoc.CreateElement(NODE_PROVIDER);
           
            providerElement.SetAttribute(ATTR_PROVIDER_NAME, providerName);
            return providerElement;
        }


        private static XmlNode GetAmountSpecificClaimNode(DataRow drClaim, string amountColumnName, IDictionary<string, string> options, XmlDocument targetDoc, XmlElement claimElement, ref int claimCount, ref double totalAmount)
        {
            XmlNode amountSpecificClaimNode = null; 
            XmlNode claimDetailNode = GetClaimDetailNode(targetDoc, drClaim, amountColumnName, options);
            if (claimDetailNode != null)
            {
                amountSpecificClaimNode = targetDoc.ImportNode(claimElement, true);

                amountSpecificClaimNode.AppendChild(claimDetailNode);
                
                claimCount++;

                double claimAmount = Helper.GetDoubleValue(drClaim, amountColumnName);
                totalAmount = totalAmount + claimAmount;

                AddCustomPropertyElements(drClaim, options, targetDoc, amountSpecificClaimNode);
            }
            return amountSpecificClaimNode;
        }
        

        private static XmlNode GetMailingAddressNode(DataRow drClaim, IDictionary<string, string> options, XmlDocument targetDoc, XmlElement providerElement)
        {
            XmlElement mailingAddressElement =null;

            string payTheProvider = Helper.GetStringValue(drClaim, COLUMN_PAY_THE_PROVIDER);
            if (!String.IsNullOrEmpty(payTheProvider) && payTheProvider.Trim().Equals(PAY_THE_PROVIDER_YES))
            {
                string providerAddress1 = Helper.GetStringValue(drClaim, COLUMN_PROVIDER_ADDRESS_1);
                string providerAddress2 = Helper.GetStringValue(drClaim, COLUMN_PROVIDER_ADDRESS_2);
                string providerCity = Helper.GetStringValue(drClaim, COLUMN_PROVIDER_CITY);
                string providerState = Helper.GetStringValue(drClaim, COLUMN_PROVIDER_STATE);
                string providerZip = Helper.GetStringValue(drClaim, COLUMN_PROVIDER_ZIP);

                string providerCountry = null;
                bool payloadHasProviderCountryrField = drClaim.Table.Columns.Contains(COLUMN_PROVIDER_COUNTRY);
                if (payloadHasProviderCountryrField)
                {
                    providerCountry = Helper.GetStringValue(drClaim, COLUMN_PROVIDER_COUNTRY);
                }


                if (String.IsNullOrEmpty(providerCountry))
                {
                    providerCountry = PROVIDER_COUNTRY_CODE_US;
                }

         
                mailingAddressElement = targetDoc.CreateElement(NODE_MAILING_ADDRESS);
                mailingAddressElement.SetAttribute(ATTR_PROVIDER_ADDRESS1, providerAddress1);

                if (!String.IsNullOrEmpty(providerAddress2))
                {
                    mailingAddressElement.SetAttribute(ATTR_PROVIDER_ADDRESS2, providerAddress2);
                }
                mailingAddressElement.SetAttribute(ATTR_PROVIDER_CITY, providerCity);
                mailingAddressElement.SetAttribute(ATTR_PROVIDER_STATE, providerState);
                mailingAddressElement.SetAttribute(ATTR_PROVIDER_ZIP, providerZip);
                mailingAddressElement.SetAttribute(ATTR_PROVIDER_COUNTRY, providerCountry);
            }
            return mailingAddressElement;
        }


        private static XmlElement GetCustomPropertiesElement(string keyName, string keyValue, XmlDocument targetDoc)
        {
            XmlElement customPropertiesElement = targetDoc.CreateElement(NODE_CUSTOM_PROPERTIES);

            customPropertiesElement.SetAttribute(ATTR_KEY_NAME, keyName);
            customPropertiesElement.SetAttribute(ATTR_KEY_VALUE, keyValue);

            return customPropertiesElement;
        }


        private static string GetExpenseType(DataRow drClaim, string amountType, IDictionary<string, string> options)
        {
            string expenseType = null;

            string serviceType = Helper.GetStringValue(drClaim, COLUMN_SERVICE_TYPE);

            if (serviceType.Equals(CLAIM_SERVICE_TYPE_HEALTH))
            {
                if (amountType.Equals(COLUMN_COPAY))
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_COPAY];
                }
                else if (amountType.Equals(COLUMN_DEDUCTIBLE))
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_DEDUCTIBLE];
                }
                else if (amountType.Equals(COLUMN_COINS))
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_COINS];
                }
                else
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_TPL];
                }
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_OTHER_HEALTH))
            {
                if (amountType.Equals(COLUMN_COPAY))
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_OTHER_MEDICAL_COPAY];
                }
                else if (amountType.Equals(COLUMN_DEDUCTIBLE))
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_OTHER_MEDICAL_DEDUCTIBLE];
                }
                else if (amountType.Equals(COLUMN_COINS))
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_OTHER_MEDICAL_COINS];
                }
                //Note: if requiired in future, we will add code to TPL
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_PHARMA))
            {
                if (amountType.Equals(COLUMN_COPAY))
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_COPAY];
                }
                else if (amountType.Equals(COLUMN_DEDUCTIBLE))
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_DEDUCTIBLE];
                }
                else if (amountType.Equals(COLUMN_COINS))
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_COINS];
                }
                else
                {
                    expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_TPL];
                }
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_DENTAL))
            {
                expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_DENTAL_TPL];
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_VISION))
            {
                expenseType = options[Constants.LH1_PARAM_EXPENSE_TYPE_VISION_TPL];
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_MEDICARE))
            {
                expenseType = Helper.GetStringValue(drClaim, COLUMN_EXPENSE_TYPE);

            }

            return expenseType;
        }


        private static string GetExpenseCategory(DataRow drClaim, IDictionary<string, string> options)
        {
            string expenseCategory = null;

            string serviceType = Helper.GetStringValue(drClaim, COLUMN_SERVICE_TYPE);
            if (serviceType.Equals(CLAIM_SERVICE_TYPE_HEALTH))
            {
                expenseCategory = options[Constants.LH1_PARAM_EXPENSE_CATEGORY_MEDICAL];
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_OTHER_HEALTH))
            {
                expenseCategory = options[Constants.LH1_PARAM_EXPENSE_CATEGORY_OTHER_MEDICAL];
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_PHARMA))
            {
                expenseCategory = options[Constants.LH1_PARAM_EXPENSE_CATEGORY_PHARMA];
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_DENTAL))
            {
                expenseCategory = options[Constants.LH1_PARAM_EXPENSE_CATEGORY_DENTAL];
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_VISION))
            {
                expenseCategory = options[Constants.LH1_PARAM_EXPENSE_CATEGORY_VISION];
            }
            else if (serviceType.Equals(CLAIM_SERVICE_TYPE_MEDICARE))
            {
                expenseCategory = options[Constants.LH1_PARAM_EXPENSE_CATEGORY_MEDICARE];
            }
            return expenseCategory;
        }


        private static XmlNode GetClaimDetailNode(XmlDocument targetDoc, DataRow drClaim, string amountType, IDictionary<string, string> options )
        {
            XmlElement claimDetailElement=null;
            if (drClaim.Table.Columns.Contains(amountType))
            {
                double claimAmount = Helper.GetDoubleValue(drClaim, amountType);
                if (claimAmount > 0)
                {
                    claimDetailElement = targetDoc.CreateElement(NODE_CLAIM_DETAIL);

                    string claimNumber = Helper.GetStringValue(drClaim, COLUMN_CLAIM_NUMBER);

                    bool setPaidDateFlag = true;
                    string setPaidDateStr = options[CXCFileWriter.Constants.LH1_PARAM_SET_PAID_DATE];
                    if (!String.IsNullOrEmpty(setPaidDateStr))
                    {
                        setPaidDateFlag = Convert.ToBoolean(setPaidDateStr);
                    }


                    string paidDate = Helper.GetStringValue(drClaim, COLUMN_REIMBURSEMENT_DATE);
                    string serviceFromDateStr = Helper.GetStringValue(drClaim, COLUMN_SERVICE_FROM);
                    serviceFromDateStr = Helper.FormatIfDateOrTime(Constants.DATA_TYPE_DATE, serviceFromDateStr, Constants.WEX_HEALTH_FORMAT_FOR_DATE, null);
                    string serviceToDateStr = Helper.GetStringValue(drClaim, COLUMN_SERVICE_TO);
                    serviceToDateStr = Helper.FormatIfDateOrTime(Constants.DATA_TYPE_DATE, serviceToDateStr, Constants.WEX_HEALTH_FORMAT_FOR_DATE, null);
                    string expenseCategory = GetExpenseCategory(drClaim, options);


                    string expenseType = GetExpenseType(drClaim, amountType, options);

                    if (!String.IsNullOrEmpty(claimNumber))
                    {
                        claimDetailElement.SetAttribute(ATTR_EXTERNAL_CLAIM_NUMBER, claimNumber);
                    }
                    claimDetailElement.SetAttribute(ATTR_CLAIM_AMOUNT, claimAmount.ToString());

                    if (setPaidDateFlag && !String.IsNullOrEmpty(paidDate))
                    {
                        claimDetailElement.SetAttribute(ATTR_PAID_DATE, paidDate);
                    }
                    claimDetailElement.SetAttribute(ATTR_SERVICE_START_DATE, serviceFromDateStr);
                    claimDetailElement.SetAttribute(ATTR_SERVICE_END_DATE, serviceToDateStr);
                    claimDetailElement.SetAttribute(ATTR_EXPENSE_CATEGORY, expenseCategory);
                    claimDetailElement.SetAttribute(ATTR_EXPENSE_TYPE, expenseType);



                }
            }
            return claimDetailElement;
        }


        private static string GetDateStringInLH1Format(DateTime dateTime)
        {
           
            string dateStr = String.Format(String.Format("{0:yyyy-MM-ddTHH:mm:ss}", dateTime));

            return dateStr;
        }

        
        private static string GetDateStringInLH1Format(string dateTimeStr)
        {
            DateTime dateTime = DateTime.Parse(dateTimeStr);
            return GetDateStringInLH1Format(dateTime);
        }

    

        private static string GetPatientName(DataRow drClaim)
        {
            string patientFirstName = Helper.GetStringValue(drClaim, COLUMN_PATIENT_FIRST_NAME);
            string patientLastName = Helper.GetStringValue(drClaim, COLUMN_PATIENT_LAST_NAME);
            string patientName = new StringBuilder(patientFirstName).Append(" ").Append(patientLastName).ToString();

            return patientName.ToString();
        }


    }
}