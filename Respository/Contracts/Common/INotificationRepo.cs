using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Models.MainMaster.DTO;

namespace WebAPI.Respository.Contracts.Common
{
    public interface INotificationRepo
    {
        Task<object> PageLoadData(int MenuId, int ModuleId, long LoginUserId);
        Task<object> GetTemplateByTask(int MenuId, int ModuleId, long LoginUserId, int MailTaskId);
        Task<PaginatedResponse<NotificationTemplateDto>> GetAllTemplates(NotificationListParams notificationListParams);
        //public Task<NotificationTemplate> UpdateNotification(NotificationTemplate notificationTemplate);
    }
}
