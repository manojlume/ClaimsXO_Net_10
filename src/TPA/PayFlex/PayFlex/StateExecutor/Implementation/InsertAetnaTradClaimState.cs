using System;
using CXCCore;
using CXCCore.Utility;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using log4net;
using System.Data;


namespace CXC.PayFlex.StateExecutor.Implementation  
{
    public class InsertAetnaTradClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertAetnaTradClaimState));
        
       protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
       {
           DataTable dtClaimFeed = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, carrierId);

           SetPatientRespAmt(dtClaimFeed);
           dh.GetTableColumns(dtClaimFeed, mapType);

           DataTable dtClaim = DataModelHandler.MakeClaimsTable();
           long numberOfRowsAdded = dh.FillDataTable(dtClaimFeed, dtClaim, dateFormatInSourceFile);

           return dtClaim;

       }
        
       private void SetPatientRespAmt(DataTable dtClaimFeed)
       { 
           
           double totalPatientRespAmt ;
           foreach (DataRow dr in dtClaimFeed.Rows)
           {
               totalPatientRespAmt = Helper.GetDoubleValue(dr, PayFlex_Constants.COLUMN_ACAS_PATIENT_RESP_AMT);

               for (int startIndex = 1; startIndex < 50; startIndex = startIndex + 1)
               {//sum up all the 50 columns for patient resp amt
                   totalPatientRespAmt = totalPatientRespAmt + Helper.GetDoubleValue(dr, PayFlex_Constants.COLUMN_ACAS_PATIENT_RESP_AMT + '_' + startIndex);
               }
               //Asssign the sum to the first ACAS_PATIENT_RESP_AMT field. This field will be mapped to OtherPr column in claim table
               dr[PayFlex_Constants.COLUMN_ACAS_PATIENT_RESP_AMT] = totalPatientRespAmt;

           }
       }


       protected override void MassageClaimBeforeInsert(DataRow drClaim)
       {
           FormatPayorID(drClaim);
           //SetServiceType(drClaim);
           drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
           RemoveDoubleQuotesFromName(drClaim);
           SetReimbursementType(drClaim);
       }

       private void FormatPayorID(DataRow drClaim)
       {
           string payorid = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID, trim: true);  
         
           if (payorid.Length > 9)
           {
               if (payorid.StartsWith("0"))
               {
                   drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = payorid.Substring(1, 9);
               }
           }
           else
           {
               if(payorid.Length!=9)
               {
                   drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = payorid.PadLeft(9, '0');
               }
           }
       }
       private void RemoveDoubleQuotesFromName(DataRow drClaim)
       {
           drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME).Replace("\"", string.Empty).Trim();
           drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME] = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME).Replace("\"", string.Empty).Trim();
           drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME] = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME).Replace("\"", string.Empty).Trim();
       }
       

       private void SetReimbursementType(DataRow drClaim)
       {
            
           string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

           if (adjustmentType == PayFlex_Constants.CLAIM_INDICATOR_FOR_AETNA_TRAD_ADJUSTMENT_TYPE_YES)
           {
               drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
           }
            
       }

    }
}
