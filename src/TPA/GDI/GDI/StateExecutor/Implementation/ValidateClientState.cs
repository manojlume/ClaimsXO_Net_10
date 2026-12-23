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
using System.Data;
using CXCCore.Utility.CustomException;

namespace CXC.GDI.StateExecutor.Implementation
{
    public class ValidateClientState : LifeCycleStateExecutor
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(ValidateClientState));

        protected override int Run()
        {
            int updateStatus = 0;
            IDataHandler dh = DataHandler.Instance;

        

            string tpaId = this.LifeCycle.TPAId;
            StringBuilder msg = new StringBuilder("TPAId= ").Append(tpaId);
            log.Info(msg.ToString());

            try
            {
                if (String.IsNullOrEmpty(tpaId))
                {
                    throw new CXCConfigException(CoreConstants.MSG_TPAID_NOT_SPECIFIED_IN_LIFECYCLE);
                }

                 
                #region Check for duplicate\multiple records in client for a group of EIN,CarrierId and startDate
                DataTable dtMultipleEmployerRecords = dh.GetDataTable(GDI_SQLSource.GenSelectEmployersWithMultipleRecords(tpaId));
                msg = new StringBuilder("No. of employers with more than one Plan Period with the same start date: ").Append(dtMultipleEmployerRecords.Rows.Count);
                Helper.LogAndOrWriteToConsole(log, msg);
                
                if (dtMultipleEmployerRecords.Rows.Count > 0)
                {
                    //note: we will not be sending email alert to TPA  for this client exception since we do not determine which employer is duplicate
                    throw new CXCDuplicateEmployerException(new CXCExceptionContext { IsAControlFile = true });
                }


                dtMultipleEmployerRecords = dh.GetDataTable(GDI_SQLSource.GenSelectEmployersWithOverlappingPlanPeriods(tpaId));
                msg = new StringBuilder("No. of employers with overlapping PlanPeriods: ").Append(dtMultipleEmployerRecords.Rows.Count);
                Helper.LogAndOrWriteToConsole(log, msg);
                if (dtMultipleEmployerRecords.Rows.Count > 0)
                {
                    //note: we will not be sending email alert to TPA  for this client exception since we do not determine which employer is duplicate
                    throw new CXCDuplicateEmployerException(new CXCExceptionContext { IsAControlFile = true });
                }
                #endregion  
                 
            }
            catch (CXCClientException ex)
            {
                Helper.TakeActionOnClientException(log, ex, this.LifeCycle);
                updateStatus = -1;
                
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
