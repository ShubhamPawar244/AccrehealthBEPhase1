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

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentDetailRepo : IIncidentDetailRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public IncidentDetailRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<object>> GetPageLoadIncidentDetail(int ModuleId, int MenuId, long LoginUserId, long SubCategoryId)
        {
            try
            {

                var incidentDetail = await _context.IncidentDetail
                    .Where(x => x.SubCategoryId == SubCategoryId && x.IsDelete == false).OrderBy(x => x.IncidentDetail)
                 .Select(x => new
                 {
                     x.IncidentDetailId,
                     x.IncidentDetail,
                     x.IncidentDetailCode,
                     x.SubCategoryId
                 }).Cast<object>().ToListAsync();


                return incidentDetail;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetPageLoadIncidentDetail", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<object>> GetAllIncidentDetail(IncidentDetailParams incidentDetailParams)
        {
            try
            {
                var queryResult = await GetQueryExecution(incidentDetailParams);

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
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentDetailParams.PageSize);

                var paginatedRecords = queryResult
                     .Skip((incidentDetailParams.PageIndex - 1) * incidentDetailParams.PageSize)
                     .Take(incidentDetailParams.PageSize)
                     .Select(r => new
                     {
                         // Select only the needed columns from the queryResult
                         ((dynamic)r).IncidentDetailId,
                         ((dynamic)r).MainCategoryId,
                         ((dynamic)r).MainCategory,
                         ((dynamic)r).MainCategoryCode,
                         ((dynamic)r).SubCategoryId,
                         ((dynamic)r).SubCategory,
                         ((dynamic)r).SubCategoryCode,
                         ((dynamic)r).AffectedCategoryId,
                         ((dynamic)r).AffectedCategory,
                         ((dynamic)r).AffectedCategoryCode,
                         ((dynamic)r).IncidentDetail,
                         ((dynamic)r).FacilityId,
                         ((dynamic)r).Facility,
                         ((dynamic)r).IncidentDetailCode,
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
                await _errorLogService.LogErrorAsync(incidentDetailParams.ModuleId, incidentDetailParams.MenuId, "GetAllIncidentDetail", ex.Message, ex.StackTrace, incidentDetailParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_IncidentDetail>> CreateIncidentDetail(IM_IncidentDetail incidentDetail)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentDetail.FacilityIds))
                {
                    throw new InvalidOperationException("FacilityIds cannot be null or empty");
                }

                var facilityIds = incidentDetail.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new InvalidOperationException("FacilityIds must contain at least one valid Facility");
                }


                var incidentDetailList = new List<IM_IncidentDetail>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.IncidentDetail
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.SubCategoryId == incidentDetail.SubCategoryId
                                    && x.IncidentDetail == incidentDetail.IncidentDetail)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }

                    var newIncidentDetail = new IM_IncidentDetail
                    {

                        IncidentDetail = incidentDetail.IncidentDetail,
                        FacilityId = facilityId,
                        IncidentDetailCode = incidentDetail.IncidentDetailCode,
                        SubCategoryId = incidentDetail.SubCategoryId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = incidentDetail.LoginUserId,
                        IsDelete = false,
                        NotifyStaffs = incidentDetail.NotifyStaffs
                    };

                    incidentDetailList.Add(newIncidentDetail);
                }

                // Add new records to the context
                if (incidentDetailList.Any())
                {
                    _context.IncidentDetail.AddRange(incidentDetailList);
                    await _context.SaveChangesAsync();
                }

                return incidentDetailList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetail.ModuleId, incidentDetail.MenuId, "CreateIncidentDetail - Repository", ex.Message, ex.StackTrace, incidentDetail.LoginUserId);
                throw;
            }

        }
        public async Task<object> GetIncidentDetailById(int IncidentDetailId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var incidentDetail = await (from CA in _context.IncidentDetail
                                            join SC in _context.IncidentSubCategory on CA.SubCategoryId equals SC.SubCategoryId
                                            join MC in _context.MainCategory on SC.MainCategoryId equals MC.MainCategoryId
                                            join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                            join C in _context.Company on F.CompanyId equals C.CompanyId
                                            join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                            join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                            from MB in MBgroup.DefaultIfEmpty()
                                            join AF in _context.AffectedCategory on MC.AffectedCategoryId equals AF.AffectedCategoryId into AFgroup
                                            from AF in AFgroup.DefaultIfEmpty()
                                            where CA.IncidentDetailId == IncidentDetailId && CA.IsDelete == false && F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                            select new
                                            {
                                                CA.IncidentDetailId,
                                                MC.MainCategoryId,
                                                MC.MainCategory,
                                                MC.MainCategoryCode,
                                                CA.SubCategoryId,
                                                SC.SubCategory,
                                                SC.SubCategoryCode,
                                                AF.AffectedCategoryId,
                                                AF.AffectedCategory,
                                                AF.AffectedCategoryCode,
                                                CA.IncidentDetail,
                                                CA.FacilityId,
                                                Facility = C.CompanyName + " - " + F.FacilityName,
                                                CA.IncidentDetailCode,
                                                CreatedByName = CB.UserName,
                                                CA.CreatedDate,
                                                ModifiedByName = MB.UserName,
                                                CA.ModifiedDate,
                                                CA.IsDelete,
                                                CA.NotifyStaffs
                                            }).FirstOrDefaultAsync();

                if (incidentDetail != null)
                {
                    var notifyIds = incidentDetail.NotifyStaffs?.Split(",") ?? Array.Empty<string>();

                    var convertedIds = notifyIds.Select(id => long.Parse(id)).ToList(); // Adjust type if needed

                    var resultQuery = await (from AD in _context.UserMaster
                                             join D in _context.DepartmentMaster on AD.DepartmentId equals D.DepartmentId
                                             join DS in _context.DesignationMaster on AD.DesignationId equals DS.DesignationId
                                             join F in _context.Facility on (long)AD.DefaultFacilityId equals F.FacilityId
                                             join C in _context.Company on F.CompanyId equals C.CompanyId
                                             where convertedIds.Contains(AD.UserId)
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
                        IncidentDetail = incidentDetail,
                        NotifyStaffList = resultQuery,
                    };

                    return response;
                }
                else
                {
                    var response = new
                    {
                        IncidentDetail = incidentDetail,
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetIncidentDetailById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IM_IncidentDetail> UpdateIncidentDetail(IM_IncidentDetail incidentDetail)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingCA = await _context.IncidentDetail.FindAsync(incidentDetail.IncidentDetailId);

            if (existingCA == null)
            {
                return null; // IncidentDetail not found
            }

            var oldcadata = existingCA.Clone();  //Cloning original for comparison

            // Update the values from the provided Affected Category object
            _context.Entry(existingCA).CurrentValues.SetValues(incidentDetail);

            // Set metadata for tracking
            existingCA.IsDelete = false;
            existingCA.CreatedDate = oldcadata.CreatedDate;
            existingCA.CreatedBy = oldcadata.CreatedBy;
            existingCA.ModifiedBy = incidentDetail.LoginUserId;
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
                await _errorLogService.LogErrorAsync(incidentDetail.ModuleId, incidentDetail.MenuId, "UpdateIncidentDetail - Repository", ex.Message, ex.StackTrace, incidentDetail.LoginUserId);
                throw;
            }
        }
        public async Task<IM_IncidentDetail> DeleteIncidentDetail(int IncidentDetailId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.IncidentDetail
                .FirstOrDefaultAsync(u => u.IncidentDetailId == IncidentDetailId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteIncidentDetail - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> GetQueryExecution(IncidentDetailParams incidentDetailParams)
        {
            try
            {
                var query = _context.IncidentDetail.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IM_IncidentDetail, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(incidentDetailParams.FacilityIds))
                {
                    var facilityIds = incidentDetailParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == incidentDetailParams.HeaderFacilityId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from CA in query
                                  join SC in _context.IncidentSubCategory on CA.SubCategoryId equals SC.SubCategoryId
                                  join MC in _context.MainCategory on SC.MainCategoryId equals MC.MainCategoryId
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  join AF in _context.AffectedCategory on MC.AffectedCategoryId equals AF.AffectedCategoryId into AFgroup
                                  from AF in AFgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CA.IsDelete == false
                                  select new IM_IncidentDetail
                                  {
                                      IncidentDetailId = CA.IncidentDetailId,
                                      AffectedCategoryId = MC.AffectedCategoryId,
                                      AffectedCategory = AF.AffectedCategory,
                                      AffectedCategoryCode = AF.AffectedCategoryCode,
                                      IncidentDetail = CA.IncidentDetail,
                                      FacilityId = CA.FacilityId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      IncidentDetailCode = CA.IncidentDetailCode,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      NotifyStaffs = CA.NotifyStaffs,
                                      MainCategoryId = SC.MainCategoryId,
                                      MainCategory = MC.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategoryId = CA.SubCategoryId,
                                      SubCategory = SC.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode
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
                        r.IncidentDetailId,
                        r.MainCategoryId,
                        r.MainCategory,
                        r.MainCategoryCode,
                        r.SubCategoryId,
                        r.SubCategory,
                        r.SubCategoryCode,
                        r.AffectedCategoryId,
                        r.AffectedCategory,
                        r.AffectedCategoryCode,
                        r.IncidentDetail,
                        r.FacilityId,
                        r.Facility,
                        r.IncidentDetailCode,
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
                await _errorLogService.LogErrorAsync(incidentDetailParams.ModuleId, incidentDetailParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, incidentDetailParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> DownloadData(IncidentDetailParams incidentDetailParams)
        {
            try
            {
                var queryResult = await GetQueryExecution(incidentDetailParams);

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
                    ((dynamic)r).IncidentDetail,
                    ((dynamic)r).IncidentDetailCode,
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
                await _errorLogService.LogErrorAsync(incidentDetailParams.ModuleId, incidentDetailParams.MenuId, "DownloadData - Repository", ex.Message, ex.StackTrace, incidentDetailParams.LoginUserId);
                throw;
            }
        }
    }
}
