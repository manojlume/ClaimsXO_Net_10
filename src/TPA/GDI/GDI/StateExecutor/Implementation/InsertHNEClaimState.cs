using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.GDI.StateExecutor.Implementation
{
    public class InsertHNEClaimState : CXC.GDI.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertHNEClaimState));

        private static readonly string PATTERN_FILE_CLAIM = "_CLAIM_";
        private static readonly string PATTERN_FILE_ENROLLMENT = "_ENROLL_";
        private static readonly string SCHEMA_ENROLLMENT_FILE = "HealthNewEngland_Enrollment_schema.xml";


        private static readonly string ENROLLMENT_COLUMN_NAME_EMPLOYEE_ID = "CONTRACT_ID";
        private static readonly string ENROLLMENT_COLUMN_NAME_MEMBER_ID = "MEMBER_ID";
        private static readonly string ENROLLMENT_COLUMN_NAME_EMPLOYEE_SSN = "CONTRACT_SSN";
        private static readonly string ENROLLMENT_COLUMN_NAME_MEMBER_SSN = "MEMBER_SSN";

        private DataTable dtEnrollment = null;



        protected override bool IsClaimFile(string sourceFileNameWithPath)
        {

            bool isClaimFile = false;
            string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
            if (sourceFileName.Contains(PATTERN_FILE_CLAIM))
            {
                isClaimFile = true;
            }
            return isClaimFile;
        }




        protected override void IntilializeDependencies(string claimFileNameWithPath, DataTable dtClaim, IDataHandler dh = null)
        {
            string folder = System.IO.Path.GetDirectoryName(claimFileNameWithPath);
            string claimFileName = System.IO.Path.GetFileName(claimFileNameWithPath);

            string enrollmentFileName  = claimFileName.Replace(PATTERN_FILE_CLAIM, PATTERN_FILE_ENROLLMENT, true, null);
            string enrollmentFileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(enrollmentFileName);
            string enrollmentFileNameWithoutExtensionWithoutTimeStamp = enrollmentFileNameWithoutExtension.Substring(0, 25); //GDI_HNE_ENROLL_P_yyyyMMdd 
            string enrollmentFileNamePattern = String.Concat(enrollmentFileNameWithoutExtensionWithoutTimeStamp, "*", System.IO.Path.GetExtension(enrollmentFileName));
            if (Directory.GetFiles(folder, enrollmentFileNamePattern).Length ==0)
            {
                throw new CXCMissingEnrollmentFeedException(new CXCExceptionContext {Carrier = carrierId });
            }
            dtEnrollment = GetEnrollments(folder, enrollmentFileNamePattern);
        }


       

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetServiceType(drClaim);
            SetClaimNumber(drClaim);
            SetEmployeeAndPatientSSN(drClaim);
            SetReimbursementType(drClaim);
            drClaim[CoreConstants.DBCOLUMN_EIN] = drClaim[CoreConstants.DBCOLUMN_LOCATION];
        }

        private DataTable GetEnrollments(string path, string enrollmentFileNamePattern)
        {
            string enrollmentFileNameWithPath;
            try
            {
                enrollmentFileNameWithPath = Directory.EnumerateFiles(path, enrollmentFileNamePattern).First(); //note: intentionally using First() instead of Single() so that we are able to process the Claim feed even if there is more than one Enrollment files corresponding to Claim feed are uploaded by mistake
                Helper.LogAndOrWriteToConsole(log, String.Concat("Processing Enrollment file ", System.IO.Path.GetFileName(enrollmentFileNameWithPath)));
            }
            catch (Exception e)
            {
                string errorMsg = String.Concat("Missing Enrollment file with pattern ", enrollmentFileNamePattern, " in ", path, " folder");
                throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() }, e);
 
            }

            DataTable dtEnrollment = Helper.ConvertClaimToDataTable(enrollmentFileNameWithPath, CoreConstants.FILE_EXTN_TXT, SCHEMA_ENROLLMENT_FILE, this.tpaId, this.carrierId);
            return dtEnrollment;
        }

        private static void SetServiceType(DataRow drClaim)
        {
            string channel = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE); 
            if (channel.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_HEALTH_NEW_ENGLAND_CLAIM_TYPE_MEDICAL))
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            }
            else if (channel.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_HEALTH_NEW_ENGLAND_CLAIM_TYPE_PHARMA))
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }

        }
       
        private static void SetClaimNumber( DataRow drClaim)
        {
            string channel = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);
            string serviceLineId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_2);
            if (channel.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH))
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = drClaim[CoreConstants.DBCOLUMN_USER_DEFINED_1];
                if (!String.IsNullOrEmpty(serviceLineId))
                {
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER] = serviceLineId.Substring(14, 2);
                    drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER] = serviceLineId.Substring(12, 2);
                }
            }
            else // pharma
            {
                drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER] = serviceLineId;
            }

            //There is no direct mapping for ClaimNumber.
            //If there is no direct mapping for ClaimNumber, SourceClaimNumber will be null in db 
            //If SourceClaimNumber is null in db, LH1 writer will assume that we are using a dummy ClaimNumber and will therefore not include ClaimNumber in LH1 xml
            //So we need to explicitly set SourceClaimNumber
            drClaim[CoreConstants.DBCOLUMN_SOURCE_CLAIM_NUMBER] = serviceLineId;
        }


        private DataRow GetEnrollmentForPatient(string employeeId, string patientId)
        {
            DataRow drEnrollment = null;
            DataRow[] drEnrollments = null;
            string filterExpression = String.Concat(ENROLLMENT_COLUMN_NAME_EMPLOYEE_ID, " = '", employeeId, "' "); //note: Employee ID in Enrollment does not include the 2 digit relationship code suffix
            if (!String.IsNullOrEmpty(patientId))
            {
                filterExpression = String.Concat(filterExpression, " and ", ENROLLMENT_COLUMN_NAME_MEMBER_ID, " = '", patientId, "' ");
                drEnrollments = dtEnrollment.Select(filterExpression);
            }
            

            if (drEnrollments.Length >0)
            {
                drEnrollment = drEnrollments[0]; // this row is the exact patient row in Enrollment
            }
            else
            {
                filterExpression = String.Concat(ENROLLMENT_COLUMN_NAME_EMPLOYEE_ID, " = '", employeeId, "' ");
                drEnrollments = dtEnrollment.Select(filterExpression);
                if (drEnrollments.Length > 0)
                {
                    drEnrollment = drEnrollments[0]; // this row is either the employee row or another dependent row but for the same as the patient
                    drEnrollment[ENROLLMENT_COLUMN_NAME_MEMBER_SSN] = DBNull.Value; // we need to reset Member SSN because this row is that of a Employee or of a different Dependent of the Employee in Enrollment
                }
                else
                {
                    string msg = String.Concat("Did not find Enrollment record for Employee ID ", employeeId, " and Patient ID ", patientId, " in Enrollment file");
                    Console.WriteLine(msg);
                    log.Warn(msg);
                }
            }

            return drEnrollment;
        }


        private void SetEmployeeAndPatientSSN(DataRow drClaim)
        {
            string employeeId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SUBSCRIBER_ID);
            if (!String.IsNullOrEmpty(employeeId))
            {
                string patientId = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_ID);
                DataRow drEnrollment = GetEnrollmentForPatient(employeeId.Substring(0, 9), patientId);
                if (drEnrollment != null)
                {
                    string memberSSN = Helper.GetStringValue(drEnrollment, ENROLLMENT_COLUMN_NAME_MEMBER_SSN);

                    drClaim[CoreConstants.DBCOLUMN_PAYOR_ID] = Helper.GetStringValue(drEnrollment, ENROLLMENT_COLUMN_NAME_EMPLOYEE_SSN);
                    if (!String.IsNullOrEmpty(patientId) && !String.IsNullOrEmpty(memberSSN))
                    {
                        drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN] = memberSSN;
                    }
                }
            }

        }

        private static void SetReimbursementType(DataRow drClaim)
        {
            if(!drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE].Equals(ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL))
            {
                string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
                if (adjustmentType.Equals(GDI_Constants.CLAIM_INDICATOR_FOR_HEALTH_NEW_ENGLAND_REIMBURSEMENTTYPE_ADJUSTMENT))
                {
                    drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                }
            }
        }

       
    }
}
