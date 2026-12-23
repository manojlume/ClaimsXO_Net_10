
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCDataAccess;
using CXCDataAccess.Model;
using log4net;
using CXCCore.Model;

namespace CXCCore.StateExecutor.Implementation
{
    public class GenerateInvoicesForTPAClaimsState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(GenerateInvoicesForTPAClaimsState));
        protected string tpaId = null;



        protected override int Run()
        {
            int status = 0;
            IDataHandler dh = DataHandler.Instance;
            StringBuilder processedMsg = null;

            Payer payer=ClaimHelper.GetPayer(dh, tpaId);

            #region get claim data
            SqlWithParameters sqlWithParameters = GetSelectSql();
            DataTable dtClaim = GetClaimData(dh, sqlWithParameters);
            processedMsg = new StringBuilder("No. of Claims retrieved : ").Append(dtClaim.Rows.Count);
            log.Info(processedMsg);
            Console.WriteLine(processedMsg);
            #endregion get claim data

            int prevProviderId = 0;
            int currentProviderId = 0;
            string currentProviderTaxId = null;
            Invoice invoice = null;

            List<Invoice> invoices =new List<Invoice> ();

            foreach (DataRow drClaim in dtClaim.Rows)
            {
               
                currentProviderId = Helper.GetIntValue(drClaim, CoreConstants.DBCOLUMN_BILLING_PROVIDER_ID);
                currentProviderTaxId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_ID);

                if (invoice==null || currentProviderId != prevProviderId)
                {
                    invoice = new Invoice();
                    invoices.Add(invoice);
                    invoice.PayerId = payer.PayerId;
                    invoice.MerchantCode = currentProviderTaxId;
                    invoice.InvoiceDate = DateTime.Today;
                    invoice.Status = ClaimConstants.CLAIM_P2PSTATUS_PENDING;
                    invoice.ProviderId = currentProviderId;
                    prevProviderId = currentProviderId;
                }

                int claimId = Helper.GetIntValue(drClaim, CoreConstants.DBCOLUMN_ID);
                double amt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_APPROVED_BY_TPA);
                invoice.TotalAmt = invoice.TotalAmt + amt;

                InvoiceLine currInvoiceLine = new InvoiceLine();
                currInvoiceLine.TPAId=tpaId;
                currInvoiceLine.Amt=amt;
                currInvoiceLine.ClaimId = claimId;
                invoice.AddInvoiceLine(currInvoiceLine);
            }

            processedMsg = new StringBuilder("No. of in-memory Invoices generated: ").Append(invoices.Count);
            log.Info(processedMsg);
            Console.WriteLine(processedMsg);

            PopulateInvoices(dh, invoices);

            return status;


        }

        
        private void PopulateInvoices(IDataHandler dh, List<Invoice> invoices)
        {
            int updatedRecordCount = 0;
            StringBuilder processedMsg = null;
            List<int> claimIds = null;

            


            foreach (Invoice invoice in invoices)
            {
                using (SqlConnection sqlConnection = dh.GetNewConnection())
                {
                    SqlTransaction transaction = dh.BeginNewTransactionForConnection(sqlConnection);

                    try
                    {
                        SqlWithParameters sqlWithParameters = SQLSource.GenInsertInvoiceSql(invoice);
                       

                        invoice.InvoiceId = dh.InsertRowAndReturnID(sqlWithParameters, sqlConnection, transaction);
                        int invoiceLineCount = 0;
                        foreach (InvoiceLine invoiceLine in invoice.InvoiceLines)
                        {
                            invoiceLine.InvoiceId = invoice.InvoiceId;

                            sqlWithParameters = SQLSource.GenInsertInvoiceLineSql(invoiceLine);
                            invoiceLine.InvoiceLineId = dh.InsertRowAndReturnID(sqlWithParameters, sqlConnection, transaction);

                            invoiceLineCount++;
                        }


                        processedMsg = new StringBuilder("Added Invoice: #").Append(invoice.InvoiceId);
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);


                        processedMsg = new StringBuilder("No. of Invoice Lines added: ").Append(invoiceLineCount);
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);


                        //Update claims with Invoice Line ID and Change claim status from CAN_BE_INVOICED to INVOICE_GENERATED
                        int claimCountUpdated = 0;
                        claimIds = new List<int>();
                        foreach (InvoiceLine invoiceLine in invoice.InvoiceLines)
                        {
                            claimIds.Add(invoiceLine.ClaimId);

                            updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateInvoiceLineIdSqlForClaim(tpaId, invoiceLine.ClaimId, invoiceLine.InvoiceLineId), sqlConnection, transaction);
                            claimCountUpdated = claimCountUpdated + updatedRecordCount;
                        }

                        processedMsg = new StringBuilder("No. of Claims updated with Invoice Line ID for this Invoice and Status set to ").Append(ClaimConstants.CLAIM_P2PSTATUS_INVOICE_GENERATED).Append(": ").Append(claimCountUpdated);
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

                        processedMsg = new StringBuilder("Rolled back complete");
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg.ToString());

                        throw;
                    }

                }
            }

        }


        protected SqlWithParameters GetSelectSql()
        {
            return SQLSource.GenSelectSqlForClaimsForInvoicing(tpaId);
        }


        private static DataTable GetClaimData(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtClaims = dh.GetDataTable(sqlWithParameters);
            return dtClaims;
        }
                

        public override void InitFromConfig()
        {
            this.tpaId = this.LifeCycle.TPAId;
        }
    }


    

    

    

}