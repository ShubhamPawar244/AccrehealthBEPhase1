using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IMailLogService
    {
        Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetAllMailLog(MailLogListParams mailLogListParams);
        Task<APIResult> DownloadData(MailLogListParams mailLogListParams);
    }
}
