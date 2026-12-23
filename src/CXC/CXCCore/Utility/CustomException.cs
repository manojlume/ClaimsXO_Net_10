using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace CXCCore.Utility.CustomException
{
  

    [Serializable]
    public class CXCException : System.ApplicationException
    {
        const string ERROR_MSG = "Unexpected error while processing";

        protected CXCExceptionContext exceptionContext = null;

        public override string Message 
        { 
            get 
            {
                if (exceptionContext != null && !String.IsNullOrEmpty(exceptionContext.Comment))
                    return String.Concat(base.Message, "\r\n", exceptionContext.Comment);
                else
                    return base.Message;
            }
                
        }

        public CXCException()
            : base(ERROR_MSG)
        {
        }

        public CXCException(CXCExceptionContext context): base(ERROR_MSG)
        {
            exceptionContext = context;
        }


        public CXCException(Exception innerException)
            : base(ERROR_MSG, innerException)
        {

        }


        public CXCException(CXCExceptionContext context, Exception innerException)
            : base(ERROR_MSG, innerException)
        {
            exceptionContext = context;
        }


         protected CXCException(string msg)
            : base(msg)
        {
        }

        protected CXCException(string msg, string comment)
            : base(msg)
        {
            exceptionContext = new CXCExceptionContext { Comment = comment };
        }

        
        protected CXCException(string msg, CXCExceptionContext context)
            : base(msg)
        {
            exceptionContext = context;
        }

        protected CXCException(string msg, Exception innerException)
            : base(msg, innerException)
        {
            
        }

        protected CXCException(string msg, CXCExceptionContext context, Exception innerException)
            : base(msg, innerException)
        {
            exceptionContext = context;
        }

        public CXCExceptionContext ExceptionContext { get {return exceptionContext;}  }

        //[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        //[Obsolete(DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
        //public override void GetObjectData(SerializationInfo info, StreamingContext context)
        //{
        //    if (info == null)
        //        throw new ArgumentNullException(nameof(info));

        //    info.AddValue("ErrorMessage", ERROR_MSG);
        //    if (exceptionContext != null)
        //    {
        //        info.AddValue("ExceptionContext", exceptionContext);
        //    }
        //    base.GetObjectData(info, context);
        //}



        
     }


    [Serializable]
    public class CXCConfigException : CXCException
    {
        const string ERROR_MSG = "Incorrect Configuration or MetaData";

     
         public CXCConfigException()
            : base(ERROR_MSG)
        {
        }


         public CXCConfigException(string comment)
             : base(ERROR_MSG)
         {
             exceptionContext = new CXCExceptionContext { Comment = comment };
         }
                

        public CXCConfigException(CXCExceptionContext context): base(ERROR_MSG)
        {
            exceptionContext = context;
        }
        
      

        public CXCConfigException(Exception innerException)
            : base(ERROR_MSG, innerException)
        {

        }


        public CXCConfigException(CXCExceptionContext context, Exception innerException)
            : base(ERROR_MSG, innerException)
        {
            exceptionContext = context;
        }


        public CXCConfigException(string comment, Exception innerException)
            : base(ERROR_MSG, innerException)
        {
            exceptionContext = new CXCExceptionContext { Comment = comment };
        }

     


    }


    [Serializable]
    public class CXCNotImplementedYetException : CXCException
    {
        const string ERROR_MSG = "Not Implemented Yet";

        public CXCNotImplementedYetException()
            : base(ERROR_MSG)
        {
        }
        
     

    }


    [Serializable]
    public abstract class CXCClientException : CXCException
    {
        const string ERROR_MSG = "Error processing feed";

        protected bool continueToNextFeed = false;
        protected bool sendEmailAlertToTPA = true;

        public bool ContinueToNextFeed
        {
            get { return continueToNextFeed; }
        }

#pragma warning disable 1692   // disable the ‘Invalid Number’ warning
#pragma warning disable S100 // Methods and properties should be named in PascalCase
        public bool SendEmailAlertToTPA(string tpaId)
#pragma warning restore S100 // Methods and properties should be named in PascalCase
#pragma warning restore 1692  // restore  the ‘Invalid Number’ warning
        {
            bool sendAlertInConfig = false;
            string sendAlertInConfigStr = ParamReader.GetStateParamValue(tpaId, null, CoreConstants.CONFIG_PARAM_ALERT_TPA, CoreConstants.CONFIG_PARAM_SEND);
            if (!String.IsNullOrEmpty(sendAlertInConfigStr))
            {
                sendAlertInConfig = Convert.ToBoolean(sendAlertInConfigStr);
            }
            return sendAlertInConfig && sendEmailAlertToTPA;
        }

        protected CXCClientException()
            : base(ERROR_MSG)
        {
        }

        protected CXCClientException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }


        protected CXCClientException(Exception innerException)
            : base(ERROR_MSG, innerException)
        {

        }


        protected CXCClientException(CXCExceptionContext context, Exception innerException)
            : base(ERROR_MSG, innerException)
        {
            exceptionContext = context;
        }


        protected CXCClientException(string msg)
            : base(msg)
        {
        }

        protected CXCClientException(string msg, string comment)
            : base(msg)
        {
            exceptionContext = new CXCExceptionContext { Comment = comment };
        }

        
        protected CXCClientException(string msg, CXCExceptionContext context)
            : base(msg)
        {
            exceptionContext = context;
        }

        protected CXCClientException(string msg, Exception innerException)
            : base(msg, innerException)
        {
            
        }

        protected CXCClientException(string msg, CXCExceptionContext context, Exception innerException)
            : base(msg, innerException)
        {
            exceptionContext = context;
        }

       

        //[securitypermission(securityaction.demand, serializationformatter = true)]
        //[obsolete(diagnosticid = "syslib0051", urlformat = "https://aka.ms/dotnet-warnings/{0}")]
        //public override void getobjectdata(serializationinfo info, streamingcontext context)
        //{
        //    if (info == null)
        //        throw new argumentnullexception(nameof(info));

        //    info.addvalue("errormessage", error_msg);
        //    base.getobjectdata(info, context);
        //}

      


        
    }


    [Serializable]
    public class CXCFileParseException : CXCClientException
    {
        const string ERROR_MSG = "Unable to parse file";

          public CXCFileParseException()
            : base(ERROR_MSG)
        {
        }



        public CXCFileParseException(CXCExceptionContext context): base(ERROR_MSG)
        {
            exceptionContext = context;
        }


        public CXCFileParseException(Exception innerException)
            : base(ERROR_MSG, innerException)
        {

        }

        public CXCFileParseException(CXCExceptionContext context, Exception innerException)
            : base(ERROR_MSG, innerException)
        {
            exceptionContext = context;
        }





        
    }


    [Serializable]
    public class CXCDuplicateFeedException : CXCClientException
    {
        const string ERROR_MSG = "Duplicate Feed";

        public CXCDuplicateFeedException()
            : base(ERROR_MSG)
        {
            continueToNextFeed = true;
        }


       
        public CXCDuplicateFeedException(CXCExceptionContext context): base(ERROR_MSG)
        {
            exceptionContext = context;
            continueToNextFeed = true;
        }



       
    }




    [Serializable]
    public class CXCDuplicateEmployerException : CXCClientException
    {
        const string ERROR_MSG = "Duplicate Employer";

        public CXCDuplicateEmployerException()
            : base(ERROR_MSG)
        {
            sendEmailAlertToTPA = false;
        }

    
        public CXCDuplicateEmployerException(CXCExceptionContext context): base(ERROR_MSG)
        {
            exceptionContext = context;
            sendEmailAlertToTPA = false;
        }




    }


    [Serializable]
    public class CXCInvalidDateException : CXCClientException
    {
        const string ERROR_MSG = "Invalid Date";

        public CXCInvalidDateException( )
            : base(ERROR_MSG)
        {
        }


        public CXCInvalidDateException(CXCExceptionContext context): base(ERROR_MSG)
        {
            exceptionContext = context;
        }



       

      
    }


    [Serializable]
    public class CXCInvalidAmountException : CXCClientException
    {
        const string ERROR_MSG = "Invalid Amount";

        public CXCInvalidAmountException()
            : base(ERROR_MSG)
        {
        }


        public CXCInvalidAmountException(CXCExceptionContext context)
              : base(ERROR_MSG)
        {
            exceptionContext = context;
        }
        
        public CXCInvalidAmountException(Exception innerException)
            : base(ERROR_MSG, innerException)
        {

        }

        public CXCInvalidAmountException(CXCExceptionContext context, Exception innerException)
            : base(ERROR_MSG, innerException)
        {
            exceptionContext = context;
        }



       
    }


    [Serializable]
    public class CXCInvalidChannelException : CXCClientException
    {
        const string ERROR_MSG = "Invalid Channel";

        public CXCInvalidChannelException()
            : base(ERROR_MSG)
        {
        }


        public CXCInvalidChannelException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }


       
    }
    
    
    [Serializable]
    public class CXCInvalidCarrierException : CXCClientException
    {
        const string ERROR_MSG = "Invalid Carrier";

        public CXCInvalidCarrierException()
            : base(ERROR_MSG)
        {
        }


        public CXCInvalidCarrierException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }
       


       
    }


   

    [Serializable]
    public class CXCInvalidClaimNumberException : CXCClientException
    {
        const string ERROR_MSG = "Invalid Claim Number";

        public CXCInvalidClaimNumberException()
            : base(ERROR_MSG)
        {
        }


        public CXCInvalidClaimNumberException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }


        public CXCInvalidClaimNumberException(Exception innerException)
            : base(ERROR_MSG, innerException)
        {

        }

        public CXCInvalidClaimNumberException(CXCExceptionContext context, Exception innerException)
            : base(ERROR_MSG, innerException)
        {
            exceptionContext = context;
        }

    }

    

    [Serializable]
    public class CXCInvalidCoverageEndException : CXCClientException
    {
        const string ERROR_MSG = "Invalid Coverage End";

        public CXCInvalidCoverageEndException()
            : base(ERROR_MSG)
        {
        }


        public CXCInvalidCoverageEndException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }


        
    }


    [Serializable]
    public class CXCInvalidProviderException : CXCClientException
    {
        const string ERROR_MSG = "Invalid Provider";

        public CXCInvalidProviderException()
            : base(ERROR_MSG)
        {
        }


        public CXCInvalidProviderException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }




    }



    [Serializable]
    public class CXCInvalidReimbursementTypeException : CXCClientException
    {
        const string ERROR_MSG = "Invalid Reimbursement Type";

        public CXCInvalidReimbursementTypeException()
            : base(ERROR_MSG)
        {
        }


        public CXCInvalidReimbursementTypeException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }



        
    }


   
    [Serializable]
    public class CXCMissingEINException : CXCClientException
    {
        const string ERROR_MSG = "Missing Employer/Group ID";

        public CXCMissingEINException()
            : base(ERROR_MSG)
        {
            continueToNextFeed = true;
        }



        public CXCMissingEINException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            continueToNextFeed = true;
            exceptionContext = context;
        }



        
    }


    [Serializable]
    public class CXCMissingChannelException : CXCClientException
    {
        const string ERROR_MSG = "Missing Channel";

        public CXCMissingChannelException()
            : base(ERROR_MSG)
        {
        }


        public CXCMissingChannelException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }




    }


    [Serializable]
    public class CXCMissingServiceDateException : CXCClientException
    {
        const string ERROR_MSG = "Invalid/Missing Service Date";

        public CXCMissingServiceDateException()
            : base(ERROR_MSG)
        {
        }

          public CXCMissingServiceDateException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }


       
    }
  

    [Serializable]
    public class CXCMissingCoverageStartException : CXCClientException
    {
        const string ERROR_MSG = "Missing Coverage Start";

        public CXCMissingCoverageStartException()
            : base(ERROR_MSG)
        {
        }


          public CXCMissingCoverageStartException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }



       
    }



    [Serializable]
    public class CXCMissingCoverageEndException : CXCClientException
    {
        const string ERROR_MSG = "Missing Coverage End";

        public CXCMissingCoverageEndException()
            : base(ERROR_MSG)
        {
        }


          public CXCMissingCoverageEndException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }



    }



    [Serializable]
    public class CXCMissingProviderException : CXCClientException
    {
        const string ERROR_MSG = "Missing Provider";

        public CXCMissingProviderException()
            : base(ERROR_MSG)
        {
        }

           public CXCMissingProviderException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }



    }


    [Serializable]
    public class CXCUnsupportedCarrierException : CXCClientException
    {
        const string ERROR_MSG = "Unsupported Carrier";

        public CXCUnsupportedCarrierException()
            : base(ERROR_MSG)
        {
        }

         public CXCUnsupportedCarrierException(CXCExceptionContext context)
            : base(ERROR_MSG)
        {
            exceptionContext = context;
        }



         
    }





    [Serializable]
    public class CXCMissingEnrollmentFeedException : CXCClientException
    {
        const string ERROR_MSG = "Missing Enrollment Feed For";

        public CXCMissingEnrollmentFeedException()
            : base(ERROR_MSG)
        {
            
        }



        public CXCMissingEnrollmentFeedException(CXCExceptionContext context) : base(ERROR_MSG)
        {
            exceptionContext = context;
            
        }




    }


    public class CXCExceptionContext
    {

        public string FileNameWithPath { get; set; }
        public int? RowNumber { get; set; }
        public string Carrier { get; set; }
        public string Channel { get; set; }

        
#pragma warning disable 1692   // disable the ‘Invalid Number’ warning
#pragma warning disable S100 // Methods and properties should be named in PascalCase
        public string EIN { get; set; }
#pragma warning restore S100 // Methods and properties should be named in PascalCase
#pragma warning restore 1692  // restore  the ‘Invalid Number’ warning

    
        public string ClaimNumber { get; set; }
        public string TransactionId { get; set; }
        public string ReimbursementType { get; set; }
        public string Provider { get; set; }
        public string Amount { get; set; }
        public string Date { get; set; }
        public bool IsAControlFile { get; set; }
        public string Comment { get; set; }

     
        public override string ToString()
        {
            StringBuilder context = new();
            
            if (!String.IsNullOrEmpty(Comment))
            {
                context.Append("\r\n Error: ").Append(Comment);
            }


            if (!String.IsNullOrEmpty(FileNameWithPath))
            {
                context.Append("\r\n File Name: ").Append(System.IO.Path.GetFileName(FileNameWithPath));
            }

            if (RowNumber!=null)
            {
                context.Append("\r\n Row Number: ").Append(RowNumber);
            }

            if (!String.IsNullOrEmpty(Carrier))
            {
                context.Append("\r\n Carrier: ").Append(Carrier);
            }

            if (!String.IsNullOrEmpty(Channel))
            {
                context.Append("\r\n Channel: ").Append(Channel);
            }
         
            if (!String.IsNullOrEmpty(EIN))
            {
                context.Append("\r\n EIN: ").Append(EIN);
            }

            if (!String.IsNullOrEmpty(ClaimNumber))
            {
                context.Append("\r\n Claim Number: ").Append(ClaimNumber);
            }

            if (!String.IsNullOrEmpty(TransactionId))
            {
                context.Append("\r\n Transaction ID: ").Append(TransactionId);
            }

            if (!String.IsNullOrEmpty(ReimbursementType))
            {
                context.Append("\r\n Reimbursement Type: ").Append(ReimbursementType);
            }
        
            if (!String.IsNullOrEmpty(Provider))
            {
                context.Append("\r\n Provider: ").Append(Provider);
            }
         
         
            if (!String.IsNullOrEmpty(Amount))
            {
                context.Append("\r\n Amount: ").Append(Amount);
            }
         

            if (!String.IsNullOrEmpty(Date))
            {
                context.Append("\r\n Date: ").Append(Date);
            }

         
            return context.ToString();
        }
       
        
    }
  
}
