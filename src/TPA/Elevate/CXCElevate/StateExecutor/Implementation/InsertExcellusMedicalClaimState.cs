using log4net;
using System.Data;
using System.IO;
using System;
using CXCCore;
using CXCCore.Utility;
using CXCCore.StateExecutor.Implementation;
using CXC.Elevate.Utility;

namespace CXC.Elevate.StateExecutor.Implementation
{
    public class InsertExcellusMedicalClaimState : CXC.Elevate.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertExcellusMedicalClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            base.MassageClaimBeforeInsert(drClaim);
            FormatPatientDOB(drClaim);
            SetReimbursementType(drClaim);
        }

        private static void SetReimbursementType(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            if (!adjustmentType.Equals(Elevate_Constants.CLAIM_INDICATOR_FOR_EXCELLUS_MEDICAL_REIMBURSEMENT_TYPE_NEW))
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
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

    }

   
}
