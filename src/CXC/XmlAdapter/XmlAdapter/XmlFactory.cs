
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
    public class XmlFactory
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(XmlFactory));


        private const string SEARCH_PATTERN_TEXT = "*.txt";
        private const string SEARCH_PATTERN_XLS = "*.xls";
        private const string SEARCH_PATTERN_CSV = "*.csv";
      

        private const string FILETYPE_TEXT = "txt";
        private const string FILETYPE_XLS = "xls";
        private const string FILETYPE_CSV = "csv";
    

        private const string INFOTYPE_XOFILTER = "xofilter";
        private const string INFOTYPE_CLAIM = "claim";

        public static void  Main(string[] args)
        {
            try
            {
                initLogger();
                string invalidArgsMsg = "Invalid Arguments. Usage: XmlAdapter <infotype> <filetype>";

                if (args == null || args.Length != 2)
                {
                    log.Error(invalidArgsMsg);
                    Console.WriteLine(invalidArgsMsg);
                    return;
                }

                if (!args[0].Equals(INFOTYPE_XOFILTER) && !args[0].Equals(INFOTYPE_CLAIM))
                {
                    log.Error(invalidArgsMsg);
                    Console.WriteLine(invalidArgsMsg);
                    return;
                }

                if (!args[1].Equals(FILETYPE_TEXT) && !args[1].Equals(FILETYPE_XLS) && !args[1].Equals(FILETYPE_CSV))
                {
                    log.Error(invalidArgsMsg);
                    Console.WriteLine(invalidArgsMsg);
                    return;
                }

                String processedMsg = "Input info type: " + args[0];
                log.Info(processedMsg);

                processedMsg = "Input file type: " + args[1];
                log.Info(processedMsg);
                
                bool processed= processFile(args[0], args[1]);
                if (processed)
                {
                    processedMsg = "Successfully generated the "  + args[0].ToLower()  +  " xml(s) from " + args[1].ToLower()  + " file(s)";
                    log.Info(processedMsg);
                    Console.WriteLine(processedMsg);
                }

            }
            catch (Exception ex)
            {
                String errorMsg = ex.Message + "\n" + ex.StackTrace;
                log.Error(errorMsg);
                Console.WriteLine(errorMsg);

            }
        }


        private static void initLogger()
        {
            try
            {
                XmlConfigurator.Configure(new System.IO.FileInfo("config\\Params.xml"));
            }
            catch (Exception ex)
            {
                String errorMsg = "Error initializing logger.\n" + ex.Message;
                Console.WriteLine(errorMsg);
                throw ex;
            }
        }


        private static void ConvertToXml(IAdapter adapter, string searchPattern, string sourceFolder, string targetFolder)
        {
              bool hasProcessedFile = false;
              foreach (string sourceFile in Directory.EnumerateFiles(sourceFolder, searchPattern))
              {
                   hasProcessedFile = true;

                   log.Info(sourceFile);
                   adapter.ConvertToXml(sourceFile, targetFolder);
                           
              }

              if (!hasProcessedFile)
              {
                  string msg = "Did not find file matching the pattern " + searchPattern + " in folder " + sourceFolder + " to convert to xml.";
                  log.Info(msg);
                  Console.WriteLine(msg);
                  Environment.Exit(0);
              }
        }


        private static bool processFile(string infoType, string fileType)
        {
            string sourceFolder = ParamReader.getCoreParamValue("Folder", "Source");
            string targetFolder = ParamReader.getCoreParamValue("Folder", "Target");
            bool processed = false;
            switch (infoType.ToLower())
            {
                case INFOTYPE_XOFILTER:
                    processed=processXOFilterFile(fileType, sourceFolder, targetFolder);
                   break;

                case INFOTYPE_CLAIM:
                   processed=processClaimFile(fileType, sourceFolder, targetFolder);
                   break;

                default:
                   break;
            }
            return processed;
        }


        private static bool processXOFilterFile(string fileType, string sourceFolder, string targetFolder)
        {
            bool processed = false;
            switch (fileType.ToLower())
            {
                case FILETYPE_XLS:
                    IAdapter xlsxAdapter = new ExcelToXmlXOFilterAdapter();
                    ConvertToXml(xlsxAdapter, SEARCH_PATTERN_XLS, sourceFolder, targetFolder);
                    processed = true;
                    break;

                case FILETYPE_TEXT:
                    Console.WriteLine("Text format is not supported for XOFilter.");
                    break;

                case FILETYPE_CSV:
                    Console.WriteLine("CSV format is not supported for XOFilter.");
                    break;

                default:
                    break;
            }
            return processed;
        }


        private static bool processClaimFile(string fileType, string sourceFolder, string targetFolder)
        {
            bool processed = false;
            switch (fileType.ToLower())
            {
                case FILETYPE_TEXT:
                    IAdapter textAdapter = new TextToXmlAdapter();
                    ConvertToXml(textAdapter, SEARCH_PATTERN_TEXT, sourceFolder, targetFolder);
                    processed = true;
                    break;

                case FILETYPE_XLS:
                    IAdapter excelAdapter = new ExcelToXmlAdapter();
                    ConvertToXml(excelAdapter, SEARCH_PATTERN_XLS, sourceFolder, targetFolder);
                    processed = true;
                    break;

                case FILETYPE_CSV:
                    IAdapter csvAdapter = new CsvToXmlAdapter();
                    ConvertToXml(csvAdapter, SEARCH_PATTERN_CSV, sourceFolder, targetFolder);
                    processed = true;
                    break;

                default:
                    break;
            }
            return processed;
        }

    }
}
