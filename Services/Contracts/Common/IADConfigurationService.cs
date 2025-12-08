using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Common
{
    public interface IADConfigurationService
    {
        Task<APIResult> GetADConfiguration(ADConfigurationParams adConfigurationParams);
        Task<APIResult> CreateADConfiguration(ADConfiguration adConfiguration);
        Task<APIResult> UpdateADConfiguration(ADConfiguration adConfiguration);
    }
}
