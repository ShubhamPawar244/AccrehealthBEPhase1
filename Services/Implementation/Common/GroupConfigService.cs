using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Services.Implementation.Common
{
    public class GroupConfigService : IGroupConfigService
    {
        private readonly IGroupConfigRepo _groupConfigRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public GroupConfigService(AppDbContext context, IGroupConfigRepo groupConfigRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _groupConfigRepository = groupConfigRepository;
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

                var staffList = await _groupConfigRepository.PageLoadData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = staffList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "UserAssignment", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

       
        public async Task<Result> CreateUpdateGroupConfig(GroupConfig groupConfig)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var updatedGroupConfig = await _groupConfigRepository.CreateUpdateGroupConfig(groupConfig);
                if (updatedGroupConfig == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                // _context.AddAuditLogs(eventId, facility.LoginUserId, updatedFacility,facility);
                //await _context.SaveChangesAsync(); // Save the audit logs

                await transaction.CommitAsync();
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = groupConfig
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _errorLogService.LogErrorAsync(groupConfig.ModuleId, groupConfig.MenuId, "UpdateGroupconfig - Service",
                    ex.Message, ex.StackTrace, groupConfig.LoginUserId);

                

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
