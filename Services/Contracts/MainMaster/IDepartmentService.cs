using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IDepartmentService
    {
        #region Department
        Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetAllDepartments(DepartmentListParams departmentListParams);
        Task<APIResult> CreateDepartment(DepartmentMaster department);
        Task<APIResult> UpdateDepartment(DepartmentMaster department);
        Task<APIResult> DeleteDepartment(int DepartmentId, long HeaderFacilityId, long LoginUserId, int MenuId);
        Task<APIResult> GetDepartmentById(int DepartmentId, long HeaderFacilityId, long LoginUserId, int MenuId);
        Task<APIResult> DownloadData(DepartmentListParams departmentListParams, string DownloadType);        
        Task<(bool Success, List<DepartmentMaster> Data, string ErrorMessage)> ImportExcel(IFormFile file);
        #endregion

        #region Department Grouping
        Task<APIResult> GetAllDepartmentGroups(DepartmentGroupListParams departmentGroupListParams);
        Task<APIResult> GetAllDepartmentGroupSearch(DepartmentGroupListParams departmentGroupListParams);
        Task<APIResult> CreateDepartmentGroup(DepartmentGroup departmentGroup);
        Task<APIResult> UpdateDepartmentGroup(DepartmentGroup departmentGroup);
        Task<APIResult> DeleteDepartmentGroup(int DepartmentGroupId, long LoginUserId, int MenuId);
        Task<APIResult> GetDepartmentGroupById(int DepartmentGroupId, long LoginUserId, int MenuId);
        #endregion
    }
}
