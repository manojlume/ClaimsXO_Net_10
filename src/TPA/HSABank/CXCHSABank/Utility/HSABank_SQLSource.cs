using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Utility;
using CXCDataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace CXC.HSABank.Utility
{
    public class HSABank_SQLSource : CXCCore.Utility.SQLSource
    {
        public static SqlWithParameters GenUpdatePayTheProviderSqlForNonPharmaClaims(string tpaId)
        {
            StringBuilder updateSql = new();
            updateSql.Append("update Claim set PayTheProvider = '1' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ServiceType != 'P' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ProviderAddress1 is not null ");
            updateSql.Append("and (ProviderName is not null or ProviderFirstName is not null or ProviderLastName is not null) ");

            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlToFilterPharmaClaims(string tpaId, IList<String> listOfCarriersExcludedForPharmaClaimsFilter)
        {

            StringBuilder updateSql = new();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append("', ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and CarrierId").Append(GetParameterizedNotInClause(ClaimConstants.SQL_PARAMETER_LIST_OF_CARRIERIDS));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ServiceType = '").Append(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA).Append("' ");

            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_LIST_OF_CARRIERIDS, listOfCarriersExcludedForPharmaClaimsFilter, CXCDataAccess.Constants.DBTYPE_STRING, true));

            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlToFilterReversalsAndAdjustmentsClaims(string tpaId)
        {

            StringBuilder updateSql = new();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append("', ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ReimbursementType in ('R', 'A') ");

            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForInvalidGroupInClaims(string tpaId)
        {

            StringBuilder updateSql = new();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVGRP).Append("', ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null  ");
            updateSql.Append("and not exists ( ");
            updateSql.Append("select 1 from Eligibility e ");
            updateSql.Append("where e.TPAId = Claim.TPAId ");
            updateSql.Append("and e.EIN = Claim.EIN ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public new static SqlWithParameters GenUpdateProcessedSqlForInvalidParticipantInClaims(string tpaId)
        {
            StringBuilder updateSql = new();
            updateSql.Append("update Claim set  Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append("', ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null  ");
            updateSql.Append("and not exists ( ");
            updateSql.Append("select 1 from Eligibility e ");
            updateSql.Append("where e.TPAId = Claim.TPAId ");
            updateSql.Append("and e.EIN = Claim.EIN ");
            updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public new static SqlWithParameters GenUpdateProcessedSqlForExpiredPlanClaims(string tpaId)
        {

            StringBuilder updateSql = new();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_SERVICEDATEFILTER).Append("', ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and not ServiceFrom between ");
            updateSql.Append("( ");
            updateSql.Append("select min(BenefitEffectiveDate) from Eligibility e ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and e.EIN = claim.EIN ");
            updateSql.Append("and e.SubscriberSSN = claim.PayorId ");
            updateSql.Append(") ");
            updateSql.Append("and ");
            updateSql.Append("( ");
            updateSql.Append("select max(RunOutDate) from Eligibility e ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and e.EIN = claim.EIN ");
            updateSql.Append("and e.SubscriberSSN = claim.PayorId ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateFromEligSqlForValidClaims(string tpaId)
        {
            StringBuilder updateSql = new();
            updateSql.Append("update Claim set TargetSystem = elg1.TargetSystem, EmployeeFirstName= elg1.SubscriberFirstName, EmployeeLastName=elg1.SubscriberLastName ");
            updateSql.Append("from Eligibility elg1 ");
            updateSql.Append("where Claim.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Claim.Processed is null ");
            updateSql.Append("and elg1.TPAId = Claim.TPAId ");
            updateSql.Append("and elg1.Id = (select max(Id) from Eligibility elg2 where elg2.TPAId = elg1.TPAId and elg2.SubscriberSSN = Claim.PayorId) ");


            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForValidClaims(string tpaId)
        {
            StringBuilder updateSql = new();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            updateSql.Append("where Claim.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Claim.Processed is null ");

            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForTPAClaimsImport(string tpaId, string targetInstanceId, string carrierId = null, string serviceType = null, string ein = null)
        {
            StringBuilder selectSql = new();
            selectSql.Append("select c1.*, ");
            selectSql.Append("c2.ProviderName, c2.ProviderFirstName, c2.ProviderLastName, ");
            selectSql.Append("c2.ProviderAddress1, c2.ProviderAddress2, c2.ProviderCity, c2.ProviderState, c2.ProviderZip ");
            selectSql.Append("from ( ");
                                    selectSql.Append("select TargetSystem, CarrierId, EIN, ServiceType, PayTheProvider, PayorId, EmployeeFirstName, EmployeeLastName, ClaimNumber, ");
                                    selectSql.Append("coalesce(nullif(PatientFirstName,''), EmployeeFirstName) PatientFirstName, ");
                                    selectSql.Append("case when nullIf(PatientFirstName, '') is null then EmployeeLastName else PatientLastName end PatientLastName, ");
                                    selectSql.Append("min(ServiceFrom) ServiceFrom, max(ServiceTo) ServiceTo, ");
                                    selectSql.Append("sum(isnull(Copay,0) + isnull(Deductible,0) + isnull(Coins,0) + isnull(TotalPatientLiability,0)) TotalPatientLiability, ");
                                    selectSql.Append("min(CrossoverDate) CrossoverDate , min(ServiceRecordNum) ServiceRecordNum ");

                                    selectSql.Append("from Claim ");
                                    selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    selectSql.Append("and TargetSystem").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM));
                                    if (!String.IsNullOrEmpty(carrierId))
                                    {
                                        selectSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                                    }
                                    if (!String.IsNullOrEmpty(serviceType))
                                    {
                                        selectSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                                    }
                                    if (!String.IsNullOrEmpty(ein))
                                    {
                                        selectSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
                                    }

                                    selectSql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
                                    selectSql.Append("and ClaimReceiptType = 'NOT DENIED' ");
                                    selectSql.Append("group by TargetSystem, CarrierId, EIN, ServiceType, PayTheProvider, PayorId, EmployeeFirstName, EmployeeLastName, coalesce(nullif(PatientFirstName,''), EmployeeFirstName),  case when nullIf(PatientFirstName, '') is null then EmployeeLastName else PatientLastName end, ClaimNumber ");
            selectSql.Append(") c1 ");
            selectSql.Append("left join Claim c2 on ( ");
                                                        selectSql.Append("c2.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                        selectSql.Append("and c2.TargetSystem").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM));
                                                        selectSql.Append("and c2.Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
                                                        selectSql.Append("and c2.ServiceRecordNum = c1.ServiceRecordNum ");
            selectSql.Append(") ");



            SqlWithParameters sqlWithParameters = new()
            {
                Sql = selectSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM, targetInstanceId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static new SqlWithParameters GenUpdateProcessedSqlForClaimsIncludedInImportFile(string tpaId, string targetInstanceId, string carrierId = null, string serviceType = null, string ein = null)
        {
            StringBuilder updateSql = new();
            updateSql.Append("update Claim set  Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_YES).Append("', ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and TargetSystem").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM));
            if (!String.IsNullOrEmpty(carrierId))
            {
                updateSql.Append("and CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                updateSql.Append("and ServiceType").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                updateSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            updateSql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            updateSql.Append("and ClaimReceiptType = 'NOT DENIED' ");



            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TARGET_SYSTEM, targetInstanceId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, serviceType, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForCountMetricsData(string tpaId)
        {
            StringBuilder sql = new ();

            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_PARTICIPANTS).Append("' Name, count(distinct(SubscriberSSN)) Value, year(getDate()) Year ");
            sql.Append("from Eligibility ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and FilterType = 'Eligibility' ");
          

            sql.Append("union ");


            sql.Append("select '").Append(HSABank_Constants.METRIC_NAME_TOTAL_PARTICIPANTS_WITH_NOTIONAL_PLANS).Append("' Name, count(distinct(SubscriberSSN)) Value, year(getDate()) Year ");
            sql.Append("from Eligibility ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and FilterType = 'Eligibility' ");
            sql.Append("and PlanName != '").Append(HSABank_Constants.CLAIM_INDICATOR_FOR_PLAN_NAME_HSA).Append("' ");
            

            sql.Append("union ");


            sql.Append("select '").Append(HSABank_Constants.METRIC_NAME_TOTAL_PARTICIPANTS_WITH_ONLY_HSA_PLANS).Append("' Name, count(distinct(SubscriberSSN)) Value, year(getDate()) Year ");
            sql.Append("from Eligibility e1 ");
            sql.Append("where e1.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and e1.FilterType = 'Eligibility' ");
            sql.Append("and e1.PlanName = '").Append(HSABank_Constants.CLAIM_INDICATOR_FOR_PLAN_NAME_HSA).Append("' ");
            sql.Append("and not exists ( ");
                            sql.Append("select 1 from Eligibility e2 ");
                            sql.Append("where e2.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            sql.Append("and e2.PlanName != '").Append(HSABank_Constants.CLAIM_INDICATOR_FOR_PLAN_NAME_HSA).Append("' ");
                            sql.Append("and e2.SubscriberSSN = e1.SubscriberSSN ");
            sql.Append(") ");


            sql.Append("union ");


            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_TPA_EMPLOYERS).Append("' Name, count(distinct(UserDefined1)) Value, year(getDate()) Year ");
            sql.Append("from Eligibility ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and FilterType = 'Eligibility' ");
            
                       

            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenSelectSqlForTriggerFile(string tpaId, string groupId)
        {
            var selectSql = new StringBuilder();

            selectSql.Append("select SubscriberSSN, Account, SubscriberLastName, SubscriberFirstName, ");

                        //Note: the max of null or date returns Date, the min of null or date returns Date. Therefore, we do not to use Exists clause in our SQL.
                        // FSAXEOBEffectiveDate 
                        selectSql.Append(" ( ");
                            selectSql.Append("select min(BenefitEffectiveDate) ");
                            selectSql.Append("from ( ");
                                selectSql.Append("select min(BenefitEffectiveDate) BenefitEffectiveDate ");
                                selectSql.Append("from dbo.Eligibility ");
                                selectSql.Append("where SubscriberSSN = e.SubscriberSSN and Account = e.Account and PlanName not like '%Health Savings Account%' ");

                                selectSql.Append("union ");

                                selectSql.Append("select ");
                                selectSql.Append("case ");
                                        selectSql.Append("when e2.BenefitEffectiveDate is null then null ");
                                        selectSql.Append("when e2.BenefitEffectiveDate > datefromparts(year(getdate()), 1, 1) then e2.BenefitEffectiveDate ");
                                        selectSql.Append("else datefromparts(year(getdate()), 1, 1) ");
                                selectSql.Append("end ");
                                selectSql.Append("from ( ");
                                        selectSql.Append("select min(BenefitEffectiveDate) BenefitEffectiveDate ");
                                        selectSql.Append("from dbo.Eligibility ");
                                        selectSql.Append("where SubscriberSSN = e.SubscriberSSN and Account = e.Account and PlanName like '%Health Savings Account%' ");
                                        selectSql.Append(") e2 ");
                                selectSql.Append(") e1 ");
                        selectSql.Append(" ) FSAXEOBEffectiveDate, ");


                        // FSAXEOBStopDate
                        selectSql.Append(" ( ");
                            selectSql.Append("select max(PlanEndDate) ");
                            selectSql.Append("from ( ");
                                        selectSql.Append("select max(PlanEndDate) PlanEndDate ");
                                        selectSql.Append("from dbo.Eligibility ");
                                        selectSql.Append("where SubscriberSSN = e.SubscriberSSN and Account = e.Account and PlanName not like '%Health Savings Account%' ");

                                        selectSql.Append("union ");

                                        selectSql.Append("select cast(concat(year(getdate()), '1231') as date) ");
                                        selectSql.Append("from dbo.Eligibility ");
                                        selectSql.Append("where SubscriberSSN = e.SubscriberSSN and Account = e.Account and PlanName like '%Health Savings Account%' ");
                            selectSql.Append(") e2 ");
                        selectSql.Append(" ) FSAXEOBStopDate, ");


                        // FSAXBenendDate
                        selectSql.Append(" ( ");
                            selectSql.Append("select max(RunOutDate) ");
                            selectSql.Append("from ( ");
                                    selectSql.Append("select max(RunOutDate) RunOutDate ");
                                    selectSql.Append("from dbo.Eligibility ");
                                    selectSql.Append("where SubscriberSSN = e.SubscriberSSN and Account = e.Account and PlanName not like '%Health Savings Account%' ");

                                    selectSql.Append("union ");

                                    selectSql.Append("select cast(concat(year(getdate()) + 1, '1231') as date) ");
                                    selectSql.Append("from dbo.Eligibility ");
                                    selectSql.Append("where SubscriberSSN = e.SubscriberSSN and Account = e.Account and PlanName like '%Health Savings Account%' ");

                            selectSql.Append(") e3 ");
                        selectSql.Append(" ) FSAXBenendDate ");

            selectSql.Append("from dbo.Eligibility e ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and GroupId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_GROUP_ID));
            selectSql.Append("group by SubscriberSSN, Account, SubscriberLastName, SubscriberFirstName");

            var sqlWithParameters = new SqlWithParameters
            {
                Sql = selectSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_GROUP_ID, groupId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



    }
}
