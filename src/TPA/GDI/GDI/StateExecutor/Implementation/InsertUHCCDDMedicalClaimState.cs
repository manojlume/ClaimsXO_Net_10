using CXCCore;
using CXCCore.Utility;
using log4net;
using System;
using System.Data;

namespace CXC.GDI.StateExecutor.Implementation
{
    public class InsertUHCCDDMedicalClaimState : InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertUHCCDDMedicalClaimState));
        
        string einFromFileName = null;
        string sourceFileName = string.Empty;

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetReimbursementType(drClaim);
            SetRenderingProviderLastName(drClaim);

            if (string.IsNullOrEmpty(einFromFileName) || !sourceFileName.Equals(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME), StringComparison.CurrentCultureIgnoreCase))
            {
                einFromFileName = ExtractEINFromFileName(drClaim);
                sourceFileName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
            }

            drClaim[CoreConstants.DBCOLUMN_EIN] = einFromFileName;
        }

        private static void SetReimbursementType(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);

            if (String.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, true) != 0 && String.Compare(adjustmentType, GDI_Constants.CLAIM_INDICATOR_FOR_UHC_CDD_MEDICAL_CLAIM_ADJUSTMENT_TYPE, true) == 0)
            {
                drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }

        }

        private static void SetRenderingProviderLastName(DataRow drClaim)
        {
            string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);
            drClaim[CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME] = providerName;
        }

        private static string ExtractEINFromFileName(DataRow drClaim)
        {
            string sourceFileName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_FILE_NAME);
            string[] fileNameParts = sourceFileName.Split('_');
            return fileNameParts[2];
        }
    }
}
