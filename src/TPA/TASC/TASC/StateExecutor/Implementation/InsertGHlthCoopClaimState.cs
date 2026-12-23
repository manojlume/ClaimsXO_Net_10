
using System;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertGHlthCoopClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {


        protected new static ILog log = LogManager.GetLogger(typeof(InsertGHlthCoopClaimState));

        

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            ///SetServiceType(drClaim);
            SetPayorId(drClaim);
            SplitEmployeeName(drClaim);
            SplitPatientName(drClaim);
            SplitProviderName(drClaim);
        }


        //private void SetServiceType(DataRow drClaim)
        //{
        //    string xofilename = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
        //    string serviceType=ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
        //    if (xofilename.ToUpper().Contains(TASC_Constants.CLAIM_INDICATOR_GHC_SERVICE_TYPE_PHARMA))
        //    {
        //        serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
        //    }
        //    drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;

        //}




        private void SetPayorId(DataRow drClaim)
        {
            string payorId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID);
            if (string.IsNullOrEmpty(payorId))
            {
                string subscriberId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SUBSCRIBER_ID);
                if (string.IsNullOrEmpty(payorId))
                {
                    drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = subscriberId;
                }
            }
        }



        private void SplitEmployeeName(DataRow drClaim)
        {
            string employeeName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME);

            if (!String.IsNullOrEmpty(employeeName))
            {
                string[] employeeNameParts = employeeName.Trim().Split(',');
                string employeeFirstName = employeeNameParts[1];
                string[] employeeFirstNameParts = employeeFirstName.Trim().Split(' ');
                employeeFirstName = employeeFirstNameParts[0];
                string employeeLastName = employeeNameParts[0];
                drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME] = employeeFirstName;
                drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME] = employeeLastName;
            }

        }



        private void SplitPatientName(DataRow drClaim)
        {
            string patientName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME);

            string[] patientNameParts = patientName.Trim().Split(',');
            string patientFirstName = patientNameParts[1];
            string[] patientFirstNameParts = patientFirstName.Trim().Split(' ');
            patientFirstName = patientFirstNameParts[0];
            if (patientFirstNameParts.Length > 1)
            {
                string patientMiddleName = patientFirstNameParts[1];
                drClaim[CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME] = patientMiddleName;
            }

            string patientLastName = patientNameParts[0];
            drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = patientFirstName;
            drClaim[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = patientLastName;

        }



        private void SplitProviderName(DataRow drClaim)
        {
            string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);

            if (!String.IsNullOrEmpty(providerName) && providerName.Contains(",") )
            {
                string[] providerNameParts = providerName.Split(',');
                string providerFirstName = providerNameParts[1];
                string providerLastName = providerNameParts[0];
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = providerFirstName;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = providerLastName;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = DBNull.Value;
            }

        }


    }
}

