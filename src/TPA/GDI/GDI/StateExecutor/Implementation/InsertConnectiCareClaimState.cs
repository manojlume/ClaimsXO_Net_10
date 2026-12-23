using System;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertConnectiCareClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertConnectiCareClaimState));
    
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetServiceType(drClaim);

            SeparateOutClaimNumberInfo(drClaim);

            SetProviderDetails(drClaim);

            RemovePatientMiddleInitial(drClaim);

            RemoveEmployeeMiddleInitial(drClaim);
        }




        private void SetServiceType(DataRow drClaim)
        {
            string serviceTypeCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);
            string serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            if (!String.IsNullOrEmpty(serviceTypeCode) && serviceTypeCode.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_CONNECTICARE_PHARMA))
            {
                serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
        }



        private void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            
                string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);

                string inputClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                inputClaimNumber.Trim();
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber;

                if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
                {
                    try
                    {
                        //drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, 12);
                        //drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(12, 2);
                        //drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = inputClaimNumber.Substring(14, 2);
                        //string adjustmentTypeStr = inputClaimNumber.Substring(14, 2);

                        inputClaimNumber = inputClaimNumber.Trim();
                        int claimNumberLength = inputClaimNumber.Length;
                        drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = inputClaimNumber.Substring(claimNumberLength - 2, 2);
                        drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = inputClaimNumber.Substring(claimNumberLength - 4, 2);
                        drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = inputClaimNumber.Substring(0, claimNumberLength - 4);
                        string adjustmentTypeStr = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

                        int adjustmentType = Convert.ToInt16(adjustmentTypeStr);
                        string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                        if (adjustmentType > 0)
                        {
                            if (adjustmentType % 2 == 0)
                            {
                                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                            }
                            else
                            {
                                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                            }
                        }
                        drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

                       
                    }
                    catch (Exception ex)
                    {
                        throw new CXCInvalidClaimNumberException(new CXCExceptionContext { ClaimNumber = inputClaimNumber }, ex);
                    }

                }
                else // for pharma claims
                {
                    drClaim[CoreConstants.DBCOLUMN_SOURCE_HAS_DUMMY_CLAIM_LINE_NUMBER] = ClaimConstants.CLAIM_SOURCE_DUMMY_CLAIM_LINE_NUMBER_YES; ;
                }
               
        }


        private void SetProviderDetails(DataRow drClaim)
        {
            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            if (string.IsNullOrEmpty(providerName))
            {
                if (!string.IsNullOrEmpty(providerFirstName) && string.IsNullOrEmpty(providerLastName))
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerFirstName;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = DBNull.Value;
                }

            }
        }


        private void RemovePatientMiddleInitial(DataRow drClaim)
        {
            string patientFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME);
            patientFirstName = patientFirstName.Trim();
            string patientMiddleName = null;


            string lastChar = patientFirstName.Substring(patientFirstName.Length - 1);
            if (String.Compare(lastChar, ".")==0)
            {
                patientFirstName = patientFirstName.Substring(0, patientFirstName.Length - 1);
            }

            if (!String.IsNullOrEmpty(patientFirstName))
            {

                string[] patientFirstNameParts = patientFirstName.Split(' ');

                string lastPart = patientFirstNameParts[patientFirstNameParts.Length - 1];
                
                if (lastPart.Trim().Length == 1)
                {
                    patientFirstName = patientFirstName.Substring(0, patientFirstName.Length - lastPart.Length);
                    patientMiddleName = lastPart.Trim();
                }
            }
            patientFirstName = patientFirstName.Trim();
            drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = patientFirstName;
            drClaim[CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME] = patientMiddleName;
        }



        private void RemoveEmployeeMiddleInitial(DataRow drClaim)
        {
            string employeeFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME);
            employeeFirstName = employeeFirstName.Trim();
 
            string lastChar = employeeFirstName.Substring(employeeFirstName.Length - 1);
            if (String.Compare(lastChar, ".") == 0)
            {
                employeeFirstName = employeeFirstName.Substring(0, employeeFirstName.Length - 1);
            }

            if (!String.IsNullOrEmpty(employeeFirstName))
            {
                string[] patientFirstNameParts = employeeFirstName.Split(' ');

                string lastPart = patientFirstNameParts[patientFirstNameParts.Length - 1];

                if (lastPart.Trim().Length == 1)
                {
                    employeeFirstName = employeeFirstName.Substring(0, employeeFirstName.Length - lastPart.Length);
    
                }
            }
            employeeFirstName = employeeFirstName.Trim();
            drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME] = employeeFirstName;
 
        }
    }
}
