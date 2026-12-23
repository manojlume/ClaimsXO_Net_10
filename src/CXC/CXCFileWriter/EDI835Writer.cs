using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using log4net;


namespace CXCFileWriter
{
    public static class EDI835Writer
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(EDI835Writer));

         
        public static void Write(string outputFileNameWithPath, PaymentAdvice paymentAdvice)
        {
            
            InterchangeControlHeaderSegment interchangeControlHeaderSegment = GetInterchangeControlHeader(paymentAdvice);
            ValidationResult vResult = interchangeControlHeaderSegment.Validate();
            if (vResult.IsValid)
            {
                string edi835Str = interchangeControlHeaderSegment.GetSegmentString();
                File.WriteAllText(outputFileNameWithPath, edi835Str);

                StringBuilder msg = new StringBuilder("Generated File: ").Append(outputFileNameWithPath);
                Console.WriteLine(msg.ToString());
                log.Info(msg.ToString());
            }
            else
            {
                StringBuilder errorMessage= new StringBuilder("Invalid entry - ").Append(vResult.InvalidElements.First().ToString());
                throw new ApplicationException(errorMessage.ToString());
            }
         }
       

        private static InterchangeControlHeaderSegment GetInterchangeControlHeader(PaymentAdvice paymentAdvice)
        {
            InterchangeControlHeaderSegment interchangeControlHeader = new InterchangeControlHeaderSegment();

            interchangeControlHeader.SenderId = paymentAdvice.TPAInfo.TPACode;
            interchangeControlHeader.ReceiverId = paymentAdvice.ProviderInfo.ProviderCode;

            FunctionalGroupHeaderSegment functionalGroupHeaderSegment = interchangeControlHeader.FunctionalGroupHeaderSegment;
            functionalGroupHeaderSegment.ApplicationSenderCode = paymentAdvice.TPAInfo.TPACode;
            functionalGroupHeaderSegment.ApplicationReceiverCode = paymentAdvice.ProviderInfo.ProviderCode;

            TransactionSetHeaderSegment transactionSetHeaderSegment = functionalGroupHeaderSegment.TransactionSetHeaderSegment;
            transactionSetHeaderSegment.TransactionSetControlNumber = paymentAdvice.PaymentInfo.PaymentId.ToString();

            FinancialInformationSegment financialInformationSegment = functionalGroupHeaderSegment.FinancialInformationSegment;
            financialInformationSegment.PaymentAmount = paymentAdvice.ClaimsInfo.Sum(c => c.AmountInfo.PaidAmount);
            financialInformationSegment.AccountNumberIdentifier = paymentAdvice.PaymentInfo.AccountType;
            financialInformationSegment.AccountNumber = paymentAdvice.PaymentInfo.VirtualCardNumber;


            ReceiverIdentificationSegment receiverIdentificationSegment = functionalGroupHeaderSegment.ReceiverIdentificationSegment;
            receiverIdentificationSegment.ReferenceIdentification = paymentAdvice.ProviderInfo.ProviderCode;

            PayerInformationSegment payerSegment = functionalGroupHeaderSegment.PayerInformationSegment;
            payerSegment.Name = paymentAdvice.TPAInfo.Name;

            PayerStreetAddressSegment payerStreetAddressSegment = payerSegment.PayerStreetAddressSegment;
            payerStreetAddressSegment.AddressInformation1 = paymentAdvice.TPAInfo.Address1;

            PayerCityStateAddressSegment payerCityStateAddressSegment = payerSegment.PayerCityStateAddressSegment;
            payerCityStateAddressSegment.CityName = paymentAdvice.TPAInfo.CityName;
            payerCityStateAddressSegment.StateCode = paymentAdvice.TPAInfo.StateCode;
            payerCityStateAddressSegment.PostalCode = paymentAdvice.TPAInfo.PostalCode;


            PayeeInformationSegment payeeSegment = functionalGroupHeaderSegment.PayeeInformationSegment;
            payeeSegment.Name = paymentAdvice.ProviderInfo.Name;
            payeeSegment.IdentificationCode = paymentAdvice.ProviderInfo.TaxId;

            PayeeStreetAddressSegment payeeStreetAddressSegment = payeeSegment.PayeeStreetAddressSegment;
            payeeStreetAddressSegment.AddressInformation1 = paymentAdvice.ProviderInfo.Address1;

            PayeeCityStateAddressSegment payeeCityStateAddressSegment = payeeSegment.PayeeCityStateAddressSegment;
            payeeCityStateAddressSegment.CityName = paymentAdvice.ProviderInfo.CityName;
            payeeCityStateAddressSegment.StateCode = paymentAdvice.ProviderInfo.StateCode;
            payeeCityStateAddressSegment.PostalCode = paymentAdvice.ProviderInfo.PostalCode;


            TransactionSetLineNumberSegment transactionSetLineNumberSegment = functionalGroupHeaderSegment.TransactionSetLineNumberSegment;


            foreach (ClaimInfo claimInfo in paymentAdvice.ClaimsInfo)
            {
                ClaimLevelDataSegment claimLevelDataSegment = transactionSetLineNumberSegment.AddNewClaimLevelDataSegment();
                claimLevelDataSegment.SubmiterIdentifier = claimInfo.SubmitterId;

                claimLevelDataSegment.ChargedAmount = claimInfo.AmountInfo.ChargedAmount;
                claimLevelDataSegment.PaidAmount = claimInfo.AmountInfo.PaidAmount;
                claimLevelDataSegment.PatientResponsibilityAmount = claimInfo.AmountInfo.PatientResponsibilityAmount;
                claimLevelDataSegment.FilingIndicatorCode = claimInfo.FilingIndicatorCode;
                claimLevelDataSegment.ReferenceIdentification = claimInfo.ClaimNumber;

                PatientInformationSegment patientInformationSegment = claimLevelDataSegment.PatientInformationSegment;
                patientInformationSegment.LastName = claimInfo.PatientInfo.LastName;
                patientInformationSegment.FirstName = claimInfo.PatientInfo.FirstName;
                patientInformationSegment.IdentificationCode = claimInfo.PatientInfo.Id;

                ReceivedDateSegment receivedDateSegment = claimLevelDataSegment.ReceivedDateSegment;
                receivedDateSegment.Date = claimInfo.ClaimReceivedDate;

                //CoverageAmountSegment coverageAmountSegment = claimLevelDataSegment.CoverageAmountSegment;
                //coverageAmountSegment.MonetaryAmount = claimInfo.AmountInfo.CoveredAmount;

                ServiceInformationSegment serviceInformationSegment = claimLevelDataSegment.ServiceInformationSegment;
                serviceInformationSegment.ChargedAmount = claimInfo.AmountInfo.ChargedAmount;
                serviceInformationSegment.PaidAmount = claimInfo.AmountInfo.PaidAmount;

                ServiceDateSegment serviceDateSegment = serviceInformationSegment.ServiceDateSegment;
                serviceDateSegment.Date = claimInfo.ServiceDate;

                if (claimInfo.AmountInfo.PromptPayDiscountAmount > 0)
                {
                    ClaimsAdjustmentOtherSegment claimsAdjustmentOtherSegment = serviceInformationSegment.ClaimsAdjustmentOtherSegment;
                    claimsAdjustmentOtherSegment.ClaimAdjustmentReasonCode = "44";//TODO
                    claimsAdjustmentOtherSegment.AdjustmentAmount = claimInfo.AmountInfo.PromptPayDiscountAmount;
                }

                if (claimInfo.AmountInfo.PatientResponsibilityAmount > 0)
                {

                    ClaimsAdjustmentPatientResponsibilitySegment claimsAdjustmentPatientResponsibilitySegment = serviceInformationSegment.ClaimsAdjustmentPatientResponsibilitySegment;
                    claimsAdjustmentPatientResponsibilitySegment.ClaimAdjustmentReasonCode = "2"; //TODO
                    claimsAdjustmentPatientResponsibilitySegment.AdjustmentAmount = claimInfo.AmountInfo.PatientResponsibilityAmount;
                }


                //AllowedAmountSegment allowedAmountSegment = serviceInformationSegment.AllowedAmountSegment;
                //allowedAmountSegment.MonetaryAmount = claimInfo.AmountInfo.AllowedAmount;

            }

            TransactionSetTrailerSegment transactionSetTrailerSegment = functionalGroupHeaderSegment.TransactionSetTrailerSegment;
            transactionSetTrailerSegment.TransactionSetControlNumber = paymentAdvice.PaymentInfo.PaymentId.ToString();


            return interchangeControlHeader;
        }
              
    }
    



    public class InterchangeControlHeaderSegment
    {
        private string segmentName =  Constants.EDI_SEGMENT_INTERCHANGE_CONTROL_HEADER;

        private string infoQualifier = "00";
        private string authorizationInformation = "";
        private string securityInfoQualifier = "00";
        private string securityInformation = "";
        private string senderIdQualifier = "ZZ";
        private string senderId = "";
        private string receiverIdQualifier = "ZZ";
        private string receiverId = "";
        private string date = String.Format(String.Format("{0:yyMMdd}", DateTime.Today));
        private string time = String.Format(String.Format("{0:hhmm}", DateTime.Now));
        private string standardsIdentifier = "U";
        private string versionNumber = "00501";
        private string controlNumber = "006000600";
        private string acknowledgementRequested = "0";
        private string usageIndicator = "T";
        private string componentElementSeparator = ":~";
        private FunctionalGroupHeaderSegment functionalGroupHeaderSegment = new FunctionalGroupHeaderSegment();
        private InterchangeControlTrailerSegment interchangeControlTrailerSegment = new InterchangeControlTrailerSegment();


        private string segmentSeparator = "~";
        private string elementSeparator = "*";
        private string elementValuesSeparator = ":";

        public string SenderId { set { senderId = value; } }
        public string ReceiverId { set { receiverId = value; } }
        public string UsageIndicator { set { usageIndicator = value; } }
        public string ComponentElementSeparator
        {
            set
            {
                componentElementSeparator = value;
                if (!String.IsNullOrEmpty(componentElementSeparator))
                {
                    elementValuesSeparator = componentElementSeparator.Substring(0, 1);
                    if (componentElementSeparator.Length > 1)
                    {
                        segmentSeparator = componentElementSeparator.Substring(1, 1);
                    }
                }
            }
        }
        public FunctionalGroupHeaderSegment FunctionalGroupHeaderSegment { get { return functionalGroupHeaderSegment; } }
        public InterchangeControlTrailerSegment InterchangeControlTrailerSegment { get { return interchangeControlTrailerSegment; } }


        internal InterchangeControlHeaderSegment()
        {
        }

        public void Reset()
        {
            senderId = "";
            receiverId = "";
            usageIndicator = "T";
            componentElementSeparator = ":~";
            elementValuesSeparator = componentElementSeparator.Substring(0, 1);
            segmentSeparator = componentElementSeparator.Substring(1, 1);

            functionalGroupHeaderSegment.Reset();
            interchangeControlTrailerSegment.Reset();
        }

        public string GetSegmentString()
        {

            StringBuilder elementStr = new StringBuilder(segmentName).Append(elementSeparator);

            elementStr.Append(infoQualifier).Append(elementSeparator);
            elementStr.Append(authorizationInformation.PadRight(10)).Append(elementSeparator);
            elementStr.Append(securityInfoQualifier).Append(elementSeparator);
            elementStr.Append(securityInformation.PadRight(10)).Append(elementSeparator);
            elementStr.Append(senderIdQualifier).Append(elementSeparator);
            elementStr.Append(senderId.PadRight(15)).Append(elementSeparator);
            elementStr.Append(receiverIdQualifier).Append(elementSeparator);
            elementStr.Append(receiverId.PadRight(15)).Append(elementSeparator);
            elementStr.Append(date).Append(elementSeparator);
            elementStr.Append(time).Append(elementSeparator);
            elementStr.Append(standardsIdentifier).Append(elementSeparator);
            elementStr.Append(versionNumber).Append(elementSeparator);
            elementStr.Append(controlNumber).Append(elementSeparator);
            elementStr.Append(acknowledgementRequested).Append(elementSeparator);
            elementStr.Append(usageIndicator).Append(elementSeparator);
            elementStr.Append(componentElementSeparator);

            elementStr.Append(functionalGroupHeaderSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(interchangeControlTrailerSegment.GetSegmentString(segmentSeparator, elementSeparator));

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();


            if (String.IsNullOrEmpty(senderId))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "SenderId";
                elementInfo.ElementValue = senderId;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            if (String.IsNullOrEmpty(receiverId))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ReceiverId";
                elementInfo.ElementValue = receiverId;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            if (String.IsNullOrEmpty(usageIndicator))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "UsageIndicator";
                elementInfo.ElementValue = usageIndicator;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }
            if (String.IsNullOrEmpty(componentElementSeparator))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ComponentElementSeparator";
                elementInfo.ElementValue = componentElementSeparator;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }
            if (validationResult.IsValid)
            {
                validationResult = functionalGroupHeaderSegment.Validate();
            }
            if (validationResult.IsValid)
            {
                validationResult = interchangeControlTrailerSegment.Validate();
            }

            return validationResult;
        }
    }


    public class FunctionalGroupHeaderSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_FUNCTIONAL_GROUP_HEADER;

        private string functionalIdentifierCode = "HP"; //HP-Claim Payment /Advice
        private string applicationSenderCode = "";
        private string applicationReceiverCode = "";
        private string date = String.Format(String.Format("{0:yyyyMMdd}", DateTime.Today));
        private string time = String.Format(String.Format("{0:hhmm}", DateTime.Now));
        private string groupControlNumber = "6000600";
        private string responsibleAgencyCode = "X";
        private string version = "005010X221A1";
        private TransactionSetHeaderSegment transactionSetHeaderSegment = new TransactionSetHeaderSegment();
        private FinancialInformationSegment financialInformationSegment = new FinancialInformationSegment();
        //private ReassociationTraceNumberSegment reassociationTraceNumberSegment = new ReassociationTraceNumberSegment();
        private ReceiverIdentificationSegment receiverIdentificationSegment = new ReceiverIdentificationSegment();
        private ProductionDateSegment productionDateSegment = new ProductionDateSegment();
        private PayerInformationSegment payerInformationSegment = new PayerInformationSegment();
        private PayeeInformationSegment payeeInformationSegment = new PayeeInformationSegment();
        private TransactionSetLineNumberSegment transactionSetLineNumberSegment = new TransactionSetLineNumberSegment();
        private TransactionSetTrailerSegment transactionSetTrailerSegment = new TransactionSetTrailerSegment();
        private FunctionalGroupTrailerSegment functionalGroupTrailerSegment = new FunctionalGroupTrailerSegment();


        public string ApplicationSenderCode { set { applicationSenderCode = value; } }
        public string ApplicationReceiverCode { set { applicationReceiverCode = value; } }
        public TransactionSetHeaderSegment TransactionSetHeaderSegment { get { return transactionSetHeaderSegment; } }
        public FinancialInformationSegment FinancialInformationSegment { get { return financialInformationSegment; } }
        //public ReassociationTraceNumberSegment ReassociationTraceNumberSegment { get { return reassociationTraceNumberSegment; } }
        public ReceiverIdentificationSegment ReceiverIdentificationSegment { get { return receiverIdentificationSegment; } }
        public PayerInformationSegment PayerInformationSegment { get { return payerInformationSegment; } }
        public PayeeInformationSegment PayeeInformationSegment { get { return payeeInformationSegment; } }
        public TransactionSetLineNumberSegment TransactionSetLineNumberSegment { get { return transactionSetLineNumberSegment; } }
        public TransactionSetTrailerSegment TransactionSetTrailerSegment { get { return transactionSetTrailerSegment; } }
        public FunctionalGroupTrailerSegment FunctionalGroupTrailerSegment { get { return functionalGroupTrailerSegment; } }


        public void Reset()
        {
            applicationSenderCode = "";
            applicationReceiverCode = "";
            transactionSetHeaderSegment.Reset();
            financialInformationSegment.Reset();
            //reassociationTraceNumberSegment.Reset();
            receiverIdentificationSegment.Reset();
            productionDateSegment.Reset();
            payerInformationSegment.Reset();
            payeeInformationSegment.Reset();
            transactionSetLineNumberSegment.Reset();
            transactionSetTrailerSegment.Reset();
            functionalGroupTrailerSegment.Reset();
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {
            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(functionalIdentifierCode).Append(elementSeparator);
            elementStr.Append(applicationSenderCode).Append(elementSeparator);
            elementStr.Append(applicationReceiverCode).Append(elementSeparator);
            elementStr.Append(date).Append(elementSeparator);
            elementStr.Append(time).Append(elementSeparator);
            elementStr.Append(groupControlNumber).Append(elementSeparator);
            elementStr.Append(responsibleAgencyCode).Append(elementSeparator);
            elementStr.Append(version).Append(segmentSeparator);

            elementStr.Append(transactionSetHeaderSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(financialInformationSegment.GetSegmentString(segmentSeparator, elementSeparator));
            //elementStr.Append(reassociationTraceNumberSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(receiverIdentificationSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(productionDateSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(payerInformationSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(payeeInformationSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(transactionSetLineNumberSegment.GetSegmentString(segmentSeparator, elementSeparator));


            int noOfRows = GetNumberOfRowsInTransactionSet(elementStr.ToString());

            elementStr.Append(transactionSetTrailerSegment.GetSegmentString(noOfRows, segmentSeparator, elementSeparator));
            elementStr.Append(functionalGroupTrailerSegment.GetSegmentString(segmentSeparator, elementSeparator));



            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(applicationSenderCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ApplicationSenderCode";
                elementInfo.ElementValue = applicationSenderCode;

                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            if (String.IsNullOrEmpty(applicationReceiverCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ApplicationReceiverCode";
                elementInfo.ElementValue = applicationReceiverCode;

                validationResult.InvalidElements.Add(elementInfo);
                validationResult.IsValid = false;
            }

            if (validationResult.IsValid)
            {
                validationResult = transactionSetHeaderSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = financialInformationSegment.Validate();
            }

            //if (validationResult.IsValid)
            //{
            //    validationResult = reassociationTraceNumberSegment.Validate();
            //}

            if (validationResult.IsValid)
            {
                validationResult = receiverIdentificationSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = productionDateSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = payerInformationSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = payeeInformationSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = transactionSetLineNumberSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = transactionSetTrailerSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = functionalGroupTrailerSegment.Validate();
            }

            return validationResult;
        }


        private int GetNumberOfRowsInTransactionSet(String currentEDIStr)
        {
            int noOfRowsInTransactionSet = 0;
            if (!String.IsNullOrEmpty(currentEDIStr))
            {
                noOfRowsInTransactionSet = currentEDIStr.Split('\r').Length - 1;
            }

            return noOfRowsInTransactionSet;
        }
    }


    public class TransactionSetHeaderSegment
    {
        private string segmentName = Constants.EDI_SEGMENT_TRANSACTION_SET_HEADER;

        private string transactionSetIdentifierCode = "835";
        private string transactionSetControlNumber = "1740";


        public string TransactionSetControlNumber { set { transactionSetControlNumber = value; } }





        public void Reset()
        {
            transactionSetControlNumber = "";

        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {
            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(transactionSetIdentifierCode).Append(elementSeparator);
            elementStr.Append(transactionSetControlNumber).Append(segmentSeparator);



            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;



            return validationResult;
        }

    }


    public class FinancialInformationSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_FINANCIAL_INFORMATION;

        private string transactionHandlingCode = "I"; //I:Remittance Information Only 
        private double paymentAmount = 0;
        private string creditOrDebitFlag = "C";
        private string paymentMethodCode = "CHK";
        private string paymentFormatCode = "";

        private string identifierNumberQualifier = "";
        private string identifierNumber = "";
        private string accountNumberIdentifier = "";
        private string accountNumber = "";

        private string originatingCompanyIdentifier = "";
        private string originatingCompanySupplementalCode = "";
        private string originatingCompanyIdNumberQualifier = "";
        private string originatingCompanyIdNumber = "";
        private string originatingCompanyAccountNumberIdentifier = "";
        private string originatingCompanyAccountNumber = "";
        private string date = "";
        private string businessFunctionCode = "";

        public double PaymentAmount { set { paymentAmount = value; } }
        //public string CreditOrDebitFlag { set { creditOrDebitFlag = value; } }
        //public string PaymentMethodCode { set { paymentMethodCode = value; } }
        public string PaymentFormatCode { set { paymentFormatCode = value; } }

        public string AccountNumberIdentifier { set { accountNumberIdentifier = value; } }
        public string AccountNumber { set { accountNumber = value; } }

     


        public void Reset()
        {
            paymentAmount = 0;
            //creditOrDebitFlag = "C";
            //paymentMethodCode = "CHK";
            paymentFormatCode = ""; 

            accountNumberIdentifier = "";
            accountNumber = "";
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(transactionHandlingCode).Append(elementSeparator);
            elementStr.Append(String.Format("{0:####0.00}", paymentAmount)).Append(elementSeparator);
            elementStr.Append(creditOrDebitFlag).Append(elementSeparator);
            elementStr.Append(paymentMethodCode).Append(elementSeparator);
            elementStr.Append(paymentFormatCode).Append(elementSeparator);
            elementStr.Append(identifierNumberQualifier).Append(elementSeparator);
            elementStr.Append(identifierNumber).Append(elementSeparator);
            elementStr.Append(accountNumberIdentifier).Append(elementSeparator);
            elementStr.Append(accountNumber).Append(elementSeparator);
            elementStr.Append(originatingCompanyIdentifier).Append(elementSeparator);
            elementStr.Append(originatingCompanySupplementalCode).Append(elementSeparator);
            elementStr.Append(originatingCompanyIdNumberQualifier).Append(elementSeparator);
            elementStr.Append(originatingCompanyIdNumber).Append(elementSeparator);
            elementStr.Append(originatingCompanyAccountNumberIdentifier).Append(elementSeparator);
            elementStr.Append(originatingCompanyAccountNumber).Append(elementSeparator);
            elementStr.Append(date).Append(elementSeparator);
            elementStr.Append(businessFunctionCode).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (paymentAmount <= 0)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "PaymentAmount";
                elementInfo.ElementValue = paymentAmount.ToString();
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            //if (String.IsNullOrEmpty(creditOrDebitFlag))
            //{
            //    ElementInfo elementInfo = new ElementInfo();
            //    elementInfo.SegmentName = segmentName;
            //    elementInfo.ElementName = "CreditOrDebitFlag";
            //    elementInfo.ElementValue = creditOrDebitFlag;
            //    validationResult.InvalidElements.Add(elementInfo);

            //    validationResult.IsValid = false;
            //}

            //if (String.IsNullOrEmpty(paymentMethodCode))
            //{
            //    ElementInfo elementInfo = new ElementInfo();
            //    elementInfo.SegmentName = segmentName;
            //    elementInfo.ElementName = "PaymentMethodCode";
            //    elementInfo.ElementValue = paymentMethodCode; 
            //    validationResult.InvalidElements.Add(elementInfo);

            //    validationResult.IsValid = false;
            //}





            //if (String.IsNullOrEmpty(paymentFormatCode))
            //{
            //    ElementInfo elementInfo = new ElementInfo();
            //    elementInfo.SegmentName = segmentName;
            //    elementInfo.ElementName = "PaymentFormatCode";
            //    elementInfo.ElementValue = paymentFormatCode; 
            //    validationResult.InvalidElements.Add(elementInfo);

            //    validationResult.IsValid = false;
            //}


            if (String.IsNullOrEmpty(accountNumberIdentifier))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "AccountNumberIdentifier";
                elementInfo.ElementValue = accountNumberIdentifier;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }



            if (String.IsNullOrEmpty(accountNumber))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "AccountNumber";
                elementInfo.ElementValue = accountNumber;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class ReassociationTraceNumberSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_REASSOCIATION_TRACE_NUMBER;

        private string traceTypeCode = "1";
        private string referenceIdentification = "";
        private string originatingCompanyIdentifier = "";


        public void Reset()
        {
            referenceIdentification = "";
        }


        public string ReferenceIdentification { set { referenceIdentification = value; } }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(traceTypeCode).Append(elementSeparator);
            elementStr.Append(referenceIdentification).Append(elementSeparator);
            elementStr.Append(originatingCompanyIdentifier).Append(segmentSeparator);


            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(referenceIdentification))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ReferenceIdentification";
                elementInfo.ElementValue = referenceIdentification;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }



            return validationResult;
        }
    }


    public class ReceiverIdentificationSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_RECEIVER_IDENTIFICATION;

        private string referenceIdentificationQualifier = "EV";
        private string referenceIdentification = "";

        public string ReferenceIdentification { set { referenceIdentification = value; } }

        public void Reset()
        {
            referenceIdentification = "";
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(referenceIdentificationQualifier).Append(elementSeparator);
            elementStr.Append(referenceIdentification).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(referenceIdentification))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ReferenceIdentification";
                elementInfo.ElementValue = referenceIdentification;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class ProductionDateSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_PRODUCTION_DATE;

        private string dateTimeQualifier = "405";
        private string date = String.Format(String.Format("{0:yyyyMMdd}", DateTime.Today));

        public void Reset()
        {
            //Do nothing because there are no public fields or properties
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(dateTimeQualifier).Append(elementSeparator);
            elementStr.Append(date).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;

            return validationResult;
        }
    }


    public class PayerInformationSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_PAYER;

        private string entityIdentifierCode = "PR";
        private string name = "";

        private PayerStreetAddressSegment payerStreetAddressSegment = new PayerStreetAddressSegment();
        private PayerCityStateAddressSegment payerCityStateAddressSegment = new PayerCityStateAddressSegment();

        public string Name { set { name = value; } }
        public PayerStreetAddressSegment PayerStreetAddressSegment { get { return payerStreetAddressSegment; } }
        public PayerCityStateAddressSegment PayerCityStateAddressSegment { get { return payerCityStateAddressSegment; } }

        public void Reset()
        {
            name = "";
            payerStreetAddressSegment.Reset();
            payerCityStateAddressSegment.Reset();
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(entityIdentifierCode).Append(elementSeparator);
            elementStr.Append(name).Append(segmentSeparator);

            elementStr.Append(payerStreetAddressSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(payerCityStateAddressSegment.GetSegmentString(segmentSeparator, elementSeparator));

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(name))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "Name";
                elementInfo.ElementValue = name;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            if (validationResult.IsValid)
            {
                validationResult = payerStreetAddressSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = payerCityStateAddressSegment.Validate();
            }

            return validationResult;
        }
    }


    public class PayerStreetAddressSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_PAYER_STREET_ADDRESS;

        private string addressInformation1 = "";
        private string addressInformation2 = "";

        public string AddressInformation1 { set { addressInformation1 = value; } }
        public string AddressInformation2 { set { addressInformation2 = value; } }

        public void Reset()
        {
            addressInformation1 = "";
            addressInformation2 = "";
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(addressInformation1).Append(elementSeparator);
            elementStr.Append(addressInformation2);


            elementStr.Append(segmentSeparator);
            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(addressInformation1))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "AddressInformation1";
                elementInfo.ElementValue = addressInformation1;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class PayerCityStateAddressSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_PAYER_CITY_STATE_ADDRESS;

        private string cityName = "";
        private string stateCode = "";
        private string postalCode = "";

        public string CityName { set { cityName = value; } }
        public string StateCode { set { stateCode = value; } }
        public string PostalCode { set { postalCode = value; } }

        public void Reset()
        {
            cityName = "";
            stateCode = "";
            postalCode = "";
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(cityName).Append(elementSeparator);
            elementStr.Append(stateCode).Append(elementSeparator);
            elementStr.Append(postalCode);


            elementStr.Append(segmentSeparator);
            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();


            if (String.IsNullOrEmpty(cityName))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "CityName";
                elementInfo.ElementValue = cityName;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (String.IsNullOrEmpty(stateCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "StateCode";
                elementInfo.ElementValue = stateCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (String.IsNullOrEmpty(postalCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "PostalCode";
                elementInfo.ElementValue = postalCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class PayeeInformationSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_PAYEE;

        private string entityIdentifierCode = "PE";
        private string name = "";
        private string identificationCodeQualifier = "XX";
        private string identificationCode = "";
        private PayeeStreetAddressSegment payeeStreetAddressSegment = new PayeeStreetAddressSegment();
        private PayeeCityStateAddressSegment payeeCityStateAddressSegment = new PayeeCityStateAddressSegment();

        public string Name { set { name = value; } }
        public string IdentificationCode { set { identificationCode = value; } }
        public PayeeStreetAddressSegment PayeeStreetAddressSegment { get { return payeeStreetAddressSegment; } }
        public PayeeCityStateAddressSegment PayeeCityStateAddressSegment { get { return payeeCityStateAddressSegment; } }

        public void Reset()
        {
            name = "";
            identificationCode = "";
            payeeStreetAddressSegment.Reset();
            payeeCityStateAddressSegment.Reset();
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {
            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);
            elementStr.Append(entityIdentifierCode).Append(elementSeparator);
            elementStr.Append(name).Append(elementSeparator);
            elementStr.Append(identificationCodeQualifier).Append(elementSeparator);
            elementStr.Append(identificationCode).Append(segmentSeparator);

            elementStr.Append(payeeStreetAddressSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(payeeCityStateAddressSegment.GetSegmentString(segmentSeparator, elementSeparator));

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(name))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "Name";
                elementInfo.ElementValue = name;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            if (String.IsNullOrEmpty(identificationCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "IdentificationCode";
                elementInfo.ElementValue = identificationCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            if (validationResult.IsValid)
            {
                validationResult = payeeStreetAddressSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = payeeCityStateAddressSegment.Validate();
            }

            return validationResult;
        }
    }


    public class PayeeStreetAddressSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_PAYEE_STREET_ADDRESS;

        private string addressInformation1 = "";
        private string addressInformation2 = "";

        public string AddressInformation1 { set { addressInformation1 = value; } }
        public string AddressInformation2 { set { addressInformation2 = value; } }

        public void Reset()
        {
            addressInformation1 = "";
            addressInformation2 = "";
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);
            elementStr.Append(addressInformation1).Append(elementSeparator);
            elementStr.Append(addressInformation2).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(addressInformation1))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "AddressInformation1";
                elementInfo.ElementValue = addressInformation1;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class PayeeCityStateAddressSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_PAYEE_CITY_STATE_ADDRESS;

        private string cityName = "";
        private string stateCode = "";
        private string postalCode = "";

        public string CityName { set { cityName = value; } }
        public string StateCode { set { stateCode = value; } }
        public string PostalCode { set { postalCode = value; } }

        public void Reset()
        {
            cityName = "";
            stateCode = "";
            postalCode = "";
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(cityName).Append(elementSeparator);
            elementStr.Append(stateCode).Append(elementSeparator);
            elementStr.Append(postalCode).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();


            if (String.IsNullOrEmpty(cityName))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "CityName";
                elementInfo.ElementValue = cityName;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (String.IsNullOrEmpty(stateCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "StateCode";
                elementInfo.ElementValue = stateCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (String.IsNullOrEmpty(postalCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "PostalCode";
                elementInfo.ElementValue = postalCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class TransactionSetLineNumberSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_TRANSACTION_SET_LINE_NUMBER;

        private string assignedNumber = "1";
        private IList<ClaimLevelDataSegment> claimLevelDataSegments = new List<ClaimLevelDataSegment>();


        //public string AssignedNumber { set { assignedNumber = value; } }
        //public ClaimLevelData ClaimLevelDataSegment { get { return claimLevelDataSegment; } }

        public ClaimLevelDataSegment AddNewClaimLevelDataSegment()
        {
            ClaimLevelDataSegment claimLevelData = new ClaimLevelDataSegment();
            claimLevelDataSegments.Add(claimLevelData);
            return claimLevelData;
        }


        public void Reset()
        {
            //assignedNumber = "1";

            foreach (ClaimLevelDataSegment claimLevelDataSegment in claimLevelDataSegments)
            {
                claimLevelDataSegment.Reset();
            }
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);
            elementStr.Append(assignedNumber).Append(segmentSeparator);
            foreach (ClaimLevelDataSegment claimLevelDataSegment in claimLevelDataSegments)
            {

                elementStr.Append(claimLevelDataSegment.GetSegmentString(segmentSeparator, elementSeparator));
            }

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            //if (String.IsNullOrEmpty(assignedNumber))
            //{
            //    ElementInfo elementInfo = new ElementInfo();
            //    elementInfo.SegmentName = segmentName;
            //    elementInfo.ElementName = "AssignedNumber";
            //    elementInfo.ElementValue = assignedNumber;
            //    validationResult.InvalidElements.Add(elementInfo);

            //    validationResult.IsValid = false;
            //}


            if (validationResult.IsValid)
            {
                foreach (ClaimLevelDataSegment claimLevelDataSegment in claimLevelDataSegments)
                {
                    validationResult = claimLevelDataSegment.Validate();
                    if (!validationResult.IsValid)
                    {
                        break;
                    }
                }
            }

            return validationResult;
        }
    }


    public class ClaimLevelDataSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_CLAIM_LEVEL_DATA;

        private string submiterIdentifier = "";
        private string statusCode = "1"; //Primary
        private double chargedAmount = 0;
        private double paidAmount = 0;
        private double patientResponsibilityAmount = 0;
        private string filingIndicatorCode = "12";
        private string referenceIdentification = "";
        //private string facilityCode = "";
        //private string frequencyTypeCode = "";
        //private string patientStatus = "";
        //private string diagnosisRelatedGroupCode = "";
        //private int quantity = 0;
        //private double percent = 0;

        private PatientInformationSegment patientInformationSegment = new PatientInformationSegment();
        private ReceivedDateSegment receivedDateSegment = new ReceivedDateSegment();
        //private CoverageAmountSegment coverageAmountSegment = new CoverageAmountSegment();
        private ServiceInformationSegment serviceInformationSegment = new ServiceInformationSegment();

        public string SubmiterIdentifier { set { submiterIdentifier = value; } }
        //public string StatusCode { set { statusCode = value; } }
        public double ChargedAmount { set { chargedAmount = value; } }
        public double PaidAmount { set { paidAmount = value; } }
        public double PatientResponsibilityAmount { set { patientResponsibilityAmount = value; } }
        public string FilingIndicatorCode { set { filingIndicatorCode = value; } }
        public string ReferenceIdentification { set { referenceIdentification = value; } }
        //public string FacilityCode { set { facilityCode = value; } }
        //public string FrequencyTypeCode { set { frequencyTypeCode = value; } }
        //public string PatientStatus { set { patientStatus = value; } }
        //public string DiagnosisRelatedGroupCode { set { diagnosisRelatedGroupCode = value; } }
        //public int Quantity { set { quantity = value; } }
        //public double Percent { set { percent = value; } }
        public PatientInformationSegment PatientInformationSegment { get { return patientInformationSegment; } }
        public ReceivedDateSegment ReceivedDateSegment { get { return receivedDateSegment; } }
        //public CoverageAmountSegment CoverageAmountSegment { get { return coverageAmountSegment; } }
        public ServiceInformationSegment ServiceInformationSegment { get { return serviceInformationSegment; } }



        public void Reset()
        {
            submiterIdentifier = "";
            //statusCode = "1";
            chargedAmount = 0;
            paidAmount = 0;
            patientResponsibilityAmount = 0;
            filingIndicatorCode = "12";
            referenceIdentification = "";
            //facilityCode = "";
            //frequencyTypeCode = "";
            //patientStatus = "";
            //diagnosisRelatedGroupCode = "";
            //quantity = 0;
            //percent = 0;

            patientInformationSegment.Reset();
            receivedDateSegment.Reset();
            //coverageAmountSegment.Reset();
            serviceInformationSegment.Reset();
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(submiterIdentifier).Append(elementSeparator);
            elementStr.Append(statusCode).Append(elementSeparator);
            elementStr.Append(String.Format("{0:####0.00}", chargedAmount)).Append(elementSeparator);
            elementStr.Append(paidAmount > 0 ? (String.Format("{0:####0.00}", paidAmount)) : "").Append(elementSeparator);
            elementStr.Append(patientResponsibilityAmount > 0 ? (String.Format("{0:#####.00}", patientResponsibilityAmount)) : "").Append(elementSeparator);
            elementStr.Append(filingIndicatorCode).Append(elementSeparator);

            //elementStr.Append(referenceIdentification).Append(elementSeparator);
            elementStr.Append(referenceIdentification).Append(segmentSeparator);

            //elementStr.Append(facilityCode).Append(elementSeparator);
            //elementStr.Append(frequencyTypeCode).Append(elementSeparator);
            //elementStr.Append(patientStatus).Append(elementSeparator);
            //elementStr.Append(diagnosisRelatedGroupCode).Append(elementSeparator);
            //elementStr.Append(String.Format("{0:#####0}", quantity)).Append(elementSeparator);
            //elementStr.Append(String.Format("{0:####0.00}", percent)).Append(segmentSeparator);



            elementStr.Append(patientInformationSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(receivedDateSegment.GetSegmentString(segmentSeparator, elementSeparator));
            //elementStr.Append(coverageAmountSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(serviceInformationSegment.GetSegmentString(segmentSeparator, elementSeparator));

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(submiterIdentifier))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "SubmiterIdentifier";
                elementInfo.ElementValue = submiterIdentifier;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            if (String.IsNullOrEmpty(statusCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "StatusCode";
                elementInfo.ElementValue = statusCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (chargedAmount <= 0)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ChargedAmount";
                elementInfo.ElementValue = chargedAmount.ToString();
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (String.IsNullOrEmpty(filingIndicatorCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "FilingIndicatorCode";
                elementInfo.ElementValue = filingIndicatorCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (String.IsNullOrEmpty(referenceIdentification))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ReferenceIdentification";
                elementInfo.ElementValue = referenceIdentification;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (validationResult.IsValid)
            {
                validationResult = patientInformationSegment.Validate();
            }

            if (validationResult.IsValid)
            {
                validationResult = receivedDateSegment.Validate();
            }

            //if (validationResult.IsValid)
            //{
            //    validationResult = coverageAmountSegment.Validate();
            //}

            if (validationResult.IsValid)
            {
                validationResult = serviceInformationSegment.Validate();
            }


            return validationResult;
        }
    }


    public class PatientInformationSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_PATIENT_INFORMATION;


        private string entityIdentifierCode = "QC";
        private string entityTypeQualifier = "1";
        private string lastName = "";
        private string firstName = "";
        private string middleName = "";
        private string prefix = "";
        private string suffix = "";
        private string identificationCodeQualifier = "MI";
        private string identificationCode = "";



        public string LastName { set { lastName = value; } }
        public string FirstName { set { firstName = value; } }
        public string MiddleName { set { middleName = value; } }
        public string IdentificationCode { set { identificationCode = value; } }


        public void Reset()
        {
            lastName = "";
            firstName = "";
            middleName = "";
            identificationCode = "";

        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(entityIdentifierCode).Append(elementSeparator);
            elementStr.Append(entityTypeQualifier).Append(elementSeparator);
            elementStr.Append(lastName).Append(elementSeparator);
            elementStr.Append(firstName).Append(elementSeparator);
            elementStr.Append(middleName).Append(elementSeparator);
            elementStr.Append(prefix).Append(elementSeparator);
            elementStr.Append(suffix).Append(elementSeparator);
            elementStr.Append(identificationCodeQualifier).Append(elementSeparator);
            elementStr.Append(identificationCode).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(entityIdentifierCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "EntityIdentifierCode";
                elementInfo.ElementValue = entityIdentifierCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class ReceivedDateSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_RECEIVED_DATE;

        private string dateTimeQualifier = "050";
        private DateTime? date = null;

        public DateTime Date { set { date = value; } }

        public void Reset()
        {
            date = null;
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(dateTimeQualifier).Append(elementSeparator);
            elementStr.Append(String.Format(String.Format("{0:yyyyMMdd}", date))).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (date == null || date > DateTime.Now)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "Date";
                elementInfo.ElementValue = String.Format(String.Format("{0:yyyyMMdd}", date));
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class CoverageAmountSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_COVERAGE_AMOUNT;

        private string amountQualifierCode = "AU";
        private double monetaryAmount = 0;

        public double MonetaryAmount { set { monetaryAmount = value; } }

        public void Reset()
        {
            monetaryAmount = 0;
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(amountQualifierCode).Append(elementSeparator);
            elementStr.Append(String.Format("{0:####0.00}", monetaryAmount)).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (monetaryAmount <= 0)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "MonetaryAmount";
                elementInfo.ElementValue = String.Format("{0:####0.00}", monetaryAmount);
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class ServiceInformationSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_SERVICE_INFORMATION;

        private string compositeMedicalProcedureIdentifier = "HC";
        private double chargedAmount = 0;
        private double paidAmount = 0;
        private string serviceId = "";
        private int quantity = 1;

        private ServiceDateSegment serviceDateSegment = new ServiceDateSegment();
        private ClaimsAdjustmentOtherSegment claimsAdjustmentOtherSegment = new ClaimsAdjustmentOtherSegment();
        private ClaimsAdjustmentPatientResponsibilitySegment claimsAdjustmentPatientResponsibilitySegment = new ClaimsAdjustmentPatientResponsibilitySegment();
        //private AllowedAmountSegment allowedAmountSegment = new AllowedAmountSegment();

        public double ChargedAmount { set { chargedAmount = value; } }
        public double PaidAmount { set { paidAmount = value; } }
        public ServiceDateSegment ServiceDateSegment { get { return serviceDateSegment; } }
        public ClaimsAdjustmentOtherSegment ClaimsAdjustmentOtherSegment { get { return claimsAdjustmentOtherSegment; } }
        public ClaimsAdjustmentPatientResponsibilitySegment ClaimsAdjustmentPatientResponsibilitySegment { get { return claimsAdjustmentPatientResponsibilitySegment; } }
        //public AllowedAmountSegment AllowedAmountSegment { get { return allowedAmountSegment; } }

        public void Reset()
        {
            chargedAmount = 0;
            paidAmount = 0;

            serviceDateSegment.Reset();
            //allowedAmountSegment.Reset();
            claimsAdjustmentOtherSegment.Reset();
            claimsAdjustmentPatientResponsibilitySegment.Reset();

        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(compositeMedicalProcedureIdentifier).Append(elementSeparator);
            elementStr.Append(String.Format("{0:####0.00}", chargedAmount)).Append(elementSeparator); ;
            elementStr.Append(paidAmount > 0 ? (String.Format("{0:####0.00}", paidAmount)) : "").Append(elementSeparator); ;
            elementStr.Append(serviceId).Append(elementSeparator);
            elementStr.Append(String.Format("{0:####0}", quantity)).Append(segmentSeparator);

            elementStr.Append(serviceDateSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(claimsAdjustmentOtherSegment.GetSegmentString(segmentSeparator, elementSeparator));
            elementStr.Append(claimsAdjustmentPatientResponsibilitySegment.GetSegmentString(segmentSeparator, elementSeparator));
            //elementStr.Append(allowedAmountSegment.GetSegmentString(segmentSeparator, elementSeparator));

            return elementStr.ToString();
        }


        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (chargedAmount <= 0)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ChargedAmount";
                elementInfo.ElementValue = String.Format(String.Format("{0:yyyyMMdd}", chargedAmount));
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            if (paidAmount <= 0)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "PaidAmount";
                elementInfo.ElementValue = String.Format(String.Format("{0:yyyyMMdd}", paidAmount));
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            if (validationResult.IsValid)
            {
                validationResult = serviceDateSegment.Validate();
            }

            //if (validationResult.IsValid)
            //{
            //    validationResult = allowedAmountSegment.Validate();
            //}


            return validationResult;
        }
    }


    public class ServiceDateSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_SERVICE_DATE;

        private string dateTimeQualifier = "472";
        private DateTime? date = null;

        public DateTime Date { set { date = value; } }

        public void Reset()
        {
            date = null;
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(dateTimeQualifier).Append(elementSeparator);
            elementStr.Append(String.Format(String.Format("{0:yyyyMMdd}", date))).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (date == null || date > DateTime.Now)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "Date";
                elementInfo.ElementValue = String.Format(String.Format("{0:yyyyMMdd}", date));
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class ClaimsAdjustmentOtherSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_CLAIMS_ADJUSTMENT_OTHER;

        private string claimAdjustmentGroupCode = "OA";
        private string claimAdjustmentReasonCode = "";
        private double adjustmentAmount = 0;

        public string ClaimAdjustmentReasonCode { set { claimAdjustmentReasonCode = value; } }
        public double AdjustmentAmount { set { adjustmentAmount = value; } }



        public void Reset()
        {
            claimAdjustmentReasonCode = "";
            adjustmentAmount = 0;

        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {
            StringBuilder elementStr = new StringBuilder();
            if (adjustmentAmount > 0)
            {
                elementStr = new StringBuilder("\r\n");
                elementStr.Append(segmentName).Append(elementSeparator);

                elementStr.Append(claimAdjustmentGroupCode).Append(elementSeparator);
                elementStr.Append(claimAdjustmentReasonCode).Append(elementSeparator);
                elementStr.Append(String.Format("{0:####0.00}", adjustmentAmount)).Append(segmentSeparator);

            }
            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(claimAdjustmentReasonCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ClaimAdjustmentReasonCode";
                elementInfo.ElementValue = claimAdjustmentReasonCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (adjustmentAmount <= 0)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "AdjustmentAmount";
                elementInfo.ElementValue = adjustmentAmount.ToString();
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class ClaimsAdjustmentPatientResponsibilitySegment
    {

        private string segmentName = Constants.EDI_SEGMENT_CLAIMS_ADJUSTMENT_PATIENT_RESPONSIBILITY;

        private string claimAdjustmentGroupCode = "PR";
        private string claimAdjustmentReasonCode = "";
        private double adjustmentAmount = 0;

        public string ClaimAdjustmentReasonCode { set { claimAdjustmentReasonCode = value; } }
        public double AdjustmentAmount { set { adjustmentAmount = value; } }



        public void Reset()
        {
            claimAdjustmentReasonCode = "PR";
            adjustmentAmount = 0;

        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {
            StringBuilder elementStr = new StringBuilder();
            if (adjustmentAmount > 0)
            {
                elementStr = new StringBuilder("\r\n");
                elementStr.Append(segmentName).Append(elementSeparator);

                elementStr.Append(claimAdjustmentGroupCode).Append(elementSeparator);
                elementStr.Append(claimAdjustmentReasonCode).Append(elementSeparator);
                elementStr.Append(String.Format("{0:####0.00}", adjustmentAmount)).Append(segmentSeparator);

            }
            return elementStr.ToString();
        }


        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (String.IsNullOrEmpty(claimAdjustmentReasonCode))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "ClaimAdjustmentReasonCode";
                elementInfo.ElementValue = claimAdjustmentReasonCode;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }


            if (adjustmentAmount <= 0)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "AdjustmentAmount";
                elementInfo.ElementValue = adjustmentAmount.ToString();
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class AllowedAmountSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_ALLOWED_AMOUNT;

        private string amountQualifierCode = "B6";
        private double monetaryAmount = 0;

        public double MonetaryAmount { set { monetaryAmount = value; } }

        public void Reset()
        {
            monetaryAmount = 0;
        }

        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(amountQualifierCode).Append(elementSeparator);
            elementStr.Append(String.Format(String.Format("{0:####0.00}", monetaryAmount))).Append(segmentSeparator);

            return elementStr.ToString();
        }

        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            if (monetaryAmount <= 0)
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "MonetaryAmount";
                elementInfo.ElementValue = String.Format("{0:####0.00}", monetaryAmount);
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class TransactionSetTrailerSegment
    {
        private string segmentName = Constants.EDI_SEGMENT_TRANSACTION_SET_TRAILER;

        //private int numberOfRows = 0;
        private string transactionSetControlNumber = "";

        //public int NumberOfRows { set { numberOfRows = value; } }
        public string TransactionSetControlNumber { set { transactionSetControlNumber = value; } }

        public void Reset()
        {
            //numberOfRows = 0;
            transactionSetControlNumber = "";
        }


        public string GetSegmentString(int noOfRows, string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(noOfRows).Append(elementSeparator);
            elementStr.Append(transactionSetControlNumber).Append(segmentSeparator);

            return elementStr.ToString();
        }


        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            //if (numberOfRows <= 0)
            //{
            //    ElementInfo elementInfo = new ElementInfo();
            //    elementInfo.SegmentName = segmentName;
            //    elementInfo.ElementName = "numberOfRows";
            //    elementInfo.ElementValue =String.Format("{0:####0}", numberOfRows);
            //    validationResult.InvalidElements.Add(elementInfo);

            //    validationResult.IsValid = false;
            //}

            if (String.IsNullOrEmpty(transactionSetControlNumber))
            {
                ElementInfo elementInfo = new ElementInfo();
                elementInfo.SegmentName = segmentName;
                elementInfo.ElementName = "TransactionSetControlNumber";
                elementInfo.ElementValue = transactionSetControlNumber;
                validationResult.InvalidElements.Add(elementInfo);

                validationResult.IsValid = false;
            }

            return validationResult;
        }
    }


    public class FunctionalGroupTrailerSegment
    {

        private string segmentName = Constants.EDI_SEGMENT_FUNCTIONAL_GROUP_TRAILER;

        private int numberOfTransactionSets = 1;
        private string groupControlNumber = "6000600";

        //public int NumberOfTransactionSets { set { numberOfTransactionSets = value; } }

        public void Reset()
        {
            //numberOfTransactionSets = 1;
        }


        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {

            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);

            elementStr.Append(numberOfTransactionSets).Append(elementSeparator);
            elementStr.Append(groupControlNumber).Append(segmentSeparator);

            return elementStr.ToString();
        }


        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            //if (numberOfTransactionSets <= 0)
            //{
            //    ElementInfo elementInfo = new ElementInfo();
            //    elementInfo.SegmentName = segmentName;
            //    elementInfo.ElementName = "NumberOfTransactionSets";
            //    elementInfo.ElementValue = String.Format("{0:####0}", numberOfTransactionSets);
            //    validationResult.InvalidElements.Add(elementInfo);

            //    validationResult.IsValid = false;
            //}

            //if (String.IsNullOrEmpty(groupControlNumber))
            //{
            //    ElementInfo elementInfo = new ElementInfo();
            //    elementInfo.SegmentName = segmentName;
            //    elementInfo.ElementName = "GroupControlNumber";
            //    elementInfo.ElementValue = groupControlNumber;
            //    validationResult.InvalidElements.Add(elementInfo);

            //    validationResult.IsValid = false;
            //}

            return validationResult;
        }
    }


    public class InterchangeControlTrailerSegment
    {
        private string segmentName = Constants.EDI_SEGMENT_INTERCHANGE_CONTROL_TRAILER;

        private int numberOfFunctionalGroups = 1;
        private string interchangeControlNumber = "006000600";

        //public int NumberOfFunctionalGroups { set { numberOfFunctionalGroups = value; } }

        public void Reset()
        {
            //numberOfFunctionalGroups = 1;
        }


        public string GetSegmentString(string segmentSeparator, string elementSeparator, string elementValuesSeparator = null)
        {
            StringBuilder elementStr = new StringBuilder("\r\n");
            elementStr.Append(segmentName).Append(elementSeparator);
            elementStr.Append(numberOfFunctionalGroups).Append(elementSeparator);
            elementStr.Append(interchangeControlNumber).Append(segmentSeparator);

            return elementStr.ToString();
        }


        public ValidationResult Validate()
        {
            ValidationResult validationResult = new ValidationResult();
            validationResult.IsValid = true;
            validationResult.InvalidElements = new List<ElementInfo>();

            //if (numberOfFunctionalGroups <= 0)
            //{
            //    ElementInfo elementInfo = new ElementInfo();
            //    elementInfo.SegmentName = segmentName;
            //    elementInfo.ElementName = "NumberOfFunctionalGroups";
            //    elementInfo.ElementValue = String.Format("{0:####0}", numberOfFunctionalGroups);
            //    validationResult.InvalidElements.Add(elementInfo);

            //    validationResult.IsValid = false;
            //}

            //if (String.IsNullOrEmpty(interchangeControlNumber))
            //{
            //    ElementInfo elementInfo = new ElementInfo();
            //    elementInfo.SegmentName = segmentName;
            //    elementInfo.ElementName = "InterchangeControlNumber";
            //    elementInfo.ElementValue = interchangeControlNumber;
            //    validationResult.InvalidElements.Add(elementInfo);

            //    validationResult.IsValid = false;
            //}

            return validationResult;
        }
    }





    public class ElementInfo
    {
        public string SegmentName { get; set; }
        public string ElementName { get; set; }
        public string ElementValue { get; set; }

        public override string ToString()
        {
            return new StringBuilder(SegmentName).Append(":").Append(ElementName).Append(":").Append(ElementValue).ToString();
        }
    }


    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public IList<ElementInfo> InvalidElements { get; set; }
    }


    public class PaymentAdvice
    {
        //public string TPAId { get; set; }
        //public string ReceiverId { get; set; }
        //public string TransactionSetControlNumber { get; set; }
        
        public TPAInfo TPAInfo { get; set; }
        public ProviderInfo ProviderInfo { get; set; }
        public PaymentInfo PaymentInfo { get; set; }
        public IList<ClaimInfo> ClaimsInfo { get; set; }
    }


    public class TPAInfo
    {
        public string TPACode { get; set; }
        public string Name { get; set; }
        public string Address1 { get; set; }
        public string CityName { get; set; }
        public string StateCode { get; set; }
        public string PostalCode { get; set; }
    }


    public class PaymentInfo
    {
        public int PaymentId { get; set; }
        public string AccountType { get; set; }
        public string VirtualCardNumber { get; set; }
    }



    public class ProviderInfo
    {
        public string ProviderCode { get; set; }
        public string Name { get; set; }
        public string Address1 { get; set; }
        public string CityName { get; set; }
        public string StateCode { get; set; }
        public string PostalCode { get; set; }
        public string TaxId { get; set; }
    }


    public class ClaimInfo
    {

        public string SubmitterId { get; set; } // what should this be set to?
        public string FilingIndicatorCode { get; set; } //FilingIndicatorCode=12 (PPO) // what shoud this be set to 

        public string ClaimNumber { get; set; } //ReferenceIdentification
        public DateTime ClaimReceivedDate { get; set; }  // what should this be set to? CrossoverDate?
        public DateTime ServiceDate { get; set; }

        public PatientInfo PatientInfo { get; set; }

        public AmountInfo AmountInfo { get; set; }


    }


    public class PatientInfo
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Id { get; set; }
    }


    public class AmountInfo
    {
        public double ChargedAmount { get; set; }
        public double AllowedAmount { get; set; }
        public double CoveredAmount { get; set; }
        public double PromptPayDiscountAmount { get; set; } // ClaimAdjustmentReasonCode=44
        public double PatientResponsibilityAmount { get; set; } // ClaimAdjustmentReasonCode=2 (coins), what should it be set to?
        public double PaidAmount { get; set; }
    }


        
    
}
