using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IMailLogRepo
    {
        public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<object>> GetAllMailLog(MailLogListParams mailLogListParams);
        public Task<List<object>> DownloadData(MailLogListParams mailLogListParams);
    }
}
