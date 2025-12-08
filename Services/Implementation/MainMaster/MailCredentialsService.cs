using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models.MainMaster;
using DocumentFormat.OpenXml.ExtendedProperties;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class MailCredentialsService : IMailCredentialsService    
    {
        private readonly IMailCredentialsRepo _mailCredentialsRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public MailCredentialsService(IMailCredentialsRepo mailCredentialsRepo, AppDbContext context, IEventLogService eventLogService, IErrorLogService errorLogService)
        {
            _mailCredentialsRepository = mailCredentialsRepo;
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
                //await _eventLogService.LogEventAsync(0, "",moduleId, (int)MenuId, "PageLoadData", "Searched for Page Load Data ", LoginUserId.ToString());

                var moduleList = await _mailCredentialsRepository.PageLoadData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = moduleList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "MailCredentials", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SubmitMailCredentials(MM_MailCredentials mailCredentials)
        {
            try
            {
                var existingmMailCredentials = _context.MailCredentials.Find(mailCredentials.MailCredentialId);

                var submitMailCredentials = await _mailCredentialsRepository.SubmitMailCredentials(mailCredentials);
                
                var olduserdata = existingmMailCredentials.Clone();

                long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == mailCredentials.LoginUserId)
                                              select (long)um.DefaultFacilityId).FirstOrDefaultAsync();

                
                long eventId = _eventLogService.LogEvent(2, "", mailCredentials.MCModuleId, mailCredentials.MenuId, "Submit", $"Submit Mail Credentials: {mailCredentials.MailHeader}", mailCredentials.LoginUserId);
                _context.AddAuditLogs(eventId, DefaultFacility, "", (int)mailCredentials.ModuleId, mailCredentials.MenuId, mailCredentials.LoginUserId, olduserdata, mailCredentials);

                return new Result
                {
                    Message = Message.Submit,
                    Status = Status.Success,
                    Data = submitMailCredentials
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mailCredentials.MCModuleId, mailCredentials.MenuId, "Mail Credentials", "Submit Mail Credentials", ex.Message, mailCredentials.LoginUserId);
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
