using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;


namespace CXC
{
    public class Security
    {
        private static readonly RijndaelManaged myRinjdael;


        static Security()
        {
            try
            {
                myRinjdael = getRijndaelManagedInstance();
            }
            catch (Exception e)
            {
                String errorMsg = "Error in Security.\n" + e.Message + "\n" + e.StackTrace;
                
                throw e;
            }
        }

        public static string Encrypt(string plainStr)
        {
            if (String.IsNullOrEmpty(plainStr))
            {
                return String.Empty;
            }

            byte[] encrypted = encryptStringToBytes_AES(plainStr, myRinjdael.Key, myRinjdael.IV);

            return Convert.ToBase64String(encrypted);
        }

        public static string Decrypt(string encryptedStr)
        {
            if (String.IsNullOrEmpty(encryptedStr))
            {
                return String.Empty;
            }

            byte[] encryptedBytes = Convert.FromBase64String(encryptedStr);

            return decryptStringFromBytes_AES(encryptedBytes, myRinjdael.Key, myRinjdael.IV);
        }

        private static RijndaelManaged getRijndaelManagedInstance()
        {
            string passPhrase = "5!9T#840*M7";
            string saltValue = "4)2J0M^9$A1";
            string hashAlgorithm = "MD5";
            int passwordIterations = 3;
            string initVector = "I@5L2P1S$N!*P$AR";
            int keySize = 256;

            byte[] initVectorBytes = Encoding.UTF8.GetBytes(initVector);
            byte[] saltValueVectorBytes = Encoding.UTF8.GetBytes(saltValue);

            PasswordDeriveBytes pwdBytes = new PasswordDeriveBytes(passPhrase, saltValueVectorBytes, hashAlgorithm, passwordIterations);

            byte[] keyBytes = pwdBytes.GetBytes(keySize / 8);

            RijndaelManaged thisRijndael = new RijndaelManaged();

            thisRijndael.Key = keyBytes;
            thisRijndael.IV = initVectorBytes;

            return thisRijndael;
        }

        private static byte[] encryptStringToBytes_AES(string plainText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("plainText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");

            // Declare the stream used to encrypt to an in memory
            // array of bytes.
            MemoryStream msEncrypt = null;

            // Declare the RijndaelManaged object
            // used to encrypt the data.
            RijndaelManaged aesAlg = null;

            try
            {
                // Create a RijndaelManaged object
                // with the specified key and IV.
                aesAlg = new RijndaelManaged();
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for encryption.
                msEncrypt = new MemoryStream();
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {

                        //Write all data to the stream.
                        swEncrypt.Write(plainText);
                    }
                }
            }
            finally
            {
                // Clear the RijndaelManaged object.
                if (aesAlg != null)
                    aesAlg.Clear();
            }

            // Return the encrypted bytes from the memory stream.
            return msEncrypt.ToArray();
        }

        private static string decryptStringFromBytes_AES(byte[] cipherText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");

            // Declare the RijndaelManaged object
            // used to decrypt the data.
            RijndaelManaged aesAlg = null;

            // Declare the string used to hold
            // the decrypted text.
            string plaintext = null;

            try
            {
                // Create a RijndaelManaged object
                // with the specified key and IV.
                aesAlg = new RijndaelManaged();
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))

                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                    }
                }
            }
            finally
            {
                // Clear the RijndaelManaged object.
                if (aesAlg != null)
                    aesAlg.Clear();
            }

            return plaintext;
        }

    }
}
