using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using System;
using System.Linq;
using WebAPI.Models.Common;


namespace WebAPI.Repositories.AuditModule
{
    public class AMMetricRepository : IAMMetricRepository
    {
        private readonly AppDbContext _context;

        public AMMetricRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AM_Metric>> GetAllAsync()
        {
            return await _context.Metrics
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
        }

        public async Task<AM_Metric> GetByIdAsync(int id)
        {
            return await _context.Metrics
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<AM_Metric> CreateAsync(AM_Metric metric)
        {
            _context.Metrics.Add(metric);
            await _context.SaveChangesAsync();
            return metric;
        }

        public async Task<bool> UpdateAsync(AM_Metric metric)
        {
            _context.Metrics.Update(metric);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Metrics.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null)
                return false;

            existing.IsDeleted = true;
            existing.updatedAt = DateTime.Now;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
