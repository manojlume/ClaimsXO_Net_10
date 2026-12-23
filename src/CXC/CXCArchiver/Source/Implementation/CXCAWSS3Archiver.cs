using Amazon.S3;
using Amazon.S3.Model;
using CXCArchiver.Source.Interface;
using log4net;
using System;
using System.IO;
using System.Text;
using System.Threading;

namespace CXCArchiver.Source.Implementation
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "Disposed in Finalizer")]
    sealed class CXCAWSS3Archiver : IArchiver
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CXCAWSS3Archiver));

        private static readonly string CONFIG_NODE_PATH = "AmazonS3";
        private static readonly string FOLDER_DELIMITER = "/";

        private readonly AmazonS3Client s3Client = null;
        private readonly string bucketName = null;
        
        static readonly CXCAWSS3Archiver _instance = new CXCAWSS3Archiver();

        public static CXCAWSS3Archiver Instance
        {
            get
            {
                return _instance;
            }
        }

        ~CXCAWSS3Archiver()
        {
            if (s3Client != null) s3Client.Dispose();

        }  


        private CXCAWSS3Archiver()
        {
            string accessKey = Config.ArchiverConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_NODE_ACCESS_KEY);

            string secretKey = Config.ArchiverConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_NODE_SECRET_KEY);
            secretKey = Config.ArchiverConfig.decrypt(secretKey);

            s3Client = new AmazonS3Client(accessKey, secretKey, Amazon.RegionEndpoint.USEast1);

            bucketName = Config.ArchiverConfig.getDBParam(CONFIG_NODE_PATH + "/" + Constants.CONFIG_NODE_BUCKET_NAME);
        }


        public bool Archive(string sourceFileNameWithPath, string targetFolderName, bool removeSourceFile = true)
        {

            bool result = false;
            string archiveFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
            if (FileExistsInS3(archiveFileName, targetFolderName))
            {
                archiveFileName = archiveFileName + DateTime.Now.ToString(Constants.DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN);
            }

            string targetFolderNameWithBucket = System.IO.Path.Combine(bucketName, targetFolderName);
            targetFolderNameWithBucket = targetFolderNameWithBucket.Replace(@"\", FOLDER_DELIMITER);


            try
            {
                PutObjectRequest request = new PutObjectRequest();
                request.BucketName = targetFolderNameWithBucket;
                request.FilePath = sourceFileNameWithPath;
                request.Key = archiveFileName;
                request.ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256;

                PutObjectResponse response = s3Client.PutObjectAsync(request).GetAwaiter().GetResult();
                if (response != null)
                {
                    if (removeSourceFile)
                    {
                        System.IO.File.Delete(sourceFileNameWithPath);
                    }
                    result = true;
                }
            }
            catch
            {
                StringBuilder errMsg = new StringBuilder("Error archiving file: ").Append(sourceFileNameWithPath);
                errMsg.Append(" in ").Append(targetFolderName).Append(" folder in S3");
                log.Error(errMsg.ToString());
                throw;
            }

            return result;
        }


        public bool Archive(string sourceFileNameWithPath, string targetFileName, string targetFolderName, bool removeSourceFile = true)
        {

            bool result = false;
            string archiveFileName = targetFileName;
            if (FileExistsInS3(archiveFileName, targetFolderName))
            {
                archiveFileName = archiveFileName + DateTime.Now.ToString(Constants.DATETIME_FORMAT_YEAR_FIRST_WITH_HYPHEN);
            }

            string targetFolderNameWithBucket = System.IO.Path.Combine(bucketName, targetFolderName);
            targetFolderNameWithBucket = targetFolderNameWithBucket.Replace(@"\", FOLDER_DELIMITER);


            try
            {
                PutObjectRequest request = new PutObjectRequest();
                request.BucketName = targetFolderNameWithBucket;
                request.FilePath = sourceFileNameWithPath;
                request.Key = archiveFileName;
                request.ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256;

                PutObjectResponse response = s3Client.PutObjectAsync(request).GetAwaiter().GetResult();
                if (response != null)
                {
                    if (removeSourceFile)
                    {
                        System.IO.File.Delete(sourceFileNameWithPath);
                    }
                    result = true;
                }
            }
            catch
            {
                StringBuilder errMsg = new StringBuilder("Error archiving file: ").Append(sourceFileNameWithPath);
                errMsg.Append(" in ").Append(targetFolderName).Append(" folder in S3");
                log.Error(errMsg.ToString());
                throw;
            }

            return result;
        }
                

        public bool Retrieve(string sourceFileNameWithPath, string targetFileName, string targetFolderName)
        {

            bool result = false;
            string sourceFileName = System.IO.Path.GetFileName(sourceFileNameWithPath);
            string targetFileNameWithPath = Path.Combine(targetFolderName, targetFileName);
            try
            {
                if (File.Exists(targetFileNameWithPath))
                {
                    File.Delete(targetFileNameWithPath);
                }

                string sourceFolder = System.IO.Path.GetDirectoryName(sourceFileNameWithPath);
                if (FileExistsInS3(sourceFileName, sourceFolder))
                {
                    if (!System.IO.Directory.Exists(targetFolderName))
                    {
                        System.IO.Directory.CreateDirectory(targetFolderName);
                    }

                    string sourceFolderNameWithBucket = System.IO.Path.Combine(bucketName, sourceFolder);
                    sourceFolderNameWithBucket = sourceFolderNameWithBucket.Replace(@"\", FOLDER_DELIMITER);

                    GetObjectRequest request = new GetObjectRequest();
                    request.BucketName = sourceFolderNameWithBucket;
                    request.Key = sourceFileName;

                    using (GetObjectResponse response = s3Client.GetObjectAsync(request).GetAwaiter().GetResult())
                    {
                        response.WriteResponseStreamToFileAsync(targetFileNameWithPath, false, CancellationToken.None).GetAwaiter().GetResult();
                        result = true;
                    }
                }
                else
                {
                    throw new FileNotFoundException("File does not exist in Archive");
                }



            }
            catch
            {
                StringBuilder errMsg = new StringBuilder("Error retrieving file: ").Append(sourceFileNameWithPath);
                errMsg.Append(" in ").Append(targetFolderName).Append(" folder in S3");
                log.Error(errMsg.ToString());
                throw;
            }

            return result;
        }

        
        private bool FileExistsInS3(string fileName, string folderPathWithoutBucket)
        {
            bool result = false;

            StringBuilder fileNameWithPath = new StringBuilder(folderPathWithoutBucket.Replace(@"\", FOLDER_DELIMITER));
            fileNameWithPath.Append(FOLDER_DELIMITER).Append(fileName);

            try
            {
                ListObjectsRequest request = new ListObjectsRequest();
                request.BucketName = bucketName;

                request.Prefix = fileNameWithPath.ToString();
                request.Delimiter = FOLDER_DELIMITER;

                ListObjectsResponse response = s3Client.ListObjectsAsync(request).GetAwaiter().GetResult();
                if (response != null && response.S3Objects != null && response.S3Objects.Count > 0)
                {
                    result = true;
                }

            }
            catch
            {
                StringBuilder errMsg = new StringBuilder("Error while checking for existence of file in S3: ").Append(fileNameWithPath);
                log.Error(errMsg.ToString());
                throw;
            }

            return result;

        }

       
               
    }

}
