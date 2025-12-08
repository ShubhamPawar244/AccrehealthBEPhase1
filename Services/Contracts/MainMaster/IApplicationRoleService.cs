using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIResult= WebAPI.Models.Common.Result;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IApplicationRoleService
    {
        Task<APIResult> GetAllRoles(RoleListParams roleListParams);
        
        Task<APIResult> CreateApplicationRole(MM_ApplicationRole mM_ApplicationRole);
        Task<APIResult> UpdateApplicationRole(MM_ApplicationRole mM_ApplicationRole);
        Task<APIResult> DeleteApplicationRole(int RoleId, long LoginUserId, int MenuId);
        Task<APIResult> GetRoleById(int RoleId, long LoginUserId, int MenuId);
        Task<APIResult> DownloadData(RoleListParams roleListParams, string DownloadType);
        Task<APIResult> GetApplicationRolesSearch(RoleListSearchParams roleListParams);

        // ----------------------- Map Application Role  -------------------------//

        Task<APIResult> GetRoleCategoryMapping(long LoginUserId, int MenuId);
        Task<APIResult> UpdateRoleCategoryMapping(MM_ApplicatoinRoleCategoryMapping mM_ApplicatoinRoleCategoryMapping);
    }
}
