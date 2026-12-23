using System.Data;
using System;
using System.Text;
using CXCCore;
using log4net;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Enterprise.Interface;

namespace CXC.Clarity.StateExecutor.Implementation
{
    //public class InsertTPACarrierClaimState : InsertClaimState
    //{
    //    protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertTPACarrierClaimState));
    //    protected override void MassageClaimBeforeInsert(DataRow drClaim)
    //    {
    //        ResetAmountSplit(drClaim);
    //        SetEIN(drClaim);
    //    }


    //    private void SetEIN(DataRow drClaim)
    //    {
    //        string ein = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EIN);
    //        if (String.IsNullOrEmpty(ein))
    //        {
    //            drClaim[CoreConstants.DBCOLUMN_EIN] = ClaimConstants.EMPLOYER_ID_DUMMY;
    //        }

    //    }

    //    private void ResetAmountSplit(DataRow drClaim)
    //    {
    //        drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COPAY] = drClaim[CoreConstants.DBCOLUMN_COPAY];
    //        drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COINS] = drClaim[CoreConstants.DBCOLUMN_COINS];
    //        drClaim[CoreConstants.DBCOLUMN_ORIGINAL_DEDUCTIBLE] = drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE];

    //        drClaim[CoreConstants.DBCOLUMN_COPAY] = 0;
    //        drClaim[CoreConstants.DBCOLUMN_COINS] = 0;
    //        drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = 0;
    //    }


    //}
}
