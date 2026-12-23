using CXCCore;
using CXCCore.Utility;
using System;
using System.Data;

namespace CXC.GDI.StateExecutor.Implementation
{
    class InsertUHCCDDPharmaClaimState : InsertClaimState
    {
        string einFromFileName = null;
        string sourceFileName = string.Empty;
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            HandleRejectedClaim(drClaim);

            if (string.IsNullOrEmpty(einFromFileName) || !sourceFileName.Equals(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME), StringComparison.CurrentCultureIgnoreCase))
            {
                einFromFileName = ExtractEINFromFileName(drClaim);
                sourceFileName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
            }

            drClaim[CoreConstants.DBCOLUMN_EIN] = einFromFileName;
        }

        private static void HandleRejectedClaim(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (String.Equals(adjustmentType, GDI_Constants.CLAIM_INDICATOR_FOR_UHC_CDD_PHARMA_CLAIM_STATUS_REJECTED_CLAIM))
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE] = ClaimConstants.CLAIM_DENIED_YES;

                //NOTE: Reset amounts to zero, so that rejected claims get marked as ZEROAMT
                drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COINS] = drClaim[CoreConstants.DBCOLUMN_COINS];
                drClaim[CoreConstants.DBCOLUMN_COINS] = "0.00";

                drClaim[CoreConstants.DBCOLUMN_ORIGINAL_COPAY] = drClaim[CoreConstants.DBCOLUMN_COPAY];
                drClaim[CoreConstants.DBCOLUMN_COPAY] = "0.00";

                drClaim[CoreConstants.DBCOLUMN_ORIGINAL_DEDUCTIBLE] = drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE];
                drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = "0.00";
            }

        }

        private static string ExtractEINFromFileName(DataRow drClaim)
        {
            string sourceFileName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
            string[] fileNameParts = sourceFileName.Split('_');
            return fileNameParts[2];
        }

    }
}
