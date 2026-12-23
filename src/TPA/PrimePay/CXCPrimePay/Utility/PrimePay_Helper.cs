using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;
using CXCCore;
using CXC.PrimePay;
using CXC.PrimePay.Utility;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;

namespace CXCPrimePay.Utility
{
    public static class PrimePay_Helper
    {

        public static void SetProviderInfo(DataRow drClaim)
        {
            string providerName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME]);
            string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
            string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]);
            string[] providerFirstNames = providerFirstName.Split(' ');
            string[] providerLastNames = providerLastName.Split(' ');

            if (String.IsNullOrEmpty(providerName))
            {
                StringBuilder providerNameStr = new StringBuilder();
                foreach (string name in providerFirstNames)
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
                foreach (string name in providerLastNames)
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
                if (providerNameStr.Length > 0)
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerNameStr.ToString().Trim();
                }
            }

        }


       

        public static DataTable ConstructNewProviderMasterRecords(IDataHandler dh, string tpaId, DataTable dtProvider)
        {
            IList<String> distinctTaxIdAndZipListInNewProviderList = (from row in dtProvider.AsEnumerable() select row.Field<string>(PrimePay_Constants.DBCOLUMN_PROVIDER_ID) + "_" + row.Field<string>(CoreConstants.DBCOLUMN_ZIP)).Distinct().ToList<string>();

            DataTable dtExistingProviderMaster = dh.GetDataTable(PrimePay_SQLSource.GenSelectSqlForProviderMaster(tpaId, distinctTaxIdAndZipListInNewProviderList));
            int lastAutoProviderId = GetLastAutoProviderId(dh);

            DataTable dtNewProviderMaster = DataModelHandler.MakeProviderMasterTable();
            int newProviderIndex = 0;
            foreach (string distinctTaxIdAndZip in distinctTaxIdAndZipListInNewProviderList)
            {
                bool alreadyExistsInProviderMaster = dtExistingProviderMaster.AsEnumerable().Any(row => distinctTaxIdAndZip == (row.Field<String>(CoreConstants.DBCOLUMN_TAX_ID) + "_" + row.Field<String>(CoreConstants.DBCOLUMN_ZIP)));

                if (!alreadyExistsInProviderMaster)
                {
                    DataRow drProvider = dtProvider.AsEnumerable().First(provider => provider.Field<string>(PrimePay_Constants.DBCOLUMN_PROVIDER_ID) + "_" + provider.Field<string>(CoreConstants.DBCOLUMN_ZIP) == distinctTaxIdAndZip);
             
                    if (drProvider != null)
                    {
                        DataRow drProviderMaster = dtNewProviderMaster.NewRow();
                        newProviderIndex++;

                        string providerTaxId = Helper.GetStringValue(drProvider, PrimePay_Constants.DBCOLUMN_PROVIDER_ID);
                        string providerZip = Helper.GetStringValue(drProvider, CoreConstants.DBCOLUMN_ZIP);

                        if (string.IsNullOrEmpty(providerTaxId) || string.IsNullOrEmpty(providerZip))
                            drProviderMaster[CoreConstants.DBCOLUMN_STATUS] = PrimePay_Constants.PROVIDER_STATUS_NO_TAXID_OR_ZIP;
                        else
                            drProviderMaster[CoreConstants.DBCOLUMN_STATUS] = CoreConstants.PROVIDER_STATUS_PENDING;

                        drProviderMaster[CoreConstants.DBCOLUMN_GENERATED_ID] = GenerateNextCXCGeneratedProviderId(lastAutoProviderId + newProviderIndex);
                        drProviderMaster[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
                        drProviderMaster[CoreConstants.DBCOLUMN_TAX_ID] = providerTaxId;

                        if (string.IsNullOrEmpty(Convert.ToString(drProvider[PrimePay_Constants.DBCOLUMN_PAYEE_NAME])))
                            drProviderMaster[CoreConstants.DBCOLUMN_NAME] = Convert.ToString(drProvider[PrimePay_Constants.DBCOLUMN_PROVIDER_FIRST_NAME]).Trim() + " " + Convert.ToString(drProvider[PrimePay_Constants.DBCOLUMN_PROVIDER_LAST_NAME]).Trim();
                        else
                            drProviderMaster[CoreConstants.DBCOLUMN_NAME] = drProvider[PrimePay_Constants.DBCOLUMN_PAYEE_NAME];

                        drProviderMaster[CoreConstants.DBCOLUMN_ADDRESS_1] = drProvider[CoreConstants.DBCOLUMN_ADDRESS_1];
                        drProviderMaster[CoreConstants.DBCOLUMN_ADDRESS_2] = drProvider[CoreConstants.DBCOLUMN_ADDRESS_2];
                        drProviderMaster[CoreConstants.DBCOLUMN_CITY] = drProvider[CoreConstants.DBCOLUMN_CITY];
                        drProviderMaster[CoreConstants.DBCOLUMN_STATE] = drProvider[CoreConstants.DBCOLUMN_STATE];
                        drProviderMaster[CoreConstants.DBCOLUMN_ZIP] = providerZip;
                        drProviderMaster[CoreConstants.DBCOLUMN_PHONE_NUMBER] = drProvider[PrimePay_Constants.DBCOLUMN_PHONE];    
                        drProviderMaster[CoreConstants.DBCOLUMN_CREATED_DATE] = System.DateTime.Now;
                       
                        dtNewProviderMaster.Rows.Add(drProviderMaster);
                        
                    }
                }
            }

            return dtNewProviderMaster;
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


        private static string GenerateCommaSeperatedTaxIdsString(List<string> dtDistinctTaxId)
        {
            string taxIds = "'" + String.Join(",", dtDistinctTaxId).Replace(",", "','") + "'";
            return taxIds;
        }
       

        private static int GetLastAutoProviderId(IDataHandler dh)
        {
            DataTable dtMaxAutoProviderId = dh.GetDataTable(PrimePay_SQLSource.GenSelectSqlForMaxProviderId());
            int lastProviderId = 0;
            if (dtMaxAutoProviderId.Rows.Count > 0)
            {
                lastProviderId = Helper.GetIntValue(dtMaxAutoProviderId.Rows[0], CoreConstants.DBCOLUMN_PROVIDER_ID);
            }
            return lastProviderId;
        }


        private static string GenerateNextCXCGeneratedProviderId(int nextAutoProviderId)
        {
            string strlastSixDigit = Convert.ToString(PrimePay_Constants.START_NUMBER_PROVIDER_MASTER_PROVIDER_ID + nextAutoProviderId).PadLeft(PrimePay_Constants.PROVIDER_ID_FORMATTER_LENGTH, '0');
            return PrimePay_Constants.ID_PREFIX_CXC_GENERATED_PROVIDER_ID + strlastSixDigit;
        }


        public static string GetServiceCatergoryCode(string serviceType, bool providerIsInNetwork, string expenseCategoryColumn)
        {
            StringBuilder serviceCategoryCode = new StringBuilder(PrimePay_Constants.ALG_SERVICE_CATEGORY_CODE_PART_PREFIX);

            #region Append inNetwork based Part

            if (providerIsInNetwork)
            {
                serviceCategoryCode.Append(PrimePay_Constants.ALG_SERVICE_CATEGORY_CODE_PART_IN_NETWORK_YES);

            }
            else
            {
                serviceCategoryCode.Append(PrimePay_Constants.ALG_SERVICE_CATEGORY_CODE_PART_IN_NETWORK_NO);
            }

            #endregion

            #region Append ServiceType based Part

            if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH) == 0)
            {
                serviceCategoryCode.Append(PrimePay_Constants.ALG_SERVICE_CATEGORY_CODE_PART_CHANNEL_HEALTH);
            }
            else if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA) == 0)
            {
                serviceCategoryCode.Append(PrimePay_Constants.ALG_SERVICE_CATEGORY_CODE_PART_CHANNEL_PHARMA);
            }

            #endregion

            #region Append Expense category based Part


            if (String.Compare(expenseCategoryColumn, CoreConstants.DBCOLUMN_COPAY) == 0)
            {
                serviceCategoryCode.Append(PrimePay_Constants.ALG_SERVICE_CATEGORY_CODE_PART_EXPENSE_TYPE_COPAY);

            }
            else if (String.Compare(expenseCategoryColumn, CoreConstants.DBCOLUMN_DEDUCTIBLE) == 0)
            {
                serviceCategoryCode.Append(PrimePay_Constants.ALG_SERVICE_CATEGORY_CODE_PART_EXPENSE_TYPE_DEDUCTIBLE);
            }

            else if (String.Compare(expenseCategoryColumn, CoreConstants.DBCOLUMN_COINS) == 0)
            {
                serviceCategoryCode.Append(PrimePay_Constants.ALG_SERVICE_CATEGORY_CODE_PART_EXPENSE_TYPE_COINSURANCE);
            }
             
            #endregion

            return serviceCategoryCode.ToString();
        }
       
        
    }
}
