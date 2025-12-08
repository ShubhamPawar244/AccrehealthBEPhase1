using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Repositories.AuditModule
{
    public class AMComplianceRepository : IAMComplianceRepository
    {
        private readonly AppDbContext _context;

        public AMComplianceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AM_Compliance>> GetAllAsync()
        {
            return await _context.AM_ComplianceMappings
                .Where(m => !m.IsDeleted)
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync();
        }

        public async Task<AM_Compliance> GetByIdAsync(int  id)
        {
            return await _context.AM_ComplianceMappings
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
        }

        public async Task<AM_Compliance> CreateAsync(AM_Compliance mapping)
        {
            _context.AM_ComplianceMappings.Add(mapping);
            await _context.SaveChangesAsync();
            return mapping;
        }

        public async Task UpdateMappingAsync(AM_Compliance mapping)
        {
            _context.AM_ComplianceMappings.Update(mapping);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteMappingByIdAsync(int id)
        {
            var mapping = await _context.AM_ComplianceMappings.FindAsync(id);
            if (mapping == null || mapping.IsDeleted) return false;
            
            mapping.IsDeleted = true;
            mapping.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MappingExistsAsync(long mappingId)
        {
            return await _context.AM_ComplianceMappings.AnyAsync(m => m.Id == mappingId && !m.IsDeleted);
        }

        public async Task<List<AM_Compliance>> GetByStatusAsync(string status)
        {
            return await _context.AM_ComplianceMappings
                .Where(m => m.Status == status && !m.IsDeleted && m.IsActive)
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<AM_Compliance>> GetActiveMappingsAsync()
        {
            return await _context.AM_ComplianceMappings
                .Where(m => m.IsActive && !m.IsDeleted)
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync();
        }

        public async Task UpdateMappingOrderAsync(long mappingId, int displayOrder)
        {
            var mapping = await _context.AM_ComplianceMappings.FindAsync(mappingId);
            if (mapping != null && !mapping.IsDeleted)
            {
                mapping.DisplayOrder = displayOrder;
                mapping.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task BulkUpdateMappingOrdersAsync(Dictionary<long, int> mappingOrders)
        {
            foreach (var order in mappingOrders)
            {
                var mapping = await _context.AM_ComplianceMappings.FindAsync(order.Key);
                if (mapping != null && !mapping.IsDeleted)
                {
                    mapping.DisplayOrder = order.Value;
                    mapping.UpdatedAt = DateTime.UtcNow;
                }
            }
            await _context.SaveChangesAsync();
        }
        public async Task<AM_Compliance> GetByIdWithTemplateAsync(int id)
        {
            return await _context.AM_ComplianceMappings.Include(c => c.Template).FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        }
    }
}