using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCCore.Enterprise.Implementation;


namespace CXCCore.StateExecutor.Implementation
{
    public class GenerateMultipleLH1ClaimState : CXCCore.StateExecutor.Implementation.AbsGenerateMultipleClaimState
    {

        protected override SqlWithParameters GetSelectSql(string wexInstanceId)
        {
            SqlWithParameters sqlWithParameters = SQLSource.GenSelectSqlForLH1ClaimsForWEXInstance(this.LifeCycle.TPAId, this.carrierId, this.serviceType, this.ein, wexInstanceId);
            return sqlWithParameters;
        }


        protected override DataTable MapColumns(IDataHandler dh, DataTable dtClaim)
        {
            return dtClaim;
        }

        protected override SqlWithParameters GetSelectSqlForDistinctTargetInstances()
        {
            SqlWithParameters sqlWithParameters = SQLSource.GetSelectSqlForDistinctTargetInstances(this.LifeCycle.TPAId);
            return sqlWithParameters;
        }

        protected sealed override IDictionary<string, string> SetOptionParamsForOutput(string targetInstanceId, DataTable dtClaim)
        {
            string formattedfileDateStr = null;

            if (dtClaim != null && dtClaim.Rows.Count > 0)
            {
                DateTime crossoverDate = Convert.ToDateTime(dtClaim.Rows[0][CoreConstants.DBCOLUMN_CROSSOVER_DATE]);
                formattedfileDateStr = String.Format(String.Format("{0:yyyy-MM-dd}", crossoverDate));
            }


            IDictionary<string, string> options = new Dictionary<string, string>();

            //string adminAlias = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_ADMIN_ALIAS, false);
            string actionCode = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_ACTION_CODE, true);
            string status = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_STATUS, true);
            string setPaidDate = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_CLAIM_SET_PAID_DATE, false);


            options[CXCFileWriter.Constants.LH1_PARAM_ADMIN_ALIAS] = targetInstanceId;
            options[CXCFileWriter.Constants.LH1_PARAM_ORIGINATOR_NAME] = ClaimConstants.CLAIM_OWNER_CXC;
            options[CXCFileWriter.Constants.LH1_PARAM_FILE_DATE_TIME] = formattedfileDateStr;

            options[CXCFileWriter.Constants.LH1_PARAM_ACTION_CODE] = actionCode;
            options[CXCFileWriter.Constants.LH1_PARAM_STATUS] = status;
            options[CXCFileWriter.Constants.LH1_PARAM_SET_PAID_DATE] = setPaidDate;

            SetOptionParamsForServiceTypeHealth(options);
            SetOptionParamsForSeviceTypeOtherHealth(options);
            SetOptionParamsForServiceTypePharma(options);
            SetOptionParamsForSeviceTypeDental(options);
            SetOptionParamsForSeviceTypeVision(options);
            SetOptionParamsForSeviceTypeMedicare(options);

            ModifyOptionParamsForOutput(dtClaim, options);
            return options;
        }


        protected virtual void ModifyOptionParamsForOutput(DataTable dtClaim, IDictionary<string, string> options)
        {
        }


        protected override DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        {

            DataTable dtCheckSum = Helper.GetCheckSumDataForLH1(tpaId, carrierId, serviceType, ClaimConstants.OUTPUT_CLAIM_FILE_TYPE_AUTOMATED, ClaimConstants.TARGET_SYSTEM_LIGHTHOUSE_1, outputFileNameWithPath, processedDate);
            Helper.RemoveTotalAmountFromLH1OutputFile(outputFileNameWithPath);
            return dtCheckSum;
        }


        private void SetOptionParamsForServiceTypeHealth(IDictionary<string, string> options)
        {
            if (String.IsNullOrEmpty(serviceType) || serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                string expenseCategoryMedical = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_CATEGORY_MEDICAL, false);
                string expenseTypeMedicalCopay = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_COPAY, false);
                string expenseTypeMedicalDeductible = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_DEDUCTIBLE, false);
                string expenseTypeMedicalCoins = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_COINS, false);
                string expenseTypeMedicalTPL = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_TPL, false);


                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_CATEGORY_MEDICAL] = expenseCategoryMedical;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_COPAY] = expenseTypeMedicalCopay;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_DEDUCTIBLE] = expenseTypeMedicalDeductible;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_COINS] = expenseTypeMedicalCoins;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_TPL] = expenseTypeMedicalTPL;
            }
        }


        private void SetOptionParamsForSeviceTypeOtherHealth(IDictionary<string, string> options)
        {
            if (String.IsNullOrEmpty(serviceType) || serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_OTHER_HEALTH))
            {
                string expenseCategoryOtherMedical = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_CATEGORY_OTHER_MEDICAL, false);
                string expenseTypeOtherMedicalCopay = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_OTHER_MEDICAL_COPAY, false);
                string expenseTypeOtherMedicalDeductible = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_OTHER_MEDICAL_DEDUCTIBLE, false);
                string expenseTypeOtherMedicalCoins = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_OTHER_MEDICAL_COINS, false);

                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_CATEGORY_OTHER_MEDICAL] = expenseCategoryOtherMedical;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_OTHER_MEDICAL_COPAY] = expenseTypeOtherMedicalCopay;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_OTHER_MEDICAL_DEDUCTIBLE] = expenseTypeOtherMedicalDeductible;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_OTHER_MEDICAL_COINS] = expenseTypeOtherMedicalCoins;
                //Note: if required in future, we will add code for TPL.
            }
        }


        private void SetOptionParamsForServiceTypePharma(IDictionary<string, string> options)
        {
            if (String.IsNullOrEmpty(serviceType) || serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA))
            {
                string expenseCategoryPharma = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_CATEGORY_PHARMA, false);
                string expenseTypePharmaCopay = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_COPAY, false);
                string expenseTypePharmaDeductible = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_DEDUCTIBLE, false);
                string expenseTypePharmaCoins = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_COINS, false);
                string expenseTypePharmaTPL = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_TPL, false);


                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_CATEGORY_PHARMA] = expenseCategoryPharma;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_COPAY] = expenseTypePharmaCopay;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_DEDUCTIBLE] = expenseTypePharmaDeductible;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_COINS] = expenseTypePharmaCoins;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_TPL] = expenseTypePharmaTPL;
            }
        }


        private void SetOptionParamsForSeviceTypeDental(IDictionary<string, string> options)
        {
            if (String.IsNullOrEmpty(serviceType) || serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL))
            {
                string expenseCategoryDental = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_CATEGORY_DENTAL, false);
                string expenseTypeDentalTPL = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_DENTAL_TPL, false);

                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_CATEGORY_DENTAL] = expenseCategoryDental;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_DENTAL_TPL] = expenseTypeDentalTPL;
            }
        }


        private void SetOptionParamsForSeviceTypeVision(IDictionary<string, string> options)
        {
            if (String.IsNullOrEmpty(serviceType) || serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_VISION))
            {
                string expenseCategoryVision = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_CATEGORY_VISION, false);
                string expenseTypeVisionTPL = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_VISION_TPL, false);

                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_CATEGORY_VISION] = expenseCategoryVision;
                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_VISION_TPL] = expenseTypeVisionTPL;
            }
        }


        private void SetOptionParamsForSeviceTypeMedicare(IDictionary<string, string> options)
        {
            if (String.IsNullOrEmpty(serviceType) || serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_MEDICARE))
            {
                string expenseCategoryMedicare = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_CATEGORY_MEDICARE, false);

                options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_CATEGORY_MEDICARE] = expenseCategoryMedicare;
            }
        }


    }
}