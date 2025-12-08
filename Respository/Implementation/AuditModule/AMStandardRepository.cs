// using Microsoft.EntityFrameworkCore;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using WebAPI.Models.AuditModule;
// using WebAPI.Models.Common;

// namespace WebAPI.Repositories.AuditModule
// {
//     public class AMStandardRepository : IAMStandardRepository
//     {
//         private readonly AppDbContext _context;


//         public AMStandardRepository(AppDbContext context)
//         {
//             _context = context;
//         }

//         public async Task<List<AM_Standard>> GetByTemplateIdAsync(int templateId)
//         {
//             // return await _context.Standards
//             //     .Include(s => s.amMeasurableElement)
//             //     // .Include(s => s.Sections)
//             //     // .ThenInclude(s => s.Questions)
//             //     .Where(s => s.TemplateId == templateId && !s.IsDeleted)
//             //     .ToListAsync();

//              return await _context.Standards
//                 .Include(s => s.amMeasurableElement.Where(me => !me.IsDeleted ))
//                 .Where(s => s.TemplateId == templateId && !s.IsDeleted)
//                 .ToListAsync();
//         }

//         public async Task<List<AM_Standard>> GetByChapterIdAsync(int chapterId)
//         {
//             // return await _context.Standards
//             //     .Include(s => s.amMeasurableElement)
//             //     // .Include(s => s.Sections)
//             //     // .ThenInclude(s => s.Questions)
//             //     .Where(s => s.ChapterId == chapterId && !s.IsDeleted)
//             //     .ToListAsync();


//             return await _context.Standards
//                 .Include(s => s.amMeasurableElement.Where(me => !me.IsDeleted ))
//                 .Where(s => s.ChapterId == chapterId && !s.IsDeleted)
//                 .ToListAsync();
//         }

//         public async Task<AM_Standard> GetByIdAsync(int id)
//         {
//             return await _context.Standards
//                .Include(s => s.amMeasurableElement.Where(me => !me.IsDeleted))
//                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted );
//         }

//         public async Task<AM_Standard> CreateAsync(AM_Standard standard)
//         {
//             _context.Standards.Add(standard);
//             await _context.SaveChangesAsync();
//             await UpdateTemplateHasStandardsAsync(standard.TemplateId);
//             return standard;
//         }

//         public async Task UpdateStandardAsync(AM_Standard standard)
//         {
//             _context.Standards.Update(standard);
//             await _context.SaveChangesAsync();
//         }

//         public async Task<bool> DeleteStandardByIdAsync(int id)
//         {
//             var standard = await _context.Standards.FindAsync(id);
//             if (standard == null || standard.IsDeleted) return false;
//             standard.IsDeleted = true;
//             standard.UpdatedAt = DateTime.UtcNow;
//             await DeleteAssociatedEntitiesAsync(id);
//             await UpdateTemplateHasStandardsAsync(standard.TemplateId);
//             await UpdateTemplateHasSectionsAsync(standard.TemplateId);
//             await _context.SaveChangesAsync();
//             return true;
//         }

//         public async Task<bool> DeleteAssociatedEntitiesAsync(int standardId)
//         {
//             // Soft-delete Measurable Elements
//             var measurableElements = await _context.amMeasurableElement
//                 .Where(me => me.Standard_Id == standardId && !me.IsDeleted)
//                 .ToListAsync();
//             foreach (var me in measurableElements)
//             {
//                 me.IsDeleted = true;
//                 me.Updated_DateTime = DateTime.UtcNow;
//             }

//             // Soft-delete Sections
//             // var sections = await _context.Sections
//             //     .Where(s => s.StandardId == standardId && !s.IsDeleted)
//             //     .ToListAsync();
//             // foreach (var section in sections)
//             // {
//             //     section.IsDeleted = true;
//             //     section.UpdatedAt = DateTime.UtcNow;
//             // }

//             // Soft-delete Questions
//             // var questions = await _context.AM_Questions
//             //     .Where(q => sections.Select(s => s.Id).Contains(q.SectionId) && !q.IsDeleted)
//             //     .ToListAsync();
//             // foreach (var question in questions)
//             // {
//             //     question.IsDeleted = true;
//             //     question.UpdatedAt = DateTime.UtcNow;
//             // }

//             await _context.SaveChangesAsync();
//             return true;
//         }

//         // public async Task<bool> StandardCodeExistsInTemplateAsync(int templateId, string code)
//         // {
//         //     return await _context.Standards
//         //         .AnyAsync(s => s.TemplateId == templateId && s.Code == code && !s.IsDeleted);
//         // }

//         public async Task UpdateStandardOrderAsync(int standardId, int displayOrder)
//         {
//             var standard = await _context.Standards.FindAsync(standardId);
//             if (standard != null && !standard.IsDeleted)
//             {
//                 standard.DisplayOrder = displayOrder;
//                 standard.UpdatedAt = DateTime.UtcNow;
//                 await _context.SaveChangesAsync();
//             }
//         }

//         public async Task BulkUpdateStandardOrdersAsync(Dictionary<int, int> standardOrders)
//         {
//             foreach (var order in standardOrders)
//             {
//                 var standard = await _context.Standards.FindAsync(order.Key);
//                 if (standard != null && !standard.IsDeleted)
//                 {
//                     standard.DisplayOrder = order.Value;
//                     standard.UpdatedAt = DateTime.UtcNow;
//                 }
//             }
//             await _context.SaveChangesAsync();
//         }

//         public async Task<bool> TemplateExistsAsync(int templateId)
//         {
//             return await _context.Templates.AnyAsync(t => t.Id == templateId && !t.IsDeleted && t.IsActive);
//         }

//         public async Task<bool> ChapterExistsAsync(int chapterId)
//         {
//             return await _context.Chapters.AnyAsync(c => c.Id == chapterId && !c.IsDeleted);
//         }

//         public async Task<bool> StandardExistsAsync(int standardId)
//         {
//             return await _context.Standards.AnyAsync(s => s.Id == standardId && !s.IsDeleted);
//         }

//         public async Task<bool> HasAssociatedMEsAsync(int standardId)
//         {
//             return await _context.amMeasurableElement.AnyAsync(me => me.Standard_Id == standardId && !me.IsDeleted);
//         }

//         public async Task<int> GetNonDeletedStandardCountAsync(int templateId)
//         {
//             return await _context.Standards
//                 .Where(s => s.TemplateId == templateId && !s.IsDeleted)
//                 .CountAsync();
//         }

//         public async Task UpdateTemplateHasStandardsAsync(int templateId)
//         {
//             var template = await _context.Templates.FindAsync(templateId);
//             if (template != null && !template.IsDeleted && template.IsActive)
//             {
//                 template.HasStandards = await GetNonDeletedStandardCountAsync(templateId) > 0;
//                 template.UpdatedAt = DateTime.UtcNow;
//                 await _context.SaveChangesAsync();
//             }
//         }

//         public async Task UpdateTemplateHasSectionsAsync(int templateId)
//         {
//             var template = await _context.Templates.FindAsync(templateId);
//             if (template != null && !template.IsDeleted && template.IsActive)
//             {
//                 template.HasSections = await _context.Sections
//                     .AnyAsync(s => s.TemplateId == templateId && !s.IsDeleted);
//                 template.UpdatedAt = DateTime.UtcNow;
//                 await _context.SaveChangesAsync();
//             }
//         }
//     }
// }


using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Repositories.AuditModule
{
    public class AMStandardRepository : IAMStandardRepository
    {
        private readonly AppDbContext _context;

        public AMStandardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AM_Standard>> GetByTemplateIdAsync(int templateId)
        {
            return await _context.Standards
                .Include(s => s.amMeasurableElement.Where(me => !me.IsDeleted))
                .Where(s => s.TemplateId == templateId && !s.IsDeleted)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<AM_Standard>> GetByChapterIdAsync(int chapterId)
        {
            return await _context.Standards
                .Include(s => s.amMeasurableElement.Where(me => !me.IsDeleted))
                .Where(s => s.ChapterId == chapterId && !s.IsDeleted)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();
        }

        public async Task<AM_Standard> GetByIdAsync(int id)
        {
            return await _context.Standards
                .Include(s => s.amMeasurableElement.Where(me => !me.IsDeleted))
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
        }

        public async Task<AM_Standard> CreateAsync(AM_Standard standard)
        {
            _context.Standards.Add(standard);
            await _context.SaveChangesAsync();
            await UpdateTemplateHasStandardsAsync(standard.TemplateId);
            return standard;
        }

        public async Task UpdateStandardAsync(AM_Standard standard)
        {
            _context.Standards.Update(standard);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteStandardByIdAsync(int id)
        {
            var standard = await _context.Standards.FindAsync(id);
            if (standard == null || standard.IsDeleted) return false;
            
            standard.IsDeleted = true;
            standard.UpdatedAt = DateTime.UtcNow;
            
            await DeleteAssociatedEntitiesAsync(id);
            await UpdateTemplateHasStandardsAsync(standard.TemplateId);
            await UpdateTemplateHasSectionsAsync(standard.TemplateId);
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAssociatedEntitiesAsync(int standardId)
        {
            // Soft-delete Measurable Elements
            var measurableElements = await _context.amMeasurableElement
                .Where(me => me.Standard_Id == standardId && !me.IsDeleted)
                .ToListAsync();
                
            foreach (var me in measurableElements)
            {
                me.IsDeleted = true;
                me.Updated_DateTime = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task UpdateStandardOrderAsync(int standardId, int displayOrder)
        {
            var standard = await _context.Standards.FindAsync(standardId);
            if (standard != null && !standard.IsDeleted)
            {
                standard.DisplayOrder = displayOrder;
                standard.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task BulkUpdateStandardOrdersAsync(Dictionary<int, int> standardOrders)
        {
            foreach (var order in standardOrders)
            {
                var standard = await _context.Standards.FindAsync(order.Key);
                if (standard != null && !standard.IsDeleted)
                {
                    standard.DisplayOrder = order.Value;
                    standard.UpdatedAt = DateTime.UtcNow;
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task<bool> TemplateExistsAsync(int templateId)
        {
            return await _context.Templates.AnyAsync(t => t.Id == templateId && !t.IsDeleted && t.IsActive);
        }

        public async Task<bool> ChapterExistsAsync(int chapterId)
        {
            return await _context.Chapters.AnyAsync(c => c.Id == chapterId && !c.IsDeleted);
        }

        public async Task<bool> StandardExistsAsync(int standardId)
        {
            return await _context.Standards.AnyAsync(s => s.Id == standardId && !s.IsDeleted);
        }

        public async Task<bool> HasAssociatedMEsAsync(int standardId)
        {
            return await _context.amMeasurableElement.AnyAsync(me => me.Standard_Id == standardId && !me.IsDeleted);
        }

        public async Task<int> GetNonDeletedStandardCountAsync(int templateId)
        {
            return await _context.Standards
                .Where(s => s.TemplateId == templateId && !s.IsDeleted)
                .CountAsync();
        }

        public async Task UpdateTemplateHasStandardsAsync(int templateId)
        {
            var template = await _context.Templates.FindAsync(templateId);
            if (template != null && !template.IsDeleted && template.IsActive)
            {
                template.HasStandards = await GetNonDeletedStandardCountAsync(templateId) > 0;
                template.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateTemplateHasSectionsAsync(int templateId)
        {
            var template = await _context.Templates.FindAsync(templateId);
            if (template != null && !template.IsDeleted && template.IsActive)
            {
                template.HasSections = await _context.Sections
                    .AnyAsync(s => s.TemplateId == templateId && !s.IsDeleted);
                template.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }
    }
}