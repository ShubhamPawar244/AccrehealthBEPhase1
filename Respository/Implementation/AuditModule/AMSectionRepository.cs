using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using WebAPI.Repositories.AuditModule;

namespace WebAPI.Repositories.AuditModule
{
  
    public class AMSectionRepository : IAMSectionRepository
    {
        private readonly AppDbContext _context;

        public AMSectionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AM_Section>> GetByTemplateIdAsync(int templateId)
        {
            // return await _context.Sections
            //     .Include(s => s.Questions)
            //     .Where(s => s.TemplateId == templateId && !s.IsDeleted)
            //     .ToListAsync();

            return await _context.Sections
                .Include(s => s.Questions.Where(q => !q.IsDeleted ))
                .Where(s => s.TemplateId == templateId && !s.IsDeleted )
                .ToListAsync();
        }

        public async Task<AM_Section> GetByIdAsync(int id)
        {
            // return await _context.Sections
            //     .Include(s => s.Questions)
            //     .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

            return await _context.Sections
                .Include(s => s.Questions.Where(q => !q.IsDeleted ))
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted );
        }

        public async Task<AM_Section> CreateAsync(AM_Section section)
        {
            _context.Sections.Add(section);
            await _context.SaveChangesAsync();
            await UpdateTemplateHasSectionsAsync(section.TemplateId);
            return section;
        }

        public async Task UpdateSectionAsync(AM_Section section)
        {
            _context.Sections.Update(section);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteSectionByIdAsync(int id)
        {
            var section = await _context.Sections.FindAsync(id);
            if (section == null || section.IsDeleted) return false;
            section.IsDeleted = true;
            section.UpdatedAt = DateTime.UtcNow;
            await DeleteAssociatedEntitiesAsync(id);
            await UpdateTemplateHasSectionsAsync(section.TemplateId);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAssociatedEntitiesAsync(int sectionId)
        {
            var questions = await _context.AM_Questions
                .Where(q => q.SectionId == sectionId && !q.IsDeleted)
                .ToListAsync();
            foreach (var question in questions)
            {
                question.IsDeleted = true;
                question.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SectionNameExistsInScopeAsync(int templateId, string name)
        {
            return await _context.Sections
                .AnyAsync(s => s.TemplateId == templateId &&
                               s.Name == name &&
                               !s.IsDeleted);
        }

        public async Task UpdateSectionOrderAsync(int sectionId, int displayOrder)
        {
            var section = await _context.Sections.FindAsync(sectionId);
            if (section != null && !section.IsDeleted)
            {
                section.DisplayOrder = displayOrder;
                section.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> TemplateExistsAsync(int templateId)
        {
            return await _context.Templates.AnyAsync(t => t.Id == templateId && !t.IsDeleted && t.IsActive);
        }

        public async Task<bool> HasAssociatedQuestionsAsync(int sectionId)
        {
            return await _context.AM_Questions.AnyAsync(q => q.SectionId == sectionId && !q.IsDeleted);
        }

        public async Task<int> GetNonDeletedSectionCountAsync(int templateId)
        {
            return await _context.Sections
                .Where(s => s.TemplateId == templateId && !s.IsDeleted)
                .CountAsync();
        }

        public async Task UpdateTemplateHasSectionsAsync(int templateId)
        {
            var template = await _context.Templates.FindAsync(templateId);
            if (template != null && !template.IsDeleted && template.IsActive)
            {
                template.HasSections = await GetNonDeletedSectionCountAsync(templateId) > 0;
                template.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> SectionExistsAsync(int sectionId)
        {
            return await _context.Sections.AnyAsync(s => s.Id == sectionId && !s.IsDeleted);
        }
    }
}