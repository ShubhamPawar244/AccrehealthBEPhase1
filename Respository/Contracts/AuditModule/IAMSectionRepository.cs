using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using System;

namespace WebAPI.Repositories.AuditModule
{

    public interface IAMSectionRepository
    { 
        Task<List<AM_Section>> GetByTemplateIdAsync(int templateId);
        Task<AM_Section> GetByIdAsync(int id);
        Task<AM_Section> CreateAsync(AM_Section section);
        Task UpdateSectionAsync(AM_Section section);
        Task<bool> DeleteSectionByIdAsync(int id);
        Task<bool> DeleteAssociatedEntitiesAsync(int sectionId);
        Task<bool> SectionNameExistsInScopeAsync(int templateId, string name);
        Task UpdateSectionOrderAsync(int sectionId, int displayOrder);
        Task<bool> TemplateExistsAsync(int templateId);
        Task<bool> HasAssociatedQuestionsAsync(int sectionId);
        Task<int> GetNonDeletedSectionCountAsync(int templateId);
        Task UpdateTemplateHasSectionsAsync(int templateId);
        Task<bool> SectionExistsAsync(int sectionId);
    }
}