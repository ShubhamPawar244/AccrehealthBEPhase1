using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Respository.Contracts.Incident;
using System.Linq;
using WebAPI.Models.MainMaster;
using Newtonsoft.Json;
using Azure;

namespace WebAPI.Respository.Implementation.Incident
{
    public class MainCategoryRepo : IMainCategoryRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public MainCategoryRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<object>> GetPageLoadMainCategory(int ModuleId, int MenuId, long LoginUserId, long AffectedCategoryId, long HeaderFacilityId)
        {
            try
            {
                var mainCategoryList = await _context.MainCategory
                    .Where(x => x.IsDelete == false && x.FacilityId == HeaderFacilityId).OrderBy(x => x.MainCategory).ToListAsync();

                if (AffectedCategoryId > 0) mainCategoryList = mainCategoryList.Where(x => x.AffectedCategoryId == AffectedCategoryId).ToList();

                var mainCategory = mainCategoryList.Select(x => new
                {
                    x.MainCategoryId,
                    x.MainCategory,
                    x.MainCategoryCode,
                    x.AffectedCategoryId
                }).Cast<object>().ToList();

                return mainCategory;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetPageLoadMainCategory", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllMainCategory(MainCategoryParams mainCategoryParams)
        {
            try
            {
                var queryResult = await GetQueryExecution(mainCategoryParams);

                var totalRecords = queryResult.Count();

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
                var totalPages = (int)Math.Ceiling(totalRecords / (double)mainCategoryParams.PageSize);

                var paginatedRecords = queryResult
                     .Skip((mainCategoryParams.PageIndex - 1) * mainCategoryParams.PageSize)
                     .Take(mainCategoryParams.PageSize)
                     .Select(r => new
                     {
                         // Select only the needed columns from the queryResult
                         ((dynamic)r).MainCategoryId,
                         ((dynamic)r).AffectedCategoryId,
                         ((dynamic)r).AffectedCategory,
                         ((dynamic)r).AffectedCategoryCode,
                         ((dynamic)r).MainCategory,
                         ((dynamic)r).FacilityId,
                         ((dynamic)r).Facility,
                         ((dynamic)r).MainCategoryCode,
                         ((dynamic)r).AddedEditedBy,
                         ((dynamic)r).AddedEditedDate,
                         ((dynamic)r).NotifyStaffs,
                         ((dynamic)r).NotifyStaffsName,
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
                await _errorLogService.LogErrorAsync(mainCategoryParams.ModuleId, mainCategoryParams.MenuId, "GetAllMainCategory", ex.Message, ex.StackTrace, mainCategoryParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_MainCategory>> CreateMainCategory(IM_MainCategory mainCategory)
        {
            try
            {
                if (string.IsNullOrEmpty(mainCategory.FacilityIds))
                {
                    throw new InvalidOperationException("FacilityIds cannot be null or empty");
                }

                var facilityIds = mainCategory.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new InvalidOperationException("FacilityIds must contain at least one valid Facility");
                }


                var mainCategoryList = new List<IM_MainCategory>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.MainCategory
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.MainCategory == mainCategory.MainCategory)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }

                    var newMainCategory = new IM_MainCategory
                    {

                        MainCategory = mainCategory.MainCategory,
                        FacilityId = facilityId,
                        MainCategoryCode = mainCategory.MainCategoryCode,
                        AffectedCategoryId = mainCategory.AffectedCategoryId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = mainCategory.LoginUserId,
                        IsDelete = false,
                        NotifyStaffs=mainCategory.NotifyStaffs
                    };

                    mainCategoryList.Add(newMainCategory);
                }

                // Add new records to the context
                if (mainCategoryList.Any())
                {
                    _context.MainCategory.AddRange(mainCategoryList);
                    await _context.SaveChangesAsync();
                }

                return mainCategoryList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(mainCategory.ModuleId, mainCategory.MenuId, "CreateMainCategory - Repository", ex.Message, ex.StackTrace, mainCategory.LoginUserId);
                throw;
            }

        }
        public async Task<object> GetMainCategoryById(int MainCategoryId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var mainCategory = await (from CA in _context.MainCategory
                                          join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                          join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                          from MB in MBgroup.DefaultIfEmpty()
                                          join AF in _context.AffectedCategory on CA.AffectedCategoryId equals AF.AffectedCategoryId into AFgroup
                                          from AF in AFgroup.DefaultIfEmpty()
                                          where CA.MainCategoryId == MainCategoryId && CA.IsDelete == false && F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                          select new
                                          {
                                              CA.MainCategoryId,
                                              CA.AffectedCategoryId,
                                              AF.AffectedCategory,
                                              AF.AffectedCategoryCode,
                                              CA.MainCategory,
                                              CA.FacilityId,
                                              Facility = C.CompanyName + " - " + F.FacilityName,
                                              CA.MainCategoryCode,
                                              CreatedByName = CB.UserName,
                                              CA.CreatedDate,
                                              ModifiedByName = MB.UserName,
                                              CA.ModifiedDate,
                                              CA.IsDelete,
                                              CA.NotifyStaffs
                                          }).FirstOrDefaultAsync();

                if (mainCategory != null)
                {
                    var notifyIds = mainCategory.NotifyStaffs?.Split(",") ?? Array.Empty<string>();

                    var convertedIds = notifyIds.Select(id => long.Parse(id)).ToList(); // Adjust type if needed

                    var resultQuery = await (from AD in _context.UserMaster
                                             join D in _context.DepartmentMaster on AD.DepartmentId equals D.DepartmentId
                                             join DS in _context.DesignationMaster on AD.DesignationId equals DS.DesignationId
                                             join F in _context.Facility on (long)AD.DefaultFacilityId equals F.FacilityId
                                             join C in _context.Company on F.CompanyId equals C.CompanyId
                                             where convertedIds.Contains(AD.UserId) // Filter by the teamMemberIds
                                             select new
                                             {
                                                 AD.UserName,
                                                 Department = D.DepartmentName,
                                                 Designation = DS.DesignationName,
                                                 AD.UserId, // Convert to string if needed
                                                 Facility = C.CompanyName + " - " + F.FacilityName,
                                             }).ToListAsync();

                    var response = new
                    {
                        MainCategory = mainCategory,
                        NotifyStaffList = resultQuery,
                    };

                    return response;
                }
                else
                {
                    var response = new
                    {
                        MainCategory = mainCategory,
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetMainCategoryById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IM_MainCategory> UpdateMainCategory(IM_MainCategory mainCategory)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingCA = await _context.MainCategory.FindAsync(mainCategory.MainCategoryId);

            if (existingCA == null)
            {
                return null; // MainCategory not found
            }

            var oldcadata = existingCA.Clone();  //Cloning original for comparison

            // Update the values from the provided Affected Category object
            _context.Entry(existingCA).CurrentValues.SetValues(mainCategory);

            // Set metadata for tracking
            existingCA.IsDelete = false;
            existingCA.CreatedDate = oldcadata.CreatedDate;
            existingCA.CreatedBy = oldcadata.CreatedBy;
            existingCA.ModifiedBy = mainCategory.LoginUserId;
            existingCA.ModifiedDate = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return existingCA;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync();
                await _errorLogService.LogErrorAsync(mainCategory.ModuleId, mainCategory.MenuId, "UpdateMainCategory - Repository", ex.Message, ex.StackTrace, mainCategory.LoginUserId);
                throw;
            }
        }
        public async Task<IM_MainCategory> DeleteMainCategory(int MainCategoryId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.MainCategory
                .FirstOrDefaultAsync(u => u.MainCategoryId == MainCategoryId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteMainCategory - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> GetQueryExecution(MainCategoryParams mainCategoryParams)
        {
            try
            {
                var query = _context.MainCategory.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IM_MainCategory, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(mainCategoryParams.FacilityIds))
                {
                    var facilityIds = mainCategoryParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == mainCategoryParams.HeaderFacilityId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from CA in query
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  join AF in _context.AffectedCategory on CA.AffectedCategoryId equals AF.AffectedCategoryId into AFgroup
                                  from AF in AFgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CA.IsDelete == false
                                  select new IM_MainCategory
                                  {
                                      MainCategoryId = CA.MainCategoryId,
                                      AffectedCategoryId = CA.AffectedCategoryId,
                                      AffectedCategory = AF.AffectedCategory,
                                      AffectedCategoryCode = AF.AffectedCategoryCode,
                                      MainCategory = CA.MainCategory,
                                      FacilityId = CA.FacilityId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      MainCategoryCode = CA.MainCategoryCode,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      NotifyStaffs = CA.NotifyStaffs
                                  };

                var resultList = await resultQuery.ToListAsync();

                // Post-query processing: Handle Notify Id split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    var notifyStaffs = r.NotifyStaffs?.Split(',').Where(x => x != "" && x != null)
                                                      .Select(long.Parse)
                                                      .ToList() ?? new List<long>();

                    // Fetch Notify Staff based on IDs
                    var notifyStaffNames = _context.UserMaster
                                                        .Where(SD => notifyStaffs.Contains(SD.UserId))
                                                        .Select(SD => SD.UserName)
                                                        .ToList();

                    return new
                    {
                        r.MainCategoryId,
                        r.AffectedCategoryId,
                        r.AffectedCategory,
                        r.AffectedCategoryCode,
                        r.MainCategory,
                        r.FacilityId,
                        r.Facility,
                        r.MainCategoryCode,
                        AddedEditedBy = r.ModifiedByName ?? r.CreatedByName,
                        AddedEditedDate = r.ModifiedDate ?? r.CreatedDate,
                        r.IsDelete,
                        r.NotifyStaffs,
                        // Concatenate notify staff name into a single string
                        NotifyStaffsName = string.Join(",", notifyStaffNames),
                    };
                }).OrderByDescending(x => x.AddedEditedDate).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategoryParams.ModuleId, mainCategoryParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, mainCategoryParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> DownloadData(MainCategoryParams mainCategoryParams)
        {
            try
            {
                var queryResult = await GetQueryExecution(mainCategoryParams);

                var resultList = queryResult.ToList();

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var processedResults = resultList.Select(r => new
                {
                    // Select only the needed columns from the queryResult
                    ((dynamic)r).AffectedCategory,
                    ((dynamic)r).AffectedCategoryCode,
                    ((dynamic)r).MainCategory,
                    ((dynamic)r).Facility,
                    ((dynamic)r).MainCategoryCode,
                    ((dynamic)r).AddedEditedBy,
                    ((dynamic)r).AddedEditedDate,
                    ((dynamic)r).NotifyStaffsName,
                }).OrderByDescending(x => x.AddedEditedDate)
                .Cast<object>()
                .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategoryParams.ModuleId, mainCategoryParams.MenuId, "DownloadData - Repository", ex.Message, ex.StackTrace, mainCategoryParams.LoginUserId);
                throw;
            }
        }
    }
}
