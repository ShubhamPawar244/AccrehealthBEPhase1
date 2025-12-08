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
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class EmploymentTypeRepo : IEmploymentTypeRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public EmploymentTypeRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }        

        public async Task<List<MM_EmploymentType>> CreateEmploymentType(MM_EmploymentType employmentType)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (string.IsNullOrEmpty(employmentType.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = employmentType.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }
                var EmploymentTypeList = new List<MM_EmploymentType>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.EmploymentType
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId && x.EmploymentType == employmentType.EmploymentType)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        continue;
                    }


                    var newEmployeeSubType = new MM_EmploymentType
                    {
                        EmploymentTypeId = employmentType.EmploymentTypeId,
                        EmploymentType = employmentType.EmploymentType,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = employmentType.LoginUserId,
                        IsDelete = false,
                        ModifiedBy = null,
                        ModifiedDate = null,
                        FormData = JsonConvert.SerializeObject(employmentType.FormBuilderData),
                    };

                    EmploymentTypeList.Add(newEmployeeSubType);
                }

                if (EmploymentTypeList.Any())
                {
                    _context.EmploymentType.AddRange(EmploymentTypeList);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                }


                return EmploymentTypeList;



            }

            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(employmentType.ModuleId, employmentType.MenuId, "CreateEmploymentType - Repository", ex.Message, ex.StackTrace, employmentType.LoginUserId);
                return null;
            }

        }

        public async Task<MM_EmploymentType> UpdateEmploymentType(MM_EmploymentType employmentType)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingEmploymentType = await _context.EmploymentType.FindAsync(employmentType.EmploymentTypeId);
            long eventId = _eventLogService.LogEvent((long)employmentType.HeaderFacilityId, "",employmentType.ModuleId, employmentType.MenuId, "Update", $"Update Employment Type Button Clicked for {employmentType.EmploymentType}", employmentType.LoginUserId);
            if (existingEmploymentType == null)
            {
                return null; // Employment Type not found
            }

            var originalEmploymentType = existingEmploymentType.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            employmentType.ModifiedBy = employmentType.LoginUserId;
            employmentType.ModifiedDate = DateTime.Now;
            employmentType.IsDelete = false;
            employmentType.CreatedBy = existingEmploymentType.CreatedBy;
            employmentType.CreatedDate = existingEmploymentType.CreatedDate;

            if (!employmentType.FormBuilderData.IsNullOrEmpty())
            {
                if (employmentType.FormBuilderData.Count > 0)
                    employmentType.FormData = JsonConvert.SerializeObject(employmentType.FormBuilderData);
            }
            // Update the values from the provided Employment object
            _context.Entry(existingEmploymentType).CurrentValues.SetValues(employmentType);
            try
            {

                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                _context.AddAuditLogs(eventId, (long)employmentType.FacilityId, "", employmentType.ModuleId, employmentType.MenuId, employmentType.LoginUserId, originalEmploymentType, employmentType);
                await transaction.CommitAsync();

                return employmentType;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(employmentType.ModuleId, employmentType.MenuId, "UpdateEmploymentType - Repository", ex.Message, ex.StackTrace, employmentType.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<MM_EmploymentType> DeleteEmploymentType(int id, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.EmploymentType
                .FirstOrDefaultAsync(u => u.EmploymentTypeId == id && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteEmploymentType - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<bool> IsEmploymentTypeExists(MM_EmploymentType employmentType)
        {
            try
            {
                return await _context.EmploymentType.AnyAsync(e => e.EmploymentType == employmentType.EmploymentType && e.FacilityId == employmentType.FacilityId && e.EmploymentTypeId != employmentType.EmploymentTypeId && e.IsDelete == false);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employmentType.ModuleId, employmentType.MenuId, "CheckEmploymentTypeExist - Repository", ex.Message, ex.StackTrace, (int)employmentType.LoginUserId);
                throw;
            }
        }

        public async Task<MM_EmploymentType> GetEmploymentTypebyID(int Id, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var wares = await _context.EmploymentType.Where(u => u.EmploymentTypeId == Id && u.IsDelete == false).FirstOrDefaultAsync();
                if (wares.FormData != "" && wares.FormData != null)
                    wares.FormBuilderData = JsonConvert.DeserializeObject<List<FormMetaData>>(wares.FormData);


                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetEmploymentTypebyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<MM_EmploymentType>> GetAllEmploymentTypes(EmploymentTypeListParams employmentTypeListParams)
        {
            try
            {
                var query = _context.EmploymentType.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_EmploymentType, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId == employmentTypeListParams.HeaderFacilityId
                };
                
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
                                  select new MM_EmploymentType
                                  {
                                      EmploymentTypeId = F.EmploymentTypeId,
                                      EmploymentType = F.EmploymentType,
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
                    return new PaginatedResponse<MM_EmploymentType>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<MM_EmploymentType>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)employmentTypeListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((employmentTypeListParams.PageIndex - 1) * employmentTypeListParams.PageSize)
                    .Take(employmentTypeListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<MM_EmploymentType>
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

        public async Task<PaginatedResponse<MM_EmploymentType>> GetAllEmploymentTypesSearch(EmploymentTypeListParams employmentTypeListParams)
        {
            try
            {
                var query = _context.EmploymentType.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_EmploymentType, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId == employmentTypeListParams.HeaderFacilityId
                };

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
                                  select new MM_EmploymentType
                                  {
                                      EmploymentTypeId = F.EmploymentTypeId,
                                      EmploymentType = F.EmploymentType,
                                      FacilityId = F.FacilityId,
                                      FacilityName = CP.CompanyName + " - " + C.FacilityName,
                                      AddedEditedBy = AD.UserName,
                                      AddedEditedDate = F.ModifiedDate ?? F.CreatedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                // Apply keyword filtering on the resultlist
                if (!string.IsNullOrWhiteSpace(employmentTypeListParams.Keyword))
                {
                    var keyword = employmentTypeListParams.Keyword.Trim().ToLower();
                    resultList = resultList
                        .Where(c => c.FacilityName !=null && c.FacilityName.ToLower().Contains(keyword) ||
                                    (c.EmploymentType != null && c.EmploymentType.ToLower().Contains(keyword)) ||
                                    (c.AddedEditedBy != null && c.AddedEditedBy.ToLower().Contains(keyword)) ||
                                    (c.AddedEditedDate != null && c.AddedEditedDate.ToString().Contains(keyword)))
                        .ToList();
                }
                // Post-query processing: Handle Incharge Id split and fetch related designations
                var totalRecords = resultList.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<MM_EmploymentType>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<MM_EmploymentType>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)employmentTypeListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((employmentTypeListParams.PageIndex - 1) * employmentTypeListParams.PageSize)
                    .Take(employmentTypeListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<MM_EmploymentType>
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
