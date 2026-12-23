
using System;
using System.Data;
using System.Text;
using CXCCore;
using CXCCore.Utility;
using log4net;
using CXCCore.Enterprise.Interface;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertAveraClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertAveraClaimState));

        #region init vars

        private static readonly string PATTERN_MEDICAL_CLAIMFILE = "_CLAIM_";
        private static readonly string PATTERN_MEMBERFILE = "_MBRS_";
                
        protected static string SCHEMA_MEMBER_FILE = "AveraMember_schema.xml";

        private static readonly string MEMBERSFILE_PAYORID = "MEMBER_ID";
        private static readonly string MEMBERSFILE_DEPCODE = "DEPCODE";
        private static readonly string MEMBERSFILE_EIN = "Company_Tax_ID";
        private static readonly string MEMBERSFILE_PATIENTFIRSTNAME = "FIRST_NAME";
        private static readonly string MEMBERSFILE_PATIENTLASTNAME = "LAST_NAME";
        private static readonly string MEMBERSFILE_PATIENTMIDDLEINITIAL = "MID_INIT";

        private DataTable dtMember = null;
        #endregion init vars


        protected override bool IsClaimFile(string sourceFileNameWithPath)
        {
            
            bool isClaimFile = false;
            string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
            if (sourceFileName.Contains(PATTERN_MEDICAL_CLAIMFILE))
            {
                isClaimFile = true;
            }
            return isClaimFile;
        }


        protected override void IntilializeDependencies(string claimFileNameWithPath, DataTable dtClaim, IDataHandler dh = null)
        {
            string folder = System.IO.Path.GetDirectoryName(claimFileNameWithPath);

            string sourceMemberFileName = claimFileNameWithPath.Replace(PATTERN_MEDICAL_CLAIMFILE, PATTERN_MEMBERFILE);
            dtMember = GetMemberTable(sourceMemberFileName, folder, tpaId, carrierId);
        }


        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            SetPatientDetails(drClaim, dtMember);
        }

        
        private DataTable GetMemberTable(string memberFileName, string folderName, string tpaId, string carrierId)
        {

            string memberFileNameWithPath = System.IO.Path.Combine(folderName, memberFileName);

            DataTable dtMember = Helper.ConvertClaimToDataTable(memberFileNameWithPath, CoreConstants.FILE_EXTN_TXT, SCHEMA_MEMBER_FILE, tpaId, carrierId);

            foreach (DataRow drMember in dtMember.Rows)
            {
                drMember[MEMBERSFILE_EIN] = Helper.RemoveHyphensAndSpaces(Convert.ToString(drMember[MEMBERSFILE_EIN]));
                drMember[MEMBERSFILE_PAYORID] = Helper.RemoveHyphensAndSpaces(Convert.ToString(drMember[MEMBERSFILE_PAYORID]));
            }

            return dtMember;
        }

        
        private void SetPatientDetails(DataRow drClaim, DataTable dtMember)
        {
            string payorId = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PAYOR_ID]);
            string dependencyCode = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PATIENT_DEPENDENCY_CODE]);
            string ein = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_EIN]);

            if (!String.IsNullOrEmpty(payorId) || !String.IsNullOrEmpty(dependencyCode) || !String.IsNullOrEmpty(ein))
            {
                StringBuilder filterExpression= new StringBuilder(MEMBERSFILE_PAYORID).Append(" = '").Append(payorId).Append("'");
                filterExpression.Append(" and ").Append(MEMBERSFILE_DEPCODE).Append(" = '").Append(dependencyCode).Append("'");
                filterExpression.Append(" and ").Append(MEMBERSFILE_EIN).Append(" = '").Append(ein).Append("'");

                DataRow[] drMembers=dtMember.Select(filterExpression.ToString());

                if (drMembers != null && drMembers.Length>0)
                {
                    drClaim[CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME] = drMembers[0][MEMBERSFILE_PATIENTFIRSTNAME];
                    drClaim[CoreConstants.DBCOLUMN_PATIENT_LAST_NAME] = drMembers[0][MEMBERSFILE_PATIENTLASTNAME];
                    drClaim[CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME] = drMembers[0][MEMBERSFILE_PATIENTMIDDLEINITIAL];
                }
                else
                {
                    StringBuilder errorMsg = new StringBuilder("Did not find matching ");
                    errorMsg.Append("MEMBER_ID(=").Append(payorId).Append("), ");
                    errorMsg.Append("DEPCODE(=").Append(dependencyCode).Append("), ");
                    errorMsg.Append("Company_Tax_ID(=").Append(ein).Append(") ");
                    errorMsg.Append("in Members File");
                    throw new ApplicationException(errorMsg.ToString());
                }

            }
            else
            {
                StringBuilder errorMsg = new StringBuilder("Unable to lookup Patient Info. ");
                errorMsg.Append("MEMBER_ID(=").Append(payorId).Append("), ");
                errorMsg.Append("or DEPCODE(=").Append(dependencyCode).Append("), ");
                errorMsg.Append("or Company_Tax_ID(=").Append(ein).Append(") ");
                errorMsg.Append("is null in input Claim file ");
                throw new ApplicationException(errorMsg.ToString());
            }

        }


    }
}
