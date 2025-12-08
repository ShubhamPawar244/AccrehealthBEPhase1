using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class ReportGeneratorService : IReportGeneratorService
    {
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IReportGeneratorRepo _reportGeneratorRepository;

        public ReportGeneratorService(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, IReportGeneratorRepo reportGeneratorRepository)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _reportGeneratorRepository = reportGeneratorRepository;
        }

        public async Task<Result> GetAllReportGenerators(ReportGeneratorListParams reportGeneratorListParams)
        {
            try
            {
                var paginatedResponse = await _reportGeneratorRepository.GetAllReportGenerators(reportGeneratorListParams);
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
                await _errorLogService.LogErrorAsync(reportGeneratorListParams.ModuleId, reportGeneratorListParams.MenuId, "GetAllReportGenerators", ex.Message, ex.StackTrace, reportGeneratorListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateReportGenerator(ReportGenerator reportGenerator)
        {
            try
            {
                var menuName = await _context.Menu.Where(x => x.MenuId == reportGenerator.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                long eventId = _eventLogService.LogEvent((long)reportGenerator.FacilityId, "",reportGenerator.PageModuleId, reportGenerator.PageMenuId, "Create", $"Created Report Generator: {menuName}", reportGenerator.LoginUserId);

                // Check for existing Report Generator by code
                var existingReportGenerator = await _reportGeneratorRepository.IsReportGeneratorExists(reportGenerator);

                if (existingReportGenerator)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = reportGenerator
                    };
                }

                var createdReportGenerator = await _reportGeneratorRepository.CreateReportGenerator(reportGenerator);

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = reportGenerator
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportGenerator.PageModuleId, reportGenerator.PageMenuId, "Report Generator", "Create Report Generator", ex.Message, reportGenerator.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateReportGenerator(ReportGenerator reportGenerator)
        {
            try
            {
                var existingReportGenerator = await _context.ReportGenerator.FindAsync(reportGenerator.ReportGeneratorId);
                if (existingReportGenerator == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = reportGenerator
                    };
                }

                var menuName = await _context.Menu.Where(x => x.MenuId == reportGenerator.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();

                // Check for existing Report Generator by code
                bool isExistingReportGenerator = await _reportGeneratorRepository.IsReportGeneratorExists(reportGenerator);
                if (isExistingReportGenerator)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = menuName
                    };
                }

                // Log the update event
                long eventId = _eventLogService.LogEvent((long)reportGenerator.FacilityId, "",reportGenerator.PageModuleId, reportGenerator.PageMenuId, "Update", $"Updated Report Generator: {menuName}", reportGenerator.LoginUserId);

                var updatedReportGenerator = await _reportGeneratorRepository.UpdateReportGenerator(reportGenerator);
                if (updatedReportGenerator == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = reportGenerator
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportGenerator.PageModuleId, reportGenerator.PageMenuId, "Update Report Generator", ex.Message, ex.StackTrace, reportGenerator.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteReportGenerator(int ReportGeneratorId, long LoginUserId, int PageModuleId, int PageMenuId)
        {
            var existingReportGenerator = await (from um in _context.ReportGenerator
                    .Where(u => u.ReportGeneratorId == ReportGeneratorId)
                    .DefaultIfEmpty()
                                          select um
            ).FirstOrDefaultAsync();

            if (existingReportGenerator == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = ReportGeneratorId.ToString()

                };
            }

            var menuName = await _context.Menu.Where(x => x.MenuId == existingReportGenerator.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();

            try
            {
                await _reportGeneratorRepository.DeleteReportGenerator(ReportGeneratorId, LoginUserId, PageModuleId, PageMenuId);
                long eventId = _eventLogService.LogEvent((long)existingReportGenerator.FacilityId, "",PageModuleId, PageMenuId, "Delete", $"Deleted Report Generator - {menuName}", (int)LoginUserId);
                //_context.AddAuditLogs(eventId, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = ReportGeneratorId.ToString()
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(PageModuleId, PageMenuId, "Report Generator", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetReportGeneratorById(int ReportGeneratorId, long LoginUserId, int PageModuleId, int PageMenuId)
        {
            var existingReportGenerator = await (from um in _context.ReportGenerator
           .Where(u => u.ReportGeneratorId == ReportGeneratorId)
           .DefaultIfEmpty()
                                          select um).FirstOrDefaultAsync();

            if (existingReportGenerator == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = ReportGeneratorId.ToString()

                };
            }
            
            try
            {
                var menuName = await _context.Menu.Where(x => x.MenuId == existingReportGenerator.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var reportGeneratorList = await _reportGeneratorRepository.GetReportGeneratorbyID(ReportGeneratorId, LoginUserId, PageModuleId, PageMenuId);
                await _eventLogService.LogEventAsync((long)existingReportGenerator.FacilityId, "",PageModuleId, PageMenuId, "Get Report Generator By Id", $"Searched for ReportGenerator - {menuName} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = reportGeneratorList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(PageModuleId, PageMenuId, "Report Generator", "Get Report Generator By Id - Service", ex.Message, (int)LoginUserId);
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
