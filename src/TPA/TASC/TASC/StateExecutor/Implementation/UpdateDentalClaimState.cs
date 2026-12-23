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
    public class UpdateDentalClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateDentalClaimState));

        protected override int Run()
        {
            int updateStatus = 0;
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



                int updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenUpdateReversalReimbursementTypeForDentalXlsClaimsSql(tpaId));
                string processedMsg = "Set ReimbursementType to R for " + updatedRecordCount + " negative dental xls claims.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenUpdateReimbursementTypeForDentalXlsClaimsWithAPastSql(tpaId));
                processedMsg = "Set ReimbursementType to A for " + updatedRecordCount + " dental xls claims with a past.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                string prevClaimNumber = null;
                string prevServiceLineNumber = null;


                string curClaimNumber = null;
                string curServiceLineNumber = null;
                int curId = 0;
                int prevId = 0;
                double curTotalPatientLiability = 0d;
                string curReimbursementType = null;

                DataTable dtClaims = dh.GetDataTable(TASC_SQLSource.GenDentalXlsClaimsWithUnprocessedNewSelectSql(tpaId));
                List<int> unprocessedRowIds = new List<int>();
                List<int> adjustmentRowIds = new List<int>();
                if (dtClaims != null && dtClaims.Rows.Count > 0)
                {
                    foreach (DataRow drClaim in dtClaims.Rows)
                    {

                        #region read row data

                        curClaimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                        curServiceLineNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER]);
                        curId = Convert.ToInt32(drClaim[CoreConstants.DBCOLUMN_ID]);

                        curTotalPatientLiability = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);
                        curReimbursementType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]).Trim();
                        #endregion read row data


                        if ((prevClaimNumber != null && prevServiceLineNumber != null)
                              &&
                             (curClaimNumber != prevClaimNumber || curServiceLineNumber != prevServiceLineNumber))
                        {

                            #region adjustment claims
                            unprocessedRowIds.Remove(prevId);
                            foreach (int id in unprocessedRowIds)
                            {
                                adjustmentRowIds.Add(id);
                            }
                            #endregion adjustment claims


                            #region reset
                            unprocessedRowIds = new List<int>();
                            #endregion reset


                        }

                        unprocessedRowIds.Add(curId);
                        prevClaimNumber = curClaimNumber;
                        prevServiceLineNumber = curServiceLineNumber;
                        prevId = curId;
                    }

                }

                #region adjustment claims
                unprocessedRowIds.Remove(prevId);
                foreach (int id in unprocessedRowIds)
                {
                    adjustmentRowIds.Add(id);
                }
                #endregion adjustment claims

                int updateCountForAdjustmentClaims = 0;
                if (adjustmentRowIds != null && adjustmentRowIds.Count > 0)
                {
                    updateCountForAdjustmentClaims = dh.UpdateData(SQLSource.GenUpdateReimbursementSqlForClaims(tpaId, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT, adjustmentRowIds));

                }
                processedMsg = "Set ReimbursementType to A for " + updateCountForAdjustmentClaims + " dental xls claims without a past.";
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + ".\r\n" + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                updateStatus = -1;
            }

            return updateStatus;
        }



      

    }
}
