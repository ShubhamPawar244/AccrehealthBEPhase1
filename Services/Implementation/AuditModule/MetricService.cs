using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Repositories.AuditModule;
using System;

namespace WebAPI.Services.AuditModule
{
    public class MetricService : IMetricService
    {
        private readonly IAMMetricRepository _repo;

        public MetricService(IAMMetricRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AM_Metric>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task<AM_Metric> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);

        public async Task<AM_Metric> CreateAsync(AM_Metric metric)
            =>await _repo.CreateAsync(metric);
        

        public async Task<bool> UpdateAsync(int id, AM_Metric metric)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return false;

            existing.Name = metric.Name;
            existing.Description = metric.Description;
            existing.DisplayOrder = metric.DisplayOrder;
        //    existing.TemplateId = metric.TemplateId;
            existing.updatedAt = DateTime.Now;
            existing.updatedBy = metric.LoginUserId;

            return await _repo.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repo.DeleteAsync(id);
    }
}
