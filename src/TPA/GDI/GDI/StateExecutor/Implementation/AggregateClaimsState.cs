using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.GDI.StateExecutor.Implementation
{
    
    class AggregateClaimsState : LifeCycleStateExecutor
    {

        //private static readonly ILog log = LogManager.GetLogger(typeof(AggregateClaimsState));

        //private DataTable dtClaimsForAggRows = DataModelHandler.MakeClaimsTable();
        //private List<int> cancelledRowIds = new List<int>();
        //private List<int> toBeProcessedRowIds = new List<int>();
        //private List<int> negativeRowIds = new List<int>();
        //private IDataHandler dh = DataHandler.Instance;

        protected override int Run()
        {
            // int status = 0;

            //string tpaId = this.LifeCycle.TPAId;
            //StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            //log.Info(msg.ToString());

            //try
            //{
            //    if (String.IsNullOrEmpty(tpaId))
            //    {
            //        throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
            //    }

            //    string processedMsg = null;
            //    DataTable dtClaims = dh.GetDataTable(GDI_SQLSource.GenSelectUnprocessedClaimsSqlForAggregation(tpaId));
            //    if (dtClaims != null && dtClaims.Rows.Count > 0)
            //    {

            //        #region init

            //        Claim aggClaim = null;
            //        DataRow drAggClaim = null;


            //        string prevServiceRecordNumber = null;

            //        string curServiceRecordNumber = null;
            //        int curId = 0;
            //        double curCoPay = 0d;
            //        double curCoIns = 0d;
            //        double curDeductible = 0d;

            //        string curProcessed = null;
            //        string curReimbursementType = null;

            //        //List<List<long>> unprocessedRowIds = new List<List<long>>();
            //        IDictionary<string, List<int>> unprocessedRowsIdSet = new Dictionary<string, List<int>>();
            //        unprocessedRowsIdSet.Add(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW, new List<int>());
            //        unprocessedRowsIdSet.Add(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, new List<int>());
            //        unprocessedRowsIdSet.Add(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT, new List<int>());



            //        //List<long> unprocessedRowIds = new List<long>();
            //        bool hasNew = false;
            //        bool hasReversal = false;
            //        #endregion init


            //        #region iterate on the rows
            //        foreach (DataRow drClaim in dtClaims.Rows)
            //        {

            //            #region read current row's key data
            //            curServiceRecordNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_RECORD_NUM]);
            //            #endregion read current row's key data


            //            if (prevServiceRecordNumber != null && curServiceRecordNumber != prevServiceRecordNumber)
            //            {
            //                ConsolidateClaims(unprocessedRowsIdSet, aggClaim, drAggClaim, hasNew, hasReversal);

            //            }


            //            if (prevServiceRecordNumber == null || curServiceRecordNumber != prevServiceRecordNumber)
            //            {
            //                #region re-init
            //                aggClaim = new Claim();
            //                drAggClaim = drClaim;
            //                hasNew = false;
            //                hasReversal = false;
            //                //unprocessedRowIds = new List<long>();
            //                unprocessedRowsIdSet = new Dictionary<string, List<int>>();
            //                unprocessedRowsIdSet.Add(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW, new List<int>());
            //                unprocessedRowsIdSet.Add(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL, new List<int>());
            //                unprocessedRowsIdSet.Add(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT, new List<int>());

            //                #endregion re-init
            //            }


            //            #region read current row's remaining data
            //            curId = Convert.ToInt32(drClaim[CoreConstants.DBCOLUMN_ID]);
            //            curCoPay = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
            //            curCoIns = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
            //            curDeductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);

            //            curProcessed = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROCESSED]);
            //            curReimbursementType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]).Trim();

            //            if (curReimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW))
            //            {
            //                hasNew = true;
            //            }
            //            else if (curReimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
            //            {
            //                hasReversal = true;
            //            }
            //            #endregion read current row's remaining data


            //            #region aggregate
            //            aggClaim.Copay = aggClaim.Copay + curCoPay;
            //            aggClaim.Coins = aggClaim.Coins + curCoIns;
            //            aggClaim.Deductible = aggClaim.Deductible + curDeductible;
            //            #endregion aggregate

            //            unprocessedRowsIdSet[curReimbursementType].Add(curId);
            //            prevServiceRecordNumber = curServiceRecordNumber;
            //        }

            //        #endregion iterate on the rows

            //        ConsolidateClaims(unprocessedRowsIdSet, aggClaim, drAggClaim, hasNew, hasReversal);

            //        UpdateClaims(tpaId);
            //    }

            //    else
            //    {
            //        processedMsg = "There are no rows to be processed for claims.";
            //        log.Info(processedMsg);
            //        Console.WriteLine(processedMsg);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
            //    status = -1;

            //}
            //return status;
            return 0;
        }

        //private void UpdateClaims(string tpaId)
        //{
        //    String processedMsg = null;

        //    if (cancelledRowIds != null && cancelledRowIds.Count > 0)
        //    {
        //        int updateCountForCancelledClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, ClaimConstants.CLAIM_PROCESSED_CANCELLED, cancelledRowIds));
        //        processedMsg = "No. of Claims Cancelled = " + updateCountForCancelledClaims;
        //        log.Info(processedMsg);
        //        Console.WriteLine(processedMsg);
        //    }


        //    if (negativeRowIds != null && negativeRowIds.Count > 0)
        //    {
        //        int updateCountForNegativeClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM, negativeRowIds, true));
        //        processedMsg = "No. of Claims flagged as negative = " + updateCountForNegativeClaims;
        //        log.Info(processedMsg);
        //        Console.WriteLine(processedMsg);
        //    }


        //    if (toBeProcessedRowIds != null && toBeProcessedRowIds.Count > 0)
        //    {
        //        int updateCountForToBeProcessedClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, ClaimConstants.CLAIM_PROCESSED_TOBEDONE, toBeProcessedRowIds, true));
        //        processedMsg = "No. of Claims To Be Processed = " + updateCountForToBeProcessedClaims;
        //        log.Info(processedMsg);
        //        Console.WriteLine(processedMsg);
        //    }


        //    if (dtClaimsForAggRows != null && dtClaimsForAggRows.Rows.Count > 0)
        //    {
        //        long insertCount = dh.InsertBulkData(dtClaimsForAggRows);
        //        processedMsg = "No. of CXC Claims Inserted = " + insertCount;
        //        log.Info(processedMsg);
        //        Console.WriteLine(processedMsg);
        //    }
        //}


        //private void ConsolidateClaims(IDictionary<string, List<int>> unprocessedRowIdSet, Claim aggClaim, DataRow drAggClaim, bool hasNew, bool hasReversal)
        //{
            
        //    if (aggClaim.Copay == 0 && aggClaim.Coins == 0 && aggClaim.Deductible == 0)
        //    {
        //        #region flag rows for cancel
        //        foreach (List<int> unprocessedRowIds in unprocessedRowIdSet.Values)
        //        {
        //            foreach (int id in unprocessedRowIds)
        //            {
        //                cancelledRowIds.Add(id);
                     
        //            }
        //        }
        //        #endregion flag rows for cancel
        //    }
        //    else
        //    {
        //        if (hasReversal)
        //        {
                   
        //            foreach (int id in unprocessedRowIdSet[ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL])
        //            {
        //                negativeRowIds.Add(id);
        //            }
        //            unprocessedRowIdSet[ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL].Clear();

        //            if (unprocessedRowIdSet[ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW].Count > 0 || unprocessedRowIdSet[ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT].Count > 0)
        //            {
                        
        //                #region flag row for update
        //                foreach (List<int> unprocessedRowIds in unprocessedRowIdSet.Values)
        //                {
        //                    foreach (int id in unprocessedRowIds)
        //                    {
        //                        {
        //                            toBeProcessedRowIds.Add(id);
        //                        }
        //                    }
        //                }
        //                #endregion flag row for update
        //            }
                    
        //        }
        //        else
        //        {
        //            #region flag row for update
        //            foreach (List<int> unprocessedRowIds in unprocessedRowIdSet.Values)
        //            {
        //                foreach (int id in unprocessedRowIds)
        //                {
        //                    {
        //                        toBeProcessedRowIds.Add(id);
        //                    }
        //                }
        //            }
        //            #endregion flag row for update
        //        }
        //    }
                          
        //}



      

       
    }


    //class Claim
    //{
    //    public int Id { get; set; }

    //    public string ServiceRecordNum { get; set; }
       

    //    public string ReimbursementType { get; set; }
    //    public string Processed { get; set; }

    //    public double Deductible { get; set; }
    //    public double Copay { get; set; }
    //    public double Coins { get; set; }
    //    public double OverAndBeyond { get; set; }
    //    public double NotCovered { get; set; }
    //}
}
