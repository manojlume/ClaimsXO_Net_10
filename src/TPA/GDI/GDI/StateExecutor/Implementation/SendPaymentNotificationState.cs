using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Utility;
using CXCFileWriter;
using CXC.GDI.Utility;
using CXCCore.Enterprise.Interface;
using CXCCore.Enterprise.Implementation;
using log4net;
namespace CXC.GDI.StateExecutor.Implementation
{
    class SendPaymentNotificationState : CXCCore.StateExecutor.Implementation.SendPaymentNotificationState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(SendPaymentNotificationState));

        protected override DataTable GetClaimDetails(IDataHandler dh, int paymentId)
        {
            #region get claims data
            SqlWithParameters sqlWithParameters = GDI_SQLSource.GenSelectClaimsSqlForPayment(tpaId, paymentId);
            DataTable dtClaim = GetData(dh, sqlWithParameters);
            #endregion get claims data

            return dtClaim;
        }
        
        protected override string GenerateClaimDetailsHtmlTable(DataTable dtClaim)
        {
            if (String.IsNullOrEmpty(ein))
            {
                return base.GenerateClaimDetailsHtmlTable(dtClaim);
            }
            else
            {
                return GenerateCustomClaimDetailsHtmlTable(dtClaim);
            }

        }


        protected override IList<ClaimInfo> GetClaimInfoList(DataTable dtClaim)
        {
            IList<ClaimInfo> claimInfoList = new List<ClaimInfo>();


            foreach (DataRow drClaim in dtClaim.Rows)
            {

                //string tpaReferenceNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_TPA_REFERENCE_NUMBER); //TODO do we need to include this


                string eobNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EOB_NUMBER);
                DateTime serviceDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
                DateTime crossoverDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_CROSSOVER_DATE]);

                string participantSSN = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PARTICIPANT_SSN);
                string patientSSN = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_SSN);
                string patientFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME);
                string patientLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_LAST_NAME);

                double totalClaimAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_SUBMITTED);
                double discountAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_DISCOUNT);
                double deniedAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_DENIED);
                double tpaApprovedAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_APPROVED_BY_TPA);

                ClaimInfo claimInfo = new ClaimInfo();
                claimInfoList.Add(claimInfo);

                claimInfo.SubmitterId = participantSSN; //SubmitterId?
                claimInfo.FilingIndicatorCode = "12"; //TODO

                claimInfo.ClaimNumber = eobNumber;
                claimInfo.ClaimReceivedDate = crossoverDate;
                claimInfo.ServiceDate = serviceDate;

                claimInfo.PatientInfo = new PatientInfo();
                claimInfo.PatientInfo.LastName = patientLastName;
                claimInfo.PatientInfo.FirstName = patientFirstName;
                claimInfo.PatientInfo.Id = patientSSN;


                claimInfo.AmountInfo = new AmountInfo();
                claimInfo.AmountInfo.ChargedAmount = totalClaimAmt; //TODO
                //claimInfo.AmountInfo.AllowedAmount = 35; //TODO
                //claimInfo.AmountInfo.CoveredAmount = 35; //TODO
                if (discountAmt > 0)
                {
                    claimInfo.AmountInfo.PromptPayDiscountAmount = discountAmt;
                }

                if (deniedAmt > 0)
                {
                    claimInfo.AmountInfo.PatientResponsibilityAmount = deniedAmt;
                }
                claimInfo.AmountInfo.PaidAmount = tpaApprovedAmt;


            }

            return claimInfoList;
        }

        private string GenerateCustomClaimDetailsHtmlTable(DataTable dtClaim)
        {
            StringBuilder htmlStr = new StringBuilder();

            #region Claim Details
            string payeeId = string.Empty;
            foreach (DataRow drClaim in dtClaim.Rows)
            {
                if (String.IsNullOrEmpty(payeeId) || payeeId != Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NUMBER))
                {
                    if (!String.IsNullOrEmpty(payeeId))
                    {
                        htmlStr.Append("</table>");
                        htmlStr.Append("<br/><br/>");
                    }
                    htmlStr.Append("<b>Payee ID </b>&nbsp;&nbsp;" + Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NUMBER) + "&nbsp;&nbsp;&nbsp;-&nbsp;&nbsp;&nbsp;");
                    htmlStr.Append(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME));
                    htmlStr.Append("<table  style='border:1px solid black;' >");
                    htmlStr.Append("<tr height='15'><td width='150'><b>Participant Name</b></td><td width='150'><b>Patient Name</b></td><td width='180'><b>Account Number</b></td><td width='100'><b>Date of Service</b></td><td width='80'><b>Claim Amount</b></td><td width='80'><b>Prompt Pay Discount</b></td><td width='80'><b>Payment Amount</b></td><td width='80'><b>Patient Responsibility</b></td></tr>");
                    payeeId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NUMBER);
                }
                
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

                    string accountNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_2);

                    string totalClaimAmt = String.Format("{0:C}", Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_SUBMITTED));
                    string tpaApprovedAmt = String.Format("{0:C}", Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_APPROVED_BY_TPA));


                    string discountAmt = String.Format("{0:C}", Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_DISCOUNT));
                    string deniedAmt = String.Format("{0:C}", Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_AMT_DENIED));


                    DateTime serviceDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);

                    htmlStr.Append("<tr height='25'><td>").Append(participantName).Append("</td><td>").Append(patientName).Append("</td><td>").Append(accountNumber).Append("</td><td>").Append(serviceDate.ToShortDateString()).Append("</td><td>").Append(totalClaimAmt).Append("</td><td>").Append(discountAmt).Append("</td><td>").Append(tpaApprovedAmt).Append("</td><td>").Append(deniedAmt).Append("</td></tr>");

            }
            htmlStr.Append("</table>");
            return htmlStr.ToString();
            

            #endregion Claim Details





        }


    }

}
