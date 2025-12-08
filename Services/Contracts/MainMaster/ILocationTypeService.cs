using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface ILocationTypeService
    {
        public Task<APIResult> PageLoadLocationTypeData(long MenuId, long LoginUserId, int HeaderFacilityId);
        public Task<APIResult> GetAllLocationTypes(LocationListParams locationListParams);
        public Task<APIResult> CreateLocationType(MM_LocationType location);
        public Task<APIResult> UpdateLocationType(MM_LocationType location);
        public Task<APIResult> DeleteLocationType(int LocationId, long LoginUserId, int MenuId);
        public Task<APIResult> GetLocationTypeById(int LocationId, long LoginUserId, int MenuId);
        public Task<APIResult> DownloadData(LocationListParams locationListParams, string DownloadType);
        public Task<APIResult> ImportLocationType([FromForm] ExcelUploadRequest request);
        public Task<APIResult> GetLocationTypebyFacility(long FacilityId, long LoginUserId, int ModuleId, int MenuId);
        
    }
}
