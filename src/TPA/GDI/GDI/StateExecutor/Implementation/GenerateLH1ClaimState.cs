using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;
using System.Configuration;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;


namespace CXC.GDI.StateExecutor.Implementation
{
    class GenerateLH1ClaimState : CXCCore.StateExecutor.Implementation.GenerateLH1ClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateLH1ClaimState));

        protected const string DBCOLUMN_PATIENT = "Patient";
        protected const string DBCOLUMN_PROVIDER_PAYMENT = "Provider Payment";
        protected const string DBCOLUMN_RENDERING_PROVIDER = "Rendering Provider";
        protected const string DBCOLUMN_COMPANY_ID = "Company ID";
        protected const string DBCOLUMN_CARRIER_ID = "Carrier";
        protected const string DBCOLUMN_EOB = "EOB";
        protected const string DBCOLUMN_CXC_ID = "CXC ID";
        protected const string DBCOLUMN_PAYEE = "Payee";
        protected const string VIRTUALPAY_PROVIDER_ADDRESS_1 = "411 US Route One";
        protected const string VIRTUALPAY_PROVIDER_CITY = "Falmouth";
        protected const string VIRTUALPAY_PROVIDER_STATE = "ME";
        protected const string VIRTUALPAY_PROVIDER_ZIP = "04105";
        
        //DateTime? fileDate = null;
        
   

        protected override void AddAdditionalColumns(DataTable dtClaim)
        {
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PATIENT, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_PROVIDER_PAYMENT, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_RENDERING_PROVIDER, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_COMPANY_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_CARRIER_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_EOB, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtClaim, DBCOLUMN_CXC_ID, DataModelHandler.DataColumnType.STRINGTYPE);

          
        }


        protected override void MassageDataRow(DataRow drClaim)
        {
            string patientFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME);
            string patientLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_LAST_NAME);
            string patientMiddleName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME);
            DateTime serviceFromDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
            string serviceFromDateStr = serviceFromDate.ToString(CoreConstants.DATE_FORMAT_FOUR_DIGIT_YEAR_LAST_WITH_SLASH);
            string payTheProvider = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAY_THE_PROVIDER);
          
            string ein = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_EIN);
            string cxcId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ID);
            string patientSSN = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_SSN);
            string carrierId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CARRIER_ID);
            
            string typeOfService = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_TYPE_OF_SERVICE);

            if (!String.IsNullOrEmpty(typeOfService)) // Task # 28949 - For MMS Carrier, Append original carrier id
            {
                carrierId = carrierId + "-" + typeOfService;
            }
            
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            string srcClaimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER);
            if (String.IsNullOrEmpty(srcClaimNumber))
            {
                claimNumber = null;
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = DBNull.Value;
            }


            string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);
            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            string renderingProviderFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_FIRST_NAME);
            string renderingProviderLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_RENDERING_PROVIDER_LAST_NAME);
            if ((String.IsNullOrEmpty(providerName) && String.IsNullOrEmpty(providerFirstName) && String.IsNullOrEmpty(providerLastName))
                && (!String.IsNullOrEmpty(renderingProviderFirstName) || !String.IsNullOrEmpty(renderingProviderLastName)))
            {                 
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = renderingProviderFirstName;
                    drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = renderingProviderLastName;                
            }


  
            string payee =GetPayee(drClaim);
            string program = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROGRAM);
            if (IsForADiscountedProviderPayee(payee, program)) //only if Tufts LRGH Discounted Provider
            {
                SetGDIAddressForProvider(drClaim, payee);
            }

           

            StringBuilder patientPropertyValue = new StringBuilder(Helper.Decrypt(patientFirstName));
            if (!String.IsNullOrEmpty(patientMiddleName))
            {
                patientPropertyValue.Append(" ").Append(Helper.Decrypt(patientMiddleName));
            }
            patientPropertyValue.Append(" ").Append(Helper.Decrypt(patientLastName));
            drClaim[DBCOLUMN_PATIENT] =  patientPropertyValue.ToString() ;
        


            string renderingProvider = GetRenderingProviderName(renderingProviderFirstName, renderingProviderLastName);
            if (!String.IsNullOrEmpty(renderingProvider))
            {
               drClaim[DBCOLUMN_RENDERING_PROVIDER] = new StringBuilder(renderingProvider).Append(", DOS:").Append(serviceFromDateStr).ToString();
            }


            
            if (!String.IsNullOrEmpty(payTheProvider) && payTheProvider.Trim().Equals(ClaimConstants.CLAIM_PAYTHEPROVIDER_YES))
            {
                StringBuilder providerPaymentPropertyValue = new StringBuilder(patientPropertyValue.ToString()).Append(", DOS:").Append(serviceFromDateStr);
                drClaim[DBCOLUMN_PROVIDER_PAYMENT] = providerPaymentPropertyValue.ToString();
            }

         
            drClaim[DBCOLUMN_COMPANY_ID] = ein;
            drClaim[DBCOLUMN_CARRIER_ID] = carrierId;
            drClaim[DBCOLUMN_EOB] = claimNumber;
            drClaim[DBCOLUMN_CXC_ID] = cxcId;

            // Set ServiceType = "OH" if Program = "OON"  (note: this applies to Fallon medical claims (ticket# 20704) and to UB medical claims (ticket # 70252 ) 
            if (!String.IsNullOrEmpty(program) && program.Trim().Equals(GDI_Constants.CLAIM_PROGRAM_OUT_OF_NETWORK))
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_OTHER_HEALTH;


            // Task # 23010 - For Anthem Carrier - Set ServiceType = "OH" if Program = "PROVDISC"
            if (!String.IsNullOrEmpty(program) && program.Trim().Equals(GDI_Constants.CLAIM_PROGRAM_PROVIDER_DISCOUNT))
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_OTHER_HEALTH;

            ResetAllProviderRelatedInfoIfSensitive(drClaim);
        }


        protected override DataTable MapColumns(IDataHandler dh, DataTable dtClaim)
        {
            //fileDate= GDI_Helper.GetFileDate(dtClaim);
          
            return dtClaim;
        }


        //protected override IDictionary<string, string> SetOptionParamsForOutput(DataTable dtClaim)
        //{
        //    string carrierId = null;
        //    string formattedfileDateStr = null;
          
        //    if (dtClaim != null && dtClaim.Rows.Count > 0)
        //    {
        //        carrierId = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_CARRIER_ID]);
        //        DateTime crossoverDate = Convert.ToDateTime(dtClaim.Rows[0][CoreConstants.DBCOLUMN_CROSSOVER_DATE]);
        //        formattedfileDateStr = String.Format(String.Format("{0:yyyy-MM-dd}", crossoverDate));
        //    }
           

        //    IDictionary<string, string> options = new Dictionary<string, string>();

        //    string adminAlias = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_ADMIN_ALIAS, true);
        //    string actionCode = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_ACTION_CODE, true);
        //    string status = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_STATUS, true);

        //    options[CXCFileWriter.Constants.LH1_PARAM_ADMIN_ALIAS] = adminAlias;
        //    options[CXCFileWriter.Constants.LH1_PARAM_ORIGINATOR_NAME] = carrierId;
        //    options[CXCFileWriter.Constants.LH1_PARAM_FILE_DATE_TIME] = formattedfileDateStr;

        //    options[CXCFileWriter.Constants.LH1_PARAM_ACTION_CODE] = actionCode;
        //    options[CXCFileWriter.Constants.LH1_PARAM_STATUS] = status;

        //    if (String.IsNullOrEmpty(serviceType) || serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
        //    {
        //        string expenseCategoryMedical = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_CATEGORY_MEDICAL, true);
        //        string expenseTypeMedicalCopay = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_COPAY, true);
        //        string expenseTypeMedicalDeductible = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_DEDUCTIBLE, true);
        //        string expenseTypeMedicalCoins = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_MEDICAL_COINS, true);

        //        options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_CATEGORY_MEDICAL] = expenseCategoryMedical;
        //        options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_COPAY] = expenseTypeMedicalCopay;
        //        options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_DEDUCTIBLE] = expenseTypeMedicalDeductible;
        //        options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_MEDICAL_COINS] = expenseTypeMedicalCoins;

        //        options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_1] = DBCOLUMN_PATIENT;
        //        options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_2] = DBCOLUMN_PROVIDER_PAYMENT;
        //    }
        //    if (String.IsNullOrEmpty(serviceType) || serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA))
        //    {
        //        string expenseCategoryPharma = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_CATEGORY_PHARMA, true);
        //        string expenseTypePharmaCopay = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_COPAY, true);
        //        string expenseTypePharmaDeductible = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_DEDUCTIBLE, true);
        //        string expenseTypePharmaCoins = ParamReader.GetStateParamValue(tpaId, carrierId, Helper.GetCombinedNodeName(state, CoreConstants.CONFIG_GROUP_LH1_OPTIONS), CoreConstants.CONFIG_PARAM_LH1_EXPENSE_TYPE_PHARMA_COINS, true);

        //        options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_CATEGORY_PHARMA] = expenseCategoryPharma;
        //        options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_COPAY] = expenseTypePharmaCopay;
        //        options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_DEDUCTIBLE] = expenseTypePharmaDeductible;
        //        options[CXCFileWriter.Constants.LH1_PARAM_EXPENSE_TYPE_PHARMA_COINS] = expenseTypePharmaCoins;

        //        options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_1] = DBCOLUMN_PATIENT;

        //    }
        //    return options;
        //}


        protected override void ModifyOptionParamsForOutput(DataTable dtClaim, IDictionary<string, string> options)
        {
            if (dtClaim != null && dtClaim.Rows.Count > 0)
            {
                //if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
                //{
                //    options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_1] = DBCOLUMN_RENDERING_PROVIDER;
                //    options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_2] = DBCOLUMN_PATIENT;
                //    options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_3] = DBCOLUMN_PROVIDER_PAYMENT;
                //}
                //else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA))
                //{
                //    options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_1] = DBCOLUMN_PATIENT;
                //}


                options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_1] = DBCOLUMN_RENDERING_PROVIDER;
                options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_2] = DBCOLUMN_EOB;
                options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_3] = DBCOLUMN_PATIENT;
                options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_4] = DBCOLUMN_PROVIDER_PAYMENT;
                options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_5] = DBCOLUMN_COMPANY_ID;
                options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_6] = DBCOLUMN_CARRIER_ID;
                options[CXCFileWriter.Constants.LH1_PARAM_CUSTOM_PROPERTY_7] = DBCOLUMN_CXC_ID;
            }

           
        }


        //protected override string DetermineOutputFileName()
        //{
        //    DateTime currentDate = DateTime.Now;
        //    string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST2);
        //    //string formattedfileDateStr = GDI_Constants.PATTERN_REPROCESS;
          
        //    //if (fileDate != null)
        //    //{
        //    //    formattedfileDateStr = String.Format(String.Format("{0:yyyyMMdd}", fileDate));
        //    //}

        //    string targetName = targetFileNameTemplate;
        //    //targetName = targetName.Replace(GDI_Constants.PLACEHOLDER_FILE_DATE, formattedfileDateStr);
        //    targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
        //    targetName = targetName.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId);
           

        //    if (!String.IsNullOrEmpty(this.carrierId))
        //    {
        //        targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CARRIERID, carrierId.ToUpper());
        //    }
        //    else
        //    {
        //        int indexToCarrierId = targetName.IndexOf(CoreConstants.PLACEHOLDER_CARRIERID);
        //        targetName = new StringBuilder(targetName.Substring(0, indexToCarrierId - 1)).Append(targetName.Substring(indexToCarrierId + CoreConstants.PLACEHOLDER_CARRIERID.Length)).ToString();

        //    }



        //    if (!String.IsNullOrEmpty(this.ein))
        //    {
        //        targetName = targetName.Replace(CoreConstants.PLACEHOLDER_EIN, ein);
        //    }
        //    else
        //    {
        //        int indexToEin = targetName.IndexOf(CoreConstants.PLACEHOLDER_EIN);
        //        targetName = new StringBuilder(targetName.Substring(0, indexToEin - 1)).Append(targetName.Substring(indexToEin + CoreConstants.PLACEHOLDER_EIN.Length)).ToString();

        //    }

        //    return targetName;
        //}


        protected override void PerformPostGenUpdate(IDataHandler dh, IList<int> processedClaims)
        {
            UpdateP2PStatusSqlForClaims(dh, processedClaims);
        }




        



        protected string GetPayee(DataRow drClaim)
        {
            string payee = Helper.GetStringValue(drClaim, DBCOLUMN_PAYEE);
            string providerName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_NAME);
            string providerFirstName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME);
            string providerLastName = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME);
            string payTheProvider = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PAY_THE_PROVIDER);

            if (String.IsNullOrEmpty(payTheProvider))
            {
                payee = null;
            }
            else if (String.Compare(payTheProvider, ClaimConstants.CLAIM_PAYTHEPROVIDER_YES) == 0)
            {
                if (String.IsNullOrEmpty(providerName) && String.IsNullOrEmpty(providerFirstName) && String.IsNullOrEmpty(providerLastName))
                {
                    payee = null;

                }
            }

            return payee;
        }


        protected bool IsForADiscountedProviderPayee(string payee, string program)
        {

            bool isForADiscountedProviderPayee = false;
            if (!String.IsNullOrEmpty(payee))
            {
                if (String.IsNullOrEmpty(program))
                {
                    isForADiscountedProviderPayee = true;
                }
            }
            return isForADiscountedProviderPayee;
        }


        private string GetRenderingProviderName(string renderingProviderFirstName, string renderingProviderLastName)
        {
            StringBuilder renderingProvider = new StringBuilder();

            if (!String.IsNullOrEmpty(renderingProviderFirstName))
            {
                renderingProvider = renderingProvider.Append(renderingProviderFirstName);
            }


            if (!String.IsNullOrEmpty(renderingProviderLastName))
            {
                renderingProvider = renderingProvider.Append(" ").Append(renderingProviderLastName);

            }

            return renderingProvider.ToString().Trim();
             
        }


        private void SetGDIAddressForProvider(DataRow drClaim, string payee)
        {
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = payee;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = DBNull.Value;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = DBNull.Value;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = VIRTUALPAY_PROVIDER_ADDRESS_1;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] = DBNull.Value;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY] = VIRTUALPAY_PROVIDER_CITY;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = VIRTUALPAY_PROVIDER_STATE;
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = VIRTUALPAY_PROVIDER_ZIP;
        }



        private void UpdateP2PStatusSqlForClaims(IDataHandler dh, IList<int> claimIds)
        {
            if (claimIds != null && claimIds.Count > 0)
            {
                StringBuilder processedMsg = null;

                string maxNoOfItemsInBatchUpdateStr = ConfigurationHelper.GetValue(CoreConstants.PARAM_MAX_NO_OF_ITEMS_IN_BATCH_UPDATE);
                int maxNoOfItemsInBatchUpdate = String.IsNullOrEmpty(maxNoOfItemsInBatchUpdateStr) ? 0 : Convert.ToInt16(maxNoOfItemsInBatchUpdateStr);


                if (maxNoOfItemsInBatchUpdate > 0 && claimIds.Count > maxNoOfItemsInBatchUpdate)
                {
                    int currentPosition = 0;
                    int totalNoOfClaimsUpdated = 0;
                    IList<int> claimIdsInThisBatch = null;

                    while (currentPosition < claimIds.Count)
                    {
                        int noOfItemsInThisBatch = (claimIds.Count - currentPosition) < maxNoOfItemsInBatchUpdate ? claimIds.Count - currentPosition : maxNoOfItemsInBatchUpdate;
                        claimIdsInThisBatch = claimIds.Skip(currentPosition).Take(noOfItemsInThisBatch).ToList();

                        int updatedRecordCount = dh.UpdateData(SQLSource.GetP2PStatusUpdateToSentToTPASql(tpaId, claimIdsInThisBatch));
                        processedMsg = new StringBuilder("Set P2PStatus to ").Append(ClaimConstants.CLAIM_P2PSTATUS_SENT_TO_TPA_FOR_APPROVAL).Append(" for ").Append(updatedRecordCount).Append(" Claims in this batch.");
                        log.Info(processedMsg);
                        Console.WriteLine(processedMsg);

                        currentPosition = currentPosition + maxNoOfItemsInBatchUpdate;
                        totalNoOfClaimsUpdated = totalNoOfClaimsUpdated + updatedRecordCount;
                    }

                    processedMsg = new StringBuilder("Set P2PStatus to ").Append(ClaimConstants.CLAIM_P2PSTATUS_SENT_TO_TPA_FOR_APPROVAL).Append(" for ").Append(totalNoOfClaimsUpdated).Append(" Claims in total.");
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }
                else
                {
                    int updatedRecordCount = dh.UpdateData(SQLSource.GetP2PStatusUpdateToSentToTPASql(tpaId, claimIds.ToList<int>()));
                    processedMsg = new StringBuilder("Set P2PStatus to ").Append(ClaimConstants.CLAIM_P2PSTATUS_SENT_TO_TPA_FOR_APPROVAL).Append(" for ").Append(updatedRecordCount).Append(" Claims.");
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }
            }
        }


        private void ResetAllProviderRelatedInfoIfSensitive(DataRow drClaim)
        {
            bool isSensitive = Helper.GetBooleanValue(drClaim, CoreConstants.DBCOLUMN_IS_SENSITIVE);
            if (isSensitive)
            {
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_NAME] = DBNull.Value; 
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_FIRST_NAME] = DBNull.Value;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_LAST_NAME] = DBNull.Value;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_1] = DBNull.Value;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_ADDRESS_2] = DBNull.Value;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_CITY] = DBNull.Value;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = DBNull.Value;
                drClaim[CoreConstants.DBCOLUMN_PROVIDER_ZIP] = DBNull.Value;
                drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = DBNull.Value;
                drClaim[CoreConstants.DBCOLUMN_PAYEE] = DBNull.Value;

                drClaim[DBCOLUMN_RENDERING_PROVIDER] = DBNull.Value;

            }
        }
    }
}