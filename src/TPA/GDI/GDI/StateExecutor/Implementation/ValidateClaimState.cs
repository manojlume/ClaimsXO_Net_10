using System;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCSecurity.Source.Implementation;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.GDI.StateExecutor.Implementation
{
    public class ValidateClaimState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateClaimState));

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            Security cxcSecurity = new Security();

            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }



                StringBuilder processedMsg = null;

                //int updatedRecordCount = dh.UpdateData(SQLSource.GenUpdateProcessedSqlFoZeroAmtClaims(this.LifeCycle.TPAId));
                //processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_ZERO_AMOUNT).Append(" for ").Append(updatedRecordCount).Append(" claims.");
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);

                #region Filtering Dental and Vision Claims
                int updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForFilteringDentalAndVisionClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append(" for ").Append(updatedRecordCount).Append(" Dental and Vision claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                #endregion Filtering Dental and Vision Claims

                #region Denied claims
                //updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForFilteringDeniedClaims(tpaId));
                //processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_DENIED).Append(" for ").Append(updatedRecordCount).Append(" in LH1 claims.");
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);
                #endregion Denied claims


                #region NonParticipating Employer
                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNonParticipatingEmployer(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPATING_EMPLOYER).Append(" for ").Append(updatedRecordCount).Append(" non-participant employer in LH1 claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                #endregion NonParticipating Employer


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForInvalidPlanInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_INVALID_PLAN).Append(" for ").Append(updatedRecordCount).Append(" LH1 claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForMissingPayorIDInClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_MISSING_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" LH1 claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                #region NonParticipants

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNonParticipantEmployeeAndDependants(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" non-participant employee & dependant LH1 claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForAllNonParticipantDependantsUsingEIN(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" non-participant dependant LH1 claims using EIN match with Exclude flag set as 4.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForAllNonParticipantDependantsUsingSSN(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" non-participant dependant LH1 claims using SSN match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForAllNonParticipantDependantsUsingName(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" non-participant dependant LH1 claims using name match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNonParticipantListedDependantsUsingSSN(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" non-participant listed dependant LH1 claims using SSN match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNonParticipantListedDependantsUsingName(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" non-participant listed dependant LH1 claims using name match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNonParticipantListedDependantsWithoutSSNInFilterUsingName(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NON_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" non-participant listed dependant LH1 claims without SSN in Filter using name match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                #endregion NonParticipants


                #region Eligibility filter


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForInvalidParticipantClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_INVALID_PARTICIPANT).Append(" for ").Append(updatedRecordCount).Append(" non-eligible LH1 claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForInvalidLH1CodeClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_INVALID_LH1_CODE).Append(" for ").Append(updatedRecordCount).Append(" non-eligible employer code not in Eligibility filter.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);




                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForEmployeeOnlyCoveredClaimsInControlFileUsingSSN(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NO_DEPENDENT_COVERAGE).Append(" for ").Append(updatedRecordCount).Append(" Control File employee coverage only dependant LH1 claims using SSN match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForEmployeeOnlyCoveredClaimsUsingSSN(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NO_DEPENDENT_COVERAGE).Append(" for ").Append(updatedRecordCount).Append(" employee coverage only dependant LH1 claims using SSN match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForEmployeeOnlyCoveredClaimsUsingName(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NO_DEPENDENT_COVERAGE).Append(" for ").Append(updatedRecordCount).Append(" employee coverage only dependant LH1 claims using name match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                
                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForCoveredDependantClaimsWithoutSSNInFilterUsingName(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_COVERED_DEP_TEMP).Append(" for ").Append(updatedRecordCount).Append(" covered dependant LH1 claims without SSN in Filter using name match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNotCoveredDependantClaimsUsingSSN(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append(" for ").Append(updatedRecordCount).Append(" not covered dependant LH1 claims using SSN match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNotCoveredDependantClaimsUsingName(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(ClaimConstants.CLAIM_PROCESSED_NOT_COVERED).Append(" for ").Append(updatedRecordCount).Append(" not covered dependant LH1 claims using name match.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenResetProcessedSqlForCoveredDependantClaims(tpaId));
                processedMsg = new StringBuilder("Reset Processed ").Append(" for ").Append(updatedRecordCount).Append(" covered dependant LH1 claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                #endregion Eligibility filter



                //// flag covered employee claims as NONMATCH if PatientSSN matches with SubscriberSSN, but PatientName does not match with SubscriberName in elig
                //updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNameMisMatchForCoveredEmployeeClaims(tpaId));
                //processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NAME_NOT_MATCHING).Append(" for ").Append(updatedRecordCount).Append(" covered employee LH1 claims.");
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);

                //// flag covered dependent claims as NONMATCH if PatientSSN matches with MemberSSN, but PatientName does not match with MemberName in elig, or employee name does not match with SubcriberName in elig
                //updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForNameMisMatchForCoveredDependantClaims(tpaId));
                //processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_NAME_NOT_MATCHING).Append(" for ").Append(updatedRecordCount).Append(" covered dependant LH1 claims.");
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);


                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenUpdateProcessedSqlForExpiredPlanClaims(tpaId));
                processedMsg = new StringBuilder("Set Processed to ").Append(GDI_Constants.CLAIM_PROCESSED_SERVICE_DATE_FILTER).Append(" for ").Append(updatedRecordCount).Append(" LH1 claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);



            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
        }




    }
}
