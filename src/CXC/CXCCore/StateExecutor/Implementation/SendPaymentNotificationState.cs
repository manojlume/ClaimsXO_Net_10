using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCFileWriter;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;

using Constants = CXCDataAccess.Constants;
using CXCCore.Model;
using CXCCore.Utility.CustomException;

namespace CXCCore.StateExecutor.Implementation
{
    public class SendPaymentNotificationState : LifeCycleStateExecutor
    {

        protected static readonly ILog log = LogManager.GetLogger(typeof(SendPaymentNotificationState));
        protected string tpaId = null;
        protected string state = null;
        protected string userId = null;
        protected string password = null;

        protected string carrierId = null;
        protected string ein = null;

        bool notifyTPAViaEmail = false;
        bool notifyProviderViaFax = true;
        bool sendEDI835ToProvider = false;
        string subjectPrefix;

        public override void InitFromConfig()
        {
            this.tpaId = this.LifeCycle.TPAId;
            this.state = this.LifeCycle.State;

            this.carrierId = this.LifeCycle.CarrierId;
            this.ein = this.LifeCycle.EIN;

            string emailFlagStr = ParamReader.GetStateParamValue(tpaId, carrierId, state, CoreConstants.CONFIG_PARAM_SEND_EMAIL_TO_TPA);
            if (!String.IsNullOrEmpty(emailFlagStr))
            {
                notifyTPAViaEmail = Convert.ToBoolean(emailFlagStr);
            }


            string sendEDI835ToProviderStr = ParamReader.GetStateParamValue(tpaId, carrierId, state, "SEND_EDI835_TO_PROVIDER"); //TODO: removed hardcode literal
            if (!String.IsNullOrEmpty(sendEDI835ToProviderStr))
            {
                sendEDI835ToProvider = Convert.ToBoolean(sendEDI835ToProviderStr);
            }



            string faxFlagStr = ParamReader.GetStateParamValue(tpaId, carrierId, state, CoreConstants.CONFIG_PARAM_SEND_FAX_TO_PROVIDER);
            if (!String.IsNullOrEmpty(faxFlagStr))
            {
                notifyProviderViaFax = Convert.ToBoolean(faxFlagStr);
            }

            subjectPrefix = Helper.GetEmailSubjectPrefix();

        }


        protected override int Run()
        {
            int status = 0;
            IDataHandler dh = DataHandler.Instance;
            StringBuilder processedMsg = null;


            #region get tpa data
            CXCCore.Utility.Payer payer = ClaimHelper.GetPayer(dh, tpaId);
            #endregion get tpa data




            #region get invoice data
            SqlWithParameters sqlWithParameters = GetPendingPaymentsSelectSql();
            DataTable dtPayment = GetData(dh, sqlWithParameters);
            processedMsg = new StringBuilder("No. of Payments retrieved : ").Append(dtPayment.Rows.Count);
            log.Info(processedMsg);
            Console.WriteLine(processedMsg);
            #endregion get invoice data

            SendNotificationForAllPayments(dh, payer, dtPayment);

            return status;

        }


        protected virtual IList<ClaimInfo> GetClaimInfoList(DataTable dtClaim)
        {
            return null;
        }


        protected virtual DataTable GetClaimDetails(IDataHandler dh, int paymentId)
        {
            #region get claims data
            SqlWithParameters sqlWithParameters = SQLSource.GenSelectClaimsSqlForPayment(tpaId, paymentId);
            DataTable dtClaim = GetData(dh, sqlWithParameters);
            #endregion get claims data

            return dtClaim;
        }


        protected virtual string GenerateClaimDetailsHtmlTable(DataTable dtClaim)
        {
            StringBuilder htmlStr = new StringBuilder();

            #region Claim Details
            htmlStr.Append("<table class='rotate90' style='border:1px solid black;' >"); //Add class='rotate90' if table is to be printed in landscape format
            htmlStr.Append("<tr height='15'><td width='150'><b>Participant Name</b></td><td width='150'><b>Patient Name</b></td><td width='180'><b>EOB Number</b></td><td width='100'><b>Date of Service</b></td><td width='80'><b>Claim Amount</b></td><td width='80'><b>Payment Amount</b></td></tr>");

            foreach (DataRow drClaim in dtClaim.Rows)
            {
                string participantFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME);
                string participantLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME);
                StringBuilder participantNameStr = new StringBuilder("");
                if (!String.IsNullOrEmpty(participantFirstName))
                {
                    participantNameStr.Append(participantFirstName);
                }
                if (!String.IsNullOrEmpty(participantLastName))
                {
                    participantNameStr.Append(" ").Append(participantLastName);
                }
                string participantName = participantNameStr.ToString().Trim();

                string patientFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME);
                string patientLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_LAST_NAME);
                StringBuilder patientNameStr = new StringBuilder("");
                if (!String.IsNullOrEmpty(patientFirstName))
                {
                    patientNameStr.Append(patientFirstName);
                }
                if (!String.IsNullOrEmpty(patientLastName))
                {
                    patientNameStr.Append(" ").Append(patientLastName);
                }
                string patientName = patientNameStr.ToString().Trim();

                string eobNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EOB_NUMBER);

                string totalClaimAmt = String.Format("{0:C}", Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_SUBMITTED));
                string tpaApprovedAmt = String.Format("{0:C}", Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_APPROVED_BY_TPA));

                DateTime serviceDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);

                htmlStr.Append("<tr height='25'><td>").Append(participantName).Append("</td><td>").Append(patientName).Append("</td><td>").Append(eobNumber).Append("</td><td>").Append(serviceDate.ToShortDateString()).Append("</td><td>").Append(totalClaimAmt).Append("</td><td>").Append(tpaApprovedAmt).Append("</td></tr>");
            }
            htmlStr.Append("</table>");
            #endregion Claim Details

            return htmlStr.ToString();


        }
        

        protected virtual string DetermineOutputFileName(int paymentId, int invoiceId)
        {
            string targetFileNameTemplate = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_FILE_NAME);
            targetFileNameTemplate = targetFileNameTemplate.Replace("PAYMENTID", paymentId.ToString());
            targetFileNameTemplate = targetFileNameTemplate.Replace("INVOICEID", invoiceId.ToString());

            string targetFileName = Helper.DetermineOutputFileName(targetFileNameTemplate, tpaId, state);
            return targetFileName;
        }

        
        protected SqlWithParameters GetPendingPaymentsSelectSql()
        {
            return SQLSource.GenSelectSqlForPendingPayments(tpaId, ein);
        }


        protected virtual string GetRecipientContactAddressHtml(CXCCore.Utility.Payer payer, DataRow drPayment, DataTable dtClaim)
        {
            string providerName = GetProviderName(drPayment);
            StringBuilder htmlStr = new StringBuilder();

            #region Recipient Address
            htmlStr.Append("<div id='RecipientAddress'>");
            htmlStr.Append(providerName).Append("<br/>");
            htmlStr.Append(Helper.GetStringValue(dtClaim.Rows[0], CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1)).Append("<br/>");
            string providerAddress2 = Helper.GetStringValue(dtClaim.Rows[0], CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2);
            if (!String.IsNullOrEmpty(providerAddress2))
            {
                htmlStr.Append(providerAddress2).Append("<br/>");
            }
            htmlStr.Append(Helper.GetStringValue(dtClaim.Rows[0], CoreConstants.DBCOLUMN_PROVIDER_CITY)).Append(" ");
            htmlStr.Append(Helper.GetStringValue(dtClaim.Rows[0], CoreConstants.DBCOLUMN_PROVIDER_STATE)).Append(" ").Append(Helper.GetStringValue(dtClaim.Rows[0], CoreConstants.DBCOLUMN_PROVIDER_ZIP)).Append("<br/>");
            htmlStr.Append("</div>");
            #endregion Recipient Address

            return htmlStr.ToString();
        }


        protected static DataTable GetData(IDataHandler dh, SqlWithParameters sqlWithParameters)
        {
            DataTable dtData = dh.GetDataTable(sqlWithParameters);
            return dtData;
        }


        private void GenerateEDI835File(IDataHandler dh, CXCCore.Utility.Payer payer, DataRow drPayment, string outputFileNameWithPath)
        {

            
            int paymentId = Helper.GetIntValue(drPayment, CoreConstants.DBCOLUMN_PAYMENT_ID);
            string providerName = GetProviderName(drPayment);



            PaymentAdvice paymentAdvice = new PaymentAdvice();

            paymentAdvice.TPAInfo = new TPAInfo();
            paymentAdvice.TPAInfo.TPACode = payer.TPAId;
            paymentAdvice.TPAInfo.Name = payer.Name;
            paymentAdvice.TPAInfo.Address1 = payer.Address1;
            paymentAdvice.TPAInfo.CityName = payer.City;
            paymentAdvice.TPAInfo.StateCode = payer.State;
            paymentAdvice.TPAInfo.PostalCode = payer.Zip;

            paymentAdvice.ProviderInfo = new ProviderInfo();

            paymentAdvice.ProviderInfo.ProviderCode = "LRGH"; //TODO
            paymentAdvice.ProviderInfo.Name = providerName;
            paymentAdvice.ProviderInfo.TaxId = Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_PROVIDER_TAX_ID);
            paymentAdvice.ProviderInfo.Address1 = Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_ADDRESS_1);
            paymentAdvice.ProviderInfo.CityName = Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_CITY);
            paymentAdvice.ProviderInfo.StateCode = Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_STATE);
            paymentAdvice.ProviderInfo.PostalCode = Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_ZIP);


            paymentAdvice.PaymentInfo = new PaymentInfo();
            paymentAdvice.PaymentInfo.PaymentId = paymentId; //TransactionSetControlNumber
            paymentAdvice.PaymentInfo.AccountType = "01"; //TODO
            paymentAdvice.PaymentInfo.VirtualCardNumber = Helper.Decrypt(Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_CARD_NUMBER));

            DataTable dtClaim = GetClaimDetails(dh, paymentId);
            paymentAdvice.ClaimsInfo = GetClaimInfoList(dtClaim);


            FileWriter.Write(CXCFileWriter.Constants.FILE_FORMAT_EDI_835, outputFileNameWithPath, paymentAdvice);


        }

             
        protected virtual string DetermineEDI835FileName(int paymentId)
        {
            string targetFileNameTemplate = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), CoreConstants.CONFIG_PARAM_EDI835_FILE_NAME);
            targetFileNameTemplate = targetFileNameTemplate.Replace("PAYMENTID", paymentId.ToString());
            
            string targetFileName = Helper.DetermineOutputFileName(targetFileNameTemplate, tpaId, state);
            return targetFileName;
        }


        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times", Justification = "These 2 are Microsoft provided classes and their Dispose method can safely be called multiple times (without throwing an exception)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeSmell.Critical", "S3966:Objects should not be disposed more than once", Justification = "These 3 are Microsoft provided classes and their Dispose method can safely be called multiple times (without throwing an exception)")]
        private void SendNotificationForAllPayments(IDataHandler dh, CXCCore.Utility.Payer payer, DataTable dtPayment)
        {
            StringBuilder processedMsg = null;

            foreach (DataRow drPayment in dtPayment.Rows)
            {
                int paymentId = Helper.GetIntValue(drPayment, CoreConstants.DBCOLUMN_PAYMENT_ID);
                processedMsg = new StringBuilder("Preparing to notify for Payment#: ").Append(paymentId.ToString()).Append("...");
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);

                string providerNotificationHtmlStr = GenerateProviderNotificationHtml(dh, payer, drPayment);
                processedMsg = new StringBuilder("Generated notification html string ");
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);

                int invoiceId = Helper.GetIntValue(drPayment, CoreConstants.DBCOLUMN_INVOICE_ID);
                string targetName = DetermineOutputFileName(paymentId, invoiceId);
                string targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
                string outputFileNameWithPath = System.IO.Path.Combine(targetFolder, targetName);

                using (FileStream fs = new FileStream(outputFileNameWithPath, FileMode.Create)) //NOSONAR
                {
                    using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8)) //NOSONAR
                    {
                        w.WriteLine(providerNotificationHtmlStr);
                        w.Close();
                    }
                }
                processedMsg = new StringBuilder("Saved notification html to a document");
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);


                string providerName = GetProviderName(drPayment);

                if (notifyTPAViaEmail)
                {
                    SendEmailNotification(paymentId, providerName, outputFileNameWithPath);
                }


                //if (notifyProviderViaFax)
                //{
                //    long faxResultCode = SendFax(dh, drPayment, providerNotificationHtmlStr);

                //    if (faxResultCode <= 0)
                //    {
                //        processedMsg = new StringBuilder(CoreConstants.MSG_ERROR_FAXING).Append(". Error Code: ").Append(faxResultCode).Append(" for Payment#: ").Append(paymentId);
                //        log.Error(processedMsg);
                //        Console.WriteLine(processedMsg);
                //        throw new CXCException(new CXCExceptionContext { Comment = processedMsg.ToString() });
                //    }
                //}


                if (sendEDI835ToProvider)
                {
                    targetName = DetermineEDI835FileName(paymentId);
                    targetFolder = Helper.GetLifeCycleExitFolder(this.LifeCycle, Helper.FolderType.STAGING);
                    outputFileNameWithPath = System.IO.Path.Combine(targetFolder, targetName);


                    GenerateEDI835File(dh, payer, drPayment, outputFileNameWithPath);
                    processedMsg = new StringBuilder("Generated EDI 835 file ").Append(outputFileNameWithPath);
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);

                }

                //update Payment status to Provider Notified
                dh.UpdateData(SQLSource.GenUpdateStatusSqlForPayment(paymentId, ClaimConstants.CLAIM_P2PSTATUS_PROVIDER_NOTIFIED, ClaimConstants.CLAIM_P2PSTATUS_PENDING));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_P2PSTATUS_PROVIDER_NOTIFIED).Append(" for Payment#: ").Append(paymentId);
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);

            }



        }


        private string GenerateProviderNotificationHtml(IDataHandler dh, CXCCore.Utility.Payer payer, DataRow drPayment)
        {

            int paymentId = Helper.GetIntValue(drPayment, CoreConstants.DBCOLUMN_PAYMENT_ID);

            DataTable dtClaim = GetClaimDetails(dh, paymentId);

            string htmlStr = GenerateMessageAsHtml(payer, drPayment, dtClaim);

            return htmlStr;
        }


        //private long SendFax(IDataHandler dh, DataRow drPayment, string providerNotificationHtml)
        //{
        //    StringBuilder processedMsg = null;
        //    int paymentId = Helper.GetIntValue(drPayment, CoreConstants.DBCOLUMN_PAYMENT_ID);


        //    byte[] bytes = new byte[providerNotificationHtml.Length * sizeof(char)];
        //    System.Buffer.BlockCopy(providerNotificationHtml.ToCharArray(), 0, bytes, 0, bytes.Length);


        //    long faxResultCode = 0;
        //    StringBuilder faxnumber = new StringBuilder("001").Append(Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_FAX_NUMBER));
        //    DateTime dateTimeFaxSent = DateTime.Now;

        //    #region send Fax
        //    processedMsg = new StringBuilder("Sending Fax");
        //    log.Info(processedMsg);
        //    Console.WriteLine(processedMsg);
        //    IFaxer faxer = Faxer.Instance;
        //    faxResultCode = faxer.SendFax(faxnumber.ToString(), bytes, "html");
        //    processedMsg = new StringBuilder("Sent Fax");
        //    log.Info(processedMsg);
        //    Console.WriteLine(processedMsg);
        //    #endregion send Fax


        //    processedMsg = new StringBuilder("Fax ").Append(" Result# ").Append(faxResultCode.ToString());
        //    log.Info(processedMsg);
        //    Console.WriteLine(processedMsg);

        //    if (faxResultCode > 0)
        //    {
        //        PopulateFax(dh, paymentId, "InterFax", dateTimeFaxSent, faxResultCode.ToString(), ClaimConstants.CLAIM_P2PSTATUS_PENDING);
        //    }
        //    else
        //    {
        //        PopulateFax(dh, paymentId, "InterFax", dateTimeFaxSent, faxResultCode.ToString(), ClaimConstants.CLAIM_P2PSTATUS_ERROR);
        //    }


        //    return faxResultCode;
        //}


        private string GenerateMessageAsHtml(CXCCore.Utility.Payer payer, DataRow drPayment, DataTable dtClaim)
        {
            string currentDateStr = String.Format("{0:MMMM dd, yyyy}", DateTime.Today);

            int paymentId = Helper.GetIntValue(drPayment, CoreConstants.DBCOLUMN_PAYMENT_ID);

            string header = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_SEND_PAYMENT_NOTIFICATION, CoreConstants.CONFIG_PARAM_NOTIFICATION_HEADER);
            string tpaLogoUrl = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_SEND_PAYMENT_NOTIFICATION, CoreConstants.CONFIG_PARAM_TPA_LOGO_URL);
            string tpaLogoWidth = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_SEND_PAYMENT_NOTIFICATION, CoreConstants.CONFIG_PARAM_TPA_LOGO_WIDTH);
            string tpaLogoHeight = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_STATE_SEND_PAYMENT_NOTIFICATION, CoreConstants.CONFIG_PARAM_TPA_LOGO_HEIGHT);


            DateTime cardIssuedDate = Convert.ToDateTime(drPayment[CoreConstants.DBCOLUMN_CARD_ISSUED_DATE]);
            DateTime expirationDate = Convert.ToDateTime(drPayment[CoreConstants.DBCOLUMN_CARD_EXPIRATION_DATE]);

            string template = System.IO.File.ReadAllText("templates\\PostalMethods_DoubleWindow_Template5.txt");

            StringBuilder letter1 = new StringBuilder("<p>To Whom It May Concern:</p>");
            letter1.Append("<p>Enclosed you will find a virtual card payment for services provided to the referenced patient. ").Append(payer.Name).Append(" is an employee-benefits third party administration company and payment is being made on behalf of an employer's Health Reimbursement Arrangement (HRA).</p>");

            StringBuilder letter2 = new StringBuilder("");
            letter2.Append("<p>Please process this card number as you would any other credit card transaction.</p>");


            StringBuilder letter3 = new StringBuilder("");
            letter3.Append("<p>If you have any questions at all, please call and ask for an Accounting Team member at ").Append(payer.Name).Append(" and reference that you are calling regarding a virtual card payment.</p>");

            letter3.Append("<p>Thank you,");
            letter3.Append("<br/>").Append(payer.Name).Append("</p>");

            #region Addresses
            StringBuilder htmlStr = new StringBuilder(template).Append("<body><div id='Addresses'>");

            #region Return Address
            htmlStr.Append("<div id='ReturnAddress'>");
            htmlStr.Append("</div>");
            #endregion Return Address


            #region Company Logo
            htmlStr.Append("<div id='CompanyLogo'><img src='").Append(tpaLogoUrl).Append("' alt='").Append(tpaId).Append("' ");
            if (!String.IsNullOrEmpty(tpaLogoWidth))
            {
                htmlStr.Append("width='").Append(tpaLogoWidth).Append("' ");
            }
            if (!String.IsNullOrEmpty(tpaLogoHeight))
            {
                htmlStr.Append("height='").Append(tpaLogoHeight).Append("' ");
            }
            htmlStr.Append("/></div>");
            #endregion Company Logo


            htmlStr.Append(GetRecipientContactAddressHtml(payer, drPayment, dtClaim));
            

            #region Right Side Content
            htmlStr.Append("<div id='RightSideContent'>");
            htmlStr.Append("<span style='text-align:right'>");
            htmlStr.Append("</span>");
            htmlStr.Append("</div>");
            #endregion Right Side Content


            htmlStr.Append("<hr/>");

            htmlStr.Append("</div>");
            #endregion Addresses


            #region Body Content
            htmlStr.Append("<div id='BodyContent'>");

            #region Header
            htmlStr.Append("<span style='text-align:center'>");
            htmlStr.Append("<h2>").Append(header).Append("</h2>");
            htmlStr.Append("</span>");
            #endregion Header

            htmlStr.Append("<em>Date: ").Append(currentDateStr).Append("</em>");

            htmlStr.Append(letter1);

            htmlStr.Append(letter2.ToString());

            htmlStr.Append("<hr/>");

            #region Card Details
            htmlStr.Append("<table  border='0' >");
            htmlStr.Append("<tr height='25'><td width='140'><b>Card Number</b></td><td width='180'><b>").Append(Helper.Decrypt(Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_CARD_NUMBER))).Append("</b></td></tr>");
            htmlStr.Append("<tr height='25'><td width='140'><b>Security Code</b></td><td width='180'><b>").Append(Helper.Decrypt(Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_CARD_SECURITY_CODE))).Append("</b></td></tr>");
            htmlStr.Append("<tr height='25'><td width='140'>Card Issued Date</td><td width='180'>").Append(cardIssuedDate.ToShortDateString()).Append("</td></tr>");
            htmlStr.Append("<tr height='25'><td width='140'>Expiration Date</td><td width='180'>").Append(expirationDate.ToShortDateString()).Append("</td></tr>");
            htmlStr.Append("<tr height='25'><td width='140'><b>Amount</b></td><td width='180'><b>").Append(String.Format("{0:C}", Helper.GetDoubleValue(drPayment, CoreConstants.DBCOLUMN_PAYMENT_AMOUNT))).Append("</b></td></tr>");
            htmlStr.Append("<tr height='25'><td width='140'>Reference Number</td><td width='180'> ").Append(paymentId).Append("</td></tr>");
            htmlStr.Append("<tr height='25'><td width='140'>Provider Tax ID</td><td width='180'>").Append(Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_PROVIDER_TAX_ID)).Append("</td></tr>");
            htmlStr.Append("</table>");
            #endregion Card Details

            htmlStr.Append("<hr/>");
            htmlStr.Append(letter3.ToString());

            #region Footer
            htmlStr.Append("<div class='footer'>");
            htmlStr.Append("<span style='font-size: 11pt; text-align:center'>");
            htmlStr.Append("Client-centered Solutions");
            htmlStr.Append("</span>");

            htmlStr.Append("<br/>");

            htmlStr.Append("<span style='text-align:center'>");
            htmlStr.Append(payer.Address1).Append("*");
            if (!String.IsNullOrEmpty(payer.Address2))
            {
                htmlStr.Append(payer.Address2).Append("*");
            }
            htmlStr.Append(payer.City).Append("*");
            htmlStr.Append(payer.State).Append(" ").Append(payer.Zip).Append("*");
            htmlStr.Append("Tel: ").Append(payer.PhoneNumber).Append("*");
            htmlStr.Append("Fax: ").Append(payer.FaxNumber);
            htmlStr.Append("</span>");

            htmlStr.Append("<br/>");

            htmlStr.Append("<span style='text-align:center'>");
            htmlStr.Append("Email: ").Append(payer.EmailId).Append("*");
            htmlStr.Append(payer.WebUrl);
            htmlStr.Append("</span>");

            htmlStr.Append("</div>");
            #endregion Footer


            htmlStr.Append("<div class='PageBreak'>&nbsp;</div>");

            #region Claim Details
            htmlStr.Append(GenerateClaimDetailsHtmlTable(dtClaim));
            #endregion Claim Details




            htmlStr.Append("</div></body>");
            #endregion Body Content




            htmlStr.Append("</html>");
            return htmlStr.ToString();
        }


        private void PopulateFax(IDataHandler dh, int paymentId, string faxServerName, DateTime dateTimeFaxSent, string transactionId, string status)
        {

            Fax fax = new Fax();
            fax.PaymentId = paymentId;
            fax.FaxServerName = faxServerName;
            fax.Date = dateTimeFaxSent;
            fax.TransactionId = transactionId;
            fax.Status = status;

            SqlWithParameters sqlWithParameters = SQLSource.GenInsertFaxSql(fax);
            dh.InsertRowAndReturnID(sqlWithParameters);
            StringBuilder processedMsg = new StringBuilder("Sent Fax for Payment#: ").Append(paymentId.ToString());
            log.Info(processedMsg);
            Console.WriteLine(processedMsg);
        }


        private void SendEmailNotification(int paymentId, string providerName, string attachmentFileNameWithPath)
        {

            StringBuilder emailContent = new StringBuilder("Please find attached the fax document pertaining to Payment ").Append(paymentId).Append(" to Provider ").Append(providerName);
            try
            {
                ISet<string> toAddresses = ParamReader.GetStateParamValues(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_EMAIL), CoreConstants.CONFIG_PARAM_TO_ADDR);
                string ccAddress = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_EMAIL), CoreConstants.CONFIG_PARAM_CC_ADDR, false);
                string bccAddress = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_EMAIL), CoreConstants.CONFIG_PARAM_BCC_ADDR, false);

                IEmail email = new Email();

                string subject = ParamReader.GetStateParamValue(tpaId, null, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_EMAIL), CoreConstants.CONFIG_PARAM_SUBJECT);
                if (!String.IsNullOrEmpty(subjectPrefix))
                {
                    subject = new StringBuilder(subjectPrefix).Append(": ").Append(" ").Append(subject).ToString();
                }


                email.subject(subject);
                email.body(emailContent.ToString());

                email.recipients(toAddresses);
                if (!String.IsNullOrEmpty(ccAddress))
                {
                    email.cc(ccAddress);
                }
                if (!String.IsNullOrEmpty(bccAddress))
                {
                    email.bcc(bccAddress);
                }
                email.attach(attachmentFileNameWithPath);
                email.send();
                StringBuilder processedMsg = new StringBuilder("Sent Email notification");
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);

            }
            catch (Exception ex)
            {
                StringBuilder errorMsg = new StringBuilder("Error sending email notification for Provider Payment : ").Append(attachmentFileNameWithPath).Append("\n").Append(ex.StackTrace);
                Console.WriteLine(errorMsg.ToString());
                log.Error(errorMsg.ToString());
            }

        }


        private string GetProviderName(DataRow drPayment)
        {
            string providerFirstName = Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_FIRST_NAME);
            string providerLastName = Helper.GetStringValue(drPayment, CoreConstants.DBCOLUMN_LAST_NAME);
            StringBuilder providerName = new StringBuilder("");
            if (!String.IsNullOrEmpty(providerFirstName))
            {
                providerName.Append(providerFirstName);
            }
            if (!String.IsNullOrEmpty(providerLastName))
            {
                providerName.Append(" ").Append(providerLastName);
            }
            return providerName.ToString();
        }


       
    }
}