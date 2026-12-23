using System;
using CXC.Elevate.Utility;
using CXCCore.Enterprise.Implementation;
using log4net;
using System.Data;
using CXCCore;
using CXCCore.Utility;
using System.Text;

namespace CXC.Elevate.StateExecutor.Implementation
{
    class GenerateManualClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualClaimState));

        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = Elevate_SQLSource.GenSelectSqlForManualClaims(this.LifeCycle.TPAId);
            return sqlWithParameters;
        }

        protected override void MassageDataRow(DataRow drClaim)
        {
            SetProviderInfo(drClaim);
        }

        private static void SetProviderInfo(DataRow drClaim)
        {
            string providerName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME]);
            string providerFirstName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME]);
            string providerLastName = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME]);

            if (String.IsNullOrEmpty(providerName))
            {
                providerFirstName = RemoveAdditionalSpaces(providerFirstName);
                providerLastName = RemoveAdditionalSpaces(providerLastName);

                string providerNameStr = providerFirstName + " " + providerLastName;
                if (providerNameStr.Length > 0)
                {
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = providerNameStr.Trim();
                }
            }
        }

        private static string RemoveAdditionalSpaces(string providerName)
        {
            StringBuilder providerNameStr = new();
            string[] providerNamesarr = providerName.Split(' ');
            foreach (string name in providerNamesarr)
            {
                if (!String.IsNullOrEmpty(name))
                {
                    if (providerNameStr.Length > 0)
                    {
                        providerNameStr.Append(' ');
                    }
                    providerNameStr.Append(name);
                }
            }
            return providerNameStr.ToString();
        }

    }
   
}

