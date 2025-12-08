using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Respository.Contracts.Common
{
    public interface INotificationCustomMailRecipientRepo
    {
        public Task<List<NotificationCustomRoles>> GetNotificationCustomMail(int MailTaskId);
    }
}
