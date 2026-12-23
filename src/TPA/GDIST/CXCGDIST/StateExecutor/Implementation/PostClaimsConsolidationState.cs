using CXC.GDIST.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Text;

namespace CXC.GDIST.StateExecutor.Implementation
{
    public class PostClaimsConsolidationState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PostClaimsConsolidationState));
        private string commaSeparatedUnknownSSNs;
        private int noOfInitialCharactersForFirstNameMatch;
        private int monthsToGoBackInHistory = 15;

        protected override int Run()
        {
            int status = 0;
            DataHandler dh = DataHandler.Instance;

            string tpaId = LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                StringBuilder processedMsg = null;

                #region validate inputs
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                #endregion validate inputs


                //Update Employee SSN for NOSUBSTANT CCs with Unknown or Missing SSNs
                IList<String> encryptedUnknownSSNs = GetEncryptedUnknownSSNs(commaSeparatedUnknownSSNs);
                int noOfClaimsUpdated = dh.UpdateData(GDIST_SQLSource.GenUpdateSSNForMissingOrUnknownEmployeeSSNInCC(tpaId, noOfInitialCharactersForFirstNameMatch, monthsToGoBackInHistory, encryptedUnknownSSNs));
                processedMsg = new StringBuilder("Employee SSN updated using name match  for ").Append(noOfClaimsUpdated).Append(" NOSUBSTANT CCs with missing or unknown SSNs.");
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


        private static IList<String> GetEncryptedUnknownSSNs(string commaSeparatedUnknownSSNs)
        {
            IList<String> encryptedUnknownSSNs = new List<String>();
            foreach (string unknownSSN in commaSeparatedUnknownSSNs.Split(','))
            {
                encryptedUnknownSSNs.Add(Helper.Encrypt(unknownSSN));

            }
            return encryptedUnknownSSNs;
        }


        public override void InitFromConfig()
        {
            base.InitFromConfig();

            string noOfInitialCharactersForFirstNameMatchStr = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, GDIST_Constants.CONFIG_STATE_UPDATE_MISSING_OR_UNKNOWN_EMPLOYEE_SSN, GDIST_Constants.CONFIG_PARAM_NO_OF_INITIAL_CHARS_OF_FIRST_NAME_TO_MATCH, false);

            if (!String.IsNullOrEmpty(noOfInitialCharactersForFirstNameMatchStr))
            {
                noOfInitialCharactersForFirstNameMatch = Convert.ToInt16(noOfInitialCharactersForFirstNameMatchStr);
            }

            string monthsToGoBackInHistoryStr = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, GDIST_Constants.CONFIG_STATE_UPDATE_MISSING_OR_UNKNOWN_EMPLOYEE_SSN, GDIST_Constants.CONFIG_PARAM_MONTHS_IN_HISTORY, false);

            if (!String.IsNullOrEmpty(monthsToGoBackInHistoryStr))
            {
                monthsToGoBackInHistory = Convert.ToInt16(monthsToGoBackInHistoryStr);
            }

            commaSeparatedUnknownSSNs = ParamReader.GetStateParamValue(this.LifeCycle.TPAId, this.LifeCycle.CarrierId, GDIST_Constants.CONFIG_STATE_UPDATE_MISSING_OR_UNKNOWN_EMPLOYEE_SSN, GDIST_Constants.CONFIG_PARAM_UNKNOWN_SSNS, false);

        }


        
    }
}