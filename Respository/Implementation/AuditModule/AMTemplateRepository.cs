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
    public class AMTemplateRepository : IAMTemplateRepository
    {
        private readonly AppDbContext _context;

        public AMTemplateRepository(AppDbContext context)
        {
            _context = context;
        }

      public async Task<AM_Template> GetByIdAsync(int id)
{
    var template = await _context.Templates

        // CHAPTERS
        .Include(t => t.Chapters.Where(c => !c.IsDeleted))

            // CHAPTER → STANDARDS
            .ThenInclude(c => c.Standards.Where(s => !s.IsDeleted))
                .ThenInclude(s => s.amMeasurableElement.Where(me => !me.IsDeleted))

        // CHAPTER → QUESTIONS
        .Include(t => t.Chapters.Where(c => !c.IsDeleted))
            .ThenInclude(c => c.Questions.Where(q => !q.IsDeleted))

        // STANDARD → QUESTIONS
        .Include(t => t.Chapters.Where(c => !c.IsDeleted))
            .ThenInclude(c => c.Standards.Where(s => !s.IsDeleted))
                .ThenInclude(s => s.Questions.Where(q => !q.IsDeleted))

        // SECTIONS → QUESTIONS
        .Include(t => t.Sections.Where(s => !s.IsDeleted))
            .ThenInclude(s => s.Questions.Where(q => !q.IsDeleted))

        .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);

    if (template == null)
        return null;

    // 🔵 Load Metrics for all MEs
    foreach (var ch in template.Chapters)
    {
        foreach (var st in ch.Standards)
        {
            foreach (var me in st.amMeasurableElement)
            {
                if (!string.IsNullOrWhiteSpace(me.MetricIds))
                {
                    var ids = me.MetricIds
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(int.Parse)
                        .ToList();

                    me.Metrics = await _context.Metrics
                        .Where(m => ids.Contains(m.Id) && !m.IsDeleted)
                        .ToListAsync();
                }
            }
        }
    }

    return template;
}



    public async Task<List<AM_Template>> GetAllAsync()
{
    var templates = await _context.Templates

        // CHAPTERS
        .Include(t => t.Chapters.Where(c => !c.IsDeleted))

            // CHAPTER → STANDARDS
            .ThenInclude(c => c.Standards.Where(s => !s.IsDeleted))
                .ThenInclude(s => s.amMeasurableElement.Where(me => !me.IsDeleted))

        // CHAPTER → QUESTIONS
        .Include(t => t.Chapters.Where(c => !c.IsDeleted))
            .ThenInclude(c => c.Questions.Where(q => !q.IsDeleted))

        // STANDARD → QUESTIONS
        .Include(t => t.Chapters.Where(c => !c.IsDeleted))
            .ThenInclude(c => c.Standards.Where(s => !s.IsDeleted))
                .ThenInclude(s => s.Questions.Where(q => !q.IsDeleted))

        // SECTIONS → QUESTIONS
        .Include(t => t.Sections.Where(s => !s.IsDeleted))
            .ThenInclude(s => s.Questions.Where(q => !q.IsDeleted))

        .Where(t => !t.IsDeleted)
        .ToListAsync();

    // 🔵 Load ME Metrics for all templates
    foreach (var template in templates)
    {
        foreach (var ch in template.Chapters)
        {
            foreach (var st in ch.Standards)
            {
                foreach (var me in st.amMeasurableElement)
                {
                    if (!string.IsNullOrWhiteSpace(me.MetricIds))
                    {
                        var ids = me.MetricIds
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(int.Parse)
                            .ToList();

                        me.Metrics = await _context.Metrics
                            .Where(m => ids.Contains(m.Id) && !m.IsDeleted)
                            .ToListAsync();
                    }
                }
            }
        }
    }

    return templates;
}

        public async Task<AM_Template> CreateAsync(AM_Template template)
        {
            _context.Templates.Add(template);
            await _context.SaveChangesAsync();
            return template;
        }

        public async Task UpdateTemplateAsync(AM_Template template)
        {
            _context.Templates.Update(template);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteTemplateByIdAsync(int id)
        {
            var template = await _context.Templates.FindAsync(id);
            if (template == null || template.IsDeleted) return false;
            template.IsDeleted = true;
            template.HasChapters = false;
            template.HasStandards = false;
            template.HasSections = false;
            await DeleteAssociatedEntitiesAsync(id);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAssociatedEntitiesAsync(int templateId)
        {
            // Soft-delete Chapters
            var chapters = await _context.Chapters
                .Where(c => c.TemplateId == templateId && !c.IsDeleted)
                .ToListAsync();
            foreach (var chapter in chapters)
            {
                chapter.IsDeleted = true;
                chapter.UpdatedAt = DateTime.UtcNow;
            }

            // Soft-delete Standards
            var standards = await _context.Standards
                .Where(s => s.TemplateId == templateId && !s.IsDeleted)
                .ToListAsync();
            foreach (var standard in standards)
            {
                standard.IsDeleted = true;
                standard.UpdatedAt = DateTime.UtcNow;
            }

            // Soft-delete Measurable Elements
            var measurableElements = await _context.amMeasurableElement
                .Where(me => standards.Select(s => s.Id).Contains(me.Standard_Id) && !me.IsDeleted)
                .ToListAsync();
            foreach (var me in measurableElements)
            {
                me.IsDeleted = true;
                me.Updated_DateTime = DateTime.UtcNow;
            }

            // Soft-delete Sections
            var sections = await _context.Sections
                .Where(s => s.TemplateId == templateId && !s.IsDeleted)
                .ToListAsync();
            foreach (var section in sections)
            {
                section.IsDeleted = true;
                section.UpdatedAt = DateTime.UtcNow;
            }

            // Soft-delete Questions (both Section and direct Template)

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TemplateExistsAsync(int templateId)
        {
            return await _context.Templates.AnyAsync(t => t.Id == templateId && !t.IsDeleted && t.IsActive);
        }

        public async Task<bool> HasAssociatedChaptersAsync(int templateId)
        {
            return await _context.Chapters.AnyAsync(c => c.TemplateId == templateId && !c.IsDeleted);
        }

        public async Task<bool> IsTemplateNameUniqueAsync(string name)
        {
            return !await _context.Templates
                .AnyAsync(t => t.Name == name && !t.IsDeleted && t.IsActive);
        }
    }
}