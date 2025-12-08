using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.AuditModule.DTO;

namespace WebAPI.Services.Contracts.AuditModule
{
    public interface IFileService
    {
       
        /// Save file metadata to DB
        Task<FileUploads> SaveFileAsync(string fileName, string contentType, byte[] content);

        
        /// Get file metadata by filename
        Task<FileUploads> GetFileByNameAsync(string fileName);

        
        /// Get all uploaded files metadata
        Task<List<FileUploads>> GetAllFilesAsync();
        // Task<FileUploads> SaveFileAsync(string fileName, string contentType, byte[] content);

        Task<List<ExcelRecord>> ConvertExcelToJsonAsync(IFormFile file); //// For uploaded files  
        Task<List<ExcelRecord>> ConvertExcelToJsonAsync(byte[] fileContent);  // Convert Excel file from byte[] (from DB) to JSON
    }
}
