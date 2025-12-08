using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IDepartmentGroupRepo
    {
        public Task<DepartmentGroup> CreateDepartmentGroup(DepartmentGroup departmentGroup);
        public Task<DepartmentGroup> UpdateDepartmentGroup(DepartmentGroup departmentGroup);
        public Task<DepartmentGroup> DeleteDepartmentGroup(int id, long LoginUserId, int moduleId, int MenuId);
        public Task<bool> IsDepartmentGroupExists(DepartmentGroup departmentGroup);
        public Task<DepartmentGroup> GetDepartmentGroupbyID(int Id, long LoginUserId, int ModuleId, int MenuId);
        public Task<PaginatedResponse<DepartmentGroup>> GetAllDepartmentGroups(DepartmentGroupListParams departmentGroupListParams);
        public Task<PaginatedResponse<DepartmentGroup>> GetAllDepartmentGroupSearch(DepartmentGroupListParams departmentGroupListParams);
    }
}
