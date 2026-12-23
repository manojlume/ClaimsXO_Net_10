
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Xml;
using log4net;
using log4net.Config;



namespace XmlAdapter
{
    public class TextToXmlAdapter : IAdapter
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(TextToXmlAdapter));


        public void ConvertToXml(string inputFileNameWithPath, string outputFolder)
        {
            string sourceDir = System.IO.Path.GetDirectoryName(inputFileNameWithPath);
            string sourceFile = System.IO.Path.GetFileName(inputFileNameWithPath);
            string dentalClaimFile = sourceDir + @"\DentalClaim.txt";
            string schemaFile = sourceDir + @"\schema.ini";

            if (!System.IO.File.Exists(schemaFile))
            {
                throw new ApplicationException("Missing schema.ini  file in folder " + sourceDir);
            }


            if (System.IO.File.Exists(dentalClaimFile))
            {
                System.IO.File.Delete(dentalClaimFile);
            }
             OleDbConnection conn = null;
             try
             {
                 System.IO.File.Move(inputFileNameWithPath, dentalClaimFile);


                 conn = new System.Data.OleDb.OleDbConnection("Provider=Microsoft.Jet.OleDb.4.0; Data Source = " + sourceDir + ";Extended Properties = \"Text;HDR=YES;FMT=FixedLength\"");
                 conn.Open();
                 string strQuery = "SELECT * FROM [" + System.IO.Path.GetFileName(dentalClaimFile) + "]";
                 System.Data.OleDb.OleDbDataAdapter adapter = new System.Data.OleDb.OleDbDataAdapter(strQuery, conn);

                 string inputFileNameWithExtn = System.IO.Path.GetFileName(inputFileNameWithPath);
                 int len = inputFileNameWithExtn.Length;
                 string outputXmlFileName = inputFileNameWithExtn.Substring(0, len - 4) + ".xml";

                 System.Data.OleDb.OleDbDataAdapter da = new System.Data.OleDb.OleDbDataAdapter(strQuery, conn);
                 DataTable dt = new DataTable();
                 da.Fill(dt);


                 dt.TableName = "Claim";
                 File.Delete(outputXmlFileName);


                 List<String> watchElements = new List<String>();
                 watchElements.Add("ServiceDateStart");
                 watchElements.Add("ServiceDateEnd");
                 dt.WriteXml(new DsDateFilterXmlTextWriter(outputFolder + "\\" + outputXmlFileName, Encoding.UTF8, watchElements));


             }
           

             finally
             {
                 System.IO.File.Move(dentalClaimFile, inputFileNameWithPath);
                 conn.Close();
                 conn = null;
             }
           

            
        } 
    }

    internal class DsDateFilterXmlTextWriter : XmlTextWriter
    {
        private List<String> watchElements = null;
        private bool onWatch;

       
        public DsDateFilterXmlTextWriter(string filename, Encoding encoding, List<String> watchElements)
            : base(filename, encoding)
        {
            this.watchElements=watchElements;
        }


        public override void WriteStartElement(string prefix, string localName, string ns)
        {
            base.WriteStartElement(prefix, localName, ns);
            if (watchElements!=null && watchElements.Contains(localName))
            {
                onWatch = true;
            }
        }

        public override void WriteString(string text)
        {
            if (onWatch)
            {
                try
                {
                    DateTime dt = DateTime.Parse(text);
                    text = dt.ToString("yyyy-MM-dd");
                }
                catch (FormatException)
                {
                    ;
                }
                onWatch = false;
            }
            base.WriteString(text);
        }
    }


}
