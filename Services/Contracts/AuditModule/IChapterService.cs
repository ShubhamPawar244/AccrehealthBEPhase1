using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Services.AuditModule
{
    public interface IChapterService
    {
       Task<Result> GetChaptersByTemplateIdAsync(int templateId);
       
        Task<Result> CreateChapterAsync(int templateId, AM_Chapter chapter);
        Task<Result> UpdateChapterAsync(int templateId, int id, AM_Chapter chapter);
        Task<Result> DeleteChapterAsync(int templateId, int id);
        Task<Result> UpdateChapterDisplayOrderAsync(int templateId, int id, int displayOrder);
        Task<Result> ReorderChaptersAsync(int templateId, Dictionary<int, int> chapterOrders);
        Task<bool> TemplateExistsAsync(int templateId);
        Task<bool> ChapterExistsAsync(int chapterId);
        Task<Result> GetAllChapterAsync();
        Task<Result> GetChapterWithQustions(int chapterId);
        Task<Result> GetChapterByIdAsync(int templateId, int id);
    }
}