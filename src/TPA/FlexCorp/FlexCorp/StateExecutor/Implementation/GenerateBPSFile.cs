using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using CXC.FlexCorp.Utility;
using CXCCore;
using CXCCore.Enterprise.Interface;
using CXCFileWriter;

namespace CXC.FlexCorp.StateExecutor.Implementation
{
    class GenerateBPSFile : CXCCore.StateExecutor.Implementation.AbsGenerateClaimState
    {

        private static readonly string COLUMN_RECORD_ID = "RecordID";
        //private static readonly string COLUMN_NO_OF_RECORDS = "NoOfRecords";
        //private static readonly string COLUMN_EDI_PASSWORD = "EDIPassword";
        //private static readonly string COLUMN_IMPORT_TEMPLATE_ID = "ImportTemplateID";
        //private static readonly string COLUMN_RESULTS_TEMPLATE_ID= "ResultsTemplateID";
        //private static readonly string COLUMN_EXPORT_TEMPLATE_ID = "ExportTemplateID";


        //private static readonly string COLUMN_GENERATE_DENIAL_LETTER = "GenerateDenialLetter";
        //private static readonly string COLUMN_INCLUDE_NODE_IN_DENIAL_LETTER = "IncludeNoteInDenialLetter";
        //private static readonly string COLUMN_ENFORCE_PARTICIPANT_ELIGIBILITY_DATES = "EnforceParticipantEligiblityDates";
        //private static readonly string COLUMN_RECORD_ENFORCE_ACCOUNT_EFFECTIVE_DATES = "EnforceAccountEffectiveDates";
        //private static readonly string COLUMN_RECORD_CLAIMS_CROSSOVER_AUTO_PAY = "ClaimsCrossoverAutoPay";
        //private static readonly string COLUMN_RECORD_SERVICE_CATEGORY_CODE = "ServiceCategoryCode";
        private static readonly string COLUMN_RECORD_SERVICE_FROM_STR = "ServiceFromStr";
        //private static readonly string COLUMN_RECORD_SERVICE_TO_STR = "ServiceToStr";

        private static readonly string RECORD_ID_TC = "TC";

        //private static readonly string CLAIM_TYPE_MEDICAL = "2";
        //private static readonly string CLAIM_TYPE_PHARMA = "1";
        //private static readonly string CLAIM_TYPE_DENTAL = "4";
        //private static readonly string CLAIM_TYPE_VISION = "8";
        

        DataTable dtSplitClaim = null;
        //string fileDateStr = null;

        Random rm = new Random();


        //protected override int Run()
        //{
        //    log = LogManager.GetLogger(this.GetType().Name);

        //    string selectSql = FlexCorp_SQLSource.GenClaimSelectSqlForClaimGen(this.LifeCycle.TPAId);
        //    string finalSortOrder = "TPAId, CarrierId,ServiceType, ServiceFrom, PayorId, PatientId, PatientFirstName, PatientLastName,  ProviderId, ProviderName ";
        //    Init(selectSql, finalSortOrder,null,false);
        //    return base.Run();
        //}


        protected override string GetPreGenUpdateSql()
        {
            return FlexCorp_SQLSource.GenUpdateProcessedSqlForToBeProcessedBPSClaims(this.LifeCycle.TPAId);
        }



        protected override string GetSelectSql()
        {
            return FlexCorp_SQLSource.GenClaimSelectSqlForBPSClaimGen(this.LifeCycle.TPAId);
        }



        protected override void AddAdditionalColumns(DataTable dtClaim)
        {


            DataColumn dcRecordId = new DataColumn();
            dcRecordId.DataType = System.Type.GetType("System.String");
            dcRecordId.ColumnName = COLUMN_RECORD_ID;
            dtClaim.Columns.Add(dcRecordId);

            //DataColumn dcGenerateDenialLetter = new DataColumn();
            //dcGenerateDenialLetter.DataType = System.Type.GetType("System.String");
            //dcGenerateDenialLetter.ColumnName = COLUMN_GENERATE_DENIAL_LETTER;
            //dtClaim.Columns.Add(dcGenerateDenialLetter);

            //DataColumn dcIncludeNoteInDenialLetter = new DataColumn();
            //dcIncludeNoteInDenialLetter.DataType = System.Type.GetType("System.String");
            //dcIncludeNoteInDenialLetter.ColumnName = COLUMN_INCLUDE_NODE_IN_DENIAL_LETTER;
            //dtClaim.Columns.Add(dcIncludeNoteInDenialLetter);

            //DataColumn dcEnforceParticipantEligiblityDates = new DataColumn();
            //dcEnforceParticipantEligiblityDates.DataType = System.Type.GetType("System.String");
            //dcEnforceParticipantEligiblityDates.ColumnName = COLUMN_ENFORCE_PARTICIPANT_ELIGIBILITY_DATES;
            //dtClaim.Columns.Add(dcEnforceParticipantEligiblityDates);

            //DataColumn dcEnforceAccountEffectiveDates = new DataColumn();
            //dcEnforceAccountEffectiveDates.DataType = System.Type.GetType("System.String");
            //dcEnforceAccountEffectiveDates.ColumnName = COLUMN_RECORD_ENFORCE_ACCOUNT_EFFECTIVE_DATES;
            //dtClaim.Columns.Add(dcEnforceAccountEffectiveDates);

            //DataColumn dcClaimsCrossoverAutoPay = new DataColumn();
            //dcClaimsCrossoverAutoPay.DataType = System.Type.GetType("System.String");
            //dcClaimsCrossoverAutoPay.ColumnName = COLUMN_RECORD_CLAIMS_CROSSOVER_AUTO_PAY;
            //dtClaim.Columns.Add(dcClaimsCrossoverAutoPay);

            //DataColumn dcServiceCategoryCode = new DataColumn();
            //dcServiceCategoryCode.DataType = System.Type.GetType("System.String");
            //dcServiceCategoryCode.ColumnName = COLUMN_RECORD_SERVICE_CATEGORY_CODE;
            //dtClaim.Columns.Add(dcServiceCategoryCode);


            DataColumn dcServiceFromStr = new DataColumn();
            dcServiceFromStr.DataType = System.Type.GetType("System.String");
            dcServiceFromStr.ColumnName = COLUMN_RECORD_SERVICE_FROM_STR;
            dtClaim.Columns.Add(dcServiceFromStr);

            //DataColumn dcServiceToStr = new DataColumn();
            //dcServiceToStr.DataType = System.Type.GetType("System.String");
            //dcServiceToStr.ColumnName = COLUMN_RECORD_SERVICE_TO_STR;
            //dtClaim.Columns.Add(dcServiceToStr);

            dtSplitClaim = dtClaim.Clone();
        }


        protected override void MassageDataRow(DataRow drClaim)
        {
            //int numb=rm.Next();
            //numb = 3 - (numb % 3);

            drClaim[COLUMN_RECORD_ID] = RECORD_ID_TC;

            SetClaimType(drClaim);

            //drClaim["TPAID"] = "T01004";
         
            //drClaim["EIN"] = "RFECLAIMX";
            //drClaim["TPAParticipantId"]="emp0" + numb.ToString();

            //drClaim["TPAParticipantId"] = Helper.Decrypt(Convert.ToString(drClaim["PayorId"]));

            //drClaim[CoreConstants.DBCOLUMN_TPA_PARTICIPANT_ID] = drClaim[CoreConstants.DBCOLUMN_PAYOR_ID];
            //drClaim[COLUMN_GENERATE_DENIAL_LETTER] = "1";
            //drClaim[COLUMN_INCLUDE_NODE_IN_DENIAL_LETTER] = "1";
            //drClaim[COLUMN_ENFORCE_PARTICIPANT_ELIGIBILITY_DATES] = "1";
            //drClaim[COLUMN_RECORD_ENFORCE_ACCOUNT_EFFECTIVE_DATES] = "1";
            //drClaim[COLUMN_RECORD_CLAIMS_CROSSOVER_AUTO_PAY] = "1";
            //drClaim[COLUMN_RECORD_SERVICE_CATEGORY_CODE] = "CXC";

            //drClaim["TotalPatientLiability"] = Convert.ToDouble(drClaim["Copay"]) + Convert.ToDouble(drClaim["Deductible"]) + Convert.ToDouble(drClaim["Coins"]);

            DateTime serviceFromDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_FROM]);
            string serviceFromDateStr = serviceFromDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST);
            drClaim[COLUMN_RECORD_SERVICE_FROM_STR] = serviceFromDateStr;

            //DateTime serviceToDate = Convert.ToDateTime(drClaim[CoreConstants.DBCOLUMN_SERVICE_TO]);
            //string serviceToDateStr = serviceToDate.ToString(CoreConstants.DATE_FORMAT_YEAR_FIRST);
            //drClaim[COLUMN_RECORD_SERVICE_TO_STR] = serviceToDateStr;

            //string claimNumber =Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]);
            //string claimRecordNumber = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_CLAIM_RECORD_NUMBER]);
            //string adjustmentType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_ADJUSTMENT_TYPE]);
            //claimNumber = claimNumber + claimRecordNumber + adjustmentType;

            //ChangeToImplicitDecimal(drClaim);

            //drClaim["TotalPatientLiability"] = drClaim["TotalPatientLiability"] != DBNull.Value ? Convert.ToDouble(drClaim["TotalPatientLiability"])*1.00 : drClaim["TotalPatientLiability"];
            //drClaim["Copay"] = drClaim["Copay"] != DBNull.Value ? Convert.ToDouble(drClaim["Copay"]) * 1.00 : drClaim["Copay"];
            //drClaim["Deductible"] = drClaim["Deductible"] != DBNull.Value ? Convert.ToDouble(drClaim["Deductible"]) * 1.00 : drClaim["Deductible"];
            //drClaim["Coins"] = drClaim["Coins"] != DBNull.Value ? Convert.ToDouble(drClaim["Coins"]) * 1.00 : drClaim["Coins"];

        }


        protected override void MassageDataTable(IDataHandler dh, DataTable dtClaim, ICollection<int> processedClaims)
        {

            DataTable dtId = dh.GetDataTable(FlexCorp_SQLSource.GenIdSelectSqlForClaimGen(tpaId));
            foreach (DataRow drId in dtId.Rows)
            {
                int id = Convert.ToInt32(drId[CoreConstants.DBCOLUMN_ID]);
                processedClaims.Add(id);
            }
        }
        

        //protected override void MassageDataTable(IDataHandler dh, DataTable dtClaim, ICollection<int> processedClaims)
        //{
        //    if (dtClaim != null && dtClaim.Rows.Count > 0)
        //    {
        //        string fileName = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);

        //        string sourceFileName = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SOURCE_FILE_NAME]);
        //        string serviceType = Convert.ToString(dtClaim.Rows[0][CoreConstants.DBCOLUMN_SERVICE_TYPE]);
        //        fileDateStr = HPHC_Helper.GetFileDateFromFileName(sourceFileName, serviceType).Trim();
                
        //        HPHC_Helper.MassageDataTable(dh, dtClaim, processedClaims, tpaId);

        //        if (dtSplitClaim != null && dtSplitClaim.Rows.Count > 0)
        //        {
        //            StringBuilder msg = new StringBuilder("No. of rows added as part of Split: ").Append(dtSplitClaim.Rows.Count);
        //            Console.WriteLine(msg.ToString());
        //            log.Info(msg.ToString());
        //            dtClaim.Merge(dtSplitClaim);
        //        }
        //    }
                      
        //}

        
        //protected override string DetermineOutputFileName()
        //{
        //    DateTime currentDate = DateTime.Now;
        //    string currentDateTimeStr = currentDate.ToString(CoreConstants.DATETIME_FORMAT_YEAR_FIRST);

        //    string targetName = ParamReader.GetStateParamValue(tpaId, this.LifeCycle.CarrierId, GDI_Constants.CONFIG_STATE_GENERATE_MEDICAL_CLAIM, CoreConstants.CONFIG_PARAM_TARGET_FILE_NAME);
        //    targetName = targetName.Replace(GDI_Constants.PLACEHOLDER_FILE_DATE, fileDateStr);
        //    targetName = targetName.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATETIME, currentDateTimeStr);
        //    targetName = targetName.Replace(CoreConstants.PLACEHOLDER_TPAID, tpaId);
            
        //    return targetName;
        //}


        protected override void SaveToFile(string layoutFileNameWithPath, string fileNameWithPath, DataTable dtPayload, Hashtable htblHeader = null, Hashtable htblTrailer = null)
        {
            string fileType = CoreConstants.FILE_EXTN_TXT;

            //htblHeader = new Hashtable();
            //htblHeader.Add(COLUMN_RECORD_ID, "IA");
            //htblHeader.Add(COLUMN_NO_OF_RECORDS, dtPayload.Rows.Count);
            //htblHeader.Add(COLUMN_EDI_PASSWORD, "password1");
            //htblHeader.Add(COLUMN_IMPORT_TEMPLATE_ID, "T1");
            //htblHeader.Add(COLUMN_RESULTS_TEMPLATE_ID, "R1");
            //htblHeader.Add(COLUMN_EXPORT_TEMPLATE_ID, "E1");

            FileWriter.Write(layoutFileNameWithPath, fileNameWithPath, dtPayload, null, null);

        }


        //protected override DataTable GetCheckSumData(string outputFileNameWithPath, string layoutFileNameWithPath, DateTime processedDate)
        //{

        //    DataTable dtClaim = Helper.ConvertClaimToDataTable(outputFileNameWithPath, layoutFileNameWithPath);
        //    string outputFileName = System.IO.Path.GetFileName(outputFileNameWithPath);

        //    DataTable dtCheckSum = DataModelHandler.MakeCheckSumTable();
        //    FlexCorp_Helper.PopulateCheckSumDataForBPS(tpaId, carrierId, serviceType, outputFileName, dtClaim, processedDate, dtCheckSum);

        //    return dtCheckSum;
        //}


        //private void ChangeToImplicitDecimal(DataRow drClaim)
        //{
        //    ChangeToImplicitDecimal(drClaim, CoreConstants.DBCOLUMN_TOTAL_PATIENT_LIABILITY);
        //    ChangeToImplicitDecimal(drClaim, CoreConstants.DBCOLUMN_COPAY);
        //    ChangeToImplicitDecimal(drClaim, CoreConstants.DBCOLUMN_DEDUCTIBLE);
        //    ChangeToImplicitDecimal(drClaim, CoreConstants.DBCOLUMN_COINS);
        //}

        //private void ChangeToImplicitDecimal(DataRow drClaim, string columnName)
        //{
        //    if (drClaim[columnName] != DBNull.Value)
        //    {
        //        double value = Convert.ToDouble(drClaim[columnName]);
        //        value = value * 100;

        //        drClaim[columnName] = value;
        //    }

        //}


        private void SetClaimType(DataRow drClaim)
        {
            //string claimType = CLAIM_TYPE_MEDICAL;

            string serviceType = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE]);

            CXCCore.ClaimConstants.ServiceType serviceTypeValue = (CXCCore.ClaimConstants.ServiceType)Enum.Parse(typeof(CXCCore.ClaimConstants.ServiceType), serviceType);


            drClaim[CoreConstants.DBCOLUMN_SERVICE_TYPE] = (int)serviceTypeValue;



            //if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_PHARMA))
            //{
            //    claimType = CLAIM_TYPE_PHARMA;
            //}
            //else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_DENTAL))
            //{
            //    claimType = CLAIM_TYPE_DENTAL;
            //}
            //else if (serviceType.Equals(ClaimConstants.CLAIM_SERVICE_TYPE_VISION))
            //{
            //    claimType = CLAIM_TYPE_VISION;
            //}

        }

       
    }
}
