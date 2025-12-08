using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;

namespace WebAPI.Respository.Contracts.AuditModule
{
    public interface IFileRepository
    {
        Task<FileUploads> SaveFileAsync(FileUploads file);
        Task<FileUploads> GetFileByNameAsync(string fileName);
        Task<List<FileUploads>> GetAllFilesAsync();
    }
}
