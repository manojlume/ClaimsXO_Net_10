using System.Text;
using CXCCore;

namespace CXC.PrimePay.Utility
{
    class PrimePay_SQLSource : CXCCore.Utility.SQLSource
    {
        public static string GenSelectSqlForProviderMaster(string tpaId, string formattedTaxIdswithZipCodes)
        {
            // Get rows from ProviderMaster table
            StringBuilder sql = new StringBuilder();
            sql.Append("Select distinct TaxId, Zip ");
            sql.Append("FROM ProviderMaster ");
            sql.Append("WHERE TPAId='").Append(tpaId).Append("' ");
            sql.Append("AND Status!='NOTAXID'");
            sql.Append("AND isnull(TaxId,'') +'_'+ isnull(Zip,'') in (").Append(formattedTaxIdswithZipCodes).Append(") ");
            return sql.ToString();
           
        }

        public static string GenSelectSqlForMaxProviderId()
        {
            // Get max provider id from ProviderMaster table
            StringBuilder sql = new StringBuilder();
            sql.Append("Select top(1) ProviderId ");
            sql.Append("FROM ProviderMaster Order by ProviderId desc ");
            return sql.ToString();

        }

        public static string GenUpdateSqlForProviderNum(string tpaId, string carrierId)
        {
            // To update the ProviderNum column in Claim table with GeneratedId column from ProviderMaster for CtCare.
            StringBuilder sql = new StringBuilder();
            sql.Append(" UPDATE Claim ");
            sql.Append(" Set Claim.Provider=ProviderMaster.GeneratedId ");
            sql.Append(" from Claim LEFT JOIN ProviderMaster ");
            sql.Append(" ON isnull(ProviderMaster.TaxId, '')+'_'+isnull(ProviderMaster.Zip,'')=isnull(Claim.ProviderId,'')+'_'+isnull(Claim.ProviderZip,'') ");
            sql.Append(" WHERE Claim.TPAId='").Append(tpaId).Append("' ");
            sql.Append(" AND Claim.CarrierId ='").Append(carrierId).Append("' ");
            return sql.ToString();

        }

        public static string GenUpdateProcessedSqlFoZeroAmtClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("Update Claim Set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT).Append("' ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and (isnull(Copay,0)=0 and isnull(Deductible,0)=0 and isnull(Coins,0)=0) ");

            return updateSql.ToString();
        }

        public static string GenUpdateProcessedSqlForInvalidGroup(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_INVGRP).Append("' ");
            updateSql.Append("WHERE TPAId='").Append(tpaId).Append("' ");
            updateSql.Append(" AND Processed IS NULL  ");
            updateSql.Append(" AND NOT EXISTS( ");
            updateSql.Append("SELECT * from eligibility e ");
            updateSql.Append("WHERE e.TPAId= Claim.TPAId");
            updateSql.Append(" and e.filterType='Eligibility'");
            updateSql.Append(" and e.EIN = Claim.EIN ");
            updateSql.Append(" ) ");
            return updateSql.ToString();

        }
        public static string GenUpdateProcessedSqlForSubstantGroup(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append(" UPDATE Claim SET Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_SUBSTANT).Append("' ");
            updateSql.Append(" WHERE TPAId='").Append(tpaId).Append("' ");
            updateSql.Append(" AND Processed IS NULL  ");
            updateSql.Append(" AND EXISTS( ");
            updateSql.Append(" SELECT * from eligibility e ");
            updateSql.Append(" WHERE e.TPAId= Claim.TPAId ");
            updateSql.Append(" and e.filterType='SUBSTANT' ");
            updateSql.Append(" and e.EIN = Claim.EIN ");
            updateSql.Append(" ) ");
            return updateSql.ToString();

        }

        public static string GenUpdateProcessedSqlForInvalidParticipantClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append("' ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and PayorId not in ( ");
            updateSql.Append("select SubscriberSSN from Eligibility e ");
            updateSql.Append("WHERE e.TPAId= Claim.TPAId");
            updateSql.Append(" and e.filterType='Eligibility'");
            updateSql.Append(" and e.EIN = Claim.EIN ");
            updateSql.Append(" and e.SubscriberSSN=Claim.PayorId) ");
            return updateSql.ToString();

        }

        //public static string GenUpdateProcessedSqlForNotCoveredClaimsUsingSSN(string tpaId)
        //{

        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append("update Claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append("' ");
        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append("and Processed is null ");
        //    updateSql.Append("and PatientSSN is not null ");
        //    //// patient ssn has a value and is not the same as participant ssn
        //    updateSql.Append("and not (dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
        //    updateSql.Append("and PatientSSN!=PayorId  ");
        //    updateSql.Append("and not exists ( ");
        //    updateSql.Append("select * from Eligibility e ");
        //    updateSql.Append(" where e.TPAId= Claim.TPAId ");
        //    updateSql.Append(" and e.FilterType='Eligibility' ");
        //    updateSql.Append(" and  e.EIN = Claim.EIN ");
        //    updateSql.Append(" and e.SubscriberSSN=Claim.PayorId ");
        //    updateSql.Append(" and e.MemberSSN=Claim.PatientSSN ");
        //    updateSql.Append(" and e.CoverageType='Fam' ");
        //    updateSql.Append(") ");

        //    return updateSql.ToString();

        //}

        public static string GenUpdateProcessedSqlForExpiredPlanClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE claim set Processed = '").Append(ClaimConstants.CLAIM_PROCESSED_SERVICEDATEFILTER).Append("' ");
            updateSql.Append("WHERE Id in ");
            updateSql.Append("( ");
            updateSql.Append("select distinct id from Claim ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("AND Processed is null ");
            updateSql.Append("and not exists ( ");
            updateSql.Append("select * from Eligibility e ");
            updateSql.Append("where e.EIN=claim.EIN ");
            updateSql.Append(" and e.FilterType='Eligibility' ");
            updateSql.Append(" and (e.BenefitEffectiveDate <= Claim.ServiceFrom and e.BenefitTermDate>=claim.ServiceFrom)  ");

            updateSql.Append("  AND ( ");
            updateSql.Append(" ( ");
            updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
            updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
            updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
            updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
            updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
            updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
            updateSql.Append(" ) ");
            updateSql.Append(" OR(  ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append(" OR ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append("  ) ");
            updateSql.Append(" ) ");
            updateSql.Append(")) ");


            return updateSql.ToString();

        }

        public static string GenUpdateProcessedSqlForMissingProviderTaxId(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE claim set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_NOPROV).Append("' ");
            updateSql.Append(" WHERE Processed is null ");
            updateSql.Append(" AND ( ProviderId is null OR ProviderId = '' OR ProviderZip is null OR ProviderZip='' ) ");
            updateSql.Append(" AND TPAId='").Append(tpaId).Append("' ");
            updateSql.Append(" AND ServiceType='").Append(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH).Append("' ");
            return updateSql.ToString();
        }

        public static string GenUpdateSqlToStoreOriginalAmounts(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("UPDATE Claim SET OrgCopay = Copay,OrgDeductible=Deductible,OrgCoins=Coins ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append(" AND  Processed IS NULL  ");
            updateSql.Append(" AND (isnull(OrgCopay,0)=0 and  isnull(OrgDeductible,0)=0 and isnull(OrgCoins,0)=0 )  ");
            return updateSql.ToString();
        }

        public static string GenUpdateSqlToMedicalExpenseBucketCoverageClaims(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set ExpenseBucketCoverage=( ");
            updateSql.Append("select ");
                            updateSql.Append("case ");
                                            updateSql.Append("when exists ");
                                            updateSql.Append("( ");
                                            updateSql.Append("select Top (1) Id from eligibility e  ");
                                            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
                                            updateSql.Append("and e.EIN= claim.EIN  ");
                                            updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate)   ");

                                            updateSql.Append("  AND ( ");
                                            updateSql.Append(" ( ");
                                            updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
                                            updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
                                            updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
                                            updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
                                            updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
                                            updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
                                            updateSql.Append(" ) ");
                                            updateSql.Append(" OR(  ");
                                            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                            updateSql.Append(" OR ");
                                            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                            updateSql.Append("  ) ");
                                            updateSql.Append(" ) ");
                                          

                                            updateSql.Append(" and ");
                                            updateSql.Append("Claim.ServiceType='H' ");
                                            updateSql.Append("and  CategoryId='MED_COPAY' ");
                                            updateSql.Append(" ) then 1 ");
                                            updateSql.Append(" else  0 ");
                                            updateSql.Append(" end | ");
                          updateSql.Append("case ");
                                          updateSql.Append("when exists ");
                                          updateSql.Append("( ");
                                          updateSql.Append("select Top (1) Id from eligibility e  ");
                                          updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
                                          updateSql.Append("and e.EIN= claim.EIN  ");
                                          updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate)   ");

                                          updateSql.Append("  AND ( ");
                                          updateSql.Append(" ( ");
                                          updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
                                          updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
                                          updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
                                          updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
                                          updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
                                          updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
                                          updateSql.Append(" ) ");
                                          updateSql.Append(" OR(  ");
                                          updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                          updateSql.Append(" OR ");
                                          updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                          updateSql.Append("  ) ");
                                          updateSql.Append(" ) ");
                                          
                                         
            
                                          updateSql.Append(" and ");
                                          updateSql.Append("Claim.ServiceType='H' ");
                                          updateSql.Append("and  CategoryId='MED_COINS' ");
                                          updateSql.Append(" ) then 10 ");
                                          updateSql.Append(" else  0 ");
                                          updateSql.Append(" end | ");
                         updateSql.Append("case ");
                                         updateSql.Append("when exists ");
                                         updateSql.Append("( ");
                                         updateSql.Append("select Top (1) Id from eligibility e  ");
                                         updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
                                         updateSql.Append("and e.EIN= claim.EIN  ");
                                         updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate)   ");

                                         updateSql.Append("  AND ( ");
                                         updateSql.Append(" ( ");
                                         updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
                                         updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
                                         updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
                                         updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
                                         updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
                                         updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
                                         updateSql.Append(" ) ");
                                         updateSql.Append(" OR(  ");
                                         updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                         updateSql.Append(" OR ");
                                         updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                         updateSql.Append("  ) ");
                                         updateSql.Append(" ) ");

                                         updateSql.Append(" and ");
                                         updateSql.Append("Claim.ServiceType='H' ");
                                         updateSql.Append("and  CategoryId='MED_DED'  ");
                                         updateSql.Append(" ) then 100 ");
                                         updateSql.Append(" else  0 ");
                                         updateSql.Append(" end ) ");
            updateSql.Append(" where Servicetype='H' ");
            updateSql.Append(" and Processed is null ");

            return updateSql.ToString();
        }

        public static string GenUpdateSqlToPharmaExpenseBucketCoverageClaims(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set ExpenseBucketCoverage=( ");
            updateSql.Append("select ");
                            updateSql.Append("case ");
                                            updateSql.Append("when exists ");
                                            updateSql.Append("( ");
                                            updateSql.Append("select Top (1) Id from eligibility e  ");
                                            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
                                            updateSql.Append("and e.EIN= claim.EIN  ");
                                            updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate)   ");

                                            updateSql.Append("  AND ( ");
                                            updateSql.Append(" ( ");
                                            updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
                                            updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
                                            updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
                                            updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
                                            updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
                                            updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
                                            updateSql.Append(" ) ");
                                            updateSql.Append(" OR(  ");
                                            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                            updateSql.Append(" OR ");
                                            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                            updateSql.Append("  ) ");
                                            updateSql.Append(" ) ");
                                          
                                            updateSql.Append("and ");
                                            updateSql.Append("Claim.ServiceType='P' ");
                                            updateSql.Append("and  CategoryId='RX_COPAY' ");
                                            updateSql.Append(" ) then 1 ");
                                            updateSql.Append(" else  0 ");
                                            updateSql.Append(" end | ");

                         updateSql.Append("case ");
                                         updateSql.Append("when exists ");
                                         updateSql.Append("( ");
                                         updateSql.Append("select Top (1) Id from eligibility e  ");
                                         updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
                                         updateSql.Append("and e.EIN= claim.EIN  ");
                                         updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate)   ");


                                         updateSql.Append("  AND ( ");
                                         updateSql.Append(" ( ");
                                         updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
                                         updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
                                         updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
                                         updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
                                         updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
                                         updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
                                         updateSql.Append(" ) ");
                                         updateSql.Append(" OR(  ");
                                         updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                         updateSql.Append(" OR ");
                                         updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
                                         updateSql.Append("  ) ");
                                         updateSql.Append(" ) ");
                                          
                                         
                                         updateSql.Append("and ");
                                         updateSql.Append("Claim.ServiceType='P' ");
                                         updateSql.Append("and  CategoryId='RX_DED' ");
                                         updateSql.Append(" ) then 10 ");
                                         updateSql.Append(" else  0 ");
                                         updateSql.Append(" end ) ");
             updateSql.Append(" where Servicetype='P' ");
             updateSql.Append(" and Processed is null ");

            return updateSql.ToString();
        }      
        
        public static string GenUpdateSqlToResetMedicalCopay(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Copay=0 ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append(" and Claim.ServiceType='H'  ");
            updateSql.Append("and isnull(Copay,0)!=0 ");
            updateSql.Append("and not exists (   ");
            updateSql.Append(" select * from eligibility e   ");
            updateSql.Append(" WHERE e.TPAId= Claim.TPAId ");
            updateSql.Append(" and e.EIN= claim.EIN ");
            updateSql.Append(" and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");

            updateSql.Append("  AND ( ");
            updateSql.Append(" ( ");
            updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
            updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
            updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
            updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
            updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
            updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
            updateSql.Append(" ) ");
            updateSql.Append(" OR(  ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append(" OR ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append("  ) ");
            updateSql.Append(" ) ");
                                          
            
            updateSql.Append(" and  CategoryId='MED_COPAY' ");
            updateSql.Append(" )");

            return updateSql.ToString();

        }



        //public static string GenUpdateSqlToResetMedicalDeductible(string tpaId)
        //{

        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append("update Claim set Deductible=0 ");
        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append("and Processed is null ");
        //    updateSql.Append("and isnull(Deductible,0)!=0 ");
        //    updateSql.Append("and not exists (   ");

        //        updateSql.Append("select * from eligibility e   ");
        //        updateSql.Append("where e.TPAId= Claim.TPAId ");
        //        updateSql.Append("and e.EIN= Claim.EIN ");
        //        updateSql.Append("and e.CategoryId='MED_DED' ");
        //        updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
        //        updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");
            
        //        updateSql.Append("and ( ");

        //            updateSql.Append("(Claim.PatientSSN is not null and dbo.DecryptValue(PatientSSN)!='' ");
        //            updateSql.Append("and ( ");
        //            updateSql.Append("Claim.PatientSSN = Claim.PayorId and e.SubscriberSSN=Claim.PayorId and  (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId)  "); //employee claim
        //                updateSql.Append("or  ");
        //                updateSql.Append("Claim.PatientSSN != Claim.PayorId and e.MemberFirstName = Claim.PatientFirstName and e.MemberLastName = Claim.PatientLastName "); //dep claim with patient ssn
        //                updateSql.Append(")) ");

        //            updateSql.Append("or  ");

        //            updateSql.Append("(Claim.PatientSSN is null or dbo.DecryptValue(PatientSSN)='' ");
        //            updateSql.Append("and e.MemberFirstName = Claim.PatientFirstName and e.MemberLastName = Claim.PatientLastName) "); //dep claim without patient ssn
        //            // and e.CoverageType!='EmployeeOnly'

        //        updateSql.Append(" ) ");

            
        //    updateSql.Append(" )");
            
        //    return updateSql.ToString();

        //}





        public static string GenUpdateSqlToResetDeductible(string tpaId, string serviceType, string expenseBucket)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Deductible=0 ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and ServiceType ='").Append(serviceType).Append("' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(Deductible,0)!=0 ");
            updateSql.Append("and not exists ( ");

                updateSql.Append("select 1 from eligibility e ");
                updateSql.Append("where e.FilterType='Eligibility' ");
                updateSql.Append("and e.TPAId= Claim.TPAId ");
                updateSql.Append("and e.EIN= Claim.EIN ");
                updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");
                updateSql.Append("and e.CategoryId='").Append(expenseBucket).Append("' ");
                updateSql.Append("and (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId) "); // employee SCC record
                

            updateSql.Append(" )");

            return updateSql.ToString();

        }



        //public static string GenUpdateSqlToResetMedicalDeductible(string tpaId)
        //{

        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append("update Claim set Deductible=0 ");
        //    updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append("and Processed is null ");
        //    updateSql.Append(" and Claim.ServiceType='H'  ");
        //    updateSql.Append("and isnull(Deductible,0)!=0 ");
        //    updateSql.Append("and not exists (   ");
        //    updateSql.Append(" select * from eligibility e   ");
        //    updateSql.Append(" WHERE e.TPAId= Claim.TPAId ");
        //    updateSql.Append(" and e.EIN= claim.EIN ");
        //    updateSql.Append(" and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");

        //    updateSql.Append("  AND ( ");
        //    updateSql.Append(" ( ");
        //    updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
        //    updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
        //    updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
        //    updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
        //    updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
        //    updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
        //    updateSql.Append(" ) ");
        //    updateSql.Append(" OR(  ");
        //    updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
        //    updateSql.Append(" OR ");
        //    updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
        //    updateSql.Append("  ) ");
        //    updateSql.Append(" ) ");
                                          
          
        //    updateSql.Append(" and  CategoryId='MED_DED' ");
        //    updateSql.Append(" )");


        //    return updateSql.ToString();

        //}

        public static string GenUpdateSqlToResetMedicalCoins(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Coins=0 ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append("and isnull(Coins,0)!=0 ");
            updateSql.Append(" and Claim.ServiceType='H'  ");
            updateSql.Append("and not exists (   ");
            updateSql.Append(" select * from eligibility e   ");
            updateSql.Append(" WHERE e.TPAId= Claim.TPAId ");
            updateSql.Append(" and e.EIN= claim.EIN ");
            updateSql.Append(" and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");

            updateSql.Append("  AND ( ");
            updateSql.Append(" ( ");
            updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
            updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
            updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
            updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
            updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
            updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
            updateSql.Append(" ) ");
            updateSql.Append(" OR(  ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append(" OR ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append("  ) ");
            updateSql.Append(" ) ");
                                          
       
            updateSql.Append(" and  CategoryId='MED_COINS' ");
            updateSql.Append(" )");

            return updateSql.ToString();

        }

        public static string GenUpdateSqlToResetPharmaCopay(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Copay=0 ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append(" and Claim.ServiceType='P'  ");
            updateSql.Append("and isnull(Copay,0)!=0 ");


            updateSql.Append("and not exists (   ");
            updateSql.Append(" select * from eligibility e   ");
            updateSql.Append(" WHERE e.TPAId= Claim.TPAId ");

            updateSql.Append(" and e.EIN= claim.EIN ");
            updateSql.Append(" and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");

            updateSql.Append("  AND ( ");
            updateSql.Append(" ( ");
            updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
            updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
            updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
            updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
            updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
            updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
            updateSql.Append(" ) ");
            updateSql.Append(" OR(  ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append(" OR ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append("  ) ");
            updateSql.Append(" ) ");
                                          
          
            updateSql.Append(" and  CategoryId='RX_COPAY' ");
            updateSql.Append(" )");

            return updateSql.ToString();


        }

        public static string GenUpdateSqlToResetPharmaDeductible(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Deductible=0 ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append(" and Processed is null ");
            updateSql.Append(" and Claim.ServiceType='P'  ");
            updateSql.Append(" and isnull(Deductible,0)!=0 ");

            updateSql.Append("and not exists (   ");
            updateSql.Append(" select * from eligibility e   ");
            updateSql.Append(" WHERE e.TPAId= Claim.TPAId ");

            updateSql.Append(" and e.EIN= claim.EIN ");
            updateSql.Append(" and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");

            updateSql.Append("  AND ( ");
            updateSql.Append(" ( ");
            updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
            updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
            updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
            updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
            updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
            updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
            updateSql.Append(" ) ");
            updateSql.Append(" OR(  ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append(" OR ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append("  ) ");
            updateSql.Append(" ) ");
                                          
        
            updateSql.Append(" and  CategoryId='RX_DED' ");
            updateSql.Append(" )");


            return updateSql.ToString();

        }

        public static string GenUpdateSqlToResetPharmaCoins(string tpaId)
        {

            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("update Claim set Coins=0 ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append(" and Claim.ServiceType='P'  ");
            updateSql.Append("and isnull(Coins,0)!=0 ");
            updateSql.Append("and not exists (   ");
            updateSql.Append(" select * from eligibility e   ");
            updateSql.Append(" WHERE e.TPAId= Claim.TPAId ");

            updateSql.Append(" and e.EIN= claim.EIN ");
            updateSql.Append(" and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");

            updateSql.Append("  AND ( ");
            updateSql.Append(" ( ");
            updateSql.Append(" Claim.PayorID = Claim.PatientSSN  ");
            updateSql.Append(" AND e.SubscriberSSN = Claim.PatientSSN  ");
            updateSql.Append(" AND (Claim.EmployeeFirstName = Claim.PatientFirstName AND Claim.EmployeeLastName = Claim.PatientLastName) ");
            updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
            updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
            updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
            updateSql.Append(" ) ");
            updateSql.Append(" OR(  ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberSSN = Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append(" OR ");
            updateSql.Append(" (Claim.PayorID != Claim.PatientSSN AND e.MemberFirstName = Claim.PatientFirstName AND e.MemberLastName = Claim.PatientLastName) ");
            updateSql.Append("  ) ");
            updateSql.Append(" ) ");
                                          
            
            updateSql.Append(" and  CategoryId='RX_COINS' ");
            updateSql.Append(" )");

            return updateSql.ToString();

        }

        public static string GenUpdateProcessedSqlForNoExpenseCovered(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();
            updateSql.Append("Update Claim Set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_EXPENSE_NOT_COVERED).Append("' ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and Processed is null ");
            updateSql.Append(" and (isnull(Copay,0)=0 and isnull(Deductible,0)=0 and isnull(Coins,0)=0) ");
            return updateSql.ToString();
        }

        public static string GenUpdateSqlForProviderNotifiedStatus(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("UPDATE ProviderMaster ");
            sql.Append("Set Status='").Append(PrimePay_Constants.PROVIDER_STATUS_NOTIFIED).Append("' ,");
            sql.Append("LastUpdateDate=GETDATE()");
            sql.Append("where Status='PENDING' ");
            sql.Append("and TPAId='").Append(tpaId).Append("' ");
            return sql.ToString();

        }

        public static string GenSelectSqlForALGProvidersState(string tpaId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select 'FP' as RecordID,'T00026' as TPAID,'1' as 'NewProviderFlag',GeneratedId as 'Provider_Id', Name as 'ProviderName', Address1 as 'Address1', Address2 as 'Address2',City as 'ProviderCity', State as 'ProviderState', Zip as 'ProviderZip', Phone as 'ProvidePhone', TaxId as 'ProviderTaxId','' as 'ProviderStatusCode',ProviderId as 'RecordTrackingNumber'");
            sql.Append("FROM ProviderMaster ");
            sql.Append(" where Status='").Append(CoreConstants.PROVIDER_STATUS_PENDING).Append("' ");
            sql.Append("and TPAId='").Append(tpaId).Append("' ");
            return sql.ToString();

        }


        public static string GenSelectSqlForGenerateALGClaimReport(string tpaId)
        {
            StringBuilder updateSql = new StringBuilder();

            updateSql.Append(" SELECT '||' AS RepordType,'T00026' AS TPA_Id,e.EmployerCode,e.SubscriberId,e.MemberID,c.ServiceFrom,c.ServiceTo, ");
            updateSql.Append(" CASE WHEN e.categoryid IN( 'MED_DED', 'RX_DED' ) THEN deductible WHEN e.categoryid IN( 'MED_COINS', 'RX_COINS' ) THEN isnull(coins,0) WHEN e.categoryid IN( 'MED_COPAY', 'RX_COPAY' ) THEN copay ELSE 0 END AS ClaimAmount, ");
            updateSql.Append(" '' AS AccountTypeCode, '1' ClaimsCrossoverAutoPay, e.CategoryId,  ");
            updateSql.Append(" CASE c.ServiceType WHEN 'H' THEN CASE e.PayeeIndicator WHEN 'N' THEN '0' WHEN 'Y' THEN '1' END WHEN 'P' THEN '0' END AS PayProvider, ");
            updateSql.Append(" CASE c.ServiceType WHEN 'H' THEN CASE PayeeIndicator WHEN 'N' THEN '0' WHEN 'Y' THEN '1' END WHEN 'P' THEN '0' END AS ReimbursementMethod, ");
            updateSql.Append(" CASE c.ServiceType WHEN 'H' THEN c.ProviderNum WHEN 'P' THEN '' END AS ProviderNum, ");
            updateSql.Append(" '1' EnforceAccountEffectiveDates, c.Id, c.ClaimNumber + e.CategoryId ExternalClaimNumber, c.ProviderName, c.CarrierId + ';' + c.SourceClaimNumber AS Notes ");
            updateSql.Append(" FROM Claim c  ");
            updateSql.Append(" INNER JOIN Eligibility e  ");
            updateSql.Append(" ON e.TPAId = c.TPAId AND e.EIN = c.EIN AND c.Processed = 'Y' AND e.FilterType = 'Eligibility' ");
            updateSql.Append(" AND c.TPAId='").Append(tpaId).Append("' ");
            updateSql.Append(" AND (c.ServiceFrom >= e.BenefitEffectiveDate AND c.ServiceFrom <= e.BenefitTermDate) ");
            updateSql.Append("  AND ( ");
            updateSql.Append(" ( ");
            updateSql.Append(" c.PayorID = c.PatientSSN  ");
            updateSql.Append(" AND e.SubscriberSSN = c.PatientSSN  ");
            updateSql.Append(" AND (c.EmployeeFirstName = c.PatientFirstName AND c.EmployeeLastName = c.PatientLastName) ");
            updateSql.Append(" AND(e.MemberSSN = '' OR e.MemberSSN = NULL) ");
            updateSql.Append(" AND(e.MemberFirstName = '' OR e.MemberFirstName = NULL) ");
            updateSql.Append(" AND(e.MemberLastName = '' OR e.MemberLastName = NULL) ");
            updateSql.Append(" ) ");
            updateSql.Append(" OR(  ");
            updateSql.Append(" (c.PayorID != c.PatientSSN AND e.MemberSSN = c.PatientSSN AND e.MemberFirstName = c.PatientFirstName AND e.MemberLastName = c.PatientLastName) ");
            updateSql.Append(" OR ");
            updateSql.Append(" (c.PayorID != c.PatientSSN AND e.MemberFirstName = c.PatientFirstName AND e.MemberLastName = c.PatientLastName) ");
            updateSql.Append("  ) ");
            updateSql.Append(" ) ");
            updateSql.Append(" AND (( c.Servicetype = 'P' AND e.CategoryID IN( 'RX_COINS', 'RX_COPAY', 'RX_DED' )) OR ( c.Servicetype = 'H' AND e.CategoryID IN( 'MED_COINS', 'MED_COPAY', 'MED_DED' ))) ");
            return updateSql.ToString();

        }

<<<<<<< .mine

        public static string GenUpdateProcessedSqlForDepenedentNotCoveredClaimsUsingName(string tpaId)
=======
        public static string GenUpdateProcessedSqlForDependentNotCoveredClaimsUsingName(string tpaId)
>>>>>>> .r6311
        {

            StringBuilder updateSql = new StringBuilder();
<<<<<<< .mine
            updateSql.Append("update Claim set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_NOT_COVERED).Append("' ");
            updateSql.Append("where TPAId='").Append(tpaId).Append("' ");
            updateSql.Append("and Processed is null ");
            
            updateSql.Append("and ( ");
                updateSql.Append("( (PatientSSN is null or dbo.DecryptValue(PatientSSN)='') and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ) "); // dependent claim without SSN
                updateSql.Append("or ");
                updateSql.Append("(dbo.DecryptValue(PatientSSN)!='' and PatientSSN!=PayorId)  "); // dependent claim SSN
            updateSql.Append(") ");
=======
            updateSql.Append(" update Claim set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_NOT_COVERED).Append("' ");
            updateSql.Append(" where Processed is null ");
            updateSql.Append(" and dbo.DecryptValue(PatientFirstName)!='' ");
            updateSql.Append(" and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ");
            updateSql.Append(" AND ( NOT EXISTS( ");
            updateSql.Append(" SELECT * FROM Eligibility e ");
            updateSql.Append(" where e.TPAId='").Append(tpaId).Append("' ");
            updateSql.Append(" and e.FilterType='Eligibility' ");
            updateSql.Append(" and e.EIN = Claim.EIN ");
            updateSql.Append(" and e.TPAId = Claim.TPAId ");
            updateSql.Append(" and e.SubscriberSSN=Claim.PayorId ");
            updateSql.Append(" and (e.MemberFirstName=Claim.PatientFirstName and e.MemberLastName=Claim.PatientLastName) ");
            updateSql.Append(" AND ( e.CoverageType IN( 'Family', 'Spouse' ) ");
            updateSql.Append(" )) ");
            updateSql.Append("  OR (EXISTS( SELECT * FROM Eligibility e ");
            updateSql.Append(" where e.TPAId='").Append(tpaId).Append("' ");
            updateSql.Append(" and e.FilterType='Eligibility' ");
            updateSql.Append(" and e.EIN = Claim.EIN ");
            updateSql.Append(" and e.TPAId = Claim.TPAId ");
            updateSql.Append(" and e.SubscriberSSN=Claim.PayorId ");
            updateSql.Append(" and (e.SubscriberFirstName=Claim.PatientFirstName and e.SubscriberLastName=Claim.PatientLastName) ");
            updateSql.Append("  AND ( e.CoverageType = 'EmployeeOnly' ))) ");
            updateSql.Append("  ) ");
>>>>>>> .r6311


            updateSql.Append("and (  ");

                updateSql.Append("exists (select 1 from eligibility e ");
                updateSql.Append("where e.FilterType='Eligibility' ");
                updateSql.Append("and e.TPAId= Claim.TPAId ");
                updateSql.Append("and e.EIN= Claim.EIN ");
                updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");
                updateSql.Append("and e.CoverageType ='EmployeeOnly' ");
                updateSql.Append("and (dbo.DecryptValue(e.MemberId)='' or  e.MemberId=e.SubscriberId)) "); // employee SCC record

                updateSql.Append("or ");
    
                updateSql.Append("not exists (select 1 from eligibility e ");
                updateSql.Append("where e.FilterType='Eligibility' ");
                updateSql.Append("and e.TPAId= Claim.TPAId ");
                updateSql.Append("and e.EIN= Claim.EIN ");
                updateSql.Append("and e.SubscriberSSN = Claim.PayorId ");
                updateSql.Append("and (Claim.ServiceFrom >= e.BenefitEffectiveDate and Claim.ServiceFrom <= e.BenefitTermDate) ");
                updateSql.Append("and (e.MemberFirstName=Claim.PatientFirstName and e.MemberLastName=Claim.PatientLastName)) "); // dependent SCC record

            updateSql.Append(")  ");

            return updateSql.ToString();
        }


        //public static string GenUpdateProcessedSqlForDepenedentNotCoveredClaimsUsingName(string tpaId)
        //{

        //    StringBuilder updateSql = new StringBuilder();
        //    updateSql.Append(" update Claim set Processed = '").Append(PrimePay_Constants.CLAIM_PROCESSED_NOT_COVERED).Append("' ");
        //    updateSql.Append(" where TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append(" and Processed is null ");
        //    // PatientSSN is not available
        //    updateSql.Append(" and (PatientSSN is null or dbo.DecryptValue(PatientSSN) ='*' or  dbo.DecryptValue(PatientSSN)='UNKNOWN' or dbo.DecryptValue(PatientSSN)='') ");
        //    updateSql.Append(" and dbo.DecryptValue(PatientFirstName)!='' ");
        //    updateSql.Append(" and not (EmployeeFirstName=PatientFirstName and EmployeeLastName=PatientLastName) ");
        //    updateSql.Append(" AND ( NOT EXISTS( ");
        //    updateSql.Append(" SELECT * FROM Eligibility e ");
        //    updateSql.Append(" where e.TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append(" and e.FilterType='Eligibility' ");
        //    updateSql.Append(" and e.EIN = Claim.EIN ");
        //    updateSql.Append(" and e.TPAId = Claim.TPAId ");
        //    updateSql.Append(" and e.SubscriberSSN=Claim.PayorId ");
        //    updateSql.Append(" and (e.MemberFirstName=Claim.PatientFirstName and e.MemberLastName=Claim.PatientLastName) ");
        //    updateSql.Append(" AND ( e.CoverageType IN( 'Family', 'Spouse' ) ");
        //    updateSql.Append(" )) ");
        //    updateSql.Append("  OR (EXISTS( SELECT * FROM Eligibility e ");
        //    updateSql.Append(" where e.TPAId='").Append(tpaId).Append("' ");
        //    updateSql.Append(" and e.FilterType='Eligibility' ");
        //    updateSql.Append(" and e.EIN = Claim.EIN ");
        //    updateSql.Append(" and e.TPAId = Claim.TPAId ");
        //    updateSql.Append(" and e.SubscriberSSN=Claim.PayorId ");
        //    updateSql.Append(" and (e.MemberFirstName=Claim.PatientFirstName and e.MemberLastName=Claim.PatientLastName) ");
        //    updateSql.Append("  AND ( e.CoverageType = 'EmployeeOnly' ))) ");
        //    updateSql.Append("  ) ");


        //    return updateSql.ToString();
        //}

        public static string GenSelectSqlForManualClaims(string tpaId, string carrierId = null, string serviceType = null)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT a.TPAId, a.CarrierId, b.EmployerName, a.EIN, a.PayorId,");
            sql.Append("a.PatientFirstName, a.PatientSSN, a.PatientLastName, ");
            sql.Append("a.Id, a.ClaimNumber, a.ClaimRecordNum, a.AdjClaimNumber, a.SourceClaimNumber, ");
            sql.Append("CONVERT(varchar(10), a.CrossOverDate, 126) AS CrossOverDate, CONVERT(varchar(10), a.ServiceFrom, 126) AS ServiceFrom, CONVERT(varchar(10), a.ServiceTo, 126) AS ServiceTo, Processed, ");
            sql.Append("a.ServiceType, a.ReimbursementType, a.AdjustmentType, ");
            sql.Append("a.Copay, a.Deductible, a.CoIns, ");
            sql.Append("a.ProviderFirstName,a.ProviderLastName,a.ProviderName, ");
            sql.Append("b.PlanId,");
            sql.Append("a.LOB,a.XOFileName,");
            sql.Append("a.HasDummyClaimLineNumber, a.EmployeeFirstName, a.EmployeeLastName , b.EmployerName as EmployerNameInControl ");

            sql.Append("FROM Claim as a left join (select distinct TPAId, EIN, EmployerName, PlanId, MemberFirstName, MemberLastName, SubscriberFirstName, SubscriberLastName from Eligibility) as b ");
            sql.Append("on b.TPAId=a.TPAId and b.EIN=a.EIN ");

            sql.Append("AND (b.MemberFirstName=a.PatientFirstName and b.MemberLastName=a.PatientLastName) ");
            sql.Append("AND (b.SubscriberFirstName=a.PatientFirstName and b.SubscriberLastName=a.PatientLastName) ");

            sql.Append("WHERE a.TPAId='").Append(tpaId).Append("' ");
            if (!String.IsNullOrEmpty(carrierId))
            {
                sql.Append("AND CarrierId='").Append(carrierId).Append("' ");
            }
            if (!String.IsNullOrEmpty(serviceType))
            {
                sql.Append("AND a.ServiceType in ('").Append(serviceType).Append("')  ");
            }
            sql.Append("AND a.ProcessedDate is null  ");
            sql.Append("and a.Processed in ").Append(GetInClauseForManualClaims(tpaId));
            sql.Append("AND a.ClaimReceiptType = 'NOT DENIED' ");

            sql.Append("ORDER BY ");
            sql.Append("b.PlanId, a.ClaimNumber, a.ClaimRecordNum ");

            return sql.ToString();
        }
    }
}
