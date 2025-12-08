using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IV1V2IntegrationRepo
    {
        Task<PaginatedResponse<Integartion>> GetAllIntegration(IntegrationListParams integrationListParams);
        public Task<List<object>> DownloadData(IntegrationListParams integrationListParams);
    }
}
