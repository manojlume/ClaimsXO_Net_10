using CXCCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.ABG.Utility
{
    public static class ABG_Helper
    {
        public static string GetServiceCatergoryCode(string serviceType, bool providerIsInNetwork, string expenseCategoryColumn)
        {
            StringBuilder serviceCategoryCode = new StringBuilder(ABG_Constants.ALG_SERVICE_CATEGORY_CODE_PART_PREFIX);

            #region Append inNetwork based Part

            if (providerIsInNetwork)
            {
                serviceCategoryCode.Append(ABG_Constants.ALG_SERVICE_CATEGORY_CODE_PART_IN_NETWORK_YES);

            }
            else
            {
                serviceCategoryCode.Append(ABG_Constants.ALG_SERVICE_CATEGORY_CODE_PART_IN_NETWORK_NO);
            }

            #endregion

            #region Append ServiceType based Part

            if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH) == 0)
            {
                serviceCategoryCode.Append(ABG_Constants.ALG_SERVICE_CATEGORY_CODE_PART_CHANNEL_HEALTH);
            }
            else if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA) == 0)
            {
                serviceCategoryCode.Append(ABG_Constants.ALG_SERVICE_CATEGORY_CODE_PART_CHANNEL_PHARMA);
            }

            #endregion

            #region Append Expense category based Part


            if (String.Compare(expenseCategoryColumn, CoreConstants.DBCOLUMN_COPAY) == 0)
            {
                serviceCategoryCode.Append(ABG_Constants.ALG_SERVICE_CATEGORY_CODE_PART_EXPENSE_TYPE_COPAY);

            }
            else if (String.Compare(expenseCategoryColumn, CoreConstants.DBCOLUMN_DEDUCTIBLE) == 0)
            {
                serviceCategoryCode.Append(ABG_Constants.ALG_SERVICE_CATEGORY_CODE_PART_EXPENSE_TYPE_DEDUCTIBLE);
            }

            else if (String.Compare(expenseCategoryColumn, CoreConstants.DBCOLUMN_COINS) == 0)
            {
                serviceCategoryCode.Append(ABG_Constants.ALG_SERVICE_CATEGORY_CODE_PART_EXPENSE_TYPE_COINSURANCE);
            }

            #endregion

            return serviceCategoryCode.ToString();
        }

        public static void SetProviderInfo(DataRow drClaim)
        {
            string providerName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME]);
            string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
            string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]);

            if (String.IsNullOrEmpty(providerName))
            {
                string providerNameStr = string.Empty;

                providerFirstName = RemoveAdditionalSpaces(providerFirstName);
                providerLastName = RemoveAdditionalSpaces(providerLastName);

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
    }
}
