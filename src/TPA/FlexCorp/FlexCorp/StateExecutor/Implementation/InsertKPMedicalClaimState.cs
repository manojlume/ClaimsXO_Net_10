using System;
using System.Data;
using CXCCore;

namespace CXC.FlexCorp.StateExecutor.Implementation
{
    public class InsertKPMedicalClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        //protected new static ILog log = LogManager.GetLogger(typeof(InsertKPMedicalClaimState));

        //protected override int Run( )
        //{
        //    log=LogManager.GetLogger(this.GetType().Name);
        //    //Init(CoreConstants.FILE_EXTN_TXT, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH, null, true, true); 
        //    return base.Run();
        //}



        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetReimbursementType(drClaim);
        }



        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            int adjustmentType = Convert.ToInt16(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]);

            if (adjustmentType == 1)
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

        }
    }
}
