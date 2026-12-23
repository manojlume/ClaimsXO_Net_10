//using System;
//using System.Data;
//using System.Text;
//using CXCCore.Enterprise.Implementation;
//using CXCCore.Enterprise.Interface;
//using CXCCore.Utility;
////using CXCFaxer.Source.Implementation;
////using CXCFaxer.Source.Interface;
////using CXCFaxer.Source.Model;
//using log4net;
//using CXCCore.Utility.CustomException;



//namespace CXCCore.StateExecutor.Implementation
//{
//    public class CheckFaxStatusState : LifeCycleStateExecutor
//    {

//        protected static readonly ILog log = LogManager.GetLogger(typeof(CheckFaxStatusState));
       
//        protected string userId = null;
//        protected string password = null;

//        protected override int Run()
//        {
//            int status = 0;
//            IDataHandler dh = DataHandler.Instance;
//            StringBuilder processedMsg = null;

//            #region get pending faxes
//            SqlWithParameters sqlWithParameters = GetSelectSql();
//            DataTable dtFax = GetData(dh, sqlWithParameters);
//            processedMsg = new StringBuilder("No. of Pending Faxes : ").Append(dtFax.Rows.Count);
//            log.Info(processedMsg);
//            Console.WriteLine(processedMsg);
//            #endregion get pending faxes

//            UpdateStatus(dh, dtFax);

//            return status;

//        }


//        private void UpdateStatus(IDataHandler dh, DataTable dtFax)
//        {
//            StringBuilder processedMsg = null;

//            int pendingCount = 0;
//            int successCount = 0;
//            int errorCount = 0;
                       

//            foreach (DataRow drFax in dtFax.Rows)
//            {
//                int faxId = Helper.GetIntValue(drFax, CoreConstants.DBCOLUMN_FAX_ID);

//                DetermineFaxStatus(drFax);


//                string newStatus = Helper.GetStringValue(drFax, CoreConstants.DBCOLUMN_STATUS);
//                string newStatusCode = Helper.GetStringValue(drFax, CoreConstants.DBCOLUMN_STATUS_CODE);

//                if (String.Compare(newStatus, ClaimConstants.CLAIM_P2PSTATUS_PENDING) == 0)
//                {
//                    pendingCount++;
//                }
//                else if (String.Compare(newStatus, ClaimConstants.CLAIM_P2PSTATUS_SUCCESS) == 0)
//                {
//                    successCount++;
//                }
//                else if (String.Compare(newStatus, ClaimConstants.CLAIM_P2PSTATUS_ERROR) == 0)
//                {
//                    errorCount++;
//                }
                
//                //update Fax status 
//                dh.UpdateData(SQLSource.GenUpdateStatusSqlForFax(faxId, newStatus, newStatusCode, ClaimConstants.CLAIM_P2PSTATUS_PENDING));
//                processedMsg = new StringBuilder("Set Status to ").Append(newStatus).Append(" for Fax#: ").Append(faxId);
//                log.Info(processedMsg);
//                Console.WriteLine(processedMsg);
//            }


//            processedMsg = new StringBuilder("No. of Faxes still pending: ").Append(pendingCount);
//            processedMsg.Append("\nNo. of Faxes set to status ").Append(ClaimConstants.CLAIM_P2PSTATUS_SUCCESS).Append(": ").Append(successCount);
//            processedMsg.Append("\nNo. of Faxes set to status ").Append(ClaimConstants.CLAIM_P2PSTATUS_ERROR).Append(": ").Append(errorCount);
//            log.Info(processedMsg);
//            Console.WriteLine(processedMsg);
              
//        }


//        private void DetermineFaxStatus(DataRow drFax)
//        {
//           StringBuilder processedMsg = null;
//           int faxId = Helper.GetIntValue(drFax, CoreConstants.DBCOLUMN_FAX_ID);

//           string  transactionId = Helper.GetStringValue(drFax, CoreConstants.DBCOLUMN_TRANSACTION_ID);
//           processedMsg = new StringBuilder("Checking for status for Fax ID = ").Append(faxId).Append(" and Transaction ID = ").Append(transactionId);
//           log.Info(processedMsg);
//           Console.WriteLine(processedMsg);

//           int maxItems = 1;

//           QueryRequest request = new QueryRequest();
//           request.TransactionId = transactionId;
//           request.MaxItems = maxItems;
//            IFaxer faxer = Faxer.Instance;
//            QueryResponse queryResponse = faxer.GetFaxStatus(request);


//            if (queryResponse.ResultCode == 0)
//           {
//               int statusCode = queryResponse.StatusCode;
//               string status = ClaimConstants.CLAIM_P2PSTATUS_PENDING;

//               if (statusCode == 0)
//               {
//                   status = ClaimConstants.CLAIM_P2PSTATUS_SUCCESS;
//               }
//               else if (statusCode > 0) //error
//               {
//                   status = ClaimConstants.CLAIM_P2PSTATUS_ERROR;
//               }

//               drFax[CoreConstants.DBCOLUMN_STATUS] = status;
//               drFax[CoreConstants.DBCOLUMN_STATUS_CODE] = statusCode;
                             
//           }
//           else //error querying
//           {
//               processedMsg = new StringBuilder(CoreConstants.MSG_ERROR_QUERYING_FAX).Append(". Error Code: ").Append(queryResponse.ResultCode).Append(" for Fax ID: ").Append(faxId);
//               processedMsg.Append(" and Transaction ID: ").Append(transactionId);
//               log.Error(processedMsg);
//               Console.WriteLine(processedMsg);
//               throw new CXCException(new CXCExceptionContext { Comment = processedMsg.ToString() });
//           }


           
//       }


//        protected SqlWithParameters GetSelectSql()
//        {
//            return SQLSource.GenSelectSqlForPendingFaxes();
//        }


//        private static DataTable GetData(IDataHandler dh, SqlWithParameters sqlWithParameters)
//        {
//            DataTable dtData = dh.GetDataTable(sqlWithParameters);
//            return dtData;
//        }
      

     
//    }

    
//}