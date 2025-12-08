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
    public interface IFacilityRepo
    {

        Task<PaginatedResponse<Facility>> GetAllFacility(FacilityListParams facilityListParams);
        Task<PaginatedResponse<Facility>> GetAllFacilitySearch(FacilityListParams facilityListParams);
        public Task<Facility> CreateFacility(Facility facility);
        public Task<Facility> UpdateFacility(Facility facility);
        public Task<Facility> DeleteFacility(long FacilityId, long LoginUserId, int moduleId, int MenuId);
        public Task<object> GetFacilityByID(long FacilityId,long LoginUserId,int moduleId,int menuId);
        public Task<List<object>> GetQueryExecution(FacilityListParams facilityListParams);
        public Task<List<object>> DownloadData(FacilityListParams facilityListParams);
        public Task<List<Facility>> GetAllFacilityList();
        public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId);
    }
}
