using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Repositories;
using WebAPI.Respository.Contracts.AuditModule;
using WebAPI.Services.Contracts.AuditModule;

namespace WebAPI.Services.AuditModule
{
    public class RequirementService : IRequirementService
    {
        private readonly IRequirementRepository _repository;

        public RequirementService(IRequirementRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Requirement>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Requirement> GetByIdAsync(int id)
        {
            var requirement = await _repository.GetByIdAsync(id);
            return requirement;
        }

        public async Task<Requirement> CreateAsync(Requirement requirement)
        {

            return await _repository.CreateAsync(requirement);

        }

        public async Task UpdateAsync(int id, Requirement requirement)
        {
            var existing = await _repository.GetByIdAsync(id);

            existing.RequirementName = requirement.RequirementName;
            existing.Description = requirement.Description;
            existing.IsUpdated = true;

            await _repository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null || existing.IsDeleted)
                throw new Exception("Requirement not found");

            await _repository.DeleteAsync(existing);
        }
    }
}
