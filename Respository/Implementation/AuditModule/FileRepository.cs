using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
//using WebAPI.Models.FileModule;
//using WebAPI.Repository.Contracts.FileModule;
using WebAPI.Respository.Contracts.AuditModule;

namespace WebAPI.Repository.Implementation.FileModule
{
    public class FileRepository : IFileRepository
    {
        private readonly AppDbContext _context;

        public FileRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FileUploads> SaveFileAsync(FileUploads file)
        {
            _context.FileUploads.Add(file);
            await _context.SaveChangesAsync();
            return file;
        }

        public async Task<FileUploads> GetFileByNameAsync(string fileName)
        {
            return await _context.FileUploads.FirstOrDefaultAsync(f => f.FileName == fileName);
        }

        public async Task<List<FileUploads>> GetAllFilesAsync()
        {
            return await _context.FileUploads.ToListAsync();
        }
    }
}
