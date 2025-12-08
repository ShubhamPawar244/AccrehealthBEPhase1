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
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class StaffCategoryRepo : IStaffCategoryRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public StaffCategoryRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<StaffCategory>> CreateStaffCategory(StaffCategory staffCategory)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (string.IsNullOrEmpty(staffCategory.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = staffCategory.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }
                var StaffCategoryList = new List<StaffCategory>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.StaffCategory
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId && x.StaffCategoryName == staffCategory.StaffCategoryName)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        continue;
                    }


                    var newStaffCategory = new StaffCategory
                    {
                        StaffCategoryId = staffCategory.StaffCategoryId,
                        StaffCategoryName = staffCategory.StaffCategoryName,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = staffCategory.LoginUserId,
                        IsDelete = false,
                        ModifiedBy = null,
                        ModifiedDate = null,
                        FormData = JsonConvert.SerializeObject(staffCategory.FormBuilderData),
                    };

                    StaffCategoryList.Add(newStaffCategory);
                }

                if (StaffCategoryList.Any())
                {
                    _context.StaffCategory.AddRange(StaffCategoryList);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                }

                return StaffCategoryList;

            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(staffCategory.ModuleId, staffCategory.MenuId, "CreateStaffCategory - Repository", ex.Message, ex.StackTrace, staffCategory.LoginUserId);
                return null;
            }

        }

        public async Task<StaffCategory> UpdateStaffCategory(StaffCategory staffCategory)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingStaffCategory = await _context.StaffCategory.FindAsync(staffCategory.StaffCategoryId);
            long eventId = _eventLogService.LogEvent((long)staffCategory.HeaderFacilityId, "",staffCategory.ModuleId, staffCategory.MenuId, "Update", $"Update Employment Type Button Clicked for {staffCategory.StaffCategoryName}", staffCategory.LoginUserId);
            if (existingStaffCategory == null)
            {
                return null; // Employment Type not found
            }

            var originalStaffCategory = existingStaffCategory.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            staffCategory.ModifiedBy = staffCategory.LoginUserId;
            staffCategory.ModifiedDate = DateTime.Now;
            staffCategory.IsDelete = false;
            staffCategory.CreatedBy = existingStaffCategory.CreatedBy;
            staffCategory.CreatedDate = existingStaffCategory.CreatedDate;
            if (!staffCategory.FormBuilderData.IsNullOrEmpty())
            {
                if (staffCategory.FormBuilderData.Count > 0)
                    staffCategory.FormData = JsonConvert.SerializeObject(staffCategory.FormBuilderData);
            }
            // Update the values from the provided Employment object
            _context.Entry(existingStaffCategory).CurrentValues.SetValues(staffCategory);
            try
            {

                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                _context.AddAuditLogs(eventId, (long)staffCategory.FacilityId, "", staffCategory.ModuleId, staffCategory.MenuId, staffCategory.LoginUserId, originalStaffCategory, staffCategory);
                await transaction.CommitAsync();

                return staffCategory;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(staffCategory.ModuleId, staffCategory.MenuId, "UpdateStaffCategory - Repository", ex.Message, ex.StackTrace, staffCategory.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<StaffCategory> DeleteStaffCategory(int id, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.StaffCategory
                .FirstOrDefaultAsync(u => u.StaffCategoryId == id && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteStaffCategory - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<bool> IsStaffCategoryExists(StaffCategory staffCategory)
        {
            try
            {
                return await _context.StaffCategory.AnyAsync(e => e.StaffCategoryName == staffCategory.StaffCategoryName && e.FacilityId == staffCategory.FacilityId && e.StaffCategoryId != staffCategory.StaffCategoryId && e.IsDelete == false);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffCategory.ModuleId, staffCategory.MenuId, "CheckStaffCategoryExist - Repository", ex.Message, ex.StackTrace, (int)staffCategory.LoginUserId);
                throw;
            }
        }

        public async Task<StaffCategory> GetStaffCategorybyID(int Id, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var wares = await _context.StaffCategory.Where(u => u.StaffCategoryId == Id && u.IsDelete == false).FirstOrDefaultAsync();
                if (wares.FormData != "" && wares.FormData != null)
                    wares.FormBuilderData = JsonConvert.DeserializeObject<List<FormMetaData>>(wares.FormData);
                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetStaffCategorybyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<StaffCategory>> GetAllStaffCategorys(StaffCategoryListParams staffCategoryListParams)
        {
            try
            {
                var query = _context.StaffCategory.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<StaffCategory, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId == staffCategoryListParams.HeaderFacilityId
                };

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
                                  where F.IsDelete == false && F.StaffCategoryName != "Accrehealth Admin" && F.StaffCategoryName != "Super Admin"
                                  select new StaffCategory
                                  {
                                      StaffCategoryId = F.StaffCategoryId,
                                      StaffCategoryName = F.StaffCategoryName,
                                      FacilityId = F.FacilityId,
                                      FacilityName = CP.CompanyName + " - " + C.FacilityName,
                                      AddedEditedBy = AD.UserName,
                                      AddedEditedDate = F.ModifiedDate ?? F.CreatedDate,
                                      IsPhysician = F.IsPhysician,
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var totalRecords = resultList.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<StaffCategory>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<StaffCategory>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffCategoryListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((staffCategoryListParams.PageIndex - 1) * staffCategoryListParams.PageSize)
                    .Take(staffCategoryListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<StaffCategory>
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

        public async Task<PaginatedResponse<StaffCategory>> GetAllStaffCategorySearch(StaffCategoryListParams staffCategoryListParams)
        {
            try
            {
                var query = _context.StaffCategory.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<StaffCategory, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId == staffCategoryListParams.HeaderFacilityId
                };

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
                                  where F.IsDelete == false && F.StaffCategoryName != "Accrehealth Admin" && F.StaffCategoryName != "Super Admin"
                                  select new StaffCategory
                                  {
                                      StaffCategoryId = F.StaffCategoryId,
                                      StaffCategoryName = F.StaffCategoryName,
                                      FacilityId = F.FacilityId,
                                      FacilityName = CP.CompanyName + " - " + C.FacilityName,
                                      AddedEditedBy = AD.UserName,
                                      AddedEditedDate = F.ModifiedDate ?? F.CreatedDate,
                                      IsPhysician = F.IsPhysician,
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                // Apply keyword filtering on the resultlist
                if (!string.IsNullOrWhiteSpace(staffCategoryListParams.Keyword))
                {
                    var keyword = staffCategoryListParams.Keyword.Trim().ToLower();
                    resultList = resultList
                        .Where(c => c.FacilityName != null && c.FacilityName.ToLower().Contains(keyword) ||
                                    (c.StaffCategoryName != null && c.StaffCategoryName.ToLower().Contains(keyword)) ||
                                    (c.IsPhysician != null && c.IsPhysician.ToString().ToLower().Contains(keyword)) ||
                                    (c.AddedEditedBy != null && c.AddedEditedBy.ToLower().Contains(keyword)) ||
                                    (c.AddedEditedDate != null && c.AddedEditedDate.ToString().Contains(keyword)))
                        .ToList();
                }

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var totalRecords = resultList.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<StaffCategory>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<StaffCategory>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffCategoryListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((staffCategoryListParams.PageIndex - 1) * staffCategoryListParams.PageSize)
                    .Take(staffCategoryListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<StaffCategory>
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
