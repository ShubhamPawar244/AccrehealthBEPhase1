using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Repositories.AuditModule
{
    public interface IAMChapterRepository
    {
        Task<List<AM_Chapter>> GetByTemplateIdAsync(int templateId);
        Task<AM_Chapter> GetByIdAsync(int id);
        Task<AM_Chapter> CreateAsync(AM_Chapter chapter);
        Task UpdateChapterAsync(AM_Chapter chapter);
        Task<bool> DeleteChapterByIdAsync(int id);
        Task<bool> ChapterCodeExistsInTemplateAsync(int templateId, string code,string  chapterName);
        Task UpdateChapterOrderAsync(int chapterId, int displayOrder);
        Task BulkUpdateChapterOrdersAsync(Dictionary<int, int> chapterOrders);
        Task<bool> TemplateExistsAsync(int templateId);
        Task<bool> ChapterExistsAsync(int chapterId);
        Task<bool> HasAssociatedStandardsAsync(int chapterId);
        Task<int> GetNonDeletedChapterCountAsync(int templateId);
        Task UpdateTemplateHasChaptersAsync(int templateId);
        Task<bool> DeleteAssociatedEntitiesAsync(int chapterId);
        Task<List<AM_Chapter>> GetAllChapterAsync();
        Task<AM_Chapter> GetChapterWithQustionAsync(int chapterId);
    }
}