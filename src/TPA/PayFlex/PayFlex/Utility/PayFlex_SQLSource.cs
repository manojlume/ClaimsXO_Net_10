using CXCCore; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CXCCore.Utility;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;

namespace CXC.PayFlex.Utility
{
    public class PayFlex_SQLSource : CXCCore.Utility.SQLSource
    {

        #region Matching

        public static SqlWithParameters GenResetProcessedSqlForNonSubstantiatedTransactions(string tpaId, string carrierId, string ein, IList<String> notInEINs, string channel, string encryptedParticipantSSN, string tpaTransactionId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("', LastUpdatedDate=null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(ein))
            {
                updateSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            else if (notInEINs != null && notInEINs.Count > 0)
            {
                updateSql.Append("and EIN").Append(GetParameterizedNotInClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                updateSql.Append("and Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                updateSql.Append("and ParticipantSSN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN));
            }
            if (!String.IsNullOrEmpty(tpaTransactionId))
            {
                updateSql.Append("and TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            }
            updateSql.Append("and ( ");
                updateSql.Append("Status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append("' ");
                updateSql.Append("or Status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append("' ");
            updateSql.Append(") ");

            if (PayFlex_Helper.HasPlanEndMatchingRules(tpaId))
            {
                
                updateSql.Append(" and cast(getdate() as date) > dateadd(day, @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS).Append(", ");
                                                    updateSql.Append("(select max(GracePeriodEndDate) ");
                                                    updateSql.Append("from Eligibility ");
                                                    updateSql.Append("where Eligibility.TPAId = DebitCardTransaction.TPAId ");
                                                    updateSql.Append("and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                                                    updateSql.Append("and Eligibility.EIN = DebitCardTransaction.EIN ");
                                                    updateSql.Append("and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                                                    updateSql.Append("and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate) ");
                                        updateSql.Append(") ");
            }
                        
            updateSql.Append("and exists ( "); //and exists claims for the participant
                            updateSql.Append("select 1  ");
                            updateSql.Append("from ConsolidatedClaim cc  ");
                            updateSql.Append("where cc.TPAId = DebitCardTransaction.TPAId  ");
                            if (!String.IsNullOrEmpty(carrierId))
                            {
                                updateSql.Append("and cc.CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                            }
                            updateSql.Append("and cc.EIN = DebitCardTransaction.EIN  ");
                            if (!PayFlex_Helper.HasPlanEndMatchingRules(tpaId))
                            {
                                updateSql.Append("and cc.Channel = DebitCardTransaction.Channel  ");
                            }
                            updateSql.Append("and cc.ParticipantSSN = DebitCardTransaction.ParticipantSSN  ");
                            updateSql.Append("and cc.Status in ('").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append("','").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED).Append("') ");
                            updateSql.Append("and cc.BalanceAmt > 0 ");
                            updateSql.Append("and cc.ServiceFrom >= ( ");
                                                        updateSql.Append("select min(BenefitEffectiveDate) ");
                                                        updateSql.Append("from Eligibility ");
                                                        updateSql.Append("where Eligibility.TPAId = DebitCardTransaction.TPAId ");
                                                        if (PayFlex_Helper.HasPlanEndMatchingRules(tpaId))
                                                        {
                                                            updateSql.Append("and PlanType is null ");//non-channel specific
                                                        }
                                                        updateSql.Append("and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                                                        updateSql.Append("and Eligibility.EIN = DebitCardTransaction.EIN ");
                                                        updateSql.Append("and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                                                        updateSql.Append("and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate) ");
                            updateSql.Append("and cc.ServiceFrom <= ( ");
                                                        updateSql.Append("select max(GracePeriodEndDate) ");
                                                        updateSql.Append("from Eligibility ");
                                                        updateSql.Append("where Eligibility.TPAId = DebitCardTransaction.TPAId ");
                                                        if (PayFlex_Helper.HasPlanEndMatchingRules(tpaId))
                                                        {
                                                            updateSql.Append("and PlanType is null ");//non-channel specific
                                                        }
                                                        updateSql.Append("and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                                                        updateSql.Append("and Eligibility.EIN = DebitCardTransaction.EIN ");
                                                        updateSql.Append("and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                                                        updateSql.Append("and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate) ");
            updateSql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            else if (notInEINs != null && notInEINs.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, notInEINs, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN, encryptedParticipantSSN, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(tpaTransactionId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaTransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (PayFlex_Helper.HasPlanEndMatchingRules(tpaId))
            {
                int daysAfterCoveragePeriodToApplyPlanEnd = PayFlex_Helper.DaysAfterCoveragePeriodToApplyPlanEnd(tpaId);
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS, daysAfterCoveragePeriodToApplyPlanEnd, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            }
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
          
            return sqlWithParameters;
        }

        public static SqlWithParameters GenUpdateProcessedSqlForNewlyCrossedOverTransactionsForNotInEINs(string tpaId, string currentTransactionStatus, IList<String> notInEINs)
        {
            //notInEINs list is expected to have at least one item
            StringBuilder updateSql = new();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append("', LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and EIN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_EIN));
            updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS));


            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, notInEINs, CXCDataAccess.Constants.DBTYPE_STRING, true));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, currentTransactionStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForTransactionsWithNoClaimsToMatch(string tpaId, string currentTransactionStatus, string ein, IList<String> notInEINs, string channel, string encryptedParticipantSSN, string tpaTransactionId)
        {
            // flag transactions for those participants who do not have any TOBEMATCHED or Matched ConsolidatedClaim regardless of channel, amount, service date with balanceamt>0
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append("', LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(ein))
            {
                updateSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            else if (notInEINs != null && notInEINs.Count > 0)
            {
                updateSql.Append("and EIN").Append(GetParameterizedNotInClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                updateSql.Append("and Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                updateSql.Append("and ParticipantSSN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN));
            }
            if (!String.IsNullOrEmpty(tpaTransactionId))
            {
                updateSql.Append("and TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            }
            updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS));
            updateSql.Append("and exists ( ");
                                updateSql.Append("select 1 ");
                                updateSql.Append("from Eligibility ");
                                updateSql.Append("where Eligibility.TPAId = DebitCardTransaction.TPAId ");
                                updateSql.Append("and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                                updateSql.Append("and Eligibility.EIN = DebitCardTransaction.EIN ");
                                updateSql.Append("and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                                updateSql.Append("and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate) ");
            updateSql.Append("and not exists ( ");
                            updateSql.Append("select 1  ");
                            updateSql.Append("from ConsolidatedClaim cc ");
                            updateSql.Append("where cc.TPAId = DebitCardTransaction.TPAId ");
                            updateSql.Append("and cc.EIN = DebitCardTransaction.EIN ");
                            updateSql.Append("and cc.ParticipantSSN = DebitCardTransaction.ParticipantSSN ");
                            updateSql.Append("and cc.Status in ('TOBEMATCHED','MATCHED') ");
                            updateSql.Append("and cc.BalanceAmt > 0 ");
                            updateSql.Append("and cc.ServiceFrom >= ( ");
		                        updateSql.Append("select min(BenefitEffectiveDate) ");
		                        updateSql.Append("from Eligibility ");
                                updateSql.Append("where Eligibility.TPAId = DebitCardTransaction.TPAId ");
                                updateSql.Append("and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                                updateSql.Append("and Eligibility.EIN = DebitCardTransaction.EIN ");
                                updateSql.Append("and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                                updateSql.Append("and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate) ");
	                        updateSql.Append("and cc.ServiceFrom <= ( ");
	                            updateSql.Append("select max(GracePeriodEndDate) ");
	                            updateSql.Append("from Eligibility ");
                                updateSql.Append("where Eligibility.TPAId = DebitCardTransaction.TPAId ");
                                updateSql.Append("and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                                updateSql.Append("and Eligibility.EIN = DebitCardTransaction.EIN ");
                                updateSql.Append("and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                                updateSql.Append("and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate) ");
            updateSql.Append(" ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            else if (notInEINs != null && notInEINs.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, notInEINs, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN, encryptedParticipantSSN, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(tpaTransactionId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaTransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, currentTransactionStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GenUpdateProcessedSqlForTransactionsWithNotEnoughClaimBalanceToNoMatch(string tpaId, string currentTransactionStatus, string carrierId, string ein, IList<String> notInEINs, string channel, string encryptedParticipantSSN, string tpaTransactionId)
        {
            // flag those transactions where Transaction amt > sum of the balance amount of all the TOBEMATCHED or Matched ConsolidatedClaims for the participant
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append("', LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(ein))
            {
                updateSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            else if (notInEINs != null && notInEINs.Count > 0)
            {
                updateSql.Append("and EIN").Append(GetParameterizedNotInClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                updateSql.Append("and Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                updateSql.Append("and ParticipantSSN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN));
            }
            if (!String.IsNullOrEmpty(tpaTransactionId))
            {
                updateSql.Append("and TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            }
            updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS));
            updateSql.Append("and Amt > ( ");
                            updateSql.Append("select isnull(sum(BalanceAmt),0) ");
                            updateSql.Append("from ConsolidatedClaim cc ");
                            updateSql.Append("where cc.TPAId = DebitCardTransaction.TPAId ");
                            if (!String.IsNullOrEmpty(carrierId))
                            {
                                updateSql.Append("and cc.CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
                            }
                            updateSql.Append("and cc.EIN = DebitCardTransaction.EIN ");
                            if (!PayFlex_Helper.HasPlanEndMatchingRules(tpaId))
                            {
                                updateSql.Append("and cc.Channel = DebitCardTransaction.Channel  ");
                            }
                            updateSql.Append("and cc.ParticipantSSN = DebitCardTransaction.ParticipantSSN  ");
                            updateSql.Append("and cc.Status in ('TOBEMATCHED','MATCHED') ");
                            updateSql.Append("and cc.BalanceAmt > 0  "); 
                            updateSql.Append("and cc.ServiceFrom >= ( ");
                                updateSql.Append("select min(BenefitEffectiveDate) ");
                                updateSql.Append("from Eligibility ");
                                updateSql.Append("where Eligibility.TPAId = DebitCardTransaction.TPAId ");
                                updateSql.Append("and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                                updateSql.Append("and Eligibility.EIN = DebitCardTransaction.EIN ");
                                updateSql.Append("and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                                updateSql.Append("and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate) ");
                            updateSql.Append("and cc.ServiceFrom <= ( ");
                                updateSql.Append("select max(GracePeriodEndDate) ");
                                updateSql.Append("from Eligibility ");
                                updateSql.Append("where Eligibility.TPAId = DebitCardTransaction.TPAId ");
                                updateSql.Append("and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                                updateSql.Append("and Eligibility.EIN = DebitCardTransaction.EIN ");
                                updateSql.Append("and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                                updateSql.Append("and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate ");
                            updateSql.Append(") )");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            else if (notInEINs != null && notInEINs.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, notInEINs, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN, encryptedParticipantSSN, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(tpaTransactionId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaTransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, currentTransactionStatus, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GetSqlForCountOfToBeSubstantiatedTransactions(string tpaId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select count(1) Count ");
            selectSql.Append("from DebitCardTransaction ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and Status='").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSqlForCountOfParticipantsWithToBeSubstantiatedTransactions(string tpaId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select count(distinct ParticipantSSN) Count ");
            selectSql.Append("from DebitCardTransaction ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and Status='").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
        


        public static SqlWithParameters GenSelectSqlForParticipantWithUnsubstantiatedTransactions(string tpaId, int participantCount, string carrierId, string ein, IList<String> notInEINs, string channel, string encryptedParticipantSSN, string tpaTransactionId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select distinct ");
            if (participantCount > 0)
            {
                selectSql.Append("top (@").Append(ClaimConstants.SQL_PARAMETER_COUNT).Append(") ");
            }
            selectSql.Append("cc.EIN, cc.ParticipantSSN from ConsolidatedClaim cc ");
            selectSql.Append("where cc.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            if (!String.IsNullOrEmpty(carrierId))
            {
                selectSql.Append("and cc.CarrierId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CARRIER_ID));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                selectSql.Append("and cc.EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            else if (notInEINs != null && notInEINs.Count > 0)
            {
                selectSql.Append("and cc.EIN").Append(GetParameterizedNotInClause(ClaimConstants.SQL_PARAMETER_EIN));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                selectSql.Append("and cc.Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                selectSql.Append("and cc.ParticipantSSN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN));
            }
            
            selectSql.Append("and (cc.Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append("'  or  cc.Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED).Append("' ) ");
            selectSql.Append("and isnull(cc.BalanceAmt,0)>0 ");
            selectSql.Append("and exists ( ");
                            selectSql.Append("select 1 from DebitCardTransaction t ");
                            selectSql.Append("where t.TPAId = '").Append(tpaId).Append("' ");
                            selectSql.Append("and t.ein=cc.ein ");
                            selectSql.Append("and t.ParticipantSSN=cc.ParticipantSSN ");
                            if (!String.IsNullOrEmpty(tpaTransactionId))
                            {
                                selectSql.Append("and t.TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
                            }
                            selectSql.Append("and isnull(t.IsSubstantiated,0)!=1  ");
                            selectSql.Append("and t.Status='").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' ");
                            selectSql.Append(" ) ");
            selectSql.Append("order by cc.EIN, cc.ParticipantSSN ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_COUNT, participantCount, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(carrierId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CARRIER_ID, carrierId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(ein))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, ein, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            else if (notInEINs != null && notInEINs.Count > 0)
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, notInEINs, CXCDataAccess.Constants.DBTYPE_STRING, true));
            }
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN, encryptedParticipantSSN, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(tpaTransactionId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaTransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;

        }


        public static SqlWithParameters GenSelectSqlForUnSubstantiatedTransactionsForParticipant(string tpaId, string einOfParticipant, string channel, string encryptedParticipantSSN, string tpaTransactionId = null)
        {
            StringBuilder selectSql = new StringBuilder();

            selectSql.Append("select dt.Id, dt.TPAParentTransactionId, dt.TPATransactionId, dt.Channel, dt.TransactionDate, dt.Amt, dt.ProviderName, ");
            selectSql.Append("e.BenefitEffectiveDate, e.BenefitTermDate, e.GracePeriodEndDate, e.PlanType ");
            selectSql.Append("from DebitCardTransaction dt ");
            selectSql.Append("left join (   select distinct EIN, SubscriberSSN, BenefitEffectiveDate, BenefitTermDate, GracePeriodEndDate, PlanType ");
                                            selectSql.Append("from Eligibility ");
                                            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                            selectSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
                                            if (!String.IsNullOrEmpty(channel))
                                            {
                                                selectSql.Append("and Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
                                            }
                                            selectSql.Append("and SubscriberSSN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN));
            selectSql.Append(") e on ( e.BenefitEffectiveDate<= dt.TransactionDate and e.GracePeriodEndDate>= dt.TransactionDate ) ");
            selectSql.Append("where dt.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and dt.EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            if (!String.IsNullOrEmpty(channel))
            {
                selectSql.Append("and dt.Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            selectSql.Append("and dt.ParticipantSSN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN));
            if (!String.IsNullOrEmpty(tpaTransactionId))
            {

                selectSql.Append("and dt.TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            }
            selectSql.Append("and isnull(dt.IsSubstantiated,0) !=1 ");
            selectSql.Append("and dt.Status='").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' ");
            selectSql.Append("order by Id, BenefitEffectiveDate, GracePeriodEndDate  ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, einOfParticipant, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN, encryptedParticipantSSN, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(tpaTransactionId))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaTransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;

        }


        public static SqlWithParameters GenSelectSqlForUnMatchedClaimsForParticipant(string tpaId, string einOfParticipant, string channel, string encryptedParticipantSSN)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select Id, ClaimNumber, ServiceFrom, CarrierId, Channel, BalanceAmt, ProviderName ");
            selectSql.Append("from ConsolidatedClaim ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and EIN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_EIN));
            if (!String.IsNullOrEmpty(channel))
            {
                selectSql.Append("and Channel").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE));
            }
            selectSql.Append("and ParticipantSSN").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN));
            selectSql.Append("and (Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append("'  or  Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED).Append("' ) ");
            selectSql.Append("and isnull(BalanceAmt,0)>0 ");
            selectSql.Append("order by Id  ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, einOfParticipant, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(channel))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_SERVICE_TYPE, channel, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            if (!String.IsNullOrEmpty(encryptedParticipantSSN))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN, encryptedParticipantSSN, CXCDataAccess.Constants.DBTYPE_STRING));
            }
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateSqlForTransactionsSubstantiated(string tpaId, IList<int> transactionIds)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set IsSubstantiated=1, Status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED).Append("', LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_TRANSACTION_ID));
            updateSql.Append("and isnull(IsSubstantiated,0) !=1 ");
            updateSql.Append("and Status='").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TRANSACTION_ID, transactionIds, CXCDataAccess.Constants.DBTYPE_INT, true));
            return sqlWithParameters;

        }


        

        public static SqlWithParameters GenUpdateSqlForTransactionsNotSubstantiated(string tpaId, IList<int> transactionIds)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status ='NOMATCH', LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_TRANSACTION_ID));
            updateSql.Append("and isnull(IsSubstantiated,0) !=1 ");
            updateSql.Append("and Status='").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TRANSACTION_ID, transactionIds, CXCDataAccess.Constants.DBTYPE_INT,true));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateSqlForConsolidatedClaimMatched(string tpaId, int consolidatedClaimId, double claimAmountMatched)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update ConsolidatedClaim set BalanceAmt= BalanceAmt - @").Append(ClaimConstants.SQL_PARAMETER_AMOUNT).Append(", Status ='MATCHED', LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CONSOLIDATED_CLAIM_ID));
            updateSql.Append("and (Status ='").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append("' or Status='").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED).Append("') ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString(); 
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_AMOUNT, claimAmountMatched, CXCDataAccess.Constants.DBTYPE_SMALL_MONEY));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CONSOLIDATED_CLAIM_ID, consolidatedClaimId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }


        #endregion Matching



        #region Reversing Finalized CCs 


        public static SqlWithParameters GetSqlForCountOfPendingFinalizedClaims(string tpaId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select count(*) Count ");
            selectSql.Append("from FinalizedClaim ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and Status is null "); 


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSqlForPendingFinalizedClaims(string tpaId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select ClaimNumber ");
            selectSql.Append("from FinalizedClaim ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and Status is null "); 


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GetUpdateSqlForDuplicateFinalizedConsolidatedClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_DUPLICATE).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and Id > (select min(Id) from FinalizedClaim fc ");
                                        updateSql.Append("where fc.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and fc.ClaimNumber = FinalizedClaim.ClaimNumber ");
                                        updateSql.Append("group by fc.ClaimNumber ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlForMissingFinalizedConsolidatedClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_MISSING).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and not exists (select 1 from ConsolidatedClaim cc ");
                                updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and cc.ClaimNumber = FinalizedClaim.ClaimNumber ");
                                updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlForIneligibleFinalizedConsolidatedClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_INELIGIBLE).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and ClaimNumber in (select ClaimNumber from ConsolidatedClaim ");
                                        updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and Status").Append(GetInClauseForIneligibleConsolidatedClaims());
                                        updateSql.Append(") ");
            updateSql.Append("and not exists ( ");
                    updateSql.Append("select 1 from ConsolidatedClaim cc ");
                    updateSql.Append("where cc.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    updateSql.Append("and cc.ClaimNumber = FinalizedClaim.ClaimNumber ");
                    updateSql.Append("and cc.Status").Append(GetInClauseForNonFlaggedConsolidatedClaims());
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlForFinalizedConsolidatedClaimsWithoutCoverage(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_INELIGIBLE).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and not exists ( ");
                    updateSql.Append("select 1 from Eligibility e ");
                    updateSql.Append("left join ConsolidatedClaim cc on ( ");
                                                updateSql.Append("cc.TPAId = e.TPAId and cc.EIN = e.EIN and cc.ParticipantSSN = e.SubscriberSSN ");
                                                updateSql.Append("and cc.ServiceFrom >= e.BenefitEffectiveDate ");
                                                updateSql.Append("and cc.ServiceFrom <= e.GracePeriodEndDate ");
                    updateSql.Append(") ");
                    updateSql.Append("where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                    updateSql.Append("and e.TPAId = FinalizedClaim.TPAId ");
                    updateSql.Append("and cc.ClaimNumber=FinalizedClaim.ClaimNumber ");
                    
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));

            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlForPlanEndedFinalizedConsolidatedClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_XINELIGIBLE).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select 1 from ConsolidatedClaim cc ");
                            updateSql.Append("where cc.TPAId=FinalizedClaim.TPAId ");
                            updateSql.Append("and cc.ClaimNumber = FinalizedClaim.ClaimNumber ");
                            updateSql.Append("and cc.Status").Append(GetInClauseForPlanEndedConsolidatedClaims());
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
  
        
        public static SqlWithParameters GetUpdateSqlFoFlaggedFinalizedConsolidatedClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_FLAGGED).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and ClaimNumber not in (select ClaimNumber from ConsolidatedClaim ");
                                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                            updateSql.Append("and Status").Append(GetInClauseForNonFlaggedConsolidatedClaims());
                                            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlForMultipleFinalizedConsolidatedClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_MUTLIPLE).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and ClaimNumber in (select ClaimNumber from ConsolidatedClaim ");
                                    updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    updateSql.Append("and Status").Append(GetInClauseForNonFlaggedConsolidatedClaims());
                                    updateSql.Append("group by ClaimNumber ");
                                    updateSql.Append("having count(*) > 1 ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSqlForConsolidatedClaimIds(string tpaId, string finalizedClaimNumber)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select Id ");
            selectSql.Append("from ConsolidatedClaim ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and ClaimNumber").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CLAIM_NUMBER));
            selectSql.Append("and Status").Append(GetInClauseForNonFlaggedConsolidatedClaims());//This is to avoid considering those claims which have been flagged and so that we dont run into a conflict while reversal.
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_NUMBER, finalizedClaimNumber, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        
        public static SqlWithParameters GetUpdateSqlForFinalizedClaimsWithAssociatedPlanEndedConsolidatedClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_PLAN_ENDED).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and exists  ( select 1 from SubstantiatedTransaction st1 ");
                                        updateSql.Append("where st1.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and st1.ClaimNumber = FinalizedClaim.ClaimNumber  ");
                                        updateSql.Append("and exists (select 1 from SubstantiatedTransaction st2 ");
																 updateSql.Append("where st2.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                 updateSql.Append("and st2.TransactionId  = st1.TransactionId  ");
																 updateSql.Append("and exists (select 1 from ConsolidatedClaim "); 
                                                                                                updateSql.Append("where ConsolidatedClaim.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                                                updateSql.Append("and ConsolidatedClaim.Id = st2.ConsolidatedClaimId ");
                                                                                                updateSql.Append("and ConsolidatedClaim.status='").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_MATCHED).Append("' ");
																						     updateSql.Append(" ) ");
															updateSql.Append(" ) ");																							
                       updateSql.Append(" ) ");
            


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlForFinalizedClaimsWithAssociatedPlanEndedTransactions(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_PLAN_ENDED).Append("', ");
                                    updateSql.Append("LastUpdatedDateTime = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and exists ( select 1 from SubstantiatedTransaction st ");
                            updateSql.Append("where st.TPAId = FinalizedClaim.TPAId ");
                            updateSql.Append("and st.ClaimNumber = FinalizedClaim.ClaimNumber ");
                            updateSql.Append("and exists ( select 1 from DebitCardTransaction dt ");
                                        updateSql.Append("where dt.TPAId = st.TPAId ");
                                        updateSql.Append("and dt.TPATransactionId= st.TPATransactionId ");
                                        updateSql.Append("and dt.Status='").Append(PayFlex_Constants.TRANSACTION_STATUS_X_CXC_SUBSTANTIATED).Append("' ");
                            updateSql.Append(" ) ");
            updateSql.Append(" ) ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GetSqlForSubstantiationInfoOfTransactions(string tpaId, IList<String> tpaTransactionIds)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select st.Id, st.TPATransactionId, st.TransactionId, st.Amt MatchedAmt, st.ConsolidatedClaimId, st.MatchingRule, st.LastUpdatedDate, cc.ClaimNumber, ");
            selectSql.Append("cc.BalanceAmt ClaimBalanceAmt, cc.Status ClaimStatus, dt.Amt TransactionAmt, dt.Status TransactionStatus ");
            selectSql.Append("from SubstantiatedTransaction st ");

            selectSql.Append("left join ConsolidatedClaim cc on (");
            selectSql.Append("cc.Id = st.ConsolidatedClaimId ");
            selectSql.Append("and cc.Status").Append(GetInClauseForNonFlaggedConsolidatedClaims());
            selectSql.Append(") ");


            selectSql.Append("left join DebitCardTransaction dt on (");
            selectSql.Append("dt.Id = st.TransactionId ");
            selectSql.Append("and dt.Status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED).Append("' ");
            selectSql.Append(") ");


            selectSql.Append("where st.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and st.TPATransactionId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            selectSql.Append("and st.Status = '").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaTransactionIds, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;
        }
       

        public static SqlWithParameters GetSqlForTransactionsSubstantiatedByFinalizedClaim(string tpaId, long finalizedConsolidatedClaimId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select st.TPATransactionId, st.ConsolidatedClaimId ");
            selectSql.Append("from SubstantiatedTransaction st ");

            selectSql.Append("where st.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and st.ConsolidatedClaimId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CONSOLIDATED_CLAIM_ID));
            selectSql.Append("and st.Status = '").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES).Append("' ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CONSOLIDATED_CLAIM_ID, finalizedConsolidatedClaimId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;
        }

        public static SqlWithParameters GetUpdateSqlForFinalizedTxnsWithAssociatedPlanEndedConsolidatedClaims(string tpaId)
          {
              StringBuilder updateSql = new StringBuilder();
              updateSql.Append("update FinalizedTransaction ");
              updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_PLAN_ENDED).Append("', LastUpdatedDateTime = getDate() ");
              updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
              updateSql.Append("and Status is null ");
              updateSql.Append("and exists (select 1 from SubstantiatedTransaction st ");
                            updateSql.Append("where st.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and st.TPATransactionId = FinalizedTransaction.TPATransactionId ");
                            updateSql.Append("and exists (select 1 from ConsolidatedClaim cc ");
                                        updateSql.Append("where cc.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and cc.ClaimNumber=st.ClaimNumber ");
                                        updateSql.Append("and cc.status ='").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_MATCHED).Append("' ");
            updateSql.Append(" ) ");
                            updateSql.Append(" ) ");
              

              SqlWithParameters sqlWithParameters = new SqlWithParameters();
              sqlWithParameters.Sql = updateSql.ToString();
              sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
              return sqlWithParameters;
          }
        


        public static SqlWithParameters GetUpdateSqlToReverseConsolidatedClaim(string tpaId, long consolidatedClaimId, double putBackAmt, bool isCoPayIgnore)
        {
            StringBuilder updateSql = new StringBuilder();

            StringBuilder updatedBalanceAmtLessThanCheckSql = new StringBuilder("BalanceAmt + ").Append(putBackAmt).Append(" < (isnull(copay,0.0) + isnull(Deductible,0.00) + isnull(coins,0.00) + isnull(OtherPR,0.00)) ");
            if (isCoPayIgnore)
            {
                updatedBalanceAmtLessThanCheckSql = new StringBuilder("BalanceAmt + ").Append(putBackAmt).Append(" < (isnull(Deductible,0.00) + isnull(coins,0.00) + isnull(OtherPR,0.00)) ");
            }


            StringBuilder updatedBalanceAmtEqualToCheckSql = new StringBuilder("BalanceAmt + ").Append(putBackAmt).Append(" = (isnull(copay,0.0) + isnull(Deductible,0.00) + isnull(coins,0.00) + isnull(OtherPR,0.00)) ");
            if (isCoPayIgnore)
            {
                updatedBalanceAmtEqualToCheckSql = new StringBuilder("BalanceAmt + ").Append(putBackAmt).Append(" = (isnull(Deductible,0.00) + isnull(coins,0.00) + isnull(OtherPR,0.00)) ");
            }


            updateSql.Append("update ConsolidatedClaim ");
            updateSql.Append("set BalanceAmt = BalanceAmt + ").Append(putBackAmt).Append(", ");
            updateSql.Append("Status = ( case  ");
            updateSql.Append("when substring(Status, 1,2) = 'XX' and ").Append(updatedBalanceAmtLessThanCheckSql).Append(" then '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_XX_MATCHED).Append("' ");
            updateSql.Append("when substring(Status, 1,2) = 'XX' and ").Append(updatedBalanceAmtEqualToCheckSql).Append(" then '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_XX_TO_BE_MATCHED).Append("' ");
            updateSql.Append("when ").Append(updatedBalanceAmtLessThanCheckSql).Append(" then '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED).Append("' ");
            updateSql.Append("else '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append("' ");
            updateSql.Append("end ), ");
            updateSql.Append("LastUpdatedDate = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_ID));
            updateSql.Append("and Status").Append(GetInClauseForMatchedConsolidatedClaims());


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ID, consolidatedClaimId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetUpdateSqlToReverseStatusOfTransactionsOfFinalizedClaim(string tpaId, long consolidatedClaimIdOfFinalizedClaim)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append("', ");
                
            updateSql.Append("IsSubstantiated = 0, LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id in ( select TransactionId from SubstantiatedTransaction st ");
                                        updateSql.Append("where st.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and st.ConsolidatedClaimId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CONSOLIDATED_CLAIM_ID));
                                        updateSql.Append("and st.Status = '").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES).Append("' ");
                                        updateSql.Append(") ");
            updateSql.Append("and Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CONSOLIDATED_CLAIM_ID, consolidatedClaimIdOfFinalizedClaim, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetDeleteSqlForSubstantiatedTransactionsOfFinalizedClaim(string tpaId, long consolidatedClaimIdOfFinalizedClaim)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("delete from SubstantiatedTransaction ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and TPATransactionId in ( select TPATransactionId from SubstantiatedTransaction st ");
                                        updateSql.Append("where st.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and st.ConsolidatedClaimId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CONSOLIDATED_CLAIM_ID));
                                        updateSql.Append("and st.Status = '").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES).Append("' ");
                                        updateSql.Append(") ");
            updateSql.Append("and Status = '").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CONSOLIDATED_CLAIM_ID, consolidatedClaimIdOfFinalizedClaim, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;

        }
             
 
        public static SqlWithParameters GetUpdateSqlToLockMatchedFinalizedConsolidatedClaim(string tpaId, long finalizedConsolidatedClaimId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update ConsolidatedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_LOCKED).Append("', ");
            updateSql.Append("LastUpdatedDate = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_ID));
            updateSql.Append("and Status").Append(GetInClauseForNonFlaggedConsolidatedClaims()); //note: by this time claim could have been reversed to TOBEMATCHED or XXTOBEMATCHED
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ID, finalizedConsolidatedClaimId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetUpdateSqlToLockUnmatchedFinalizedConsolidatedClaim(string tpaId, long finalizedConsolidatedClaimId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update ConsolidatedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_LOCKED).Append("', ");
            updateSql.Append("LastUpdatedDate = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_ID));
            updateSql.Append("and Status").Append(GetInClauseForUnmatchedConsolidatedClaims());
                        
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ID, finalizedConsolidatedClaimId, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetUpdateProcessedSqlForFinalizedClaim(string tpaId, string claimNumber)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and ClaimNumber").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_CLAIM_NUMBER));
            updateSql.Append("and Status is null ");
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_NUMBER, claimNumber, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetSqlToForUnmatchedFinalizedClaims(string tpaId)
        {
            StringBuilder getSql = new StringBuilder();
    
            getSql.Append("select Id, ClaimNumber from ConsolidatedClaim ");
            getSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            getSql.Append("and Status").Append(GetInClauseForUnmatchedConsolidatedClaims());
            getSql.Append("and ClaimNumber in ( ");
                            getSql.Append("select ClaimNumber from FinalizedClaim ");
                            getSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            getSql.Append("and Status is null ");
                            getSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = getSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetUpdateProcessedSqlForUnmatchedFinalizedClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedClaim ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and ClaimNumber in ( ");
                    updateSql.Append("select ClaimNumber from ConsolidatedClaim a ");
                    updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    updateSql.Append("and Status").Append(GetInClauseForUnmatchedConsolidatedClaims());
                    updateSql.Append("and not exists ( ");
                                updateSql.Append("select 1 from ConsolidatedClaim b ");
                                updateSql.Append("where b.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                updateSql.Append("and b.ClaimNumber = a.ClaimNumber ");
                                updateSql.Append("and b.Status").Append(GetInClauseForMatchedConsolidatedClaims());
                                updateSql.Append(") ");
                    updateSql.Append(") ");
           

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

        #endregion Reversing Finalized CCs 



        #region Reversing Finalized Txns
        public static SqlWithParameters GetSqlForCountOfPendingTPAFinalizedTransactions(string tpaId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select count(*) Count ");
            selectSql.Append("from FinalizedTransaction ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and Status is null "); 


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSqlToForUnsubstantiatedTPAFinalizedTransactions(string tpaId)
        {
            StringBuilder getSql = new StringBuilder();

            getSql.Append("select Id, TPATransactionId from DebitCardTransaction ");
            getSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            getSql.Append("and Status").Append(GetInClauseForUnsubstantiatedTransactions());
            getSql.Append("and TPATransactionId in ( ");
                                    getSql.Append("select TPATransactionId from FinalizedTransaction ");
                                    getSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                    getSql.Append("and Status is null ");
                                    getSql.Append(") ");
           
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = getSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetUpdateSqlForDuplicateTPAFinalizedTxns(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_DUPLICATE).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and Id > (select min(Id) from FinalizedTransaction ft ");
                        updateSql.Append("where ft.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and ft.TPATransactionId = FinalizedTransaction.TPATransactionId ");
                        updateSql.Append("group by ft.TPATransactionId ");
                        updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlForMissingTPAFinalizedTxns(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_MISSING).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and not exists (select 1 from DebitCardTransaction dt ");
                                        updateSql.Append("where dt.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and dt.TPATransactionId = FinalizedTransaction.TPATransactionId ");
                                        updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlForIneligibleTPAFinalizedTxns(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_INELIGIBLE).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and TPATransactionId in (select TPATransactionId from DebitCardTransaction dt ");
                                        updateSql.Append("where dt.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and dt.Status").Append(GetInClauseForIneligibleTransactions());
                                        updateSql.Append(") ");
            updateSql.Append("and not exists ( ");
                    updateSql.Append("select 1 from DebitCardTransaction b ");
                    updateSql.Append("where b.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    updateSql.Append("and b.TPATransactionId = FinalizedTransaction.TPATransactionId ");
                    updateSql.Append("and b.Status").Append(GetInClauseForNonFlaggedTransactions());
            updateSql.Append(") ");

            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GetUpdateSqlForTPAFinalizedTxnsWithoutCoverage(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_INELIGIBLE).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and not exists ( ");
                            updateSql.Append("select 1 from Eligibility e ");
                            updateSql.Append("left join DebitCardTransaction dt on ( ");
                                     updateSql.Append("dt.TPAId = e.TPAId and dt.EIN = e.EIN and dt.ParticipantSSN = e.SubscriberSSN ");
                                     updateSql.Append("and dt.TransactionDate >= e.BenefitEffectiveDate ");
                                     updateSql.Append("and dt.TransactionDate <= e.GracePeriodEndDate ");            
                            updateSql.Append(") ");
                            updateSql.Append("where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                            updateSql.Append("and e.TPAId = FinalizedTransaction.TPAId ");
                            updateSql.Append("and dt.TPATransactionId=FinalizedTransaction.TPATransactionId ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GetUpdateSqlForPlanEndedTPAFinalizedTxns(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_XINELIGIBLE).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and exists ( ");
                            updateSql.Append("select 1 from DebitCardTransaction dt ");
                            updateSql.Append("where dt.TPAId=FinalizedTransaction.TPAId ");
                            updateSql.Append("and dt.TPATransactionId = FinalizedTransaction.TPATransactionId ");
                            updateSql.Append("and dt.Status").Append(GetInClauseForPlanEndedTransaction());
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GetUpdateSqlForFlaggedTPAFinalizedTxns(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_FLAGGED).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and TPATransactionId not in (select TPATransactionId from DebitCardTransaction dt ");
                                        updateSql.Append("where dt.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and dt.Status").Append(GetInClauseForNonFlaggedTransactions());
                                        updateSql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetSqlForSubstantiationInfoOfTransaction(string tpaId, string tpaFinalizedTransactionId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select st.Id, st.Amt MatchedAmt, st.TransactionId, st.ConsolidatedClaimId, st.MatchingRule, st.LastUpdatedDate, cc.ClaimNumber, ");
            selectSql.Append("cc.BalanceAmt ClaimBalanceAmt, cc.Status ClaimStatus, dt.Amt TransactionAmt, dt.Status TransactionStatus ");
            selectSql.Append("from SubstantiatedTransaction st ");

            selectSql.Append("left join ConsolidatedClaim cc on (");
                                                selectSql.Append("cc.Id = st.ConsolidatedClaimId ");
                                                selectSql.Append("and cc.Status").Append(GetInClauseForNonFlaggedConsolidatedClaims());
                                                selectSql.Append(") ");



            selectSql.Append("left join DebitCardTransaction dt on (");
                                                    selectSql.Append("dt.Id = st.TransactionId ");
                                                    selectSql.Append("and dt.Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED).Append("' ");
                                                    selectSql.Append(") ");


            selectSql.Append("where st.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and st.TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            selectSql.Append("and st.Status = '").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES).Append("' ");
            selectSql.Append("order by st.ConsolidatedClaimId ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaFinalizedTransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GetSqlForPendingTPAFinalizedTransactions(string tpaId)
        {
            StringBuilder selectSql = new StringBuilder();
            selectSql.Append("select TPATransactionId ");
            selectSql.Append("from FinalizedTransaction ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and Status is null "); 


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateSqlToLockUnsubstantiatedTPAFinalizedTransaction(string tpaId, long id)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_LOCKED).Append("', ");
            updateSql.Append("LastUpdatedDate = getDate() ");

          
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_ID));
            updateSql.Append("and Status").Append(GetInClauseForUnsubstantiatedTransactions());

        
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_ID, id, CXCDataAccess.Constants.DBTYPE_INT));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetUpdateProcessedSqlForUnsubstantiatedTPAFinalizedTransactions(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and TPATransactionId in ( ");
                        updateSql.Append("select TPATransactionId from DebitCardTransaction ");
                        updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        updateSql.Append("and Status").Append(GetInClauseForUnsubstantiatedTransactions());
                        updateSql.Append(") ");
            updateSql.Append("and not exists ( ");
                    updateSql.Append("select 1 from DebitCardTransaction b ");
                    updateSql.Append("where b.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    updateSql.Append("and b.TPATransactionId = FinalizedTransaction.TPATransactionId ");
                    updateSql.Append("and b.Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED).Append("' ");
                    updateSql.Append(") ");
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetDeleteSqlForSubstantiatedTransactionForTPAFinalizedTransaction(string tpaId, string tpaFinalizedTransactionId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("delete from SubstantiatedTransaction ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            updateSql.Append("and Status ='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaFinalizedTransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetUpdateProcessedSqlForSubstantiatedTPAFinalizedTransaction(string tpaId, string tpaFinalizedTransactionId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update FinalizedTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.FINALIZED_ENTITY_STATUS_YES).Append("', ");
            updateSql.Append("LastUpdatedDateTime = getDate() ");

    
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            updateSql.Append("and Status is null ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaFinalizedTransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetUpdateSqlToLockSubstantiatedTPAFinalizedTransaction(string tpaId, string tpaFinalizedTransactionId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction ");
            updateSql.Append("set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_LOCKED).Append("', ");
            updateSql.Append("LastUpdatedDate = getDate() ");
         
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            updateSql.Append("and Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaFinalizedTransactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }
        #endregion Reversing Finalized Txns



        public static SqlWithParameters GetTransactionCountForSourceFileSql(string sourceFileName)
        {

            StringBuilder sql = new StringBuilder();
            sql.Append("select Count(*) as Count ");
            sql.Append("from DebitCardTransaction ");
            sql.Append("where XOFilename is not null ");
            sql.Append("and XOFilename").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_FILE_NAME));


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_FILE_NAME, sourceFileName, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenSelectAllGroupedClaimsLineForConsolidation(string tpaId, bool isCoPayIgnore)
        {

            StringBuilder sql = new StringBuilder();

            sql.Append("select min(CrossoverDate) CrossoverDate, min(XOFileName) XOFileName, max(ServiceTo) ServiceTo, ");
            sql.Append("CarrierId, Servicetype Channel, EIN, GroupId, ClaimNumber, SourceClaimNumber, ServiceFrom, ReimbursementType, ");
            sql.Append("sum(isnull(Copay,0)) Copay, sum(isnull(Deductible,0)) Deductible, sum(isnull(Coins,0)) Coins, sum(isnull(TotalPatientLiability,0)) OtherPR, ");
            if (isCoPayIgnore)
            {
                sql.Append("sum(isnull(Deductible,0) + isnull(Coins,0) + isnull(TotalPatientLiability,0)) BalanceAmt, ");
            }
            else
            {
                sql.Append("sum(isnull(Copay, 0) + isnull(Deductible, 0) + isnull(Coins,0) + isnull(TotalPatientLiability,0)) BalanceAmt, ");
            }
            sql.Append("PayorId ParticipantSSN ,SubscriberId ParticipantId, EmployeeFirstName ParticipantFirstName, EmployeeMiddleName ParticipantMiddleName, EmployeeLastName ParticipantLastName,  ");
            sql.Append("PatientSSN, PatientId, PatientFirstName, PatientMiddleName, PatientLastName, ProviderId, ");
            sql.Append("case ");
                        sql.Append("when isnull(ProviderName,'')!='' then ProviderName ");
                        sql.Append("else isnull(ProviderFirstName, '') + ' ' + isnull(ProviderLastName, '') ");
            sql.Append("end ProviderName, ");
            sql.Append("ProviderCity, ProviderState ");
            sql.Append("from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");
            sql.Append("and ClaimReceiptType = 'NOT DENIED' ");
            sql.Append("group by CarrierId, Servicetype, EIN, GroupId, ClaimNumber, SourceClaimNumber, ServiceFrom, ReimbursementType, PayorId, SubscriberId,  EmployeeFirstName, EmployeeMiddleName, ");
                     sql.Append("EmployeeLastName, PatientSSN, PatientId, PatientFirstName, PatientMiddleName, PatientLastName, ProviderId, ProviderName, ProviderFirstName, ProviderLastName, ProviderCity, ProviderState ");
            sql.Append("order by Carrierid, Channel, EIN, ClaimNumber, ServiceFrom desc ");
             


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForConsolidatedClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE claim set Processed = '").Append(PayFlex_Constants.CLAIM_PROCESSED_CONSOLIDATED).Append("' , ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("AND Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForDuplicateTransactionsInSameFile(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_DUPLICATE_TRANSACTION).Append("' ");
            updateSql.Append(", LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and Id in ( ");
                            updateSql.Append("select Id ");
                            updateSql.Append("from DebitCardTransaction a ");
                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and Status is null ");
                            updateSql.Append("and TPATransactionId + Channel + EIN in ( ");
                                                    updateSql.Append("select TPATransactionId + Channel + EIN ");
                                                    updateSql.Append("from DebitCardTransaction ");
                                                    updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                    updateSql.Append("and Status is null ");
                                                    updateSql.Append("group by TPATransactionId, Channel, EIN ");
                                                    updateSql.Append("having count(*) > 1 ");
                            updateSql.Append(") ");
                            
                            updateSql.Append("and Id > (");
                                        updateSql.Append("select min(Id) ");
                                        updateSql.Append("from DebitCardTransaction b ");
                                        updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and Status is null ");
                                        updateSql.Append("and b.TPATransactionId = a.TPATransactionId ");
                                        updateSql.Append("and b.Channel = a.Channel ");
                                        updateSql.Append("and b.EIN = a.EIN ");
                            updateSql.Append(") ");
            updateSql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUpdateProcessedSqlForDuplicateTransactionsOfPastTransactions(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_DUPLICATE_TRANSACTION).Append("' ");
            updateSql.Append(", LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and DupCheckKey in ( ");
                                                    updateSql.Append("select distinct DupCheckKey ");
                                                    updateSql.Append("from DebitCardTransaction ");
                                                    updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                    updateSql.Append("and Status in (select Name from Flag where AppliesTo='Transaction' and [type] in ('Complete', 'Pending')) ");
                                                    updateSql.Append("and TPATransactionId in ( ");
                                                                            updateSql.Append("select distinct TPATransactionId ");
                                                                            updateSql.Append("from DebitCardTransaction ");
                                                                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                                                            updateSql.Append("and Status is null ");
                                                    updateSql.Append(") ");
            updateSql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForInvalidEligibilityChannelTransactions(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE DebitCardTransaction SET Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_INVALID_ELIGIBLE_CHANNEL).Append("' , ");
            updateSql.Append("LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("AND Channel = '").Append(ClaimConstants.CLAIM_SERVICE_TYPE_OTHERS).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenUpdateProcessedSqlForLockedInDebitcardTransaction(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_LOCKED).Append("' ");
            updateSql.Append(",LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null  ");
            updateSql.Append("and  exists ( ");
                        updateSql.Append("select 1 from DebitCardTransaction d ");
                        updateSql.Append("where d.TPAId= DebitCardTransaction.TPAId  ");            
                        updateSql.Append("and d.TPATransactionId = DebitCardTransaction.TPATransactionId ");
                        updateSql.Append("and d.Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_LOCKED).Append("' ");
            updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }
        public static SqlWithParameters GenUpdateProcessedSqlForInvalidChannelTransactions(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE DebitCardTransaction SET Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_INVALID_CHANNEL).Append("' , ");
            updateSql.Append("LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("AND Status IS NULL ");
            updateSql.Append("AND (Channel IS NULL OR Channel = '') ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GenUpdateProcessedSqlForTPASubstantTransactions(string tpaId, string transactionId)
        {
            string appliesTo = CoreConstants.FLAG_APPLIES_TO_TRANSACTION;
            string flagType = CoreConstants.FLAG_TYPE_PENDING;
            SqlWithParameters sqlWithParametersForFlags = GetParameterizedSqlForFlags(tpaId, appliesTo, flagType);


            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_TPA_SUBSTANTIATED).Append("' , ");
            updateSql.Append("IsSubstantiated = 1, LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status in ").Append(sqlWithParametersForFlags.Sql); //i.e. TOBESUBSTANTIATED, NOCLAIMS, NOMATCH
            updateSql.Append("and TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            updateSql.Append("and IsSubstantiated <> 1 ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForFlags.Parameters);
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, transactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcesseSqlForDeletedSubstantiatedTransaction(string tpaId, string transactionId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update SubstantiatedTransaction set IsDeleted = 1, LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and IsDeleted = 0");
            updateSql.Append("and TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            updateSql.Append("and exists ( ");
                                        updateSql.Append("select 1 from DebitCardTransaction ");
                                        updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                        updateSql.Append("and Status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED).Append("' ");
                                        updateSql.Append("and TPATransactionId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            updateSql.Append(") ");
            


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, transactionId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlFoInvalidGroupTransactions(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE DebitCardTransaction SET Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_INVALID_GROUP).Append("' , ");
            updateSql.Append("LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("AND NOT EXISTS ");
                updateSql.Append("( ");
                updateSql.Append("SELECT 1 FROM eligibility e ");
                updateSql.Append("WHERE e.TPAId = DebitCardTransaction.TPAId ");
                updateSql.Append("AND e.filterType = 'Substantiation' ");
                updateSql.Append("AND e.EIN = DebitCardTransaction.EIN ");
                updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForNoSubstantTransactions(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE DebitCardTransaction SET Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_NOT_ELIGIBLE_FOR_SUBSTANTIATION).Append("' , ");
            updateSql.Append("LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("AND NOT EXISTS ");
            updateSql.Append("( ");
                updateSql.Append("SELECT 1 FROM eligibility e ");
                updateSql.Append("WHERE e.filterType = 'Substantiation' ");
                updateSql.Append("AND e.TPAId = DebitCardTransaction.TPAId ");
                updateSql.Append("AND e.EIN = DebitCardTransaction.EIN ");
                updateSql.Append("AND e.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                updateSql.Append("AND e.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                updateSql.Append("AND e.GracePeriodEndDate >= DebitCardTransaction.TransactionDate ");
            updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForValidTransactions(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlToXOutTransactionsByStatus(string tpaId, string status, int xOutTransactionsAfterDays)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status =  'X").Append(status).Append("', ");
            updateSql.Append("LastUpdatedDate = getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS));
            updateSql.Append("and dateadd(day, @" + ClaimConstants.SQL_PARAMETER_NO_OF_DAYS + ", TransactionDate) <  cast(getdate() as date) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, status, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS, xOutTransactionsAfterDays, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenUpdateProcessedSqlForNoPartInClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set Processed = '").Append(PayFlex_Constants.CLAIM_PROCESSED_PARTICIPANT_SSN_MISSING).Append("' , ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("AND Processed IS NULL  ");
            updateSql.Append("AND isnull(PayorId,'')='' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForReversalClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set Processed = '").Append(PayFlex_Constants.CLAIM_PROCESSED_ISREVERSAL).Append("' , ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("AND Processed IS NULL  ");
            updateSql.Append("AND reimbursementtype =  '").Append(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForAdjustmentClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update claim set Processed = '").Append(PayFlex_Constants.CLAIM_PROCESSED_ISADJUSTMENT).Append("' , ");
            updateSql.Append("ProcessedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("AND Processed IS NULL  ");
            updateSql.Append("AND reimbursementtype =  '").Append(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT).Append("' ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

         public static SqlWithParameters GenUpdateProcessedSqlForLockedInConsolidatedClaim(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update ConsolidatedClaim set Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_LOCKED).Append("' ");
            updateSql.Append(",LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null  ");
            updateSql.Append("and  exists ( ");  
                            updateSql.Append("select 1 from ConsolidatedClaim cc ");
                            updateSql.Append("where cc.TPAId= ConsolidatedClaim.TPAId  ");
                            updateSql.Append("and cc.CarrierId= ConsolidatedClaim.CarrierId ");
                            updateSql.Append("and cc.ClaimNumber=ConsolidatedClaim.ClaimNumber ");							 
							updateSql.Append("and cc.Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_LOCKED).Append("' ");
            updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

        public static SqlWithParameters GenUpdateProcessedSqlForInvalidGroupInConsolidatedClaim(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update ConsolidatedClaim set Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_INVALID_GROUP).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null  ");
            updateSql.Append("and not exists ( ");  
                            updateSql.Append("select 1 from eligibility e ");
                            updateSql.Append("where e.filterType='Substantiation' ");
                            updateSql.Append("and e.TPAId= ConsolidatedClaim.TPAId ");
                            updateSql.Append("and e.EIN = ConsolidatedClaim.EIN ");
                            updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateProcessedSqlForNoSubstantConsolidatedClaim(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE ConsolidatedClaim SET Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_NOT_ELIGIBLE_FOR_SUBSTANTIATION).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("AND STATUS IS NULL ");
            updateSql.Append("AND NOT EXISTS ");
            updateSql.Append("( ");
                updateSql.Append("SELECT 1 FROM eligibility e ");
                updateSql.Append("WHERE e.filterType = 'Substantiation' ");
                updateSql.Append("AND e.TPAId = ConsolidatedClaim.TPAId ");
                updateSql.Append("AND e.EIN = ConsolidatedClaim.EIN ");
                updateSql.Append("AND e.SubscriberSSN = ConsolidatedClaim.ParticipantSSN ");
                updateSql.Append("AND e.BenefitEffectiveDate <= ConsolidatedClaim.ServiceFrom ");
                updateSql.Append("AND e.GracePeriodEndDate >= ConsolidatedClaim.ServiceFrom ");
            updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }



        public static SqlWithParameters GenUpdateProcessedSqlForNotNewConsolidatedClaim(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE ConsolidatedClaim SET Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_NOT_NEW).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("AND STATUS IS NULL ");
            updateSql.Append("AND (BalanceAmt < 0 OR ReimbursementType = 'A') ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForOnlyCoPayConsolidatedClaim(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE ConsolidatedClaim SET Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_CLAIM_HAS_ONLY_COPAY).Append("' , ");
            updateSql.Append("LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("AND STATUS IS NULL ");
            updateSql.Append("AND Copay > 0 ");
            updateSql.Append("AND Deductible = 0 ");
            updateSql.Append("AND Coins = 0 ");
            updateSql.Append("AND OtherPR = 0 ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForValidConsolidatedClaim(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE ConsolidatedClaim SET Status = '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append("', ");
            updateSql.Append("LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("AND STATUS IS NULL ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlToXOutConsolidatedClaimsByStatus(string tpaId, string status, int xOutConsolidatedClaimsAfterDays)
        {


            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update ConsolidatedClaim set Status = 'X").Append(status).Append("', ");
            updateSql.Append("LastUpdatedDate = getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS));
            updateSql.Append("and dateadd(day, @" + ClaimConstants.SQL_PARAMETER_NO_OF_DAYS + ",ServiceFrom) <  cast(getdate() as date) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, status, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS, xOutConsolidatedClaimsAfterDays, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForSubstantiatedTransactionsState(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select distinct TPAParentTransactionId ,TPATransactionId ");
            sql.Append("from SubstantiatedTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("AND Status='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_TOBEDONE).Append("' ");
            sql.Append("ORDER BY TPATransactionId asc");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenSelectSqlForSubstantiatedTransactionsNotes(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select TPATransactionId,CarrierID +';'+ ClaimNumber +';'+ Channel +';'+ convert( varchar(14), ServiceFrom, 112) +';' + convert(varchar(14), TotalClaimAmount) +';'+ convert(varchar(14), Amt) + ';' + PatientFirstName +';'+ PatientLastName+';'   Notes, Amt ");
            sql.Append("from ( ");
                        sql.Append("select s.TPATransactionId, s.CarrierId, s.ClaimNumber, c.Channel, c.ServiceFrom,s.Amt, c.Copay + c.Deductible +c.Coins + c.OtherPR TotalClaimAmount , ");
                        sql.Append("dbo.DecryptValue(c.PatientFirstName) PatientFirstName, dbo.DecryptValue(c.PatientLastName) PatientLastName ");
                        sql.Append("from SubstantiatedTransaction s ");
                        sql.Append("left join ConsolidatedClaim c ");                           
                           sql.Append("on s.ConsolidatedClaimId = c.Id ");                   
                        sql.Append("where s.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                        sql.Append("and s.Status='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_TOBEDONE).Append("' ");             
            sql.Append(") a order by a.TPATransactionId ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetCountOfAllTransactions(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("Select count(*) as count ,  ISNULL(Sum(Amt),0) as Amount from debitcardtransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCountOfFilteredTransactions(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("Select count(*) as count ,  ISNULL(Sum(Amt),0) as Amount from debitcardtransaction  ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and status in (Select Name from Flag ");
                            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            sql.Append("and AppliesTo ='").Append(CoreConstants.FLAG_APPLIES_TO_TRANSACTION).Append("' ");
                            sql.Append("and Type='").Append(CoreConstants.FLAG_TYPE_FILTERED).Append("' )");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }
         




        public static SqlWithParameters GetCountOfTransactionsWithNoClaimsMatch(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select count(*) as Count ,  isnull(sum(Amt),0) as Amount from DebitCardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ( ");
                sql.Append("Status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append("' ");
                sql.Append("or Status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_X_NO_CLAIMS_TO_MATCH).Append("' ");
                sql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCountOfTransactionsNotConfiguredForSubstantiation(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("Select count(*) as count ,  ISNULL(Sum(Amt),0) as Amount from debitcardtransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("AND status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCountOfTransactionsNotSubstantiated(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select count(*) as Count,  isnull(sum(Amt),0) as Amount from DebitCardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ( ");
                sql.Append("Status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append("' ");
                sql.Append("or Status ='").Append(PayFlex_Constants.TRANSACTION_STATUS_X_COULD_NOT_MATCH).Append("' ");
                sql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCountOfTransactionsSubstantiatedToday(string tpaId, DateTime reportDate, string dateColumnName = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            // Changed the query to use substantiated transaction table instead of DT because now during Plan End we update LastUpdatedDate in DT as part X-ing out 
            // and therefore going forward cannot rely on using DT.LastUpdatedDate when getting the count of transactions substantiated today.
            // Also changed the query to retrieve amount as 0 since it is not used anyway
            StringBuilder sql = new StringBuilder();
            sql.Append("select count(distinct TPATransactionId) Count, 0 Amount ");
            sql.Append("from SubstantiatedTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and IsDeleted = 0 ");
            sql.Append("and Status ='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES).Append("' ");
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCountOfTransactionsSubstantiatedTillDate(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("Select count(*) as count ,  ISNULL(Sum(Amt),0) as Amount from debitcardtransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and status").Append(GetInClauseForSubstantiatedTransactions());


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCountOfTransactionsAtFeedLevel(string tpaId, DateTime reportDate, string dateColumnName = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("select TPAID, XOFILENAME,CHANNEL, COUNT(*) as Count from debitcardtransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            sql.Append("Group By TPAId,XOFILENAME,CHANNEL ");
            sql.Append("Order By TPAId,XOFILENAME,CHANNEL ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }


        public static SqlWithParameters GetUnSubstantiatedTransactionsCount(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("Select count(*) as count ,  ISNULL(Sum(Amt),0) as Amount from debitcardtransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Year(CrossOverDate)= Year(GetDate())");
            sql.Append("AND isSubstantiated = 0 ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GetCrossedOverConsolidatedClaimsCount(string tpaId, DateTime reportDate)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate);

            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT carrierid,xofilename, ");
            sql.Append("ServiceType,count(*) as count  ");
            sql.Append("from ( ");
                    sql.Append("SELECT carrierid, xofilename,claimnumber,ServiceType ");
                    sql.Append("FROM claim ");
                    sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                    sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
                    sql.Append("GROUP BY claimnumber, servicetype, carrierid,xofilename ");
                    sql.Append(" ) c ");
            sql.Append("Group By carrierid,xofilename,ServiceType ");
            sql.Append("Order By carrierid,xofilename,ServiceType ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }


        public static SqlWithParameters GetClaimsToBeReviewedCount(string tpaId, DateTime reportDate, string dateColumnName = null)
        {
            SqlWithParameters sqlWithParametersForReportDate = GetParameterizedSqlForReportDate(reportDate, dateColumnName);

            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT status,COUNT(*) as count from consolidatedclaim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Status").Append(GetParameterizedInClauseForManualConsolidatedClaims(tpaId)); 
            sql.Append("and ").Append(sqlWithParametersForReportDate.Sql);
            sql.Append("GROUP By status ");
            sql.Append("Order By status ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.Parameters.UnionWith(sqlWithParametersForReportDate.Parameters);
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenSelectSqlForManualClaims(string tpaId)
        {

            
            StringBuilder sql = new StringBuilder();

            sql.Append("select Id, CONVERT(varchar(10), CrossOverDate, 126) AS CrossOverDate, XOFileName, Status, CONVERT(varchar(10), ServiceFrom, 126) AS ServiceFrom, ");
            sql.Append("CarrierId, Channel, EIN,");
            sql.Append("ClaimNumber, ReimbursementType, ParticipantSSN, ");
            sql.Append("ParticipantFirstName,ParticipantLastName,PatientFirstName,PatientLastName, ProviderName , Copay , Deductible, Coins, OtherPR ");
            sql.Append("from ConsolidatedClaim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and LastUpdatedDate is null  ");
            sql.Append("and Status").Append(GetParameterizedInClauseForManualConsolidatedClaims(tpaId));


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GenUpdateLastUpdatedDateSqlForConsolidatedClaim(string tpaId, IList<int> claimIds)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update ConsolidatedClaim set LastUpdatedDate = getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Id").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_CLAIM_ID));
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_CLAIM_ID, claimIds, CXCDataAccess.Constants.DBTYPE_INT, true));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlForConsolidatedTransactionProcessedStatusToYes(string tpaId, IList<string> tpaTransactionIds)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update SubstantiatedTransaction ");
            updateSql.Append("set Status='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_PROCESSED_YES).Append("', ");
            updateSql.Append("LastUpdatedDate=GETDATE() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status='").Append(PayFlex_Constants.SUBSTANTIATED_TRANSACTION_STATUS_TOBEDONE).Append("' ");
            updateSql.Append("and TPATransactionId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID));
            

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_VENDOR_TRANSACTION_ID, tpaTransactionIds, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForManualEmployee(string tpaId)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select DISTINCT Status, ParticipantFirstName, ParticipantLastName, ParticipantSSN, EIN, CarrierId ");
            sql.Append("from ConsolidatedClaim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and LastUpdatedDate is null  ");
            sql.Append("and Status").Append(GetParameterizedInClauseForManualConsolidatedClaims(tpaId));



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateSqlForProcessedDateForManualEmployee(string tpaId, ICollection<string> employeeSSNs)
        {
            
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("UPDATE ConsolidatedClaim SET LastUpdatedDate=getDate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and LastUpdatedDate is null  ");
            updateSql.Append("and Status").Append(GetParameterizedInClauseForManualConsolidatedClaims(tpaId));
            updateSql.Append("and ParticipantSSN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN));
            


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN, employeeSSNs, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForCXCGeneratedSubstantiatedFiles(string tpaId, DateTime processedDate)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("select FileName from CheckSum ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and convert(date, ProcessedDate)").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
            
            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, processedDate, CXCDataAccess.Constants.DBTYPE_DATE));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateStats()
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("exec sp_updatestats ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            return sqlWithParameters;
        }


       public static SqlWithParameters GenUpdateStatusSqlToXOutValidConsolidatedClaimsByStatus(string tpaId, string status, int xOutConsolidatedClaimsAfterDays)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update ConsolidatedClaim set Status = 'X").Append(status).Append("' , ");
            sql.Append("LastUpdatedDate = getdate() ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS));           
            sql.Append("and not exists ");//This checks that there is no existing record in eligibility for which the current date is within xOutConsolidatedClaimsAfterDays past gracePeriodEndDate
            sql.Append("( ");
                            sql.Append("select 1 from Eligibility e ");
                            sql.Append("where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                            sql.Append("and e.TPAId = ConsolidatedClaim.TPAId ");
                            sql.Append("and e.EIN = ConsolidatedClaim.EIN ");
                            sql.Append("and e.SubscriberSSN = ConsolidatedClaim.ParticipantSSN ");
                            sql.Append("and e.BenefitEffectiveDate <= ConsolidatedClaim.ServiceFrom ");
                            sql.Append("and e.GracePeriodEndDate >= ConsolidatedClaim.ServiceFrom ");
                            sql.Append("and dateadd(day, @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS).Append(", GracePeriodEndDate) >= cast(getdate() as date) ");
                            sql.Append(") ");
			sql.Append("and  exists ");//This checks for the existence of eligibility record which signifies that it has been plan ended.
                            sql.Append("( ");
                            sql.Append("select 1 from Eligibility e ");
                            sql.Append("where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                            sql.Append("and e.TPAId = ConsolidatedClaim.TPAId ");
                            sql.Append("and e.EIN = ConsolidatedClaim.EIN ");
                            sql.Append("and e.SubscriberSSN = ConsolidatedClaim.ParticipantSSN ");
                            sql.Append("and e.BenefitEffectiveDate <= ConsolidatedClaim.ServiceFrom ");
                            sql.Append("and e.GracePeriodEndDate >= ConsolidatedClaim.ServiceFrom ");
                            sql.Append("and dateadd(day, @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS).Append(", GracePeriodEndDate) < cast(getdate() as date) ");
                            sql.Append(") ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, status, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS, xOutConsolidatedClaimsAfterDays, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;
        }
        
        
        public static SqlWithParameters GenUpdateStatusSqlToXOutValidTransactionsByStatus(string tpaId, string status, int xOutTransactionsAfterDays)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update DebitCardTransaction set Status = 'X").Append(status).Append("' ,");
            sql.Append("LastUpdatedDate = getdate() ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS));
            sql.Append("and not exists ");//This checks that there is no existing record in eligibility for which the current date is within xOutTransactionsAfterDays past gracePeriodEndDate
            sql.Append("( ");
                            sql.Append("select 1 from Eligibility e ");
                            sql.Append("where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                            sql.Append("and e.TPAId = DebitCardTransaction.TPAId ");
                            sql.Append("and e.EIN = DebitCardTransaction.EIN ");
                            sql.Append("and e.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                            sql.Append("and e.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                            sql.Append("and e.GracePeriodEndDate >= DebitCardTransaction.TransactionDate ");
                            sql.Append("and dateadd(day, @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS).Append(", GracePeriodEndDate) >= cast(getdate() as date) ");
                            sql.Append(") ");
             sql.Append("and   exists ");//This checks for the existence of eligibility record which signifies that it has been plan ended.
                            sql.Append("( ");
                            sql.Append("select 1 from Eligibility e ");
                            sql.Append("where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                            sql.Append("and e.TPAId = DebitCardTransaction.TPAId ");
                            sql.Append("and e.EIN = DebitCardTransaction.EIN ");
                            sql.Append("and e.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                            sql.Append("and e.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                            sql.Append("and e.GracePeriodEndDate >= DebitCardTransaction.TransactionDate ");
                            sql.Append("and dateadd(day, @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS).Append(", GracePeriodEndDate) < cast(getdate() as date) ");
                            sql.Append(") ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, status, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS, xOutTransactionsAfterDays, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GenUpdateProcessedSqlForXedOutTransactionsWithNoClaimsToMatchForChannelSpecificEmployers(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update DebitCardTransaction set status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_X_NO_CLAIMS_TO_MATCH).Append("', ");
            sql.Append("LastUpdatedDate = getdate() ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_X_COULD_NOT_MATCH).Append("' ");
            sql.Append("and exists ");
            sql.Append("( ");
            sql.Append("	select 1 from Eligibility e");
            sql.Append("	where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            sql.Append("	and e.TPAId = DebitCardTransaction.TPAId ");
            sql.Append("	and e.EIN = DebitCardTransaction.EIN ");
            sql.Append("	and e.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
            sql.Append("	and e.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
            sql.Append("	and e.GracePeriodEndDate >= DebitCardTransaction.TransactionDate ");
            sql.Append("	and PlanType is not null ");
            sql.Append(") ");
            sql.Append("and not exists ");
            sql.Append("( ");
            sql.Append("    select 1 ");
            sql.Append("    from ConsolidatedClaim cc ");
            sql.Append("    where cc.TPAId = DebitCardTransaction.TPAId ");
            sql.Append("    and cc.EIN = DebitCardTransaction.EIN ");
            sql.Append("    and cc.Channel = DebitCardTransaction.Channel ");
            sql.Append("    and cc.ParticipantSSN = DebitCardTransaction.ParticipantSSN ");
            sql.Append("    and cc.Status in ('").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_TO_BE_MATCHED).Append("', '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_MATCHED).Append("') ");
            sql.Append("    and cc.BalanceAmt > 0 ");
            sql.Append("    and cc.ServiceFrom >= ( ");
            sql.Append("		select min(BenefitEffectiveDate) ");
            sql.Append("		from Eligibility ");
            sql.Append("        where Eligibility.TPAId = DebitCardTransaction.TPAId ");
            sql.Append("        and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
            sql.Append("        and Eligibility.EIN = DebitCardTransaction.EIN ");
            sql.Append("        and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
            sql.Append("        and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate ");
            sql.Append("	) ");
            sql.Append("	and cc.ServiceFrom <= ( ");
            sql.Append("		select max(GracePeriodEndDate) ");
            sql.Append("	    from Eligibility ");
            sql.Append("        where Eligibility.TPAId = DebitCardTransaction.TPAId ");
            sql.Append("        and Eligibility.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
            sql.Append("        and Eligibility.EIN = DebitCardTransaction.EIN ");
            sql.Append("        and Eligibility.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
            sql.Append("        and Eligibility.GracePeriodEndDate >= DebitCardTransaction.TransactionDate ");
            sql.Append("	) ");
            sql.Append(") ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        
        public static SqlWithParameters GenSelectSqlForEmployeeClaimBalAmount(string tpaId, string reportRunDate)
        {
            // Benefit Term Date: for the scenario where different service lines (with different service dates) for a claim 
            // had crossed over on diff dates (hence diff records in consolidatedclaim table) and the employee 
            // has overlapping plans, and if the first service line was not in the overlapping period while the second was
            // then for the same claim there will be 2 different benefit effective date. In order to take one out of those 2 (or more),
            // we have used a max benefit term date. However this does not always guarantee max in the claim balance file because we pick
            // the first BenefitTermDate when we consolidate it at employee channel level as part of massaging
            // but using the max() in this query increases the probability of benefit term date being the max in claim balance file. 



            // TPA Employer ID: there can be 1 to many mapping between Carrier EmployerID (EIN) and TPA Employer ID (GroupId).
            //So we end up picking the TPA Employer ID associated with the max ID in Eligibility. 
            //For the scenario where this query may return diff GroupIds for diff Claims for the same employer, employee, channel combo,
            //during massaging we end up picking the first TPA Employer ID. However probability of this scenario is very low
            //since based on the data we have seen so far, we notice that PlanPeriods are the same for those employees with multiple TPA Employer IDs 
            //and so for a given max(benefittermdate), the TPA EmployerID is almost always going to same in this query result set.


            StringBuilder sql = new StringBuilder();

            sql.Append("select c.EIN, c.ParticipantSSN,max(e.GracePeriodEndDate) as GracePeriodEndDate,e.GroupId, ");
            sql.Append("c.CarrierId, c.ClaimNumber, c.Channel, sum(BalanceAmt) as BalanceAmt ");
            sql.Append("from ConsolidatedClaim c ");
            sql.Append("left join Eligibility e  ");
            sql.Append("on ( ");
            sql.Append("     e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            sql.Append("     and e.TPAId = c.TPAId ");
            sql.Append("     and e.EIN = c.EIN ");
            sql.Append("     and e.SubscriberSSN = c.ParticipantSSN ");
            sql.Append("     and e.BenefitEffectiveDate <= c.ServiceFrom ");
            sql.Append("     and e.GracePeriodEndDate >= c.ServiceFrom ");
            sql.Append("     and e.Id = ");
            sql.Append("     (  ");
            sql.Append("         select max(Id) ");
            sql.Append("         from Eligibility e2 ");
            sql.Append("         where e2.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            sql.Append("         and e2.TPAId = c.TPAId ");
            sql.Append("         and e2.EIN = c.EIN ");
            sql.Append("         and e2.SubscriberSSN = c.ParticipantSSN ");
            sql.Append("         and e2.BenefitEffectiveDate <= c.ServiceFrom ");
            sql.Append("         and e2.GracePeriodEndDate >= c.ServiceFrom ");
            sql.Append("      ) ");
            sql.Append("   ) ");
            sql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and c.Status in ('").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_TO_BE_MATCHED).Append("', '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_MATCHED).Append("') ");
            sql.Append("and c.BalanceAmt > 0 ");

            if (!String.IsNullOrEmpty(reportRunDate))
                sql.Append("and convert(varchar(10), c.LastUpdatedDate, 126)").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_DATE));
            else
                sql.Append("and convert(varchar(10), c.LastUpdatedDate, 126) ='").Append(String.Format("{0:yyyy-MM-dd}", DateTime.Today)).Append("' ");
            sql.Append("group by c.EIN, c.ParticipantSSN,  c.Channel, c.CarrierId, c.ClaimNumber,e.GroupId ");
            sql.Append("order by e.groupid, c.ParticipantSSN,  c.Channel, c.CarrierId, c.ClaimNumber ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            if (!String.IsNullOrEmpty(reportRunDate))
            {
                sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_DATE, reportRunDate, CXCDataAccess.Constants.DBTYPE_DATE));
            }
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForOldUnprocessedConsolidatedClaim(string tpaId, string daysAfterCoveragePeriod)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update ConsolidatedClaim set Status= '").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_OLD).Append("' , ");
            updateSql.Append("LastUpdatedDate = getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and not exists ");
            updateSql.Append("( ");
            updateSql.Append("    select 1 from Eligibility e ");
            updateSql.Append("    where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            updateSql.Append("    and e.TPAId = ConsolidatedClaim.TPAId ");
            updateSql.Append("    and e.EIN = ConsolidatedClaim.EIN ");
            updateSql.Append("    and e.SubscriberSSN = ConsolidatedClaim.ParticipantSSN ");
            updateSql.Append("    and e.BenefitEffectiveDate <= ConsolidatedClaim.ServiceFrom ");
            updateSql.Append("    and e.GracePeriodEndDate >= ConsolidatedClaim.ServiceFrom ");
            updateSql.Append("    and dateadd(day, @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS).Append(", GracePeriodEndDate) >= cast(getdate() as date) ");
            updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS, daysAfterCoveragePeriod, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateStatusSqlToResetXXOutConsolidatedClaimsByStatus(string tpaId, string status, int daysAfterCoveragePeriod)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update ConsolidatedClaim set Status = '").Append(status).Append("' , ");
            updateSql.Append("LastUpdatedDate = getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status =  'XX' + @").Append(ClaimConstants.SQL_PARAMETER_STATUS).Append(" ");
            updateSql.Append("and exists ");
                        updateSql.Append("( ");
                        updateSql.Append("  select 1 from Eligibility e ");
                        updateSql.Append("  where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                        updateSql.Append("  and e.TPAId = ConsolidatedClaim.TPAId ");
                        updateSql.Append("  and e.EIN = ConsolidatedClaim.EIN ");
                        updateSql.Append("  and e.SubscriberSSN = consolidatedClaim.ParticipantSSN ");
                        updateSql.Append("  and e.BenefitEffectiveDate <= consolidatedClaim.ServiceFrom ");
                        updateSql.Append("  and e.GracePeriodEndDate >= consolidatedClaim.ServiceFrom ");
                        updateSql.Append("  and dateadd(day, @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS).Append(", e.GracePeriodEndDate) >= cast(getdate() as date) ");
                        updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, status, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS, daysAfterCoveragePeriod, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateStatusSqlToResetXXOutTransactionsByStatus(string tpaId, string status, int daysAfterCoveragePeriod)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' , ");
            updateSql.Append("LastUpdatedDate = getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status =  'XX' + @").Append(ClaimConstants.SQL_PARAMETER_STATUS).Append(" ");
            updateSql.Append("and exists ");
                        updateSql.Append("( ");
                        updateSql.Append("  select 1 from Eligibility e ");
                        updateSql.Append("  where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                        updateSql.Append("  and e.TPAId = debitCardTransaction.TPAId ");
                        updateSql.Append("  and e.EIN = debitCardTransaction.EIN ");
                        updateSql.Append("  and e.SubscriberSSN = debitCardTransaction.ParticipantSSN ");
                        updateSql.Append("  and e.BenefitEffectiveDate <= debitCardTransaction.TransactionDate ");
                        updateSql.Append("  and e.GracePeriodEndDate >= debitCardTransaction.TransactionDate ");
                        updateSql.Append("  and  dateadd(day, @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS).Append(", e.GracePeriodEndDate) >= cast(getdate() as date)  ");
                        updateSql.Append(" ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, status, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS, daysAfterCoveragePeriod, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForOldUnprocessedTransaction(string tpaId, string daysAfterCoveragePeriod)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = '").Append(PayFlex_Constants.TRANSACTION_STATUS_OLD_TRANSACTION).Append("', ");
            updateSql.Append("LastUpdatedDate = getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status is null ");
            updateSql.Append("and not exists ");
                        updateSql.Append("( ");
                        updateSql.Append("    select 1 from eligibility e ");
                        updateSql.Append("    where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                        updateSql.Append("    and e.TPAId = DebitCardTransaction.TPAId ");
                        updateSql.Append("    and e.EIN = DebitCardTransaction.EIN ");
                        updateSql.Append("    and e.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                        updateSql.Append("    and e.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                        updateSql.Append("    and e.GracePeriodEndDate >= DebitCardTransaction.TransactionDate ");
                        updateSql.Append("    and dateadd(day, @").Append(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS).Append(", GracePeriodEndDate) >= cast(getdate() as date) ");
                        updateSql.Append(" ) ");
           

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_NO_OF_DAYS, daysAfterCoveragePeriod, CXCDataAccess.Constants.DBTYPE_SMALL_INT));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlToXXOutConsolidatedClaimsByStatus(string tpaId, string status)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update ConsolidatedClaim set Status = 'XX").Append(status).Append("', ");
            updateSql.Append("LastUpdatedDate = getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS));
            updateSql.Append("and BalanceAmt > 0 ");
            updateSql.Append("and not exists ");
                            updateSql.Append("( ");
                            updateSql.Append("    select 1 from Eligibility e ");
                            updateSql.Append("    where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                            updateSql.Append("    and e.TPAId = ConsolidatedClaim.TPAId ");
                            updateSql.Append("    and e.EIN = ConsolidatedClaim.EIN ");
                            updateSql.Append("    and e.SubscriberSSN = ConsolidatedClaim.ParticipantSSN ");
                            updateSql.Append("    and e.BenefitEffectiveDate <= ConsolidatedClaim.ServiceFrom ");
                            updateSql.Append("    and e.GracePeriodEndDate >= ConsolidatedClaim.ServiceFrom ");
                            updateSql.Append(" ) ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, status, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlToXXOutTransactionsByStatus(string tpaId, string status)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update DebitCardTransaction set Status = 'XX").Append(status).Append("', ");
            updateSql.Append("LastUpdatedDate = getdate() ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Status").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_STATUS));
            updateSql.Append("and not exists ");
                            updateSql.Append("( ");
                            updateSql.Append("    select 1 from Eligibility e ");
                            updateSql.Append("    where e.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
                            updateSql.Append("    and e.TPAId = DebitCardTransaction.TPAId ");
                            updateSql.Append("    and e.EIN = DebitCardTransaction.EIN ");
                            updateSql.Append("    and e.SubscriberSSN = DebitCardTransaction.ParticipantSSN ");
                            updateSql.Append("    and e.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate ");
                            updateSql.Append("    and e.GracePeriodEndDate >= DebitCardTransaction.TransactionDate ");
                            updateSql.Append(" ) ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_STATUS, status, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;


        }


        public static SqlWithParameters GenUpdateEmployerSqlForChannelOnlyFilter(string tpaId, IList<string> eins)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Eligibility set ");
            updateSql.Append("PlanType = '").Append(PayFlex_Constants.ELIGIBILITY_PLAN_TYPE_CHANNEL_SPECIFIC).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            updateSql.Append("and GroupId").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_EIN));



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_EIN, eins, CXCDataAccess.Constants.DBTYPE_STRING, true));
            return sqlWithParameters;
        }
        

        public static SqlWithParameters GenResetEmployerSqlForChannelOnlyFilter(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append("update Eligibility set PlanType = null ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");


            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public new static SqlWithParameters GenUpdateIsLatestSqlForMetricData(string tpaId)
        {
             StringBuilder updateSql = new StringBuilder();
             updateSql.Append("update Metric set IsLatest = 0 ");
             updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));


             SqlWithParameters sqlWithParameters = new SqlWithParameters();
             sqlWithParameters.Sql = updateSql.ToString();
             sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
             return sqlWithParameters;
        }
        

        public new static SqlWithParameters GenSelectSqlForMetricData(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_CLAIMS).Append("' Name, count(*) Value, year(ServiceFrom) Year ");
            sql.Append("from Claim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(ServiceFrom) in ( year(getDate()), year(getDate())-1) ");
            sql.Append("group by year(ServiceFrom), TPAId ");


            sql.Append("union ");


            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_PARTICIPANTS).Append("' Name, count(distinct(SubscriberSSN)) Value, year(getDate()) Year ");
            sql.Append("from Eligibility ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("group by TPAId ");


            sql.Append("union ");


            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_TRANSACTIONS).Append("' Name, count(*) Value,  year(TransactionDate)Year ");
            sql.Append("from DebitcardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(TransactionDate) in (year(getDate()), year(getDate())-1) ");
            sql.Append("group by year(TransactionDate), TPAId ");


            sql.Append("union ");


            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_TRANSACTIONS_WITH_NO_CLAIMS).Append("' Name, count(*) Value, year(TransactionDate) Year ");
            sql.Append("from DebitcardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(TransactionDate) in (year(getDate()), year(getDate())-1) ");
            sql.Append("and Status in  ('").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append("', '").Append(PayFlex_Constants.TRANSACTION_STATUS_X_NO_CLAIMS_TO_MATCH).Append("') ");
            sql.Append("group by year(TransactionDate), TPAId ");


            sql.Append("union ");


            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_SUBSTANTIATED_TRANSACTIONS).Append("' Name, count(*) AS Value, year(TransactionDate) Year ");
            sql.Append("from DebitcardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(TransactionDate) in (year(getDate()), year(getDate())-1) ");
            sql.Append("and Status").Append(GetInClauseForSubstantiatedTransactions());
            sql.Append("group by YEAR(TransactionDate), TPAId ");


            sql.Append("union ");


            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_FILTERED_TRANSACTIONS).Append("' Name, count(*) Value, year(TransactionDate) Year ");
            sql.Append("from DebitcardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(TransactionDate) in  (year(getDate()), year(getDate())-1) ");
            sql.Append("and Status in ");
                            sql.Append("( ");
                            sql.Append("select Name ");
                            sql.Append("from Flag ");
                            sql.Append("where Type = '").Append(CoreConstants.FLAG_TYPE_FILTERED).Append("' ");
                            sql.Append("and AppliesTo = '").Append(CoreConstants.FLAG_APPLIES_TO_TRANSACTION).Append("' ");
                            sql.Append(") ");
            sql.Append("group by year(TransactionDate), TPAId ");


            sql.Append("union ");


            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_TPA_EMPLOYERS).Append("' Name, count(distinct(GroupId)) Value, year(getDate()) Year ");
            sql.Append("from Eligibility ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("group by TPAId ");



            sql.Append("union ");


            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_CARRIER_EMPLOYERS).Append("' Name, count(distinct(EIN)) Value, year(getDate()) Year ");
            sql.Append("from Eligibility ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("group by TPAId ");



            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForTotalAmountForClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_CLAIM_AMOUNT).Append("' Name, (sum(CoPay) + sum(CoIns) + sum(Deductible) + sum(OtherPR)) Value, year(ServiceFrom) Year ");
            sql.Append("from ConsolidatedClaim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(ServiceFrom) in ( year(getDate()), year(getDate())-1) ");
            sql.Append("group by year(ServiceFrom), TPAId ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForTotalAmountForValidClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_VALID_CLAIM_AMOUNT).Append("' Name, (sum(CoPay) + sum(CoIns) + sum(Deductible) + sum(OtherPR)) Value, year(ServiceFrom) Year ");
            sql.Append("from ConsolidatedClaim ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(ServiceFrom) in ( year(getDate()), year(getDate())-1) ");
            sql.Append("and Status in ");
            sql.Append("( ");
            sql.Append("select Name ");
            sql.Append("from Flag ");
            sql.Append("where Type in ('").Append(CoreConstants.FLAG_TYPE_COMPLETE).Append("', '").Append(CoreConstants.FLAG_TYPE_PENDING).Append("') ");
            sql.Append("and AppliesTo = '").Append(CoreConstants.FLAG_APPLIES_TO_CONSOLIDATED_CLAIM).Append("' ");
            sql.Append(") ");
            sql.Append("group by year(ServiceFrom), TPAId ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForTotalAmountForTransactions(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_TRANSACTION_AMOUNT).Append("' Name, sum(Amt) Value, year(TransactionDate) Year ");
            sql.Append("from DebitcardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(TransactionDate) in (year(getDate()), year(getDate())-1) ");
            sql.Append("group by year(TransactionDate), TPAId ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForTotalAmountForFilteredTransactions(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_FILTERED_TRANSACTION_AMOUNT).Append("' Name, sum(Amt) Value, year(TransactionDate) Year ");
            sql.Append("from DebitcardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(TransactionDate) in  (year(getDate()), year(getDate())-1) ");
            sql.Append("and Status in ");
            sql.Append("( ");
            sql.Append("select Name ");
            sql.Append("from Flag ");
            sql.Append("where Type = '").Append(CoreConstants.FLAG_TYPE_FILTERED).Append("' ");
            sql.Append("and AppliesTo = '").Append(CoreConstants.FLAG_APPLIES_TO_TRANSACTION).Append("' ");
            sql.Append(") ");
            sql.Append("group by year(TransactionDate), TPAId ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForTotalAmountForTransactionsWithNoClaims(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_TRANSACTIONS_WITH_NO_CLAIMS_AMOUNT).Append("' Name, sum(Amt) Value, year(TransactionDate) Year ");
            sql.Append("from DebitcardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(TransactionDate) in (year(getDate()), year(getDate())-1) ");
            sql.Append("and Status in  ('").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append("', '").Append(PayFlex_Constants.TRANSACTION_STATUS_X_NO_CLAIMS_TO_MATCH).Append("') ");
            sql.Append("group by year(TransactionDate), TPAId ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForTotalAmountForSubstantiatedTransactions(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_SUBSTANTIATED_TRANSACTIONS_AMOUNT).Append("' Name, sum(Amt) AS Value, year(TransactionDate) Year ");
            sql.Append("from DebitcardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(TransactionDate) in (year(getDate()), year(getDate())-1) ");
            sql.Append("and Status").Append(GetInClauseForSubstantiatedTransactions());
            sql.Append("group by YEAR(TransactionDate), TPAId ");

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenSelectSqlForTotalAmountForTransactionsYetToBeSubstantiated(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select '").Append(CoreConstants.METRIC_NAME_TOTAL_YET_TO_BE_SUBSTANTIATED_TRANSACTIONS_AMOUNT).Append("' Name, sum(Amt) Value, year(TransactionDate) Year ");
            sql.Append("from DebitcardTransaction ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and year(TransactionDate) in (year(getDate()), year(getDate())-1) ");
            sql.Append("and Status in  ('").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append("', '").Append(PayFlex_Constants.TRANSACTION_STATUS_X_COULD_NOT_MATCH).Append("', '").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("') ");
            sql.Append("group by year(TransactionDate), TPAId "); 

            SqlWithParameters sqlWithParameters = new SqlWithParameters();
            sqlWithParameters.Sql = sql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

#pragma warning disable 1692   // disable the ‘Invalid Number’ warning
#pragma warning disable S1172 // Unused method parameters should be removed
#pragma warning disable IDE0060 // Remove unused parameter
        private static string GetParameterizedInClauseForManualConsolidatedClaims(string tpaId)
#pragma warning restore IDE0060 // Remove unused parameter
#pragma warning restore S1172 // Unused method parameters should be removed
#pragma warning restore 1692   // disable the ‘Invalid Number’ warning
        {
            StringBuilder sql = new StringBuilder(" in ( select distinct Name from Flag ");
            sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            sql.Append("and AppliesTo = 'ConsolidatedClaim' ");
            sql.Append("and Type = 'Manual' ");

            sql.Append("union ");

            sql.Append("select distinct Name from Flag ");
            sql.Append("where TPAId ='CXC' ");
            sql.Append("and AppliesTo = 'ConsolidatedClaim' ");
            sql.Append("and Type = 'Manual' ");
            sql.Append("and Name not in ( ");
                                sql.Append("select distinct Name from Flag ");
                                sql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                                sql.Append("and AppliesTo = 'ConsolidatedClaim' ");
                                sql.Append("and Type != 'Manual' ");
                                sql.Append(") ) ");
            return sql.ToString();

        }


        private static string GetInClauseForIneligibleConsolidatedClaims()
        {
            StringBuilder sql = new StringBuilder(" in ( ");
            sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_INVALID_GROUP).Append("', ");
            sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_NOT_ELIGIBLE_FOR_MATCHING).Append("' ");
            sql.Append(") ");

            return sql.ToString();
        }


        private static string GetInClauseForNonFlaggedConsolidatedClaims()
        {
       
            StringBuilder sql = new StringBuilder(" in ( "); 
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_XX_MATCHED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_XX_TO_BE_MATCHED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_MATCHED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_TO_BE_MATCHED).Append("' ");
                                sql.Append(") "); 

            return sql.ToString();
        }


        private static string GetInClauseForUnmatchedConsolidatedClaims()
        {
          
            StringBuilder sql = new StringBuilder(" in ( ");
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_TO_BE_MATCHED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_XX_TO_BE_MATCHED).Append("' ");
                                sql.Append(") "); 


            

            return sql.ToString();
        }


        private static string GetInClauseForMatchedConsolidatedClaims()
        {
             
            StringBuilder sql = new StringBuilder(" in ( ");
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_MATCHED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_XX_MATCHED).Append("' ");
                                sql.Append(") "); 

            return sql.ToString();
        }


        private static string GetInClauseForIneligibleTransactions()
        {

            StringBuilder sql = new StringBuilder(" in ( ");
            sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_INVALID_GROUP).Append("', ");
            sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_NOT_ELIGIBLE_FOR_SUBSTANTIATION).Append("' ");
            sql.Append(") ");

            return sql.ToString();
        }


        private static string GetInClauseForNonFlaggedTransactions()
        {
            StringBuilder sql = new StringBuilder(" in ( ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_XX_COULD_NOT_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_XX_NO_CLAIMS_TO_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_X_COULD_NOT_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_X_NO_CLAIMS_TO_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_X_CXC_SUBSTANTIATED).Append("' ");
                               sql.Append(") "); 


            return sql.ToString();
        }
        

        private static string GetInClauseForUnsubstantiatedTransactions()
        {
            StringBuilder sql = new StringBuilder(" in ( ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_COULD_NOT_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_NO_CLAIMS_TO_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_XX_COULD_NOT_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_XX_NO_CLAIMS_TO_MATCH).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_TO_BE_SUBSTANTIATED).Append("' ");
                                sql.Append(") "); 

            return sql.ToString();
        }


        private static string GetInClauseForPlanEndedConsolidatedClaims()
        {

            StringBuilder sql = new StringBuilder(" in ( ");
            sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_MATCHED).Append("', ");
            sql.Append("'").Append(PayFlex_Constants.CONSOLIDATED_CLAIM_STATUS_X_TO_BE_MATCHED).Append("' ");
            sql.Append(") ");

            return sql.ToString();
        }


        private static string GetInClauseForPlanEndedTransaction()
        {

            StringBuilder sql = new StringBuilder(" in ( ");
            sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_X_COULD_NOT_MATCH).Append("', ");
            sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_X_NO_CLAIMS_TO_MATCH).Append("', ");
            sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_X_CXC_SUBSTANTIATED).Append("' ");
            sql.Append(") ");

            return sql.ToString();
        }


        private static string GetInClauseForSubstantiatedTransactions()
        {

            StringBuilder sql = new StringBuilder(" in ( ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_CXC_SUBSTANTIATED).Append("', ");
                                sql.Append("'").Append(PayFlex_Constants.TRANSACTION_STATUS_X_CXC_SUBSTANTIATED).Append("' ");
                                sql.Append(") ");

            return sql.ToString();
        }

    }
}

