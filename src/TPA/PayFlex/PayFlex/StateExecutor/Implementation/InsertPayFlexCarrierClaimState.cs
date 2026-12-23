using CXCCore;
using log4net;
using CXCCore.Utility;
using System.Data;
using System;
using CXC.PayFlex.Utility;
using System.Text;
using CXCCore.Utility.CustomException;
 

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class InsertPayFlexCarrierClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertPayFlexCarrierClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {

            drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_2] = drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY];
            SetReimbursementType(drClaim);
            SetServiceType(drClaim);
            SeparateOutPatientName(drClaim);
            ResetPatientResponsibilityAmount(drClaim);
            SetCarrierId(drClaim);
        }

        protected virtual void SetServiceType(DataRow drClaim)
        {
            string serviceTypeCodestr = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);

            if (String.Compare(serviceTypeCodestr, PayFlex_Constants.CLAIM_INDICATOR_FOR_CHANNEL_MEDICAL, true) == 0)
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            }
            else if (String.Compare(serviceTypeCodestr, PayFlex_Constants.CLAIM_INDICATOR_FOR_CHANNEL_DENTAL, true) == 0)
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
            else if (String.Compare(serviceTypeCodestr, PayFlex_Constants.CLAIM_INDICATOR_FOR_CHANNEL_VISION, true) == 0)
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_VISION;
            }
            else if (String.Compare(serviceTypeCodestr, PayFlex_Constants.CLAIM_INDICATOR_FOR_CHANNEL_PHARMA, true) == 0)
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }
            else
            {

                StringBuilder errorMsg = new StringBuilder("Invalid Channel ").Append(serviceTypeCodestr);
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                throw new CXCCore.Utility.CustomException.CXCInvalidChannelException(new CXCExceptionContext { Channel = serviceTypeCodestr });
            }
        }


        protected virtual void ResetPatientResponsibilityAmount(DataRow drClaim)
        {
            double copayAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
            double deductibleAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            double coInsAmt = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
            if (copayAmt != 0 || deductibleAmt != 0 || coInsAmt != 0)
            {
                drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = 0.00;
            }
        }


        private void SetCarrierId(DataRow drClaim)
        {
            StringBuilder errMsg=null;
            string program = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROGRAM);
            string carrierId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CARRIER_ID);
            if (!String.IsNullOrEmpty(carrierId) && carrierId.Equals(ClaimConstants.CARRIER_ID_DUMMY))
            {
                if (Helper.HasOnlyValidCharacters(program))
                {
                    string carrierIdInClaim = Helper.RemoveSpecialCharacters(program).ToUpper();
                    //CarrierIDList contains the list of carriers allowed for Aetna 3rd party claim file.
                    if (!carrierIdList.Contains(carrierIdInClaim))
                    {
                        string xofilename = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
                        errMsg = new StringBuilder("Unsupported Carrier ID ").Append(carrierIdInClaim);
                        errMsg.Append(" in ").Append(xofilename);
                        log.Error(errMsg);
                        throw new CXCUnsupportedCarrierException(new CXCExceptionContext { Carrier = carrierIdInClaim});
                    }
                    drClaim[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierIdInClaim;
                }
                else
                {
                    string xofilename = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
                    errMsg = new StringBuilder("Invalid Carrier ID ").Append(program);
                    errMsg.Append(" in ").Append(xofilename);
                    throw new CXCInvalidCarrierException(new CXCExceptionContext { Carrier = program });
                }
            }
        }
        

        private void SetReimbursementType(DataRow drClaim)
        {

            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if ((adjustmentType == PayFlex_Constants.CLAIM_INDICATOR_FOR_DELTADENTAL_ADJUSTMENT_TYPE_YES) || (adjustmentType == PayFlex_Constants.CLAIM_INDICATOR_FOR_DELTADENTAL_ADJUSTMENT_TYPE_TRUE))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }

        }

       

        private void SeparateOutPatientName(DataRow drClaim)
        {
            string patientFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME, true);

            if (!String.IsNullOrEmpty(patientFirstName))
            {
                string orgPatientFirstName = patientFirstName;
                string patientLastName = null;
                int indexOfFirstSpaceInOrgPatientFirstName = orgPatientFirstName.IndexOf(' ');
                if (indexOfFirstSpaceInOrgPatientFirstName >= 0)
                {
                    patientFirstName = orgPatientFirstName.Substring(0, indexOfFirstSpaceInOrgPatientFirstName).Trim();
                    patientLastName = orgPatientFirstName.Substring(indexOfFirstSpaceInOrgPatientFirstName + 1).Trim();

                    if (patientLastName.Length > 30)
                    {
                        patientLastName = patientLastName.Substring(patientLastName.Length - 30).Trim();
                    }

                    int indexOfFirstSpaceInPatientLastName = patientLastName.IndexOf(' ');
                    if (indexOfFirstSpaceInPatientLastName >= 0)
                    {
                        patientLastName = patientLastName.Substring(indexOfFirstSpaceInPatientLastName + 1).Trim();
                    }
                           
                }

                drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = patientFirstName;

                if(!String.IsNullOrEmpty(patientLastName))
                {
                    drClaim[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = patientLastName;
                }
            }
        }

        


    }
}
