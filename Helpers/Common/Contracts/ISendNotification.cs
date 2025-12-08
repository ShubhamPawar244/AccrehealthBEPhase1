using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;

namespace WebAPI.Helpers.Common
{
    public interface ISendNotification
    {
        public Task SendMailNotification(SendMailParams sendMail);
        public Task<List<MailSendUsersList>> GetNotificationMailRecipientsDetails(int MailTaskId, int FacilityId, int ModuleId, int MenuId, long LoginUserId);
        public Task<object> GetNotificationTemplateAsync(int mailTaskId);
    }
}
