using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using System;

namespace WebAPI.Repositories.AuditModule
{
    public interface IAMTemplateRepository {
       Task<List<AM_Template>> GetAllAsync();
        Task<AM_Template> GetByIdAsync(int id);
        Task<AM_Template> CreateAsync(AM_Template template);
        Task UpdateTemplateAsync(AM_Template template);
        Task<bool> DeleteTemplateByIdAsync(int id);
        Task<bool> TemplateExistsAsync(int templateId);
        Task<bool> HasAssociatedChaptersAsync(int templateId);
        Task<bool> IsTemplateNameUniqueAsync(string name);
        Task<bool> DeleteAssociatedEntitiesAsync(int templateId);
    }
}
