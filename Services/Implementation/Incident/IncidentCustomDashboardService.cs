using System.Reflection;
using System;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using System.Linq;
using WebAPI.Helpers.Common;
using Microsoft.EntityFrameworkCore;
using WebAPI.Respository.Implementation.Incident;
using Elastic.Clients.Elasticsearch.IndexLifecycleManagement;

namespace WebAPI.Services.Implementation.Incident
{
    public class IncidentCustomDashboardService : IIncidentCustomDashboardService
    {
        private readonly IIncidentCustomDashboardRepo _incidentCustomDashboardRepo;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public IncidentCustomDashboardService(AppDbContext context, IIncidentCustomDashboardRepo incidentCustomDashboardRepo, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _incidentCustomDashboardRepo = incidentCustomDashboardRepo;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> CreateCustomDashboard(CustomDashboardParams customDashboardParams)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    if (customDashboardParams.DashboardName == null || !customDashboardParams.DashboardName.Any())
                    {
                        return new Result
                        {
                            Message = Message.NoRecord,
                            Status = Status.Success,
                            Data = null
                        };
                    }
                    var isexist = await _context.CustomDashboards
                        .FirstOrDefaultAsync(x => x.DashboardName == customDashboardParams.DashboardName
                                              && x.FacilityId == customDashboardParams.FacilityId);

                    if (isexist != null)
                    {
                        return new Result
                        {
                            Message = customDashboardParams.DashboardName + Message.CustomDashboardExist,
                            Status = Status.Success,
                            Data = null
                        };
                    }

                    var savedashboarddetails = await _incidentCustomDashboardRepo.CreateCustomDashboard(customDashboardParams);
                    if (savedashboarddetails == null)
                    {
                        return new Result
                        {
                            Message = Message.NoRecord,
                            Status = Status.Success,
                            Data = null
                        };
                    }
                    await transaction.CommitAsync();
                    return new Result
                    {
                        Message = Message.Add,
                        Status = Status.Success,
                        Data = savedashboarddetails
                    };

                }
                catch (Exception ex)
                {
                    await _errorLogService.LogErrorAsync(customDashboardParams.ModuleId, customDashboardParams.MenuId, "CreateCustomDashboard - Service",
                        ex.Message, ex.StackTrace, customDashboardParams.LoginUserId);
                    await transaction.RollbackAsync();
                    var msg = ex.Message;
                    var status = Status.Failure;
                    return new Result
                    {
                        Message = msg,
                        Status = status,
                        Data = null
                    };
                }
            }
          
        }

        public async Task<Result> DeleteCustomDashboardDetailsById(int CustomDashboardDetailsId, long LoginUserId, int MenuId)
        {
            int moduleId = await(from um in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                 select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingCDD = await(from ca in _context.CustomDashboardDetails
                   .Where(u => u.CustomDashboardDetailId == CustomDashboardDetailsId)
                   .DefaultIfEmpty()
                                   select ca).FirstOrDefaultAsync();
         
                                    
            if (existingCDD == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = CustomDashboardDetailsId

                };
            }
            
            try
            { 
                await _incidentCustomDashboardRepo.DeleteCustomDashboardDetailsById(CustomDashboardDetailsId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $" Deleted CustomDashboard Details By Id - {existingCDD.CustomDashboardDetailId}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = CustomDashboardDetailsId

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Category Affected", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteCustomDashboards(int CustomDashboardId, long LoginUserId, int MenuId)
        {
            int moduleId = await(from um in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                 select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingCA = await(from ca in _context.CustomDashboards
                   .Where(u => u.CustomDashboardId == CustomDashboardId)
                   .DefaultIfEmpty()
                                   select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = CustomDashboardId

                };
            }

            

            try
            {
                //existingCA.IsDelete = true;
                await _incidentCustomDashboardRepo.DeleteCustomDashboards(CustomDashboardId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $"Deleted Custom dashboards - {existingCA.CustomDashboardId}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = CustomDashboardId

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Delete Custom Dashboards", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public Task<Result> DownloadDashboardFilterReports(IncidentDashboardReportParams incidentDashboardReportParams, string downloadType = "Excel")
        {
            throw new NotImplementedException();
        }

        public async Task<Result> GetCustomDashboard(CustomDashboardFilterParams customDashboardFilterParams)
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(customDashboardFilterParams.HeaderFacilityId, "", customDashboardFilterParams.ModuleId, customDashboardFilterParams.MenuId, "GetCustomDashboard", "Get Dashboard Names", customDashboardFilterParams.LoginUserId);



                // Fetch query results
                var records = await _incidentCustomDashboardRepo.GetCustomDashboard(customDashboardFilterParams);


                if (records != null)
                {

                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.FileSuccess,
                        Data = records
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = null
                    };
                }
            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(customDashboardFilterParams.ModuleId, customDashboardFilterParams.MenuId, "GetCustomDashboard - Service", ex.Message, ex.StackTrace, customDashboardFilterParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetCustomDashboardReports(CustomDashboardFilterParams customDashboardFilterParams)
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(customDashboardFilterParams.HeaderFacilityId, "", customDashboardFilterParams.ModuleId, customDashboardFilterParams.MenuId, "GetCustomDashboardReports", "Get CustomDashboard Reports", customDashboardFilterParams.LoginUserId);



                // Fetch query results
                var records = await _incidentCustomDashboardRepo.GetCustomDashboardReports(customDashboardFilterParams);


                if (records != null)
                {

                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.FileSuccess,
                        Data = records
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = null
                    };
                }
            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(customDashboardFilterParams.ModuleId, customDashboardFilterParams.MenuId, "Get CustomDashboard Reports - Service", ex.Message, ex.StackTrace, customDashboardFilterParams.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {


                var loadList = await _incidentCustomDashboardRepo.PageLoadActionData(ModuleId, (int)MenuId, (int)LoginUserId, HeaderFacilityId);
                await _eventLogService.LogEventAsync(HeaderFacilityId, "", ModuleId, (int)MenuId, "PageLoadData", "Dashboard Filter Page Load", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, (int)MenuId, "IncidentDashboardFilter", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SaveCustomDashboardDetails(CustomDashboardParams customDashboardParams)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    if (customDashboardParams.CustomDashboardDetails == null || !customDashboardParams.CustomDashboardDetails.Any())
                    {
                        return new Result
                        {
                            Message = Message.NoRecord,
                            Status = Status.Success,
                            Data = null
                        };
                    }
                    //var isexist = _context.CustomDashboards.FirstOrDefaultAsync(x => x.DashboardName == customDashboardParams.DashboardName && x.FacilityId == customDashboardParams.FacilityId);
                    //if (isexist == null)
                    //{
                    //    return new Result
                    //    {
                    //        Message = customDashboardParams.DashboardName + Message.CustomDashboardExist,
                    //        Status = Status.Success,
                    //        Data = null
                    //    };
                    //}

                    var savedashboarddetails = await _incidentCustomDashboardRepo.SaveCustomDashboardDetails(customDashboardParams);
                    if (savedashboarddetails == null)
                    {
                        return new Result
                        {
                            Message = Message.NoRecord,
                            Status = Status.Success,
                            Data = null
                        };
                    }
                    await transaction.CommitAsync();
                    return new Result
                    {
                        Message = Message.Update,
                        Status = Status.Success,
                        Data = savedashboarddetails
                    };

                }
                catch (Exception ex)
                {
                    await _errorLogService.LogErrorAsync(customDashboardParams.ModuleId, customDashboardParams.MenuId, "SaveCustomDashboardDetails - Service",
                        ex.Message, ex.StackTrace, customDashboardParams.LoginUserId);
                    await transaction.RollbackAsync();
                    var msg = ex.Message;
                    var status = Status.Failure;
                    return new Result
                    {
                        Message = msg,
                        Status = status,
                        Data = null
                    };
                }
            }
        }
    }
}
