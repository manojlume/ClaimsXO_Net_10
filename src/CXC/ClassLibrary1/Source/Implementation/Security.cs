using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using CXCSecurity.Config;
using log4net;

namespace CXCSecurity.Source.Implementation
{
    public class Security
    {
        private static readonly byte[] encryptionKey;
        private static readonly byte[] encryptionIV;

        private static readonly ILog log = LogManager.GetLogger(typeof(Security));

        static Security()
        {
            try
            {
                (encryptionKey, encryptionIV) = GetKeyAndIv();
            }
            catch (Exception e)
            {
                String errorMsg = "Error in Security.\n" + e.Message + "\n" + e.StackTrace;
                Console.WriteLine(errorMsg);
                log.Error(errorMsg);

                throw;
            }
        }

        public String Encrypt(String plainStr)
        {
            if (String.IsNullOrEmpty(plainStr))
            {
                return String.Empty;
            }

            byte[] encrypted = EncryptStringToBytes_AES(plainStr, encryptionKey, encryptionIV);

            return Convert.ToBase64String(encrypted);
        }

        public String Decrypt(String encryptedStr)
        {
            if (String.IsNullOrEmpty(encryptedStr))
            {
                return String.Empty;
            }

            byte[] encryptedBytes = Convert.FromBase64String(encryptedStr);

            return DecryptStringFromBytes_AES(encryptedBytes, encryptionKey, encryptionIV);
        }

        private static (byte[] Key, byte[] IV) GetKeyAndIv()
        {
            string passPhrase = SecurityConfig.GetParam(Constants.RIJNDAEL_PASS_PHRASE);
            string saltValue = SecurityConfig.GetParam(Constants.RIJNDAEL_SALT_VALUE);
            string hashAlgorithm = SecurityConfig.GetParam(Constants.RIJNDAEL_HASH_ALGORITHM);
            int passwordIterations = Convert.ToInt16(SecurityConfig.GetParam(Constants.RIJNDAEL_PASSWORD_ITERATIONS));
            string initVector = SecurityConfig.GetParam(Constants.RIJNDAEL_INIT_VECTOR);
            int keySize = Convert.ToInt16(SecurityConfig.GetParam(Constants.RIJNDAEL_KEY_SIZE));

            byte[] initVectorBytes = Encoding.UTF8.GetBytes(initVector);
            byte[] saltValueVectorBytes = Encoding.UTF8.GetBytes(saltValue);

            PasswordDeriveBytes pwdBytes = new PasswordDeriveBytes(passPhrase, saltValueVectorBytes, hashAlgorithm, passwordIterations);

            byte[] keyBytes = pwdBytes.GetBytes(keySize / 8);

            return (keyBytes, initVectorBytes);
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times", Justification = "These 3 are Microsoft provided classes and their Dispose method can safely be called multiple times (without throwing an exception)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeSmell.Critical", "S3966:Objects should not be disposed more than once", Justification = "These 3 are Microsoft provided classes and their Dispose method can safely be called multiple times (without throwing an exception)")]
        private static byte[] EncryptStringToBytes_AES(string plainText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("plainText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");


            // Declare the Aes object
            // used to encrypt the data.
            Aes aesAlg = null;

            try
            {
                // Create an Aes object
                // with the specified key and IV.
                aesAlg = Aes.Create();
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for encryption.
                using (MemoryStream msEncrypt = new MemoryStream()) //NOSONAR
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write)) //NOSONAR
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt)) //NOSONAR
                        {

                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                    }
                    // Return the encrypted bytes from the memory stream.
                    return msEncrypt.ToArray();
                }

            }
            finally
            {
                // Clear the Aes object.
                if (aesAlg != null)
                    aesAlg.Clear();
            }


        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times", Justification = "These 3 are Microsoft provided classes and their Dispose method can safely be called multiple times (without throwing an exception)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeSmell.Critical", "S3966:Objects should not be disposed more than once", Justification = "These 3 are Microsoft provided classes and their Dispose method can safely be called multiple times (without throwing an exception)")]
        private static string DecryptStringFromBytes_AES(byte[] cipherText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");

            // Declare the Aes object
            // used to decrypt the data.
            Aes aesAlg = null;

            // Declare the string used to hold
            // the decrypted text.
            string plaintext = null;

            try
            {
                // Create an Aes object
                // with the specified key and IV.
                aesAlg = Aes.Create();
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(cipherText)) //NOSONAR
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read)) //NOSONAR
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt)) //NOSONAR

                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                    }
                }
            }
            finally
            {
                // Clear the Aes object.
                if (aesAlg != null)
                    aesAlg.Clear();
            }

            return plaintext;
        }

    }
}
