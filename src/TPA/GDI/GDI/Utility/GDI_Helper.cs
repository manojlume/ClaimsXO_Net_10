using System;
using System.Data;
using System.Text;
using System.Linq;
using CXCCore;
using System.Collections.Generic;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;

namespace CXC.GDI.Utility
{
    public static class GDI_Helper 
    {

       

       public static double GetDoubleValue(object objValue)
       {
           double resultValue = 0;

           if (objValue != DBNull.Value)
           {
               resultValue = Convert.ToDouble(objValue);
           }
           return resultValue;
       }



       public static string GetDateValueAsString(object objValue)
       {
           string dateValue = null;

           if (objValue != DBNull.Value)
           {
               string strValue = Convert.ToString(objValue);
               if (!String.IsNullOrEmpty(strValue))
               {
                   dateValue = Convert.ToString(objValue);
               }
           }
           return dateValue;
       }
        

       public static DateTime? GetFileDate(DataTable dtClaim)
       {
           DateTime? fileDateOfFirstRow = null;
           if (dtClaim != null && dtClaim.Rows.Count > 0)
           {
               string sourceFileName = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);
               if (!sourceFileName.ToUpper().Contains(GDI_Constants.PATTERN_REPROCESS))
               {
                   fileDateOfFirstRow = Convert.ToDateTime(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SOURCE_FILE_DATE]);
               }
           }
           return fileDateOfFirstRow;
       }


       public static void SplitClaim(DataRow drClaim, DataTable dtSplitClaim)
       {
           bool hasDeductible = SetDeductible(drClaim, dtSplitClaim);
           bool hasCoins = SetCoinsurance(drClaim, dtSplitClaim, hasDeductible);
           SetCopay(drClaim, dtSplitClaim, hasDeductible, hasCoins);
       }
        

       private static bool SetDeductible(DataRow drClaim, DataTable dtSplitClaim)
       {
           bool hasDeductible = false;

           double deductible = GDI_Helper.GetDoubleValue(drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE]);
           if (deductible != 0)
           {
 
                drClaim[GDI_Constants.DBCOLUMN_CLAIM_TYPE] = GDI_Constants.CLAIM_TYPE_DEDUCTIBLE;
                drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = deductible;
                hasDeductible = true;
                
           }
           return hasDeductible;
       }


       private static bool SetCoinsurance(DataRow drClaim, DataTable dtSplitClaim, bool hasDeductible)
       {
           bool hasCoinsurance = false;
           double coins = GDI_Helper.GetDoubleValue(drClaim[CoreConstants.DBCOLUMN_COINS]);
           if (coins != 0)
           {
               DataRow drCoinsRow = drClaim;
               if (hasDeductible)
               {
                   dtSplitClaim.ImportRow(drClaim);
                   drCoinsRow = dtSplitClaim.Rows[dtSplitClaim.Rows.Count - 1];
               }

               drCoinsRow[GDI_Constants.DBCOLUMN_CLAIM_TYPE] = GDI_Constants.CLAIM_TYPE_COINSURANCE;
               drCoinsRow[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = coins;
               hasCoinsurance = true;
           }

           return hasCoinsurance;
       }


       private static bool SetCopay(DataRow drClaim, DataTable dtSplitClaim, bool hasDeductible, bool hasCoinsurance)
       {

           bool hasCopay = false;

           double copay = GDI_Helper.GetDoubleValue(drClaim[CoreConstants.DBCOLUMN_COPAY]);
           if (copay != 0)
           {
                DataRow drCopayRow = drClaim;
                if (hasDeductible || hasCoinsurance)
                {
                    dtSplitClaim.ImportRow(drClaim);
                    drCopayRow = dtSplitClaim.Rows[dtSplitClaim.Rows.Count - 1];
                }

                drCopayRow[GDI_Constants.DBCOLUMN_CLAIM_TYPE] = GDI_Constants.CLAIM_TYPE_COPAY;
                drCopayRow[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY] = copay;
                hasCopay=true;
              
           }
           return hasCopay;
       }

       public static void SetProviderInfo(DataRow drClaim)
       {
           string providerName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME]);
           string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
           string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]); 

           if (String.IsNullOrEmpty(providerName))
           {
                string providerNameStr = string.Empty;
                 
                providerFirstName =  RemoveAdditionalSpaces(providerFirstName);                 
                providerLastName= RemoveAdditionalSpaces(providerLastName);

                providerNameStr = providerFirstName + " " + providerLastName;
                if (providerNameStr.Length > 0)
                {
                   drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerNameStr.Trim();
                }
           }          
       }

        private static string RemoveAdditionalSpaces(string providerName)
        {
            StringBuilder providerNameStr = new StringBuilder();
            string[] providerNamesarr = providerName.Split(' ');
            foreach (string name in providerNamesarr)
            {
                if (!String.IsNullOrEmpty(name))
                {
                    if (providerNameStr.Length > 0)
                    {
                        providerNameStr.Append(" ");
                    }
                    providerNameStr.Append(name);
                }
            }
            return providerNameStr.ToString();
        }
 

        public static void SeparateMiddleNameFromFirstName(DataRow drEntity, string columnNameForFirstName, string columnNameForMiddleName)
        {
            string firstName = Helper.GetStringValue(drEntity, columnNameForFirstName);
            string[] firstNameParts = firstName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (firstNameParts.Length > 1)
            {
                string lastPart = firstNameParts[firstNameParts.Length - 1];

                if (String.Compare(lastPart.Substring(lastPart.Length - 1), ".") == 0)
                {
                    lastPart = lastPart.Substring(0, lastPart.Length - 1).Trim();
                }

                if (lastPart.Length.Equals(1))
                {
                    drEntity[columnNameForFirstName] = firstNameParts[0];
                    drEntity[columnNameForMiddleName] = lastPart;
                }

            }
        }



         

    }
}
