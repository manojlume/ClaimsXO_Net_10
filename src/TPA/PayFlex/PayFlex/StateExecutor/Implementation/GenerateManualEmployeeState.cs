using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System.Text;
using CXCCore.Enterprise.Implementation;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    class GenerateManualEmployeeState : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateManualEmployeeState));

        private ICollection<string> processedEmployeeSSNs = new HashSet<string>();


        protected override SqlWithParameters GetSelectSql()
        {
            return PayFlex_SQLSource.GenSelectSqlForManualEmployee(this.LifeCycle.TPAId);
        }


        protected override void MassageDataRow(DataRow drClaim)
        {
            string employeeSSN = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PARTICIPANT_SSN);

            if (!processedEmployeeSSNs.Contains(employeeSSN))
            {
                processedEmployeeSSNs.Add(employeeSSN);
            }
        }


        protected override void UpdateProcessedClaims(IDataHandler dh)
        {
            if (updateProcessedFlags && setProcessedDateOnly)
            {
                StringBuilder msg = new StringBuilder("Total no. of Employees whose Claims need to be updated: ").Append(processedEmployeeSSNs.Count);
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());

                int totalUpdateCountForProcessedClaims = 0;
                int subsetLength = 500;

                string subsetLengthstr = ParamReader.GetStateParamValue(tpaId, null, this.LifeCycle.State, PayFlex_Constants.CONFIG_PARAM_UPDATE_COUNT_OF_EMPLOYEES_PER_BATCH, false);
                if (!String.IsNullOrEmpty(subsetLengthstr))
                {
                    subsetLength = int.Parse(subsetLengthstr);
                }

                ICollection<string> processedEmployeeSSNsSubset = new HashSet<string>();
                for (int i = 0; i < processedEmployeeSSNs.Count; i = i + subsetLength)
                {

                    processedEmployeeSSNsSubset = processedEmployeeSSNs.Skip(i).Take(subsetLength).ToList();
                    msg = new StringBuilder("Updating Claims of ").Append(processedEmployeeSSNsSubset.Count).Append(" Employees in this batch");
                    log.Info(msg.ToString());
                    Console.WriteLine(msg.ToString());

                    int updateCountForProcessedClaims = dh.UpdateData(PayFlex_SQLSource.GenUpdateSqlForProcessedDateForManualEmployee(tpaId, processedEmployeeSSNsSubset));
                    totalUpdateCountForProcessedClaims = totalUpdateCountForProcessedClaims + updateCountForProcessedClaims;

                    msg = new StringBuilder("Updated Processed Date for " + updateCountForProcessedClaims + " Claim rows in this batch");
                    log.Info(msg.ToString());
                    Console.WriteLine(msg.ToString());
                }

                msg = new StringBuilder("Updated Processed Date for a total of " + totalUpdateCountForProcessedClaims + " Claim rows");
                log.Info(msg.ToString());
                Console.WriteLine(msg.ToString());
            }
        }

    }
}





