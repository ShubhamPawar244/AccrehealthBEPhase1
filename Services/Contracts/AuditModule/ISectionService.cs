using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Services.AuditModule
{
    public interface ISectionService
    { 
      Task<Result> GetSectionsByTemplateIdAsync(int templateId);
        Task<Result> GetSectionByIdAsync(int templateId, int id);
        Task<Result> CreateSectionAsync(int templateId, AM_Section section);
        Task<Result> UpdateSectionAsync(int templateId, int id, AM_Section section);
        Task<Result> DeleteSectionAsync(int templateId, int id);
        Task<Result> UpdateSectionDisplayOrderAsync(int templateId, int id, int displayOrder);
        Task<bool> TemplateExistsAsync(int templateId);
    }
}