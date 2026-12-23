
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
    public class ExcelToXmlAdapter : IAdapter
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ExcelToXmlAdapter));

      
        public void ConvertToXml(string inputXlsFileNameWithPath, string outputFolder)
        {

            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source = " + inputXlsFileNameWithPath + "; Extended Properties=\"Excel 8.0;HDR=YES;\"");
            OleDbDataAdapter da = new OleDbDataAdapter("select * from DAYSPRING", con);
            DataTable dt = new DataTable();

            string inputFileNameWithExtn=System.IO.Path.GetFileName(inputXlsFileNameWithPath);
            int len=inputFileNameWithExtn.Length;
           
            string outputXmlFileName = inputFileNameWithExtn.Substring(0, len - 4) + ".xml";

            da.Fill(dt);
            dt.TableName = "Claim";
            File.Delete(outputXmlFileName);
            dt.WriteXml(outputFolder + "\\" + outputXmlFileName);
            con.Close();
            con = null;
        } 
    }
}
