using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using System;
using WebAPI.Models.MainMaster;

namespace WebAPI.Repositories.AuditModule
{
    public interface IAMComplianceRepository
    {
        Task<List<AM_Compliance>> GetAllAsync();
        Task<AM_Compliance> GetByIdAsync(int id);
        Task<AM_Compliance> CreateAsync(AM_Compliance mapping);
        Task UpdateMappingAsync(AM_Compliance mapping);
        Task<bool> DeleteMappingByIdAsync(int id);
        Task<bool> MappingExistsAsync(long mappingId);
        Task<List<AM_Compliance>> GetByStatusAsync(string status);
        Task<List<AM_Compliance>> GetActiveMappingsAsync();
        Task UpdateMappingOrderAsync(long mappingId, int displayOrder);
        Task BulkUpdateMappingOrdersAsync(Dictionary<long, int> mappingOrders);

        Task<AM_Compliance> GetByIdWithTemplateAsync(int id);
    }
}