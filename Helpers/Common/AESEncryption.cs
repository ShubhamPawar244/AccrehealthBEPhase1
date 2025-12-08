using System.Text;
using System;
using System.Security.Cryptography;

namespace WebAPI.Helpers.Common
{
    public class AESEncryption
    {
        public readonly string _secretKey;

        public AESEncryption()
        {
            _secretKey = "A7x@K8z!L2m#Y9q$P4n%V5s^R3j&U6w*X1o(De7G)";
        }
        // Helper method to encrypt data using AES
        public string EncryptData(string plainText)
        {
            string secretKey = _secretKey;
            using (var aes = Aes.Create())
            {
                var key = GetKey(secretKey);
                aes.Key = key;
                aes.GenerateIV();

                var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                var plainBytes = Encoding.UTF8.GetBytes(plainText);
                var encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                // Combine IV and encrypted data for secure transmission
                var resultBytes = new byte[aes.IV.Length + encryptedBytes.Length];
                Buffer.BlockCopy(aes.IV, 0, resultBytes, 0, aes.IV.Length);
                Buffer.BlockCopy(encryptedBytes, 0, resultBytes, aes.IV.Length, encryptedBytes.Length);

                return Convert.ToBase64String(resultBytes);
            }
        }

        // Helper method to decrypt data using AES
        public string DecryptData(string encryptedText)
        {
            string secretKey = _secretKey;
            var encryptedBytesWithIV = Convert.FromBase64String(encryptedText);

            using (var aes = Aes.Create())
            {
                var key = GetKey(secretKey);
                aes.Key = key;

                // Extract IV from the encrypted data
                var iv = new byte[aes.BlockSize / 8];
                var encryptedBytes = new byte[encryptedBytesWithIV.Length - iv.Length];
                Buffer.BlockCopy(encryptedBytesWithIV, 0, iv, 0, iv.Length);
                Buffer.BlockCopy(encryptedBytesWithIV, iv.Length, encryptedBytes, 0, encryptedBytes.Length);

                aes.IV = iv;

                var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                var decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }

        // Helper method to generate a 256-bit key from the secret key
        private byte[] GetKey(string secretKey)
        {
            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(secretKey));
            }
        }
    }
}
