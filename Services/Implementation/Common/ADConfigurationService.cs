using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.ExtendedProperties;

namespace WebAPI.Services.Implementation.Common
{
    public class ADConfigurationService : IADConfigurationService
    {
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IADConfigurationRepo _adConfigurationRepository;

        public ADConfigurationService(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, IADConfigurationRepo adConfigurationRepository)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _adConfigurationRepository = adConfigurationRepository;
        }

        public async Task<Result> GetADConfiguration(ADConfigurationParams adConfigurationParams)
        {
            try
            {
                var paginatedResponse = await _adConfigurationRepository.GetADConfiguration();
                if (paginatedResponse == null)
                {
                    return new Result
                    {
                        Message = Message.Failure,
                        Status = Status.Failure,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    long eventId = _eventLogService.LogEvent(adConfigurationParams.HeaderFacilityId, "", adConfigurationParams.ModuleId, adConfigurationParams.MenuId, "View", "Page viewed", adConfigurationParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(adConfigurationParams.ModuleId, adConfigurationParams.MenuId, "GetADConfiguration", ex.Message, ex.StackTrace, adConfigurationParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateADConfiguration(ADConfiguration adConfiguration)
        {
            try
            {
                

                // Check for existing AD Configuration
                var existingADConfiguration = await _adConfigurationRepository.GetADConfiguration();

                if (existingADConfiguration.ADConfigurationId > 0)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = adConfiguration
                    };
                }

                var createdADConfiguration = await _adConfigurationRepository.CreateADConfiguration(adConfiguration);
                long eventId = _eventLogService.LogEvent(adConfiguration.HeaderFacilityId, "", adConfiguration.ModuleId, adConfiguration.MenuId, "Create", "AD Configured", adConfiguration.LoginUserId);
                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = adConfiguration
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(adConfiguration.ModuleId, adConfiguration.MenuId, "AD Configuration", "Create AD Configuration", ex.Message, adConfiguration.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateADConfiguration(ADConfiguration adConfiguration)
        {
            try
            {
                var existingADConfiguration = await _context.ADConfiguration.FindAsync(adConfiguration.ADConfigurationId);
                if (existingADConfiguration == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = adConfiguration
                    };
                }
                var olddata = adConfiguration.Clone();

                long DefaultFacility = await (from um in _context.UserMaster
              .Where(u => u.UserId == adConfiguration.LoginUserId)
                                              select (long)um.DefaultFacilityId).FirstOrDefaultAsync();

                // Log the update event
                long eventId = _eventLogService.LogEvent(adConfiguration.HeaderFacilityId, "",adConfiguration.ModuleId, adConfiguration.MenuId, "Update", "Updated AD Configuration", adConfiguration.LoginUserId);
                _context.AddAuditLogs(eventId, DefaultFacility, "", adConfiguration.ModuleId, adConfiguration.MenuId, adConfiguration.LoginUserId, olddata, adConfiguration);

                var updatedADConfiguration = await _adConfigurationRepository.UpdateADConfiguration(adConfiguration);
                if (updatedADConfiguration == null)
                {
                    return new Result
                    {
                        Message = Message.Failure,
                        Status = Status.Failure,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = adConfiguration
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(adConfiguration.ModuleId, adConfiguration.MenuId, "Update AD Configuration", ex.Message, ex.StackTrace, adConfiguration.LoginUserId);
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
