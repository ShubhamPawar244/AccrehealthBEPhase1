using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IDepartmentRepo
    {
        public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        public Task<PaginatedResponse<object>> GetAllDepartment(DepartmentListParams departmentListParams);
        public Task<DepartmentMaster> CreateDepartment(DepartmentMaster department);
        public Task<DepartmentMaster> UpdateDepartment(DepartmentMaster department);
        public Task<DepartmentMaster> DeleteDepartment(int id, long HeaderFacilityId, long LoginUserId, int moduleId, int MenuId);
        public Task<bool> IsDepartmentExists(DepartmentMaster department);
        public Task<DepartmentMaster> GetDepartmentbyID(int id, long HeaderFacilityId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<object>> GetQueryExecution(DepartmentListParams departmentListParams);
        public Task<List<object>> DownloadData(DepartmentListParams departmentListParams);
        public Task<bool> CheckDepartmentNameDuplicationAsync(string departmentName);
        public Task<Facility> GetFacilityByCodeAsync(string facilityCode);
        public Task<MM_LocationType> GetLocationByFacilityAsync(string LocationId, long facilityId);
        public Task AddRangeToStagingAsync(IEnumerable<DepartmentStaging> departmentStagings);
        public Task AddRangeAsync(IEnumerable<DepartmentMaster> department);
    }
}
