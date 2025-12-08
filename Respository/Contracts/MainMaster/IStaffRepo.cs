using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IStaffRepo
    {
        public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<object>> GetAllStaff(StaffListParams staffListParams);
        public Task<UserMaster> CreateStaff(UserMaster userMaster); 
        public Task<UserMaster> UpdateStaff(UserMaster userMaster);
        public Task<UserMaster> DeleteStaff(long UserId, long LoginUserId, int ModuleId, int MenuId);
        public Task<UserMaster> GetStaffbyID(long UserId, long LoginUserId, int ModuleId, int MenuId);
        public Task<List<object>> GetQueryExecution(StaffListParams staffListParams);
        public Task<List<object>> DownloadData(StaffListParams staffListParams, string DownloadType);
        public Task<object> GetStaffUnlockList(long LoginUserId, int ModuleId, int MenuId);
        public Task<UserUnlockList> UnlockStaff(UserUnlockList userUnlockList);
        public Task<string> ForgotPasswordMailTrigger(string employeeId);
        //public Task AddRangeAsync(IEnumerable<UserMaster> users); // Method to add a list of users to the database
        public Task<IEnumerable<UserMaster>> AddRangeAsync(IEnumerable<UserMaster> users);
        public Task SaveChangesAsync(); // Method to save changes to the database
        Task AddRangeToStagingAsync(IEnumerable<StaffStaging> staffStagings); // Insert records into the staging table
        Task<List<StaffStaging>> GetStagingRecordsWithErrorsAsync(); // Get records with errors in the staging table
        Task<Facility> GetFacilityByIdAsync(long facilityId); // Get Facility by ID
        Task<Facility> GetFacilityByCodeAsync(string facilityCode);
        Task<DepartmentMaster> GetDepartmentByNameAndFacilityAsync(string departmentName, long facilityId);
        Task<DesignationMaster> GetDesignationByNameAndFacilityAndDepartmentAsync(string designationName, long facility, int departmentId);
        Task<DesignationMaster> GetDesignationIdByNameAsync(string designationName);
        Task<DepartmentMaster> GetDepartmentHodIdByNameAsync(string departmentMasters);
        Task<DepartmentMaster> GetDepartmentInchargeIdByNameAsync(string departmentIncharge);
        Task<MM_EmploymentType> GetEmployementTypeIdByNameAndFacilityAsync(string employmentType, long facilityId);
        Task<StaffCategory> GetStaffCategoryIdByNameAndFacilityAsync(string staffCategory, long facilityId);
        Task<MM_EmployeeSubType> GetEmployeeSubTypeIdByNameAndFacilityAsync(string employeeSubType, long facilityId);
        Task<MM_PhysicianLevel> GetPhysicianLevelByNameAndFacilityAsync(string physicianLevel, long facilityId);
        Task<DepartmentMaster> GetReportingToByNameAndFacilityAsync(string reportingTo, long facilityId);
        Task<List<StaffStaging>> GetStaffStagingDataAsync(DateTime fromDate, DateTime toDate);
        Task<bool> CheckStaffNameDuplicationAsync(string userName);
        Task<bool> CheckEmployeeIdDuplicationAsync(string employeeId);
        #region Password Management
        public Task<object> PasswordManagementPageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        public Task<object> UpdatePassword(PasswordMaster passwordMaster);
        public Task<string> GetPasswordData(int ModuleId, int MenuId, long LoginUserId, long UserId);
        public Task<string> StaffCredentialsMailTrigger(string UserIds, int ModuleId, int MenuId, long LoginUserId, long FacilityId);
        Task<PaginatedResponse<object>> GetAllActiveStaff(StaffListParams staffListParams);
        #endregion

        #region Search keyword
        Task<PaginatedResponse<object>> GetPasswordMgmtStaffSearch(SearchStaffListParams staffListParams);
        Task<PaginatedResponse<object>> GetNotificationStaffSearch(SearchStaffListParams staffListParams);
        Task<PaginatedResponse<object>> GetUserAssignmentStaffSearch(SearchStaffListParams staffListParams);
        Task<PaginatedResponse<object>> GetReportGeneratorStaffSearch(SearchStaffListParams staffListParams);
        #endregion

        #region Merge User
        public Task<MergeUserSave> MergeUser(MergeUserSave mergeUserSave);
        #endregion
    }
}
