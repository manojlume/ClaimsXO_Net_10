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
    class AggregateDentalClaimsState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(AggregateDentalClaimsState));

        protected override int Run()
        {
            int status = 0;
            IDataHandler dh = DataHandler.Instance;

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
                DataTable dtClaims = dh.GetDataTable(GetSelectSQL());
                if (dtClaims != null && dtClaims.Rows.Count > 0)
                {
                    DataTable dtClaimsForAggRows = DataModelHandler.MakeClaimsTable();
                    List<int> cancelledRowIds = new List<int>();
                    List<int> toBeProcessedRowIds = new List<int>();


                    #region init
                    string aggReimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                    
                    double aggTotalPatientLiability = 0d;

                    DataRow drAggClaim = null;
                    
                    bool hasProcessedNew = false;
                    bool hasUnprocessedAdjustmentOrReversal = false;

                   

                    string prevClaimNumber = null;
                    string prevServiceLineNumber = null;


                    string curClaimNumber = null;
                    string curServiceLineNumber = null;
                    int curId = 0;

                   
                    double curTotalPatientLiability = 0d;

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



                        curTotalPatientLiability = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);


                        curProcessed = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROCESSED]);
                        curReimbursementType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]).Trim();
                        #endregion read row data


                        if ((prevClaimNumber != null && prevServiceLineNumber != null)
                            &&
                           (curClaimNumber != prevClaimNumber || curServiceLineNumber != prevServiceLineNumber))
                        {

                            #region aggregate

                            if (hasUnprocessedAdjustmentOrReversal)
                            {

                                #region cancel claims
                                foreach (int id in unprocessedRowIds)
                                {
                                    cancelledRowIds.Add(id);
                                }
                                #endregion cancel claims



                                bool sendOutCXCClaim = false;
                                if (aggTotalPatientLiability != 0)
                                {
                                    sendOutCXCClaim = true;
                                }


                                if (sendOutCXCClaim)
                                {
                                    #region insert new row
                                    if (!hasProcessedNew)
                                    {
                                        aggReimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                                    }

                                    drAggClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = aggReimbursementType;

                                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, aggTotalPatientLiability);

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
                            
                            aggTotalPatientLiability = 0d;
                            drAggClaim = null;
                            
                            hasProcessedNew = false;
                            hasUnprocessedAdjustmentOrReversal = false;
                           
                            unprocessedRowIds = new List<int>();

                            #endregion reset
                        }


                        #region process current row
                        if (String.IsNullOrEmpty(curProcessed))
                        {
                            if (curReimbursementType.Equals("A") || curReimbursementType.Equals("R"))
                            {
                                hasUnprocessedAdjustmentOrReversal = true;
                            }
                            unprocessedRowIds.Add(curId);
                            aggTotalPatientLiability = aggTotalPatientLiability + curTotalPatientLiability;
                            if (drAggClaim == null)
                            {
                                drAggClaim = drClaim;
                            }
                        }
                        else
                        {
                            if (curReimbursementType.Equals("N"))
                            {
                                hasProcessedNew = true;
                            }
                        }

                        #endregion process current row

                        prevClaimNumber = curClaimNumber;
                        prevServiceLineNumber = curServiceLineNumber;


                    }

                    #endregion iterate on the rows



                    #region aggregate

                    if (hasUnprocessedAdjustmentOrReversal)
                    {

                        #region cancel claims
                        foreach (int id in unprocessedRowIds)
                        {
                            cancelledRowIds.Add(id);
                        }
                        #endregion cancel claims



                        bool sendOutCXCClaim = false;
                        if (aggTotalPatientLiability != 0)
                        {
                            sendOutCXCClaim = true;
                        }


                        if (sendOutCXCClaim)
                        {
                            #region insert new row
                            if (!hasProcessedNew)
                            {
                                aggReimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
                            }

                            drAggClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = aggReimbursementType;

                            Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, aggTotalPatientLiability);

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
                        processedMsg = "No. of Dental Claims Cancelled = " + updateCountForCancelledClaims;
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);
                    }


                    if (toBeProcessedRowIds != null && toBeProcessedRowIds.Count > 0)
                    {
                        int updateCountForToBeProcessedClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, ClaimConstants.CLAIM_PROCESSED_TOBEDONE, toBeProcessedRowIds,true));
                        processedMsg ="No. of Dental Claims To Be Processed = " + updateCountForToBeProcessedClaims;
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);
                    }


                    if (dtClaimsForAggRows != null && dtClaimsForAggRows.Rows.Count > 0)
                    {
                        long insertCount = dh.InsertBulkData(dtClaimsForAggRows);
                        processedMsg ="No. of Dental Claims Inserted = " + insertCount;
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);
                    }
                }

                else
                {
                    processedMsg = "There are no rows to be processed for Dental Claims.";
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

            selectSQL.Append(TASC_SQLSource.GenSelectDentalClaimsSqlForAggregation());
            selectSQL.Append(" ORDER BY ");
            selectSQL.Append(" ClaimNumber, ClaimRecordNum, Id desc ");

            return selectSQL.ToString();
        }


       
    }
}
