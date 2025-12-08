using System.Net.Http;
using System.Threading.Tasks;
using System;
using System.IO;

namespace WebAPI.Helpers.Common
{
    public class AttachmentDownload
    {

        public async Task<byte[]> DownloadFileAsync(string fileUrl)
        {
            // Determine the project base path
            string currentBasePath = AppDomain.CurrentDomain.BaseDirectory;
            string projectBasePath = currentBasePath;
            if (currentBasePath.Contains("bin"))
            {
                projectBasePath = Path.GetFullPath(Path.Combine(currentBasePath, @"..\..\.."));
            }
            else
            {
                projectBasePath = currentBasePath;
            }

            // Combine the base path with the file URL
            string attachmentFilePath = Path.Combine(projectBasePath, fileUrl);

            // Validate the file path
            if (string.IsNullOrWhiteSpace(attachmentFilePath))
            {
                throw new ArgumentException("File URL cannot be null or empty.", nameof(fileUrl));
            }

            if (!File.Exists(attachmentFilePath))
            {
                throw new FileNotFoundException("The requested file was not found.", attachmentFilePath);
            }

            // Read the file and return its content as a byte array
            try
            {
                return await File.ReadAllBytesAsync(attachmentFilePath);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error occurred while reading the file: {ex.Message}", ex);
            }
        }

    }
}
