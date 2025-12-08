using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using WebAPI.Models.Common;
using Microsoft.AspNetCore.Http;

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IStaffService
    {
        Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetAllStaff(StaffListParams staffListParams);
        
        Task<APIResult> CreateStaff(UserMaster userMaster);
        Task<APIResult> UpdateStaff(UserMaster userMaster);
        Task<APIResult> DeleteStaff(long UserId, long LoginUserId, int MenuId);
        Task<APIResult> GetStaffById(long UserId, long LoginUserId, int MenuId);
        Task<(bool Success, List<UserMaster> Data, string ErrorMessage)> ImportExcelData(IFormFile file);        
        Task<APIResult> GetImportData(DateTime fromDate, DateTime toDate);
        Task<APIResult> DownloadData(StaffListParams staffListParams, string DownloadType);
        Task<APIResult> GetStaffUnlockList(long MenuId, long LoginUserId);
        Task<APIResult> UnlockStaff(UserUnlockList userUnlockList);

        #region Staff Master Sub Master
        #region Employment Type
        Task<APIResult> GetAllEmploymentTypes(EmploymentTypeListParams employmentTypeListParams);
        Task<APIResult> GetAllEmploymentTypesSearch(EmploymentTypeListParams employmentTypeListParams);
        Task<APIResult> CreateEmploymentType(MM_EmploymentType employmentType);
        Task<APIResult> UpdateEmploymentType(MM_EmploymentType employmentType);
        Task<APIResult> DeleteEmploymentType(int EmploymentTypeId, long LoginUserId, int MenuId);
        Task<APIResult> GetEmploymentTypeById(int EmploymentTypeId, long LoginUserId, int MenuId);
        #endregion
        #region Staff Category
        Task<APIResult> GetAllStaffCategorys(StaffCategoryListParams staffCategoryListParams);
        Task<APIResult> GetAllStaffCategorySearch(StaffCategoryListParams staffCategoryListParams);
        Task<APIResult> CreateStaffCategory(StaffCategory staffCategory);
        Task<APIResult> UpdateStaffCategory(StaffCategory staffCategory);
        Task<APIResult> DeleteStaffCategory(int StaffCategoryId, long LoginUserId, int MenuId);
        Task<APIResult> GetStaffCategoryById(int StaffCategoryId, long LoginUserId, int MenuId);
        #endregion
        #region Physician Level
        Task<APIResult> GetAllPhysicianLevels(PhysicianLevelListParams physicianLevelListParams);
        Task<APIResult> GetAllPhysicianLevelSearch(PhysicianLevelListParams physicianLevelListParams);
        Task<APIResult> CreatePhysicianLevel(MM_PhysicianLevel physicianLevel);
        Task<APIResult> UpdatePhysicianLevel(MM_PhysicianLevel PhysicianLevel);
        Task<APIResult> DeletePhysicianLevel(int PhysicianLevelId, long LoginUserId, int MenuId);
        Task<APIResult> GetPhysicianLevelById(int PhysicianLevelId, long LoginUserId, int MenuId);
        #endregion
        #region Employee Sub Type
        Task<APIResult> GetAllEmployeeSubTypes(EmployeeSubTypeListParams employeeSubTypeListParams);
        Task<APIResult> GetAllEmployeeSubTypesSearch(EmployeeSubTypeListParams employeeSubTypeListParams);
        Task<APIResult> CreateEmployeeSubType(MM_EmployeeSubType employeeSubType);
        Task<APIResult> UpdateEmployeeSubType(MM_EmployeeSubType employeeSubType);
        Task<APIResult> DeleteEmployeeSubType(int EmployeeSubTypeId, long LoginUserId, int MenuId);
        Task<APIResult> GetEmployeeSubTypeById(int EmployeeSubTypeId, long LoginUserId, int MenuId);
        #endregion
        #endregion

        #region Search keyword
        Task<APIResult> GetPasswordMgmtStaffSearch(SearchStaffListParams staffListParams);
        Task<APIResult> GetNotificationStaffSearch(SearchStaffListParams staffListParams);
        Task<APIResult> GetUserAssignmentStaffSearch(SearchStaffListParams staffListParams);
        Task<APIResult> GetReportGeneratorStaffSearch(SearchStaffListParams staffListParams);
        #endregion

        #region Merge User
        Task<Result> MergeUser(MergeUserSave mergeUserSave);
        #endregion
    }
}
