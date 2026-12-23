using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CXCFileReader;
using Microsoft.Build.Framework;
using Task = Microsoft.Build.Utilities.Task;

namespace CommandFileTransformation
{
    public class CommandFileTransformation : Task
    {
        [Required]
        public string SpreadsheetFiles { get; set; }
        [Required]
        public string LayoutFiles { get; set; }
        [Required]
        public string TabName { get; set; }
        [Required]
        public string Environment { get; set; }
        [Required]
        public string InputFiles { get; set; }
        [Required]
        public string OutputFiles { get; set; }
        [Required]
        public string VariableColumnName { get; set; }


        [Output]
        public string ErrorMessage { get; set; }

        public static DataTable ReadSettings(string filePath, string layoutFilePath, string sheetTabName)
        {
            DataTable dt = CXCFileReader.Excel.ExcelFileReader.ParseToDataTable(filePath, layoutFilePath, sheetTabName);

            return dt;
        }

        public override bool Execute()
        {
            //System.Diagnostics.Debugger.Launch();
            var status = TransformCommandFile();
            return status;
        }

        private bool TransformCommandFile()
        {
            try
            {

                DataTable dt = ReadSettings(SpreadsheetFiles, LayoutFiles, TabName);

                DataView view = new DataView(dt);

                DataTable dtSelectedEnv = view.ToTable(false, VariableColumnName, Environment);

                string commandFileText = File.ReadAllText(InputFiles);

                using (StreamWriter sw = new StreamWriter(OutputFiles, false))
                {
                    foreach (DataRow item in dtSelectedEnv.Rows)
                    {

                        var variableName = Convert.ToString(item[0].ToString());
                        var variableValue = Convert.ToString(item[1].ToString());

                        //string pattern = @variableName + "=.*";
                        //commandFileText = Regex.Replace(commandFileText, pattern, variableName + "=" + variableValue);
                        commandFileText = commandFileText.Replace("${" + variableName + "}", variableValue);

                    }
                    sw.WriteLine(commandFileText);
                    sw.Flush();

                }

            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return false;
            }
            return true;
        }
    }
}
