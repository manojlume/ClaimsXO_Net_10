using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml;
using CXC.TASC.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;


namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertABCBSClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertABCBSClaimState));

        
        protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
              XmlDocument sourceDoc = new XmlDocument();
              sourceDoc.Load(sourceFile);


            IDictionary<int, IDictionary<string, object>> tableData = TASC_Helper.GenerateTableDataFromABCBSXml(mapType, sourceDoc, tpaId, carrierId);

            DataTable dtClaim = DataModelHandler.MakeClaimsTable();
            
            long numberOfRowsAdded = dh.FillDataTable(dtClaim, tableData);
            dtClaim.AcceptChanges();

            return dtClaim;
        }


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            string claimNumber= Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            
         

            string claimReceiptType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE]);
            string reimbursementType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]);
            double otherPR = Helper.GetDoubleValue(drClaim, CoreConstants.DBCOLUMN_OTHERPR);

            if (claimReceiptType.Equals(ClaimConstants.CLAIM_DENIED_NO))
            {
                if (reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
                {
                    drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = otherPR;
                    drClaim[CoreConstants.DBCOLUMN_OTHERPR] = DBNull.Value;
                }
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_NOT_COVERED] = otherPR;
                drClaim[CoreConstants.DBCOLUMN_OTHERPR] = DBNull.Value;
            }
        }


        protected override void MassageClaimsAfterInsert(IDataHandler dh, string tpaId, string carrierId, string serviceType, string ein)
        {
            int updateCountForEIN = dh.UpdateData(SQLSource.GenUpdateEINSql(tpaId, carrierId));
            StringBuilder processedMsg = new StringBuilder( "Updated EIN for ").Append(updateCountForEIN).Append(" rows");
            log.Info(processedMsg.ToString());
            Console.WriteLine(processedMsg.ToString());
        }
    }
}
