
using System;
using System.Data;
using System.IO;
using System.Text;
using CXCCore;
using CXCCore.Enterprise.Implementation;
using CXCCore.Enterprise.Interface;
using CXCCore.Utility;
using log4net;

namespace CXC.TASC.StateExecutor.Implementation
{
    public class InsertWellmarkClaimState : CXCCore.StateExecutor.Implementation.InsertClaimState
    {
        protected new static ILog log = LogManager.GetLogger(typeof(InsertWellmarkClaimState));

        private static readonly string CLAIM_INDICATOR_FOR_SERVICELEVEL_ROW = "1";

        private static readonly string TEMP_SERVICE_LEVEL_FILENAME = "Wellmrk_ServiceLevel_CURRENTDATE.csv";


        protected override DataTable GetClaims(IDataHandler dh, string sourceFile, string fileExtn, string layoutFile)
        {
             DataTable dtServiceLine = null;
             ReadClaimFile(sourceFile, layoutFile, out dtServiceLine);
             dh.GetTableColumns(dtServiceLine, mapType);

             DataTable dtClaim = DataModelHandler.MakeClaimsTable();
             long numberOfRowsAdded = dh.FillDataTable(dtServiceLine, dtClaim, dateFormatInSourceFile);

             return dtClaim;
        }



        protected override void MassageClaimBeforeInsert(DataRow drClaim)
        {
            string claimNumber = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_CLAIM_NUMBER);
            claimNumber = claimNumber.Trim();
            if (claimNumber.StartsWith("=\""))
            {
                claimNumber = claimNumber.Substring(2);
            }
            if (claimNumber.EndsWith("\""))
            {
                claimNumber = claimNumber.Substring(0, claimNumber.Length - 1);
            }
            drClaim[CoreConstants.DBCOLUMN_CLAIM_NUMBER]=claimNumber;

            drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = ClaimConstants.CLAIM_PAYTHEPROVIDER_NO;
            string payAsgn = Helper.GetStringValue(drClaim, CoreConstants.DBCOLUMN_USER_DEFINED_3);
            if (payAsgn!=null && payAsgn.Equals(TASC_Constants.CLAIM_INDICATOR_WELLMRK_PAYTHEPROVIDER, StringComparison.CurrentCultureIgnoreCase))
            {
                drClaim[CoreConstants.DBCOLUMN_PAY_THE_PROVIDER] = ClaimConstants.CLAIM_PAYTHEPROVIDER_YES;
            }

        }


        //protected override void MassageClaimBeforeInsert(DataRow drClaim)
        //{
        //    string payorId = Convert.ToString(drClaim[CoreConstants.DBCOLUMN_PAYOR_ID]);
        //    drClaim[CoreConstants.DBCOLUMN_PATIENT_SSN] = payorId;
        //}


        private static string GetTempServiceLevelFileNameWithPath(string folder)
        {
            string today = String.Format(String.Format("{0:yyyyMMdd}", DateTime.Today));
            string serviceLevelFileName = TEMP_SERVICE_LEVEL_FILENAME.Replace(CoreConstants.PLACEHOLDER_CURRENT_DATE, today);
            string serviceLineLevelFileNameWithPath = Path.Combine(folder, serviceLevelFileName);
            return serviceLineLevelFileNameWithPath;
        }
        

        private void RemoveTempFiles(string serviceLineLevelFileNameWithPath)
        {

            if (File.Exists(serviceLineLevelFileNameWithPath))
            {
                File.Delete(serviceLineLevelFileNameWithPath);
            }
        }

        
        private static string GetRowType(string fileRecord)
        {
            string rowType = fileRecord.Substring(0, 1);
            return rowType;

        }


        private void ReadClaimFile(string claimFileNameWithPath, string layoutFileName, out DataTable dtServiceLine)
        {
          
            dtServiceLine = null;

            string stagingFolder = Path.GetDirectoryName(claimFileNameWithPath);
            string serviceLineLevelFileNameWithPath = GetTempServiceLevelFileNameWithPath(stagingFolder);

            RemoveTempFiles( serviceLineLevelFileNameWithPath);

            using (System.IO.StreamWriter serviceLineLevelStreamWriter = new System.IO.StreamWriter(serviceLineLevelFileNameWithPath))
            {
                using (StreamReader reader = new StreamReader(claimFileNameWithPath))
                {
                    int actualLineNumber = 0;
                    string fileRecord = "";
                    StringBuilder newFileRecord=null;
                    int serviceLineNumber = 0;
              
                    fileRecord = reader.ReadLine();
                    fileRecord = reader.ReadLine();


                    string payAsgn = null;

                    while (reader.Peek() != -1)
                    {
                        fileRecord = reader.ReadLine();
                        actualLineNumber += 1;
                    

                        string rowType = GetRowType(fileRecord);

                        if (rowType.Equals(CLAIM_INDICATOR_FOR_SERVICELEVEL_ROW))
                        {
                            serviceLineNumber++;

                            //string serviceLineNumberStr = serviceLineNumber.ToString();
                            //serviceLineNumberStr = serviceLineNumberStr.PadLeft(3, '0');

                            string[] fields = fileRecord.Split(',');
                            fields[27] = payAsgn;
                            fileRecord = String.Join(",", fields);
                            newFileRecord = new StringBuilder(serviceLineNumber.ToString()).Append(fileRecord.Substring(1));
                            serviceLineLevelStreamWriter.WriteLine(newFileRecord);
                        }
                        else
                        {
                            serviceLineNumber = 0;
                            string[] fields=fileRecord.Split(',');
                            payAsgn = fields[27];

                            
                        }


                    }
                }

                serviceLineLevelStreamWriter.Flush();
            }


            if (File.Exists(serviceLineLevelFileNameWithPath))
            {
                dtServiceLine = Helper.ConvertClaimToDataTable(serviceLineLevelFileNameWithPath, CoreConstants.FILE_EXTN_TXT, layoutFileName, this.LifeCycle.TPAId, this.LifeCycle.CarrierId);
            }

            RemoveTempFiles( serviceLineLevelFileNameWithPath);

        }

    }
}