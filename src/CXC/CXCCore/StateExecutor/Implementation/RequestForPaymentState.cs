
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Threading;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCDataAccess;
using CXCDataAccess.Model;
using log4net;
using CXCCore.Model;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class RequestForPaymentState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(RequestForPaymentState));

        private const string INVOICE_UDF_INVOICE_ID = "Invoice ID";
        private const string INVOICE_UDF_PROVIDER_ID = "Provider ID";
        private const string INVOICELINE_UDF_TPA_ID = "TPA ID";
        private const string INVOICELINE_UDF_LINE_ITEM_ID = "Line Item ID";
        protected bool useDummyVirtualCard = false;

        protected string tpaId = null;

        protected override int Run()
        {
            int status = 0;
            IDataHandler dh = DataHandler.Instance;
            StringBuilder processedMsg = null;

            Payer payer= ClaimHelper.GetPayer(dh, tpaId);

            #region get invoice data
            SqlWithParameters sqlWithParameters = GetSelectSql();
            DataTable dtInvoice = GetInvoiceData(dh, sqlWithParameters);
            processedMsg = new StringBuilder("No. of InvoiceLines retrieved : ").Append(dtInvoice.Rows.Count);
            log.Info(processedMsg);
            Console.WriteLine(processedMsg);
            #endregion get invoice data

            List<Invoice> invoices =new List<Invoice> ();

            int prevInvoiceId = 0;
            int currentInvoiceId = 0;
            Invoice invoice = null;


            foreach (DataRow drInvoice in dtInvoice.Rows)
            {
                currentInvoiceId = Helper.GetIntValue(drInvoice, CoreConstants.DBCOLUMN_INVOICE_ID);

                if (invoice==null || currentInvoiceId != prevInvoiceId) 
                {
                    invoice = new Invoice();
                    invoices.Add(invoice);

                    invoice.InvoiceId = currentInvoiceId;
                    invoice.PayerId = payer.PayerId;
                    invoice.MerchantCode = Helper.GetStringValue(drInvoice, CoreConstants.DBCOLUMN_MERCHANT_CODE);
                    invoice.InvoiceDate = DateTime.Today;
                    invoice.TotalAmt = Helper.GetDoubleValue(drInvoice, CoreConstants.DBCOLUMN_TOTAL_AMOUNT);
                    invoice.Status = ClaimConstants.CLAIM_P2PSTATUS_PENDING;
                    invoice.ProviderId = Helper.GetIntValue(drInvoice, CoreConstants.DBCOLUMN_PROVIDER_ID);
                    prevInvoiceId = currentInvoiceId;
                }

                

                InvoiceLine currInvoiceLine = new InvoiceLine();
                currInvoiceLine.InvoiceId=currentInvoiceId;
                currInvoiceLine.InvoiceLineId=Helper.GetIntValue(drInvoice, CoreConstants.DBCOLUMN_INVOICE_LINE_ID);
                currInvoiceLine.TPAId = Helper.GetStringValue(drInvoice, CoreConstants.DBCOLUMN_TPA_ID);
                currInvoiceLine.Amt = Helper.GetDoubleValue(drInvoice, CoreConstants.DBCOLUMN_AMOUNT);
                invoice.AddInvoiceLine(currInvoiceLine);
            }

            processedMsg = new StringBuilder("No. of Invoices to be processed: ").Append(invoices.Count);
            log.Info(processedMsg);
            Console.WriteLine(processedMsg);

            GeneratePayments(dh, invoices, payer);

            return status;

        }

        
        private void GeneratePayments(IDataHandler dh, List<Invoice> invoices, Payer payer)
        {
            int updatedRecordCount = 0;
            StringBuilder processedMsg = null;

            string useDummyVirtualCardStr = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_REQUEST_FOR_PAYMENT, CoreConstants.CONFIG_PARAM_CREATE_DUMMY_CARD);
            if (!String.IsNullOrEmpty(useDummyVirtualCardStr))
            {
                useDummyVirtualCard = Convert.ToBoolean(useDummyVirtualCardStr);
            }
            foreach (Invoice invoice in invoices)
            {
                processedMsg = new StringBuilder("Requesting for Virtual Card for Invoice#: ").Append(invoice.InvoiceId).Append("...");
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);
                VirtualCreditCard virtualCreditCard;
                if (useDummyVirtualCard)
                {
                      virtualCreditCard = GetDummyVirtualCard(invoice);
                }
                else
                {
                      virtualCreditCard = GetVirtualCard(invoice, payer);
                }
                              
                using (SqlConnection sqlConnection = dh.GetNewConnection())
                {
                    SqlTransaction transaction = dh.BeginNewTransactionForConnection(sqlConnection);

                    try
                    {

                        PopulatePaymentForClaimsInvoiced(dh, tpaId, invoice, virtualCreditCard, sqlConnection, transaction);

                        //update invoice status to Sent
                        updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateStatusSqlForInvoice(invoice.InvoiceId, ClaimConstants.CLAIM_P2PSTATUS_INVOICED, ClaimConstants.CLAIM_P2PSTATUS_PENDING), sqlConnection, transaction);
                        if (updatedRecordCount == 1)
                        {
                            processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_INVOICED).Append(" for Invoice#: ").Append(invoice.InvoiceId);
                            log.Info(processedMsg);
                            Console.WriteLine(processedMsg);
                        }
                        else
                        {
                            processedMsg = new StringBuilder("Error updating Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_INVOICED).Append(" for Invoice#: ").Append(invoice.InvoiceId);
                            log.Info(processedMsg);
                            Console.WriteLine(processedMsg);
                        }


                        // update claim status to CardIssued
                        List<int> invoiceLineIdList = new List<int>();
                        foreach (InvoiceLine invoiceLine in invoice.InvoiceLines)
                        {
                            invoiceLineIdList.Add(invoiceLine.InvoiceLineId);
                        }
                        updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateStatusSqlCardIssuedClaims(tpaId, invoiceLineIdList, ClaimConstants.CLAIM_P2PSTATUS_INVOICE_GENERATED), sqlConnection, transaction);
                        processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_CARD_ISSUED).Append(" for ").Append(updatedRecordCount).Append(" claims");
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg.ToString());

                        transaction.Commit();
                    }
                    catch
                    {
                        processedMsg = new StringBuilder("Rolling back because an exception was encountered...");
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg.ToString());

                        transaction.Rollback();

                        Thread.Sleep(60);

                        CancelVirtualCard(payer, virtualCreditCard);
                        
                        processedMsg = new StringBuilder("Rolled back complete");
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg.ToString());

                        throw;
                    }
                }

            }
              
        }

     
        private VirtualCreditCard GetVirtualCard(Invoice invoice, Payer payer)
        {
            StringBuilder processedMsg = null;
            VirtualCreditCard virtualCard = null;
  
            WEX_APService.User wexUser = new WEX_APService.User();
            wexUser.Username = Helper.Decrypt(payer.UserId);
            wexUser.Password = Helper.Decrypt(payer.Password);
            wexUser.OrgGroupLoginId = Helper.Decrypt(payer.OrganizationId);


            WEX_APService.MerchantLogCreateRequest createRequest = new WEX_APService.MerchantLogCreateRequest();
            createRequest.BankNumber = payer.BankNumber;
            createRequest.CompanyNumber = payer.CompanyNumber;
            createRequest.TotalPaymentAmount = (decimal)invoice.TotalAmt;

            createRequest.DeliveryMethodSpecified = true;
            createRequest.DeliveryMethod = WEX_APService.DeliveryMethodEnum.None;
            createRequest.CustomerCode = "CXC";
            
            createRequest.UserDefinedFields = new WEX_APService.UserDefinedField[] 
            {
                         
                new WEX_APService.UserDefinedField { FieldName = INVOICE_UDF_INVOICE_ID, 
                ValueAsString = invoice.InvoiceId.ToString()},

                new WEX_APService.UserDefinedField { FieldName = INVOICE_UDF_PROVIDER_ID, 
                ValueAsString = invoice.MerchantCode}
                        
            };

            createRequest.Invoices = new WEX_APService.Invoice[invoice.InvoiceLines.Count];
            int wexInvoiceId = 0;
            foreach (InvoiceLine invoiceLine in invoice.InvoiceLines)
            {
                createRequest.Invoices[wexInvoiceId] = new WEX_APService.Invoice();
                createRequest.Invoices[wexInvoiceId].InvoiceNumber = invoiceLine.InvoiceLineId.ToString();
                createRequest.Invoices[wexInvoiceId].InvoiceDate = invoice.InvoiceDate;
                createRequest.Invoices[wexInvoiceId].InvoiceAmount = (decimal)invoiceLine.Amt;
                
     
                createRequest.Invoices[wexInvoiceId].UserDefinedFields = new WEX_APService.UserDefinedField[] 
               {
                        

                    new WEX_APService.UserDefinedField { FieldName = INVOICELINE_UDF_LINE_ITEM_ID, 
                                                        ValueAsString =  invoiceLine.InvoiceLineId.ToString()
                                                    },
                    new WEX_APService.UserDefinedField { FieldName = INVOICELINE_UDF_TPA_ID, 
                    ValueAsString =   invoiceLine.TPAId}
                            

                           
               };
                wexInvoiceId = wexInvoiceId + 1;
            }


            WEX_APService.ApServiceSoapClient apService = new WEX_APService.ApServiceSoapClient();
            log.Info("Invoking WEX WebService for Invoice Number: " + invoice.InvoiceId.ToString());

            processedMsg=new StringBuilder("Invoking WEX WebService for Invoice Number: ").Append(invoice.InvoiceId.ToString());
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

            WEX_APService.MerchantLogCreateResponse createResponse =
                apService.CreateMerchantLog(wexUser, createRequest);
            if (createResponse.ResponseCode != WEX_APService.MerchantLogResponseCodeEnum.Success)
            {
                throw new CXCException(new CXCExceptionContext { Comment = "Unable to create merchant log: " + createResponse.Description });
            }
            else
            {
                
                virtualCard = new VirtualCreditCard();
                virtualCard.CreditCardNumber = createResponse.Card.CardNumber;
                virtualCard.CardSecurityCode = createResponse.Card.CardSecurityCode;
                virtualCard.CreditCardExpirationDate = createResponse.Card.ExpirationDate;
                virtualCard.EmailPIN = createResponse.Card.EmailPIN;
                virtualCard.Amount = invoice.TotalAmt;
                virtualCard.MerchantLogUniqueId = createResponse.MerchantLogUniqueId;
                               
                processedMsg=new StringBuilder("Received successful response with MerchantLogId = ").Append(createResponse.MerchantLogUniqueId).Append(" from WEX WebService for Invoice Number: ").Append(invoice.InvoiceId.ToString());
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());

            }


            return virtualCard;
        }

        private VirtualCreditCard GetDummyVirtualCard(Invoice invoice)
        {
            StringBuilder processedMsg = null;
            VirtualCreditCard virtualCard = null;

            virtualCard = new VirtualCreditCard();
            virtualCard.CreditCardNumber = "4825258989659658";
            virtualCard.CardSecurityCode = "cxc@123";
            virtualCard.CreditCardExpirationDate = DateTime.Today;
            virtualCard.EmailPIN = "1234";
            virtualCard.Amount = invoice.TotalAmt;
            virtualCard.MerchantLogUniqueId = "B1EPAH44QJF17XVNQP";

            processedMsg = new StringBuilder("Received successful response with MerchantLogId = B1EPAH44QJF17XVNQP ").Append(" from WEX WebService for Invoice Number: ").Append(invoice.InvoiceId.ToString());
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

            return virtualCard;
        }
        private void CancelVirtualCard(Payer payer, VirtualCreditCard virtualCard)
        {
            StringBuilder processedMsg = null;
            
            WEX_APService.User wexUser = new WEX_APService.User();
            wexUser.Username = Helper.Decrypt(payer.UserId);
            wexUser.Password = Helper.Decrypt(payer.Password);
            wexUser.OrgGroupLoginId = Helper.Decrypt(payer.OrganizationId);


            WEX_APService.MerchantLogCancelRequest cancelRequest = new WEX_APService.MerchantLogCancelRequest();
            cancelRequest.BankNumber = payer.BankNumber;
            cancelRequest.CompanyNumber = payer.CompanyNumber;
            cancelRequest.MerchantLogUniqueId = virtualCard.MerchantLogUniqueId;

            WEX_APService.ApServiceSoapClient apService = new WEX_APService.ApServiceSoapClient();
            processedMsg = new StringBuilder("Canceling Virtual Card...");
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());

            WEX_APService.MerchantLogCancelResponse cancelResponse =
                apService.CancelMerchantLog(wexUser, cancelRequest);
            if (cancelResponse.ResponseCode != WEX_APService.MerchantLogResponseCodeEnum.Success)
            {
                throw new CXCException(new CXCExceptionContext { Comment = "Unable to cancel merchant log: " + cancelResponse.Description });
            }
            else
            {
                processedMsg = new StringBuilder("Canceled Virtual Card");
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
            }

        }
        

        private void PopulatePaymentForClaimsInvoiced(IDataHandler dh, string tpaId, Invoice invoice, VirtualCreditCard virtualCreditCard, SqlConnection sqlConnection, SqlTransaction sqlTransaction)
        {
           
            Payment payment = new Payment();
            payment.TPAId=tpaId;
            payment.InvoiceId = invoice.InvoiceId;
            payment.CardNumber = Helper.Encrypt(virtualCreditCard.CreditCardNumber);
            payment.CardSecurityCode = Helper.Encrypt(virtualCreditCard.CardSecurityCode);
            payment.CardExpirationDate = DateTime.Today;
            payment.EmailPIN = virtualCreditCard.EmailPIN;
            payment.PaymentAmt = virtualCreditCard.Amount;
            payment.Status = ClaimConstants.CLAIM_P2PSTATUS_PENDING; 
            payment.CardIssuedDate=DateTime.Today;
            payment.ProviderId = invoice.ProviderId;
            payment.CardVendorRequestId = virtualCreditCard.MerchantLogUniqueId;

            SqlWithParameters sqlWithParameters = SQLSource.GenInsertPaymentSql(payment);

            dh.InsertRowAndReturnID(sqlWithParameters, sqlConnection, sqlTransaction);
            StringBuilder processedMsg = new StringBuilder("Add Payment for Invoice#: ").Append(invoice.InvoiceId.ToString());
            log.Info(processedMsg);
            Console.WriteLine(processedMsg);

            
        }


        protected SqlWithParameters GetSelectSql()
        {
            return SQLSource.GenSelectSqlForPendingInvoices();
        }


        private static DataTable GetInvoiceData(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtInvoice = dh.GetDataTable(sqlWithParameters);
            return dtInvoice;
        }

        
        public override void InitFromConfig()
        {
            this.tpaId = this.LifeCycle.TPAId;
            
        }
    }


    class VirtualCreditCard
    {

        private string creditCardNumber = null;
        private string cardSecurityCode = null;
        private string emailPIN = null;

        public string CreditCardNumber
        {
            get
            {
                return Helper.Decrypt(creditCardNumber);
            }

            set
            {
                creditCardNumber = Helper.Encrypt(value);
            }
        }


        public DateTime CreditCardExpirationDate { get; set; }

        public string CardSecurityCode
        {
            get
            {
                return Helper.Decrypt(cardSecurityCode);
            }

            set
            {
                cardSecurityCode = Helper.Encrypt(value);
            }
        }
        public string EmailPIN
        {
            get
            {
                return Helper.Decrypt(emailPIN);
            }
            set
            {
                emailPIN = Helper.Encrypt(value);
            }
        }


        public double Amount { get; set; }

        public string MerchantLogUniqueId { get; set; }
    }

   
    

}
