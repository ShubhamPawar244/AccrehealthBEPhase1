using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;

namespace WebAPI.Services.AuditModule
{
    public interface IMetricService
    {
        Task<IEnumerable<AM_Metric>> GetAllAsync();
        Task<AM_Metric> GetByIdAsync(int id);
        Task<AM_Metric> CreateAsync(AM_Metric metric);
        Task<bool> UpdateAsync(int id, AM_Metric metric);
        Task<bool> DeleteAsync(int id);
    }
}
