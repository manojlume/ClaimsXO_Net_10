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
    public class PrepareForClaimReProcState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(PrepareForClaimReProcState));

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
                int updatedRecordCount = 0;

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenResetClaimSqlForNonParticipantEmployeeUsingSSN(tpaId));
                processedMsg = new StringBuilder("Reset ").Append(updatedRecordCount).Append(" claims belonging to employees listed in Reset filter using SSN.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);


                //updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenResetClaimSqlForNonParticipantEmployeeUsingName(tpaId));
                //processedMsg = new StringBuilder("Reset ").Append(updatedRecordCount).Append(" claims belonging to employees listed in Reset filter using Name.");
                //Console.WriteLine(processedMsg);
                //log.Info(processedMsg);

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenResetClaimSqlForNonParticipantEmployeeUsingSubscriberName(tpaId));
                processedMsg = new StringBuilder("Reset ").Append(updatedRecordCount).Append(" claims belonging to employees using name in claim file");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);

                updatedRecordCount  = dh.UpdateData(GDI_SQLSource.GenResetClaimSqlForNonParticipantListedDependentUsingSSN(this.LifeCycle.TPAId));
                processedMsg = new StringBuilder("Reset ").Append(updatedRecordCount).Append(" claims belonging to dependents listed in Reset filter using SSN.");
                Console.WriteLine(processedMsg);
                log.Info(processedMsg);
                                
                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenResetClaimSqlForNonParticipantListedDependentUsingName(tpaId));
                processedMsg = new StringBuilder("Reset ").Append(updatedRecordCount).Append(" claims belonging to dependents listed in Reset filter using name.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());

                updatedRecordCount = dh.UpdateData(GDI_SQLSource.GenResetClaimSqlForNonParticipantListedDependentWithoutSSNinFilterUsingName(tpaId));
                processedMsg = new StringBuilder("Reset ").Append(updatedRecordCount).Append(" claims belonging to dependents listed without SSN  in Reset filter by using name.");
                Console.WriteLine(processedMsg.ToString());
                log.Info(processedMsg.ToString());
 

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
