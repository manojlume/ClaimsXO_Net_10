
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.IO;
using log4net;
using log4net.Config;



namespace XmlAdapter
{
    public class CsvToXmlAdapter : IAdapter
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CsvToXmlAdapter));


        public void ConvertToXml(string inputCsvFileNameWithPath, string outputFolder)
        {
            string sourceDir = System.IO.Path.GetDirectoryName(inputCsvFileNameWithPath);
            string sourceFile = System.IO.Path.GetFileName(inputCsvFileNameWithPath);

            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source = " + sourceDir + "; Extended Properties=\"text;HDR=YES;FMT=Delimited(,)\"");
            //OleDbDataAdapter da = new OleDbDataAdapter("select * from DAYSPRING", con);
            try
            {
                string strQuery = "SELECT * FROM [" + System.IO.Path.GetFileName(sourceFile) + "]";
                OleDbDataAdapter da = new OleDbDataAdapter(strQuery, con);
                DataTable dt = new DataTable();

                string inputFileNameWithExtn = System.IO.Path.GetFileName(inputCsvFileNameWithPath);
                int len = inputFileNameWithExtn.Length;

                string outputXmlFileName = inputFileNameWithExtn.Substring(0, len - 4) + ".xml";

                da.Fill(dt);
                dt.TableName = "Claim";
                File.Delete(outputXmlFileName);
                dt.WriteXml(outputFolder + "\\" + outputXmlFileName);
            }
            finally
            {
                con.Close();
                con = null;
            }
        }
    }
}
