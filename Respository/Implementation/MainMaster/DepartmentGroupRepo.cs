using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Linq.Expressions;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class DepartmentGroupRepo : IDepartmentGroupRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public DepartmentGroupRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<DepartmentGroup> CreateDepartmentGroup(DepartmentGroup departmentGroup)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                departmentGroup.CreatedDate = DateTime.Now;
                departmentGroup.CreatedBy = departmentGroup.LoginUserId; departmentGroup.IsDelete = false;
                departmentGroup.ModifiedBy = null; departmentGroup.ModifiedDate = null;
                _context.DepartmentGroup.Add(departmentGroup);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return departmentGroup;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(departmentGroup.ModuleId, departmentGroup.MenuId, "CreateDepartmentGroup - Repository", ex.Message, ex.StackTrace, departmentGroup.LoginUserId);
                return null;
            }

        }

        public async Task<DepartmentGroup> UpdateDepartmentGroup(DepartmentGroup departmentGroup)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingDepartmentGroup = await _context.DepartmentGroup.FindAsync(departmentGroup.DepartmentGroupId);
            long eventId = _eventLogService.LogEvent((long)departmentGroup.FacilityId, "", departmentGroup.ModuleId, departmentGroup.MenuId, "Update", $"Update Department Group Button Clicked for {departmentGroup.DepartmentGroupName}", departmentGroup.LoginUserId);
            if (existingDepartmentGroup == null)
            {
                return null; // Department Group not found
            }

            var originalDepartmentGroup = existingDepartmentGroup.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            departmentGroup.ModifiedBy = departmentGroup.LoginUserId;
            departmentGroup.ModifiedDate = DateTime.Now;
            departmentGroup.IsDelete = false;
            departmentGroup.CreatedBy = existingDepartmentGroup.CreatedBy;
            departmentGroup.CreatedDate = existingDepartmentGroup.CreatedDate;

            // Update the values from the provided Department Group object
            _context.Entry(existingDepartmentGroup).CurrentValues.SetValues(departmentGroup);
            try
            {

                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                _context.AddAuditLogs(eventId, (long)departmentGroup.FacilityId, "", departmentGroup.ModuleId, departmentGroup.MenuId, departmentGroup.LoginUserId, originalDepartmentGroup, departmentGroup);
                await transaction.CommitAsync();

                return departmentGroup;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(departmentGroup.ModuleId, departmentGroup.MenuId, "UpdateDepartmentGroup - Repository", ex.Message, ex.StackTrace, departmentGroup.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<DepartmentGroup> DeleteDepartmentGroup(int id, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.DepartmentGroup
                .FirstOrDefaultAsync(u => u.DepartmentGroupId == id && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteDepartmentGroup - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<bool> IsDepartmentGroupExists(DepartmentGroup departmentGroup)
        {
            try
            {
                return await _context.DepartmentGroup.AnyAsync(e => e.DepartmentGroupName == departmentGroup.DepartmentGroupName && e.FacilityId == departmentGroup.FacilityId && e.DepartmentGroupId != departmentGroup.DepartmentGroupId && e.IsDelete == false);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(departmentGroup.ModuleId, departmentGroup.MenuId, "CheckDepartmentGroupExist - Repository", ex.Message, ex.StackTrace, (int)departmentGroup.LoginUserId);
                throw;
            }
        }

        public async Task<DepartmentGroup> GetDepartmentGroupbyID(int Id, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var wares = await _context.DepartmentGroup.Where(u => u.DepartmentGroupId == Id && u.IsDelete == false).FirstOrDefaultAsync();

                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetDepartmentGroupbyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<DepartmentGroup>> GetAllDepartmentGroups(DepartmentGroupListParams departmentGroupListParams)
        {
            try
            {
                var query = _context.DepartmentGroup.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<DepartmentGroup, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(departmentGroupListParams.FacilityIds))
                {
                    var facilityIds = departmentGroupListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == departmentGroupListParams.HeaderFacilityId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                // Retrieve departments that are not marked as deleted
                var resultQuery = from F in query
                                  join C in _context.Facility on F.FacilityId equals C.FacilityId
                                  join AD in _context.UserMaster on F.ModifiedBy ?? F.CreatedBy equals AD.UserId
                                  join CP in _context.Company on C.CompanyId equals CP.CompanyId
                                  where F.IsDelete == false
                                  select new
                                  {
                                      F,
                                      FacilityName = CP.CompanyName + " - " + C.FacilityName,
                                      AddedEditedBy = AD.UserName                                      
                                  };

                var resultList = await resultQuery.ToListAsync();

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    var departmentIds = r.F.DepartmentIds?.Split(',').Where(x => x != "" && x != null)
                                                      .Select(long.Parse)
                                                      .ToList() ?? new List<long>();

                    // Fetch Incharge based on IDs
                    var departments = _context.DepartmentMaster
                                                        .Where(SD => departmentIds.Contains(SD.DepartmentId))
                                                        .Select(SD => SD.DepartmentName)
                                                        .ToList();

                    return new DepartmentGroup
                    {
                        FacilityId = r.F.FacilityId,
                        FacilityName = r.FacilityName,
                        DepartmentGroupId = r.F.DepartmentGroupId,
                        DepartmentGroupName = r.F.DepartmentGroupName,
                        DepartmentIds = r.F.DepartmentIds,
                        // Concatenate Incharge name into a single string
                        DepartmentNames = string.Join(",", departments),
                        AddedEditedBy = r.AddedEditedBy,
                        AddedEditedDate = r.F.ModifiedDate ?? r.F.CreatedDate
                    };
                }).OrderByDescending(x => x.AddedEditedDate).ToList();

                // Post-query processing: Handle department Id split and fetch related designations
                var totalRecords = processedResults.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<DepartmentGroup>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<DepartmentGroup>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)departmentGroupListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = processedResults
                    .Skip((departmentGroupListParams.PageIndex - 1) * departmentGroupListParams.PageSize)
                    .Take(departmentGroupListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<DepartmentGroup>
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
    public async Task<PaginatedResponse<DepartmentGroup>> GetAllDepartmentGroupSearch(DepartmentGroupListParams departmentGroupListParams)
        {
            try
            {
                var query = _context.DepartmentGroup.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<DepartmentGroup, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(departmentGroupListParams.FacilityIds))
                {
                    var facilityIds = departmentGroupListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == departmentGroupListParams.HeaderFacilityId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                // Retrieve departments that are not marked as deleted
                var resultQuery = from F in query
                                  join C in _context.Facility on F.FacilityId equals C.FacilityId
                                  join AD in _context.UserMaster on F.ModifiedBy ?? F.CreatedBy equals AD.UserId
                                  join CP in _context.Company on C.CompanyId equals CP.CompanyId
                                  where F.IsDelete == false
                                  select new
                                  {
                                      F,
                                      FacilityName = CP.CompanyName + " - " + C.FacilityName,
                                      AddedEditedBy = AD.UserName                                      
                                  };

                var resultList = await resultQuery.ToListAsync();



                // Post-query processing: Handle Incharge Id split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    var departmentIds = r.F.DepartmentIds?.Split(',').Where(x => x != "" && x != null)
                                                      .Select(long.Parse)
                                                      .ToList() ?? new List<long>();

                    // Fetch Incharge based on IDs
                    var departments = _context.DepartmentMaster
                                                        .Where(SD => departmentIds.Contains(SD.DepartmentId))
                                                        .Select(SD => SD.DepartmentName)
                                                        .ToList();

                    return new DepartmentGroup
                    {
                        FacilityId = r.F.FacilityId,
                        FacilityName = r.FacilityName,
                        DepartmentGroupId = r.F.DepartmentGroupId,
                        DepartmentGroupName = r.F.DepartmentGroupName,
                        DepartmentIds = r.F.DepartmentIds,
                        // Concatenate Incharge name into a single string
                        DepartmentNames = string.Join(",", departments),
                        AddedEditedBy = r.AddedEditedBy,
                        AddedEditedDate = r.F.ModifiedDate ?? r.F.CreatedDate
                    };
                }).OrderByDescending(x => x.AddedEditedDate).ToList();
                var List = processedResults.ToList();
                // Post-query processing: Handle department Id split and fetch related designations
                var totalRecords = processedResults.Count;

                if (!string.IsNullOrWhiteSpace(departmentGroupListParams.Keyword))
                {
                    var keyword = departmentGroupListParams.Keyword.Trim().ToLower();
                    List = List
                        .Where(c => c.FacilityName != null && c.FacilityName.ToLower().Contains(keyword) ||
                                    (c.DepartmentGroupName != null && c.DepartmentGroupName.ToLower().Contains(keyword)) ||
                                    (c.DepartmentNames != null && c.DepartmentNames.ToLower().Contains(keyword)) ||
                                    (c.AddedEditedBy != null && c.AddedEditedBy.ToLower().Contains(keyword)) ||
                                    (c.AddedEditedDate != null && c.AddedEditedDate.ToString().Contains(keyword)))
                        .ToList();
                }

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<DepartmentGroup>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<DepartmentGroup>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)departmentGroupListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = List
                    .Skip((departmentGroupListParams.PageIndex - 1) * departmentGroupListParams.PageSize)
                    .Take(departmentGroupListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<DepartmentGroup>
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
