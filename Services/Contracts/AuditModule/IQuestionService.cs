// using System.Collections.Generic;
// using System.Threading.Tasks;
// using WebAPI.Models.AuditModule;
// using WebAPI.Models.Common;

// namespace WebAPI.Services.AuditModule
// {
//     public interface IQuestionService
//     {
//         Task<Result> GetQuestionsByTemplateIdAsync(int templateId);
//         Task<Result> GetQuestionsBySectionIdAsync(int templateId, int sectionId);
//         Task<Result> GetQuestionByIdAsync(int id);
//         Task<Result> CreateTemplateQuestionAsync(int templateId, AM_Question question);
//         Task<Result> CreateSectionQuestionAsync(int templateId, int sectionId, AM_Question question);
//         Task<Result> UpdateQuestionAsync(int id, AM_Question question);
//         Task<Result> DeleteQuestionAsync(int id);
//         Task<Result> ReorderQuestionsAsync(int templateId, List<int> questionIds);
//         Task<Result> SoftDeleteQuestionsBySectionIdsAsync(int templateId, IEnumerable<int> sectionIds);
//         Task<Result> GetQuestionComplianceMetricDataAsync(int templateId);

//         Task<Result> GetQuestionWithCompliance(int questionId);    
//     }
// }


using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Services.AuditModule
{
    public interface IQuestionService
    {
        // Unified Smart Create (Replaces all old Create methods)
        Task<Result> CreateQuestionAsync(AM_Question question, long loginUserId);

        // Read
        Task<Result> GetQuestionByIdAsync(int id);
        Task<Result> GetQuestionsBySectionAsync(int sectionId);
        Task<Result> GetQuestionsByChapterAsync(int chapterId);     // New
        Task<Result> GetQuestionsByStandardAsync(int standardId);   // New

        // Update & Delete
        Task<Result> UpdateQuestionAsync(int id, AM_Question updatedQuestion, long loginUserId);
        Task<Result> DeleteQuestionAsync(int id);

        // Optional: Keep for bulk operations (can stay if used elsewhere)
        Task<Result> ReorderQuestionsBySectionAsync(int sectionId, List<int> questionIds);
        Task<Result> ReorderQuestionsByChapterAsync(int chapterId, List<int> questionIds);
        Task<Result> ReorderQuestionsByStandardAsync(int standardId, List<int> questionIds);
        // Task<Result> SoftDeleteQuestionsBySectionIdsAsync(int templateId, IEnumerable<int> sectionIds);

        // Kept 100% Untouched as requested
        Task<Result> GetQuestionComplianceMetricDataAsync(int templateId);
        Task<Result> GetQuestionWithCompliance(int questionId);
    }
}