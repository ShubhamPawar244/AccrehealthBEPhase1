using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface ILocationTypeRepo
    {
        public Task<object> PageLoadLocationTypeData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        public Task<List<MM_LocationType>> CreateLocationType(MM_LocationType location);
        public Task<MM_LocationType> UpdateLocationType(MM_LocationType location);
        public Task<MM_LocationType> DeleteLocationType(int id, long LoginUserId, int moduleId, int MenuId);
        public Task<bool> IsLocationTypeExists(MM_LocationType location);
        public Task<MM_LocationType> GetLocationTypebyID(int Id, long LoginUserId, int ModuleId, int MenuId);
        public Task<PaginatedResponse<object>> GetAllLocationTypes(LocationListParams locationListParams);
        public Task<List<object>> GetQueryExecution(LocationListParams locationListParams);
        public Task<List<object>> DownloadData(LocationListParams locationListParams);
        public Task<string> ImportLocationType([FromForm] ExcelUploadRequest request);
        public Task<List<object>> GetLocationTypebyFacility(long FacilityId, long LoginUserId, int ModuleId, int MenuId);
    }
}
