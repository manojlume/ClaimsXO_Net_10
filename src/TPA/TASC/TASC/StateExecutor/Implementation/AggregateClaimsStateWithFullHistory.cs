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
    /// This is used for aggregation of only ABCBS Medical and Pharma Claims. For ABCBS Medical and Pharma Reversal 
    /// Claims, the splits are not provided by Carrier. The Reversal amount is a single amount in "NotCovered" column. 
    /// Inorder to determine the net adjustment splits, we need to go back to history and base it off all the past
    /// processed (='Y') claims.
    /// Assumptions: 
    /// 1) Each Reversal claim completely negates its corresponding New or Adjustment Claim
    /// 2) The order of claims is N, R, A, R, A .... and not  N, A, R, A, R....
    /// 3) The CXC inserted claim will be a New claim if there is no Processed new claim, else it will be an adjustment
    /// </summary>
    class AggregateClaimsStateWithFullHistory : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(AggregateClaimsStateWithFullHistory));


        protected override int Run()
        {
            int status = 0;
            IDataHandler dh = DataHandler.Instance;



            string tpaId = this.LifeCycle.TPAId;
            string carrierId = this.LifeCycle.CarrierId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId).Append(", CarrierId= ").Append(carrierId);
            log.Info(msg.ToString());


            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new ApplicationException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                if (String.IsNullOrEmpty(carrierId))
                {
                    throw new ApplicationException(CoreConstants.MSG_CARRIERID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                string processedMsg = null;
                DataTable dtClaims = dh.GetDataTable(GetSelectSQL());
                if (dtClaims != null && dtClaims.Rows.Count > 0)
                {
                    DataTable dtClaimsForAggRows = DataModelHandler.MakeClaimsTable();
                    List<int> cancelledRowIds = new List<int>();
                    List<int> toBeProcessedRowIds = new List<int>();


                    #region init
                    string aggReimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                    double aggCoPay = 0d;
                    double aggCoIns = 0d;
                    double aggDeductible = 0d;
                    double aggNotCovered = 0d;
                    double aggOverAndBeyond = 0d;
                    //double aggTotalPatientLiability = 0d;

                    DataRow drAggClaim = null;


                    bool hasUnprocessedNew = false;
                    bool hasUnprocessedAdjustment = false;
                    bool hasUnprocessedReversal = false;

                    string prevClaimNumber = null;
                    string prevServiceLineNumber = null;


                    string curClaimNumber = null;
                    string curServiceLineNumber = null;
                    int curId = 0;

                    double curCoPay = 0d;
                    double curCoIns = 0d;
                    double curDeductible = 0d;
                    double curNotCovered = 0d;
                    double curOverAndBeyond = 0d;
                    //double curTotalPatientLiability = 0d;

                    string curProcessed = null;
                    string curReimbursementType = null;

                    List<int> unprocessedRowIds = new List<int>();
                    #endregion init


                    #region iterate on the rows
                    foreach (DataRow drClaim in dtClaims.Rows)
                    {

                        #region read row data

                        curClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                        curServiceLineNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER]);
                        curId = Convert.ToInt32(drClaim[CoreConstants.DBCOLUMN_ID]);


                        curCoPay = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
                        curCoIns = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
                        curDeductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
                        curNotCovered = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_NOT_COVERED);
                        curOverAndBeyond = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND);
                        //curTotalPatientLiability = getDoubleValue(drClaim, CoreConstants.DBColumn_TotalPatientLiability);


                        curProcessed = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROCESSED]);
                        curReimbursementType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]).Trim();
                        #endregion read row data


                        if ((prevClaimNumber != null && prevServiceLineNumber != null)
                            &&
                           (curClaimNumber != prevClaimNumber || curServiceLineNumber != prevServiceLineNumber))
                        {

                            #region aggregate
                            if (hasUnprocessedReversal)
                            {

                                #region cancel claims
                                foreach (int id in unprocessedRowIds)
                                {
                                    cancelledRowIds.Add(id);
                                }
                                #endregion cancel claims


                             
                                bool sendOutCXCClaim = false;
                                if (aggCoPay != 0 || aggCoIns != 0 || aggDeductible != 0 || aggNotCovered != 0 || aggOverAndBeyond != 0)
                                //if (aggCoPay != 0 || aggCoIns != 0 || aggDeductible != 0 || aggNotCovered != 0 || aggOverAndBeyond != 0 || aggTotalPatientLiability != 0)
                                {
                                    sendOutCXCClaim = true;
                                }


                                if (sendOutCXCClaim)
                                {
                                    #region insert new row
                                if (hasUnprocessedNew)
                                {
                                    aggReimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                                }

                                drAggClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = aggReimbursementType;
                                Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COPAY, aggCoPay);
                                Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COINS, aggCoIns);
                                Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE, aggDeductible);
                                Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_NOT_COVERED, aggNotCovered);
                                Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND, aggOverAndBeyond);
                                Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, 0);
                                //setDoubleValue(drAggClaim, CoreConstants.DBColumn_TotalPatientLiability, aggTotalPatientLiability);

                                drAggClaim[CoreConstants.DBCOLUMN_PROCESSED] = ClaimConstants.CLAIM_PROCESSED_TOBEDONE;
                                drAggClaim[CoreConstants.DBCOLUMN_OWNER] = ClaimConstants.CLAIM_OWNER_CXC;
                                dtClaimsForAggRows.ImportRow(drAggClaim);

                                #endregion insert new row
                                }
                               

                            }
                            else
                            {
                                #region to be processed claims
                                foreach (int id in unprocessedRowIds)
                                {
                                    toBeProcessedRowIds.Add(id);
                                }
                                #endregion to be processed claims

                            }

                            #endregion aggregate


                            #region reset
                            aggReimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                            aggCoPay = 0d;
                            aggCoIns = 0d;
                            aggDeductible = 0d;
                            aggNotCovered = 0d;
                            aggOverAndBeyond = 0d;
                            //aggTotalPatientLiability = 0d;
                            drAggClaim = null;


                            hasUnprocessedNew = false;
                            hasUnprocessedReversal = false;
                            hasUnprocessedAdjustment = false;

                            unprocessedRowIds = new List<int>();

                            #endregion reset
                        }


                        #region process current row
                        if (String.IsNullOrEmpty(curProcessed))
                        {
                            unprocessedRowIds.Add(curId);
                        }


                        switch (curReimbursementType)
                        {
                            case "A":
                                if (String.IsNullOrEmpty(curProcessed))
                                {

                                    if (!hasUnprocessedAdjustment && !hasUnprocessedReversal)
                                    {
                                        aggCoPay = curCoPay;
                                        aggCoIns = curCoIns;
                                        aggDeductible = curDeductible;
                                        aggNotCovered = curNotCovered;
                                        aggOverAndBeyond = curOverAndBeyond;
                                        //aggTotalPatientLiability = curTotalPatientLiability;
                                        drAggClaim = drClaim;
                                    }
                                    hasUnprocessedAdjustment = true;
                                }
                                else
                                {
                                    aggCoPay = aggCoPay - curCoPay;
                                    aggCoIns = aggCoIns - curCoIns;
                                    aggDeductible = aggDeductible - curDeductible;
                                    aggNotCovered = aggNotCovered - curNotCovered;
                                    aggOverAndBeyond = aggOverAndBeyond - curOverAndBeyond;
                                    //aggTotalPatientLiability = aggTotalPatientLiability - curTotalPatientLiability;
                                }
                                break;


                            case "R":

                                if (String.IsNullOrEmpty(curProcessed))
                                {
                                    hasUnprocessedReversal = true;
                                    if (drAggClaim == null)
                                    {
                                        drAggClaim = drClaim;
                                    }

                                }

                                break;

                            case "N":

                                if (hasUnprocessedAdjustment || (!hasUnprocessedAdjustment && hasUnprocessedReversal))
                                {
                                    if (String.IsNullOrEmpty(curProcessed))
                                    {
                                        hasUnprocessedNew = true;
                                    }
                                    else
                                    {
                                        aggCoPay = aggCoPay - curCoPay;
                                        aggCoIns = aggCoIns - curCoIns;
                                        aggDeductible = aggDeductible - curDeductible;
                                        aggNotCovered = aggNotCovered - curNotCovered;
                                        aggOverAndBeyond = aggOverAndBeyond - curOverAndBeyond;
                                        //aggTotalPatientLiability = aggTotalPatientLiability - curTotalPatientLiability;
                                    }
                                }
                                break;



                            default:
                                break;
                        }
                        #endregion process current row

                        prevClaimNumber = curClaimNumber;
                        prevServiceLineNumber = curServiceLineNumber;


                    }

                    #endregion iterate on the rows



                    #region aggregate
                    if (hasUnprocessedReversal)
                    {

                        #region cancel claims
                        foreach (int id in unprocessedRowIds)
                        {
                            cancelledRowIds.Add(id);
                        }
                        #endregion cancel claims


                       
                        bool sendOutCXCClaim = false;
                        //if (aggCoPay != 0 || aggCoIns != 0 || aggDeductible != 0 || aggNotCovered != 0 || aggOverAndBeyond != 0 || aggTotalPatientLiability != 0)
                        if (aggCoPay != 0 || aggCoIns != 0 || aggDeductible != 0 || aggNotCovered != 0 || aggOverAndBeyond != 0)
                        {
                            sendOutCXCClaim = true;
                        }


                        if (sendOutCXCClaim)
                        {
                            #region insert new row
                            if (hasUnprocessedNew)
                            {
                                aggReimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                            }

                            drAggClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = aggReimbursementType;
                            Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COPAY, aggCoPay);
                            Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COINS, aggCoIns);
                            Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE, aggDeductible);
                            Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_NOT_COVERED, aggNotCovered);
                            Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND, aggOverAndBeyond);
                            Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, 0);
                            //setDoubleValue(drAggClaim, CoreConstants.DBColumn_TotalPatientLiability, aggTotalPatientLiability);

                            drAggClaim[CoreConstants.DBCOLUMN_PROCESSED] = ClaimConstants.CLAIM_PROCESSED_TOBEDONE;
                            drAggClaim[CoreConstants.DBCOLUMN_OWNER] = ClaimConstants.CLAIM_OWNER_CXC;
                            dtClaimsForAggRows.ImportRow(drAggClaim);

                            #endregion insert new row
                        }
                        

                    }
                    else
                    {
                        #region to be processed claims
                        foreach (int id in unprocessedRowIds)
                        {
                            toBeProcessedRowIds.Add(id);
                        }
                        #endregion to be processed claims

                    }

                    #endregion aggregate



                    if (cancelledRowIds != null && cancelledRowIds.Count > 0)
                    {
                        int updateCountForCancelledClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, ClaimConstants.CLAIM_PROCESSED_CANCELLED, cancelledRowIds));
                        processedMsg = "No. of ABCBS Claims (with full history other than HP Pharma) Cancelled = " + updateCountForCancelledClaims;
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);
                    }


                    if (toBeProcessedRowIds != null && toBeProcessedRowIds.Count > 0)
                    {
                        int updateCountForToBeProcessedClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, ClaimConstants.CLAIM_PROCESSED_TOBEDONE, toBeProcessedRowIds,true));
                        processedMsg = "No. of ABCBS Claims (with full history) To Be Processed = " + updateCountForToBeProcessedClaims;
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);
                    }


                    if (dtClaimsForAggRows != null && dtClaimsForAggRows.Rows.Count > 0)
                    {
                        long insertCount = dh.InsertBulkData(dtClaimsForAggRows);
                        processedMsg = "No. of ABCBS CXC Claims (with full history) Inserted = " + insertCount;
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);
                    }
                }

                else
                {
                    processedMsg = "There are no rows to be processed for ABCBS claims with full history.";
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


       

        private string GetSelectSQL()
        {
            StringBuilder selectSQL = new StringBuilder();

            selectSQL.Append(TASC_SQLSource.GenSelectClaimsWithFullHistorySqlForAggregation());
            selectSQL.Append(" ORDER BY ");
            selectSQL.Append(" ClaimNumber, ClaimRecordNum, Id desc ");

            return selectSQL.ToString();
        }
    }
}
