using CXCCore;
using log4net;
using CXCCore.Utility;
using System.Data;
using System;
using System.Text;

namespace CXC.TASCST.StateExecutor.Implementation
{
    class InsertTASCSTCarrierClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertTASCSTCarrierClaimState));


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {

            drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_2] = drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY];
            ResetPatientResponsibilityAmount(drClaim);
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
    }
}
