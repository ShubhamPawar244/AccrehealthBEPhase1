using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Implementation.Incident;
using WebAPI.Services.Contracts.Common;
using System.Diagnostics.Eventing.Reader;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.Incident
{
    public class AffectedCategoryRepo : IAffectedCategoryRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public AffectedCategoryRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<object>> GetPageLoadFacility(int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {

                var facility = await _context.Facility.Where(x => x.IsDelete == false).OrderBy(x => x.FacilityName).Select(x => new
                {
                    x.FacilityId,
                    x.FacilityCode,
                    x.FacilityName
                }).Cast<object>().ToListAsync();


                return facility;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetPageLoadAffectedCategory", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> GetPageLoadAffectedCategory(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId)
        {
            try
            {

                var affectedCategory = await _context.AffectedCategory.Where(x => x.IsDelete == false && x.FacilityId == HeaderFacilityId).OrderBy(x => x.AffectedCategory).Select(x => new
                {
                    x.AffectedCategoryId,
                    x.AffectedCategory,
                    x.AffectedCategoryCode
                }).Cast<object>().ToListAsync();


                return affectedCategory;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetPageLoadAffectedCategory", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllAffectedCategory(AffectedCategoryParams affectedCategory)
        {
            try
            {

                var queryResult = await GetQueryExecution(affectedCategory);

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
                var totalPages = (int)Math.Ceiling(totalRecords / (double)affectedCategory.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((affectedCategory.PageIndex - 1) * affectedCategory.PageSize)
                    .Take(affectedCategory.PageSize)
                    .Select(r => new
                    {
                        // Select only the needed columns from the queryResult
                        ((dynamic)r).AffectedCategoryId,
                        ((dynamic)r).AffectedCategory,
                        ((dynamic)r).AffectedCategoryCode,
                        ((dynamic)r).FacilityId,
                        ((dynamic)r).Facility,
                        ((dynamic)r).AddedEditedBy,
                        ((dynamic)r).AddedEditedDate,
                    })
                     .Cast<object>() // Cast to object as per the method's return type
                     .ToList();

                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
                //  return facilities;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(affectedCategory.ModuleId, affectedCategory.MenuId, "GetAllAffectedCategory", ex.Message, ex.StackTrace, affectedCategory.LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_AffectedCategory>> CreateAffectedCategory(IM_AffectedCategory affectedCategory)
        {
            try
            {
                if (string.IsNullOrEmpty(affectedCategory.FacilityIds))
                {
                    throw new InvalidOperationException("FacilityIds cannot be null or empty");
                }

                var facilityIds = affectedCategory.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new InvalidOperationException("FacilityIds must contain at least one valid Facility");
                }


                var affectedCategoryList = new List<IM_AffectedCategory>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.AffectedCategory
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.AffectedCategory == affectedCategory.AffectedCategory)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }

                    var newAffectedCategory = new IM_AffectedCategory
                    {

                        AffectedCategory = affectedCategory.AffectedCategory,
                        FacilityId = facilityId,
                        AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                        CreatedDate = DateTime.Now,
                        CreatedBy = affectedCategory.LoginUserId,
                        IsDelete = false
                    };

                    affectedCategoryList.Add(newAffectedCategory);
                }

                // Add new records to the context
                if (affectedCategoryList.Any())
                {
                    _context.AffectedCategory.AddRange(affectedCategoryList);
                    await _context.SaveChangesAsync();
                }

                return affectedCategoryList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(affectedCategory.ModuleId, affectedCategory.MenuId, "CreateAffectedCategory - Repository", ex.Message, ex.StackTrace, affectedCategory.LoginUserId);
                throw;
            }

        }
        public async Task<object> GetAffectedCategoryById(int AffectedCategoryId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var affectedCategory = await (from CA in _context.AffectedCategory
                                              join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                              join C in _context.Company on F.CompanyId equals C.CompanyId
                                              join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                              join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                              from MB in MBgroup.DefaultIfEmpty()
                                              where CA.AffectedCategoryId == AffectedCategoryId && CA.IsDelete == false && F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                              select new
                                              {
                                                  CA.AffectedCategoryId,
                                                  CA.AffectedCategory,
                                                  CA.FacilityId,
                                                  Facility = C.CompanyName + " - " + F.FacilityName,
                                                  CA.AffectedCategoryCode,
                                                  CreatedByName = CB.UserName,
                                                  CA.CreatedDate,
                                                  ModifiedByName = MB.UserName,
                                                  CA.ModifiedDate,
                                                  CA.IsDelete,
                                              }).FirstOrDefaultAsync();


                return affectedCategory;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetAffectedCategoryById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IM_AffectedCategory> UpdateAffectedCategory(IM_AffectedCategory affectedCategory)
        {
            var existingCA = await _context.AffectedCategory.FindAsync(affectedCategory.AffectedCategoryId);

            if (existingCA == null)
            {
                return null; // AffectedCategory not found
            }

            var oldcadata = existingCA.Clone();  //Cloning original for comparison

            // Update the values from the provided Affected Category object
            _context.Entry(existingCA).CurrentValues.SetValues(affectedCategory);

            // Set metadata for tracking
            existingCA.IsDelete = false;
            existingCA.CreatedDate = oldcadata.CreatedDate;
            existingCA.CreatedBy = oldcadata.CreatedBy;
            existingCA.ModifiedBy = affectedCategory.LoginUserId;
            existingCA.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existingCA;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(affectedCategory.ModuleId, affectedCategory.MenuId, "UpdateAffectedCategory - Repository", ex.Message, ex.StackTrace, affectedCategory.LoginUserId);
                throw;
            }
        }
        public async Task<IM_AffectedCategory> DeleteAffectedCategory(int AffectedCategoryId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.AffectedCategory
                .FirstOrDefaultAsync(u => u.AffectedCategoryId == AffectedCategoryId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteAffectedCategory - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> GetQueryExecution(AffectedCategoryParams affectedCategory)
        {
            try
            {
                var query = _context.AffectedCategory.AsQueryable();

                var filters = new List<Expression<Func<IM_AffectedCategory, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId==affectedCategory.HeaderFacilityId
                };
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
                //var Catafftected = await _context.AffectedCategory.Where(c => c.IsDelete == false).ToListAsync();

                var resultQuery = from CA in query
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  select new IM_AffectedCategory
                                  {
                                      AffectedCategoryId = CA.AffectedCategoryId,
                                      AffectedCategory = CA.AffectedCategory,
                                      FacilityId = CA.FacilityId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      AffectedCategoryCode = CA.AffectedCategoryCode,
                                      AddedEditedDate = CA.ModifiedDate ?? CA.CreatedDate,
                                      AddedEditedBy = MB.UserName ?? CB.UserName,
                                      IsDelete = CA.IsDelete
                                  };


                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                return resultList.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(affectedCategory.ModuleId, affectedCategory.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, affectedCategory.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> DownloadData(AffectedCategoryParams affectedCategory)
        {
            try
            {
                var queryResult = await GetQueryExecution(affectedCategory);

                var resultList = queryResult.ToList();

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var processedResults = resultList.Select(r => new
                {
                    // Select only the needed columns from the queryResult
                    ((dynamic)r).AffectedCategory,
                    ((dynamic)r).AffectedCategoryCode,
                    ((dynamic)r).Facility,
                    ((dynamic)r).AddedEditedBy,
                    ((dynamic)r).AddedEditedDate,
                }).OrderByDescending(x => x.AddedEditedDate)
                .Cast<object>()
                .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(affectedCategory.ModuleId, affectedCategory.MenuId, "DownloadData - Repository", ex.Message, ex.StackTrace, affectedCategory.LoginUserId);
                throw;
            }
        }
    }
}
