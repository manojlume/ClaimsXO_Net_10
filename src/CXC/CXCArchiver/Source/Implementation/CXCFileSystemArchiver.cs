using System;
using System.IO;
using System.Text;
using CXCArchiver.Source.Interface;
using log4net;

namespace CXCArchiver.Source.Implementation
{
    sealed class CXCFileSystemArchiver : IArchiver
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CXCFileSystemArchiver));
        

        static readonly CXCFileSystemArchiver _instance = new CXCFileSystemArchiver();


        public static CXCFileSystemArchiver Instance
        {
            get
            {
                return _instance;
            }
        }


        public bool Archive(string sourceFileNameWithPath, string targetFolderName, bool removeSourceFile = true)
        {

            string archiveFileName = Path.GetFileName(sourceFileNameWithPath);
            string archiveFileNameWithPath = Path.Combine(targetFolderName, archiveFileName);
            if (File.Exists(archiveFileNameWithPath))
            {
                archiveFileName = archiveFileName + DateTime.Now.ToString(Constants.DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN);
                archiveFileNameWithPath = Path.Combine(targetFolderName, archiveFileName);
            }


            if (removeSourceFile)
            {
                File.Move(sourceFileNameWithPath, archiveFileNameWithPath);
            }
            else
            {
                File.Copy(sourceFileNameWithPath, archiveFileNameWithPath);
            }
            return true;
        }


        public bool Archive(string sourceFileNameWithPath, string targetFileName, string targetFolderName, bool removeSourceFile = true)
        {
            string archiveFileName = targetFileName;
            string archiveFileNameWithPath = Path.Combine(targetFolderName, archiveFileName);
            if (File.Exists(archiveFileNameWithPath))
            {
                archiveFileName = archiveFileName + DateTime.Now.ToString(Constants.DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN);
                archiveFileNameWithPath = Path.Combine(targetFolderName, archiveFileName);
            }


            if (removeSourceFile)
            {
                File.Move(sourceFileNameWithPath, archiveFileNameWithPath);
            }
            else
            {
                File.Copy(sourceFileNameWithPath, archiveFileNameWithPath);
            }
            return true;
        }      


        public bool Retrieve(string sourceFileNameWithPath, string targetFileName, string targetFolderName)
        {
            bool result = false;
            string targetFileNameWithPath = Path.Combine(targetFolderName, targetFileName);
            try
            {
               
                if (File.Exists(targetFileNameWithPath))
                {
                    File.Delete(targetFileNameWithPath);
                }

                if (File.Exists(sourceFileNameWithPath))
                {
                     if (!System.IO.Directory.Exists(targetFolderName))
                     {
                         System.IO.Directory.CreateDirectory(targetFolderName);
                     }

                    File.Copy(sourceFileNameWithPath, targetFileNameWithPath);
                    result = true;
                }
                else
                {
                    throw new FileNotFoundException("File does not exist in Archive");
                }
            }
            catch
            {
                StringBuilder errMsg = new StringBuilder("Error retrieving file: ").Append(sourceFileNameWithPath);
                errMsg.Append(" in ").Append(targetFolderName).Append(" folder");
                log.Error(errMsg.ToString());
                throw;
            }
            return result;
        }

              
    }
}
