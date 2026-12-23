
namespace CXCArchiver
{
    public static class Constants
    {
        
        #region Config Nodes
        public static readonly string CONFIG_NODE_ARCHIVER_NAME = "Name";
        public static readonly string CONFIG_NODE_ARCHIVER_TYPE_NAME = "TypeName";
        public static readonly string CONFIG_NODE_ACCESS_KEY = "AccessKey";
        public static readonly string CONFIG_NODE_SECRET_KEY = "SecretKey";
        public static readonly string CONFIG_NODE_BUCKET_NAME = "BucketName";


        public static readonly string CONFIG_NODE_TARGET_PATH_IS_RELATIVE = "TARGETPathInDBIsRelative";
        public static readonly string CONFIG_NODE_TARGET_ROOT_FOLDER = "TargetRootFolder";
        #endregion Config Nodes


        #region Date & Date Time format
        public static readonly string DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN = "yyyy-MM-dd-HH-mm-ss";
        #endregion Date & Date Time format


        #region Messages
        public static readonly string MSG_ARCHIVER_NOT_SUPPORTED = "This Archiver is not supported";
        public static readonly string MSG_TARGET_ROOT_FOLDER_NOT_SPECIFIED = "Target Root Folder is not specified in config";
        #endregion Messages

    }
}
