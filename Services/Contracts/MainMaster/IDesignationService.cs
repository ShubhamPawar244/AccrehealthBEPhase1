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
    public interface IDesignationService
    {
        public Task<APIResult> PageLoadDesignationData(long MenuId, long LoginUserId, int HeaderFacilityId);
        public Task<APIResult> GetAllDesignations(DesignationListParams designationListParams);
        public Task<APIResult> CreateDesignation(DesignationMaster location);
        public Task<APIResult> UpdateDesignation(DesignationMaster location);
        public Task<APIResult> DeleteDesignation(int LocationId, long LoginUserId, long HeaderFacilityId, int MenuId);
        public Task<APIResult> GetDesignationById(int LocationId, long LoginUserId, long HeaderFacilityId, int MenuId);
        public Task<APIResult> DownloadData(DesignationListParams designationListParams,string DownloadType);
        public Task<(bool Success, List<DesignationMaster> Data, string ErrorMessage)> ImportExcel(IFormFile file);
    }
}
