using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NHapi.Model.V23.Datatype;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Controllers.Incident;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentCustomDashboardRepo : IIncidentCustomDashboardRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IConfiguration _configuration;
        private readonly IEventLogService _eventLogService;
        public IncidentCustomDashboardRepo(AppDbContext context, IErrorLogService errorLogService, IConfiguration configuration, IEventLogService eventLogService)
        {
            _context = context;
            _configuration = configuration;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<object> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                CustomDashboardParams incidentActionListParams = new CustomDashboardParams();
                incidentActionListParams.HeaderFacilityId = HeaderFacilityId; incidentActionListParams.ModuleId = ModuleId; incidentActionListParams.MenuId = MenuId;
                incidentActionListParams.LoginUserId = LoginUserId;


                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.FacilityId != 1 && F.IsActive == true
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                              F.FacilityCode
                                          }).ToListAsync();
                var departmentList = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName
                                            }).ToListAsync();
                var DashboardList = await (from IS in _context.CustomDashboards
                                           where IS.IsDelete == false //& IS.FacilityId == HeaderFacilityId                                                      
                                           select new
                                           {
                                               IS.CustomDashboardId,
                                               IS.DashboardName,
                                           }).ToListAsync();



                //var currentYear = DateTime.Now.Year;
                //var yearList = Enumerable.Range(currentYear - 4, 5)   
                //                .OrderByDescending(y => y)           
                //                .Select(y => new { Year = y })
                //                .ToList();

                var yearList = await (from D in _context.ReportIncident
                                      select new
                                      {
                                          Year = D.ReportingDateTime.Year
                                      })
                      .Distinct()
                      .ToListAsync();

                var response = new
                {

                    DepartmentList = departmentList,
                    FacilityList = facilityList,
                    DashboardName = DashboardList,
                    YearList = yearList,

                };

                return Task.FromResult((object)response);
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }


        public async Task<object> GetCustomDashboardReports(CustomDashboardFilterParams customDashboardFilterParams)
        {
            try
            {
                var query = from D in _context.ReportIncident
                            join depart in _context.DepartmentMaster
                                on D.DepartmentId equals depart.DepartmentId into departmentGroup
                            from CD in departmentGroup.DefaultIfEmpty()  // Left Join for Department
                            join detail in _context.IncidentDetail
                                on D.IncidentDetailId equals (int?)detail.IncidentDetailId into detailGroup
                            from ID in detailGroup.DefaultIfEmpty()  // Left Join for Incident Details
                            where D.IsDelete == false
                            select new
                            {
                                Report = D,
                                Department = CD,
                                IncidentDetail = ID
                            };

                // Apply facility filter
                query = (customDashboardFilterParams.FacilityId != 0)
                    ? query.Where(x => x.Report.FacilityId == customDashboardFilterParams.FacilityId)
                    : query.Where(x => x.Report.FacilityId == customDashboardFilterParams.HeaderFacilityId);

                // Apply department filter
                if (!string.IsNullOrEmpty(customDashboardFilterParams.DepartmentId))
                {
                    var departmentIds = customDashboardFilterParams.DepartmentId
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => departmentIds.Contains((int)x.Report.DepartmentId));
                }

                // Apply year filter
                if (customDashboardFilterParams.Year != 0)
                {
                    query = query.Where(x => x.Report.IncidentDateTime.Year == customDashboardFilterParams.Year);
                }


                if (customDashboardFilterParams.IncidentDetailID != 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == customDashboardFilterParams.IncidentDetailID);
                }


                var filteredReports = await query.ToListAsync();

                // Step 2: Generate 12 months of data
                var months = Enumerable.Range(1, 12)
                    .Select(m => new
                    {
                        MonthNumber = m,
                        MonthName = new DateTime(customDashboardFilterParams.Year, m, 1).ToString("MMMM")
                    }).ToList();

                // Step 3: Fetch Incident Details for the given DashboardId
                var incidentDetails = await _context.CustomDashboardDetails
                    .Where(cdd => cdd.CustomDashboardId == customDashboardFilterParams.CustomDashboardId && cdd.IsDelete == false)
                    .Select(cdd => new
                    {
                        cdd.IncidentDetailId,
                        cdd.ChartType,
                        cdd.CustomDashboardDetailId,
                        cdd.CustomDashboardId
                    })
                    .Distinct()
                    .ToListAsync();

                // Step 4: Generate data for each month for the selected IncidentDetailId and ChartType
                var dashboardData = from cdd in incidentDetails
                                    join detail in _context.IncidentDetail
                                    on cdd.IncidentDetailId equals detail.IncidentDetailId into incidentDetailJoin
                                    from detailData in incidentDetailJoin.DefaultIfEmpty() // Left join to get detail name

                                    from m in months
                                    join report in filteredReports
                                    on new { IncidentDetailId = (int)cdd.IncidentDetailId, MonthNumber = m.MonthNumber }
                                    equals new { IncidentDetailId = report.Report.IncidentDetailId ?? 0, MonthNumber = report.Report.IncidentDateTime.Month }
                                    into reportJoin
                                    from reportData in reportJoin.DefaultIfEmpty()

                                    group reportData by new
                                    {
                                        cdd.CustomDashboardId,   
                                        cdd.CustomDashboardDetailId,  
                                        cdd.IncidentDetailId,
                                        IncidentDetailName = detailData != null ? detailData.IncidentDetail : "N/A",  
                                        cdd.ChartType,
                                        m.MonthNumber,
                                        m.MonthName
                                    } into grouped
                                    select new
                                    {
                                        CustomDashboardId = grouped.Key.CustomDashboardId,   
                                        CustomDashboardDetailId = grouped.Key.CustomDashboardDetailId,  
                                        IncidentDetailId = grouped.Key.IncidentDetailId,
                                        IncidentDetailName = grouped.Key.IncidentDetailName,   
                                        MonthNumber = grouped.Key.MonthNumber,
                                        MonthName = grouped.Key.MonthName,
                                        ChartType = grouped.Key.ChartType == 1 ? "Run Chart" : "Bar Chart",
                                        IncidentCount = grouped.Count(x => x != null)  
                                    };

                // Convert to a list for return
                var dashboardResult = dashboardData.ToList();

 

                // Step 5: Return the final result
                return new
                {
                    Reports = dashboardResult
                };

            }
            catch (DbUpdateException ex)
            {
                throw ex;
            }

        }

        public async Task<CustomDashboardParams> CreateCustomDashboard(CustomDashboardParams customDashboardParams)
        {
            try
            {
                var CustomDashboard = new CustomDashboards
                {

                    DashboardName = customDashboardParams.DashboardName,
                    FacilityId = customDashboardParams.FacilityId,
                    CreatedDate = DateTime.Now,
                    CreatedBy = Convert.ToInt32(customDashboardParams.LoginUserId),
                    IsDelete = false
                };

                _context.CustomDashboards.Add(CustomDashboard);
                _context.SaveChanges();

                customDashboardParams.CustomDashboardId = CustomDashboard.CustomDashboardId;

                return customDashboardParams;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(customDashboardParams.ModuleId, customDashboardParams.MenuId, "CreateCustomDashboard - Repository", ex.Message, ex.StackTrace, customDashboardParams.LoginUserId);
                throw;
            }



        }


        public async Task<CustomDashboardParams> SaveCustomDashboardDetails(CustomDashboardParams customDashboardParams)
        {
            try
            {
                List<CustomDashboardDetails> _customDashboardDetails = new List<CustomDashboardDetails>();
                if (customDashboardParams.CustomDashboardDetails != null)
                {
                    foreach (var items in customDashboardParams.CustomDashboardDetails)
                    {
                        if (items.CustomDashboardDetailId == 0)
                        {

                            var CustomDashboard = new CustomDashboardDetails
                            {
                                CustomDashboardId = customDashboardParams.CustomDashboardId,
                                DepartmentId = items.DepartmentId,
                                ChartType = items.ChartType,
                                IncidentDetailId = items.IncidentDetailId,
                                CreatedDate = DateTime.Now,
                                CreatedBy = Convert.ToInt32(customDashboardParams.LoginUserId),
                                IsDelete = false
                            };

                            _context.CustomDashboardDetails.Add(CustomDashboard);
                            await _context.SaveChangesAsync();

                            items.CustomDashboardDetailId = CustomDashboard.CustomDashboardDetailId;
                            _customDashboardDetails.Add(CustomDashboard);
                        }
                        else
                        {
                            var existingRecord = await _context.CustomDashboardDetails
                                .FirstOrDefaultAsync(x => x.CustomDashboardDetailId == items.CustomDashboardDetailId);

                            if (existingRecord != null)
                            {
                                existingRecord.DepartmentId = items.DepartmentId;
                                existingRecord.ChartType = items.ChartType;
                                existingRecord.IncidentDetailId = items.IncidentDetailId;
                                existingRecord.ModifiedDate = DateTime.Now;
                                existingRecord.ModifiedBy = Convert.ToInt32(customDashboardParams.LoginUserId);
                                existingRecord.IsDelete = items.IsDelete;

                                _context.CustomDashboardDetails.Update(existingRecord);
                                await _context.SaveChangesAsync();
                                _customDashboardDetails.Add(existingRecord);
                            }
                        }
                    }
                    customDashboardParams.CustomDashboardDetails = _customDashboardDetails;
                }
                return customDashboardParams;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(customDashboardParams.ModuleId, customDashboardParams.MenuId,
                    "SaveCustomDashboardDetails - Repository", ex.Message, ex.StackTrace, customDashboardParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<CustomDashboards>> GetCustomDashboard(CustomDashboardFilterParams customDashboardFilterParams)
        {
            try
            {
                var DashboardList = await (from CD in _context.CustomDashboards
                                           where CD.FacilityId == customDashboardFilterParams.FacilityId && CD.IsDelete == false
                                           select new CustomDashboards
                                           {
                                               DashboardName = CD.DashboardName,
                                               CustomDashboardId = CD.CustomDashboardId,
                                               CreatedBy = CD.CreatedBy,
                                               IsDelete = CD.IsDelete,
                                               CreatedDate = CD.CreatedDate,
                                               FacilityId = CD.FacilityId,
                                           }).ToListAsync();
                return DashboardList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(customDashboardFilterParams.ModuleId, customDashboardFilterParams.MenuId, "GetCustomDashboard - Repository", ex.Message, ex.StackTrace, (int)customDashboardFilterParams.LoginUserId);
                throw;
            }

        }

        public async Task<CustomDashboardDetails> DeleteCustomDashboardDetailsById(int CustomDashboardDetailsId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.CustomDashboardDetails
              .FirstOrDefaultAsync(u => u.CustomDashboardDetailId == CustomDashboardDetailsId && u.IsDelete == false);

            if (entity == null)
            {
                return null;
            }

            entity.IsDelete = true;
            entity.ModifiedBy = LoginUserId;
            entity.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log error
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteCustomDashboardDetailsById - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<CustomDashboards> DeleteCustomDashboards(int CustomDashboardId, long LoginUserId, int moduleId, int MenuId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                var details = await _context.CustomDashboardDetails
                    .Where(d => d.CustomDashboardId == CustomDashboardId)
                    .ToListAsync();

                if (details.Any())
                {
                    foreach (var item in details)
                    {
                        item.IsDelete = true;
                        item.ModifiedBy = LoginUserId;
                        item.ModifiedDate = DateTime.Now;
                        await _context.SaveChangesAsync();
                    }
                }


                var entity = await _context.CustomDashboards
                    .FirstOrDefaultAsync(u => u.CustomDashboardId == CustomDashboardId && u.IsDelete == false);

                if (entity == null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                entity.IsDelete = true;
                entity.ModifiedBy = LoginUserId;
                entity.ModifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return entity;
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteCustomDashboards - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }

        }
    }
}
