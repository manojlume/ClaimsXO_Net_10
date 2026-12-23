using CXCCore;
using CXCCore.Utility;
using System.Data;


namespace CXC.GDI.StateExecutor.Implementation
{
    public class InsertUltraBenefitsMedicalClaimState : InsertClaimState
    {
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SeparateOutClaimNumberInfo(drClaim);
            SetProgram(drClaim);
        }

        private static void SeparateOutClaimNumberInfo(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER, true);
            int claimNumberLength = claimNumber.Length;
            drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE] = claimNumber.Substring(claimNumberLength - 2, 2);
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(0, claimNumberLength - 2);

        }

        private static void SetProgram(DataRow drClaim)
        {
            string inNetwork = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_IN_NETWORK);
            if (!string.IsNullOrEmpty(inNetwork) && inNetwork.ToUpper().Equals(GDI_Constants.CLAIM_INDICATOR_FOR_UB_IN_NETWORK_NO))
            {
                drClaim[CoreConstants.DBCOLUMN_PROGRAM] = GDI_Constants.CLAIM_PROGRAM_OUT_OF_NETWORK;
            }
        }

    }
}
