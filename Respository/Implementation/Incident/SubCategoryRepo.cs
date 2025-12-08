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

namespace WebAPI.Respository.Implementation.Incident
{
    public class SubCategoryRepo : ISubCategoryRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public SubCategoryRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<object>> GetPageLoadSubCategory(int ModuleId, int MenuId, long LoginUserId, long MainCategoryId)
        {
            try
            {
                var subCategory = await _context.IncidentSubCategory
                    .Where(x => x.MainCategoryId == MainCategoryId && x.IsDelete == false).OrderBy(x => x.SubCategory)
                 .Select(x => new
                 {
                     x.MainCategoryId,
                     x.SubCategory,
                     x.SubCategoryCode,
                     x.SubCategoryId
                 }).Cast<object>().ToListAsync();


                return subCategory;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetPageLoadSubCategory", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<object>> GetAllSubCategory(SubCategoryParams subCategoryParams)
        {
            try
            {
                var queryResult = await GetQueryExecution(subCategoryParams);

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
                var totalPages = (int)Math.Ceiling(totalRecords / (double)subCategoryParams.PageSize);

                var paginatedRecords = queryResult
                     .Skip((subCategoryParams.PageIndex - 1) * subCategoryParams.PageSize)
                     .Take(subCategoryParams.PageSize)
                     .Select(r => new
                     {
                         // Select only the needed columns from the queryResult
                         ((dynamic)r).SubCategoryId,
                         ((dynamic)r).MainCategoryId,
                         ((dynamic)r).MainCategory,
                         ((dynamic)r).MainCategoryCode,
                         ((dynamic)r).AffectedCategoryId,
                         ((dynamic)r).AffectedCategory,
                         ((dynamic)r).AffectedCategoryCode,
                         ((dynamic)r).SubCategory,
                         ((dynamic)r).FacilityId,
                         ((dynamic)r).Facility,
                         ((dynamic)r).SubCategoryCode,
                         ((dynamic)r).Added_EditedBy,
                         ((dynamic)r).Added_EditedDate,
                         ((dynamic)r).NotifyStaffs,
                         ((dynamic)r).NotifyStaffs_Name,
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
                await _errorLogService.LogErrorAsync(subCategoryParams.ModuleId, subCategoryParams.MenuId, "GetAllSubCategory", ex.Message, ex.StackTrace, subCategoryParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_IncidentSubCategory>> CreateSubCategory(IM_IncidentSubCategory subCategory)
        {
            try
            {
                if (string.IsNullOrEmpty(subCategory.FacilityIds))
                {
                    throw new InvalidOperationException("FacilityIds cannot be null or empty");
                }

                var facilityIds = subCategory.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new InvalidOperationException("FacilityIds must contain at least one valid Facility");
                }


                var subCategoryList = new List<IM_IncidentSubCategory>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.IncidentSubCategory
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.MainCategoryId == subCategory.MainCategoryId
                                    && x.SubCategory == subCategory.SubCategory)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }

                    var newSubCategory = new IM_IncidentSubCategory
                    {

                        SubCategory = subCategory.SubCategory,
                        FacilityId = facilityId,
                        SubCategoryCode = subCategory.SubCategoryCode,
                        MainCategoryId = subCategory.MainCategoryId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = subCategory.LoginUserId,
                        IsDelete = false,
                        NotifyStaffs = subCategory.NotifyStaffs
                    };

                    subCategoryList.Add(newSubCategory);
                }

                // Add new records to the context
                if (subCategoryList.Any())
                {
                    _context.IncidentSubCategory.AddRange(subCategoryList);
                    await _context.SaveChangesAsync();
                }

                return subCategoryList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(subCategory.ModuleId, subCategory.MenuId, "CreateSubCategory - Repository", ex.Message, ex.StackTrace, subCategory.LoginUserId);
                throw;
            }

        }
        public async Task<object> GetSubCategoryById(int SubCategoryId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var subCategory = await (from CA in _context.IncidentSubCategory
                                          join MC in _context.MainCategory on CA.MainCategoryId equals MC.MainCategoryId
                                          join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                          join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                          from MB in MBgroup.DefaultIfEmpty()
                                          join AF in _context.AffectedCategory on MC.AffectedCategoryId equals AF.AffectedCategoryId into AFgroup
                                          from AF in AFgroup.DefaultIfEmpty()
                                          where CA.SubCategoryId == SubCategoryId && CA.IsDelete == false && F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                          select new
                                          {
                                              CA.SubCategoryId,
                                              MC.MainCategoryId,
                                              MC.MainCategory,
                                              MC.MainCategoryCode,
                                              AF.AffectedCategoryId,
                                              AF.AffectedCategory,
                                              AF.AffectedCategoryCode,
                                              CA.SubCategory,
                                              CA.FacilityId,
                                              Facility = C.CompanyName + " - " + F.FacilityName,
                                              CA.SubCategoryCode,
                                              CreatedByName = CB.UserName,
                                              CA.CreatedDate,
                                              ModifiedByName = MB.UserName,
                                              CA.ModifiedDate,
                                              CA.IsDelete,
                                              CA.NotifyStaffs
                                          }).FirstOrDefaultAsync();

                if (subCategory != null)
                {
                    var notifyIds = subCategory.NotifyStaffs?.Split(",") ?? Array.Empty<string>();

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
                        SubCategory = subCategory,
                        NotifyStaffList = resultQuery,
                    };

                    return response;
                }
                else
                {
                    var response = new
                    {
                        SubCategory = subCategory,
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetSubCategoryById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IM_IncidentSubCategory> UpdateSubCategory(IM_IncidentSubCategory subCategory)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingCA = await _context.IncidentSubCategory.FindAsync(subCategory.SubCategoryId);

            if (existingCA == null)
            {
                return null; // SubCategory not found
            }

            var oldcadata = existingCA.Clone();  //Cloning original for comparison

            // Update the values from the provided Affected Category object
            _context.Entry(existingCA).CurrentValues.SetValues(subCategory);

            // Set metadata for tracking
            existingCA.IsDelete = false;
            existingCA.CreatedDate = oldcadata.CreatedDate;
            existingCA.CreatedBy = oldcadata.CreatedBy;
            existingCA.ModifiedBy = subCategory.LoginUserId;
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
                await _errorLogService.LogErrorAsync(subCategory.ModuleId, subCategory.MenuId, "UpdateSubCategory - Repository", ex.Message, ex.StackTrace, subCategory.LoginUserId);
                throw;
            }
        }
        public async Task<IM_IncidentSubCategory> DeleteSubCategory(int SubCategoryId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.IncidentSubCategory
                .FirstOrDefaultAsync(u => u.SubCategoryId == SubCategoryId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteSubCategory - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> GetQueryExecution(SubCategoryParams subCategoryParams)
        {
            try
            {
                var query = _context.IncidentSubCategory.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IM_IncidentSubCategory, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(subCategoryParams.FacilityIds))
                {
                    var facilityIds = subCategoryParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == subCategoryParams.HeaderFacilityId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from CA in query
                                  join MC in _context.MainCategory on CA.MainCategoryId equals MC.MainCategoryId
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  join AF in _context.AffectedCategory on MC.AffectedCategoryId equals AF.AffectedCategoryId into AFgroup
                                  from AF in AFgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CA.IsDelete == false
                                  select new IM_IncidentSubCategory
                                  {
                                      SubCategoryId = CA.SubCategoryId,
                                      AffectedCategoryId = MC.AffectedCategoryId,
                                      AffectedCategory = AF.AffectedCategory,
                                      AffectedCategoryCode = AF.AffectedCategoryCode,
                                      SubCategory = CA.SubCategory,
                                      FacilityId = CA.FacilityId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      SubCategoryCode = CA.SubCategoryCode,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      NotifyStaffs = CA.NotifyStaffs,
                                      MainCategoryId = CA.MainCategoryId,
                                      MainCategory = MC.MainCategory,
                                      MainCategoryCode=MC.MainCategoryCode,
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
                        r.SubCategoryId,
                        r.MainCategoryId,
                        r.MainCategory,
                        r.MainCategoryCode,
                        r.AffectedCategoryId,
                        r.AffectedCategory,
                        r.AffectedCategoryCode,
                        r.SubCategory,
                        r.FacilityId,
                        r.Facility,
                        r.SubCategoryCode,
                        Added_EditedBy = r.ModifiedByName ?? r.CreatedByName,
                        Added_EditedDate = r.ModifiedDate ?? r.CreatedDate,
                        r.IsDelete,
                        r.NotifyStaffs,
                        // Concatenate notify staff name into a single string
                        NotifyStaffs_Name = string.Join(",", notifyStaffNames),
                    };
                }).OrderByDescending(x => x.Added_EditedDate).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategoryParams.ModuleId, subCategoryParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, subCategoryParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> DownloadData(SubCategoryParams subCategoryParams)
        {
            try
            {
                var queryResult = await GetQueryExecution(subCategoryParams);

                var resultList = queryResult.ToList();

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var processedResults = resultList.Select(r => new
                {
                    // Select only the needed columns from the queryResult
                    ((dynamic)r).Facility,
                    ((dynamic)r).AffectedCategory,
                    ((dynamic)r).AffectedCategoryCode,
                    ((dynamic)r).MainCategory,
                    ((dynamic)r).MainCategoryCode,
                    ((dynamic)r).SubCategory,
                    ((dynamic)r).SubCategoryCode,
                    ((dynamic)r).Added_EditedBy,
                    ((dynamic)r).Added_EditedDate,
                    ((dynamic)r).NotifyStaffs_Name,
                })
                .Cast<object>()
                .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategoryParams.ModuleId, subCategoryParams.MenuId, "DownloadData - Repository", ex.Message, ex.StackTrace, subCategoryParams.LoginUserId);
                throw;
            }
        }
    }
}
