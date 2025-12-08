using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Services.AuditModule
{
    public interface IStandardService
    {
        Task<Result> GetStandardsByChapterIdAsync(int chapterId);
        Task<Result> GetStandardByIdAsync(int chapterId, int id);
        Task<Result> CreateStandardAsync(int chapterId, AM_Standard standard);
        Task<Result> UpdateStandardAsync(int chapterId, int id, AM_Standard standard);
        Task<Result> DeleteStandardAsync(int chapterId, int id);
        Task<Result> UpdateStandardDisplayOrderAsync(int chapterId, int id, int displayOrder);
        Task<Result> ReorderStandardsAsync(int chapterId, Dictionary<int, int> standardOrders);
        Task<bool> ChapterExistsAsync(int chapterId);
        Task<bool> TemplateExistsAsync(int templateId);
    }
}