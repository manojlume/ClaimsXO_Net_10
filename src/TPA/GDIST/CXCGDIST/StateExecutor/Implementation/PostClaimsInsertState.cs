using CXC.GDIST.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Text;

namespace CXC.GDIST.StateExecutor.Implementation
{
    public class PostClaimsInsertState : LifeCycleStateExecutor
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PostClaimsInsertState));
        private string commaSeparatedUnknownSSNs;
        private int noOfInitialCharactersForFirstNameMatch;
        private int monthsToGoBackInHistory = 15;
        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;

            string tpaId = LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }
                StringBuilder processedMsg = null;

                
                int updatedRecordCount = dh.UpdateData(GDIST_SQLSource.GenUpdateProcessedSqlForFilteringPharmaClaims(LifeCycle.TPAId));
                processedMsg = new StringBuilder("Set Status to ").Append(ClaimConstants.CLAIM_PROCESSED_HANDLED).Append(" for ").Append(updatedRecordCount).Append(" pharma claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                //GroupMap claims so at to use TPA Employer ID (instead of Carrier Employer ID)
                updatedRecordCount = dh.UpdateData(GDIST_SQLSource.UpdateEINBasedOnGroupMap(LifeCycle.TPAId));
                processedMsg = new StringBuilder("Updated EIN based on GroupMap for ").Append(updatedRecordCount).Append(" claims.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                //Update Employee SSN for Claims that are Consolidated but with Unknown or Missing SSNs
                IList<String> encryptedUnknownSSNs = GetEncryptedUnknownSSNs(commaSeparatedUnknownSSNs);
                int noOfClaimsUpdated = dh.UpdateData(GDIST_SQLSource.GenUpdateSSNForMissingOrUnknownEmployeeSSNInClaims(tpaId, noOfInitialCharactersForFirstNameMatch, monthsToGoBackInHistory, encryptedUnknownSSNs));
                processedMsg = new StringBuilder("Employee SSN updated using name match  for ").Append(noOfClaimsUpdated).Append(" claims that are consolidated but with missing or unknown SSNs.");
                log.Info(processedMsg.ToString());
                Console.WriteLine(processedMsg.ToString());
            }
            catch (Exception ex)
            {
                Helper.LogAndSendEmailAlertForException(log, ex, this.LifeCycle);
                updateStatus = -1;
            }

            return updateStatus;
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