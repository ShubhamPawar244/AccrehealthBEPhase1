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
using System.Reflection;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class DesignationRepo : IDesignationRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public DesignationRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<object> PageLoadDesignationData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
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

                // Designation List
                var designationList = await (from D in _context.DesignationMaster
                                            where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                            select new
                                            {
                                                D.DesignationId,
                                                D.DesignationName,
                                                D.DepartmentId
                                            }).OrderBy(x => x.DesignationName).ToListAsync();

                // Construct the final JSON response
                var response = new
                {
                    FacilityList = facilityList,
                    DepartmentList = departmentList,
                    DesignationList = designationList,
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadDesignationData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<DesignationMaster> CreateDesignation(DesignationMaster designation)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                designation.CreatedDate = DateTime.Now;
                designation.CreatedBy = designation.LoginUserId; designation.IsDelete = false;
                designation.ModifiedBy = null; designation.ModifiedDate = null;

                if (!designation.FormBuilderData.IsNullOrEmpty())
                {
                    if (designation.FormBuilderData.Count > 0)
                        designation.FormData = JsonConvert.SerializeObject(designation.FormBuilderData);
                }

                _context.DesignationMaster.Add(designation);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent((long)designation.FacilityId, "", designation.ModuleId, designation.MenuId, "Create", $"Created Designation: {designation.DesignationName}", designation.LoginUserId);
                return designation;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(designation.ModuleId, designation.MenuId, "CreateDesignation - Repository", ex.Message, ex.StackTrace, designation.LoginUserId);
                return null;
            }

        }

        public async Task<DesignationMaster> UpdateDesignation(DesignationMaster designation)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingDesignation = await _context.DesignationMaster.FindAsync(designation.DesignationId);
            
            if (existingDesignation == null)
            {
                return null; // Designation not found
            }

            var originalDesignation = existingDesignation.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            designation.ModifiedBy = designation.LoginUserId;
            designation.ModifiedDate = DateTime.Now;
            designation.IsDelete = false;
            designation.CreatedBy = existingDesignation.CreatedBy;
            designation.CreatedDate = existingDesignation.CreatedDate;
            if (!designation.FormBuilderData.IsNullOrEmpty())
            {
                if (designation.FormBuilderData.Count > 0)
                    designation.FormData = JsonConvert.SerializeObject(designation.FormBuilderData);
            }
            // Update the values from the provided Designation object
            _context.Entry(existingDesignation).CurrentValues.SetValues(designation);
            try
            {

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent((long)designation.FacilityId, "", designation.ModuleId, designation.MenuId, "Update", $"Update Designation Button Clicked for {designation.DesignationName}", designation.LoginUserId);
                _context.AddAuditLogs(eventId, (long)designation.FacilityId, "", designation.ModuleId, designation.MenuId, designation.LoginUserId, originalDesignation, designation);
                return designation;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(designation.ModuleId, designation.MenuId, "UpdateDesignation - Repository", ex.Message, ex.StackTrace, designation.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<DesignationMaster> DeleteDesignation(int id, long LoginUserId, long HeaderFacilityId, int moduleId, int MenuId)
        {
            var entity = await _context.DesignationMaster
                .FirstOrDefaultAsync(u => u.DesignationId == id && u.IsDelete == false);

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
                long eventId = _eventLogService.LogEvent(HeaderFacilityId, "", moduleId, MenuId, "Delete", $"Deleted Designation - {entity.DesignationName}", (int)LoginUserId);
                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log error
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteDesignation - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<bool> IsDesignationExists(DesignationMaster designation)
        {
            try
            {
                return await _context.DesignationMaster.AnyAsync(e => e.DesignationName == designation.DesignationName 
                && e.FacilityId == designation.FacilityId && e.DepartmentId == designation.DepartmentId && e.DesignationId != designation.DesignationId && e.IsDelete == false);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(designation.ModuleId, designation.MenuId, "CheckDesignationExist - Repository", ex.Message, ex.StackTrace, (int)designation.LoginUserId);
                throw;
            }
        }

        public async Task<DesignationMaster> GetDesignationbyID(int Id, long LoginUserId, long HeaderFacilityId, int ModuleId, int MenuId)
        {
            try
            {
                var wares = await _context.DesignationMaster.Where(u => u.DesignationId == Id && u.IsDelete == false).FirstOrDefaultAsync();

                if (wares.FormData != "" && wares.FormData != null)
                    wares.FormBuilderData = JsonConvert.DeserializeObject<List<FormMetaData>>(wares.FormData);
                await _eventLogService.LogEventAsync(HeaderFacilityId, "", ModuleId, MenuId, "Get Designation By Id", $"Searched for Designation - {wares.DesignationName} ", (int)LoginUserId);
                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetDesignationbyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllDesignations(DesignationListParams designationListParams)
        {
            try
            {
                var queryResult = await GetQueryExecution(designationListParams);

                // Post-query processing: Handle Incharge Id split and fetch related designations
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
                var totalPages = (int)Math.Ceiling(totalRecords / (double)designationListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((designationListParams.PageIndex - 1) * designationListParams.PageSize)
                    .Take(designationListParams.PageSize)
                    .Select(r => new
                    {
                        // Select only the needed columns from the queryResult
                        ((dynamic)r).DesignationId,
                        ((dynamic)r).DesignationName,
                        ((dynamic)r).Facility,
                        ((dynamic)r).Department,
                        ((dynamic)r).Added_EditedBy,
                        ((dynamic)r).Added_EditedDate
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

        public async Task<List<object>> GetQueryExecution(DesignationListParams designationListParams)
        {
            try
            {
                var query = _context.DesignationMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<DesignationMaster, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(designationListParams.FacilityIds))
                {
                    var facilityIds = designationListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == designationListParams.HeaderFacilityId);
                }

                if (designationListParams.DesignationId > 0)
                {
                    filters.Add(c => c.DesignationId == designationListParams.DesignationId);
                }

                if (designationListParams.DepartmentId > 0)
                {
                    filters.Add(c => c.DepartmentId == designationListParams.DepartmentId);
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
                                  join AD in _context.UserMaster on F.ModifiedBy ?? F.CreatedBy equals AD.UserId
                                  join D in _context.DepartmentMaster on F.DepartmentId equals D.DepartmentId
                                  where F.IsDelete == false
                                  select new
                                  {
                                      DesignationId = F.DesignationId,
                                      DesignationName = F.DesignationName,
                                      Facility = CO.CompanyName + " - " + C.FacilityName,
                                      Department = D.DepartmentName,
                                      Added_EditedBy = AD.UserName,
                                      Added_EditedDate = F.ModifiedDate ?? F.CreatedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.Added_EditedDate).ToListAsync();

                return resultList.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(designationListParams.ModuleId, designationListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, designationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadData(DesignationListParams designationListParams)
        {
            try
            {
                var query = _context.DesignationMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<DesignationMaster, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(designationListParams.FacilityIds))
                {
                    var facilityIds = designationListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == designationListParams.HeaderFacilityId);
                }

                if (designationListParams.DesignationId > 0)
                {
                    filters.Add(c => c.DesignationId == designationListParams.DesignationId);
                }

                if (designationListParams.DepartmentId > 0)
                {
                    filters.Add(c => c.DepartmentId == designationListParams.DepartmentId);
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
                                  join AD in _context.UserMaster on F.ModifiedBy ?? F.CreatedBy equals AD.UserId
                                  join D in _context.DepartmentMaster on F.DepartmentId equals D.DepartmentId
                                  where F.IsDelete == false
                                  select new
                                  {
                                      Facility = CO.CompanyName + " - " + C.FacilityName,
                                      DesignationName = F.DesignationName,
                                      Department = D.DepartmentName,
                                      AddedEditedBy = AD.UserName,
                                      AddedEditedDate = F.ModifiedDate ?? F.CreatedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                return resultList.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(designationListParams.ModuleId, designationListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, designationListParams.LoginUserId);
                throw;
            }
        }
        public async Task<bool> CheckDesignationNameDuplicationAsync(string designationName)
        {
            return await _context.DesignationMaster.AnyAsync(u => u.DesignationName == designationName);
        }
        public async Task<Facility> GetFacilityByCodeAsync(string facilityCode)
        {
            return await _context.Facility
                        .Where(f => f.FacilityCode.ToLower() == facilityCode.ToLower() && f.IsDelete == false)
                        .FirstOrDefaultAsync();
        }
        public async Task<DepartmentMaster> GetDepartmentByFacilityAsync(string DepartmentId, long facilityId)
        {
            return await _context.DepartmentMaster
                .Where(d => d.DepartmentName.ToLower() == DepartmentId.ToLower()
                            && d.FacilityId == facilityId && d.IsDelete == false)
                .FirstOrDefaultAsync();
        }
        // Insert records into the StaffStaging table
        public async Task AddRangeToStagingAsync(IEnumerable<DesignationStaging> designationStagings)
        {
            if (designationStagings == null)
            {
                throw new ArgumentNullException(nameof(designationStagings));
            }

            try
            {
                // Add the records to the staging table
                await _context.DesignationStaging.AddRangeAsync(designationStagings);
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
        public async Task AddRangeAsync(IEnumerable<DesignationMaster> designation)
        {
            if (designation == null)
            {
                throw new ArgumentNullException(nameof(designation));
            }

            try
            {
                // Add valid records to the main table (UserMaster)
                await _context.DesignationMaster.AddRangeAsync(designation);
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
