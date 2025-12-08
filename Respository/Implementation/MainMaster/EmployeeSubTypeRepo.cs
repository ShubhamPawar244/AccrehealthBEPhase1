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
using DocumentFormat.OpenXml.Bibliography;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class EmployeeSubTypeRepo : IEmployeeSubTypeRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public EmployeeSubTypeRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<MM_EmployeeSubType>> CreateEmployeeSubType(MM_EmployeeSubType employeeSubType)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            //try
            //{
            //    employeeSubType.CreatedDate = DateTime.Now;
            //    employeeSubType.CreatedBy = employeeSubType.LoginUserId; employeeSubType.IsDelete = false;
            //    employeeSubType.ModifiedBy = null; employeeSubType.ModifiedDate = null;
            //    if (!employeeSubType.FormBuilderData.IsNullOrEmpty())
            //    {
            //        if (employeeSubType.FormBuilderData.Count > 0)
            //            employeeSubType.FormData = JsonConvert.SerializeObject(employeeSubType.FormBuilderData);
            //    }

            //    _context.EmployeeSubType.Add(employeeSubType);
            //    await _context.SaveChangesAsync();
            //    await transaction.CommitAsync();
            //    return employeeSubType;
            //}

            try
            {
                if (string.IsNullOrEmpty(employeeSubType.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = employeeSubType.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }
                var EmployeeSubTypeList = new List<MM_EmployeeSubType>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.EmployeeSubType
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId && x.EmployeeSubType == employeeSubType.EmployeeSubType)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        continue;
                    }
                    

                    var newEmployeeSubType = new MM_EmployeeSubType
                    {
                        EmployeeSubTypeId = employeeSubType.EmployeeSubTypeId,
                        EmployeeSubType = employeeSubType.EmployeeSubType,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = employeeSubType.LoginUserId,
                        IsDelete = false,
                        ModifiedBy = null,
                        ModifiedDate = null,
                        FormData = JsonConvert.SerializeObject(employeeSubType.FormBuilderData),
                    };

                    EmployeeSubTypeList.Add(newEmployeeSubType);
                }

                if (EmployeeSubTypeList.Any())
                {
                    _context.EmployeeSubType.AddRange(EmployeeSubTypeList);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                }


                return EmployeeSubTypeList;



            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(employeeSubType.ModuleId, employeeSubType.MenuId, "CreateEmployeeSubType - Repository", ex.Message, ex.StackTrace, employeeSubType.LoginUserId);
                return null;
            }

        }

        public async Task<MM_EmployeeSubType> UpdateEmployeeSubType(MM_EmployeeSubType employeeSubType)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingEmployeeSubType = await _context.EmployeeSubType.FindAsync(employeeSubType.EmployeeSubTypeId);
            long eventId = _eventLogService.LogEvent((long)employeeSubType.HeaderFacilityId, "", employeeSubType.ModuleId, employeeSubType.MenuId, "Update", $"Update Employment Type Button Clicked for {employeeSubType.EmployeeSubType}", employeeSubType.LoginUserId);
            if (existingEmployeeSubType == null)
            {
                return null; // Employment Type not found
            }

            var originalEmployeeSubType = existingEmployeeSubType.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            employeeSubType.ModifiedBy = employeeSubType.LoginUserId;
            employeeSubType.ModifiedDate = DateTime.Now;
            employeeSubType.IsDelete = false;
            employeeSubType.CreatedBy = existingEmployeeSubType.CreatedBy;
            employeeSubType.CreatedDate = existingEmployeeSubType.CreatedDate;

            if (!employeeSubType.FormBuilderData.IsNullOrEmpty())
            {
                if (employeeSubType.FormBuilderData.Count > 0)
                    employeeSubType.FormData = JsonConvert.SerializeObject(employeeSubType.FormBuilderData);
            }

            // Update the values from the provided Employment object
            _context.Entry(existingEmployeeSubType).CurrentValues.SetValues(employeeSubType);
            try
            {

                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                _context.AddAuditLogs(eventId, (long)employeeSubType.FacilityId, "", employeeSubType.ModuleId, employeeSubType.MenuId, employeeSubType.LoginUserId, originalEmployeeSubType, employeeSubType);
                await transaction.CommitAsync();

                return employeeSubType;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(employeeSubType.ModuleId, employeeSubType.MenuId, "UpdateEmployeeSubType - Repository", ex.Message, ex.StackTrace, employeeSubType.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<MM_EmployeeSubType> DeleteEmployeeSubType(int id, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.EmployeeSubType
                .FirstOrDefaultAsync(u => u.EmployeeSubTypeId == id && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteEmployeeSubType - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<bool> IsEmployeeSubTypeExists(MM_EmployeeSubType employeeSubType)
        {
            try
            {
                return await _context.EmployeeSubType.AnyAsync(e => e.EmployeeSubType == employeeSubType.EmployeeSubType && e.FacilityId == employeeSubType.FacilityId && e.EmployeeSubTypeId != employeeSubType.EmployeeSubTypeId && e.IsDelete == false);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employeeSubType.ModuleId, employeeSubType.MenuId, "CheckEmployeeSubTypeExist - Repository", ex.Message, ex.StackTrace, (int)employeeSubType.LoginUserId);
                throw;
            }
        }

        public async Task<MM_EmployeeSubType> GetEmployeeSubTypebyID(int Id, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var wares = await _context.EmployeeSubType.Where(u => u.EmployeeSubTypeId == Id && u.IsDelete == false).FirstOrDefaultAsync();
                if (wares.FormData != "" && wares.FormData != null)
                    wares.FormBuilderData = JsonConvert.DeserializeObject<List<FormMetaData>>(wares.FormData);


                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetEmployeeSubTypebyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<MM_EmployeeSubType>> GetAllEmployeeSubTypes(EmployeeSubTypeListParams employeeSubTypeListParams)
        {
            try
            {
                var query = _context.EmployeeSubType.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_EmployeeSubType, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId == employeeSubTypeListParams.HeaderFacilityId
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
                                  select new MM_EmployeeSubType
                                  {
                                      EmployeeSubTypeId = F.EmployeeSubTypeId,
                                      EmployeeSubType = F.EmployeeSubType,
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
                    return new PaginatedResponse<MM_EmployeeSubType>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<MM_EmployeeSubType>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)employeeSubTypeListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((employeeSubTypeListParams.PageIndex - 1) * employeeSubTypeListParams.PageSize)
                    .Take(employeeSubTypeListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<MM_EmployeeSubType>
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

        public async Task<PaginatedResponse<MM_EmployeeSubType>> GetAllEmployeeSubTypesSearch(EmployeeSubTypeListParams employeeSubTypeListParams)
        {
            try
            {
                var query = _context.EmployeeSubType.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_EmployeeSubType, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId == employeeSubTypeListParams.HeaderFacilityId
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
                                  select new MM_EmployeeSubType
                                  {
                                      EmployeeSubTypeId = F.EmployeeSubTypeId,
                                      EmployeeSubType = F.EmployeeSubType,
                                      FacilityId = F.FacilityId,
                                      FacilityName = CP.CompanyName + " - " + C.FacilityName,
                                      AddedEditedBy = AD.UserName,
                                      AddedEditedDate = F.ModifiedDate ?? F.CreatedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                if (!string.IsNullOrWhiteSpace(employeeSubTypeListParams.Keyword))
                {
                    var keyword = employeeSubTypeListParams.Keyword.Trim().ToLower();
                    resultList = resultList
                        .Where(c => c.FacilityName != null && c.FacilityName.ToLower().Contains(keyword) ||
                                    (c.EmployeeSubType != null && c.EmployeeSubType.ToLower().Contains(keyword)) ||
                                    (c.AddedEditedBy != null && c.AddedEditedBy.ToLower().Contains(keyword)) ||
                                    (c.AddedEditedDate != null && c.AddedEditedDate.ToString().Contains(keyword)))
                        .ToList();
                }

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var totalRecords = resultList.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<MM_EmployeeSubType>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<MM_EmployeeSubType>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)employeeSubTypeListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((employeeSubTypeListParams.PageIndex - 1) * employeeSubTypeListParams.PageSize)
                    .Take(employeeSubTypeListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<MM_EmployeeSubType>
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
