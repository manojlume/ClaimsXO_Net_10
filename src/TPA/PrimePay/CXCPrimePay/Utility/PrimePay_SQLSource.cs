using System;
using System.Text;
using CXCCore;
using CXCPrimePay.Utility;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;
using System.Collections.Generic;

namespace CXC.PrimePay.Utility
{
    class PrimePay_SQLSource : CXCCore.Utility.SQLSource
    {
        public static SqlWithParameters GenSelectSqlForProviderMaster(string tpaId, IList<String> formattedTaxIdswithZipCodes)
        {
            // Get rows from ProviderMaster table
            StringBuilder sql = new StringBuilder();
            sql.Append("Select distinct TaxId, Zip ");
            sql.Append("from ProviderMaster ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Status in ('").Append(CXCCore.CoreConstants.PROVIDER_STATUS_PENDING).Append("','").Append(ClaimConstants.PROVIDER_STATUS_NOTIFIED).Append("')");
            sql.Append("and isnull(TaxId,'') +'_'+ isnull(Zip,'')").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_TAX_ID_WITH_ZIP));

            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TAX_ID_WITH_ZIP, formattedTaxIdswithZipCodes, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForMaxProviderId()
        {
            // Get max provider id from ProviderMaster table
            StringBuilder sql = new StringBuilder();
            sql.Append("select top(1) ProviderId ");
            sql.Append("from ProviderMaster Order by ProviderId desc ");
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateSqlForProviderInClaim(string tpaId)
        {
            // To update the Provider column in Claim table with GeneratedId column from ProviderMaster for CtCare.
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim ");
            sql.Append("set Claim.Provider=ProviderMaster.GeneratedId  ");
            sql.Append("from Claim INNER JOIN ProviderMaster  ");
                                    sql.Append("on ProviderMaster.TPAId = Claim.TPAId ");
                                    sql.Append("and ProviderMaster.Status in ('").Append(CXCCore.CoreConstants.PROVIDER_STATUS_PENDING).Append("','").Append(ClaimConstants.PROVIDER_STATUS_NOTIFIED).Append("')");
                                    sql.Append("and ProviderMaster.TaxId=Claim.ProviderId  ");
                                    sql.Append("and ProviderMaster.Zip = Claim.ProviderZip  ");
            sql.Append("where Claim.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Claim.Processed is null ");
            sql.Append("and Claim.servicetype = '").Append(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }
        

        public static SqlWithParameters GenUpdatePayTheProviderInClaim(string tpaId)
        {
            // To update the PayTheProvider column in Claim table  .
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim ");
            sql.Append("set claim.PayTheProvider = (Select TOP 1 (Eligibility.payeeindicator) ");
                                        sql.Append("from eligibility ");
                                        sql.Append("where Eligibility.filtertype = 'Eligibility' ");
                                        sql.Append("AND Claim.TPAId=Eligibility.TPAId ");
                                        sql.Append("AND Claim.EIN=Eligibility.EIN  ");
                                        sql.Append("AND Claim.PayorID = Eligibility.SubscriberSSN ");
                                        sql.Append("AND ( dbo.DecryptValue(Eligibility.MemberId)='' or  Eligibility.MemberId=Eligibility.SubscriberId )  ");
                                        sql.Append("AND Claim.ServiceFrom>=Eligibility.BenefitEffectiveDate  ");
                                        sql.Append("AND Claim.ServiceFrom<=Eligibility.BenefitTermDate ");
                                        sql.Append(") ");
            sql.Append("where Claim.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Claim.Processed is null ");
            sql.Append("and Claim.ServiceType = '").Append(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForZeroAmtClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim Set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and (isnull(Copay,0)=0 and isnull(Deductible,0)=0 and isnull(Coins,0)=0) ");
            updateSql.Append("and (isnull(OrgCopay,0)=0 and isnull(OrgDeductible,0)=0 and ISNULL(OrgCoins,0)=0) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForInvalidGroup(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim SET Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVGRP).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL  ");
            updateSql.Append("and NOT EXISTS( ");  // if records is not exist in Eligibility then INVGRP.
                            updateSql.Append("select 1 from eligibility e ");
                            updateSql.Append("where e.filterType='Eligibility' ");
                            updateSql.Append("and e.TPAId= Claim.TPAId ");
                            updateSql.Append("and e.EIN = Claim.EIN ");
                            updateSql.Append(" ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForSubstantiationClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_SUBSTANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ServiceType='").Append(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA).Append("' ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select 1 from eligibility e ");
                            updateSql.Append("where e.TPAId= claim.TPAId ");
                            updateSql.Append("and e.filterType='Substantiation' ");
                            updateSql.Append("and e.EIN = claim.EIN ");
                            updateSql.Append(" ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForInvalidParticipantClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and not exists ( ");  // INVPART based on SSN filter.
                                updateSql.Append("select 1 from Eligibility e ");
                                updateSql.Append("where e.filterType='Eligibility'");
                                updateSql.Append("and e.TPAId= Claim.TPAId ");
                                updateSql.Append("and e.EIN = Claim.EIN ");
                                updateSql.Append("and dbo.DecryptValue(e.SubscriberId) != ''  ");
                                updateSql.Append("and e.SubscriberSSN = Claim.PayorId )");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static new SqlWithParameters GenUpdateProcessedSqlForExpiredPlanClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_SERVICEDATEFILTER).Append("' ");
            updateSql.Append("where Id in ");
            updateSql.Append("( ");
                            updateSql.Append("select distinct id from Claim ");
                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and Processed is null ");
                            //Check if employee Records are exist.                    
                            updateSql.Append("and exists ( ");
                                            updateSql.Append("select 1 from Eligibility e ");
                                            updateSql.Append("where e.FilterType='Eligibility' ");
                                            updateSql.Append("and e.EIN=claim.EIN ");
                                            updateSql.Append("and e.TPAId= Claim.TPAId ");
                                            updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                                            updateSql.Append("and (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId) ");
                                            updateSql.Append(" ) ");

                            // Check if records are not exist between claim service Date.
                            updateSql.Append("and not exists ( ");
                                        updateSql.Append("select 1 from Eligibility e ");
                                        updateSql.Append("where e.FilterType='Eligibility' ");
                                        updateSql.Append("and e.EIN=claim.EIN ");
                                        updateSql.Append("and e.TPAId= Claim.TPAId ");
                                        updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                                        updateSql.Append("and (e.BenefitEffectiveDate <= Claim.ServiceFrom and e.BenefitTermDate>=claim.ServiceFrom)  ");
                                        updateSql.Append("and (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId) ");
                                        updateSql.Append(" ) ");
            updateSql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForMissingProviderTaxId(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_NOPROV).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null  ");
            updateSql.Append("and ( ProviderId is null OR ProviderId = '' OR ProviderZip is null OR ProviderZip='' ) ");
            updateSql.Append("and ServiceType='").Append(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForSpecialClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_SPECIAL).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and exists ");
                            updateSql.Append("( ");
                                        updateSql.Append("select Top (1) Id from eligibility e  ");
                                        updateSql.Append("where e.filterType='Eligibility' ");
                                        updateSql.Append("and e.TPAId= Claim.TPAId ");
                                        updateSql.Append("and e.EIN= claim.EIN  ");
                                        updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");
                                        updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                                        updateSql.Append("and (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId) ");
                                        updateSql.Append("and ( ");
                                        updateSql.Append("e.CategoryId = ").Append(GenerateCategoryId(ClaimConstants.EXPENSE_BUCKET_COPAY, true)).Append(" ");
                                                updateSql.Append("or ");
                                                updateSql.Append("e.CategoryId = ").Append(GenerateCategoryId(ClaimConstants.EXPENSE_BUCKET_DEDUCTIBLE, true)).Append(" ");
                                                updateSql.Append("or ");
                                                updateSql.Append("e.CategoryId = ").Append(GenerateCategoryId(ClaimConstants.EXPENSE_BUCKET_COINS, true)).Append(" ");
                                                updateSql.Append(") ");
                            updateSql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateSqlToStoreOriginalAmounts(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim SET OrgCopay = Copay,OrgDeductible=Deductible,OrgCoins=Coins ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed IS NULL  ");
            updateSql.Append("and (isnull(OrgCopay,0)=0 and  isnull(OrgDeductible,0)=0 and isnull(OrgCoins,0)=0 )  ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlForExpenseBucketCoverageClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set ExpenseBucketCoverage = ( ");
                                                        updateSql.Append("select ");
                                                        updateSql.Append("case ");
                                                                updateSql.Append("when exists ");
                                                                updateSql.Append("( ");
                                                                updateSql.Append("  select Top (1) Id from eligibility e  ");
                                                                updateSql.Append("    where e.filterType='Eligibility' ");
                                                                updateSql.Append("    and e.TPAId= Claim.TPAId ");
                                                                updateSql.Append("    and e.EIN= claim.EIN  ");
                                                                updateSql.Append("    and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate)   ");
                                                                updateSql.Append("    and e.SubscriberSSN = Claim.PayorId ");
                                                                updateSql.Append("    and (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId) ");
                                                                updateSql.Append("    and e.CategoryId = ").Append(GenerateCategoryId(ClaimConstants.EXPENSE_BUCKET_COPAY)).Append(" ");
                                                                updateSql.Append(" ) then 1 ");
                                                                updateSql.Append(" else  0 ");
                                                        updateSql.Append(" end | ");
                                                        updateSql.Append("case ");
                                                                updateSql.Append("when exists ");
                                                                updateSql.Append("( ");
                                                                updateSql.Append("  select Top (1) Id from eligibility e  ");
                                                                updateSql.Append("    where e.filterType='Eligibility' ");
                                                                updateSql.Append("    and e.TPAId= Claim.TPAId ");
                                                                updateSql.Append("    and e.EIN= claim.EIN  ");
                                                                updateSql.Append("    and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate)   ");
                                                                updateSql.Append("    and e.SubscriberSSN = Claim.PayorId ");
                                                                updateSql.Append("    and (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId) ");
                                                                updateSql.Append("    and e.CategoryId = ").Append(GenerateCategoryId(ClaimConstants.EXPENSE_BUCKET_DEDUCTIBLE)).Append(" ");
                                                                updateSql.Append(" ) then 10 ");
                                                                updateSql.Append(" else  0 ");
                                                        updateSql.Append(" end | ");
                                                        updateSql.Append("case ");
                                                                updateSql.Append("when exists ");
                                                                updateSql.Append("( ");
                                                                updateSql.Append("  select Top (1) Id from eligibility e  ");
                                                                updateSql.Append("    where e.filterType='Eligibility' ");
                                                                updateSql.Append("    and e.TPAId= Claim.TPAId ");
                                                                updateSql.Append("    and e.EIN= claim.EIN  ");
                                                                updateSql.Append("    and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate)   ");
                                                                updateSql.Append("    and e.SubscriberSSN = Claim.PayorId ");
                                                                updateSql.Append("    and (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId) ");
                                                                updateSql.Append("    and e.CategoryId = ").Append(GenerateCategoryId(ClaimConstants.EXPENSE_BUCKET_COINS)).Append(" ");
                                                                updateSql.Append(" ) then 100 ");
                                                                updateSql.Append(" else  0 ");
                                                        updateSql.Append(" end ) ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlToResetAmount(string tpaId, string serviceType, string expenseBucket)
        {

            int bitMask = ClaimConstants.BIT_MASK_EXPENSE_COPAY;
            string expenseBucketColumnNameInClaimTable = CoreConstants.DBCOLUMN_COPAY;
            if (String.Compare(expenseBucket, ClaimConstants.EXPENSE_BUCKET_DEDUCTIBLE) == 0)
            {
                bitMask = ClaimConstants.BIT_MASK_EXPENSE_DEDUCTIBLE;
                expenseBucketColumnNameInClaimTable = CoreConstants.DBCOLUMN_DEDUCTIBLE;
            }
            else if (String.Compare(expenseBucket, ClaimConstants.EXPENSE_BUCKET_COINS) == 0)
            {
                bitMask = ClaimConstants.BIT_MASK_EXPENSE_COINS;
                expenseBucketColumnNameInClaimTable = CoreConstants.DBCOLUMN_COINS;
            }


            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set ").Append(expenseBucketColumnNameInClaimTable).Append(" = 0 ");
            //updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(").Append(expenseBucketColumnNameInClaimTable).Append(",0) != 0 ");
            updateSql.Append("and ExpenseBucketCoverage & @").Append(ClaimConstants.SQL_PARAMETER_BIT_MASK).Append(" != @").Append(ClaimConstants.SQL_PARAMETER_BIT_MASK);



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_BIT_MASK, bitMask, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForNoExpenseCovered(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim Set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_EXPENSE_NOT_COVERED).Append("' ");
            updateSql.Append(", ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and (isnull(Copay,0)=0 and isnull(Deductible,0)=0 and isnull(Coins,0)=0) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlForProviderNotifiedStatus(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update ProviderMaster set Status='").Append(ClaimConstants.PROVIDER_STATUS_NOTIFIED).Append("' ,");
            sql.Append("LastUpdateDate=GETDATE() ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Status='PENDING' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenSelectSqlForALGProvidersState(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select GeneratedId , Name , Address1 , Address2 ,City , State , Zip , PhoneNumber, TaxId ,ProviderId Id ");
            sql.Append("FROM ProviderMaster ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Status = '").Append(CoreConstants.PROVIDER_STATUS_PENDING).Append("' ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenSelectSqlForGenerateALGClaimReport(string tpaId)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT DISTINCT e.EmployerCode,  e.SubscriberId, e.MemberID, c.ServiceFrom, ");
            sql.Append("c.ServiceTo, c.CoIns, c.Copay, c.Deductible, c.PayTheProvider, ");
            sql.Append("c.Provider, c.CarrierId, ");
            sql.Append("CASE ");
                    sql.Append("WHEN ISNULL(c.HasDummyClaimLineNumber, '0') = '1' ");
                        sql.Append("THEN c.ClaimNumber ");
                        sql.Append("ELSE c.ClaimNumber + c.ClaimRecordNum ");
                    sql.Append("END AS ClaimNumber, ");
            sql.Append("c.Id, c.ProviderName, c.ServiceType, PayeeIndicator, ");
            sql.Append("c.EIN, c.EmployeeFirstName, c.EmployeeLastName, c.PatientFirstName, c.PatientLastName, c.ClaimRecordNum, c.CrossOverDate, c.InNetwork, ");
            sql.Append("c.ProviderFirstName, c.ProviderLastName ");
            sql.Append("FROM Claim AS c ");
            sql.Append("LEFT JOIN Eligibility AS e ON (e.TPAId = '").Append(tpaId).Append("' AND e.FilterType = 'Eligibility' AND e.EIN = c.EIN AND c.PayorID = e.SubscriberSSN) ");
            sql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("AND c.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("AND (c.ServiceFrom >= e.BenefitEffectiveDate  AND c.ServiceFrom <= e.BenefitTermDate) ");
            sql.Append("AND ( ");
                    sql.Append("( "); //employee record using SSN match
                    sql.Append("(dbo.DecryptValue(c.PatientSSN)!='' AND c.PatientSSN= c.PayorId) ");
                    sql.Append("AND dbo.DecryptValue(e.SubscriberId) != '' ");
                    sql.Append("AND (dbo.DecryptValue(e.MemberId) = '' OR e.MemberId = e.SubscriberId) ");
                    sql.Append("AND c.PatientSSN = e.SubscriberSSN ");
                    sql.Append(") ");

                    sql.Append("OR  "); //employee record using name match
                    sql.Append("(dbo.DecryptValue(c.PatientSSN)='' ");
                    sql.Append("AND dbo.DecryptValue(e.SubscriberId) != '' ");
                    sql.Append("AND (c.EmployeeFirstName = c.PatientFirstName AND c.EmployeeLastName = c.PatientLastName) ");
                    sql.Append("AND (dbo.DecryptValue(e.MemberId) = '' OR e.MemberId = e.SubscriberId) ");
                    sql.Append("AND (e.SubscriberFirstName = c.PatientFirstName AND e.SubscriberLastName = c.PatientLastName) ");
                    sql.Append(") ");

                    sql.Append("OR ( "); //dependent record using ssn match
                    sql.Append("(dbo.DecryptValue(c.PatientSSN)!='' AND c.PatientSSN!= c.PayorId) ");
                    sql.Append("AND (dbo.DecryptValue(e.SubscriberId) != '' AND dbo.DecryptValue(e.MemberId) != '') ");
                    sql.Append("AND (dbo.DecryptValue(e.MemberSSN)!='' AND e.MemberSSN!=e.SubscriberSSN) ");
                    sql.Append("AND c.PatientSSN = e.MemberSSN ");
                    sql.Append(") ");

                    sql.Append("OR ( "); //dependent record using name match
                    sql.Append("( dbo.DecryptValue(c.PatientSSN)=''  OR dbo.DecryptValue(e.MemberSSN)='') ");
                    sql.Append("AND (dbo.DecryptValue(e.SubscriberId) != '' AND dbo.DecryptValue(e.MemberId) != '') ");
                    sql.Append("AND NOT (c.EmployeeFirstName = c.PatientFirstName AND c.EmployeeLastName = c.PatientLastName) ");
                    sql.Append("AND (e.MemberFirstName = c.PatientFirstName AND e.MemberLastName = c.PatientLastName) ");
                    sql.Append(") ");
            sql.Append(") ");




            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForDependentNotCoveredClaimsUsingCoverageType(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ( ");
                        updateSql.Append("( (PatientSSN is null or dbo.DecryptValue(PatientSSN)='') and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ) "); // dependent claim without SSN
                        updateSql.Append("or ");
                        updateSql.Append("(dbo.DecryptValue(PatientSSN)!='' and PatientSSN!=PayorId) "); // dependent claim SSN
            updateSql.Append(" ) ");
            updateSql.Append("and exists (select 1 from eligibility e ");    // Employee record exists with coveragetype as EEONLY
                        updateSql.Append("where e.FilterType='Eligibility' ");
                        updateSql.Append("and e.TPAId= Claim.TPAId ");
                        updateSql.Append("and e.EIN= Claim.EIN ");
                        updateSql.Append("and (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId) "); // employee SCC record
                        updateSql.Append("and e.CoverageType ='EEONLY' ");
                        updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                        updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");
                        updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForDependentNotCoveredClaimsUsingSSN(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and(dbo.DecryptValue(PatientSSN)!='' and PatientSSN!=PayorId) ");
            updateSql.Append("and not exists ");
                            updateSql.Append("(  ");
                            updateSql.Append("select 1 from eligibility e ");  //check if  dependent record doesnt exist in SCC by matching PatientSSN with MemberSSN
                            updateSql.Append("where e.FilterType='Eligibility' ");
                            updateSql.Append("and (dbo.DecryptValue(e.MemberId) !='' and  e.MemberId !=e.SubscriberId) ");
                            updateSql.Append("and e.TPAId= Claim.TPAId ");
                            updateSql.Append("and e.EIN= Claim.EIN ");
                            updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                            updateSql.Append("and Claim.PatientSSN = e.MemberSSN ");
                            updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");
                            updateSql.Append(" )  ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForDependentNotCoveredClaimsUsingName(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ( (PatientSSN is null or dbo.DecryptValue(PatientSSN)='') and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ) "); // dependent claim without SSN
            updateSql.Append("and not exists ");
                            updateSql.Append("(  "); ;
                            updateSql.Append("select 1 from eligibility e "); //check if  dependent record doesnt exist in SCC by matching PatientName with MemberName
                            updateSql.Append("where e.FilterType='Eligibility' ");
                            updateSql.Append("and (dbo.DecryptValue(e.MemberId) !='' and  e.MemberId !=e.SubscriberId) ");
                            updateSql.Append("and e.TPAId= Claim.TPAId ");
                            updateSql.Append("and e.EIN= Claim.EIN ");
                            updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                            updateSql.Append("and (e.MemberFirstName=Claim.PatientFirstName and e.MemberLastName=Claim.PatientLastName) "); // dependent SCC record matched with Name
                            updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");
                            updateSql.Append(")  ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNoAutoClaimsBasedOnClaimsCrossOver(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_NOTAUTOREIMBURSEMENT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and exists (select 1 from eligibility e ");
                        updateSql.Append("where e.FilterType='Eligibility' ");
                        updateSql.Append("and e.TPAId= Claim.TPAId ");
                        updateSql.Append("and e.EIN= Claim.EIN ");
                        updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                        updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");
                        updateSql.Append("and e.UserDefined2 ='N' ");
                        updateSql.Append(")  ");




            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForManualClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select Id, TPAId, CarrierId, Processed, EIN, EmployeeFirstName, EmployeeLastName, PayorId,");
            sql.Append("PatientFirstName,PatientSSN, PatientLastName, ");
            sql.Append("ClaimNumber, ClaimRecordNum , ");
            sql.Append("CONVERT(varchar(10), CrossOverDate, 126) AS CrossOverDate, CONVERT(varchar(10), ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), ServiceTo, 126) AS ServiceTo,");
            sql.Append("ServiceType, ReimbursementType, AdjustmentType,");
            sql.Append("Copay, Deductible, CoIns, ");
            sql.Append("ProviderFirstName,ProviderLastName,ProviderName,XOFileName  ");
            sql.Append("from claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ProcessedDate is null  ");
            sql.Append("and Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));
            // added condition not to include NEG and ADJ flagged claims in regular manual file generation
            sql.Append("and Processed NOT in ('").Append(ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM).Append("', '");
            sql.Append(PrimePay_Constants.CLAIM_PROCESSED_POSITIVE_ADJUSTMENT).Append("') ");
            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForManualAdjustmentClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select Id, TPAId, CarrierId, Processed, EIN, EmployeeFirstName, EmployeeLastName, PayorId,");
            sql.Append("PatientFirstName,PatientSSN, PatientLastName, ");
            sql.Append("ClaimNumber, ClaimRecordNum , ");
            sql.Append("CONVERT(varchar(10), CrossOverDate, 126) AS CrossOverDate, CONVERT(varchar(10), ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), ServiceTo, 126) AS ServiceTo,");
            sql.Append("ServiceType, ReimbursementType, AdjustmentType,");
            sql.Append("Copay, Deductible, CoIns, ");
            sql.Append("ProviderFirstName,ProviderLastName,ProviderName,XOFileName  ");
            sql.Append("from claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ProcessedDate is null  ");
            sql.Append("and Processed in ('").Append(ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM).Append("', '");
            sql.Append(PrimePay_Constants.CLAIM_PROCESSED_POSITIVE_ADJUSTMENT).Append("') ");
            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForCXCInsertedNegativeClaim(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and processed ='").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and ( isnull(copay,0)<0 or isnull(deductible,0)<0 or isnull(coins,0)<0 ) ");
            sql.Append("and Owner='CXC' ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForClaimsWithMultipleSubscriberOrDependentIds(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_INVALID_ELIGIBILITY_RECORD).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and processed is null ");
            sql.Append("and ( ");
                    sql.Append("( ");  //multiple employee ids for the same employee in employee or dependent claims
                            sql.Append("( (select count(*) from ( ");
                                                        sql.Append("select  distinct subscriberid  from eligibility e ");
                                                        sql.Append("where e.FilterType='Eligibility' ");
                                                        sql.Append("and e.TPAId= Claim.TPAId ");
                                                        sql.Append("and e.EIN= Claim.EIN ");
                                                        sql.Append("and e.SubscriberSSN = claim.payorid ");
                                                        sql.Append(")  d ");
                            sql.Append(")>1  ) ");
                    sql.Append(") ");
                    sql.Append("or ");
                    sql.Append("( "); // multiple dependent ids for the same dependent in dep claims with patient ssn
                            sql.Append("(dbo.DecryptValue(PatientSSN)!='' and PatientSSN!=PayorId) ");
                            sql.Append("and ( (select count(*) from ( ");
                                                            sql.Append("select  distinct memberid  from eligibility e ");
                                                            sql.Append("where e.FilterType='Eligibility' ");
                                                            sql.Append("and e.TPAId= Claim.TPAId ");
                                                            sql.Append("and e.EIN= Claim.EIN ");
                                                            sql.Append("and e.SubscriberSSN = claim.payorid ");
                                                            sql.Append("and e.memberssn =  claim.Patientssn ");
                                                            sql.Append(")  d ");
                           sql.Append(")>1  ) ");
                    sql.Append(") ");
                    sql.Append("or ");
                    sql.Append("( "); // multiple depende   nt ids for the same dependent in dep claims without patient ssn
                            sql.Append("((PatientSSN is null or dbo.DecryptValue(PatientSSN)='') and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ) ");
                            sql.Append("and ( (select count(*) from ( ");
                                                            sql.Append("select  distinct memberid  from eligibility e ");
                                                            sql.Append("where e.FilterType='Eligibility' ");
                                                            sql.Append("and e.TPAId= Claim.TPAId ");
                                                            sql.Append("and e.EIN= Claim.EIN ");
                                                            sql.Append("and e.SubscriberSSN = claim.payorid ");
                                                            sql.Append("and ( e.memberfirstname = claim.PatientFirstName  and e.memberlastname = claim.PatientLastName ) ");
                                                            sql.Append(")  d ");
                            sql.Append(")>1  ) ");
                    sql.Append(") ");
            sql.Append(") ");




            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters UpdatePatientSSNBasedOnPatientID(string tpaId, string carrierId, string serviceType = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim  ");
            sql.Append("set PatientSSN =  ");
            sql.Append("Case WHEN RIGHT(dbo.DecryptValue(PatientId), 2) = " + PrimePay_Constants.CLAIM_INDICATOR_FOR_UBH_DEPENDENCY_CODE_EMPLOYEE);
                                sql.Append("Then PayorId ");
                                sql.Append("end ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Processed is null ");
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            sql.Append("and ServiceTypeCode='").Append(PrimePay_Constants.SERVICE_TYPE_CODE_FOR_CTCARE_UBH_CLAIMS).Append("' ");
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenDeleteSqlForMembers(string tpaId, string carrierId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("delete from MemberMap ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNegativeClaim(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_UNMATCHED_REVERSAL_CLAIM).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and ( isnull(copay,0)<0 or isnull(deductible,0)<0 or isnull(coins,0)<0 or isnull(NotCovered,0)<0 or isnull(TotalPatientLiability,0)<0 or isnull(Overbeyond,0)<0) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForPositiveAdjustmentClaim(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update claim set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_POSITIVE_ADJUSTMENT).Append("' ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and  Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and reimbursementtype='").Append(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT).Append("' ");
            sql.Append("and not ( isnull(copay,0)<0 or isnull(deductible,0)<0 or isnull(coins,0)<0 or isnull(NotCovered,0)<0 or isnull(TotalPatientLiability,0)<0 or isnull(Overbeyond,0)<0) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateEINsUsingSubgroups(string tpaId, string carrierId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update Claim set GroupId = EIN, EIN = substring(DivisionId,1,len(DivisionId)-4) ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            sql.Append("and Processed is null ");
            sql.Append("and EIN in ( ");
                        sql.Append("select distinct TPAEmployerId from EmployerRule er ");
                        sql.Append("where er.TPAId = Claim.TPAId ");
                        sql.Append("and er.CarrierId = Claim.CarrierId ");
                        sql.Append("and er.RuleName = '").Append(PrimePay_Constants.EMPLOYER_RULE_NAME_USE_SUB_GROUPS).Append("' "); ;
            sql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        private static string GenerateCategoryId(string expenseBucket, Boolean specialCode = false)
        {
            StringBuilder sql = new StringBuilder();
            string specialCodeSuffix = string.Empty;
            if (specialCode)
            {
                specialCodeSuffix = "+ 'S'";
            }

            sql.Append(" 'X'+ (Case Claim.InNetwork  When 'Y' Then 'IN'  When 'N' Then 'OU' End) + ");
            sql.Append("(Case Claim.Servicetype When 'H' Then  'MED'  When 'P' Then 'RX' end) + ");

            if (String.Compare(expenseBucket, ClaimConstants.EXPENSE_BUCKET_COPAY).Equals(0))
            {
                sql.Append("'COP'").Append(specialCodeSuffix);
            }
            else if (String.Compare(expenseBucket, ClaimConstants.EXPENSE_BUCKET_DEDUCTIBLE).Equals(0))
            {
                sql.Append("'DED'").Append(specialCodeSuffix);
            }
            else if (String.Compare(expenseBucket, ClaimConstants.EXPENSE_BUCKET_COINS).Equals(0))
            {
                sql.Append("'COIN'").Append(specialCodeSuffix);
            }
            
            return sql.ToString();
        }


    }
}
