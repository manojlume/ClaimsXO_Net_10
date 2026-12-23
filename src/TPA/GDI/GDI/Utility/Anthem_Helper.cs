using System;
using System.Text;

namespace CXC.GDI.Utility
{
    class Anthem_Helper
    {
       
        public static string GetFileDateFromFileName(string sourceFileName, string serviceType, char delimiter = ' ')
        {
            string fileDateStr = null;

            string fileName = System.IO.Path.GetFileNameWithoutExtension(sourceFileName);

            if (fileName.ToUpper().Contains(GDI_Constants.PATTERN_REPROCESS))
            {
                fileDateStr = GDI_Constants.PATTERN_REPROCESS;
            }
            else
            {
                string[] fileNameParts = fileName.Split(delimiter);
                string yearPart = fileNameParts[1];
                string dayPart = fileNameParts[2];
                string monthPart = fileNameParts[3];
                StringBuilder dateStr=new StringBuilder(yearPart).Append("-").Append(monthPart).Append("-").Append(dayPart);
                DateTime fileDate= DateTime.Parse(dateStr.ToString());
                fileDateStr = String.Format(String.Format("{0:yyyy-MM-dd}", fileDate));
                 
                
            }

            return fileDateStr;
        }


    }
}
