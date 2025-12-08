using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Services.Implementation.Common;
using WebAPI.Models.MainMaster;

namespace WebAPI.Services.Contracts.Common
{
    public interface INotificationService
    {
        Task<APIResult> PageLoadData(int MenuId, int ModuleId, long LoginUserId);
        Task<APIResult> GetTemplateByTask(int MenuId, int ModuleId, long LoginUserId, int MailTaskId);
        Task<APIResult> GetAllTemplates(NotificationListParams notificationListParams);
        Task<APIResult> UpdateNotification(NotificationTemplate notificationTemplate);
    }
}
