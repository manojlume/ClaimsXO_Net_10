using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCFileWriter;
using log4net;
using CXC.GDI.Utility;

namespace CXC.GDI.StateExecutor.Implementation
{
    class GenerateALGClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateALGClaimState));
        private int totalClaimCount;
        private string crossoverDate;
        private decimal totalAmount;
        private string targetSytemName = "Alegeus";

        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = GDI_SQLSource.GenSelectSqlForGenerateALGClaimReport(this.LifeCycle.TPAId, targetSytemName);
            return sqlWithParameters;
        }


        protected override void AddAdditionalColumns(DataTable dtClaim)
        {
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_SERVICE_CATEGORY_CODE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_EXTERNAL_CLAIM_NUMBER_WITH_SERVICE_CATEGORY_CODE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_CLAIM_DISPOSITION, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_MERCHANT_PROVIDER_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_PATIENT_NAME, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_TPA_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, GDI_Constants.DBCOLUMN_CLAIMS_CROSSOVER_AUTOPAY, DataModelHandler.DataColumnType.STRINGTYPE);

        }


        protected override void MassageDataRow(DataRow drClaim)
        {
            drClaim[GDI_Constants.DBCOLUMN_TPA_ID] = GDI_Constants.ALG_DEFAULT_VALUE_FOR_TPA_ID;
            drClaim[GDI_Constants.DBCOLUMN_CLAIMS_CROSSOVER_AUTOPAY] = GDI_Constants.ALG_DEFAULT_VALUE_FOR_CLAIMS_CROSSOVER_AUTOPAY;
            drClaim[GDI_Constants.DBCOLUMN_PATIENT_NAME] = Helper.Decrypt(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME)) + " " + Helper.Decrypt(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_LAST_NAME));

            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);
            SetServiceCategoryCode(serviceType, drClaim);
            //drClaim[GDI_Constants.DBCOLUMN_EXTERNAL_CLAIM_NUMBER_WITH_SERVICE_CATEGORY_CODE] = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER) + drClaim[GDI_Constants.DBCOLUMN_SERVICE_CATEGORY_CODE];

            SetClaimDisposition(drClaim);
            SetProviderInfo(drClaim);
            SetClaimLine(drClaim);

            if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL) == 0)
            {
                drClaim[CoreConstants.DBCOLUMN_DEDUCTIBLE] = drClaim[CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY];
            }
        }

        private static void SetClaimLine(DataRow drClaim)
        {
            string claimRecordNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER);
            if (string.IsNullOrEmpty(claimRecordNumber))
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = GDI_Constants.ALG_INDICATOR_FOR_CLAIM_LINE_DEFAULT_VALUE;
            }
        }

        private static void SetServiceCategoryCode(string serviceType, DataRow drClaim)
        {

            if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH) == 0)
            {
                drClaim[GDI_Constants.DBCOLUMN_SERVICE_CATEGORY_CODE] = GDI_Constants.ALG_SERVICE_CATEGORY_CODE_FOR_MEDICAL;

            }
            else if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA) == 0)
            {
                drClaim[GDI_Constants.DBCOLUMN_SERVICE_CATEGORY_CODE] = GDI_Constants.ALG_SERVICE_CATEGORY_CODE_FOR_PHARAMA;

            }
            else if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL) == 0)
            {
                drClaim[GDI_Constants.DBCOLUMN_SERVICE_CATEGORY_CODE] = GDI_Constants.ALG_SERVICE_CATEGORY_CODE_FOR_DENTAL;

            }
            else if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_VISION) == 0)
            {
                drClaim[GDI_Constants.DBCOLUMN_SERVICE_CATEGORY_CODE] = GDI_Constants.ALG_SERVICE_CATEGORY_CODE_FOR_VISION;

            }
        }

        private static void SetClaimDisposition(DataRow drClaim)
        {
            string reimbursementType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE);
            if (string.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW) == 0)
            {
                drClaim[GDI_Constants.DBCOLUMN_CLAIM_DISPOSITION] = GDI_Constants.ALG_INDICATOR_FOR_CLAIM_DISPOSITION_TYPE_NEW;
            }
            else if (String.Compare(reimbursementType, ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL) == 0)
            {
                drClaim[GDI_Constants.DBCOLUMN_CLAIM_DISPOSITION] = GDI_Constants.ALG_INDICATOR_FOR_CLAIM_DISPOSITION_TYPE_REVERSAL;
            }
            else
            {
                drClaim[GDI_Constants.DBCOLUMN_CLAIM_DISPOSITION] = GDI_Constants.ALG_INDICATOR_FOR_CLAIM_DISPOSITION_TYPE_ADJUSTMENT;
            }
        }

        protected override void MassageDataTable(IDataHandler dh, DataTable dtClaim, ICollection<int> processedClaims)
        {
            totalClaimCount = dtClaim.Rows.Count;
            crossoverDate = dtClaim.Rows[0].Field<DateTime>(CoreConstants.DBCOLUMN_CROSSOVER_DATE).ToShortDateString();

            totalAmount = dtClaim.AsEnumerable()
                            .Sum(x =>
                                (x.Field<decimal?>(CoreConstants.DBCOLUMN_COPAY) ?? 0) +
                                (x.Field<decimal?>(CoreConstants.DBCOLUMN_DEDUCTIBLE) ?? 0) +
                                (x.Field<decimal?>(CoreConstants.DBCOLUMN_COINS) ?? 0)
                            );
        }


        protected override DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        {
            string outputFileName = System.IO.Path.GetFileName(outputFileNameWithPath);

            DataTable dtCheckSum = DataModelHandler.MakeCheckSumTable();

            DataRow drCheckSum = dtCheckSum.NewRow();
            drCheckSum[CoreConstants.DBCOLUMN_TPA_ID] = tpaId;
            drCheckSum[CoreConstants.DBCOLUMN_CARRIER_ID] = carrierId;
            drCheckSum[CoreConstants.DBCOLUMN_SERVICE_TYPE] = serviceType;
            drCheckSum[CoreConstants.DBCOLUMN_TYPE] = ClaimConstants.OUTPUT_CLAIM_FILE_TYPE_AUTOMATED;
            drCheckSum[CoreConstants.DBCOLUMN_SUBTYPE] = ClaimConstants.TARGET_SYSTEM_ALEGEUS;

            drCheckSum[CoreConstants.DBCOLUMN_PROCESSED_DATE] = processedDate;
            drCheckSum[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = crossoverDate;

            drCheckSum[CoreConstants.DBCOLUMN_FILE_NAME] = outputFileName;

            drCheckSum[CoreConstants.DBCOLUMN_ROW_COUNT] = totalClaimCount;
            drCheckSum[CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1] = totalAmount;

            dtCheckSum.Rows.Add(drCheckSum);


            dtCheckSum.AcceptChanges();

            return dtCheckSum;
        }


        protected override void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            dtPayload.TableName = Constants.NODE_GROUP_CLAIM;
            FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, dtPayload);

        }

        private static void SetProviderInfo(DataRow drClaim)
        {
            string merchantName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);

            if (string.IsNullOrEmpty(merchantName))
            {
                // set Provider First/Last only if ProviderName is not available
                string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
                string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);

                if (!string.IsNullOrEmpty(providerFirstName) || !string.IsNullOrEmpty(providerLastName))
                {
                    merchantName = $"{providerFirstName} {providerLastName}";
                }
                else
                {
                    // set Rendering Provider if both provider name , provider first name & provider last name not available
                    string renderingProviderFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_FIRST_NAME);
                    string renderingProviderLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME);

                    if (!string.IsNullOrEmpty(renderingProviderFirstName) || !string.IsNullOrEmpty(renderingProviderLastName))
                    {
                        merchantName = $"{renderingProviderFirstName} {renderingProviderLastName}";
                    }
                    else
                    {
                        // if none of the provider information is available, use dummy provider name
                        merchantName = $"{drClaim[CoreConstants.DBCOLUMN_CARRIER_ID]} Claim";
                    }
                }
            }

            if (!string.IsNullOrEmpty(merchantName) && merchantName.Length > 50)
            {
                merchantName = merchantName.Substring(0, 50);
            }

            drClaim[GDI_Constants.DBCOLUMN_MERCHANT_PROVIDER_NAME] = merchantName;
        }

        public override void InitFromConfig()
        {
            base.InitFromConfig();


            targetSytemName = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_TARGET_INFO), GDI_Constants.CONFIG_PARAM_ALG_TARGET_SYSTEM_NAME_IN_CONTROL_FILE, true);

        }

    }
}
