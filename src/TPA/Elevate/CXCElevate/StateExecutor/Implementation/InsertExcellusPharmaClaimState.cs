using log4net;
using System.Data;
using System;
using CXCCore;
using CXCCore.Utility;
using System.Linq;

namespace CXC.Elevate.StateExecutor.Implementation
{
    public class InsertExcellusPharmaClaimState : CXC.Elevate.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertExcellusPharmaClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            SetEmployeeName(drClaim);
            FormatPatientDOB(drClaim);
            FormatServiceDate(drClaim);
            FormatReimbursementDate(drClaim);
        }

        private static void FormatPatientDOB(DataRow drClaim)
        {
            string patientDateOfBirthWithTime = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_4);
            if (patientDateOfBirthWithTime != null)
            {
                var patientDateOfBirth = Convert.ToDateTime(patientDateOfBirthWithTime).ToShortDateString(); 
                drClaim[CoreConstants.DBCOLUMN_PATIENT_DOB] = patientDateOfBirth;
            }
        }

        private static void FormatServiceDate(DataRow drClaim)
        {
            string serviceDateWithTime = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_5);
            if (serviceDateWithTime != null)
            {
                var serviceDate = Convert.ToDateTime(serviceDateWithTime).ToShortDateString();
                drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM] = serviceDate;
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TO] = serviceDate;
            }
        }

        private static void FormatReimbursementDate(DataRow drClaim)
        {
            string reimbursementDateWithTime = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_8);
            if (reimbursementDateWithTime != null)
            {
                var reimbursementDate = Convert.ToDateTime(reimbursementDateWithTime).ToShortDateString();
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_DATE] = reimbursementDate;
            }
        }

        private static void SetEmployeeName(DataRow drClaim)
        {
            string employeeName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME);
            if (!String.IsNullOrEmpty(employeeName))
            {
                string[] splits = employeeName.Split(' ');
                string employeeLastName = splits.LastOrDefault().Trim();
                string employeeFirstName = string.Join(" ", splits.Take(splits.Length - 1)).Trim();

                drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME] = employeeFirstName;
                drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME] = employeeLastName;
            }
        }


    }

   
}
