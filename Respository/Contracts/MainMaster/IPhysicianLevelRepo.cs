using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IPhysicianLevelRepo
    {
        public Task<List<MM_PhysicianLevel>> CreatePhysicianLevel(MM_PhysicianLevel physicianLevel);
        public Task<MM_PhysicianLevel> UpdatePhysicianLevel(MM_PhysicianLevel physicianLevel);
        public Task<MM_PhysicianLevel> DeletePhysicianLevel(int id, long LoginUserId, int moduleId, int MenuId);
        public Task<bool> IsPhysicianLevelExists(MM_PhysicianLevel physicianLevel);
        public Task<MM_PhysicianLevel> GetPhysicianLevelbyID(int Id, long LoginUserId, int ModuleId, int MenuId);
        public Task<PaginatedResponse<MM_PhysicianLevel>> GetAllPhysicianLevels(PhysicianLevelListParams physicianLevelListParams);
        public Task<PaginatedResponse<MM_PhysicianLevel>> GetAllPhysicianLevelSearch(PhysicianLevelListParams physicianLevelListParams);
    }
}
