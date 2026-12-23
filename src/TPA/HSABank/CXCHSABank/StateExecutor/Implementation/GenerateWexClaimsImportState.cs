using CXC.HSABank.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CXC.HSABank.StateExecutor.Implementation
{
    class GenerateWexClaimsImportState : CXCCore.StateExecutor.Implementation.GenerateMultipleLH1ClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateWexClaimsImportState));

        protected override SqlWithParameters GetSelectSql(string targetInstanceId)
        {
            //Note: This override is required since HSABank requires WEX Claims import files consolidated at Claim level
            SqlWithParameters sqlWithParameters = HSABank_SQLSource.GenSelectSqlForTPAClaimsImport(this.LifeCycle.TPAId, targetInstanceId, this.carrierId, this.serviceType, this.ein);
            return sqlWithParameters;
        }

        protected override void AddAdditionalColumns(DataTable dtClaim)
        {
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_PATIENT_SSN, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_DATE, DataModelHandler.DataColumnType.STRINGTYPE);
        }


        protected override void UpdateProcessedClaims(IDataHandler dh, string targetInstanceId, HashSet<int> processedClaims)
        {
            //Note: This override is required since in-memory claims data is at claim level (and not at line level) and we therefore do not have the CXC IDs of the claims included in this import file for this WEX instance.
            //In  this cas,e processedClaims param will be ignored. it is expected to be null or empty anyways. So only targetInstanceId param is used.
            int updateCountForToBeProcessedClaims = dh.UpdateData(HSABank_SQLSource.GenUpdateProcessedSqlForClaimsIncludedInImportFile(this.LifeCycle.TPAId, targetInstanceId, this.carrierId, this.serviceType, this.ein));
            StringBuilder processedMsg = new StringBuilder("Set Processed to Y for ").Append(updateCountForToBeProcessedClaims).Append(" Claims.");
            Helper.LogAndOrWriteToConsole(log, processedMsg);

        }


    }
}