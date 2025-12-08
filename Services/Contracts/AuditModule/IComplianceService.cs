 using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using System.Security.Claims;
using System;
using System.Collections.Generic;

namespace WebAPI.Services.AuditModule
{
    public interface IComplianceService
    {
        Task<Result> GetAllComplianceMappingsAsync();
        Task<Result> GetComplianceMappingByIdAsync(int id);
        Task<Result> CreateComplianceMappingAsync(AM_Compliance mapping);
        Task<Result> UpdateComplianceMappingAsync(int id, AM_Compliance mapping);
        Task<Result> GetComplianceMappingsByStatusAsync(string status);
        Task<Result> DeleteComplianceMappingAsync(int id);
        Task<Result> GetActiveComplianceMappingsAsync();
        Task<Result> UpdateComplianceMappingDisplayOrderAsync(int id, int displayOrder);
        Task<Result> ReorderComplianceMappingsAsync(Dictionary<long, int> mappingOrders);
        Task<bool> ComplianceMappingExistsAsync(long mappingId);
        Task<Result> GetComplianceWithTemplateByIdAsync(int id);
    }
}