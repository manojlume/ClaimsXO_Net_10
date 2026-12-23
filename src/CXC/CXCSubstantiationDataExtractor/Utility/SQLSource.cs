using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using CXCDataAccess.Model;

namespace CXCSubstantiationDataExtractor.Utility
{
    public class SQLSource
    {



        private SQLSource()
        {
        }

        public static SqlWithParameters GetYearFOrEmployerStatsSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" select distinct ");
            sql.Append(" datepart (year, TransactionDate) as year");
            sql.Append(" from DebitCardTransaction");
            sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;
        }

        public static SqlWithParameters GetEmployerReportFromDebitCardTransactionSql(string tpaId, int Year)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append(" select ").Append(Year).Append(" as Year,employerstats.TPAID,employerstats.EIN,e.Employername,EmployerStats.TotalTransactions,  ");
            sql.Append("  EmployerStats.TransactionsSubstantiatedByCXC, EmployerStats.TransactionsYetToBeSubstantiated ,EmployerStats.TransactionsWithNoClaims ,  ");
            sql.Append("  case EmployerStats.TransactionsSubstantiatedByCXC + EmployerStats.TransactionsYetToBeSubstantiated ");
            sql.Append("    when 0 Then 0 ");
            sql.Append("    else ((cast(EmployerStats.TransactionsSubstantiatedByCXC as decimal) * 100) / (cast(EmployerStats.TransactionsSubstantiatedByCXC as decimal) + cast(EmployerStats.TransactionsYetToBeSubstantiated as decimal))) ");
            sql.Append("    end as SubstantiationPercentage ");
            sql.Append("  	  from (select EIN,tpaid,  ");
            sql.Append("sum(case WHEN status Not in ('DUP','INELIGCHNL','INVCHNL','INVGRP','NOSUBSTANT','OLDTRAN',  ");
            sql.Append("'XINVGRP','XNOSUBSTANT','XXNOCLAIMS','XXNOMATCH') then 1 else 0 end)  TotalTransactions,  ");
            sql.Append("sum(case when status in ('CXCSUBSTANT','XCXCSUBSTANT') then 1 else 0 end) TransactionsSubstantiatedByCXC,  ");
            sql.Append("sum(case when status in ('NOMATCH','XNOMATCH') then 1 else 0 end) TransactionsYetToBeSubstantiated,  ");
            sql.Append("sum(case when status in ('NOCLAIMS','XNOCLAIMS') then 1 else 0 end) TransactionsWithNoClaims  ");
            sql.Append("from debitcardtransaction  ");
            sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and   datepart(year, TransactionDate) ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_YEAR));
            sql.Append(" group by EIN,TPAId) EmployerStats  ");
            sql.Append("left join  ");
            sql.Append("(Select TPAId,EIN,EmployerName from Eligibility  e1  ");
            sql.Append(" where id = (select top 1 id from Eligibility e2  ");
            sql.Append(" where e1.EIN= e2.ein ");
            sql.Append(" and e1.TpaId=e2.TpaId");
            sql.Append(" order by employerName) ");
            sql.Append(") as e  ");
            sql.Append("on (employerstats.EIN = e.EIN  and EmployerStats.TPAId = e.TPAId)  ");
            sql.Append("	where  exists ");
            sql.Append("	(  ");
            sql.Append("select 1  ");
            sql.Append("from DebitCardTransaction as d  ");
            sql.Append("where status IN( 'CXCSUBSTANT', 'XCXCSUBSTANT','NOMATCH', 'NOCLAIMS', 'XNOMATCH', 'XNOCLAIMS' )  ");
            sql.Append("and datepart(year, TransactionDate) ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_YEAR));
            sql.Append("and d.EIN = EmployerStats.EIN  ");
            sql.Append("and d.TPAId= EmployerStats.TPAId  ");
            sql.Append(")  ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_YEAR, Year, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }

        public static SqlWithParameters GetEmployerMatchingReportSql(string tpaId)
        {

            StringBuilder sql = new StringBuilder();
            sql.Append(" select employerStats.TPAId, ");
            sql.Append("        employerStats.EIN, ");
            sql.Append("        e.employerName as Name ,");
            sql.Append("        employerStats.TransactionsSubstantiatedByCXC, ");
            sql.Append("        employerStats.substantiationDate ");
            sql.Append(" from ");
            sql.Append(" ( ");
            sql.Append("     select TPAID, ");
            sql.Append("            EIN, ");
            sql.Append("            count(*) as TransactionsSubstantiatedByCXC, ");
            sql.Append("            convert( datetime2, convert(varchar(255), LastUpdatedDate, 102), 102) as substantiationDate ");
            sql.Append("     from DebitCardTransaction ");
            sql.Append("     where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append("     and status  in ('CXCSUBSTANT','XCXCSUBSTANT')  ");
            sql.Append("     group by TPAId, ");
            sql.Append("              ein, ");
            sql.Append("              convert( datetime2, convert(varchar(255), LastUpdatedDate, 102), 102) ");
            sql.Append(" ) employerStats ");
            sql.Append(" left join  ");
            sql.Append("(Select TPAId,EIN,EmployerName from Eligibility  e1  ");
            sql.Append(" where id = (select top 1 id from Eligibility e2  ");
            sql.Append(" where e1.EIN= e2.ein ");
            sql.Append(" and e1.TpaId=e2.TpaId");
            sql.Append(" order by employerName) ");
            sql.Append(" and     e1.filtertype = 'Substantiation') as e  ");
            sql.Append("  on(employerstats.ein = e.ein ");
            sql.Append("                             and employerstats.tpaid = e.tpaid) ");
            sql.Append(" where employerstats.TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;
        }

        public static SqlWithParameters GetSearchClaimsDataFromClaimSql(string lastExtractDateTimeStr, string tpaId, long startId, long endId)
        {

            StringBuilder sql = new StringBuilder();
            sql.Append(" select Id,TPAId,CarrierId,EIN, ");
            sql.Append(" ClaimNumber,ClaimRecordNum,ServiceType,CrossOverDate,ServiceFrom, ");
            sql.Append(" ProcessedDate,PayorId,PatientLastName,[Owner], ");
            sql.Append(" ProviderName,ProviderFirstName,ProviderLastName,  ");
            sql.Append(" Deductible,Copay ,CoIns ,TotalPatientLiability,0 as BalanceAmt,Processed,");
            sql.Append(" ReimbursementType,XoFileName,'Claim' as SourceTable ");
            sql.Append(" from ");
            sql.Append(" Claim C1 ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and C1.Processed <> 'CONSOLIDATED' ");
            sql.Append(" and id  between @").Append(Constants.SQL_PARAMETER_START_ID).Append(" and @").Append(Constants.SQL_PARAMETER_END_ID);
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sql.Append(" and  ProcessedDate >  @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");
            }


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_START_ID, startId, CXCDataAccess.Constants.DBTYPE_INT));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_END_ID, endId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }

        public static SqlWithParameters GetSearchClaimsDataFromClaimAndConsolidatedClaimSql(string lastExtractDateTimeStr, string tpaId, long startId, long endId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select ");
            #region columns
            sql.Append("cc.ID , ");
            sql.Append("c.TPAId , ");
            sql.Append("c.CarrierId , ");
            sql.Append("c.EIN as EIN, ");
            sql.Append("c.ClaimNumber , ");
            sql.Append("c.ClaimRecordNum , ");
            sql.Append("c.ServiceType , ");
            sql.Append("c.CrossOverDate , ");
            sql.Append("c.ServiceFrom , ");
            sql.Append("cc.LastUpdatedDate ProcessedDate, ");
            sql.Append("c.PayorId , ");
            sql.Append("c.PatientLastName , ");
            sql.Append("c.[Owner] , ");
            sql.Append("c.ProviderName , ");
            sql.Append("c.ProviderFirstName , ");
            sql.Append("c.ProviderLastName , ");
            sql.Append("c.Deductible , ");
            sql.Append("c.Copay , ");
            sql.Append("c.CoIns , ");
            sql.Append("c.TotalPatientLiability , ");
            sql.Append("cc.BalanceAmt , ");
            sql.Append("cc.Status , ");
            sql.Append("c.ReimbursementType , ");
            sql.Append("c.XOFileName , ");
            sql.Append("'ConsolidatedClaim' as SourceTable ");

            #endregion columns
            sql.Append("from ConsolidatedClaim cc ");
            sql.Append("left join Claim c on ( ");
            sql.Append("c.Processed='CONSOLIDATED' ");
            sql.Append("and c.TPAId = cc.TPAId ");
            sql.Append("and c.CarrierId = cc.CarrierId ");
            sql.Append("and c.ServiceType = cc.Channel ");
            sql.Append("and c.EIN = cc.EIN ");
            sql.Append("and c.ClaimNumber = cc.ClaimNumber ");
            sql.Append("and c.ServiceFrom = cc.ServiceFrom ");
            sql.Append("and c.CrossoverDate = cc.CrossoverDate ");
            sql.Append(") ");
            sql.Append(" where cc.TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and cc.Id between @").Append(Constants.SQL_PARAMETER_START_ID).Append(" and @").Append(Constants.SQL_PARAMETER_END_ID);
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {

                sql.Append(" and  cc.LastUpdatedDate   >   @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");
            }

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_START_ID, startId, CXCDataAccess.Constants.DBTYPE_INT));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_END_ID, endId, CXCDataAccess.Constants.DBTYPE_INT));

            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }


            return sqlWithParameters;

        }

        public static SqlWithParameters GetMaxAndMinIdfromConsolidatedClaimSql( string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select isnull (min(id),0), isnull (max(id),0) from consolidatedclaim ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));


            return sqlWithParameters;
        }

        public static SqlWithParameters GetMaxAndMinIdfromClaimSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select isnull (min(id),0), isnull (max(id),0) from claim ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and   Processed <> 'CONSOLIDATED'    ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;


        }

        public static SqlWithParameters GetSearchTransactionsDataSql(string lastExtractDateTimeStr, string tpaId, long startId, long endId)
        {

            StringBuilder sql = new StringBuilder();
            sql.Append(" select   ");
            sql.Append(" Id as CXCId,   ");
            sql.Append(" TPAId,   ");
            sql.Append(" TPATransactionId,   ");
            sql.Append(" XOFileName,   ");
            sql.Append(" CrossoverDate,   ");
            sql.Append(" Channel,   ");
            sql.Append(" ServiceDate,   ");
            sql.Append(" TransactionDate  ,   ");
            sql.Append(" Amt,   ");
            sql.Append(" EIN,   ");
            sql.Append(" ProviderName  ,  ");
            sql.Append(" ParticipantSSN,   ");
            sql.Append(" ParticipantLastName,  ");
            sql.Append(" Status,   ");
            sql.Append(" IsSubstantiated,  ");
            sql.Append(" LastUpdatedDate  ");

            sql.Append(" from DebitCardTransaction  ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and  id between @").Append(Constants.SQL_PARAMETER_START_ID).Append(" and @").Append(Constants.SQL_PARAMETER_END_ID);
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {

                sql.Append(" and  LastUpdatedDate  > @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");
            }


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_START_ID, startId, CXCDataAccess.Constants.DBTYPE_INT));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_END_ID, endId, CXCDataAccess.Constants.DBTYPE_INT));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }
            return sqlWithParameters;


        }

        public static SqlWithParameters GetMaxAndMinIdfromTransactionsSql( string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select isnull (min(id),0), isnull (max(id),0) from DebitcardTransaction ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));


            return sqlWithParameters;


        }

        public static SqlWithParameters GetMinAndMaxIdfromSubstantiatedTransactionsSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select isnull (min(id),0) MinId, isnull (max(id),0) MaxId from SubstantiatedTransaction ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));


            return sqlWithParameters;


        }

        public static SqlWithParameters GetCompleteProcessLastExtractDateSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select LastExtractDateTime");
            sql.Append(" from ").Append(Constants.TBL_WORKFLOW_STATE).Append(" ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and  EntityName='CompleteProcess' ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GetWorkflowStateSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select EntityName, LastExtractDateTime, LastExtractStatus ");
            sql.Append(" from ").Append(Constants.TBL_WORKFLOW_STATE).Append(" ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" order by SequenceNumber ");
            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

        public static SqlWithParameters GetDashBoardDataSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" select TPAId,Year,Name,Value,ValueType from [Metric]  ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and IsLatest = 1 ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;


        }

        public static SqlWithParameters GetFlagsSql(IList<string> tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select Name,Type,Tpaid,[Desc],AppliesTo from flag  ");
            sql.Append(" where  TPAId ").Append(GetParameterizedInClause(Constants.SQL_PARAMETER_TPA_ID));


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING, true));

            return sqlWithParameters;

        }

        public static SqlWithParameters GetCarrierIdsFromClaimSql(string lastExtractDateTimeStr, string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select distinct TPAId ,CarrierId from Claim  ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {

                sql.Append("  and  ProcessedDate > @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");
            }

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }
            return sqlWithParameters;

        }

        public static SqlWithParameters GetCarrierIdsFromCarrierDataSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select  distinct TPAId ,CarrierId from CarrierData ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;
        }

        public static SqlWithParameters GetFeedsInsertedSinceLastExtractDateSql(string lastExtractDateTimeStr, string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" select Id ,TPAId  ,CarrierId ,Channel ,  ");
            sql.Append(" EIN ,CrossoverDate ,Type,Name  from Feed  ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {

                sql.Append(" and  LastInsertedDateTime  >=    @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");

            }
            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }
            return sqlWithParameters;


        }

        public static SqlWithParameters GetOperationStateDataSql(string lastExtractDateTimeStr, string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" select Id as CXCId, TPAId, OperationName, TimeStamp, ExitCode, State from OperationState  ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sql.Append("  and  TimeStamp >=  @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");

            }

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {

                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }
            return sqlWithParameters;


        }

        public static SqlWithParameters GetIdsForConsolidatedClaimsUpdatedSinceLastExtractDateSql(string lastExtractDateTimeStr, string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" select TPAId ,Id,'ConsolidatedClaim' as SourceTable ");
            sql.Append(" from consolidatedclaim ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sql.Append(" and  LastUpdatedDate  >  @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");
            }
            sql.Append(" order by Id    ");
            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }
            return sqlWithParameters;
        }

        public static SqlWithParameters GetIdsForClaimsUpdatedSinceLastExtractDateSql(string lastExtractDateTimeStr, string tpaId )
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" select TPAId ,Id ,'Claim' as SourceTable ");
            sql.Append(" from claim ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and   Processed <> 'CONSOLIDATED'    ");
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sql.Append(" and  ProcessedDate  >  @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");
            }
            sql.Append(" order by Id    ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GetIdsForTransactionsUpdatedSinceLastExtractDateSql(string lastExtractDateTimeStr, string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" select TPAId,Id ,'DebitCardTransaction' as SourceTable ");
            sql.Append(" from DebitcardTransaction ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sql.Append(" and LastUpdatedDate  >  @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");
            }
            sql.Append(" order by  Id ");
            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }
            return sqlWithParameters;

        }

        public static SqlWithParameters GetDeleteUpdatedClaimsSql(string sourceTable, string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" delete  ");
            sql.Append(" from ClaimsData  ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and CXCId in (select Id from WorkflowIdsInProgress ");
            sql.Append(" where sourcetable  ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_SOURCE_TABLE)).Append(" )");
            sql.Append(" and  sourcetable ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_SOURCE_TABLE));


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_SOURCE_TABLE, sourceTable, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;


        }

        public static SqlWithParameters GetDeleteUpdatedTransactionsSql(string tableName, string sourceTable, string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" delete  ");
            sql.Append(" from  ").Append(tableName);
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and CXCId in (select Id from WorkflowIdsInProgress where SourceTable  ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_SOURCE_TABLE)).Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_SOURCE_TABLE, sourceTable, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GetUpdateLastExtractStatusAndDateForEntitySql(string entityname, string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("update ").Append(Constants.TBL_WORKFLOW_STATE).Append("  set LastExtractstatus = 1,");
            sql.Append(" LastExtractDateTime = left(convert(varchar, GetDate(), 120), 102) where EntityName ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_ENTITY_NAME)).Append(" ");
            sql.Append(" and  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_ENTITY_NAME, entityname, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;
        }

        public static SqlWithParameters GetClaimsAuditReportFeedsSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" select CrossoverDate,TPAId , XOFileName as FileName, ");
            sql.Append(" CarrierId as CarrierId , Channel  ,");
            sql.Append(" count(1) as NumberOfClaims ");
            sql.Append(" from ConsolidatedClaim  ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" group by CrossoverDate,TPAId, XOFileName, CarrierId, Channel ");
            sql.Append(" order by CrossoverDate DESC");


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;

        }

        public static SqlWithParameters GetClaimsAuditReportClmToBeReviewedSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" select CrossoverDate,TpaID, Status , count(1) as NumberOfClaims ");
            sql.Append(" from ConsolidatedClaim ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and (Status IN (").Append(GetFlagsNamesForTypeSql(true)).Append("))  ");
            sql.Append(" group by CrossoverDate,TpaId,Status ");
            sql.Append(" order by CrossoverDate desc");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_FLAG_TYPE, Constants.FLAG_TYPE_MANUAL, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_FLAG_APPLIES_TO, Constants.FLAGS_APPLIES_TO_CONSOLIDATED_CLAIM, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;
        }

        public static SqlWithParameters GetTransactionsAuditReportFeedsSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select  ");
            sql.Append(" CrossoverDate,");
            sql.Append(" TPAId,");
            sql.Append(" XOFileName as FileName,Channel,");
            sql.Append(" count(*) as NumberOfTransactions");
            sql.Append(" from  DebitCardTransaction ");
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" group by CrossoverDate,TPAId,XOFileName, Channel,CrossoverDate");
            sql.Append(" order by CrossoverDate DESC");


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;
        }

        public static SqlWithParameters GetTransactionsAuditReportSummarySql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();


            sql.Append(" select CrossoverDate,TPAId,Status,count(*) as TransactionCount, sum(Amt) as Amount  ");
            sql.Append(" from  ");
            sql.Append(" ( select TPAId, CrossoverDate, ");
            sql.Append("case ");
            sql.Append("when Status in (").Append(GetFlagsNamesForTypeSql()).Append(") then '").Append(Constants.TRANSACTION_AUDIT_REPORT_CATEGORY_FILTERED).Append("' ");
            sql.Append("when [Status] in ('NOCLAIMS','XNOCLAIMS') then '").Append(Constants.TRANSACTION_AUDIT_REPORT_CATEGORY_NO_CLAIMS_TO_MATCH).Append("' ");
            sql.Append("when [Status] in ('NOMATCH','XNOMATCH') then '").Append(Constants.TRANSACTION_AUDIT_REPORT_CATEGORY_COULD_NOT_MATCH).Append("' ");
            sql.Append("when [Status] in ('CXCSUBSTANT','XCXCSUBSTANT') then '").Append(Constants.TRANSACTION_AUDIT_REPORT_CATEGORY_CXC_SUBSTANTIATED).Append("' end as Status,");
            sql.Append("Amt  ");
            sql.Append("from  DebitCardTransaction   ");
            sql.Append("where TPAId= '").Append(tpaId).Append("'");
            sql.Append("and [CrossoverDate] in ( ");
            sql.Append("select distinct (CrossoverDate)  ");
            sql.Append("from  [Feed]  ");
            sql.Append("where [Type] ='Transaction' and  TPAId= '").Append(tpaId).Append("'");
            sql.Append(") ");
            sql.Append(") summaryList ");
            sql.Append(" group by  summaryList.TPAId, summaryList.Status, summaryList.CrossoverDate ");
            sql.Append(" order by  summaryList.CrossoverDate desc");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_FLAG_TYPE, Constants.FLAG_TYPE_Filtered, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_FLAG_APPLIES_TO, Constants.FLAGS_APPLIES_TO_TRANSACTION, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;
        }

        public static StringBuilder GetFlagsNamesForTypeSql(bool includeCXC = false)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select Name from  Flag  ");
            sql.Append("where  AppliesTo ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_FLAG_APPLIES_TO));
            sql.Append(" and  Type ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_FLAG_TYPE));
            if (includeCXC)
            {
                sql.Append(" and  TPAId ").Append(GetParameterizedInClauseForIncludingCXCFlags(Constants.SQL_PARAMETER_TPA_ID));
            }
            else
            {
                sql.Append(" and  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            }


            return sql;
        }

        public static SqlWithParameters GetSubstantiatedTransactionsSql(string lastExtractDateTimeStr, string tpaId, long startId, long endId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select st.Id, st.TransactionId, st.TPATransactionId, cc.Id, cc.CarrierId, cc.ClaimNumber, cc.Channel, st.Channel, cc.ServiceFrom, ");
            sql.Append("(isnull(cc.Copay,0) + isnull(cc.Deductible,0) + isnull(cc.Coins,0) + isnull(cc.OtherPR,0)), ");
            sql.Append("st.Amt, cc.ProviderName, dt.CrossoverDate, dt.TPAId, dt.EIN, dt.TransactionDate, dt.LastUpdatedDate, cc.BalanceAmt, dt.Amt, st.IsDeleted, dt.ProviderName ");
            sql.Append("from SubstantiatedTransaction st ");
            sql.Append("left join ConsolidatedClaim cc on ( st.TPAId = cc.TPAId and st.ConsolidatedClaimId = cc.Id) ");
            sql.Append("left join DebitCardTransaction dt on (st.TPAId = dt.TPAId and st.TransactionId = dt.Id) ");
            sql.Append("where st.TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append("and st.Id between @").Append(Constants.SQL_PARAMETER_START_ID).Append(" and @").Append(Constants.SQL_PARAMETER_END_ID).Append(" ");
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sql.Append("and st.LastUpdatedDate >= @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");
            }

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_START_ID, startId, CXCDataAccess.Constants.DBTYPE_INT));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_END_ID, endId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }

        public static SqlWithParameters GetIdsForSubstantiatedTransactionsUpdatedSinceLastExtractDateSql(string lastExtractDateTimeStr, string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("  select TPAId,Id ,'SubstantiatedTransaction' as SourceTable  From SubstantiatedTransaction ");
            sql.Append("  where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sql.Append("  and   lastUpdatedDate  >= @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append("  ");
            }
            sql.Append(" order by  Id ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }

            return sqlWithParameters;
        }

        public static SqlWithParameters GetIdsForSubstantiatedTransactionsDeletedAtSourceSinceLastExtractDateSql(string lastExtractDateTimeStr, string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("  select TPAId,CXCSubstantiatedTransactionId ,'SubstantiatedTransaction' as SourceTable  From ReversalHistory ");
            sql.Append("  where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sql.Append("  and   ReversalDateTime  >= @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append("  ");
            }


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }

            return sqlWithParameters;
        }

        public static SqlWithParameters GetChecksumDataSql(string tpaId, string lastExtractDateTimeStr)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select TPAId, CarrierId, ServiceType, Type, SubType, ProcessedDate, CrossoverDate, FileName, [RowCount], TotalAmount1, TotalAmount2, UserDefined1 from Checksum ");
            sql.Append("  where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {
                sql.Append("  and  ProcessedDate >=  @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");

            }

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            if (!string.IsNullOrEmpty(lastExtractDateTimeStr))
            {

                sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            }
            return sqlWithParameters;
        }

        public static SqlWithParameters GetUpdateStatsSql()
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("exec sp_updatestats ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = updateSql.ToString()
            };
            return sqlWithParameters;
        }

        public static SqlWithParameters UpdateWorkflowMaxIdInsertedSql(long SuccessfullyExtractedMaxId, string tpaId, string sourceTable)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" update WorkflowMaxIdInserted ");
            sql.Append(" set Id = ").Append(SuccessfullyExtractedMaxId);
            sql.Append(" where  TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and  SourceTableName ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_SOURCE_TABLE)).Append(" ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_SOURCE_TABLE, sourceTable, CXCDataAccess.Constants.DBTYPE_STRING));


            return sqlWithParameters;
        }

        public static SqlWithParameters GetLastSuccessfullyExtractedMaxIdSql(IList<string> sourceTable, string tpaId)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append(" select  Id,SourceTableName from WorkflowMaxIdInserted ");
            sql.Append(" where TPAId     ").Append(GetParameterizedInClause(Constants.SQL_PARAMETER_TPA_ID));
            sql.Append(" and SourceTableName     ").Append(GetParameterizedInClause(Constants.SQL_PARAMETER_SOURCE_TABLE));


            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_SOURCE_TABLE, sourceTable, CXCDataAccess.Constants.DBTYPE_STRING, true));


            return sqlWithParameters;

        }


        public static SqlWithParameters ResetSuccessfulExtractIdSql(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append(" update WorkflowMaxIdInserted ");
            sql.Append(" set  Id = 0 ");
            sql.Append(" where TPAId     ").Append(GetParameterizedInClause(Constants.SQL_PARAMETER_TPA_ID));



            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;

        }

        public static SqlWithParameters GetClaimCountForAudit(string tpaId, bool forSourceDB = false)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select count(*) from  ");
            if (forSourceDB)
            {
                sql.Append(" Claim  ");
            }
            else
            {
                sql.Append(" ClaimsData  ");
            }
            sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetTransactionsCountForAudit(string tpaId, bool forSourceDB = false)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select count(*) from  ");
            if (forSourceDB)
            {
                sql.Append(" DebitCardTransaction  ");
            }
            else
            {
                sql.Append(" TransactionsData  ");
            }
            sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSubstantiatedTransactionsCountForAudit(string tpaId, bool forSourceDB = false)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select count(*) from  ");
            if (forSourceDB)
            {
                sql.Append(" SubstantiatedTransaction  ");
                sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");

            }
            else
            {
                sql.Append(" SubstantiatedTransactionsData  ");
                sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");

            }

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GetFeedsCountForAudit(string tpaId, bool forSourceDB = false)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select count(*) from  ");
            if (forSourceDB)
            {
                sql.Append(" Feed  ");
            }
            else
            {
                sql.Append(" FeedsData  ");
            }
            sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSourceEmployerReportCountForAudit(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select EIN,datepart(year, TransactionDate), count(*)   ");
            sql.Append("from  DebitCardTransaction  ");
            sql.Append("where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");
            sql.Append("and   status in ('CXCSUBSTANT','NOMATCH', 'NOCLAIMS','XCXCSUBSTANT','XNOMATCH','XNOCLAIMS') ");
            sql.Append("group by   EIN,datepart(year, TransactionDate)  ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSourceEmployerMatchingReportCountForAudit(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select EIN,TPAID,count(*),  convert( datetime2, convert(varchar(255), LastUpdatedDate, 102), 102)  ");
            sql.Append(" from DebitCardTransaction  ");
            sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");
            sql.Append(" and  status in ('CXCSUBSTANT','XCXCSUBSTANT') ");
            sql.Append("  group by  ");
            sql.Append(" TPAId,EIN,convert( datetime2, convert(varchar(255), LastUpdatedDate, 102), 102)  ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GetTargetEmployerReportCountForAudit(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select count(*) from EmployerReportData ");
            sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetTargetEmployerMatchingReportCountForAudit(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select count(*) from EmployerMatchingReportData ");
            sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GetTargetOperationStateRecordInsertedAfterLastDataExtractRun(string tpaId, string OperationName, string lastCompleteExtractDateTimeStr, string operationState)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(" select 1 from OperationStateData  ");
            sql.Append(" where TPAId ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_TPA_ID)).Append(" ");
            sql.Append(" and OperationName ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_OPERATION_NAME)).Append(" ");
            sql.Append(" and State ").Append(GetParameterizedEqualsClause(Constants.SQL_PARAMETER_STATE)).Append(" ");
            sql.Append(" and TimeStamp >  @").Append(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME).Append(" ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters
            {
                Sql = sql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_OPERATION_NAME, OperationName, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_STATE, operationState, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(Constants.SQL_PARAMETER_LAST_EXTRACT_DATE_TIME, lastCompleteExtractDateTimeStr, CXCDataAccess.Constants.DBTYPE_DATETIME));
            return sqlWithParameters;
        }

        public static string GetParameterizedInClause(string sqlParameterName)
        {
            StringBuilder inClause = new StringBuilder(" in (  ");
            inClause.Append("@").Append(sqlParameterName);
            inClause.Append(" ) ");
            return inClause.ToString();
        }

        public static string GetParameterizedEqualsClause(string sqlParameterName)
        {
            StringBuilder equalsClause = new StringBuilder(" = ");
            equalsClause.Append("@").Append(sqlParameterName).Append(" ");
            return equalsClause.ToString();
        }

        public static string GetParameterizedInClauseForIncludingCXCFlags(string sqlParameterName)
        {
            StringBuilder inClause = new StringBuilder(" in (  ");
            inClause.Append("@").Append(sqlParameterName);
            inClause.Append(" ,'CXC') ");
            return inClause.ToString();
        }
    }



}

