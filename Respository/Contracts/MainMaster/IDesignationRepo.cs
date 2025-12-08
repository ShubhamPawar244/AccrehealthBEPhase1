using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IDesignationRepo
    {
        public Task<object> PageLoadDesignationData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        public Task<DesignationMaster> CreateDesignation(DesignationMaster designation);
        public Task<DesignationMaster> UpdateDesignation(DesignationMaster designation);
        public Task<DesignationMaster> DeleteDesignation(int id, long LoginUserId,long HeaderFacilityId, int moduleId, int MenuId);
        public Task<bool> IsDesignationExists(DesignationMaster designation);
        public Task<DesignationMaster> GetDesignationbyID(int Id, long LoginUserId,long HeaderFacilityId, int ModuleId, int MenuId);
        public Task<PaginatedResponse<object>> GetAllDesignations(DesignationListParams designationListParams);
        public Task<List<object>> GetQueryExecution(DesignationListParams designationListParams);
        public Task<List<object>> DownloadData(DesignationListParams designationListParams);
        public Task<bool> CheckDesignationNameDuplicationAsync(string designationName);
        public Task<Facility> GetFacilityByCodeAsync(string facilityCode);
        public Task<DepartmentMaster> GetDepartmentByFacilityAsync(string DepartmentId, long facilityId);
        public Task AddRangeToStagingAsync(IEnumerable<DesignationStaging> designationStagings);
        public Task AddRangeAsync(IEnumerable<DesignationMaster> designation);
    }
    
}
