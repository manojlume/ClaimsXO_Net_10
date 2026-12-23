using System;
using System.Text;
using CXC.PrimePay.Utility;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;
using System.Data;
using System.Collections;
using CXCFileWriter;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;

namespace CXC.PrimePay.StateExecutor.Implementation
{
    class GenerateALGProviderState : CXCCore.StateExecutor.Implementation.AbsGenerateReportState
    {

        protected new static readonly ILog log = LogManager.GetLogger(typeof(GenerateALGProviderState));


        protected override SqlWithParameters GetSelectSql()
        {
            SqlWithParameters sqlWithParameters = PrimePay_SQLSource.GenSelectSqlForALGProvidersState(this.LifeCycle.TPAId);
            return sqlWithParameters;
        }


        protected override void AddAdditionalColumns(DataTable dtReport)
        {
            DataModelHandler.AddColumn(dtReport, PrimePay_Constants.DBCOLUMN_TPA_TPA_ID, DataModelHandler.DataColumnType.STRINGTYPE);
            DataModelHandler.AddColumn(dtReport, PrimePay_Constants.DBCOLUMN_NEW_PROVIDER, DataModelHandler.DataColumnType.STRINGTYPE);
        }

        protected override void MassageDataRow(DataRow drReport)
        {
            //Remove "-" from ProviderZip code as there is a length limitation(9) on this field in ALegeus
            string zipCode = drReport[CoreConstants.DBCOLUMN_ZIP].ToString();
            if ( !string.IsNullOrEmpty(zipCode) && zipCode.Contains("-"))
            {  
                zipCode = zipCode.Replace("-", string.Empty);
                drReport[CoreConstants.DBCOLUMN_ZIP] = zipCode;
            }
             

            drReport[PrimePay_Constants.DBCOLUMN_TPA_TPA_ID] = ParamReader.GetStateParamValue(tpaId, null, PrimePay_Constants.CONFIG_STATE_ALEGEUS_DATA, PrimePay_Constants.CONFIG_PARAM_PRIMEPAY_INTERNAL_TPA_ID);
            drReport[PrimePay_Constants.DBCOLUMN_NEW_PROVIDER] = "1";

            
        }
        
        protected override void UpdateDataBeforeExit(IDataHandler dh, string tpaId)
        {
            #region Update Status columns from PENDING to NOTIFIED in providermaster table
            int updatedProviderStatusCount = dh.UpdateData(PrimePay_SQLSource.GenUpdateSqlForProviderNotifiedStatus(tpaId));
            string processedMsg = "There are " + updatedProviderStatusCount + " providers status changed to notified.";
            log.Info(processedMsg);
            Console.WriteLine(processedMsg);
            #endregion
        }

        protected override void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            dtPayload.TableName = CXCFileWriter.Constants.NODE_GROUP_ADMINISTRATOR_PROVIDER;

            XDocument layoutDoc = XDocument.Load(layoutFileNameWithPath);
            System.Xml.Linq.XElement layout = layoutDoc.Root;

            IEnumerable<string> headerNames = from c in layout.Elements(CXCFileWriter.Constants.NODE_GROUP_HEADER).Elements(Constants.NODE_FIELD)
                                              select c.Attribute(Constants.ATTR_NAME).Value;

            if (headerNames != null && headerNames.Count<string>() > 0)
            {
                htblHeader = new Hashtable();
                string carrierid = string.Empty;
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_NUMBER_OF_RECORDS] = dtPayload.Rows.Count + 1;
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_IMPORT_EXPORT_PASSWORD] = ParamReader.GetStateParamValue(tpaId, carrierid, PrimePay_Constants.CONFIG_STATE_ALEGEUS_HEADER, PrimePay_Constants.CONFIG_PARAM_IMPORT_EXPORT_PASSWORD);
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_IMPORT_EXPORT_TEMPLATE] = ParamReader.GetStateParamValue(tpaId, carrierid, PrimePay_Constants.CONFIG_STATE_ALEGEUS_HEADER, PrimePay_Constants.CONFIG_PARAM_IMPORT_EXPORT_TEMPLATE);
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_RESULT_TEMPLATE_NAME] = ParamReader.GetStateParamValue(tpaId, carrierid, PrimePay_Constants.CONFIG_STATE_ALEGEUS_HEADER, PrimePay_Constants.CONFIG_PARAM_RESULT_TEMPLATE_NAME);
                htblHeader[CXCFileWriter.Constants.ALG_HEADER_RECORD_COLUMN_NAME_EXPORT_TEMPLATE_NAME] = ParamReader.GetStateParamValue(tpaId, carrierid, PrimePay_Constants.CONFIG_STATE_ALEGEUS_HEADER, PrimePay_Constants.CONFIG_PARAM_EXPORT_TEMPLATE_NAME); ;
            }           
                FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, dtPayload, htblHeader);
           
        }
        
    }
}
