using CXC.PayFlex;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace CXC.GDIST.Utility
{
    public class GDIST_SQLSource : CXCCore.Utility.SQLSource
    {


        public static SqlWithParameters GenUpdateProcessedSqlForFilteringPharmaClaims(string tpaId)
        {

            StringBuilder updateSql = new();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append("', ProcessedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and ServiceType ='").Append(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA).Append("' ");

            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters UpdateEINBasedOnGroupMap(string tpaId)
        {
            //note: we are prefixing 'EIN_' in GroupId to keep track of the fact that this claim record is now group mapped so that we do not 
            //inadvertently group map it again in future (and lose original value in case another mapping is found in future for Re-processed claims)
            StringBuilder sql = new();
            sql.Append("update Claim set GroupId = '").Append(GDIST_Constants.PREFIX_GROUPMAPPED_EMPLOYERS).Append("'+ EIN, EIN =  ");
                                                        sql.Append("(select distinct GroupId from GroupMap gm ");
                                                        sql.Append("where gm.TPAId = Claim.TPAId ");
                                                        sql.Append("and gm.CarrierId = Claim.CarrierId ");
                                                        sql.Append("and gm.EIN = Claim.EIN), ");
            sql.Append("ProcessedDate =(case when Processed ='").Append(PayFlex_Constants.CLAIM_PROCESSED_CONSOLIDATED).Append("' then getDate() else ProcessedDate end) ");

            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and (Processed is null or  Processed = '").Append(PayFlex_Constants.CLAIM_PROCESSED_CONSOLIDATED).Append("') ");
            sql.Append("and (GroupId is null or GroupId not like '").Append(GDIST_Constants.PREFIX_GROUPMAPPED_EMPLOYERS).Append("%') ");
            sql.Append("and exists (select 1 from GroupMap gm ");
                        sql.Append("where gm.TPAId = Claim.TPAId ");
                        sql.Append("and gm.CarrierId = Claim.CarrierId ");
                        sql.Append("and gm.EIN = Claim.EIN) ");


            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }
              

        public static SqlWithParameters GenUpdateSSNForMissingOrUnknownEmployeeSSNInClaims(string tpaId, int noOfInitialCharactersForFirstNameMatch, int monthsToGoBackInHistory, IList<String> listOfEncryptedCommaSeparatedUnknownSSNs)
        {

            StringBuilder updateSql = new();
            updateSql.Append("update Claim set PayorId = (select top 1 SubscriberSSN from Eligibility e ");
                                        updateSql.Append("where e.TPAId = Claim.TPAId ");
                                        updateSql.Append("and e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                                        updateSql.Append("and e.EIN =  Claim.EIN ");
                                        updateSql.Append("and e.SubscriberSSN != Claim.PayorId ");
                                        updateSql.Append("and e.SubscriberLastName = Claim.EmployeeLastName ");
                                        updateSql.Append("and (substring(dbo.DecryptValue(e.SubscriberFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(") ").Append(" = substring(dbo.DecryptValue(Claim.EmployeeFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(")) ");
                                        updateSql.Append("), ");
            updateSql.Append("ProcessedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ( ");
                    updateSql.Append("PayorId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_ENCRYPTED_LIST_OF_UNKNOWN_SSN));
                    updateSql.Append("or PayorId is null ");
                    updateSql.Append(") ");

            if (monthsToGoBackInHistory > 0)
            {
                updateSql.Append("and ServiceFrom >= DATEADD(m, -@").Append(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
                updateSql.Append("and CrossoverDate >= DATEADD(m, -@").Append(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
            }


            updateSql.Append("and Processed  = '").Append(PayFlex_Constants.CLAIM_PROCESSED_CONSOLIDATED).Append("' ");
            updateSql.Append("and exists (select 1 from Eligibility e ");
                        updateSql.Append("where e.TPAId = Claim.TPAId ");
                        updateSql.Append("and e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                        updateSql.Append("and e.EIN =  Claim.EIN ");
                        updateSql.Append("and e.SubscriberSSN != Claim.PayorId ");
                        updateSql.Append("and e.SubscriberLastName = Claim.EmployeeLastName ");
                        updateSql.Append("and (substring(dbo.DecryptValue(e.SubscriberFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(") ").Append(" = substring(dbo.DecryptValue(Claim.EmployeeFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(")) ");
                        updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ENCRYPTED_LIST_OF_UNKNOWN_SSN, listOfEncryptedCommaSeparatedUnknownSSNs, CXCDataAccess.Constants.DBTYPE_STRING, true));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH, noOfInitialCharactersForFirstNameMatch, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY, monthsToGoBackInHistory, CXCDataAccess.Constants.DBTYPE_SMALL_INT));

            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateSSNForMissingOrUnknownEmployeeSSNInCC(string tpaId, int noOfInitialCharactersForFirstNameMatch, int monthsToGoBackInHistory, IList<String> listOfEncryptedCommaSeparatedUnknownSSNs)
        {

            StringBuilder updateSql = new();
            updateSql.Append("update ConsolidatedClaim set ParticipantSSN = (select top 1 SubscriberSSN from Eligibility e ");
                                                            updateSql.Append("where e.TPAId = ConsolidatedClaim.TPAId ");
                                                            updateSql.Append("and e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                                                            updateSql.Append("and e.EIN =  ConsolidatedClaim.EIN ");
                                                            updateSql.Append("and e.SubscriberSSN != ConsolidatedClaim.ParticipantSSN ");
                                                            updateSql.Append("and e.SubscriberLastName = ConsolidatedClaim.ParticipantLastName ");
                                                            updateSql.Append("and (substring(dbo.DecryptValue(e.SubscriberFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(") ").Append(" = substring(dbo.DecryptValue(ConsolidatedClaim.ParticipantFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(")) ");
                                                            updateSql.Append("), ");
            updateSql.Append("LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ( ");
                    updateSql.Append("ParticipantSSN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_ENCRYPTED_LIST_OF_UNKNOWN_SSN));
                    updateSql.Append("or ParticipantSSN is null ");
                    updateSql.Append(") ");

            if (monthsToGoBackInHistory > 0)
            {
                updateSql.Append("and ServiceFrom >= DATEADD(m, -@").Append(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
                updateSql.Append("and CrossoverDate >= DATEADD(m, -@").Append(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY).Append(", GETDATE()) ");
            }


            updateSql.Append("and Status").Append(GetInClauseForIneligibleConsolidatedClaims());
            updateSql.Append("and exists (select 1 from Eligibility e ");
                        updateSql.Append("where e.TPAId = ConsolidatedClaim.TPAId ");
                        updateSql.Append("and e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                        updateSql.Append("and e.EIN =  ConsolidatedClaim.EIN ");
                        updateSql.Append("and e.SubscriberSSN != ConsolidatedClaim.ParticipantSSN ");
                        updateSql.Append("and e.SubscriberLastName = ConsolidatedClaim.ParticipantLastName ");
                        updateSql.Append("and (substring(dbo.DecryptValue(e.SubscriberFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(") ").Append(" = substring(dbo.DecryptValue(ConsolidatedClaim.ParticipantFirstName),1,@").Append(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH).Append(")) ");
                        updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ENCRYPTED_LIST_OF_UNKNOWN_SSN, listOfEncryptedCommaSeparatedUnknownSSNs, CXCDataAccess.Constants.DBTYPE_STRING, true));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_INITIAL_CHARS_FOR_FIRST_NAME_MATCH, noOfInitialCharactersForFirstNameMatch, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_MONTHS_TO_GO_BACK_IN_HISTORY, monthsToGoBackInHistory, CXCDataAccess.Constants.DBTYPE_SMALL_INT));

            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForFilteringPharmaTransactions(string tpaId)
        {

            StringBuilder updateSql = new();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append("', LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and Channel = '").Append(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA).Append("' ");

            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForLockedInDebitcardTransactions(string tpaId)
        {
            StringBuilder updateSql = new();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_LOCKED).Append("', ");
            updateSql.Append("LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null  ");
            updateSql.Append("and TPAStatus").Append(GetInClauseForTPASubstantiatedTransactions());


            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }



        public static SqlWithParameters GenSelectSqlForSubstantiatedTransactionsState(string tpaId)
        {
            StringBuilder sql = new ();

            sql.Append("select distinct st.TPAParentTransactionId , st.TPATransactionId, convert(varchar(14), dt.Amt) Amt, dt.ParticipantSSN ");
            sql.Append("from SubstantiatedTransaction st ");
            sql.Append("left join DebitCardTransaction dt on (dt.Id = st.TransactionId) ");
            sql.Append("where st.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and st.Status='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_TOBEDONE).Append("' ");
            sql.Append("order by st.TPATransactionId asc");


            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        private static string GetInClauseForIneligibleConsolidatedClaims()
        {
            StringBuilder sql = new (" in ( ");
                sql.Append('\'').Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_INVALID_GROUP).Append("', ");
                sql.Append('\'').Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_NOT_ELIGIBLE_FOR_MATCHING).Append("' ");
            sql.Append(") ");

            return sql.ToString();
        }


        private static string GetInClauseForTPASubstantiatedTransactions()
        {
            StringBuilder sql = new(" in ( ");
            sql.Append('\'').Append(GDIST_Constants.TRANSACTION_INDICATOR_FOR_STATUS_NOT_NEEDED).Append("', ");
            sql.Append('\'').Append(GDIST_Constants.TRANSACTION_INDICATOR_FOR_STATUS_RECEIVED).Append("' ");
            sql.Append(") ");

            return sql.ToString();
        }
    }
}
