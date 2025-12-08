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
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Implementation.Common;
using System.Linq.Expressions;
using System.Reflection;
using WebAPI.Helpers.Common;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;
using DocumentFormat.OpenXml.Bibliography;
namespace WebAPI.Respository.Implementation.MainMaster
{
    public class DepartmentRepo : IDepartmentRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public DepartmentRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
        {
            try
            {
                // Facility List
                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.FacilityId != 1
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = C.CompanyName+"-"+F.FacilityName,
                                              F.FacilityCode
                                          }).OrderBy(x => x.FacilityName).ToListAsync();

                // Department List
                var departmentList = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName
                                            }).OrderBy(x => x.DepartmentName).ToListAsync();

                // Location List
                var locationList = await (from D in _context.LocationType
                                             where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                             select new
                                             {
                                                 D.LocationId,
                                                 D.LocationName
                                             }).OrderBy(x => x.LocationName).ToListAsync();

                // HOD List
                var staffList = await (from user in _context.UserMaster
                                       where user.StaffCategoryId != 1 && user.IsDelete == false && user.ActiveStatus == "Active"
                                       select new
                                       {
                                           user.UserId,
                                           user.UserName
                                       }).OrderBy(x => x.UserName).ToListAsync();

                // Construct the final JSON response
                var response = new
                {
                    FacilityList = facilityList,
                    DepartmentList = departmentList,
                    LocationList = locationList,
                    StaffList = staffList
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<DepartmentMaster> CreateDepartment(DepartmentMaster department)
        {
            try
            {
                department.CreatedDate = DateTime.Now;
                department.CreatedBy = department.LoginUserId; department.IsDelete = false;
                department.ModifiedDate = null;  department.ModifiedBy = null;
                if (!department.FormBuilderData.IsNullOrEmpty())
                {
                    if (department.FormBuilderData.Count > 0)
                        department.FormData = JsonConvert.SerializeObject(department.FormBuilderData);
                }
                _context.DepartmentMaster.Add(department);
                _context.SaveChanges();
                long eventId = _eventLogService.LogEvent((long)department.FacilityId, "", department.ModuleId, department.MenuId, "Create", $"Created Department: {department.DepartmentName}", department.LoginUserId);
                return department;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(department.ModuleId, department.MenuId, "CreateDepartment - Repository", ex.Message, ex.StackTrace, department.LoginUserId);
                return null;
            }

        }

        public async Task<DepartmentMaster> UpdateDepartment(DepartmentMaster department)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingDepartment = await _context.DepartmentMaster.FindAsync(department.DepartmentId);
            
            if (existingDepartment == null)
            {
                return null; // Department not found
            }

            var originalDepartment = existingDepartment.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            department.ModifiedBy = department.LoginUserId;
            department.ModifiedDate = DateTime.Now;
            department.IsDelete = false;
            department.CreatedBy = existingDepartment.CreatedBy;
            department.CreatedDate = existingDepartment.CreatedDate;
            department.HodId = existingDepartment.HodId;
            department.InCharge = existingDepartment.InCharge;
            if (!department.FormBuilderData.IsNullOrEmpty())
            {
                if (department.FormBuilderData.Count > 0)
                    department.FormData = JsonConvert.SerializeObject(department.FormBuilderData);
            }
            // Update the values from the provided Department object
            _context.Entry(existingDepartment).CurrentValues.SetValues(department);
            try
            {
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent((long)department.FacilityId, "", department.ModuleId, department.MenuId, "Update", $"Update Department Button Clicked for {department.DepartmentName}", department.LoginUserId);
                _context.AddAuditLogs(eventId, (long)department.FacilityId, "", department.ModuleId, department.MenuId, department.LoginUserId, originalDepartment, department);


                return department;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(department.ModuleId, department.MenuId, "UpdateDepartment - Repository", ex.Message, ex.StackTrace, department.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<DepartmentMaster> DeleteDepartment(int id, long HeaderFacilityId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.DepartmentMaster
                .FirstOrDefaultAsync(u => u.DepartmentId == id && u.IsDelete == false);

            if (entity == null)
            {
                return null;
            }

            entity.IsDelete = true;
            entity.ModifiedBy = LoginUserId;
            entity.ModifiedDate = DateTime.Now;

            try
            {
                _context.SaveChanges();
                // Log the update event
                long eventId = _eventLogService.LogEvent(HeaderFacilityId, "", moduleId, MenuId, "Delete", $"Deleted Department: {entity.DepartmentName}", LoginUserId);
                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log error
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteDepartment - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<object>> GetAllDepartment(DepartmentListParams departmentListParams)
        {
            try
            {
                var queryResult = await GetQueryExecution(departmentListParams);
                

                var totalRecords = queryResult.Count;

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

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)departmentListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((departmentListParams.PageIndex - 1) * departmentListParams.PageSize)
                    .Take(departmentListParams.PageSize)
                    .Select(r => new
                    {
                        // Select only the needed columns from the queryResult
                        ((dynamic)r).DepartmentId,
                        ((dynamic)r).Department,
                        ((dynamic)r).Facility,
                        ((dynamic)r).HOD_Name,
                        ((dynamic)r).Incharge_Name,
                        ((dynamic)r).Location_Type,
                        ((dynamic)r).Added_EditedBy,
                        ((dynamic)r).Added_EditedDate,
                    })
                    .Cast<object>() // Cast to object as per the method's return type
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

        public async Task<bool> IsDepartmentExists(DepartmentMaster department)
        {
            try
            {
                return await _context.DepartmentMaster.AnyAsync(e => e.DepartmentName == department.DepartmentName && e.FacilityId == department.FacilityId && e.DepartmentId != department.DepartmentId && e.IsDelete == false);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(department.ModuleId, department.MenuId, "CheckDepartmentExist - Repository", ex.Message, ex.StackTrace, (int)department.LoginUserId);
                throw;
            }
        }

        public async Task<DepartmentMaster> GetDepartmentbyID(int Id, long HeaderFacilityId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var wares = await _context.DepartmentMaster.Where(u => u.DepartmentId == Id && u.IsDelete == false).FirstOrDefaultAsync();
                if (wares.FormData != "" && wares.FormData != null)
                    wares.FormBuilderData = JsonConvert.DeserializeObject<List<FormMetaData>>(wares.FormData);

                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetDepartmentbyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> GetQueryExecution(DepartmentListParams departmentListParams)
        {
            try
            {
                var query = _context.DepartmentMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<DepartmentMaster, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(departmentListParams.FacilityIds))
                {
                    var facilityIds = departmentListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == departmentListParams.HeaderFacilityId);
                }

                if (departmentListParams.DepartmentId > 0)
                {
                    filters.Add(c => c.DepartmentId == departmentListParams.DepartmentId);
                }

                if (departmentListParams.HODId > 0)
                {
                    filters.Add(c => c.HodId == departmentListParams.HODId);
                }

                if (departmentListParams.LocationId > 0)
                {
                    filters.Add(c => c.LocationId == departmentListParams.LocationId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                // Retrieve departments that are not marked as deleted
                var resultQuery = from F in query
                                  join C in _context.Facility on F.FacilityId equals C.FacilityId
                                  join CO in _context.Company on C.CompanyId equals CO.CompanyId
                                  join U in _context.UserMaster on F.HodId equals U.UserId into UserList
                                  from K in UserList.DefaultIfEmpty()
                                  join L in _context.LocationType on F.LocationId equals L.LocationId into LocationList
                                  from LT in LocationList.DefaultIfEmpty()
                                  join AD in _context.UserMaster on F.ModifiedBy ?? F.CreatedBy equals AD.UserId
                                  where F.IsDelete == false
                                  select new
                                  {
                                      F,
                                      FacilityName = CO.CompanyName + " - " + C.FacilityName,
                                      HODName = K.UserName,
                                      LocationType = LT.LocationName,
                                      AddedEditedBy = AD.UserName
                                  };

                var resultList = await resultQuery.ToListAsync();

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    var inchargeIds = r.F.InCharge?.Split(',').Where(x => x != "" && x != null)
                                                      .Select(long.Parse)
                                                      .ToList() ?? new List<long>();

                    // Fetch Incharge based on IDs
                    var incharges = _context.UserMaster
                                                        .Where(SD => inchargeIds.Contains(SD.UserId))
                                                        .Select(SD => SD.UserName)
                                                        .ToList();

                    return new
                    {
                        DepartmentId = r.F.DepartmentId,
                        Department = r.F.DepartmentName,
                        Facility = r.FacilityName,
                        HOD_Name = r.HODName,
                        // Concatenate Incharge name into a single string
                        Incharge_Name = string.Join(",", incharges),
                        Location_Type = r.LocationType,
                        Added_EditedBy = r.AddedEditedBy,
                        Added_EditedDate = r.F.ModifiedDate ?? r.F.CreatedDate
                    };
                }).OrderByDescending(x => x.Added_EditedDate).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(departmentListParams.ModuleId, departmentListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, departmentListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadData(DepartmentListParams departmentListParams)
        {
            try
            {
                var query = _context.DepartmentMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<DepartmentMaster, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(departmentListParams.FacilityIds))
                {
                    var facilityIds = departmentListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == departmentListParams.HeaderFacilityId);
                }

                if (departmentListParams.DepartmentId > 0)
                {
                    filters.Add(c => c.DepartmentId == departmentListParams.DepartmentId);
                }

                if (departmentListParams.HODId > 0)
                {
                    filters.Add(c => c.HodId == departmentListParams.HODId);
                }

                if (departmentListParams.LocationId > 0)
                {
                    filters.Add(c => c.LocationId == departmentListParams.LocationId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                // Retrieve departments that are not marked as deleted
                var resultQuery = from F in query
                                  join C in _context.Facility on F.FacilityId equals C.FacilityId
                                  join CO in _context.Company on C.CompanyId equals CO.CompanyId
                                  join U in _context.UserMaster on F.HodId equals U.UserId into UserList
                                  from K in UserList.DefaultIfEmpty()
                                  join L in _context.LocationType on F.LocationId equals L.LocationId into LocationList
                                  from LT in LocationList.DefaultIfEmpty()
                                  join AD in _context.UserMaster on F.ModifiedBy ?? F.CreatedBy equals AD.UserId
                                  where F.IsDelete == false
                                  select new
                                  {
                                      F,
                                      FacilityName = CO.CompanyName+" - "+ C.FacilityName,
                                      HODName = K.UserName,
                                      LocationType = LT.LocationName,
                                      AddedEditedBy = AD.UserName
                                  };

                var resultList = await resultQuery.ToListAsync();

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    var inchargeIds = r.F.InCharge?.Split(',').Where(x => x != "" && x != null)
                                                      .Select(long.Parse)
                                                      .ToList() ?? new List<long>();

                    // Fetch Incharge based on IDs
                    var incharges = _context.UserMaster
                                                        .Where(SD => inchargeIds.Contains(SD.UserId))
                                                        .Select(SD => SD.UserName)
                                                        .ToList();

                    return new
                    {
                        Facility = r.FacilityName,
                        Department = r.F.DepartmentName,
                        HOD_Name = r.HODName,
                        InchargeName = string.Join(",", incharges),
                        Location_Type = r.LocationType,
                        AddedEditedBy = r.AddedEditedBy,
                        AddedEditedDate = r.F.ModifiedDate ?? r.F.CreatedDate
                    };
                }).OrderByDescending(x => x.AddedEditedDate).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(departmentListParams.ModuleId, departmentListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, departmentListParams.LoginUserId);
                throw;
            }
        }

        public async Task<bool> CheckDepartmentNameDuplicationAsync(string departmentName)
        {
            return await _context.DepartmentMaster.AnyAsync(u => u.DepartmentName == departmentName);
        }
        public async Task<Facility> GetFacilityByCodeAsync(string facilityCode)
        {
            return await _context.Facility
                        .Where(f => f.FacilityCode.ToLower() == facilityCode.ToLower() && f.IsDelete == false)
                        .FirstOrDefaultAsync();
        }
        public async Task<MM_LocationType> GetLocationByFacilityAsync(string LocationId, long facilityId)
        {
            return await _context.LocationType
                .Where(d => d.LocationName.ToLower() == LocationId.ToLower()
                            && d.FacilityId == facilityId && d.IsDelete == false)
                .FirstOrDefaultAsync();
        }
        // Insert records into the StaffStaging table
        public async Task AddRangeToStagingAsync(IEnumerable<DepartmentStaging> departmentStagings)
        {
            if (departmentStagings == null)
            {
                throw new ArgumentNullException(nameof(departmentStagings));
            }

            try
            {
                // Add the records to the staging table
                await _context.DepartmentStaging.AddRangeAsync(departmentStagings);
                await SaveChangesAsync(); // Commit the changes
            }
            catch (DbUpdateException dbEx)
            {
                // Log the exception (optional)
                throw new InvalidOperationException("An error occurred while adding records to the staging table.", dbEx);
            }
            catch (Exception Ex)
            {
                // Log the exception (optional)
                throw new Exception("An error occurred while adding records to the staging table.", Ex);
            }
        }
        // Save changes to the database
        public async Task SaveChangesAsync()
        {
            try
            {
                // Save changes to the database
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                // Log the exception (optional)
                throw new InvalidOperationException("An error occurred while saving changes to the database.", dbEx);
            }
        }
        public async Task AddRangeAsync(IEnumerable<DepartmentMaster> department)
        {
            if (department == null)
            {
                throw new ArgumentNullException(nameof(department));
            }

            try
            {
                // Add valid records to the main table (UserMaster)
                await _context.DepartmentMaster.AddRangeAsync(department);
                await SaveChangesAsync(); // Commit the changes
            }
            catch (DbUpdateException dbEx)
            {
                // Log the exception (optional)
                throw new InvalidOperationException("An error occurred while adding records to the main table.", dbEx);
            }
            catch (Exception Ex)
            {
                // Log the exception (optional)
                throw new Exception("An error occurred while adding records to the main table.", Ex);
            }
        }

    }
}
