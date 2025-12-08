using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Sockets;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class ReportGeneratorRepo : IReportGeneratorRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public ReportGeneratorRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<ReportGenerator> CreateReportGenerator(ReportGenerator reportGenerator)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                reportGenerator.CreatedDate = DateTime.Now;
                reportGenerator.CreatedBy = reportGenerator.LoginUserId; reportGenerator.IsDelete = false;
                reportGenerator.ModifiedBy = null; reportGenerator.ModifiedDate = null;

                _context.ReportGenerator.Add(reportGenerator);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return reportGenerator;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(reportGenerator.PageModuleId, reportGenerator.PageMenuId, "CreateReportGenerator - Repository", ex.Message, ex.StackTrace, reportGenerator.LoginUserId);
                return null;
            }

        }

        public async Task<ReportGenerator> UpdateReportGenerator(ReportGenerator reportGenerator)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingReportGenerator = await _context.ReportGenerator.FindAsync(reportGenerator.ReportGeneratorId);
            var menuName = await _context.Menu.Where(x => x.MenuId == reportGenerator.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
            long eventId = _eventLogService.LogEvent((long)reportGenerator.FacilityId, "",reportGenerator.PageModuleId, reportGenerator.PageMenuId, "Update", $"Update Report Generator Button Clicked for {menuName}", reportGenerator.LoginUserId);
            if (existingReportGenerator == null)
            {
                return null; // Employment Type not found
            }

            var originalReportGenerator = existingReportGenerator.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            reportGenerator.ModifiedBy = reportGenerator.LoginUserId;
            reportGenerator.ModifiedDate = DateTime.Now;
            reportGenerator.IsDelete = false;
            reportGenerator.CreatedBy = existingReportGenerator.CreatedBy;
            reportGenerator.CreatedDate = existingReportGenerator.CreatedDate;

            // Update the values from the provided Employment object
            _context.Entry(existingReportGenerator).CurrentValues.SetValues(reportGenerator);
            try
            {

                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                _context.AddAuditLogs(eventId,(long)reportGenerator.FacilityId,"", reportGenerator.PageModuleId, reportGenerator.PageMenuId, reportGenerator.LoginUserId, originalReportGenerator, reportGenerator);
                await transaction.CommitAsync();

                return reportGenerator;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(reportGenerator.PageModuleId, reportGenerator.PageMenuId, "UpdateReportGenerator - Repository", ex.Message, ex.StackTrace, reportGenerator.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<ReportGenerator> DeleteReportGenerator(int id, long LoginUserId, int PageModuleId, int PageMenuId)
        {
            var entity = await _context.ReportGenerator.FirstOrDefaultAsync(u => u.ReportGeneratorId == id && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(PageModuleId, PageMenuId, "DeleteReportGenerator - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<bool> IsReportGeneratorExists(ReportGenerator reportGenerator)
        {
            try
            {
                return await _context.ReportGenerator.AnyAsync(e => e.ModuleId == reportGenerator.ModuleId && e.FacilityId == reportGenerator.FacilityId && e.MenuId == reportGenerator.MenuId && e.ReportGeneratorId != reportGenerator.ReportGeneratorId && e.IsDelete == false);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportGenerator.PageModuleId, reportGenerator.PageMenuId, "IsReportGeneratorExists - Repository", ex.Message, ex.StackTrace, (int)reportGenerator.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetReportGeneratorbyID(int Id, long LoginUserId, int PageModuleId, int PageMenuId)
        {
            try
            {
                ReportGeneratorListParams reportGeneratorListParams = new ReportGeneratorListParams();

                var wares = GetAllReportGenerators(reportGeneratorListParams, Id).Result.Records;

                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(PageModuleId, PageMenuId, "GetReportGeneratorbyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllReportGenerators(ReportGeneratorListParams reportGeneratorListParams, int ReportGeneratorId = 0)
        {
            try
            {
                var query = _context.ReportGenerator.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<ReportGenerator, bool>>>
                {
                    c => c.IsDelete == false
                };


                if (ReportGeneratorId > 0)
                {
                    query = query.Where(x => x.ReportGeneratorId == ReportGeneratorId); reportGeneratorListParams.PageIndex = 0; reportGeneratorListParams.PageSize = 0;
                }
                else { query = query.Where(x => x.FacilityId == reportGeneratorListParams.HeaderFacilityId); }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                // Retrieve departments that are not marked as deleted
                var resultQuery = from F in query
                                  join C in _context.Facility on F.FacilityId equals C.FacilityId
                                  join CP in _context.Company on C.CompanyId equals CP.CompanyId
                                  join AD in _context.UserMaster on F.ModifiedBy ?? F.CreatedBy equals AD.UserId
                                  join M in _context.ModuleList on F.ModuleId equals M.ModuleId
                                  join MU in _context.Menu on F.MenuId equals MU.MenuId
                                  where F.IsDelete == false
                                  select new
                                  {
                                      F.ReportGeneratorId,
                                      M.ModuleName,
                                      MU.MenuName,
                                      FacilityName = CP.CompanyName + " - " + C.FacilityName,
                                      AddedEditedBy = AD.UserName,
                                      AddedEditedDate = F.ModifiedDate ?? F.CreatedDate,
                                      F.NotifyUsers,
                                      F.MenuId,
                                      F.ModuleId,
                                      F.FacilityId,
                                      F.Frequency,
                                      F.ReportingDate,
                                      F.UserFacilityId,
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                // Post-query processing: Handle Notify User Id split and fetch related Users
                var processedResults = resultList.Select(r =>
                {
                    var notifyIds = r.NotifyUsers?.Split(',').Where(x => x != "" && x != null)
                                                      .Select(long.Parse)
                                                      .ToList() ?? new List<long>();

                    // Fetch Incharge based on IDs
                    var notifys = _context.UserMaster
                                                        .Where(SD => notifyIds.Contains(SD.UserId))
                                                        .Select(SD => SD.UserName)
                                                        .ToList();

                    return new
                    {
                        
                        r.ReportGeneratorId,
                        r.ModuleName,
                        r.MenuName,
                        r.FacilityName,
                        r.AddedEditedBy,
                        r.AddedEditedDate,
                        // Concatenate user name into a single string
                        NotifyUsersNames = string.Join(",", notifys),
                        r.MenuId,
                        r.ModuleId,
                        r.FacilityId,
                        r.NotifyUsers,
                        r.Frequency,
                        r.ReportingDate,
                        r.UserFacilityId,
                    };
                }).Cast<object>().ToList();

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var totalRecords = processedResults.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>()
                    };
                }

                if (reportGeneratorListParams.PageSize == 0) reportGeneratorListParams.PageSize = totalRecords;
                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)reportGeneratorListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = processedResults
                    .Skip((reportGeneratorListParams.PageIndex - 1) * reportGeneratorListParams.PageSize)
                    .Take(reportGeneratorListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
