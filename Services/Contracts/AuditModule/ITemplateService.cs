using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Services.AuditModule
{
   
    public interface ITemplateService 
    {
        Task<Result> GetAllTemplatesAsync();
        Task<Result> GetTemplateByIdAsync(int id);
        Task<Result> CreateTemplateAsync(AM_Template template);
        Task<Result> UpdateTemplateAsync(int id, AM_Template template);
        Task<Result> DeleteTemplateAsync(int id);
        Task<Result> GenerateQrCodeAsync(int id);
        Task<Result> GetTemplateDetailsAsync(int id);
    }
}