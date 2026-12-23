using CXC.PayFlex;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;
using System.Text;

namespace CXC.HQYV5.Utility
{
    public class HQYV5_SQLSource : CXC.HQY.Utility.HQY_SQLSource
    {

        #region maintain Eligibility
        //public static SqlWithParameters GetDeleteSqlForExistingEligibility(string tpaId, IList<String> participantIds)
        //{
        //    StringBuilder deleteSql = new ();
        //    deleteSql.Append("delete from Eligibility ");
        //    deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        //    deleteSql.Append("and FilterType = 'Substantiation' ");
        //    deleteSql.Append("and SubscriberSSN").Append(GetParameterizedInClause(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN));

        //    SqlWithParameters sqlWithParameters = new();
        //    sqlWithParameters.Sql = deleteSql.ToString();
        //    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        //    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_PARTICIPANT_SSN, participantIds, CXCDataAccess.Constants.DBTYPE_STRING, true));
        //    return sqlWithParameters;
        //}


        public static SqlWithParameters GetDeleteSqlToDeleteCXCGeneratedEligibilityForPreviousErrorRun(string tpaId)
        {

            StringBuilder deleteSql = new ();

            deleteSql.Append("delete from Eligibility ");
            deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            deleteSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            deleteSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_CXC_GENERATED).Append("'  "); 
          

            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = deleteSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetSelectSqlForFromFeedEligibilityData(string tpaId) 
        { 
      
            StringBuilder selectSql = new ();
            selectSql.Append("select Id, TPAId, EIN, CoverageType, SubscriberId, SubscriberSSN, GroupId, XOFileName, UserDefined1, FilterType ");
            selectSql.Append("SubscriberSSN, PlanStartDate, PlanEndDate,  ");
            selectSql.Append("BenefitEffectiveDate, BenefitTermDate, GracePeriodEndDate, OrgGracePeriodEndDate, RunoutDate, ");
            selectSql.Append("IsStatic, FilterType, ");
            //selectSql.Append("cast(UserDefined2 as date) UserDefined2, cast(UserDefined3 as date) UserDefined3 ");
            selectSql.Append("UserDefined2, UserDefined3, UserDefined7 ");
            selectSql.Append("from Eligibility ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            selectSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_FROM_FEED).Append("'  ");  
            selectSql.Append("order by Id  ");


            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        //public static SqlWithParameters GetUpdateSqlToSetLatestEligibilityToOld(string tpaId)
        //{

        //    StringBuilder updateSql = new ();

        //    updateSql.Append("update Eligibility ");
        //    updateSql.Append("set StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_OLD).Append("' "); //note: we dont want to update the lastupdateddate
        //    updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        //    updateSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
        //    updateSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); 



        //    SqlWithParameters sqlWithParameters = new ();
        //    sqlWithParameters.Sql = updateSql.ToString();
        //    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        //    return sqlWithParameters;

        //}


        public static SqlWithParameters GetUpdateSqlToSetCXCGeneatedEligibilityToLatest(string tpaId)
        {

            StringBuilder updateSql = new ();

            updateSql.Append("update Eligibility ");
            updateSql.Append("set StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("' "); //note: we dont want to update the lastupdateddate
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            updateSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_CXC_GENERATED).Append("'  "); 



            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetDeleteSqlToDeleteFromFeedEligibility(string tpaId)
        {

            StringBuilder deleteSql = new ();

            deleteSql.Append("delete from Eligibility ");
            deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            deleteSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            deleteSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_FROM_FEED).Append("'  "); 



            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = deleteSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        //public static SqlWithParameters GetDeleteSqlToDeleteOldEligibilityForWhichThereIsLatest(string tpaId)
        //{

        //    StringBuilder deleteSql = new ();

        //    deleteSql.Append("delete from Eligibility ");
        //    deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        //    deleteSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
        //    deleteSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_OLD).Append("'  "); 
        //    deleteSql.Append("and exists (select 1 from Eligibility e2  ");
        //                    deleteSql.Append("where e2.TPAId = Eligibility.TPAId ");
        //                    deleteSql.Append("and e2.FilterType = Eligibility.FilterType ");
        //                    deleteSql.Append("and e2.EIN = Eligibility.EIN ");
        //                    deleteSql.Append("and e2.SubscriberSSN = Eligibility.SubscriberSSN ");
        //                    deleteSql.Append("and e2.BenefitEffectiveDate = Eligibility.BenefitEffectiveDate ");
        //                    deleteSql.Append("and e2.StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("' ");
        //    deleteSql.Append(") "); 
 

        //     SqlWithParameters sqlWithParameters = new ();
        //    sqlWithParameters.Sql = deleteSql.ToString();
        //    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        //    return sqlWithParameters;

        //}


        //public static SqlWithParameters GetUpdateSqlToResetOldEligibilityToLatest(string tpaId)
        //{

        //    StringBuilder updateSql = new ();

        //    updateSql.Append("update Eligibility ");
        //    updateSql.Append("set StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("' "); //note: we dont want to update the lastupdateddate
        //    updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        //    updateSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
        //    updateSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_OLD).Append("' "); 



        //    SqlWithParameters sqlWithParameters = new ();
        //    sqlWithParameters.Sql = updateSql.ToString();
        //    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        //    return sqlWithParameters;

        //}


        //public static SqlWithParameters GetDeleteSqlToDeleteDuplicateLatestEligibility(string tpaId)
        //{

        //    StringBuilder deleteSql = new ();

        //    deleteSql.Append("delete from Eligibility ");
        //    deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        //    deleteSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
        //    deleteSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); 
        //    deleteSql.Append("and Id in (select Id from Eligibility e2  ");
        //                deleteSql.Append("where e2.TPAId = Eligibility.TPAId ");
        //                deleteSql.Append("and e2.FilterType = Eligibility.FilterType ");
        //                deleteSql.Append("and e2.StatusIndicator = Eligibility.StatusIndicator  ");
        //                //deleteSql.Append("and e2.StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); 
        //                deleteSql.Append("and e2.EIN = Eligibility.EIN ");
        //                deleteSql.Append("and e2.SubscriberSSN= Eligibility.SubscriberSSN ");
        //                deleteSql.Append("and e2.BenefitEffectiveDate = Eligibility.BenefitEffectiveDate  ");
        //                deleteSql.Append("and e2.GracePeriodEndDate <= Eligibility.GracePeriodEndDate ");
        //    deleteSql.Append(") ");
        //    //deleteSql.Append("and Id < (select max(Id) from Eligibility  e3 ");
        //    deleteSql.Append("and cast(UserDefined5 as int) < (select max(cast(UserDefined5 as int)) from Eligibility e3 ");
        //                                        deleteSql.Append("where e3.TPAId = Eligibility.TPAId ");
        //                                                deleteSql.Append("and e3.FilterType = Eligibility.FilterType ");
        //                                                deleteSql.Append("and e3.StatusIndicator = Eligibility.StatusIndicator  ");
        //                                                //deleteSql.Append("and e3.StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); 
        //                                                deleteSql.Append("and e3.EIN = Eligibility.EIN ");
        //                                                deleteSql.Append("and e3.SubscriberSSN= Eligibility.SubscriberSSN ");
        //                                                deleteSql.Append("and e3.BenefitEffectiveDate = Eligibility.BenefitEffectiveDate  ");
        //                                                deleteSql.Append("and e3.GracePeriodEndDate <= Eligibility.GracePeriodEndDate ");
        //                                        deleteSql.Append(") ");


        //    SqlWithParameters sqlWithParameters = new ();
        //    sqlWithParameters.Sql = deleteSql.ToString();
        //    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        //    return sqlWithParameters;

        //}


        public static SqlWithParameters GetDeleteSqlToDeleteFromFeedTrueDuplicates(string tpaId)
        {
            //OCS, OCE and OGP and MemberAcountId among FROMFEED records will be considered
            StringBuilder deleteSql = new();

            deleteSql.Append("delete from Eligibility ");
            deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            deleteSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            deleteSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_FROM_FEED).Append("'  ");
            deleteSql.Append("and Id in (select Id from Eligibility e2  ");
                        deleteSql.Append("where e2.TPAId = Eligibility.TPAId ");
                        deleteSql.Append("and e2.FilterType = Eligibility.FilterType ");
                        deleteSql.Append("and e2.StatusIndicator = Eligibility.StatusIndicator ");
                        deleteSql.Append("and e2.EIN = Eligibility.EIN ");
                        deleteSql.Append("and e2.SubscriberSSN = Eligibility.SubscriberSSN ");
                        deleteSql.Append("and e2.UserDefined2 = Eligibility.UserDefined2 ");
                        deleteSql.Append("and isnull(e2.UserDefined3, '') = isnull(Eligibility.UserDefined3, '') ");
                        deleteSql.Append("and isnull(e2.OrgGracePeriodEndDate, '') = isnull(Eligibility.OrgGracePeriodEndDate, '') ");
                        deleteSql.Append("and e2.UserDefined1 = Eligibility.UserDefined1 "); //member acount id
            deleteSql.Append(") ");
            deleteSql.Append("and Id < (select max(Id) from Eligibility e3 ");
                                                deleteSql.Append("where e3.TPAId = Eligibility.TPAId ");
                                                deleteSql.Append("and e3.FilterType = Eligibility.FilterType ");
                                                deleteSql.Append("and e3.StatusIndicator = Eligibility.StatusIndicator ");
                                                deleteSql.Append("and e3.EIN = Eligibility.EIN ");
                                                deleteSql.Append("and e3.SubscriberSSN = Eligibility.SubscriberSSN ");
                                                deleteSql.Append("and e3.UserDefined2 = Eligibility.UserDefined2 ");
                                                deleteSql.Append("and isnull(e3.UserDefined3, '') = isnull(Eligibility.UserDefined3, '') ");
                                                deleteSql.Append("and isnull(e3.OrgGracePeriodEndDate, '') = isnull(Eligibility.OrgGracePeriodEndDate, '') ");
                                                deleteSql.Append("and e3.UserDefined1 = Eligibility.UserDefined1 "); //member acount id
            deleteSql.Append(") ");


            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = deleteSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetDeleteSqlToDeleteFromFeedDuplicates(string tpaId)
        {
            //MemberAcountId among FROMFEED records will be considered
            StringBuilder deleteSql = new();

            deleteSql.Append("delete from Eligibility ");
            deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            deleteSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            deleteSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_FROM_FEED).Append("'  ");
            deleteSql.Append("and Id in (select Id from Eligibility e2  ");
                        deleteSql.Append("where e2.TPAId = Eligibility.TPAId ");
                        deleteSql.Append("and e2.FilterType = Eligibility.FilterType ");
                        deleteSql.Append("and e2.StatusIndicator = Eligibility.StatusIndicator ");
                        deleteSql.Append("and e2.EIN = Eligibility.EIN ");
                        deleteSql.Append("and e2.SubscriberSSN = Eligibility.SubscriberSSN ");
                        deleteSql.Append("and e2.UserDefined1 = Eligibility.UserDefined1 "); //member acount id
            deleteSql.Append(") ");
            deleteSql.Append("and Id < (select max(Id) from Eligibility e3 ");
                            deleteSql.Append("where e3.TPAId = Eligibility.TPAId ");
                            deleteSql.Append("and e3.FilterType = Eligibility.FilterType ");
                            deleteSql.Append("and e3.StatusIndicator = Eligibility.StatusIndicator ");
                            deleteSql.Append("and e3.EIN = Eligibility.EIN ");
                            deleteSql.Append("and e3.SubscriberSSN = Eligibility.SubscriberSSN ");
                            deleteSql.Append("and e3.UserDefined1 = Eligibility.UserDefined1 "); //member acount id
            deleteSql.Append(") ");


            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = deleteSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetDeleteSqlToDeleteTrueDuplicatesAmongLatest(string tpaId)
        {
            //OCS, OCE and OGP, CXC detrmined CS, CXC determined GP and MemberAcountId among LATEST records will be considered
            //note: this will consider the existing CXC determined as well as the CXC determined from the newly crossed over ones
            //note: UserDefined5 is used instead of Id because the order of insert of LATEST records is not guaranteed
            //note: this method will not have any effect on participants with terminated CURRENT coverage since the GracePeriodEndDate will be different and so there will not be any true duplicates among CURRENT ones
            //note: for prior coverages for participants with terminated CURRENT coverage, there may a true duplicate of the CURRENT termination date falls within the GP of PRIOR coverage of the full coverage


            StringBuilder deleteSql = new();

            deleteSql.Append("delete from Eligibility ");
            deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            deleteSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            deleteSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); 
            deleteSql.Append("and Id in (select Id from Eligibility e2  ");
                        deleteSql.Append("where e2.TPAId = Eligibility.TPAId ");
                        deleteSql.Append("and e2.FilterType = Eligibility.FilterType ");
                        deleteSql.Append("and e2.StatusIndicator = Eligibility.StatusIndicator ");
                        deleteSql.Append("and e2.EIN = Eligibility.EIN ");
                        deleteSql.Append("and e2.SubscriberSSN = Eligibility.SubscriberSSN ");
                        deleteSql.Append("and e2.BenefitEffectiveDate = Eligibility.BenefitEffectiveDate ");
                        deleteSql.Append("and e2.GracePeriodEndDate = Eligibility.GracePeriodEndDate ");
                        deleteSql.Append("and e2.UserDefined2 = Eligibility.UserDefined2 ");
                        deleteSql.Append("and isnull(e2.UserDefined3, '') = isnull(Eligibility.UserDefined3, '') ");
                        deleteSql.Append("and isnull(e2.OrgGracePeriodEndDate, '') = isnull(Eligibility.OrgGracePeriodEndDate, '') ");
                        deleteSql.Append("and e2.UserDefined1 = Eligibility.UserDefined1 "); //member acount id
            deleteSql.Append(") ");
            deleteSql.Append("and cast(UserDefined5 as int) < (select max(cast(UserDefined5 as int)) from Eligibility e3 ");
                                                deleteSql.Append("where e3.TPAId = Eligibility.TPAId ");
                                                deleteSql.Append("and e3.FilterType = Eligibility.FilterType ");
                                                deleteSql.Append("and e3.StatusIndicator = Eligibility.StatusIndicator ");
                                                deleteSql.Append("and e3.EIN = Eligibility.EIN ");
                                                deleteSql.Append("and e3.SubscriberSSN = Eligibility.SubscriberSSN ");
                                                deleteSql.Append("and e3.BenefitEffectiveDate = Eligibility.BenefitEffectiveDate ");
                                                deleteSql.Append("and e3.GracePeriodEndDate = Eligibility.GracePeriodEndDate ");
                                                deleteSql.Append("and e3.UserDefined2 = Eligibility.UserDefined2 ");
                                                deleteSql.Append("and isnull(e3.UserDefined3, '') = isnull(Eligibility.UserDefined3, '') ");
                                                deleteSql.Append("and isnull(e3.OrgGracePeriodEndDate, '') = isnull(Eligibility.OrgGracePeriodEndDate, '') ");
                                                deleteSql.Append("and e3.UserDefined1 = Eligibility.UserDefined1 ");  //member acount id
            deleteSql.Append(") ");


            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = deleteSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetDeleteSqlToDeleteDuplicatesAmongLatest(string tpaId)
        {
            //MemberAcountId among LATEST records will be considered
            //note: this will consider the existing CXC determined as well as the CXC determined from the newly crossed over ones
            //note: UserDefined5 is used instead of Id because the order of insert of LATEST records is not guaranteed
            
            StringBuilder deleteSql = new();

            deleteSql.Append("delete from Eligibility ");
            deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            deleteSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            deleteSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  ");
            deleteSql.Append("and Id in (select Id from Eligibility e2  ");
                        deleteSql.Append("where e2.TPAId = Eligibility.TPAId ");
                        deleteSql.Append("and e2.FilterType = Eligibility.FilterType ");
                        deleteSql.Append("and e2.StatusIndicator = Eligibility.StatusIndicator ");
                        deleteSql.Append("and e2.EIN = Eligibility.EIN ");
                        deleteSql.Append("and e2.SubscriberSSN = Eligibility.SubscriberSSN ");
                        //deleteSql.Append("and e2.UserDefined2 = Eligibility.UserDefined2 "); //OCS
                        deleteSql.Append("and e2.UserDefined1 = Eligibility.UserDefined1 "); //member acount id
            deleteSql.Append(") ");
            deleteSql.Append("and cast(UserDefined5 as int) < (select max(cast(UserDefined5 as int)) from Eligibility e3 ");
                                                deleteSql.Append("where e3.TPAId = Eligibility.TPAId ");
                                                deleteSql.Append("and e3.FilterType = Eligibility.FilterType ");
                                                deleteSql.Append("and e3.StatusIndicator = Eligibility.StatusIndicator ");
                                                deleteSql.Append("and e3.EIN = Eligibility.EIN ");
                                                deleteSql.Append("and e3.SubscriberSSN = Eligibility.SubscriberSSN ");
                                                //deleteSql.Append("and e3.UserDefined2 = Eligibility.UserDefined2 "); //OCS
                                                deleteSql.Append("and e3.UserDefined1 = Eligibility.UserDefined1 ");  //member acount id
                                                deleteSql.Append(") ");


            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = deleteSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        public static SqlWithParameters GetDeleteSqlToDeleteFullCoverageForTerminatedCoverages(string tpaId)
        {
            //for participants with terminated CURRENT coverage, this will delete the full CURRENT coveragee (if any) for the same OCS and CCS
            //for participants with terminated PRIOR coverage, this will delete the full PRIOR coveragee (if any) for the same OCS and CCS
  

            StringBuilder deleteSql = new();

            deleteSql.Append("delete e1 from Eligibility e1 ");
            deleteSql.Append("where e1.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            deleteSql.Append("and e1.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
            deleteSql.Append("and e1.StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); //LATEST
            //deleteSql.Append("and e1.UserDefined4 = '").Append(HQYV5_Constants.ELIGIBILITY_RECORD_TYPE_CURRENT).Append("'  ");  //CURRENT
            deleteSql.Append("and ( "); //not terminated
                    deleteSql.Append("e1.UserDefined3 is null ");
                    deleteSql.Append("or (datepart(month, e1.UserDefined3) = 12  and datepart(day, e1.UserDefined3) = 31) ");
                    deleteSql.Append("or (datepart(month, e1.UserDefined3) = 3 and datepart(day, e1.UserDefined3) = 15) ");
            deleteSql.Append(") ");

            deleteSql.Append("and exists (select 1 from Eligibility e2  "); //but has a terminated coverage for the same member acount id and OCS and same userdefined4(prior-cur)
            deleteSql.Append("where e2.TPAId = e1.TPAId ");
                            deleteSql.Append("and e2.FilterType = e1.FilterType ");
                            deleteSql.Append("and e2.StatusIndicator = e1.StatusIndicator ");  //LATEST
                            deleteSql.Append("and e2.UserDefined4 = e1.UserDefined4 ");
                            deleteSql.Append("and e2.EIN = e1.EIN ");
                            deleteSql.Append("and e2.SubscriberSSN = e1.SubscriberSSN ");
                            deleteSql.Append("and e2.UserDefined1 = e1.UserDefined1 "); //member acount id
                            deleteSql.Append("and e2.UserDefined2 = e1.UserDefined2 "); //OCS
                            deleteSql.Append("and not (");
                                deleteSql.Append("e2.UserDefined3 is null ");
                                deleteSql.Append("or (datepart(month, e2.UserDefined3) = 12  and datepart(day, e2.UserDefined3) = 31) ");
                                deleteSql.Append("or (datepart(month, e2.UserDefined3) = 3 and datepart(day, e2.UserDefined3) = 15) ");
                            deleteSql.Append(") ");
                            deleteSql.Append("and e2.BenefitEffectiveDate = e1.BenefitEffectiveDate ");  //added just for additional confirmation
            deleteSql.Append(") ");



            //deleteSql.Append("and Id in (select Id from Eligibility e2  ");
            //deleteSql.Append("where e2.TPAId = Eligibility.TPAId ");
            //deleteSql.Append("and e2.FilterType = Eligibility.FilterType ");
            //deleteSql.Append("and e2.StatusIndicator = Eligibility.StatusIndicator ");
            //deleteSql.Append(") ");


            //deleteSql.Append("and id  (select 1 from Eligibility e3  ");
            //deleteSql.Append("where e3.TPAId = e2.TPAId ");
            //deleteSql.Append("and e3.FilterType = e2.FilterType ");
            //deleteSql.Append("and e3.StatusIndicator = e2.StatusIndicator ");  //LATEST
            //deleteSql.Append("and e3.UserDefined4 = e2.UserDefined4 ");
            //deleteSql.Append("and e3.EIN = e2 .EIN ");
            //deleteSql.Append("and e3.SubscriberSSN = e2.SubscriberSSN ");
            //deleteSql.Append("and e3.UserDefined2 = e2.UserDefined2 "); //where original cov start is the same
            //deleteSql.Append("and not (");
            //deleteSql.Append("e3.UserDefined3 is null ");
            //deleteSql.Append("or (datepart(month,e3.UserDefined3) = 12  and datepart(day,e3.UserDefined3) = 31) ");
            //deleteSql.Append("or (datepart(month,e32.UserDefined3) = 3 and datepart(day,e3.UserDefined3) = 15) ");
            //deleteSql.Append(") ");


            //deleteSql.Append("and cast(UserDefined5 as int) < (select max(cast(UserDefined5 as int)) from Eligibility e2 ");
            //                                    deleteSql.Append("where e2.TPAId = Eligibility.TPAId ");
            //                                    deleteSql.Append("and e2.FilterType = Eligibility.FilterType ");
            //                                    deleteSql.Append("and e2.StatusIndicator = Eligibility.StatusIndicator "); //LATEST
            //                                    deleteSql.Append("and exists in (select 1 from Eligibility e3  ");
            //                                                    deleteSql.Append("where e3.TPAId = e2.TPAId ");
            //                                                    deleteSql.Append("and e3.FilterType = e2.FilterType ");
            //                                                    deleteSql.Append("and e3.StatusIndicator = e2.StatusIndicator ");  //LATEST
            //                                                    deleteSql.Append("and e3.UserDefined4 = e2.UserDefined4 ");
            //                                                    deleteSql.Append("and e3.EIN = e2 .EIN ");
            //                                                    deleteSql.Append("and e3.SubscriberSSN = e2.SubscriberSSN ");
            //                                                    deleteSql.Append("and e3.UserDefined2 = e2.UserDefined2 "); //where original cov start is the same
            //                                                    deleteSql.Append("and not (");
            //                                                            deleteSql.Append("e3.UserDefined3 is null ");
            //                                                            deleteSql.Append("or (datepart(month,e3.UserDefined3) = 12  and datepart(day,e3.UserDefined3) = 31) ");
            //                                                            deleteSql.Append("or (datepart(month,e32.UserDefined3) = 3 and datepart(day,e3.UserDefined3) = 15) ");
            //                                                    deleteSql.Append(") ");

            //deleteSql.Append(") ");


            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = deleteSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }


        ////public static SqlWithParameters GetDeleteSqlToDeleteCoveragesWithALaterTerminationDateForCoveragesWithAModifiedTerminationDate(string tpaId)
        ////{
        ////    //for participants with terminated CURRENT coverage in current set as well as a terminated CURRENT coverage from previous set for the same OCS but where the termination dates are different
        ////    //note: this will delete the coverage with the later termination date for participants with terminated CURRENT coverage
        ////    //note: this does not necessarily delete the one that was inserted earlier, it deletes the one with the later termination date
        ////    //note: this does not consider those participants with the OCE is 03/15 in one coverage but is null or different another coverage for the same member account id and OCS since there is another method to handle that scenario


        ////    StringBuilder deleteSql = new();

        ////    deleteSql.Append("delete e1 from Eligibility e1 ");
        ////    deleteSql.Append("where e1.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        ////    deleteSql.Append("and e1.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
        ////    deleteSql.Append("and e1.StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); //LATEST
        ////    deleteSql.Append("and e1.UserDefined4 = '").Append(HQYV5_Constants.ELIGIBILITY_RECORD_TYPE_CURRENT).Append("'  ");  //CURRENT
        ////    deleteSql.Append("and UserDefined3 is not null ");

        ////    deleteSql.Append("and exists (select 1 from Eligibility e2  "); //but has a terminated CURRENT coverage for the same member acount id and OCS
        ////                deleteSql.Append("where e2.TPAId = e1.TPAId ");
        ////                deleteSql.Append("and e2.FilterType = e1.FilterType ");
        ////                deleteSql.Append("and e2.StatusIndicator = e1.StatusIndicator ");  //LATEST
        ////                deleteSql.Append("and e2.UserDefined4 = e1.UserDefined4 "); //CURRENT
        ////                deleteSql.Append("and e2.EIN = e1.EIN ");
        ////                deleteSql.Append("and e2.SubscriberSSN = e1.SubscriberSSN ");
        ////                deleteSql.Append("and cast(e2.UserDefined5 as int) != cast(e1.UserDefined5 as int) "); // different record 
        ////                deleteSql.Append("and e2.UserDefined1 = e1.UserDefined1 "); // same member acount id
        ////                deleteSql.Append("and e2.UserDefined2 = e1.UserDefined2 "); // same OCS
        ////                deleteSql.Append("and not (datepart(month, e2.UserDefined3) = 3 and datepart(day, e2.UserDefined3) = 15) ");  //not considering this since there is a separate delete method for this scenario
        ////                deleteSql.Append("and e2.GracePeriodEndDate >= e1.BenefitEffectiveDate and e2.GracePeriodEndDate <= e1.GracePeriodEndDate ");  // GracePeriodEndDate of inner record falls within Coverage of outer record
        ////                //deleteSql.Append("and e2.BenefitEffectiveDate = e1.BenefitEffectiveDate ");  //added just for additional confirmation
        ////    deleteSql.Append(") ");



        ////    SqlWithParameters sqlWithParameters = new();
        ////    sqlWithParameters.Sql = deleteSql.ToString();
        ////    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        ////    return sqlWithParameters;

        ////}



        //public static SqlWithParameters GetDeleteSqlToDeleteEarlierInsertedTerminatedCoverageForCoveragesWithAModifiedTerminationDate(string tpaId)
        //{
        //    //for participants with terminated CURRENT coverage in current set as well as a terminated CURRENT coverage from previous set for the same OCS but where the termination dates are different
        //    //note: this will delete the terminated coverage that was inserted earlier
        //    //note: this does not necessarily delete the record with the later termination date, it deletes the one that inserted earlier
        //    //note: this does not consider those participants with the OCE is 03/15 in one coverage but is null or different another coverage for the same member account id and OCS since there is another method to handle that scenario


        //    StringBuilder deleteSql = new();

        //    deleteSql.Append("delete e1 from Eligibility e1 ");
        //    deleteSql.Append("where e1.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        //    deleteSql.Append("and e1.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
        //    deleteSql.Append("and e1.StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); //LATEST
        //    deleteSql.Append("and e1.UserDefined4 = '").Append(HQYV5_Constants.ELIGIBILITY_RECORD_TYPE_CURRENT).Append("'  ");  //CURRENT
        //    //deleteSql.Append("and UserDefined3 is not null ");

        //    deleteSql.Append("and exists (select 1 from Eligibility e2  "); //but has a terminated CURRENT coverage for the same member acount id and OCS
        //    deleteSql.Append("where e2.TPAId = e1.TPAId ");
        //    deleteSql.Append("and e2.FilterType = e1.FilterType ");
        //    deleteSql.Append("and e2.StatusIndicator = e1.StatusIndicator ");  //LATEST
        //    deleteSql.Append("and e2.UserDefined4 = e1.UserDefined4 "); //CURRENT
        //    deleteSql.Append("and e2.EIN = e1.EIN ");
        //    deleteSql.Append("and e2.SubscriberSSN = e1.SubscriberSSN ");
        //    deleteSql.Append("and cast(e2.UserDefined5 as int) > cast(e1.UserDefined5 as int) "); // different record  
        //    deleteSql.Append("and e2.UserDefined1 = e1.UserDefined1 "); // same member acount id
        //    deleteSql.Append("and e2.UserDefined2 = e1.UserDefined2 "); // same OCS
        //    deleteSql.Append("and not (datepart(month, e2.UserDefined3) = 3 and datepart(day, e2.UserDefined3) = 15) ");  //not considering this since there is a separate delete method for this scenario
        //    //deleteSql.Append("and e2.GracePeriodEndDate >= e1.BenefitEffectiveDate and e2.GracePeriodEndDate <= e1.GracePeriodEndDate ");  // GracePeriodEndDate of inner record falls within Coverage of outer record
        //    //deleteSql.Append("and e2.BenefitEffectiveDate = e1.BenefitEffectiveDate ");  //added just for additional confirmation
        //    deleteSql.Append(") ");



        //    SqlWithParameters sqlWithParameters = new();
        //    sqlWithParameters.Sql = deleteSql.ToString();
        //    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        //    return sqlWithParameters;

        //}



        ////public static SqlWithParameters GetDeleteSqlToDeleteCoveragesWithALaterOrNoTerminationDateForCoveragesWithAModified0315TerminationDate(string tpaId)
        ////{
        ////    //for participants with 03/15 OCE CURRENT coverage  as well as a terminated CURRENT coverage from previous set where the OCE dates are different
        ////    //note: this will delete the coverage with the later termination date for participants with terminated CURRENT coverage
        ////    //note: this does not necessarily delete the one that was inserted earlier, it deletes the ones with the later termination date

        ////    StringBuilder deleteSql = new();

        ////    deleteSql.Append("delete e1 from Eligibility e1 ");
        ////    deleteSql.Append("where e1.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        ////    deleteSql.Append("and e1.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
        ////    deleteSql.Append("and e1.StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); //LATEST
        ////    deleteSql.Append("and e1.UserDefined4 = '").Append(HQYV5_Constants.ELIGIBILITY_RECORD_TYPE_CURRENT).Append("'  ");  //CURRENT
        ////    //deleteSql.Append("and ( ");
        ////    // deleteSql.Append("UserDefined3 is null ");
        ////    //deleteSql.Append("or not (datepart(month, UserDefined3) = 3 and datepart(day, UserDefined3) = 15) ");
        ////    //deleteSql.Append(") ");

        ////    deleteSql.Append("and exists (select 1 from Eligibility e2  "); //but has a terminated CURRENT coverage for the same member acount id and OCS
        ////    deleteSql.Append("where e2.TPAId = e1.TPAId ");
        ////    deleteSql.Append("and e2.FilterType = e1.FilterType ");
        ////    deleteSql.Append("and e2.StatusIndicator = e1.StatusIndicator ");  //LATEST
        ////    deleteSql.Append("and e2.UserDefined4 = e1.UserDefined4 "); //CURRENT
        ////    deleteSql.Append("and e2.EIN = e1.EIN ");
        ////    deleteSql.Append("and e2.SubscriberSSN = e1.SubscriberSSN ");
        ////    deleteSql.Append("and cast(e2.UserDefined5 as int) != cast(e1.UserDefined5 as int) "); // different record 
        ////    deleteSql.Append("and e2.UserDefined1 = e1.UserDefined1 "); // same member acount id
        ////    deleteSql.Append("and e2.UserDefined2 = e1.UserDefined2 "); // same OCS
        ////    deleteSql.Append("and (datepart(month, e2.UserDefined3) = 3 and datepart(day, e2.UserDefined3) = 15) ");
        ////    deleteSql.Append("and e2.GracePeriodEndDate >= e1.BenefitEffectiveDate and e2.GracePeriodEndDate <= e1.GracePeriodEndDate ");  // GracePeriodEndDate of inner record falls within Coverage of outer record
        ////    deleteSql.Append(") ");



        ////    SqlWithParameters sqlWithParameters = new();
        ////    sqlWithParameters.Sql = deleteSql.ToString();
        ////    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        ////    return sqlWithParameters;

        ////}



        //public static SqlWithParameters GetDeleteSqlToDeleteEarlierInsertedCoveragesWithALaterOrNoTerminationDateForCoveragesWithAModified0315TerminationDate(string tpaId)
        //{
        //    //for participants with 03/15 OCE CURRENT coverage  as well as a terminated CURRENT coverage from previous set where the OCE dates are different
        //    //note: this will delete the terminated coverage that was inserted earlier
        //    //note: this does not necessarily delete the record with the later termination date, it deletes the one that inserted earlier


        //    StringBuilder deleteSql = new();

        //    deleteSql.Append("delete e1 from Eligibility e1 ");
        //    deleteSql.Append("where e1.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        //    deleteSql.Append("and e1.FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
        //    deleteSql.Append("and e1.StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); //LATEST
        //    deleteSql.Append("and e1.UserDefined4 = '").Append(HQYV5_Constants.ELIGIBILITY_RECORD_TYPE_CURRENT).Append("'  ");  //CURRENT
        //    //deleteSql.Append("and ( ");
        //    //        deleteSql.Append("UserDefined3 is null ");
        //    //        deleteSql.Append("or not (datepart(month, UserDefined3) = 3 and datepart(day, UserDefined3) = 15) ");
        //    //deleteSql.Append(") ");

        //    deleteSql.Append("and exists (select 1 from Eligibility e2  "); //but has a terminated CURRENT coverage for the same member acount id and OCS
        //    deleteSql.Append("where e2.TPAId = e1.TPAId ");
        //    deleteSql.Append("and e2.FilterType = e1.FilterType ");
        //    deleteSql.Append("and e2.StatusIndicator = e1.StatusIndicator ");  //LATEST
        //    deleteSql.Append("and e2.UserDefined4 = e1.UserDefined4 "); //CURRENT
        //    deleteSql.Append("and e2.EIN = e1.EIN ");
        //    deleteSql.Append("and e2.SubscriberSSN = e1.SubscriberSSN ");
        //    deleteSql.Append("and cast(e2.UserDefined5 as int) > cast(e1.UserDefined5 as int) "); // different record 
        //    deleteSql.Append("and e2.UserDefined1 = e1.UserDefined1 "); // same member acount id
        //    deleteSql.Append("and e2.UserDefined2 = e1.UserDefined2 "); // same OCS
        //    deleteSql.Append("and (datepart(month, e2.UserDefined3) = 3 and datepart(day, e2.UserDefined3) = 15) ");
        //    //deleteSql.Append("and e2.GracePeriodEndDate >= e1.BenefitEffectiveDate and e2.GracePeriodEndDate <= e1.GracePeriodEndDate ");  // GracePeriodEndDate of inner record falls within Coverage of outer record
        //    deleteSql.Append(") ");



        //    SqlWithParameters sqlWithParameters = new();
        //    sqlWithParameters.Sql = deleteSql.ToString();
        //    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        //    return sqlWithParameters;

        //}



        //public static SqlWithParameters GetDeleteSqlToDeleteObseleteCurrentEligibility(string tpaId)
        //{

        //    StringBuilder deleteSql = new();

        //    deleteSql.Append("delete from Eligibility ");
        //    deleteSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
        //    deleteSql.Append("and FilterType = '").Append(PayFlex_Constants.ELIGIBILITY_FILTER_TYPE_SUBSTANTIATION).Append("' ");
        //    deleteSql.Append("and StatusIndicator = '").Append(HQYV5_Constants.RECORD_INTERNAL_STATUS_LATEST).Append("'  "); 
        //    deleteSql.Append("and UserDefined4 = '").Append(HQYV5_Constants.ELIGIBILITY_RECORD_TYPE_CURRENT).Append("'  ");  //TODO: is this required?
        //    deleteSql.Append("and Id in (select Id from Eligibility e2  ");
        //                    deleteSql.Append("where e2.TPAId = Eligibility.TPAId ");
        //                    deleteSql.Append("and e2.FilterType = Eligibility.FilterType ");
        //                    deleteSql.Append("and e2.StatusIndicator = Eligibility.StatusIndicator  ");
        //                    deleteSql.Append("and e2.UserDefined4 = Eligibility.UserDefined4  ");
        //                    deleteSql.Append("and e2.EIN = Eligibility .EIN ");
        //                    deleteSql.Append("and e2.SubscriberSSN = Eligibility.SubscriberSSN ");
        //                    deleteSql.Append("and e2.UserDefined2 = Eligibility.UserDefined2 "); //where original cov start is the same
        //    deleteSql.Append(") ");
        //    //deleteSql.Append("and Id < (select max(Id) from Eligibility  e3 ");
        //    deleteSql.Append("and cast(UserDefined5 as int) < (select max(cast(UserDefined5 as int)) from Eligibility e3 ");
        //                                        deleteSql.Append("where e3.TPAId = Eligibility.TPAId ");
        //                                        deleteSql.Append("and e3.FilterType = Eligibility.FilterType ");
        //                                        deleteSql.Append("and e3.StatusIndicator = Eligibility.StatusIndicator  ");
        //                                        deleteSql.Append("and e3.UserDefined4 = Eligibility.UserDefined4  ");
        //                                        deleteSql.Append("and e3.EIN = Eligibility.EIN ");
        //                                        deleteSql.Append("and e3.SubscriberSSN = Eligibility.SubscriberSSN ");
        //                                        deleteSql.Append("and e3.UserDefined2 = Eligibility.UserDefined2 ");  //where original cov start is the same
        //    deleteSql.Append(") ");


        //    SqlWithParameters sqlWithParameters = new();
        //    sqlWithParameters.Sql = deleteSql.ToString();
        //    sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
        //    return sqlWithParameters;

        //}

        #endregion maintain Eligibility
    }
}

