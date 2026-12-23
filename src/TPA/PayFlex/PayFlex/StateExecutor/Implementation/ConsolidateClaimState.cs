using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class ConsolidateClaimState : LifeCycleStateExecutor
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(ConsolidateClaimState));
        protected string tpaId = null;
        IDataHandler dh = DataHandler.Instance;


        protected override int Run()
        {
            int insertStatus = 0;
            StringBuilder processedMsg = null;
            tpaId = this.LifeCycle.TPAId;
            string carrierId = this.LifeCycle.CarrierId;
            string state = this.LifeCycle.State;
            try
            {
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs

                DataTable dtConsolidateClaims = DataModelHandler.MakeConsolidatedClaimTable();

                DataTable dtAllGroupedClaimsLineForConsolidation = dh.GetDataTable(PayFlex_SQLSource.GenSelectAllGroupedClaimsLineForConsolidation(tpaId, CheckIgnoreCoPayFlagValue(tpaId, carrierId, state)));
                dtAllGroupedClaimsLineForConsolidation.Columns.Add(CoreConstants.DBCOLUMN_TPA_ID);

                ConsolidateClaimsLine(dtAllGroupedClaimsLineForConsolidation, dtConsolidateClaims);

                #region insert to db

                long insertCount = dh.InsertBulkData(dtConsolidateClaims);

                processedMsg = new StringBuilder("No. of Rows inserted in consolidatedClaim table : ").Append(insertCount);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());

                #endregion insert to db

                #region set proceesed field as consolidate in claim table.

                int updateCountForConsolidatedClaims = dh.UpdateData(PayFlex_SQLSource.GenUpdateProcessedSqlForConsolidatedClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to CONSOLIDATED for ").Append(updateCountForConsolidatedClaims).Append(" Claim Lines");
                log.Info(processedMsg);
                Console.WriteLine(processedMsg);


                #endregion



            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                insertStatus = -1;
            }
            return insertStatus;
        }

        private void ConsolidateClaimsLine(DataTable dtAllGroupedClaimsLineForConsolidation, DataTable dtConsolidateClaims)
        {
            string prevClaim = null;
            string currClaim = null; ;
            IList<int> toBeDeletedRows = new List<int>();
            int prevIndex = 0;

            for (int claimIndex = 0; claimIndex < dtAllGroupedClaimsLineForConsolidation.Rows.Count; claimIndex++)
            {

                DataRow drAllGroupedClaimsLineForConsolidation = dtAllGroupedClaimsLineForConsolidation.Rows[claimIndex];

                string carrierId = Helper.GetStringValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_CARRIER_ID);
                string channel = Helper.GetStringValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_CHANNEL);
                string ein = Helper.GetStringValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_EIN);
                string claimNumber = Helper.GetStringValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                string serviceFromDate = Helper.GetStringValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_SERVICE_FROM);

                currClaim = carrierId + "_" + channel + "_" + ein + "_" + claimNumber + "_" + serviceFromDate;

                if (prevClaim != null && prevClaim == currClaim)
                {
                    DataRow drMasterClaimRow = dtAllGroupedClaimsLineForConsolidation.Rows[prevIndex];
                    //add the amounts
                    drMasterClaimRow[CoreConstants.DBCOLUMN_COPAY] = Helper.GetDoubleValue(drMasterClaimRow, CoreConstants.DBCOLUMN_COPAY) + Helper.GetDoubleValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_COPAY);
                    drMasterClaimRow[CoreConstants.DBCOLUMN_DEDUCTIBLE] = Helper.GetDoubleValue(drMasterClaimRow, CoreConstants.DBCOLUMN_DEDUCTIBLE) + Helper.GetDoubleValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_DEDUCTIBLE);
                    drMasterClaimRow[CoreConstants.DBCOLUMN_COINS] = Helper.GetDoubleValue(drMasterClaimRow, CoreConstants.DBCOLUMN_COINS) + Helper.GetDoubleValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_COINS);
                    drMasterClaimRow[CoreConstants.DBCOLUMN_OTHERPR] = Helper.GetDoubleValue(drMasterClaimRow, CoreConstants.DBCOLUMN_OTHERPR) + Helper.GetDoubleValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_OTHERPR);
                    drMasterClaimRow[CoreConstants.DBCOLUMN_BALANCE_AMOUNT] = Helper.GetDoubleValue(drMasterClaimRow, CoreConstants.DBCOLUMN_BALANCE_AMOUNT) + Helper.GetDoubleValue(drAllGroupedClaimsLineForConsolidation, CoreConstants.DBCOLUMN_BALANCE_AMOUNT);


                    toBeDeletedRows.Add(claimIndex);
                }
                else
                {
                    drAllGroupedClaimsLineForConsolidation[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                    prevIndex = claimIndex;
                    prevClaim = currClaim;
                }
            }


            foreach (int claimDeletedIndex in toBeDeletedRows)
            {
                dtAllGroupedClaimsLineForConsolidation.Rows[claimDeletedIndex].Delete();

            }
            dtAllGroupedClaimsLineForConsolidation.AcceptChanges();

            dh.FillDataTable(dtAllGroupedClaimsLineForConsolidation, dtConsolidateClaims);



        }


        private static bool CheckIgnoreCoPayFlagValue(string tpaId, string carrierId, string state)
        {
            string ignoreCopayStr = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_FLAGS), PayFlex_Constants.CONFIG_FLAG_FOR_IGNORE_COPAY, false);
            if (!String.IsNullOrEmpty(ignoreCopayStr))
            {
                return Convert.ToBoolean(ignoreCopayStr);
            }
            return false;
        }
    }




}
