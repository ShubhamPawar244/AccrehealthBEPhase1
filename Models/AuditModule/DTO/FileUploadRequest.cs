using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace WebAPI.Models.AuditModule.DTO
{
    public class FileUploadRequest
    {
        public IFormFile File { get; set; }
        public string? FileName { get; set; }
    }


    public class ExcelRecord
    {
        // A dynamic row structure that works for any Excel file
        public Dictionary<string, object> Data { get; set; } = new Dictionary<string, object>();
    }


}


