using CXC.GDI.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCCore.Utility.CustomException;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CXC.GDI.StateExecutor.Implementation
{


    class InsertTuftsPharmaClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertTuftsPharmaClaimState));
        private IDataHandler dh = DataHandler.Instance;

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {

            drClaim[CoreConstants.DBCOLUMN_PATIENT_ID] = Regex.Replace(Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_PATIENT_ID), " ", "");

            SetReimbursementType(drClaim);

        }


        private void SetReimbursementType(DataRow drClaim)
        {

            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            int documentSequenceNumber = Helper.GetIntValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_ADJ_NUMBER);

            if (documentSequenceNumber >= GDI_Constants.CLAIM_INDICATOR_FOR_TUFTS_PHARMA_DOC_SEQ_NBR_MIN && documentSequenceNumber <= GDI_Constants.CLAIM_INDICATOR_FOR_TUFTS_PHARMA_DOC_SEQ_NBR_MAX) //valid documentSequenceNumber
            {
                int recordStatusCode = Helper.GetIntValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);
                if (recordStatusCode == GDI_Constants.CLAIM_INDICATOR_FOR_TUFTS_PHARMA_RECORD_STATUS_PAID) //Paid
                {
                    if (documentSequenceNumber < GDI_Constants.CLAIM_INDICATOR_FOR_TUFTS_PHARMA_DOC_SEQ_NBR_NEW) //Not New
                    {
                        reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
                    }
                }
                else if (recordStatusCode == GDI_Constants.CLAIM_INDICATOR_FOR_TUFTS_PHARMA_RECORD_STATUS_REVERSED) //Reversed
                {
                    reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
                }
                else // invalid recordStatusCode
                {
                    string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                    StringBuilder errorMsg = new StringBuilder(GDI_Constants.MSG_INVALID_RECORD_STATUS_CODE).Append(": ").Append(recordStatusCode).Append(" for claim ").Append(claimNumber);
                    throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() });
                }
            }
            else 
            {
                string claimNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
                StringBuilder errorMsg = new StringBuilder(GDI_Constants.MSG_INVALID_DOCUMENT_SEQUENCE_NUMBER).Append(": ").Append(documentSequenceNumber).Append(" for claim ").Append(claimNumber);
                throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() });
            }

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;

        }
        
    }
}
