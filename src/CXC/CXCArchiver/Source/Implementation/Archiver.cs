using System;
using CXCArchiver.Source.Interface;

namespace CXCArchiver.Source.Implementation
{
    public class Archiver :IArchiver
    {
        private const string ARCHIVER_CLIENT_FILE_SYSTEM = "FileSystem";
        private const string ARCHIVER_CLIENT_AMAZON_S3 = "AmazonS3";

        private static IArchiver _instance=null;

        public static IArchiver Instance
        {
            get
            {
                return _instance;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1065:DoNotRaiseExceptionsInUnexpectedLocations", Justification = "We do not support any other Archiver types other than the ones listed in the static constructor")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeSmell.Blocker", "S3877:Exceptions should not be thrown from unexpected methods", Justification = "We do not support any other Archiver types other than the ones listed in the static constructor")]
        static Archiver ()
        {
            string archiverName = Config.ArchiverConfig.getDBParam(Constants.CONFIG_NODE_ARCHIVER_NAME);

            switch (archiverName)
            {
                case ARCHIVER_CLIENT_FILE_SYSTEM:
                    _instance = CXCFileSystemArchiver.Instance;
                    break;
                case ARCHIVER_CLIENT_AMAZON_S3:
                    _instance = CXCAWSS3Archiver.Instance;
                    break;
                default:
                    throw new ApplicationException(Constants.MSG_ARCHIVER_NOT_SUPPORTED); //NOSONAR
            }

        }


        public bool Archive(string sourceFileNameWithPath, string targetFolderName, bool removeSourceFile = true)
        {
            return _instance.Archive(sourceFileNameWithPath, targetFolderName, removeSourceFile);
        }


        public bool Archive(string sourceFileNameWithPath, string targetFileName, string targetFolderName, bool removeSourceFile = true)
        {
            return _instance.Archive(sourceFileNameWithPath, targetFileName, targetFolderName, removeSourceFile);
        }
        

        public bool Retrieve(string sourceFileNameWithPath, string targetFileName, string targetFolderName)
        {
            return _instance.Retrieve(sourceFileNameWithPath, targetFileName, targetFolderName);
        }


        
    }
}
