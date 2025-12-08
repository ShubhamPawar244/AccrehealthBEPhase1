using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace WebAPI.Helpers.Common
{
    public class LicenseGenerator
    {
        AESEncryption aES = new AESEncryption();

        // Method to generate encrypted license key
        public string GenerateLicenseKey(Dictionary<string, string> keyValuePairs)
        {
            // Convert key-value pairs to JSON
            var jsonData = JsonSerializer.Serialize(keyValuePairs);

            // Encrypt the JSON data
            var encryptedLicense = aES.EncryptData(jsonData);

            return encryptedLicense;
        }

        // Method to decrypt the license key and get key-value pairs back
        public Dictionary<string, string> DecryptLicenseKey(string encryptedLicenseKey)
        {
            // Decrypt the license key
            var decryptedData = aES.DecryptData(encryptedLicenseKey);

            // Deserialize JSON back to key-value pairs
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedData);

            return keyValuePairs;
        }
    }
}
