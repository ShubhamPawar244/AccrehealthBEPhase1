using WebAPI.Helpers.Common.Contracts;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Respository.Implementation.Common
{
    public class NotificationCustomMailRecipientRepo : INotificationCustomMailRecipientRepo
    {
        protected AppDbContext _context;

        public NotificationCustomMailRecipientRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<NotificationCustomRoles>> GetNotificationCustomMail(int MailTaskId)
        {
            try
            {
                var notifcation = await _context.NotificationCustomMailRecipient
                    .Where(x => x.MailTaskId == MailTaskId && x.IsDelete == false && x.IsNotify == true)
                     .Select(r => new NotificationCustomRoles
                     {
                         // Select only the needed columns from the queryResult
                         SenderType = r.SenderType,
                         CustomRoles = r.CustomRoles,
                     })
                    .ToListAsync();

                return notifcation;
            }
            catch (Exception e) { throw null; }
        }
    }
}
