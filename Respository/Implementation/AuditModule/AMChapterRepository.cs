using iTextSharp.text;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Repositories.AuditModule
{
    public class AMChapterRepository : IAMChapterRepository
    {
        private readonly AppDbContext _context;

        public AMChapterRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AM_Chapter>> GetByTemplateIdAsync(int templateId)
        {
            // return await _context.Chapters
            //     .Include(c => c.Standards)
            //     .ThenInclude(s => s.amMeasurableElement)
            //   //  .Include(c => c.Sections)
            //    // .ThenInclude(s => s.Questions)
            //     .Where(c => c.TemplateId == templateId && !c.IsDeleted)
            //     .ToListAsync();

             return await _context.Chapters
                    .Include(c => c.Standards.Where(s => !s.IsDeleted))
                    .ThenInclude(s => s.amMeasurableElement.Where(me => !me.IsDeleted ))
                    .Where(c => c.TemplateId == templateId && !c.IsDeleted)
                    .ToListAsync();

        }

        public async Task<AM_Chapter> GetByIdAsync(int id)
        {
            // return await _context.Chapters
            //     .Include(c => c.Standards)
            //     .ThenInclude(s => s.amMeasurableElement)
            //   //  .Include(c => c.Sections)
            //    // .ThenInclude(s => s.Questions)
            //     .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            return await _context.Chapters
                .Include(c => c.Standards.Where(s => !s.IsDeleted))
                .ThenInclude(s => s.amMeasurableElement.Where(me => !me.IsDeleted ))
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        }

        public async Task<AM_Chapter> CreateAsync(AM_Chapter chapter)
        {

             
            _context.Chapters.Add(chapter);
            await _context.SaveChangesAsync();
            await UpdateTemplateHasChaptersAsync(chapter.TemplateId);
            return chapter;
        }

        public async Task UpdateChapterAsync(AM_Chapter chapter)
        {
            
            _context.Chapters.Update(chapter);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteChapterByIdAsync(int id)
        {
            var chapter = await _context.Chapters.FindAsync(id);
            if (chapter == null || chapter.IsDeleted) return false;
            chapter.IsDeleted = true;
            chapter.UpdatedAt = DateTime.UtcNow;
            await DeleteAssociatedEntitiesAsync(id);
            await UpdateTemplateHasChaptersAsync(chapter.TemplateId);
            await UpdateTemplateHasSectionsAsync(chapter.TemplateId);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAssociatedEntitiesAsync(int chapterId)
        {
            // Soft-delete Standards
            var standards = await _context.Standards
                .Where(s => s.ChapterId == chapterId && !s.IsDeleted)
                .ToListAsync();
            foreach (var standard in standards)
            {
                standard.IsDeleted = true;
                standard.UpdatedAt = DateTime.UtcNow;
            }

            // Soft-delete Measurable Elements
            var measurableElements = await _context.amMeasurableElement
                .Where(me => standards.Select(s => s.Id).Contains(me.Standard_Id))
                .ToListAsync();
            foreach (var me in measurableElements)
            {
                me.IsDeleted = true;
                me.Updated_DateTime = DateTime.UtcNow;
            }

            // // Soft-delete Sections
            // var sections = await _context.Sections
            //     .Where(s => s.ChapterId == chapterId && !s.IsDeleted)
            //     .ToListAsync();
            // foreach (var section in sections)
            // {
            //     section.IsDeleted = true;
            //     section.UpdatedAt = DateTime.UtcNow;
            // }

            // // Soft-delete Questions
            // var questions = await _context.AM_Questions
            //     .Where(q => sections.Select(s => s.Id).Contains(q.SectionId) && !q.IsDeleted)
            //     .ToListAsync();
            // foreach (var question in questions)
            // {
            //     question.IsDeleted = true;
            //     question.UpdatedAt = DateTime.UtcNow;
            // }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChapterCodeExistsInTemplateAsync(int templateId, string code,string chapterName)
        {
            return await _context.Chapters
                .AnyAsync(c => c.TemplateId == templateId && c.Code == code || c.Name==chapterName && !c.IsDeleted);
        }

        public async Task UpdateChapterOrderAsync(int chapterId, int displayOrder)
        {
            var chapter = await _context.Chapters.FindAsync(chapterId);
            if (chapter != null && !chapter.IsDeleted)
            {
                chapter.DisplayOrder = displayOrder;
                chapter.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task BulkUpdateChapterOrdersAsync(Dictionary<int, int> chapterOrders)
        {
            foreach (var order in chapterOrders)
            {
                var chapter = await _context.Chapters.FindAsync(order.Key);
                if (chapter != null && !chapter.IsDeleted)
                {
                    chapter.DisplayOrder = order.Value;
                    chapter.UpdatedAt = DateTime.UtcNow;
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

        public async Task<bool> HasAssociatedStandardsAsync(int chapterId)
        {
            return await _context.Standards.AnyAsync(s => s.ChapterId == chapterId && !s.IsDeleted);
        }

        public async Task<int> GetNonDeletedChapterCountAsync(int templateId)
        {
            return await _context.Chapters
                .Where(c => c.TemplateId == templateId && !c.IsDeleted)
                .CountAsync();
        }

        public async Task UpdateTemplateHasChaptersAsync(int templateId)
        {
            var template = await _context.Templates.FindAsync(templateId);
            if (template != null && !template.IsDeleted && template.IsActive)
            {
                template.HasChapters = await GetNonDeletedChapterCountAsync(templateId) > 0;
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

        public async Task<List<AM_Chapter>> GetAllChapterAsync()
        {
            return await _context.Chapters
                .Include(c => c.Standards)
                .ThenInclude(s => s.amMeasurableElement)
                //.Include(c => c.Sections)
               // .ThenInclude(s => s.Questions)
                .Where(c => !c.IsDeleted)
                .ToListAsync();
        }
        public async Task<AM_Chapter> GetChapterWithQustionAsync(int chapterId)
        {
         var chapter = await _context.Chapters
        .FirstOrDefaultAsync(c => c.Id == chapterId && !c.IsDeleted);

    if (chapter == null)
        return null;

    // Load questions from DB
    chapter.Questions = await _context.AM_Questions
        .Where(q => q.ChapterId == chapterId && !q.IsDeleted)
        .OrderBy(q => q.DisplayOrder)
        .ToListAsync();

    return chapter;
        }

    }
}