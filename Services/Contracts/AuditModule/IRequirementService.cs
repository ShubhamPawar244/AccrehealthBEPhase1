using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;

namespace WebAPI.Services.Contracts.AuditModule
{
    public interface IRequirementService
    {
        Task<IEnumerable<Requirement>> GetAllAsync();
        Task<Requirement> GetByIdAsync(int id);
        Task<Requirement> CreateAsync(Requirement requirement);
        Task UpdateAsync(int id, Requirement requirement);
        Task DeleteAsync(int id);

    }
}
