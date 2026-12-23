using System;
using System.Data;
using CXCCore;
using CXCSecurity.Source.Implementation;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertIHSClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertIHSClaimState));

        //private int lastClaimNumberSuffix = 0;
        private static string claimNumberPrefix = String.Format("{0:yyyyMMddHHmmss}", DateTime.Now);
        Security cxcSecurity = new Security();
        //protected override int Run( )
        //{
           
        //    log=LogManager.GetLogger(this.GetType().Name);
        //    Init(CoreConstants.FILE_EXTN_TXT, null, null, true, true); 
        //    return base.Run();
        //}
        

        //protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        //{
        //    XmlDocument sourceDoc = Helper.ConvertClaimToXml(sourceFile, fileExtn, layoutFile, tpaId,carrierId);
        //    IDictionary<int, IDictionary<string, object>> tableData = dh.GenerateTableDataFromXml(mapType, sourceDoc, "Claim");

           
        //    DataTable dtClaim = DataModelHandler.MakeClaimsTable();
        //    long numberOfRowsAdded = dh.FillDataTable(dtClaim, tableData, CoreConstants.DATE_FORMAT_YEAR_LAST);

        //    return dtClaim;

        //}


        

        
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetServiceType(drClaim);

            //SetClaimNumber(drClaim);
                       
            //SetReimbursementType(drClaim);

            //ApplyImpliedDecimal(drClaim);

            SetPatientInfo(drClaim);

            //drClaim[CoreConstants.DBCOLUMN_SERVICE_TO] = drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM];
        }


        private void SetPatientInfo(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME];
            //string employeeFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME]);
            //if (!String.IsNullOrEmpty(employeeFirstName))
            //{
            //    employeeFirstName = employeeFirstName.Trim();
            //    employeeFirstName = cxcSecurity.Encrypt(employeeFirstName.ToUpper());
            //    drClaim[TASC_Constants.DBCOLUMN_EMPLOYEE_FIRST_NAME] = employeeFirstName;
                
            //}


            drClaim[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = drClaim[CoreConstants.DBCOLUMN_EMPLOYEE_LAST_NAME];
            //string employeeLastName = Convert.ToString(drClaim[TASC_Constants.DBCOLUMN_EMPLOYEE_LAST_NAME]);
            //if (!String.IsNullOrEmpty(employeeLastName))
            //{
            //    employeeLastName = employeeLastName.Trim();
            //    employeeLastName = cxcSecurity.Encrypt(employeeLastName.ToUpper());
            //    drClaim[TASC_Constants.DBCOLUMN_EMPLOYEE_LAST_NAME] = employeeLastName;
            //}
        }


        //private void SecureData(DataTable dt)
        //{
        //    Security cxcSecurity = new Security();
        //    string decryptedValue = null;
        //    String encryptedValue = null;

        //    List<string> toBeEncrptedColumns = new List<string>();
        //    toBeEncrptedColumns.Add(TASC_Constants.DBCOLUMN_EMPLOYEE_FIRST_NAME);
        //    toBeEncrptedColumns.Add(TASC_Constants.DBCOLUMN_EMPLOYEE_LAST_NAME);

        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        foreach (String columnName in toBeEncrptedColumns)
        //        {
        //            if (dt.Columns.Contains(columnName))
        //            {
        //                object dataValue = dr[columnName];
        //                if (dataValue != null)
        //                {
        //                    decryptedValue = Convert.ToString(dataValue);
        //                    encryptedValue = cxcSecurity.Encrypt(decryptedValue.ToUpper());
        //                    dr[columnName] = encryptedValue;
        //                }
        //            }

        //        }
        //    }
        //}


        //private void SetClaimNumber(DataRow drClaim)
        //{
        //    //Generated ClaimNumber would be todaysdate + servicetype+ row number in claim file + 
        //    lastClaimNumberSuffix++;
        //    string claimNumberSuffix = lastClaimNumberSuffix.ToString().PadLeft(5, '0');

        //    string servicetype = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
        //    StringBuilder claimNumber = new StringBuilder(claimNumberPrefix).Append(servicetype).Append(claimNumberSuffix);
        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]=claimNumber.ToString();
        //    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = ClaimConstants.CLAIM_DEFAULT_SERVICE_NUMBER;
        //}


        private void SetServiceType(DataRow drClaim)
        {
            string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
            if (serviceType.ToUpper().Equals(TASC_Constants.CLAIM_INDICATOR_FOR_IHS_SERVICETYPE_PHARMA))
             {
                 serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
             }
             else
             {
                 serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_DEPENDENT_CARE;
             }
             drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;

        }


        //private void SetReimbursementType(DataRow drClaim)
        //{
        //    //Assumption is that all IHS claims will be new claims.
        //    string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
        //    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        //}



        //private void ApplyImpliedDecimal(DataRow drClaim)
        //{

        //    double value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_COPAY]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_COPAY] = value / 100;
        //    }

        //}


       


       
       
    }
}
