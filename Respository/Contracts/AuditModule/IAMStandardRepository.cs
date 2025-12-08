using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using System;

namespace WebAPI.Repositories.AuditModule
{
   
    public interface IAMStandardRepository
    {
        Task<List<AM_Standard>> GetByTemplateIdAsync(int templateId);
        Task<List<AM_Standard>> GetByChapterIdAsync(int chapterId);
        Task<AM_Standard> GetByIdAsync(int id);
        Task<AM_Standard> CreateAsync(AM_Standard standard);
        Task UpdateStandardAsync(AM_Standard standard);
        Task<bool> DeleteStandardByIdAsync(int id);
       // Task<bool> StandardCodeExistsInTemplateAsync( string code);
        Task UpdateStandardOrderAsync(int standardId, int displayOrder);
        Task BulkUpdateStandardOrdersAsync(Dictionary<int, int> standardOrders);
        Task<bool> TemplateExistsAsync(int templateId);
        Task<bool> ChapterExistsAsync(int chapterId);
        Task<bool> StandardExistsAsync(int standardId);
        Task<bool> HasAssociatedMEsAsync(int standardId);
        Task<int> GetNonDeletedStandardCountAsync(int templateId);
        Task UpdateTemplateHasStandardsAsync(int templateId);
        Task<bool> DeleteAssociatedEntitiesAsync(int standardId);
        Task UpdateTemplateHasSectionsAsync(int templateId);
    }
}