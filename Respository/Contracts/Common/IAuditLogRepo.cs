using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IAuditLogRepo
    {
        public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<object>> GetAllEventLog(EventLogListParams eventLogListParams);
        public Task<object> GetAuditLogById(long EventId, long LoginUserId, int moduleId, int menuId);
        public Task<List<object>> DownloadData(EventLogListParams eventLogListParams);
        public Task<object> GetUserSessionLog(UserSessionLogListParams userSessionLogListParams);        
    }
}
