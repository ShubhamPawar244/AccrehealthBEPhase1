using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using Microsoft.EntityFrameworkCore;
using WebAPI.Respository.Implementation.Common;
using WebAPI.Models.MainMaster;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
namespace WebAPI.Services.Implementation.Common
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepo _notificationRepo;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        public NotificationService(AppDbContext context, IEventLogService eventLogService, IErrorLogService errorLogService,INotificationRepo notificationRepo)
        {
            _context = context;
            _notificationRepo = notificationRepo;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> PageLoadData(int MenuId, int ModuleId, long LoginUserId)
        {
            try
            {              
                var pageLoad =  await _notificationRepo.PageLoadData((int)MenuId, ModuleId, LoginUserId);
                //await _eventLogService.LogEventAsync(0, "",moduleId, (int)MenuId, "PageLoadData", "Searched for Page Load Data ", LoginUserId.ToString());
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = pageLoad
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Notification Management", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetTemplateByTask(int MenuId, int ModuleId, long LoginUserId, int MailTaskId)
        {
            try
            {
                var pageLoad = await _notificationRepo.GetTemplateByTask(MenuId, ModuleId, LoginUserId, MailTaskId);
                //await _eventLogService.LogEventAsync(0, "",moduleId, (int)MenuId, "PageLoadData", "Searched for Page Load Data ", LoginUserId.ToString());
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = pageLoad
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetTemplateByTask", "GetTemplateByTask - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllTemplates(NotificationListParams notificationListParams)
        {
            try
            {

                await _eventLogService.LogEventAsync(0, "",notificationListParams.ModuleId, notificationListParams.MenuId, "Get All Templates", "Viewed the Notification Management Screen", notificationListParams.LoginUserId);

                var paginatedResponse = await _notificationRepo.GetAllTemplates(notificationListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(notificationListParams.ModuleId, notificationListParams.MenuId, "GetAllTemplates - Service", ex.Message, ex.StackTrace, notificationListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateNotification(NotificationTemplate notificationTemplate)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingTemplate = await _context.NotificationTemplate.FindAsync(notificationTemplate.TemplateId);
                if (existingTemplate == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = notificationTemplate
                    };
                }

                if (!(notificationTemplate.CustomTemplate.IsNullOrEmpty()))
                {
                    existingTemplate.CustomTemplate = notificationTemplate.CustomTemplate;
                }
                existingTemplate.ModifiedBy = notificationTemplate.LoginUserId;
                existingTemplate.ModifiedDate = DateTime.Now;

                _context.NotificationTemplate.Update(existingTemplate);
                await _context.SaveChangesAsync();
                long DefaultFacility = await (from um in _context.UserMaster
             .Where(u => u.UserId == notificationTemplate.LoginUserId)
                                              select (long)um.DefaultFacilityId).FirstOrDefaultAsync();
                // Step 2: Delete existing records 
                
                var existingRecord = _context.NotificationMailRecipient.Where(m => m.MailTaskId == notificationTemplate.MailTaskId);
                var olddata = existingTemplate.Clone();
                _context.NotificationMailRecipient.RemoveRange(existingRecord);
                await _context.SaveChangesAsync();

                // Step 3: Insert new records into Mail Recipient
                if (notificationTemplate.notificationMailRecipient != null && notificationTemplate.notificationMailRecipient.Any())
                {
                    foreach (var notificationMail in notificationTemplate.notificationMailRecipient)
                    {
                        notificationMail.ModifiedBy = notificationTemplate.LoginUserId;
                        notificationMail.ModifiedDate = System.DateTime.Now;
                        notificationMail.IsDelete = false;
                        _context.NotificationMailRecipient.Add(notificationMail);
                    }

                    _eventLogService.LogEvent(DefaultFacility, "", notificationTemplate.ModuleId, notificationTemplate.MenuId, "Create", $"Created Notification Template", notificationTemplate.LoginUserId);
                    await _context.SaveChangesAsync();
                }
                // Log the update event
                string mailTask = await _context.NotificationTaskList.Where(x=> x.MailTaskId == existingTemplate.MailTaskId).Select(x=> x.MailTask).FirstOrDefaultAsync();
                long eventId = _eventLogService.LogEvent(DefaultFacility, "",notificationTemplate.ModuleId, notificationTemplate.MenuId, "Update", $"Updated Notification Template: {mailTask}", notificationTemplate.LoginUserId);
                _context.AddAuditLogs(eventId, DefaultFacility, "", notificationTemplate.ModuleId, notificationTemplate.MenuId,notificationTemplate.LoginUserId, olddata, notificationTemplate);
                await transaction.CommitAsync();

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = notificationTemplate
                };
            }
            catch (Exception ex)
            {
                // Rollback transaction on exception
                await transaction.RollbackAsync();

                // Log the error
                await _errorLogService.LogErrorAsync(notificationTemplate.ModuleId, notificationTemplate.MenuId, "Update Notification - Service", ex.Message, ex.StackTrace, notificationTemplate.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }



    }
}
