using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCDataAccess.Model;
using System.Text;

namespace CXC.Elevate.Utility
{
    public class Elevate_SQLSource : CXCCore.Utility.SQLSource
    {
        public static SqlWithParameters GenSelectEmployersWithDuplicatePlans(string tpaId)
        {
            StringBuilder selectSql = new ();

            selectSql.Append("select CarrierId, EmployerCode, StartDate ");
            selectSql.Append("from Client ");
            selectSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("group by CarrierId, EmployerCode, StartDate ");
            selectSql.Append("having count(*) > 1 ");

            SqlWithParameters sqlWithParameters = new();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenSelectEmployersWithOverlappingPlanPeriods(string tpaId)
        {
            //Note: This method will not look for overlapping plan periods with the same start date.
            //This is because if we do that it will join with the same row (i.e. itself) which is incorrect.
            //The method GenSelectEmployersWithMultipleRecords is used to retrieve overlapping plan periods with the same start date.
            StringBuilder selectSql = new ();

            selectSql.Append("select distinct a.CarrierId, a.EIN, a.StartDate ");
            selectSql.Append("from Client a ");
            selectSql.Append("where a.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSql.Append("and exists ( select 1 from Client b ");
                            selectSql.Append("where b.TPAId = a.TPAId ");
                            selectSql.Append("and b.CarrierId = a.CarrierId ");
                            selectSql.Append("and b.EmployerCode = a.EmployerCode ");
                            selectSql.Append("and b.StartDate > a.StartDate ");
                            selectSql.Append("and b.StartDate <= a.RunOutdate ");
                            selectSql.Append(") ");

            
            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = selectSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenUpdateRunOutDateForEligibilityUsingControlFile(string tpaId)
        {
            StringBuilder updateSql = new ();

            updateSql.Append("update Eligibility set Eligibility.RunoutDate = Client.RunOutDate ");
            updateSql.Append("from Eligibility ");
            updateSql.Append("inner join Client on ( ");
                                    updateSql.Append("Eligibility.TPAId = Client.TPAId ");
                                    updateSql.Append("and Eligibility.EmployerCode = Client.EmployerCode ");
            updateSql.Append(") ");
            updateSql.Append("where Eligibility.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Eligibility.BenefitEffectiveDate >= Client.StartDate ");
            updateSql.Append("and Eligibility.BenefitEffectiveDate <= Client.EndDate ");

            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenSelectSqlForElevateClaimsImportFile(string tpaId)
        {

            StringBuilder selectSQL = new ();

            selectSQL.Append("select Id, CarrierId,EIN, GroupId, PayorId, EmployeeFirstName, EmployeeMiddleName, EmployeeLastName, ");
            selectSQL.Append("PatientFirstName, PatientMiddleName, PatientLastName,PatientSSN, PatientDOB, PatientGender, DependencyCode,  ");
            selectSQL.Append("PatientId, PlanId, ClaimNumber, ClaimRecordNum, ReimbursementType, ServiceFrom, ServiceTo, ");
            selectSQL.Append("cast(isnull(Copay, 0) as decimal(10, 2)) Copay, cast(isnull(CoIns, 0) as decimal(10, 2)) CoIns,  ");
            selectSQL.Append("cast(isnull(Deductible, 0) as decimal(10, 2)) Deductible, cast(isnull(AmtCharged, 0) as decimal(10, 2)) AmtCharged,  ");
            selectSQL.Append("cast(isnull(AmtPaid, 0) as decimal(10, 2)) AmtPaid, cast(isnull(AmtAllowed, 0) as decimal(10, 2)) AmtAllowed,  ");
            selectSQL.Append("cast(isnull(TotalPatientLiability, 0) as decimal(10, 2)) TotalPatientLiability,ReimbursementDate,  ");
            selectSQL.Append("ServiceCode, QME, ProcedureCode, InNetwork, ProviderName, ProviderFirstName, ProviderLastName, ProviderId, ");
            selectSQL.Append("ProviderAddress1, ProviderAddress2, ProviderCity, ProviderState, ProviderZip  ");
            selectSQL.Append("from Claim ");
            selectSQL.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSQL.Append("and Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_TOBEDONE).Append("' ");


            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = selectSQL.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;

        }

        public new static SqlWithParameters GenUpdateProcessedSqlForInvalidParticipantInClaims(string tpaId)
        {
            StringBuilder updateSql = new ();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and Processed is null ");
            updateSql.Append("and not exists ( ");
                            updateSql.Append("select 1 from Eligibility e ");
                            updateSql.Append("where e.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and e.FilterType = 'Eligibility' ");
                            updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                            updateSql.Append(") ");



            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public new static SqlWithParameters GenUpdateProcessedSqlForExpiredPlanClaims(string tpaId)
        {

            StringBuilder updateSql = new ();
            updateSql.Append("update Claim set Processed = '").Append(Elevate_Constants.CLAIM_PROCESSED_SERVICE_DATE_FILTER).Append("' ");
            updateSql.Append("where Id in ( ");
                            updateSql.Append("select Id from Claim ");
                            updateSql.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
                            updateSql.Append("and Processed is null ");
                            updateSql.Append("and not exists ( ");
                                            updateSql.Append("select 1 from Eligibility ");
                                            updateSql.Append("where Eligibility.TPAId = Claim.TPAId ");
                                            updateSql.Append("and Eligibility.FilterType = 'Eligibility' ");
                                            updateSql.Append("and Eligibility.SubscriberSSN = Claim.PayorId ");
                                            updateSql.Append("and Claim.ServiceFrom between Eligibility.BenefitEffectiveDate and Eligibility.RunoutDate ");
                            updateSql.Append(") ");
            updateSql.Append(") ");

            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = updateSql.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }


        public static SqlWithParameters GenUpdateProcessedSqlForEmployeeFirstNameAndLastNameInClaims(string tpaId)
        {
            // Warning - this update SQL will quietly update the name of the participant even if participant has 2 records in elig with two different sets of names.
            StringBuilder updateSql = new();
            updateSql.Append("update Claim set EmployeeFirstName = e.SubscriberFirstName, EmployeeLastName= e.SubscriberLastName ");
            updateSql.Append("from Claim c ");
            updateSql.Append("inner join Eligibility e ");
            updateSql.Append("on ( e.TPAId = c.TPAId ");
                    updateSql.Append("and e.SubscriberSSN = c.PayorId ");
            updateSql.Append(") ");
            updateSql.Append("where c.TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            updateSql.Append("and c.Processed is null  ");
            updateSql.Append("and (isnull(c.EmployeeFirstName,'') = '') and (isnull(c.EmployeeLastName,'') = '' ) ");


            SqlWithParameters sqlWithParameters = new()
            {
                Sql = updateSql.ToString()
            };
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

        public static SqlWithParameters GenSelectSqlForManualClaims(string tpaId)
        {
            StringBuilder selectSQL = new ();

            selectSQL.Append("select Id, TPAId, CarrierId, Processed, GroupId as EIN, EmployeeFirstName, EmployeeLastName, PayorId, ");
            selectSQL.Append("PatientFirstName, PatientLastName, PatientSSN, ");
            selectSQL.Append("ClaimNumber, ClaimRecordNum, ");
            selectSQL.Append("CrossOverDate, ServiceFrom, ServiceTo, ");
            selectSQL.Append("ServiceType, ReimbursementType, AdjustmentType, ");
            selectSQL.Append("Copay, Deductible, CoIns, ");
            selectSQL.Append("ProviderFirstName, ProviderLastName, ProviderName, XOFileName, PayTheProvider ");
            selectSQL.Append("from Claim ");
            selectSQL.Append("where TPAId").Append(GetParameterizedEqualsClause(ClaimConstants.SQL_PARAMETER_TPA_ID));
            selectSQL.Append("and ProcessedDate is null ");
            selectSQL.Append("and Processed").Append(GetParameterizedInClauseForManualClaims(tpaId));
            selectSQL.Append("and ClaimReceiptType = 'NOT DENIED' ");



            SqlWithParameters sqlWithParameters = new ();
            sqlWithParameters.Sql = selectSQL.ToString();
            sqlWithParameters.AddParameter(new Parameter(ClaimConstants.SQL_PARAMETER_TPA_ID, tpaId, CXCDataAccess.Constants.DBTYPE_STRING));
            return sqlWithParameters;
        }

    }
}
