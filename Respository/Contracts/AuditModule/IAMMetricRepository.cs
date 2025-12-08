using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;

namespace WebAPI.Repositories.AuditModule
{
    public interface IAMMetricRepository
    {
        Task<IEnumerable<AM_Metric>> GetAllAsync();
        Task<AM_Metric> GetByIdAsync(int id);
        Task<AM_Metric> CreateAsync(AM_Metric metric);
        Task<bool> UpdateAsync(AM_Metric metric);
        Task<bool> DeleteAsync(int id);
    }
}
