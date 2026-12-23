
using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using log4net;



namespace XmlAdapter
{
    public class ExcelToXmlAdapter : IAdapter
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ExcelToXmlAdapter));

      
        public void ConvertToXml(string inputXlsFileNameWithPath, string outputFolder)
        {

            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source = " + inputXlsFileNameWithPath + "; Extended Properties='Excel 8.0;HDR=NO;'");

            try
            {
                OleDbDataAdapter da = new OleDbDataAdapter("select * from [Encrypted$A2:T1000]", con);
                DataTable dt = new DataTable();

                string inputFileNameWithExtn = System.IO.Path.GetFileName(inputXlsFileNameWithPath);
                int len = inputFileNameWithExtn.Length;

                string outputXmlFileName = inputFileNameWithExtn.Substring(0, len - 4) + ".xml";

                da.Fill(dt);
                dt.TableName = "Claim";
                File.Delete(outputXmlFileName);
                dt.WriteXml(outputFolder + "\\" + outputXmlFileName);
            }
            catch (Exception ex)
            {
                String errorMsg = "Error initializing logger.\n" + ex.Message;
                Console.WriteLine(errorMsg);
            }

            finally
            {
                con.Close();
                con = null;
            }
        } 
    }
}
