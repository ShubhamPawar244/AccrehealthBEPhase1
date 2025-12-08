using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.AuditModule;

namespace WebAPI.Repositories.AuditModule
{
    public class RequirementRepository : IRequirementRepository
    {
        private readonly AppDbContext _context;

        public RequirementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Requirement>> GetAllAsync()
        {
            return await _context.Requirements
                 .Where(r => !r.IsDeleted)

                .ToListAsync();
        }

        public async Task<Requirement> GetByIdAsync(int id)
        {
            return await _context.Requirements
                .FirstOrDefaultAsync(r => r.RequirementID == id && !r.IsDeleted);
        }

        public async Task<Requirement> CreateAsync(Requirement requirement)
        {
            requirement.IsCreated = true;
            requirement.IsUpdated = false;
            requirement.IsDeleted = false;

            _context.Requirements.Add(requirement);
            await _context.SaveChangesAsync();
            return requirement;
        }

        public async Task UpdateAsync(Requirement requirement)
        {
            _context.Requirements.Update(requirement);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Requirement requirement)
        {
            requirement.IsDeleted = true;
            _context.Requirements.Update(requirement);
            await _context.SaveChangesAsync();
        }
    }
}
