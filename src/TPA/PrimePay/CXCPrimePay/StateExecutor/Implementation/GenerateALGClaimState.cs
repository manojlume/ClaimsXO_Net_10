using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;
using CXC.PrimePay.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCFileWriter;
using CXCPrimePay.Utility;
using log4net;
using System.Text;
using CXCCore.Utility.CustomException;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    class GenerateALGClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateALGClaimState));
        private DataTable dtSplitClaim = null;
        private int totalClaimCount;
        private string crossOverDate;
        private string totalAmount;

        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = PrimePay_SQLSource.GenSelectSqlForGenerateALGClaimReport(this.LifeCycle.TPAId);
            return sqlWithParameters;
        }


        protected override void AddAdditionalColumns(DataTable dtClaim)
        {
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_APPROVED_CLAIM_AMOUNT, DataModelHandler.DataColumnType.DOUBLETYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_EXTERNAL_CLAIM_NUMBER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_SERVICE_CATEGORY_CODE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_SERVICE_FROM_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_SERVICE_TO_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_NOTES, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_TPA_TPA_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_REIMBURSEMENT_METHOD, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, CoreConstants.DBCOLUMN_IS_AUTO_PAYMENT, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_ENFORCE_ACCOUNT_EFFECTIVE_DATES, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_ACCOUNT_TYPE_CODE, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, PrimePay_Constants.DBCOLUMN_ELIGIBLE_FOR_POS_OFFSET, DataModelHandler.DataColumnType.STRINGTYPE);

            dtSplitClaim = dtClaim.Clone();
            
        }


        protected override void MassageDataRow(DataRow drClaim)
        {
            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);

            if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH) == 0 && String.IsNullOrEmpty(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER)))
            {
                StringBuilder providerIdIsEmptyMsg = new StringBuilder(PrimePay_Constants.MSG_CXC_GENERATED_PROVIDER_ID_IS_EMPTY);
                providerIdIsEmptyMsg.Append(" for Claim: ").Append(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER));
                throw new CXCMissingProviderException(new CXCExceptionContext { Comment = providerIdIsEmptyMsg.ToString() });

            }

            drClaim[PrimePay_Constants.DBCOLUMN_TPA_TPA_ID] = ParamReader.GetStateParamValue(tpaId, null, PrimePay_Constants.CONFIG_STATE_ALEGEUS_DATA, PrimePay_Constants.CONFIG_PARAM_PRIMEPAY_INTERNAL_TPA_ID);

            drClaim[PrimePay_Constants.DBCOLUMN_ENFORCE_ACCOUNT_EFFECTIVE_DATES] = PrimePay_Constants.ALG_ENFORCE_ACCOUNT_EFFECTIVE_DATES_YES;
            drClaim[CoreConstants.DBCOLUMN_IS_AUTO_PAYMENT] = PrimePay_Constants.ALG_AUTO_CROSSOVER_YES;
            drClaim[PrimePay_Constants.DBCOLUMN_ACCOUNT_TYPE_CODE] = PrimePay_Constants.ALG_ACCOUNT_TYPE_CODE_NONE;
            drClaim[PrimePay_Constants.DBCOLUMN_ELIGIBLE_FOR_POS_OFFSET] = PrimePay_Constants.ALG_ELIGIBLE_FOR_POS_OFFSET;

            string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);

            if (string.IsNullOrEmpty(providerName))
            {
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME) + " " + Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            }

            ResetCXCGeneratedProviderId(drClaim);
            SetNote(drClaim); 
            SetServiceDate(drClaim);

            SplitClaimByExpenseTypes(drClaim); //Note: This will add one row each in dtSplitClaim for each Expense > 0

            

        }
      

        protected override void MassageDataTable(IDataHandler dh, DataTable dtClaim, ICollection<int> processedClaims)
        {
            //delete data from dtClaim table which was fetched from sql (i.e. without massaging data)
            dtClaim.Clear();
            //Merge dtSplitClaim table data into dtClaim which was split from MassageDataRow() (i.e. with massage data)
            dtClaim.Merge(dtSplitClaim);

            totalClaimCount = dtClaim.Rows.Count;
            crossOverDate = dtClaim.Rows[0].Field<DateTime>(CoreConstants.DBCOLUMN_CROSSOVER_DATE).ToShortDateString();
            totalAmount = dtClaim.AsEnumerable().Sum(x => x.Field<double>(PrimePay_Constants.DBCOLUMN_APPROVED_CLAIM_AMOUNT)).ToString();

            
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
            drCheckSum[CoreConstants.DBCOLUMN_CROSSOVER_DATE] = crossOverDate;

            drCheckSum[CoreConstants.DBCOLUMN_FILE_NAME] = outputFileName;

            drCheckSum[CoreConstants.DBCOLUMN_ROW_COUNT] = totalClaimCount;
            drCheckSum[CoreConstants.DBCOLUMN_TOTAL_AMOUNT_1] = totalAmount;

            dtCheckSum.Rows.Add(drCheckSum);


            dtCheckSum.AcceptChanges();

            return dtCheckSum;
        }


        protected override void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            dtPayload.TableName = CXCFileWriter.Constants.NODE_GROUP_MANUAL_CLAIM;

            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;

            IEnumerable<string> headerNames = from c in layout.Elements(CXCFileWriter.Constants.NODE_GROUP_HEADER).Elements(Constants.NODE_FIELD)
                                              select c.Attribute(Constants.ATTR_NAME).Value;

            if (headerNames != null && headerNames.Count<string>() > 0)
            {
                htblHeader = new Hashtable();
                string carrierid = string.Empty;

                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_NUMBER_OF_RECORDS] = dtPayload.Rows.Count + 1;
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_IMPORT_EXPORT_PASSWORD] = ParamReader.GetStateParamValue(tpaId, carrierid, PrimePay_Constants.CONFIG_STATE_ALEGEUS_HEADER, PrimePay_Constants.CONFIG_PARAM_IMPORT_EXPORT_PASSWORD);
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_IMPORT_EXPORT_TEMPLATE] = ParamReader.GetStateParamValue(tpaId, carrierid, PrimePay_Constants.CONFIG_STATE_ALEGEUS_HEADER, PrimePay_Constants.CONFIG_PARAM_IMPORT_EXPORT_TEMPLATE);
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_RESULT_TEMPLATE_NAME] = ParamReader.GetStateParamValue(tpaId, carrierid, PrimePay_Constants.CONFIG_STATE_ALEGEUS_HEADER, PrimePay_Constants.CONFIG_PARAM_RESULT_TEMPLATE_NAME);
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_EXPORT_TEMPLATE_NAME] = ParamReader.GetStateParamValue(tpaId, carrierid, PrimePay_Constants.CONFIG_STATE_ALEGEUS_HEADER, PrimePay_Constants.CONFIG_PARAM_EXPORT_TEMPLATE_NAME); ;
            }
            FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, dtPayload, htblHeader);

        }


        private void ResetCXCGeneratedProviderId(DataRow drClaim)
        {
            //Note - CXC generated provider id should only be included for pay the provider medical claims, otherwise they need to be reset
            //Note - For Pharma claims, Provider id is not generated anyways

            string serviceType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);
            if (String.Compare(serviceType, ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH) == 0)
            {
                string paytheProviderInClaim = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAY_THE_PROVIDER);
                if(!String.IsNullOrEmpty(paytheProviderInClaim))
                {
                    if (!(String.Compare(paytheProviderInClaim.Trim(), PrimePay_Constants.CLAIM_PAY_THE_PROVIDER_YES) == 0))
                    {
                        drClaim[CoreConstants.DBCOLUMN_PROVIDER] = DBNull.Value;
                    }
                }
            }
        }


        private void SetNote(DataRow drClaim)
        {
            string notes = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CARRIER_ID) + ";" + Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            drClaim[CoreConstants.DBCOLUMN_NOTES] = notes;
        }

              
        private void SetServiceDate(DataRow drClaim)
        {
                     
            DateTime serviceFromDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
            string serviceFromDateStr = serviceFromDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST);
            drClaim[PrimePay_Constants.DBCOLUMN_SERVICE_FROM_STR] = serviceFromDateStr;

            DateTime serviceToDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_TO]);
            string serviceToDateStr = serviceToDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST);
            drClaim[PrimePay_Constants.DBCOLUMN_SERVICE_TO_STR] = serviceToDateStr;
          
        }
       
        
        private void SplitClaimByExpenseTypes(DataRow drClaim)
        {
            DataRow drSplitClaim = GetSplitClaimRowForExpense(drClaim, CoreConstants.DBCOLUMN_COPAY);
            if (drSplitClaim != null) // If Copayt>0
            {
                SetInfoInSplitClaimRow(drSplitClaim, CoreConstants.DBCOLUMN_COPAY);
            }


            drSplitClaim = GetSplitClaimRowForExpense(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            if (drSplitClaim != null) // If Deductible>0
            {
                SetInfoInSplitClaimRow(drSplitClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
            }


            drSplitClaim = GetSplitClaimRowForExpense(drClaim, CoreConstants.DBCOLUMN_COINS);
            if (drSplitClaim != null) // If Coinsurance>0
            {
                SetInfoInSplitClaimRow(drSplitClaim, CoreConstants.DBCOLUMN_COINS);
            }

        }


        private DataRow GetSplitClaimRowForExpense(DataRow drClaim, string expenseTypeColumnName)
        {
            DataRow drSplitClaim = null;
            double claimAmount = Helper.GetDoubleValue(drClaim, expenseTypeColumnName);
            if (claimAmount > 0)
            {
                drSplitClaim = dtSplitClaim.NewRow();
                drSplitClaim.ItemArray = drClaim.ItemArray;
                dtSplitClaim.Rows.Add(drSplitClaim);
            }

            return drSplitClaim;
        }


        private void SetInfoInSplitClaimRow(DataRow drSplitClaim, string expenseTypeColumnName)
        {
            bool providerIsInNetwork = Helper.GetStringValue(drSplitClaim, CoreConstants.DBCOLUMN_IN_NETWORK).Equals(PrimePay_Constants.CLAIM_IN_NETWORK_YES);
            double claimAmount = Helper.GetDoubleValue(drSplitClaim, expenseTypeColumnName);
            string claimServiceType = Helper.GetStringValue(drSplitClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);

            drSplitClaim[PrimePay_Constants.DBCOLUMN_APPROVED_CLAIM_AMOUNT] = claimAmount;
            drSplitClaim[PrimePay_Constants.DBCOLUMN_SERVICE_CATEGORY_CODE] = PrimePay_Helper.GetServiceCatergoryCode(claimServiceType, providerIsInNetwork, expenseTypeColumnName);
            drSplitClaim[PrimePay_Constants.DBCOLUMN_EXTERNAL_CLAIM_NUMBER] = drSplitClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] + "" + drSplitClaim[PrimePay_Constants.DBCOLUMN_SERVICE_CATEGORY_CODE];
        }

                 
    }
}
