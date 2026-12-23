using System;
using System.Data;
using CXCCore;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertUHCRVClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertUHCRVClaimState));

        //protected override int Run( )
        //{
           
        //    log=LogManager.GetLogger(this.GetType().Name);
        //    Init(CoreConstants.FILE_EXTN_TXT, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH, null, true, true); 
        //    return base.Run();
        //}
        

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {

            SetReimbursementType(drClaim);

            //double copay = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
            //double deductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            //double coins = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);

            //if (copay == 0 && deductible == 0 && coins == 0)
            //{
            //    drClaim[CoreConstants.DBCOLUMN_PROCESSED] = ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT;
            //}

            //Removing the "M" at the end of PayorId so as match with the ParticipantId in XOFilter file
            string payorId = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PAYOR_ID]);
            payorId=payorId.Trim();
            drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = payorId.Substring(0, payorId.Length - 1);
        }


        //protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        //{

        //    UpdateProcessedDateForFlaggedClaims(dh);
        //}


        //private void UpdateProcessedDateForFlaggedClaims(IDataHandler dh)
        //{

        //    #region update ProcessedDate for flagged claims
        //    int noOfRowsFlagged = dh.UpdateData(SQLSource.GenUpdateSqlForProcessedDateForFilteredClaims(this.LifeCycle.TPAId, this.LifeCycle.CarrierId));
        //    string processedMsg = "No. of Rows flagged: " + noOfRowsFlagged;
        //    log.Info(processedMsg);
        //    Console.WriteLine(processedMsg);
        //    #endregion update ProcessedDate for flagged claims
        //}
        

        //private void TrimAmountColumns( IDictionary<string, object> map)
        //{
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_AMOUNT_CHARGED, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_AMOUNT_ALLOWED, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_DEDUCTIBLE, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_COPAY, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_COINS, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_OVER_AND_BEYOND, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_NOT_COVERED, map);
        //}
        

        //private void TrimAmountColumns(string columnName, IDictionary<string, object> map)
        //{
        //    string strVal = Convert.ToString(map[columnName]);
        //    if (!String.IsNullOrEmpty(strVal) && strVal.Contains("-"))
        //    {
        //        string newStrVal = "0";
        //        int index = -1;
        //        for (int i = 0; i < strVal.Length; i++)
        //        {
        //            if (!strVal[i].Equals('0'))
        //            {
        //                index = i;
        //                break;
        //            }
        //        }
        //        if (index >= 0)
        //        {
        //            newStrVal = strVal.Substring(index);
        //        }
        //        map[columnName] = newStrVal;
        //    }
            
            
        //}

        
        private void SetReimbursementType(DataRow drClaim)
        {

            string adjustmentType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            if (adjustmentType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_UHCRV_REIMBURSEMENTTYPE_REVERSAL))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (adjustmentType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_UHCRV_REIMBURSEMENTTYPE_ADJUSTMENT))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

            //if (!reimbursementType.Equals( ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW))
            //{
            //    drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = drClaim[CoreConstants.DBCOLUMN_AMOUNT_CHARGED];
            //}

        }


    }
}
