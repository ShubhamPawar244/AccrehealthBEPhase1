using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IApplicationRoleRepo
    {
        Task<PaginatedResponse<MM_ApplicationRole>> GetAllRoles(RoleListParams roleListParams);
        Task<PaginatedResponse<MM_ApplicationRole>> GetApplicationRolesSearch(RoleListSearchParams roleListParams);
        public Task<MM_ApplicationRole> CreateApplicationRole(MM_ApplicationRole mM_ApplicationRole);
        public Task<MM_ApplicationRole> UpdateApplicationRole(MM_ApplicationRole mM_ApplicationRole);
        public Task<MM_ApplicationRole> DeleteApplicationRole(int RoleId, long LoginUserId, int ModuleId, int MenuId);
        public Task<MM_ApplicationRole> GetRoleById(int RoleId, long LoginUserId, int ModuleId, int MenuId);
        public Task<List<object>> DownloadData(RoleListParams roleListParams);

        // ----------------------- Map Application Role  -------------------------//
        public Task<object> GetRoleCategoryMapping(long LoginUserId, int ModuleId, int MenuId);
        Task<MM_ApplicatoinRoleCategoryMapping> UpdateRoleCategoryMapping(MM_ApplicatoinRoleCategoryMapping mM_ApplicatoinRoleCategoryMapping);
    }
}
