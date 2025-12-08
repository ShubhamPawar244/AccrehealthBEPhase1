using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIResult= WebAPI.Models.Common.Result;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using WebAPI.Models.Common;

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IFacilityService
    {
        Task<APIResult> GetAllFacility(FacilityListParams facilityListParams);
        Task<APIResult> GetAllFacilitySearch(FacilityListParams facilityListParams);
        Task<APIResult> CreateFacility(Facility facility);
        Task<APIResult> UpdateFacility(Facility facility);
        Task<APIResult> DeleteFacility(long facilityId,long LoginUserId,int MenuId);
        Task<APIResult> GetFacilityById(long facilityId, long LoginUserId);
        Task<APIResult> DownloadData(FacilityListParams facilityListParams,string DownloadType);
        Task<APIResult> PageLoadData(long MenuId, long LoginUserId);
    }
}
