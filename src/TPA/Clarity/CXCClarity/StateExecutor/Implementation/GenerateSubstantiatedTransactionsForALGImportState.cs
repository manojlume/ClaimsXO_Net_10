using CXC.Clarity.Utility;
using CXC.PayFlex;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using CXCFileWriter;
using log4net;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;

namespace CXC.Clarity.StateExecutor.Implementation
{
    public class GenerateSubstantiatedTransactionsForALGImportState : CXC.PayFlex.StateExecutor.Implementation.GenerateSubstantiatedTransactionsState
    {
        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateSubstantiatedTransactionsForALGImportState));

        protected override SqlWithParameters GetSelectSql()
        {
            return Clarity_SQLSource.GenSelectSqlForSubstantiatedTransactionsState(tpaId);
        }

        protected override void AddAdditionalColumns(DataTable dtTransactions)
        {
            DataModelHandler.AddColumn(dtTransactions, Clarity_Constants.COLUMN_ALG_TPA_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtTransactions, Clarity_Constants.COLUMN_ALG_TRANSACTION_STATUS, DataModelHandler.DataColumnType.STRINGTYPE);
        }

        protected override void MassageDataRow(DataRow drTransaction)
        {
            string transactionId = Helper.GetStringValue(drTransaction, CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID);
            drTransaction[Clarity_Constants.COLUMN_ALG_TPA_ID] = ParamReader.GetStateParamValue(tpaId, null, Clarity_Constants.CONFIG_STATE_ALEGEUS_DATA, Clarity_Constants.CONFIG_PARAM_CLARITY_INTERNAL_TPA_ID);
            drTransaction[Clarity_Constants.COLUMN_ALG_TRANSACTION_STATUS] = Clarity_Constants.ALG_TRANSACTION_STATUS_APPROVED;
            drTransaction[CoreConstants.DBCOLUMN_TPA_TRANSACTION_ID] = transactionId.Substring(8); // to strip out settlement date

            processedSubstantiatedTransaction.Add(transactionId);
        }

        protected override void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            dtPayload.TableName = CXCFileWriter.Constants.NODE_GROUP_ADJUDICATED_TRANSACTION;

            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;

            IEnumerable<string> headerNames = from c in layout.Elements(CXCFileWriter.Constants.NODE_GROUP_HEADER).Elements(Constants.NODE_FIELD)
                                              select c.Attribute(Constants.ATTR_NAME).Value;

            if (headerNames != null && headerNames.Count<string>() > 0)
            {
                htblHeader = new Hashtable();
                string carrierid = string.Empty;

                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_NUMBER_OF_RECORDS] = dtPayload.Rows.Count + 1;
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_IMPORT_EXPORT_PASSWORD] = ParamReader.GetStateParamValue(tpaId, carrierid, Clarity_Constants.CONFIG_STATE_ALEGEUS_HEADER, Clarity_Constants.CONFIG_PARAM_IMPORT_EXPORT_PASSWORD);
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_IMPORT_EXPORT_TEMPLATE] = ParamReader.GetStateParamValue(tpaId, carrierid, Clarity_Constants.CONFIG_STATE_ALEGEUS_HEADER, Clarity_Constants.CONFIG_PARAM_IMPORT_EXPORT_TEMPLATE);
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_RESULT_TEMPLATE_NAME] = ParamReader.GetStateParamValue(tpaId, carrierid, Clarity_Constants.CONFIG_STATE_ALEGEUS_HEADER, Clarity_Constants.CONFIG_PARAM_RESULT_TEMPLATE_NAME);
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_EXPORT_TEMPLATE_NAME] = ParamReader.GetStateParamValue(tpaId, carrierid, Clarity_Constants.CONFIG_STATE_ALEGEUS_HEADER, Clarity_Constants.CONFIG_PARAM_EXPORT_TEMPLATE_NAME); ;
            }
            FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, dtPayload, htblHeader);

        }



    }
}
