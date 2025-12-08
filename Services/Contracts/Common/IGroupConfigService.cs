using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Services.Contracts.Common
{
    public interface IGroupConfigService
    {
        Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> CreateUpdateGroupConfig(GroupConfig groupConfig);
    }
}
