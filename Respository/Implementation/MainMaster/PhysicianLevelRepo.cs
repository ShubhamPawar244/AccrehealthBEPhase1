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
using DocumentFormat.OpenXml.Bibliography;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class PhysicianLevelRepo : IPhysicianLevelRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public PhysicianLevelRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<MM_PhysicianLevel>> CreatePhysicianLevel(MM_PhysicianLevel physicianLevel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (string.IsNullOrEmpty(physicianLevel.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = physicianLevel.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }
                var PhysicianLevelList = new List<MM_PhysicianLevel>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.PhysicianLevel
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId && x.PhysicianLevel == physicianLevel.PhysicianLevel)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        continue;
                    }


                    var newPhysicianLevel = new MM_PhysicianLevel
                    {
                        PhysicianLevelId = physicianLevel.PhysicianLevelId,
                        PhysicianLevel = physicianLevel.PhysicianLevel,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = physicianLevel.LoginUserId,
                        IsDelete = false,
                        ModifiedBy = null,
                        ModifiedDate = null,
                        FormData = JsonConvert.SerializeObject(physicianLevel.FormBuilderData),
                    };

                    PhysicianLevelList.Add(newPhysicianLevel);
                }

                if (PhysicianLevelList.Any())
                {
                    _context.PhysicianLevel.AddRange(PhysicianLevelList);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                }


                return PhysicianLevelList;



            }

            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(physicianLevel.ModuleId, physicianLevel.MenuId, "CreatePhysicianLevel - Repository", ex.Message, ex.StackTrace, physicianLevel.LoginUserId);
                return null;
            }

        }

        public async Task<MM_PhysicianLevel> UpdatePhysicianLevel(MM_PhysicianLevel physicianLevel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingPhysicianLevel = await _context.PhysicianLevel.FindAsync(physicianLevel.PhysicianLevelId);
            long eventId = _eventLogService.LogEvent((long)physicianLevel.HeaderFacilityId, "",physicianLevel.ModuleId, physicianLevel.MenuId, "Update", $"Update Employment Type Button Clicked for {physicianLevel.PhysicianLevel}", physicianLevel.LoginUserId);
            if (existingPhysicianLevel == null)
            {
                return null; // Employment Type not found
            }

            var originalPhysicianLevel = existingPhysicianLevel.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            physicianLevel.ModifiedBy = physicianLevel.LoginUserId;
            physicianLevel.ModifiedDate = DateTime.Now;
            physicianLevel.IsDelete = false;
            physicianLevel.CreatedBy = existingPhysicianLevel.CreatedBy;
            physicianLevel.CreatedDate = existingPhysicianLevel.CreatedDate;

            if (!physicianLevel.FormBuilderData.IsNullOrEmpty())
            {
                if (physicianLevel.FormBuilderData.Count > 0)
                    physicianLevel.FormData = JsonConvert.SerializeObject(physicianLevel.FormBuilderData);
            }

            // Update the values from the provided Employment object
            _context.Entry(existingPhysicianLevel).CurrentValues.SetValues(physicianLevel);
            try
            {

                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                _context.AddAuditLogs(eventId, (long)physicianLevel.FacilityId, "", physicianLevel.ModuleId, physicianLevel.MenuId, physicianLevel.LoginUserId, originalPhysicianLevel, physicianLevel);
                await transaction.CommitAsync();

                return physicianLevel;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(physicianLevel.ModuleId, physicianLevel.MenuId, "UpdatePhysicianLevel - Repository", ex.Message, ex.StackTrace, physicianLevel.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<MM_PhysicianLevel> DeletePhysicianLevel(int id, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.PhysicianLevel
                .FirstOrDefaultAsync(u => u.PhysicianLevelId == id && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeletePhysicianLevel - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<bool> IsPhysicianLevelExists(MM_PhysicianLevel physicianLevel)
        {
            try
            {
                return await _context.PhysicianLevel.AnyAsync(e => e.PhysicianLevel == physicianLevel.PhysicianLevel && e.FacilityId == physicianLevel.FacilityId && e.PhysicianLevelId != physicianLevel.PhysicianLevelId && e.IsDelete == false);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(physicianLevel.ModuleId, physicianLevel.MenuId, "CheckPhysicianLevelExist - Repository", ex.Message, ex.StackTrace, (int)physicianLevel.LoginUserId);
                throw;
            }
        }

        public async Task<MM_PhysicianLevel> GetPhysicianLevelbyID(int Id, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var wares = await _context.PhysicianLevel.Where(u => u.PhysicianLevelId == Id && u.IsDelete == false).FirstOrDefaultAsync();
                if (wares.FormData != "" && wares.FormData != null)
                    wares.FormBuilderData = JsonConvert.DeserializeObject<List<FormMetaData>>(wares.FormData);
                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetPhysicianLevelbyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<MM_PhysicianLevel>> GetAllPhysicianLevels(PhysicianLevelListParams physicianLevelListParams)
        {
            try
            {
                var query = _context.PhysicianLevel.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_PhysicianLevel, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId == physicianLevelListParams.HeaderFacilityId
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
                                  where F.IsDelete == false
                                  select new MM_PhysicianLevel
                                  {
                                      PhysicianLevelId = F.PhysicianLevelId,
                                      PhysicianLevel = F.PhysicianLevel,
                                      FacilityId = F.FacilityId,
                                      FacilityName = CP.CompanyName + " - " + C.FacilityName,
                                      AddedEditedBy = AD.UserName,
                                      AddedEditedDate = F.ModifiedDate ?? F.CreatedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var totalRecords = resultList.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<MM_PhysicianLevel>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<MM_PhysicianLevel>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)physicianLevelListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((physicianLevelListParams.PageIndex - 1) * physicianLevelListParams.PageSize)
                    .Take(physicianLevelListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<MM_PhysicianLevel>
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

        public async Task<PaginatedResponse<MM_PhysicianLevel>> GetAllPhysicianLevelSearch(PhysicianLevelListParams physicianLevelListParams)
        {
            try
            {
                var query = _context.PhysicianLevel.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_PhysicianLevel, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId == physicianLevelListParams.HeaderFacilityId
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
                                  where F.IsDelete == false
                                  select new MM_PhysicianLevel
                                  {
                                      PhysicianLevelId = F.PhysicianLevelId,
                                      PhysicianLevel = F.PhysicianLevel,
                                      FacilityId = F.FacilityId,
                                      FacilityName = CP.CompanyName + " - " + C.FacilityName,
                                      AddedEditedBy = AD.UserName,
                                      AddedEditedDate = F.ModifiedDate ?? F.CreatedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                if (!string.IsNullOrWhiteSpace(physicianLevelListParams.Keyword))
                {
                    var keyword = physicianLevelListParams.Keyword.Trim().ToLower();
                    resultList = resultList
                        .Where(c => c.FacilityName != null && c.FacilityName.ToLower().Contains(keyword) ||
                                    (c.PhysicianLevel != null && c.PhysicianLevel.ToLower().Contains(keyword)) ||
                                    (c.AddedEditedBy != null && c.AddedEditedBy.ToLower().Contains(keyword)) ||
                                    (c.AddedEditedDate != null && c.AddedEditedDate.ToString().Contains(keyword)))
                        .ToList();
                }

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var totalRecords = resultList.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<MM_PhysicianLevel>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<MM_PhysicianLevel>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)physicianLevelListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((physicianLevelListParams.PageIndex - 1) * physicianLevelListParams.PageSize)
                    .Take(physicianLevelListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<MM_PhysicianLevel>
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
