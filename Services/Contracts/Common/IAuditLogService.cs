using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Common
{
    public interface IAuditLogService
    {
        Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetAllEventLog(EventLogListParams eventLogListParams);
        Task<APIResult> GetAuditLogById(long EventId, long LoginUserId);
        Task<APIResult> DownloadData(EventLogListParams eventLogListParams, string DownloadType);
        Task<APIResult> GetUserSessionLog(UserSessionLogListParams userSessionLogListParams);
    }
}
