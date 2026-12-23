
using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertCoventryClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {

        protected new static ILog log = LogManager.GetLogger(typeof(InsertCoventryClaimState));
                     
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

        //    for (int i = 0; i < tableData.Count; i++)
        //    {
        //        TrimAmountColumns(tableData[i]);
        //    }

        //    DataTable dtClaim = DataModelHandler.MakeClaimsTable();
        //    long numberOfRowsAdded = dh.FillDataTable(dtClaim, tableData, CoreConstants.DATE_FORMAT_YEAR_LAST);

        //    return dtClaim;

        //}


        //private void TrimAmountColumns( IDictionary<string, object> map)
        //{
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_AMOUNT_CHARGED, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_AMOUNT_ALLOWED, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_DEDUCTIBLE, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_COPAY, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_COINS, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_OVER_AND_BEYOND, map);
        //    TrimAmountColumns(CoreConstants.DBCOLUMN_NOT_COVERED, map);
        //}
        

        //private void TrimAmountColumns(string columnName, IDictionary<string, object> map)
        //{
        //    string strVal = Convert.ToString(map[columnName]);
        //    if (!String.IsNullOrEmpty(strVal) && strVal.Contains("-"))
        //    {
        //        string newStrVal = "0";
        //        int index = -1;
        //        for (int i = 0; i < strVal.Length; i++)
        //        {
        //            if (!strVal[i].Equals('0'))
        //            {
        //                index = i;
        //                break;
        //            }
        //        }
        //        if (index >= 0)
        //        {
        //            newStrVal = strVal.Substring(index);
        //        }
        //        map[columnName] = newStrVal;
        //    }
            
            
        //}

        
        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            
            SetPatientId(drClaim);

            SetClaimNumber(drClaim);

            SetServiceType(drClaim);

            SetReimbursementType(drClaim);

            SetClaimType(drClaim);


            SetProviderInfo(drClaim);

            SetPayTheProvider(drClaim);

            //ApplyImpliedDecimal(drClaim);
        }

        
     

        private void SetPatientId(DataRow drClaim)
        {
            string payorId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAYOR_ID, true);
            string dependencyCode = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_DEPENDENCY_CODE, true);

            string patientId = new StringBuilder(payorId).Append(dependencyCode).ToString();
            drClaim[CoreConstants.DBCOLUMN_PATIENT_ID] = patientId;
        }



        private void SetClaimNumber(DataRow drClaim)
        {
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE, true);
            string claimRefNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER, true);
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER, true);

            switch (adjustmentType)
            {

                case "B":
                    claimNumber = claimRefNumber;
                    break;
                case "R":
                    claimNumber = claimRefNumber;
                    break;

                default:
                    break;
            }

            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = claimNumber.Substring(4);

            if (!String.IsNullOrEmpty(claimRefNumber) && !claimRefNumber.Equals("0"))
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER] = claimRefNumber.Substring(4);
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER] = DBNull.Value;
            }
        }


        private void SetServiceType(DataRow drClaim)
        {
            string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);
             if (serviceType.ToUpper().Equals(TASC_Constants.CLAIM_INDICATOR_FOR_COVENTRY_SERVICETYPE_PHARMA))
             {
                 serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
             }
             else
             {
                 serviceType = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
             }
             drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;

        }


        private void SetReimbursementType(DataRow drClaim)
        {

            string adjustmentType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            if (adjustmentType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_COVENTRY_REIMBURSEMENTTYPE_REVERSAL))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }
            else if (adjustmentType.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_COVENTRY_REIMBURSEMENTTYPE_REPLACEMENT))
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REPLACEMENT;
            }
            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

        }


        // Note : When IsCoveredFlag is "N", NotCovered amt is set in Carrier feed. The amount is mapped in NotCovered column in Db for 'N','A' & 'R'
        // Mark 'N' & 'A' claim with IsCoveredFlag as "Denied". Also set QME to "?" so that it gets included in CXC generated Automated claims xml
        // Reversal claim with IsCoveredFlag is a Reversal of a Denied Claim. This would be flagged as REVDEN during Validate and therefore not sent down
        private void SetClaimType(DataRow drClaim)
        {
            string reimbursementType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE]);
            string isCovered = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROGRAM]);
           
            if (isCovered.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_COVENTRY_COVERED_NO))
            {
                if (reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW) || reimbursementType.Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_DENIED;
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECEIPT_TYPE] = ClaimConstants.CLAIM_DENIED;
                    drClaim[CoreConstants.DBCOLUMN_QME] = ClaimConstants.CLAIM_QME_UNKNOWN;
                }
            }
               
            
        }
        

        //private void ApplyImpliedDecimal(DataRow drClaim)
        //{

        //    double value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = value / 100;
        //    }

        //    value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_COPAY]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_COPAY] = value / 100;
        //    }

        //    value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_COINS]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_COINS] = value / 100;
        //    }

        //    value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_NOT_COVERED]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_NOT_COVERED] = value / 100;
        //    }

        //    value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_OVER_AND_BEYOND]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_OVER_AND_BEYOND] = value / 100;
        //    }


        //    value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_AMOUNT_ALLOWED]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_AMOUNT_ALLOWED] = value / 100;
        //    }

        //    value = Convert.ToDouble(drClaim[CoreConstants.DBCOLUMN_AMOUNT_CHARGED]);
        //    if (value != 0)
        //    {
        //        drClaim[CoreConstants.DBCOLUMN_AMOUNT_CHARGED] = value / 100;
        //    }
        //}


        private void SetPayTheProvider(DataRow drClaim)
        {
            string payTheProvider = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER]);
            string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);

            if (!serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA) && !String.IsNullOrEmpty(payTheProvider))
            {
                if (payTheProvider.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_COVENTRY_PAYTHEPROVIDER_YES))
                {
                    payTheProvider = ClaimConstants.CLAIM_PAYTHEPROVIDER_YES;
                }
                else if (payTheProvider.Equals(TASC_Constants.CLAIM_INDICATOR_FOR_COVENTRY_PAYTHEPROVIDER_NO))
                {
                    payTheProvider = ClaimConstants.CLAIM_PAYTHEPROVIDER_NO;
                }
                drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = payTheProvider;
            }
            else
            {
                drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = ClaimConstants.CLAIM_PAYTHEPROVIDER_NO;
            }
        }


        private void SetProviderInfo(DataRow drClaim)
        {

            string providerAddress2 = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2]);
            if (providerAddress2 != null && providerAddress2.Equals("-"))
            {
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] = DBNull.Value;
            }


            string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
            StringBuilder provider = new StringBuilder();
            if (!String.IsNullOrEmpty(providerFirstName))
            {
                provider.Append(providerFirstName.Trim());
            }

            string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]);
            if (!String.IsNullOrEmpty(providerLastName))
            {
                provider.Append(" ").Append(providerLastName.Trim());
            }

       
            string providerName = provider.ToString().Trim();
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerName;
        }
       
    }
}
