using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Models.MainMaster;
using WebAPI.Models.Common;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static WebAPI.Models.MainMaster.Integartion;
namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IV1V2IntegrationService
    {
        Task<APIResult> GetAllIntegartion(IntegrationListParams integrationListParams);
        Task<APIResult> DownloadData(IntegrationListParams integrationListParams, string DownloadType);
    }
}
