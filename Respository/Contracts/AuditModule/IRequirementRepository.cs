using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;

namespace WebAPI.Respository.Contracts.AuditModule
{
    public interface IRequirementRepository
    {
        Task<IEnumerable<Requirement>> GetAllAsync();
        Task<Requirement> GetByIdAsync(int id);
        Task<Requirement> CreateAsync(Requirement requirement);
        Task UpdateAsync(Requirement requirement);
        Task DeleteAsync(Requirement requirement);
    }
}
