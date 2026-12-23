using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    /// <summary>
    /// This is used for aggregation of only non-ABCBS Medical and Pharma Claims. Splits are available for the Reversals of these 
    /// Medical and Pharma Reversal. So it is a straightforward aggregation of unprocessed claims to determine the 
    /// net adjustment splits. There is no need to go back to history to determine the net amounts.
    /// Assumptions: 
    /// 1) The CXC inserted claim will be a New claim if there is an unprocessed new claim, else it will be an adjustment
    /// </summary>
    class AggregateClaimsState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(AggregateClaimsState));

        private DataTable dtClaimsForAggRows = DataModelHandler.MakeClaimsTable();
        private List<int> cancelledRowIds = new List<int>();
        private List<int> toBeProcessedRowIds = new List<int>();
        private IDataHandler dh = DataHandler.Instance;

        protected override int Run()
        {
            int status = 0;

            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                string processedMsg = null;
                DataTable dtClaims = dh.GetDataTable(TASC_SQLSource.GenSelectUnprocessedClaimsSqlForAggregation(tpaId).ToString());
                if (dtClaims != null && dtClaims.Rows.Count > 0)
                {

                    #region init

                    Claim aggClaim = null;
                    DataRow drAggClaim = null;


                    string prevServiceRecordNumber = null;

                    string curServiceRecordNumber = null;
                    int curId = 0;
                    double curCoPay = 0d;
                    double curCoIns = 0d;
                    double curDeductible = 0d;
                    double curNotCovered = 0d;
                    double curOverAndBeyond = 0d;
                    double curTotalPatientLiability = 0d;
                    string curProcessed = null;
                    string curReimbursementType = null;

                    List<int> unprocessedRowIds = new List<int>();
                    bool hasNew = false;
                    bool hasReversal = false;
                    #endregion init


                    #region iterate on the rows
                    foreach (DataRow drClaim in dtClaims.Rows)
                    {

                        #region read current row's key data
                        curServiceRecordNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_RECORD_NUM]);
                        #endregion read current row's key data


                        if (prevServiceRecordNumber != null && curServiceRecordNumber != prevServiceRecordNumber)
                        {
                            ConsolidateClaims(unprocessedRowIds, aggClaim, drAggClaim, hasNew , hasReversal);

                        }


                        if (prevServiceRecordNumber == null || curServiceRecordNumber != prevServiceRecordNumber)
                        {
                            #region re-init
                            aggClaim = new Claim();
                            drAggClaim = drClaim;
                            hasNew = false;
                            hasReversal = false;
                            unprocessedRowIds = new List<int>();
                            #endregion re-init
                        }


                        #region read current row's remaining data
                        curId = Convert.ToInt32(drClaim[CoreConstants.DBCOLUMN_ID]);
                        curCoPay = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
                        curCoIns = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
                        curDeductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
                        curNotCovered = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_NOT_COVERED);
                        curOverAndBeyond = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND);
                        curTotalPatientLiability = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);

                        curProcessed = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROCESSED]);
                        curReimbursementType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]).Trim();

                        if (curReimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW))
                        {
                            hasNew = true;
                        }
                        else if (curReimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
                        {
                            hasReversal = true;
                        }
                        #endregion read current row's remaining data


                        #region aggregate
                        aggClaim.Copay = aggClaim.Copay + curCoPay;
                        aggClaim.Coins = aggClaim.Coins + curCoIns;
                        aggClaim.Deductible = aggClaim.Deductible + curDeductible;
                        aggClaim.NotCovered = aggClaim.NotCovered + curNotCovered;
                        aggClaim.OverAndBeyond = aggClaim.OverAndBeyond + curOverAndBeyond;
                        aggClaim.TotalPatientLiability = aggClaim.TotalPatientLiability + curTotalPatientLiability;
                        #endregion aggregate

                        unprocessedRowIds.Add(curId);
                        prevServiceRecordNumber = curServiceRecordNumber;
                    }

                    #endregion iterate on the rows

                    ConsolidateClaims(unprocessedRowIds, aggClaim, drAggClaim, hasNew, hasReversal);

                    UpdateClaims(tpaId);
                }

                else
                {
                    processedMsg = "There are no rows to be processed for claims.";
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }
            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + ".\r\n" + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                status = -1;

            }
            return status;
        }

        private void UpdateClaims(string tpaId)
        {
            String processedMsg = null;

            if (cancelledRowIds != null && cancelledRowIds.Count > 0)
            {
                int updateCountForCancelledClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, ClaimConstants.CLAIM_PROCESSED_CANCELLED, cancelledRowIds));
                processedMsg = "No. of Claims Cancelled = " + updateCountForCancelledClaims;
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);
            }


            if (toBeProcessedRowIds != null && toBeProcessedRowIds.Count > 0)
            {
                int updateCountForToBeProcessedClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, ClaimConstants.CLAIM_PROCESSED_TOBEDONE, toBeProcessedRowIds, true));
                processedMsg = "No. of Claims To Be Processed = " + updateCountForToBeProcessedClaims;
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);
            }


            if (dtClaimsForAggRows != null && dtClaimsForAggRows.Rows.Count > 0)
            {
                long insertCount = dh.InsertBulkData(dtClaimsForAggRows);
                processedMsg = "No. of CXC Claims Inserted = " + insertCount;
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);
            }
        }


        private void ConsolidateClaims(List<int> unprocessedRowIds, Claim aggClaim, DataRow drAggClaim, bool hasNew, bool hasReversal)
        {


            if (aggClaim.Copay == 0 && aggClaim.Coins == 0 && aggClaim.Deductible == 0 && aggClaim.NotCovered == 0 && aggClaim.OverAndBeyond == 0 && aggClaim.TotalPatientLiability==0)
            {
                #region flag rows for cancel
                foreach (int id in unprocessedRowIds)
                {
                    cancelledRowIds.Add(id);
                }
                #endregion flag rows for cancel
            }
            else
            {
                if (hasReversal)
                {
                    #region flag row for insert
                    string aggReimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                    if (hasNew)
                    {
                        aggReimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                    }

                    drAggClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = aggReimbursementType;
                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COPAY, aggClaim.Copay);
                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COINS, aggClaim.Coins);
                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE, aggClaim.Deductible);
                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_NOT_COVERED, aggClaim.NotCovered);
                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND, aggClaim.OverAndBeyond);
                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, aggClaim.TotalPatientLiability);

                    drAggClaim[CoreConstants.DBCOLUMN_PROCESSED] = ClaimConstants.CLAIM_PROCESSED_TOBEDONE;
                    drAggClaim[CoreConstants.DBCOLUMN_OWNER] = ClaimConstants.CLAIM_OWNER_CXC;
                    dtClaimsForAggRows.ImportRow(drAggClaim);
                    #endregion flag row for insert


                    #region flag rows for cancel
                    foreach (int id in unprocessedRowIds)
                    {
                        cancelledRowIds.Add(id);
                    }
                    #endregion flag rows for cancel
                }
                else
                {
                    #region flag row for update
                    toBeProcessedRowIds.Add(unprocessedRowIds[0]);
                    #endregion flag row for update
                }
            }
                          
        }



      

       
    }


    class Claim
    {
        public long Id { get; set; }

        public string ServiceRecordNum { get; set; }
       

        public string ReimbursementType { get; set; }
        public string Processed { get; set; }

        public double Deductible { get; set; }
        public double Copay { get; set; }
        public double Coins { get; set; }
        public double OverAndBeyond { get; set; }
        public double NotCovered { get; set; }
        public double TotalPatientLiability { get; set; }
    }
}
