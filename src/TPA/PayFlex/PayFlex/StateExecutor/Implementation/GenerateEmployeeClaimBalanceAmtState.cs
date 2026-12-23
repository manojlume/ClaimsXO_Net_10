using CXC.PayFlex.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Utility;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CXCCore.Enterprise.Interface;
using System.Collections;
using System.Xml.Linq;
using CXCFileWriter;
using CXCCore.Utility.CustomException;

namespace CXC.PayFlex.StateExecutor.Implementation
{
    public class GenerateEmployeeClaimBalanceAmtState : CXCCore.StateExecutor.Implementation.AbsGenerateReportState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateEmployeeClaimBalanceAmtState));
                

        protected override SqlWithParameters GetSelectSql()
        {
            string reportRunDate = ParamReader.GetStateParamValue(tpaId, null, PayFlex_Constants.CONFIG_PARAM_GEN_EMPLOYEECLAIM_BALANCEAMT, CoreConstants.CONFIG_PARAM_FOR_DATE, false);
            return PayFlex_SQLSource.GenSelectSqlForEmployeeClaimBalAmount(tpaId, reportRunDate);
        }


        protected override void AddAdditionalColumns(DataTable dtReport)
        {
            DataModelHandler.AddColumn(dtReport, PayFlex_Constants.COLUMN_GRACE_PERIOD_END_DATE_STR, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtReport, PayFlex_Constants.COLUMN_NOTE_DETAILS, DataModelHandler.DataColumnType.STRINGTYPE);
        }



        protected override void MassageDataTable(IDataHandler dh, DataTable dtReport)
        {
            if (dtReport == null || dtReport.Rows.Count == 0)
            {
                return;
            }


            string prevEmployeeChannel = null;
            string currEmployeeChannel = null; ;
            StringBuilder notes = new StringBuilder();
            Double totalBalanceAmt = 0.0;

            DataRow drConsolidation = null;

            IList<int> rowsToDelete = new List<int>();
            int rowNumber = 0;

                # region consolidate, balance & claim details, in the first Channel row for Participant
                foreach (DataRow drReport in dtReport.Rows)
                {
                    string ein = Helper.GetStringValue(drReport, CoreConstants.DBCOLUMN_EIN);
                    string employeeSSN = Helper.GetStringValue(drReport, CoreConstants.DBCOLUMN_PARTICIPANT_SSN);
                    string channel = Helper.GetStringValue(drReport, CoreConstants.DBCOLUMN_CHANNEL);
                    currEmployeeChannel = (new StringBuilder(ein).Append("_").Append(employeeSSN).Append("_").Append(channel)).ToString().ToUpper();

                    string carrierId = Helper.GetStringValue(drReport, CoreConstants.DBCOLUMN_CARRIER_ID);
                    string claimNumber = Helper.GetStringValue(drReport, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
                    double balanceAmt = Helper.GetDoubleValue(drReport, CoreConstants.DBCOLUMN_BALANCE_AMOUNT);

                    if (String.IsNullOrEmpty(Helper.GetStringValue(drReport, CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE)))
                    {
                        //note: not throwing CXCMissingCoverageEndException here since it is most probably not because of an issue in the feed.
                        // If it is because of an issue in the feed, we should be throwing a ClientException during insert or validate, and not during Gen
                        StringBuilder errorMsg = new StringBuilder("Coverage/GracePeriod End is missing for EIN:").Append(ein).Append("for Employee:").Append(employeeSSN);
                        throw new CXCException(new CXCExceptionContext { Comment = errorMsg.ToString() });
                    }

                  
                   
                    if (drConsolidation==null || String.Compare(prevEmployeeChannel, currEmployeeChannel) != 0)
                    {
                        if (drConsolidation != null)
                        {
                            drConsolidation[CoreConstants.DBCOLUMN_BALANCE_AMOUNT] = totalBalanceAmt;
                            drConsolidation[PayFlex_Constants.COLUMN_NOTE_DETAILS] = notes.ToString();

                            totalBalanceAmt = 0.0;
                            notes = new StringBuilder();
                        }

                        drConsolidation = drReport;
                        DateTime gracePeriodEndDate = Convert.ToDateTime(drConsolidation[CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE]);
                        string gracePeriodEndDateStr = gracePeriodEndDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST);
                        drConsolidation[PayFlex_Constants.COLUMN_GRACE_PERIOD_END_DATE_STR] = gracePeriodEndDateStr;
                        prevEmployeeChannel = currEmployeeChannel;

                    }
                    else 
                    {
                        notes.Append(":");
                        rowsToDelete.Add(rowNumber);
                    }

                    totalBalanceAmt = totalBalanceAmt + balanceAmt;
                    notes = notes.Append(carrierId).Append(";").Append(claimNumber);
                    rowNumber++;
                }

                drConsolidation[CoreConstants.DBCOLUMN_BALANCE_AMOUNT] = totalBalanceAmt;
                drConsolidation[PayFlex_Constants.COLUMN_NOTE_DETAILS] = notes.ToString();
                #endregion consolidate, balance & claim details, in the first Channel row for Participant


            #region delete non-consolidation rows
            foreach (int rowToDelete in rowsToDelete.Reverse())
            {
                dtReport.Rows[rowToDelete].Delete();
            }
            #endregion delete non-consolidation rows


            dtReport.Columns.Remove(CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE);
            dtReport.Columns[PayFlex_Constants.COLUMN_GRACE_PERIOD_END_DATE_STR].ColumnName = CoreConstants.DBCOLUMN_GRACE_PERIOD_END_DATE;
            dtReport.AcceptChanges();
            
        }


        protected override void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;

            IEnumerable<string> headerNames = from c in layout.Elements(Constants.NODE_GROUP_HEADER).Elements(Constants.NODE_FIELD)
                                              select c.Attribute(Constants.ATTR_NAME).Value;

            if (headerNames != null && headerNames.Count<string>() > 0)
            {
                htblHeader = new Hashtable();
                htblHeader["NUMBER_OF_RECORDS"] = dtPayload.Rows.Count;
            }
            FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, dtPayload, htblHeader, htblTrailer);
        }
    }
}



