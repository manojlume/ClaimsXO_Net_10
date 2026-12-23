using CXC.Elevate.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System.Data;
using System.Text;

namespace CXC.Elevate.StateExecutor.Implementation
{
    public class InsertClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertClaimState));

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            drClaim[CoreConstants.DBCOLUMN_EIN] = Elevate_Constants.CLAIM_DEFAULT_EIN;
            SetServiceTypeCode(drClaim); //channel
            SetPatientGender(drClaim);
            SetPatientRelationshipToSubscriber(drClaim);
            SetInNetwork(drClaim);
            SetProviderState(drClaim);
        }


        protected static void SetProviderState(DataRow drClaim)
        {
            string providerState = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PROVIDER_STATE);
            drClaim[CoreConstants.DBCOLUMN_PROVIDER_STATE] = Elevate_Helper.GetStateMappedValue(providerState);
        }

        protected static void SetPatientGender(DataRow drClaim)
        {
            string gender = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_GENDER);
            drClaim[CoreConstants.DBCOLUMN_PATIENT_GENDER] = Elevate_Helper.GetGenderMappedValue(gender);
        }

        protected static void SetInNetwork(DataRow drClaim)
        {
            string inOrOutOfNetwork = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_IN_NETWORK);
            drClaim[CoreConstants.DBCOLUMN_IN_NETWORK] = Elevate_Helper.GetInOutNetworkCodesMappedValue(inOrOutOfNetwork);
        }

        protected static void SetPatientRelationshipToSubscriber(DataRow drClaim)
        {
            string patientRelationship = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_ID); //note: this assumes Patient Relationship code from feed is stored in Patient ID
            drClaim[CoreConstants.DBCOLUMN_DEPENDENCY_CODE] = Elevate_Helper.GetRelationshipCodesMappedValue(patientRelationship);
        }


        protected static void SetServiceTypeCode(DataRow drClaim)
        {
            string channel = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE);
            drClaim[CoreConstants.DBCOLUMN_SERVICE_CODE] = Elevate_Helper.GetChannelMappedValue(channel);
        }

    }




}
