using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using log4net;
using CXCCore.Utility;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class InsertHCSCClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(InsertHCSCClaimState));

        protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
            DataTable dtClaimFeed = Helper.ConvertClaimToDataTable(sourceFile, fileExtn, layoutFile, tpaId, carrierId);

            SetAmountColumn(dtClaimFeed);

            dh.GetTableColumns(dtClaimFeed, mapType);

            DataTable dtClaim = DataModelHandler.MakeClaimsTable();
            dh.FillDataTable(dtClaimFeed, dtClaim, dateFormatInSourceFile);

            return dtClaim;

        }

        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            PayFlex_Helper.SeparateMiddleNameFromFirstName(drClaim, CoreConstants.DBCOLUMN_EMPLOYEE_FIRST_NAME, CoreConstants.DBCOLUMN_EMPLOYEE_MIDDLE_NAME);
            PayFlex_Helper.SeparateMiddleNameFromFirstName(drClaim, CoreConstants.DBCOLUMN_PATIENT_FIRST_NAME, CoreConstants.DBCOLUMN_PATIENT_MIDDLE_NAME);
            SetServiceType(drClaim);
            SetReimbursementType(drClaim);

        }


        private void SetAmountColumn(DataTable dtClaimFeed)
        {
            List<string> columnNames = new List<string>();

            columnNames.Add(PayFlex_Constants.COLUMN_FSA_PATIENT_RESP_AMT);
            columnNames.Add(PayFlex_Constants.COLUMN_FSA_TOTAL_BILL_CHARGE);
            columnNames.Add(PayFlex_Constants.COLUMN_FSA_TOTAL_BENEFIT_PAID_AMOUNT);
            columnNames.Add(PayFlex_Constants.COLUMN_FSA_TOTAL_CLAIM_DEDUCTIBLE);
            columnNames.Add(PayFlex_Constants.COLUMN_FSA_TOTAL_COPAY);
            columnNames.Add(PayFlex_Constants.COLUMN_FSA_TOTAL_COINS);

            foreach (DataRow dr in dtClaimFeed.Rows)
            {
                foreach (string columnName in columnNames)
                {
                    string amountStr = Helper.GetStringValue(dr, columnName);

                    if(!String.IsNullOrEmpty(amountStr))
                    {
                        string lastCharacter = amountStr.Substring(amountStr.Length - 1, 1);
                        double amountWithoutCharacter = Convert.ToDouble(amountStr.Remove(amountStr.Length - 1));

                        if (lastCharacter.Equals("{") || lastCharacter.Equals("0"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.00;
                        }
                        else if (lastCharacter.Equals("A") || lastCharacter.Equals("1"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.01;
                        }
                        else if (lastCharacter.Equals("B") || lastCharacter.Equals("2"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.02;
                        }
                        else if (lastCharacter.Equals("C") || lastCharacter.Equals("3"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.03;
                        }
                        else if (lastCharacter.Equals("D") || lastCharacter.Equals("4"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.04;
                        }
                        else if (lastCharacter.Equals("E") || lastCharacter.Equals("5"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.05;
                        }
                        else if (lastCharacter.Equals("F") || lastCharacter.Equals("6"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.06;
                        }
                        else if (lastCharacter.Equals("G") || lastCharacter.Equals("7"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.07;
                        }
                        else if (lastCharacter.Equals("H") || lastCharacter.Equals("8"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.08;
                        }
                        else if (lastCharacter.Equals("I") || lastCharacter.Equals("9"))
                        {
                            dr[columnName] = (amountWithoutCharacter / 10) + 0.09;
                        }
                        else if (lastCharacter.Equals("J"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.01) * -1;
                        }
                        else if (lastCharacter.Equals("K"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.02) * -1;
                        }
                        else if (lastCharacter.Equals("L"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.03) * -1;
                        }
                        else if (lastCharacter.Equals("M"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.04) * -1;
                        }
                        else if (lastCharacter.Equals("N"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.05) * -1;
                        }
                        else if (lastCharacter.Equals("O"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.06) * -1;
                        }
                        else if (lastCharacter.Equals("P"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.07) * -1;
                        }
                        else if (lastCharacter.Equals("Q"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.08) * -1;
                        }
                        else if (lastCharacter.Equals("R"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.09) * -1;
                        }
                        else if (lastCharacter.Equals("}"))
                        {
                            dr[columnName] = ((amountWithoutCharacter / 10) + 0.00) * -1;
                        }
                    }
                }


            }
        }

        private void SetServiceType(DataRow drClaim)
        {
            string serviceTypeCodestr = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_SERVICE_TYPE_CODE);

            if (serviceTypeCodestr.Equals(PayFlex_Constants.CLAIM_INDICATOR_FOR_HCSC_CHANNEL_HEALTH))
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_HEALTH;
            }
            else if (serviceTypeCodestr.Equals(PayFlex_Constants.CLAIM_INDICATOR_FOR_HCSC_CHANNEL_DENTAL))
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL;
            }
            else if (serviceTypeCodestr.Equals(PayFlex_Constants.CLAIM_INDICATOR_FOR_HCSC_CHANNEL_VISION))
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_VISION;
            }
            else if (serviceTypeCodestr.Equals(PayFlex_Constants.CLAIM_INDICATOR_FOR_HCSC_CHANNEL_PHARMA))
            {
                drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA;
            }

        }

        private void SetReimbursementType(DataRow drClaim)
        {
            string reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_NEW;
            string adjustmentType = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE);

            if (adjustmentType != PayFlex_Constants.CLAIM_INDICATOR_FOR_HCSC_ADJUSTMENT_TYPE_ORIGINAL)
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_ADJUSTMENT;
            }

            if (Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE) == ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL)
            {
                reimbursementType = ClaimConstants.CLAIM_REIMBURSEMENT_TYPE_REVERSAL;
            }

            drClaim[CoreConstants.DBCOLUMN_REIMBURSEMENT_TYPE] = reimbursementType;
        }
    }
}
