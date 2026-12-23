using System.Collections.Generic;
using System.Data;
using System.Xml;
using CXC.TASC.Utility;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertBCBSMAClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState   
    {
        private new static readonly ILog log = LogManager.GetLogger(typeof(InsertBCBSMAClaimState));


        protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
            XmlDocument sourceDoc = new XmlDocument();
            sourceDoc.Load(sourceFile);


            IDictionary<int, IDictionary<string, object>> tableData = TASC_Helper.GenerateTableDataFromBCBSMAXml(mapType, sourceDoc, tpaId, carrierId);

            DataTable dtClaim = DataModelHandler.MakeClaimsTable();
            long numberOfRowsAdded = dh.FillDataTable(dtClaim, tableData);
            dtClaim.AcceptChanges();

            return dtClaim;
        }


       
    }
}
