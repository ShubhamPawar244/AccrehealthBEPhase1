using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IStaffCategoryRepo
    {
        public Task<List<StaffCategory>> CreateStaffCategory(StaffCategory staffCategory);
        public Task<StaffCategory> UpdateStaffCategory(StaffCategory staffCategory);
        public Task<StaffCategory> DeleteStaffCategory(int id, long LoginUserId, int moduleId, int MenuId);
        public Task<bool> IsStaffCategoryExists(StaffCategory staffCategory);
        public Task<StaffCategory> GetStaffCategorybyID(int Id, long LoginUserId, int ModuleId, int MenuId);
        public Task<PaginatedResponse<StaffCategory>> GetAllStaffCategorys(StaffCategoryListParams staffCategoryListParams);
        public Task<PaginatedResponse<StaffCategory>> GetAllStaffCategorySearch(StaffCategoryListParams staffCategoryListParams);
    }
}
