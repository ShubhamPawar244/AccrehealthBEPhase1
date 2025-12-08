// using Microsoft.EntityFrameworkCore;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using System;
// using WebAPI.Models.AuditModule;
// using WebAPI.Models.Common;


// namespace WebAPI.Repositories.AuditModule
// {
//     public class AMQuestionRepository : IAMQuestionRepository
//     {
//         private readonly AppDbContext _context;

//         public AMQuestionRepository(AppDbContext context)
//         {
//             _context = context;
//         }

//         public async Task<List<AM_Question>> GetByTemplateIdAsync(int templateId)
//         {
//             return await _context.AM_Questions
//                 .Include(q => q.Template)
//                 .Where(q => q.TemplateId == templateId && q.SectionId == null && !q.IsDeleted)
//                 .OrderBy(q => q.DisplayOrder)
//                 .ToListAsync();
//         }

//         public async Task<List<AM_Question>> GetBySectionIdAsync(int sectionId)
//         {
//             return await _context.AM_Questions
//                 .Include(q => q.Template)
//                 .Include(q => q.Section)
//                 .Where(q => q.SectionId == sectionId && !q.IsDeleted)
//                 .OrderBy(q => q.DisplayOrder)
//                 .ToListAsync();
//         }

//         public async Task<AM_Question> GetByIdAsync(int id)
//         {
//             return await _context.AM_Questions
//                 .Include(q => q.Template)
//                 .Include(q => q.Section)
//                 .FirstOrDefaultAsync(q => q.Id == id && !q.IsDeleted);
//         }

//         public async Task CreateAsync(AM_Question question)
//         {
//             await _context.AM_Questions.AddAsync(question);
//             await _context.SaveChangesAsync();
//         }

//         public async Task UpdateAsync(AM_Question question)
//         {
//             _context.AM_Questions.Update(question);
//             await _context.SaveChangesAsync();
//         }

//         public async Task DeleteAsync(int id)
//         {
//             var question = await _context.AM_Questions.FindAsync(id);
//             if (question != null)
//             {
//                 question.IsDeleted = true;
//                 question.UpdatedAt = DateTime.UtcNow;
//                 await _context.SaveChangesAsync();
//             }
//         }

//         public async Task ReorderQuestionsAsync(int templateId, List<int> questionIds)
//         {
//             var questions = await _context.AM_Questions
//                 .Where(q => q.TemplateId == templateId && !q.IsDeleted)
//                 .ToListAsync();

//             for (int i = 0; i < questionIds.Count; i++)
//             {
//                 var question = questions.FirstOrDefault(q => q.Id == questionIds[i]);
//                 if (question != null)
//                 {
//                     question.DisplayOrder = i + 1;
//                     question.UpdatedAt = DateTime.UtcNow;
//                 }
//             }

//             await _context.SaveChangesAsync();
//         }

//         public async Task SoftDeleteBySectionIdsAsync(IEnumerable<int> sectionIds)
//         {
//             var sectionIdList = sectionIds.ToList();
//             var questions = await _context.AM_Questions
//                 .Where(q => q.SectionId.HasValue && sectionIdList.Contains(q.SectionId.Value) && !q.IsDeleted)
//                 .ToListAsync();

//             foreach (var question in questions)
//             {
//                 question.IsDeleted = true;
//                 question.UpdatedAt = DateTime.UtcNow;
//             }

//             await _context.SaveChangesAsync();
//         }

//         public async Task<List<AM_Compliance>>GetComplianceById(int templateId)
//         {
//             return await _context.AM_ComplianceMappings
//              .Where(c => c.TemplateId == templateId && !c.IsDeleted)
//         .OrderBy(c => c.DisplayOrder)
//         .ToListAsync();
//         }
//         public async Task<AM_Question> GetQuestionByIdAsync(int questionId)
// {
//     return await _context.AM_Questions
//         .FirstOrDefaultAsync(q => q.Id == questionId && !q.IsDeleted);
// }

//     }
// }


using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using System;


namespace WebAPI.Repositories.AuditModule
{
    public class AMQuestionRepository : IAMQuestionRepository
    {
        private readonly AppDbContext _context;

        public AMQuestionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AM_Question>> GetByTemplateIdAsync(int templateId)
        {
            return await _context.AM_Questions
                .Where(q => q.TemplateId == templateId && !q.IsDeleted)
                .OrderBy(q => q.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<AM_Question>> GetBySectionIdAsync(int sectionId)
        {
            return await _context.AM_Questions
                .Where(q => q.SectionId == sectionId && !q.IsDeleted)
                .OrderBy(q => q.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<AM_Question>> GetByChapterIdAsync(int chapterId)
        {
            return await _context.AM_Questions
                .Where(q => q.ChapterId == chapterId && !q.IsDeleted)
                .OrderBy(q => q.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<AM_Question>> GetByStandardIdAsync(int standardId)
        {
            return await _context.AM_Questions
                .Where(q => q.StandardId == standardId && !q.IsDeleted)
                .OrderBy(q => q.DisplayOrder)
                .ToListAsync();
        }

        public async Task<AM_Question> GetByIdAsync(int id)
        {
            return await _context.AM_Questions
                .Include(q => q.Template)
                .Include(q => q.Section)
                .Include(q => q.Chapter)
                .Include(q => q.Standard)
                .FirstOrDefaultAsync(q => q.Id == id && !q.IsDeleted);
        }

        public async Task CreateAsync(AM_Question question)
        {
            await _context.AM_Questions.AddAsync(question);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AM_Question question)
        {
            _context.AM_Questions.Update(question);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var question = await _context.AM_Questions.FindAsync(id);
            if (question != null)
            {
                question.IsDeleted = true;
                question.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        // Kept untouched as requested
        public async Task<List<AM_Compliance>> GetComplianceById(int templateId)
        {
            return await _context.AM_ComplianceMappings
                .Where(c => c.TemplateId == templateId && !c.IsDeleted)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
        }

        public async Task<AM_Question> GetQuestionByIdAsync(int questionId)
        {
            return await _context.AM_Questions
                .FirstOrDefaultAsync(q => q.Id == questionId && !q.IsDeleted);
        }

        public async Task ReorderBySectionAsync(int sectionId, List<int> questionIds)
{
    var questions = await _context.AM_Questions
        .Where(q => q.SectionId == sectionId && !q.IsDeleted && questionIds.Contains(q.Id))
        .ToListAsync();

    for (int i = 0; i < questionIds.Count; i++)
    {
        var question = questions.FirstOrDefault(q => q.Id == questionIds[i]);
        if (question != null)
        {
            question.DisplayOrder = i + 1;
            question.UpdatedAt = DateTime.UtcNow;
        }
    }

    await _context.SaveChangesAsync();
}

public async Task ReorderByChapterAsync(int chapterId, List<int> questionIds)
{
    var questions = await _context.AM_Questions
        .Where(q => q.ChapterId == chapterId && !q.IsDeleted && questionIds.Contains(q.Id))
        .ToListAsync();

    for (int i = 0; i < questionIds.Count; i++)
    {
        var question = questions.FirstOrDefault(q => q.Id == questionIds[i]);
        if (question != null)
        {
            question.DisplayOrder = i + 1;
            question.UpdatedAt = DateTime.UtcNow;
        }
    }

    await _context.SaveChangesAsync();
}

public async Task ReorderByStandardAsync(int standardId, List<int> questionIds)
{
    var questions = await _context.AM_Questions
        .Where(q => q.StandardId == standardId && !q.IsDeleted && questionIds.Contains(q.Id))
        .ToListAsync();

    for (int i = 0; i < questionIds.Count; i++)
    {
        var question = questions.FirstOrDefault(q => q.Id == questionIds[i]);
        if (question != null)
        {
            question.DisplayOrder = i + 1;
            question.UpdatedAt = DateTime.UtcNow;
        }
    }

    await _context.SaveChangesAsync();
}
    }
}