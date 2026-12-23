using CXCCore;
using CXCCore.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.GDI.StateExecutor.Implementation
{
    public class InsertMVPPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SeparateOutClaimNumberInfo(drClaim);
        }

        private static void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            // setting claimNumber as first 17 chars of claimId
            string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0, 17);

        }

    }
}
