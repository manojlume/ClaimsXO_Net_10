using System;
using System.Collections.Generic;
using System.Data;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class UpdateCoventryClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateCoventryClaimState));

        /// <summary>
        /// A Backout Claim is same as a Reversal Claim. So nothing special needs to be done before aggregation
        /// A Replacement Claim is the aggregation of a Reversal and an Adjustment. So for CXC Aggregation purposes
        /// we need to split a Replacement Claim into a Reversal and an Adjustment before Aggregation.
        /// In order to split a Replacement Claim, a Reversal Claim with negated values of its corresponding New Claim
        /// is added with a Reimbursement Type of 'R'. The existing Replacement Claim which has a Reimburesement Type of 'M' 
        /// is changed to 'A'.
        /// Assumptions: 
        /// 1) There can be either a Replacement or a Backout for a given claim, not both
        /// 2) There can be atmost 1 Replacement for a given claim
        /// 3) There can be atmost 1 Backout for a given claim
        /// Note: Update could have been performed after validation. However Validation ideally shouldn't have to deal with Replacements
        /// which is specific to Coventry.Hence decided to do update before validation. But what this means is that
        /// we would have to consider New Claims corresponding to unprocessed Replacements, regardless of the processed flag of the New claim
        /// For e.g., we will have to use an INVPART New Claim to determine the corresponding Reversal amount if a Replacement claim 
        /// comes in even if the Reversal & Adjustment claims are going to be marked as INVPART. This will enable these claims to 
        /// be re-processed in future if their participant info is corrected in future.
        /// 
        /// </summary>
        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;
            
            try
            {


                String processedMsg = null;

                DataTable dtClaim = dh.GetDataTable(TASC_SQLSource.GenSelectSqlForCoventryReplacements(this.LifeCycle.CarrierId));
                DataTable dtInsertClaim = DataModelHandler.MakeClaimsTable();
                List<int> replacementClaimIds = new List<int>();

            
                string currProcessed = null;
                string currReimbursementType = null;


              
                double deductible = 0;
                double copay = 0;
                double coins = 0;
                double overAndBeyond = 0;
                double notCovered = 0;
                bool hasNew=false;


                if (dtClaim != null && dtClaim.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtClaim.Rows)
                    {
                        currProcessed = Convert.ToString(dr[CoreConstants.DBCOLUMN_PROCESSED]);
                        currReimbursementType = Convert.ToString(dr[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]).Trim();
                        if (currReimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW))
                        {
                            //if New
                            deductible = Helper.GetDoubleValue(dr, CoreConstants.DBCOLUMN_DEDUCTIBLE);
                            copay = Helper.GetDoubleValue(dr, CoreConstants.DBCOLUMN_COPAY);
                            coins = Helper.GetDoubleValue(dr, CoreConstants.DBCOLUMN_COINS);
                            overAndBeyond = Helper.GetDoubleValue(dr, CoreConstants.DBCOLUMN_OVER_AND_BEYOND);
                            notCovered = Helper.GetDoubleValue(dr, CoreConstants.DBCOLUMN_NOT_COVERED);
                            hasNew = true;
                        }
                        else  // if Replacement
                        {

                            if (String.IsNullOrEmpty(currProcessed))
                            {
                                if (hasNew)
                                {
                                    dr[CoreConstants.DBCOLUMN_OWNER] = ClaimConstants.CLAIM_OWNER_CXC;
                                    dr[CoreConstants.DBCOLUMN_DEDUCTIBLE] = -deductible;
                                    dr[CoreConstants.DBCOLUMN_COPAY] = -copay;
                                    dr[CoreConstants.DBCOLUMN_COINS] = -coins;
                                    dr[CoreConstants.DBCOLUMN_OVER_AND_BEYOND] = -overAndBeyond;
                                    dr[CoreConstants.DBCOLUMN_NOT_COVERED] = -notCovered;
                                    dr[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;

                                    // insert reversal
                                    dtInsertClaim.ImportRow(dr);

                                    deductible = 0;
                                    copay = 0;
                                    coins = 0;
                                    overAndBeyond = 0;
                                    notCovered = 0;
                                    hasNew = false;
                                }
                                //mark the Replacement for Adjustment
                                replacementClaimIds.Add(Convert.ToInt32(dr[CoreConstants.DBCOLUMN_ID]));
                            }
                            
                        }
                         
                    }

                    #region insert to db
                    long insertCount = 0;
                    if (replacementClaimIds != null && replacementClaimIds.Count > 0)
                    {
                        insertCount = dh.InsertBulkData(dtInsertClaim);
                    }
                    processedMsg = "No. of Reversal Coventry Claims inserted: " + insertCount;
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                    #endregion insert to db


                    //change reimbursement type to Adjustment for Replacement Rows
                    int updatedRecordCount = 0;
                    if (replacementClaimIds != null && replacementClaimIds.Count > 0)
                    {
                         updatedRecordCount = dh.UpdateData(TASC_SQLSource.GenUpdateReimbursementTypeSqlForCoventryClaim(replacementClaimIds));
                    }
                    processedMsg = "No. of Replacement Coventry Claims whose ReimbursementType is set to Adjustment:" + updatedRecordCount ;
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                   
                }
                else
                {
                    processedMsg = "There are no unprocessed Replacement Coventry Claims.";
                    Console.WriteLine(processedMsg);
                    log.Info(processedMsg);
                }

            }
            catch (Exception ex)
            {
                String errorMsg = "Error in " + this.GetType().Name + ".\r\n" +  ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);
                Helper.SendEmailAlertForException(this.GetType().Name, errorMsg, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
                updateStatus = -1;
            }

            return updateStatus;
        }


    }
}
