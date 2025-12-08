// using System.Collections.Generic;
// using System.Threading.Tasks;
// using WebAPI.Models.AuditModule;

// namespace WebAPI.Repositories.AuditModule
// {
//     public interface IAMQuestionRepository
//     {
//         Task<List<AM_Question>> GetByTemplateIdAsync(int templateId);
//         Task<List<AM_Question>> GetBySectionIdAsync(int sectionId);
//         Task<AM_Question> GetByIdAsync(int id);
//         Task CreateAsync(AM_Question question);
//         Task UpdateAsync(AM_Question question);
//         Task DeleteAsync(int id);
//         Task ReorderQuestionsAsync(int templateId, List<int> questionIds);
//         Task SoftDeleteBySectionIdsAsync(IEnumerable<int> sectionIds);
//         Task<List<AM_Compliance>>GetComplianceById(int templateId);
//         Task<AM_Question> GetQuestionByIdAsync(int questionId);
//     }
// }

using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;

namespace WebAPI.Repositories.AuditModule
{
    public interface IAMQuestionRepository
    {
        // Existing + New parent-based queries
        Task<List<AM_Question>> GetByTemplateIdAsync(int templateId);
        Task<List<AM_Question>> GetBySectionIdAsync(int sectionId);
        Task<List<AM_Question>> GetByChapterIdAsync(int chapterId);     // New
        Task<List<AM_Question>> GetByStandardIdAsync(int standardId);   // New

        Task<AM_Question> GetByIdAsync(int id);
        Task CreateAsync(AM_Question question);
        Task UpdateAsync(AM_Question question);
        Task DeleteAsync(int id);  // Soft delete

        // Kept for backward compatibility or future use
      Task ReorderBySectionAsync(int sectionId, List<int> questionIds);
        Task ReorderByChapterAsync(int chapterId, List<int> questionIds);
        Task ReorderByStandardAsync(int standardId, List<int> questionIds);
        // Task SoftDeleteBySectionIdsAsync(IEnumerable<int> sectionIds);

        // Untouched as requested
        Task<List<AM_Compliance>> GetComplianceById(int templateId);
        Task<AM_Question> GetQuestionByIdAsync(int questionId);
    }
}