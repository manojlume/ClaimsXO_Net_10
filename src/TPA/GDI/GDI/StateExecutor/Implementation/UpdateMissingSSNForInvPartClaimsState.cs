using System;
using System.Text;
using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using log4net;
using CXCCore.Utility.CustomException;

namespace CXC.GDI.StateExecutor.Implementation
{

    class UpdateMissingSSNForInvPartClaimsState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(UpdateMissingSSNForInvPartClaimsState));

        private IDataHandler dh = DataHandler.Instance;
        protected string tpaId = null;
        protected string carrierId = null;
        protected string serviceType = null;
        protected string listOfCommaSeperatedUnknownSSNs;
        protected int noOfInitialCharactersForFirstNameMatch;
        protected int monthsToGoBackInHistory = 15;

        protected override int Run()
        {
            int status = 0;
            this.tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                StringBuilder processedMsg = null;
                string listOfEncryptedCommaSeparatedUnknownSSNs;
                
                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

               
                #endregion validate inputs

                //Get all the configured unknown SSNs  in the form of a string of comma seperated encrypted values.
                listOfEncryptedCommaSeparatedUnknownSSNs = GetlistOfEncryptedCommaSeparatedUnknownSSNs(listOfCommaSeperatedUnknownSSNs);

                int noOfClaimsUpdated = dh.UpdateData(GDI_SQLSource.GenUpdateSqlForPayorIdForInvalidParticipantClaims(tpaId, noOfInitialCharactersForFirstNameMatch, monthsToGoBackInHistory, listOfEncryptedCommaSeparatedUnknownSSNs.ToStringList()));
                processedMsg = new StringBuilder("No. of Claims in which SSN is updated using Eligibility Name Match : ").Append(noOfClaimsUpdated);
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
                 
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                status = -1;
            }
            return status;
        }

        public override void InitFromConfig()
        {
            base.InitFromConfig();

            string strNoOfInitialCharactersForFirstNameMatch = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, CoreConstants.CONFIG_STATE_GEN_MANUALEMPLOYEE_WITH_NAME_MATCH, GDI_Constants.CONFIG_PARAM_NO_OF_INITIAL_CHARS_TO_BE_CONSIDERED_FOR_NAME_MATCH, false);

            if (!String.IsNullOrEmpty(strNoOfInitialCharactersForFirstNameMatch))
            {
                noOfInitialCharactersForFirstNameMatch = Convert.ToInt16(strNoOfInitialCharactersForFirstNameMatch);
            }


            string strmonthsToGoBackInHistory = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, CoreConstants.CONFIG_STATE_GEN_MANUALEMPLOYEE_WITH_NAME_MATCH, GDI_Constants.CONFIG_PARAM_MONTHS_TO_GO_BACK_IN_HISTORY_FOR_EMPLOYEENAME_MATCH, false);

            if (!String.IsNullOrEmpty(strmonthsToGoBackInHistory))
            {
                monthsToGoBackInHistory = Convert.ToInt16(strmonthsToGoBackInHistory);
            }


            listOfCommaSeperatedUnknownSSNs = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, CoreConstants.CONFIG_STATE_GEN_MANUALEMPLOYEE_WITH_NAME_MATCH, GDI_Constants.CONFIG_PARAM_LIST_OF_UNKNOWN_SSN_FOR_NAME_MATCH, false);
             
        }


        private string GetlistOfEncryptedCommaSeparatedUnknownSSNs(string listOfCommaSeperatedUnknownSSNs)
        {
            string listOfEncryptedCommaSeparatedUnknownSSNs = string.Empty;
            string[] arrayOfUnknownSSNs = listOfCommaSeperatedUnknownSSNs.Split(','); 

            foreach (string unknownSSN in arrayOfUnknownSSNs)
            {
                if (string.IsNullOrEmpty(listOfEncryptedCommaSeparatedUnknownSSNs))
                {
                    listOfEncryptedCommaSeparatedUnknownSSNs = Helper.Encrypt(unknownSSN);
                }
                else
                {
                    listOfEncryptedCommaSeparatedUnknownSSNs = listOfEncryptedCommaSeparatedUnknownSSNs + "," + Helper.Encrypt(unknownSSN);
                }
            }
            return listOfEncryptedCommaSeparatedUnknownSSNs;
        }

    }
}
