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
    class AggregateClaimStateWithPartialHistory : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(AggregateClaimStateWithPartialHistory));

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
                    double aggAmount = 0d;

                    DataRow drAggClaim = null;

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


                        curCoPay = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COPAY);
                        curCoIns = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_COINS);
                        curDeductible = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
                        curNotCovered = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_NOT_COVERED);
                        curOverAndBeyond = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND);
                        curTotalPatientLiability = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);


                        curProcessed = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROCESSED]);
                        curReimbursementType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]).Trim();
                        #endregion read row data


                        if ((prevClaimNumber != null && prevServiceLineNumber != null)
                            &&
                           (curClaimNumber != prevClaimNumber || curServiceLineNumber != prevServiceLineNumber))
                        {

                      
                             #region aggregate

                                #region cancel claims
                                foreach (int id in unprocessedRowIds)
                                {
                                    cancelledRowIds.Add(id);
                                }
                                #endregion cancel claims


                                if (aggAmount != 0 )
                                {
                               
                                    #region insert new row

                                    drAggClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;


                                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COPAY, 0);
                                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COINS, 0);
                                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE, 0);
                                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_NOT_COVERED, 0);
                                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND, 0);
                                    Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, aggAmount);

                                    drAggClaim[CoreConstants.DBCOLUMN_PROCESSED] = ClaimConstants.CLAIM_PROCESSED_TOBEDONE;
                                    drAggClaim[CoreConstants.DBCOLUMN_OWNER] = ClaimConstants.CLAIM_OWNER_CXC;
                                    dtClaimsForAggRows.ImportRow(drAggClaim);
                                
                                    #endregion insert new row
                                }
                          
                      
                            #endregion aggregate


                            #region reset
                       
                            aggAmount = 0d;
                            drAggClaim = null;

                      
                            unprocessedRowIds = new List<int>();

                            #endregion reset
                        }


                        #region process current row
                  
                        unprocessedRowIds.Add(curId);

                    

                        switch (curReimbursementType)
                        {
                            case "A":
                                aggAmount = aggAmount + curCoPay + curCoIns + curDeductible + curNotCovered + curOverAndBeyond;
                                if (drAggClaim == null)
                                {
                                    drAggClaim = drClaim;
                                }
                              

                                break;
                            case "R":
                                aggAmount = aggAmount + curTotalPatientLiability;
                               if (drAggClaim == null)
                               {
                                   drAggClaim = drClaim;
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
               

                    #region cancel claims
                foreach (int id in unprocessedRowIds)
                {
                    cancelledRowIds.Add(id);
                }
                #endregion cancel claims


                   

                    if (aggAmount != 0)
                    {
                            
                        #region insert new row

                        drAggClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;

                        Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COPAY, 0);
                        Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_COINS, 0);
                        Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE, 0);
                        Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_NOT_COVERED, 0);
                        Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_OVER_AND_BEYOND, 0);
                        Helper.SetDoubleValue(drAggClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY, aggAmount);

                        drAggClaim[CoreConstants.DBCOLUMN_PROCESSED] = ClaimConstants.CLAIM_PROCESSED_TOBEDONE;
                        drAggClaim[CoreConstants.DBCOLUMN_OWNER] = ClaimConstants.CLAIM_OWNER_CXC;
                        dtClaimsForAggRows.ImportRow(drAggClaim);

                        #endregion insert new row
                    }
                    

                     #endregion aggregate



                    if (cancelledRowIds != null && cancelledRowIds.Count > 0)
                    {
                        int updateCountForCancelledClaims = dh.UpdateData(SQLSource.GenUpdateProcessedSqlForClaims(tpaId, ClaimConstants.CLAIM_PROCESSED_CANCELLED, cancelledRowIds));
                        processedMsg = "No. of Claims (with partial history) Cancelled = " + updateCountForCancelledClaims;
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);
                    }


                    if (dtClaimsForAggRows != null && dtClaimsForAggRows.Rows.Count > 0)
                    {
                        long insertCount = dh.InsertBulkData(dtClaimsForAggRows);
                        processedMsg = "No. of CXC Claims (with partial history) Inserted = " + insertCount;
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);
                    }
                } 
                else
                {
                    processedMsg = "There are no rows to be processed for claims with partial history.";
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

            selectSQL.Append(TASC_SQLSource.GenSelectClaimsWithPartialHistorySqlForAggregation());
            selectSQL.Append(" ORDER BY ");
            selectSQL.Append(" ClaimNumber, ClaimRecordNum, Id desc ");

            return selectSQL.ToString();
        }



    }
}

