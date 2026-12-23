using System;
using System.Text;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using log4net;



namespace CXC.TASC.StateExecutor.Implementation
{
    public class AuditState : CXCCore.StateExecutor.Implementation.AuditState
    {
        IDataHandler dh = DataHandler.Instance;

        private static new readonly ILog log = LogManager.GetLogger(typeof(AuditState));

       
        protected override bool AppendToEmail(StringBuilder emailContent, DateTime auditReportDate, string dateColumnName)
        {
            return true;
        }
       

        
    }

}
