using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCNotifier.Source.Implementation;
using CXCNotifier.Source.Interface;
using log4net;
using CXCCore.Utility.CustomException;



namespace CXCCore.StateExecutor.Implementation
{
    public class AuditState : LifeCycleStateExecutor
    {
        IDataHandler dh = DataHandler.Instance;

        protected static readonly ILog log = LogManager.GetLogger(typeof(AuditState));

        public static readonly string STR_RECEIPTS = "Receipts";
        public static readonly string STR_DISPOSITION = "Disposition";
        public static readonly string STR_TOTAL_DISPOSITION = "Total Disposition";
        public static readonly string STR_FILTERED_OUT = "Filtered Out";
        public static readonly string STR_NUMBERS_MATCH = "Numbers Match";
        public static readonly string STR_NUMBERS_DO_NOT_MATCH = "Numbers Do Not Match";
        public static readonly string STR_TOTAL = "Total";
        public static readonly string STR_AUTO = "Auto";
        public static readonly string STR_MANUAL = "Manual";
        public static readonly string STR_CANCELLED = "Cancelled";
        public static readonly string STR_GENERATED = "Generated";
        public static readonly string STR_CARRIER_FEEDS_PROCESSED = "Carrier Feeds Processed";
        public static readonly string STR_CXC_GENERATED_FILES_FOR_AUTOMATED_CLAIMS = "CXC Generated Files For Automated Claims";
        public static readonly string STR_FILE_NAME = "File Name";
        public static readonly string STR_ROW_COUNT = "Rows";
        public static readonly string STR_TOTAL_AMOUNT = "Amount";
        public static readonly string STR_ERROR = "Error";


        public static readonly string STR_TOTAL_PATIENT_RESPONSIBILITY = "TotalPatientLiability";

        public static readonly string STR_TPA = "TPA";
        public static readonly string STR_CXC = "CXC";

        protected string state = null;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;
        private DateTime auditReportDate = DateTime.Today;


        private ISet<string> toAddresses = null;
        private string ccAddress = null;
        private string bccAddress = null;
        protected string dateColumnName = CoreConstants.DBCOLUMN_CROSSOVER_DATE;
        private string lifecycleForPushingAutomatedFiles = null;
        

        private string subject = null;
        private string subjectPrefix;
        private bool listCarrierFeeds = false;
        private bool sendEmailEvenIfNoClaimsAreProcessed = true;
        private bool putOutputsOnHoldOnMismatch = true;

        private bool numbersMatch = false;





        protected override int Run()
        {
            int emailSendStatus = 0;
            string state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }


                StringBuilder contextStr = new StringBuilder(tpaId);
                if (!String.IsNullOrEmpty(carrierId))
                {
                    contextStr.Append(" ").Append(carrierId);
                }

                if (!String.IsNullOrEmpty(serviceType))
                {
                    contextStr.Append(" ").Append(Helper.GetServiceTypeDesc(serviceType));
                }



                string emailContent = GetEmailBody(tpaId);
                if (!String.IsNullOrEmpty(emailContent))
                {
                    
                    string auditReportDateStr = auditReportDate.ToString(CoreConstants.DATE_FORMAT_MONTH_FIRST_WITH_HYPHEN);
                    
                    subject = subject.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId);
                    subject = subject.Replace(CoreConstants.PLACEHOLDER_AUDIT_REPORT_DATE, auditReportDateStr);

                    StringBuilder subjectStr = new StringBuilder();

                    IEmail email = new Email();
                    if (numbersMatch)
                    {
                        subjectStr.Append(subject);

                        if (!String.IsNullOrEmpty(subjectPrefix))
                        {
                            subjectStr.Insert(0, subjectPrefix + ": ");
                        }

                        subjectStr.Append(": ").Append(STR_NUMBERS_MATCH);
                    }
                    else
                    {
                        subjectStr.Append(STR_ERROR).Append(" - ").Append(subject);

                        if (!String.IsNullOrEmpty(subjectPrefix))
                        {
                            subjectStr.Insert(0, subjectPrefix + ": ");

                        }

                        if (putOutputsOnHoldOnMismatch)
                        {
                            Helper.MoveGeneratedFilesToSubFolder(dh, tpaId, lifecycleForPushingAutomatedFiles);
                        }
                        

                        subjectStr.Append(": ").Append(STR_NUMBERS_DO_NOT_MATCH);
                    }

                    email.subject(subjectStr.ToString());
                    email.bodyHtml = true;
                    email.body(emailContent);

                    log.Info("Email Subject: " + subjectStr.ToString());
                    log.Info("Email Body: " + emailContent.ToString());


                    email.recipients(toAddresses);
                    if (!String.IsNullOrEmpty(ccAddress))
                    {
                        email.cc(ccAddress);
                    }
                    if (!String.IsNullOrEmpty(bccAddress))
                    {
                        email.bcc(bccAddress);
                    }

                    email.send();
                }
                else
                {
                    msg = new StringBuilder("No ").Append(contextStr).Append(" Claims were processed today");
                    log.Info(msg);
                    Console.WriteLine(msg);
                }

            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                emailSendStatus = -1;
            }

            return emailSendStatus;
        }

        
        public override void InitFromConfig()
        {

            /*
               <CXCAUDIT>
                  <SUBJECT/>
                  <FROM_ADDR/>
                  <TO_ADDR/>
                  <CC_ADDR/>
                  <BCC_ADDR/> 
                  <FOR_DATE/>
                  <LIST_CARRIER_FEEDS/> <!-- default: False --> 
                  <SEND_EMAIL_EVEN_IF_NO_CLAIMS_ARE_PROCESSED/>  <!-- default: True --> 
                </CXCAUDIT>
              */


            state = this.LifeCycle.State;
            tpaId = this.LifeCycle.TPAId;
            carrierId = this.LifeCycle.CarrierId;
            serviceType = this.LifeCycle.ServiceType;


            #region get Crossover Date
            string auditReportDateStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_FOR_DATE, false);
            if (!String.IsNullOrEmpty(auditReportDateStr))
            {
                auditReportDate = Convert.ToDateTime(auditReportDateStr);
            }

            #endregion get Crossover Date


            toAddresses = ParamReader.GetStateParamValues(tpaId, null, state, CoreConstants.CONFIG_PARAM_TO_ADDR);
            ccAddress = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_CC_ADDR, false);
            bccAddress = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_BCC_ADDR, false);

            string dateColumnNameParam = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_DATE_COLUMN, false);
            if (!String.IsNullOrEmpty(dateColumnNameParam))
            {
                dateColumnName = dateColumnNameParam;
            }


            subject = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_SUBJECT);
            subjectPrefix = Helper.GetEmailSubjectPrefix();


            string listCarrierFeedsStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_LIST_CARRIER_FEEDS, false);
            if (!String.IsNullOrEmpty(listCarrierFeedsStr))
            {
                listCarrierFeeds = Convert.ToBoolean(listCarrierFeedsStr);
            }

            string sendEmailEvenIfNoClaimsAreProcessedStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_SEND_EMAIL_EVEN_IF_NO_CLAIMS_ARE_PROCESSED, false);
            if (!String.IsNullOrEmpty(sendEmailEvenIfNoClaimsAreProcessedStr))
            {
                sendEmailEvenIfNoClaimsAreProcessed = Convert.ToBoolean(sendEmailEvenIfNoClaimsAreProcessedStr);
            }

            string putOutputsOnHoldOnMismatchStr = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PUT_OUTPUTS_ON_HOLD_ON_MISMATCH, false);
            if (!String.IsNullOrEmpty(putOutputsOnHoldOnMismatchStr))
            {
                putOutputsOnHoldOnMismatch = Convert.ToBoolean(putOutputsOnHoldOnMismatchStr);
            }
            lifecycleForPushingAutomatedFiles = ParamReader.GetStateParamValue(tpaId, null, state, CoreConstants.CONFIG_PARAM_LIFECYCLE_FOR_PUSHING_AUTOMATED_FILES, false);

        }



        /// <summary>
        /// Consider only those claims whose Owner is null, 
        /// or whose Owner is CXC but not Processed sucessfully (i.e. a non-aggregate claim)
        /// </summary>
        protected virtual DataTable GetCountOfAllClaims(IDataHandler dh, string tpaId, string carrierId,  DateTime auditReportDate, string serviceType=null)
        {
            DataTable dtAllClaimsCount = dh.GetDataTable(SQLSource.GetCountOfClaims(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtAllClaimsCount;
        }


        protected virtual DataTable GetCountOfAutomatedClaims(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtAutomatedClaim = dh.GetDataTable(SQLSource.GetCountOfAutomatedClaims(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtAutomatedClaim;
        }



        protected virtual DataTable GetCountOfFilteredClaims(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtFilteredClaim = dh.GetDataTable(SQLSource.GetCountOfFilteredClaims(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtFilteredClaim;
        }


        protected virtual DataTable GetCountOfManualClaims(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtManualClaim = dh.GetDataTable(SQLSource.GetCountOfManualClaims(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtManualClaim;
        }


        protected virtual DataTable GetCountOfCancelledClaims(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dataTable = dh.GetDataTable(SQLSource.GetCountOfCancelledClaims(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));

            return dataTable;
        }



        protected virtual DataTable GenTPATotalClaimAmount(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtClaimAmount = dh.GetDataTable(SQLSource.GenTPATotalClaimAmountSelectSql(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtClaimAmount;
        }


        protected virtual DataTable GenTPATotalManualClaimAmount(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtFlaggedClaimAmount = dh.GetDataTable(SQLSource.GenTPATotalManualClaimAmountSelectSql(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtFlaggedClaimAmount;
        }


        protected virtual DataTable GetCheckSumDetails(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtCheckSum = dh.GetDataTable(SQLSource.GetSelectSqlForCheckSumDetails(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtCheckSum;
        }



        protected virtual DataTable GetListOfClaimFeedsProcessed(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtClaimFeeds = dh.GetDataTable(SQLSource.GetListOfClaimFeedsProcessed(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtClaimFeeds;
        }




        /// <summary>
        /// Consider only those claims whose Owner is CXC and Processed Successfully 
        /// i.e. consider aggregate claims (aggregate claims are all processed successfully in the base product)
        /// </summary>
        protected virtual DataTable GetCountOfCXCGeneratedClaims(IDataHandler dh, string tpaId, string carrierId, DateTime auditReportDate, string serviceType = null)
        {
            DataTable dtCXCGeneratdClaim = dh.GetDataTable(SQLSource.GetCountOfGeneratedClaims(tpaId, carrierId, auditReportDate, dateColumnName, serviceType));
            return dtCXCGeneratdClaim;
        }



        private String GetEmailBody(string tpaId)
        {
            #region init 
            int countOfAutomatedClaims = 0;
            int countOfCancelledClaims = 0;
            int countOfGeneratedClaims = 0;


            DataTable dtAllClaimsCount= null;
            DataTable dataTable = null;

            #endregion init 



            #region get count of all Claims
            dtAllClaimsCount = GetCountOfAllClaims(dh, tpaId, carrierId, auditReportDate,serviceType);
            if (!sendEmailEvenIfNoClaimsAreProcessed && (dtAllClaimsCount == null || dtAllClaimsCount.Rows.Count == 0))
            {
                return null;
            }
            #endregion get count of all Claims



            #region get count of Flagged Claims not sent to TPA
            IDictionary<string, int> filteredClaimsCount = GetCountOfFilteredClaimsAsKVPair(tpaId, auditReportDate);
            #endregion get count of Flagged Claims not sent to TPA



            #region get count of Claims sent to TPA

            #region get count of Manual Claims
            IDictionary<string, int> manualClaimsCount = GetCountOfManualClaimsAsKVPair(tpaId, auditReportDate);
            #endregion get count of Manual Claims


            #region get count of Auto Claims
            dataTable = GetCountOfAutomatedClaims(dh, tpaId, carrierId, auditReportDate, serviceType);
            if (dataTable != null && dataTable.Rows.Count==1)
            {
                countOfAutomatedClaims = dataTable.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
            }
            #endregion get count of Auto Claims

            #endregion get count of Claims sent to TPA



            #region get count of CXC Claims

            #region get count of CXC Cancelled Claims
            dataTable = GetCountOfCancelledClaims(dh, tpaId, carrierId, auditReportDate, serviceType);
            if (dataTable != null && dataTable.Rows.Count==1)
            {
                countOfCancelledClaims = dataTable.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
            }
            #endregion get count of CXC Cancelled Claims


            #region get count of CXC Generated Claims
            dataTable = GetCountOfCXCGeneratedClaims(dh, tpaId, carrierId, auditReportDate, serviceType);
            if (dataTable != null && dataTable.Rows.Count == 1)
            {
                countOfGeneratedClaims = dataTable.Rows[0].Field<int>(CoreConstants.DBCOLUMN_COUNT);
            }

            #endregion get count of CXC Generated Claims

            #endregion get count of CXC Claims



            #region get TPL totals
            DataTable dtClaimAmount = GenTPATotalClaimAmount(dh, tpaId, carrierId, auditReportDate, serviceType);
            DataTable dtFlaggedClaimAmount = GenTPATotalManualClaimAmount(dh, tpaId, carrierId, auditReportDate, serviceType);
            #endregion get TPL totals


            #region get CheckSum details
            DataTable dtCheckSum = GetCheckSumDetails(dh, tpaId, carrierId, auditReportDate, serviceType);
            #endregion get CheckSum details


            #region get Claim Feed names
            DataTable dtClaimFeeds = null;
            if (listCarrierFeeds)
            {
                dtClaimFeeds= GetListOfClaimFeedsProcessed(dh, tpaId, carrierId, auditReportDate, serviceType);
            }
            #endregion get Claim Feed names


            #region generate email content
            string emailContent = GenerateEmailContent(dtAllClaimsCount, filteredClaimsCount, manualClaimsCount, countOfAutomatedClaims, countOfCancelledClaims, countOfGeneratedClaims, dtClaimAmount, dtFlaggedClaimAmount, dtCheckSum, dtClaimFeeds);

            return emailContent;
            #endregion generate email content
        }


        private IDictionary<string, int> GetCountOfFilteredClaimsAsKVPair(string tpaId, DateTime auditReportDate)
        {
            IDictionary<string, int> filteredClaimsCount = new Dictionary<string, int>();

            DataTable dtFilteredClaim = GetCountOfFilteredClaims(dh, tpaId, carrierId, auditReportDate, serviceType);

            if (dtFilteredClaim != null)
            {
                foreach (DataRow drFilteredClaim in dtFilteredClaim.Rows)
                {
                    filteredClaimsCount.Add(drFilteredClaim.Field<string>(CoreConstants.DBCOLUMN_PROCESSED), drFilteredClaim.Field<int>(CoreConstants.DBCOLUMN_COUNT));
                }
            }

            return filteredClaimsCount;
        }


        private IDictionary<string, int> GetCountOfManualClaimsAsKVPair(string tpaId, DateTime auditReportDate)
        {
            IDictionary<string, int> manualClaimsCount = new Dictionary<string, int>();
            DataTable dtManualClaim = GetCountOfManualClaims(dh, tpaId, carrierId, auditReportDate, serviceType);


            if (dtManualClaim != null)
            {
                foreach (DataRow drManualClaim in dtManualClaim.Rows)
                {
                    manualClaimsCount.Add(drManualClaim.Field<string>(CoreConstants.DBCOLUMN_PROCESSED), drManualClaim.Field<int>(CoreConstants.DBCOLUMN_COUNT));
                }
            }
            return manualClaimsCount;
        }


        protected static string GenerateHtmlRow(string column1,  string column2,  string column3,bool isRowBold=false, bool addHtmlColumnOnlyIfValueIsNotEmpty=false)
        {
            StringBuilder htmlRow = new StringBuilder("<tr>");

            #region 1st column
            if (String.IsNullOrEmpty(column1))
            {
                if (!addHtmlColumnOnlyIfValueIsNotEmpty)
                {
                    htmlRow.Append("<td/>");
                }
            }
            else
            {
                htmlRow.Append("<td>");
                if (isRowBold)
                {
                    htmlRow.Append("<b>");
                }
                htmlRow.Append(column1);
                if (isRowBold)
                {
                    htmlRow.Append("</b>");
                }
                htmlRow.Append("</td>"); ;
            }
            #endregion 1st column


            #region 2nd column
            if (String.IsNullOrEmpty(column2))
            {
                if (!addHtmlColumnOnlyIfValueIsNotEmpty)
                {
                    htmlRow.Append("<td/>");
                }
            }
            else
            {
                htmlRow.Append("<td>");
                if (isRowBold)
                {
                    htmlRow.Append("<b>");
                }
                htmlRow.Append(column2);
                if (isRowBold)
                {
                    htmlRow.Append("</b>");
                }
                htmlRow.Append("</td>");
            }
            #endregion 2nd column


            #region 3rd column
            if (String.IsNullOrEmpty(column3))
            {
                if (!addHtmlColumnOnlyIfValueIsNotEmpty)
                {
                    htmlRow.Append("<td/>");
                }
            }
            else
            {
                htmlRow.Append("<td align='right'>");
                if (isRowBold)
                {
                    htmlRow.Append("<b>");
                }
                htmlRow.Append(column3);
                if (isRowBold)
                {
                    htmlRow.Append("</b>");
                }
                htmlRow.Append("</td>");
            }
            #endregion 3rd column

            htmlRow.Append("</tr>");
            return htmlRow.ToString();
        }





        private string GenerateEmailContent(DataTable dtAllClaimsCount, IDictionary<string, int> filteredClaimsCounts, IDictionary<string, int> manualClaimsCounts, int automatedClaimsCount, int cancelledClaimsCount, int generatedClaimsCount, DataTable dtClaimAmount, DataTable dtFlaggedClaimAmount, DataTable dtCheckSum, DataTable dtClaimFeeds = null)
        {
            int claimCount = 0;
            int totalAllClaimsCount = 0;
            int totalFilteredClaimsCount = 0;
            int totalTPAClaimsCount = 0;
            int totalCXCClaimsCount = 0;



            StringBuilder emailContent = new StringBuilder("<html><body>");


            emailContent.Append("<br/>");
            emailContent.Append("<br/>");

            emailContent.Append("<table  border = '1' >");

            #region all claims
            emailContent.Append(GenerateHtmlRow(STR_RECEIPTS, null, null, true));


            int countOfClaims = 0;
            string serviceType = null;
            foreach (DataRow drAllClaimsCount in dtAllClaimsCount.Rows)
            {

                countOfClaims = drAllClaimsCount.Field<int>(CoreConstants.DBCOLUMN_COUNT);
                if (countOfClaims > 0)
                {
                    serviceType = drAllClaimsCount.Field<string>(CoreConstants.DBCOLUMN_SERVICE_TYPE);
                    totalAllClaimsCount = totalAllClaimsCount + countOfClaims;

                    emailContent.Append(GenerateHtmlRow(drAllClaimsCount.Field<string>(CoreConstants.DBCOLUMN_CARRIER_ID), Helper.GetServiceTypeDesc(serviceType), countOfClaims.ToString()));
                }
            }


            emailContent.Append(GenerateHtmlRow(null, STR_TOTAL, totalAllClaimsCount.ToString(), true));
            #endregion all claims

            emailContent.Append("<tr height='15'/>");
            emailContent.Append(GenerateHtmlRow(STR_DISPOSITION, null, null, true));


            #region filtered claims


            if (filteredClaimsCounts != null && filteredClaimsCounts.Count > 0)
            {
                emailContent.Append("<tr/>");

                claimCount = 0;
                string column1=STR_FILTERED_OUT;
                foreach (string key in filteredClaimsCounts.Keys)
                {
                    claimCount = filteredClaimsCounts[key];
                    totalFilteredClaimsCount = totalFilteredClaimsCount + claimCount;
                    emailContent.Append(GenerateHtmlRow(column1, key, claimCount.ToString()));
                    column1 = null;
                }

                emailContent.Append(GenerateHtmlRow(null, STR_TOTAL, totalFilteredClaimsCount.ToString(), true));
            }
            #endregion filtered claims


            #region TPA Claims
            emailContent.Append("<tr height='5'/>");

            claimCount = automatedClaimsCount;
            totalTPAClaimsCount = automatedClaimsCount;
            emailContent.Append(GenerateHtmlRow(STR_TPA, STR_AUTO, claimCount.ToString()));

            claimCount = 0;
            foreach (int manualClaimsCount in manualClaimsCounts.Values)
            {
                claimCount = claimCount + manualClaimsCount;
            }
            totalTPAClaimsCount = totalTPAClaimsCount + claimCount;
            emailContent.Append(GenerateHtmlRow(null, STR_MANUAL, claimCount.ToString()));

            emailContent.Append(GenerateHtmlRow(null, STR_TOTAL, totalTPAClaimsCount.ToString(), true));



            #endregion TPA Claims


            #region CXC Claims
            emailContent.Append("<tr height='5'/>");

            claimCount = cancelledClaimsCount;
            totalCXCClaimsCount = cancelledClaimsCount;
            emailContent.Append(GenerateHtmlRow(STR_CXC, STR_CANCELLED, claimCount.ToString()));


            claimCount = generatedClaimsCount;
            totalCXCClaimsCount = totalCXCClaimsCount - claimCount;
            emailContent.Append(GenerateHtmlRow(null, STR_GENERATED, claimCount.ToString()));

            emailContent.Append(GenerateHtmlRow(null, STR_TOTAL, totalCXCClaimsCount.ToString(), true));
            #endregion CXC Claims


            emailContent.Append("<tr height='10' />");
            int totalDisposition = totalFilteredClaimsCount + totalTPAClaimsCount + totalCXCClaimsCount;
            emailContent.Append(GenerateHtmlRow(null, STR_TOTAL_DISPOSITION, totalDisposition.ToString(), true));



            #region Claim Amount Details

            double claimAmount = 0;
            emailContent.Append("<tr height='10' />");
            emailContent.Append(GenerateHtmlRow(STR_TOTAL_PATIENT_RESPONSIBILITY, null, null, true));

            double totalAmountForAutomatedClaimsInDB = 0;
            if (dtClaimAmount != null)
            {
                foreach (DataRow drClaimAmount in dtClaimAmount.Rows)
                {
                    if (drClaimAmount[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] != DBNull.Value)
                    {
                        claimAmount = Convert.ToDouble(drClaimAmount[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY]);
                        totalAmountForAutomatedClaimsInDB = totalAmountForAutomatedClaimsInDB + claimAmount;
                        serviceType = Convert.ToString(drClaimAmount[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
                        emailContent.Append(GenerateHtmlRow(STR_AUTO, Helper.GetServiceTypeDesc(serviceType), String.Format("{0:C}", claimAmount), false));
                    }

                }
            }


            if (dtFlaggedClaimAmount != null)
            {
                foreach (DataRow drFlaggedClaimAmount in dtFlaggedClaimAmount.Rows)
                {
                    if (drFlaggedClaimAmount[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] != DBNull.Value)
                    {
                        claimAmount = Convert.ToDouble(drFlaggedClaimAmount[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY]);
                        serviceType = Convert.ToString(drFlaggedClaimAmount[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
                        emailContent.Append(GenerateHtmlRow(STR_MANUAL, Helper.GetServiceTypeDesc(serviceType), String.Format("{0:C}", claimAmount), false));
                    }

                }
            }


            emailContent.Append("</table><br/>");
            #endregion Claim Amount Details


            #region add Claim Feeds
            if (listCarrierFeeds)
            {
                if (dtClaimFeeds != null && dtClaimFeeds.Rows.Count > 0)
                {

                    emailContent.Append(new StringBuilder("<br/><b>").Append(STR_CARRIER_FEEDS_PROCESSED).Append("</b>"));
                    emailContent.Append("<table  border = '1' >");

                    emailContent.Append(GenerateHtmlRow(STR_FILE_NAME, null, null, true, true));
                    foreach (DataRow drClaimFeeds in dtClaimFeeds.Rows)
                    {
                        string carrierId = Helper.GetStringValue(drClaimFeeds, CoreConstants.DBCOLUMN_CARRIER_ID);
                        string fileName = Helper.GetStringValue(drClaimFeeds, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
                        emailContent.Append(GenerateHtmlRow(carrierId,fileName,  null, false, true));
                    }
                    emailContent.Append("</table><br/>");
                }
            }
            #endregion add Claim Feeds


            #region add CheckSum Details
            double totalAmountForAutomatedClaimsInFiles = 0;
            if (dtCheckSum != null && dtCheckSum.Rows.Count > 0)
            {

                emailContent.Append(new StringBuilder("<br/><b>").Append(STR_CXC_GENERATED_FILES_FOR_AUTOMATED_CLAIMS).Append("</b>"));
                emailContent.Append("<table  border = '1' >");

                emailContent.Append(GenerateHtmlRow(STR_FILE_NAME, STR_ROW_COUNT, STR_TOTAL_AMOUNT, true));
                foreach (DataRow drCheckSum in dtCheckSum.Rows)
                {
                    string fileName = Helper.GetStringValue(drCheckSum, CoreConstants.DBCOLUMN_FILE_NAME);
                    int rowCount = Helper.GetIntValue(drCheckSum, CoreConstants.DBCOLUMN_ROW_COUNT);
                    double totalAmount = Helper.GetDoubleValue(drCheckSum, CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1);
                    totalAmountForAutomatedClaimsInFiles = totalAmountForAutomatedClaimsInFiles + totalAmount;
                    emailContent.Append(GenerateHtmlRow(fileName, rowCount.ToString(), String.Format("{0:C}", totalAmount), false));
                }
                emailContent.Append("</table>");
            }
            #endregion add CheckSum Details





            numbersMatch = false;

            numbersMatch= AppendToEmail(emailContent, auditReportDate, dateColumnName);


            emailContent.Append("</body></html>");


            if (numbersMatch==true)
            {
                numbersMatch=false;
                if (totalDisposition == totalAllClaimsCount)
                {
                    if ((dtCheckSum != null && dtCheckSum.Rows.Count > 0))
                    {
                        if (Math.Round(totalAmountForAutomatedClaimsInFiles,2) == Math.Round(totalAmountForAutomatedClaimsInDB,2))
                        {
                            numbersMatch = true;
                        }
                    }
                    else
                    {
                        numbersMatch = true;
                    }
                }

            }




            return emailContent.ToString();

        }


        protected virtual bool AppendCheckSumToEmail(StringBuilder emailContent, DataTable dtCheckSum)
        {


            if (dtCheckSum != null && dtCheckSum.Rows.Count > 0)
            {

                emailContent.Append(new StringBuilder("<br/><b>").Append(STR_CXC_GENERATED_FILES_FOR_AUTOMATED_CLAIMS).Append("</b>"));
                emailContent.Append("<table  border = '1' >");

                emailContent.Append(GenerateHtmlRow(STR_FILE_NAME, STR_ROW_COUNT, STR_TOTAL_AMOUNT, true));
                foreach (DataRow drCheckSum in dtCheckSum.Rows)
                {
                    string fileName = Helper.GetStringValue(drCheckSum, CoreConstants.DBCOLUMN_FILE_NAME);
                    int rowCount = Helper.GetIntValue(drCheckSum, CoreConstants.DBCOLUMN_ROW_COUNT);
                    double totalAmount = Helper.GetDoubleValue(drCheckSum, CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1);

                    emailContent.Append(GenerateHtmlRow(fileName, rowCount.ToString(),  String.Format("{0:C}", totalAmount), false));
                }
                emailContent.Append("</table>");

            }

            return true;
        }


        protected virtual bool AppendToEmail(StringBuilder emailContent, DateTime auditReportDate, string dateColumnName)
        {
            return true;
        }




    }

}
