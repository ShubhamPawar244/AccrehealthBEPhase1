

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;




namespace WebAPI.Repositories.AuditModule
{
  

    public class MeasurableElementRepository : IMeasurableElementRepository
    {
        private readonly AppDbContext _context;

        public MeasurableElementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<am_MeasurableElement>> GetByTemplateIdAsync(int templateId)
        {
            // return await _context.amMeasurableElement
            //     .Include(me => me.Standard)
            //     .Where(me => me.TemplateId == templateId && !me.IsDeleted)
            //     .ToListAsync();


            return await _context.amMeasurableElement
                .Include(me => me.Standard)
                .Where(me => me.TemplateId == templateId && 
                    !me.IsDeleted && 
                    me.Standard != null && 
                    !me.Standard.IsDeleted )
                .ToListAsync();
        }

        public async Task<List<am_MeasurableElement>> GetByStandardIdAsync(int standardId)
        {
            // return await _context.amMeasurableElement
            //     .Include(me => me.Standard)
            //     .Where(me => me.Standard_Id == standardId && !me.IsDeleted)
            //     .ToListAsync();
            

            return await _context.amMeasurableElement
                .Include(me => me.Standard)
                .Where(me => me.Standard_Id == standardId && 
                    !me.IsDeleted && 
                    me.Standard != null && 
                    !me.Standard.IsDeleted )
                .ToListAsync();


        }

        public async Task<am_MeasurableElement> GetByIdAsync(int standardId, int id)
        {
            // return await _context.amMeasurableElement
            //     .Include(me => me.Standard)
            //     .FirstOrDefaultAsync(me => me.Id == id && me.Standard_Id == standardId && !me.IsDeleted);

            return await _context.amMeasurableElement
            .Include(me => me.Standard)
            .FirstOrDefaultAsync(me => me.Id == id && 
                                  me.Standard_Id == standardId && 
                                  !me.IsDeleted &&
                                  me.Standard != null &&
                                  !me.Standard.IsDeleted);
        }

        public async Task<am_MeasurableElement> CreateAsync(am_MeasurableElement measurableElement)
        {
            _context.amMeasurableElement.Add(measurableElement);
            await _context.SaveChangesAsync();
            await UpdateTemplateHasStandardsAsync(measurableElement.TemplateId);
            return measurableElement;
        }

        public async Task UpdateMEAsync(am_MeasurableElement measurableElement)
        {
            _context.amMeasurableElement.Update(measurableElement);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteMEByIdAsync(int id)
        {
            var measurableElement = await _context.amMeasurableElement.FindAsync(id);
            if (measurableElement == null || measurableElement.IsDeleted) return false;
            measurableElement.IsDeleted = true;
            measurableElement.Updated_DateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await UpdateTemplateHasStandardsAsync(measurableElement.TemplateId);
            return true;
        }

        public async Task<bool> MECodeExistsInTemplateAsync(int templateId, string code)
        {
            return await _context.amMeasurableElement
                .AnyAsync(me => me.TemplateId == templateId && me.code == code && !me.IsDeleted);
        }
        

        public async Task UpdateMEOrderAsync(int meId, int displayOrder)
        {
            var measurableElement = await _context.amMeasurableElement.FindAsync(meId);
            if (measurableElement != null && !measurableElement.IsDeleted)
            {
                measurableElement.DisplayOrder = displayOrder;
                measurableElement.Updated_DateTime = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task BulkUpdateMEOrdersAsync(Dictionary<int, int> meOrders)
        {
            foreach (var order in meOrders)
            {
                var measurableElement = await _context.amMeasurableElement.FindAsync(order.Key);
                if (measurableElement != null && !measurableElement.IsDeleted)
                {
                    measurableElement.DisplayOrder = order.Value;
                    measurableElement.Updated_DateTime = DateTime.UtcNow;
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task<bool> TemplateExistsAsync(int templateId)
        {
            return await _context.Templates.AnyAsync(t => t.Id == templateId && !t.IsDeleted && t.IsActive);
        }

        public async Task<bool> StandardExistsAsync(int standardId)
        {
            return await _context.Standards.AnyAsync(s => s.Id == standardId && !s.IsDeleted);
        }

        public async Task UpdateTemplateHasStandardsAsync(int templateId)
        {
            var template = await _context.Templates.FindAsync(templateId);
            if (template != null && !template.IsDeleted && template.IsActive)
            {
                template.HasStandards = await _context.Standards
                    .AnyAsync(s => s.TemplateId == templateId && !s.IsDeleted);
                template.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetTemplateIdByStandardIdAsync(int standardId)
        {
            var standard = await _context.Standards
                .Where(s => s.Id == standardId && !s.IsDeleted)
                .Select(s => s.TemplateId)
                .FirstOrDefaultAsync();
            return standard;
        }



        public async Task<List<AM_Compliance>> GetCompliancesByTemplateIdAsync(int templateId)
{
    return await _context.AM_ComplianceMappings
        .Where(c => c.TemplateId == templateId && !c.IsDeleted)
        .ToListAsync();
}

public async Task<List<AM_Metric>> GetMetricsByTemplateIdAsync(int templateId)
{
    return await _context.Metrics
        .Where(m => m.TemplateId == templateId && !m.IsDeleted)
        .ToListAsync();
}

public async Task<am_MeasurableElement> GetByMeIdAsync(int meId)
{
    return await _context.amMeasurableElement

        .FirstOrDefaultAsync(x => x.Id == meId && !x.IsDeleted);
}

    public async Task LoadMetricsForMeasurableElementsAsync(IEnumerable<am_MeasurableElement> measurableElements)
{
    if (!measurableElements.Any()) return;

    // Collect all metric IDs
    var allMetricIds = measurableElements
        .Where(me => !string.IsNullOrWhiteSpace(me.MetricIds))
        .SelectMany(me => me.MetricIds.Split(',', StringSplitOptions.RemoveEmptyEntries))
        .Select(int.Parse)
        .Distinct()
        .ToList();

    if (!allMetricIds.Any()) return;

    // Fetch all metrics in one query
    var metrics = await _context.Metrics
        .Where(m => allMetricIds.Contains(m.Id) && !m.IsDeleted)
        .ToListAsync();

    var metricsLookup = metrics.ToLookup(m => m.Id);

    // Assign to each ME
    foreach (var me in measurableElements)
    {
        if (string.IsNullOrWhiteSpace(me.MetricIds))
        {
            me.Metrics = new List<AM_Metric>();
            continue;
        }

        var ids = me.MetricIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse);

        me.Metrics = ids
            .Where(id => metricsLookup.Contains(id))
            .Select(id => metricsLookup[id].First())
            .ToList();
    }
}
    }
}