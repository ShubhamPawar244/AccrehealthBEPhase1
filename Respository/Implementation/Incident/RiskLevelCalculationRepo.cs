using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Models.Incident;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Respository.Implementation.Incident
{
    public class RiskLevelCalculationRepo : IRiskLevelCalculationRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        public RiskLevelCalculationRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }
        #region Category Affected
        public async Task<PaginatedResponse<IM_CategoryAffected>> GetAllCategoryAffected(CategoryAffectedParams categoryAffectedParams)
        {
            try
            {
                var query = _context.CategoryAffected.AsQueryable();

                var filters = new List<Expression<Func<IM_CategoryAffected, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==riskLevelCalculationParams.HeaderFacility
                };

                //if (!string.IsNullOrEmpty(categoryAffectedParams.FacilityId))
                //{
                //    var facilityIds = categoryAffectedParams.FacilityId
                //                        .Split(',')
                //                        .Select(id => int.Parse(id.Trim()))
                //                        .ToList();

                //    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                //}
                //else
                //{
                //    filters.Add(c => c.FacilityId == categoryAffectedParams.HeaderFacility);
                //}
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
                //var Catafftected = await _context.CategoryAffected.Where(c => c.IsDelete == false).ToListAsync();

                var resultQuery = from CA in query
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where
                                  //F.IsDelete == false && F.IsActive==true && C.IsDelete==false && C.IsActive==true
                                  CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby CA.CreatedDate descending
                                  select new IM_CategoryAffected
                                  {
                                      CategoryAffectedId = CA.CategoryAffectedId,
                                      CategoryAffected = CA.CategoryAffected,
                                      OrderSequence = CA.OrderSequence,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_CategoryAffected>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_CategoryAffected>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)categoryAffectedParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((categoryAffectedParams.PageIndex - 1) * categoryAffectedParams.PageSize)
                    .Take(categoryAffectedParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IM_CategoryAffected>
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
                await _errorLogService.LogErrorAsync(categoryAffectedParams.ModuleId, categoryAffectedParams.MenuId, "GetAllCategoryAffected", ex.Message, ex.StackTrace, categoryAffectedParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_CategoryAffected>> CreateCategoryAffected(IM_CategoryAffected categoryAffected)
        {
            try
            {
                //if (string.IsNullOrEmpty(categoryAffected.FacilityIds))
                //{
                //    throw new Exception("FacilityNull");
                //}

                //var facilityIds = categoryAffected.FacilityIds.Split(',')
                //                   .Select(id => id.Trim())
                //                   .Where(id => long.TryParse(id, out _))
                //                   .Select(long.Parse)
                //                   .ToList();

                //if (!facilityIds.Any())
                //{
                //    throw new Exception("FacilityInvalid");
                //}


                var categoryAffectedList = new List<IM_CategoryAffected>();

                //foreach (var facilityId in facilityIds)
                //{
                // Check if the record already exists for the given facility
                var existingRecord = await _context.CategoryAffected
                    .Where(x => x.IsDelete == false
                                //&& x.FacilityId == facilityId
                                && x.CategoryAffected == categoryAffected.CategoryAffected)
                    .FirstOrDefaultAsync();

                if (existingRecord != null)
                {
                    // Skip adding if record exists
                    throw new Exception("Exist");
                }
                var maxOrderSequence = await _context.CategoryAffected
                                       .Where(x => x.IsDelete == false)
                                       .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                var newCategoryAffected = new IM_CategoryAffected
                {

                    CategoryAffected = categoryAffected.CategoryAffected,
                    OrderSequence = maxOrderSequence + 1,
                    CreatedDate = DateTime.Now,
                    CreatedBy = categoryAffected.LoginUserId,
                    IsDelete = false
                };

                categoryAffectedList.Add(newCategoryAffected);
                //}

                // Add new records to the context
                if (categoryAffectedList.Any())
                {
                    _context.CategoryAffected.AddRange(categoryAffectedList);
                    await _context.SaveChangesAsync();
                }

                return categoryAffectedList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "CreateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }

        }
        public async Task<object> GetCategoryAffectedById(int CategoryAffectedId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var CategoryAffected = await (from CA in _context.CategoryAffected
                                              join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                              join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                              from MB in MBgroup.DefaultIfEmpty()
                                              where CA.CategoryAffectedId == CategoryAffectedId && CA.IsDelete == false
                                              //&& F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                              select new
                                              {
                                                  CA.CategoryAffectedId,
                                                  CA.CategoryAffected,
                                                  CA.OrderSequence,
                                                  CreatedByName = CB.UserName,
                                                  CA.CreatedDate,
                                                  ModifiedByName = MB.UserName,
                                                  CA.ModifiedDate,
                                                  CA.IsDelete,
                                              }).FirstOrDefaultAsync();


                return CategoryAffected;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetCategoryAffectedById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IM_CategoryAffected> UpdateCategoryAffected(IM_CategoryAffected categoryAffected)
        {
            var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);

            if (existingCA == null)
            {
                return null; // CategoryAffected not found
            }

            var existingRecord = await _context.CategoryAffected
                        .Where(x => x.IsDelete == false
                                    //&& x.FacilityId == categoryAffected.FacilityId
                                    && x.CategoryAffected == categoryAffected.CategoryAffected
                                    && x.CategoryAffectedId != categoryAffected.CategoryAffectedId)
                        .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("Exist");
            }

            var oldcadata = existingCA.Clone();  //Cloning original for comparison

            // Update the values from the provided categoryAffected object
            _context.Entry(existingCA).CurrentValues.SetValues(categoryAffected);

            // Set metadata for tracking
            existingCA.IsDelete = existingCA.IsDelete;
            existingCA.CreatedDate = oldcadata.CreatedDate;
            existingCA.CreatedBy = oldcadata.CreatedBy;
            existingCA.ModifiedBy = categoryAffected.LoginUserId;
            existingCA.OrderSequence = oldcadata.OrderSequence;
            existingCA.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existingCA;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        public async Task<IM_CategoryAffected> DeleteCategoryAffected(int CategoryAffectedId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.CategoryAffected
                .FirstOrDefaultAsync(u => u.CategoryAffectedId == CategoryAffectedId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteCategoryAffected - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_CategoryAffected>> ReorderCategoryAffected(List<IM_CategoryAffected> categoryAffectedList)
        {
            try
            {
                foreach (var categoryAffected in categoryAffectedList)
                {
                    var existingCA = await _context.CategoryAffected.FindAsync(categoryAffected.CategoryAffectedId);

                    if (existingCA != null)
                    {
                        existingCA.OrderSequence = categoryAffected.OrderSequence;
                        existingCA.ModifiedBy = categoryAffected.LoginUserId;
                        existingCA.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return categoryAffectedList;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Consequence Level
        public async Task<PaginatedResponse<IM_ConsequenceLevel>> GetAllConsequenceLevel(ConsequenceLevelParams riskLevelCalculationParams)
        {
            try
            {
                var query = _context.ConsequenceLevel.AsQueryable();

                var filters = new List<Expression<Func<IM_ConsequenceLevel, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==riskLevelCalculationParams.HeaderFacility
                };
                //if (!string.IsNullOrEmpty(riskLevelCalculationParams.FacilityId))
                //{
                //    var facilityIds = riskLevelCalculationParams.FacilityId
                //                        .Split(',')
                //                        .Select(id => int.Parse(id.Trim()))
                //                        .ToList();

                //    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                //}
                //else
                //{
                //    filters.Add(c => c.FacilityId == riskLevelCalculationParams.HeaderFacility);
                //}
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
                //var Catafftected = await _context.CategoryAffected.Where(c => c.IsDelete == false).ToListAsync();

                var resultQuery = from CA in query
                                      //join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                      //join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where
                                  //F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby CA.Score descending
                                  select new IM_ConsequenceLevel
                                  {
                                      ConsequenceLevelId = CA.ConsequenceLevelId,
                                      ConsequenceLevel = CA.ConsequenceLevel,
                                      Score = CA.Score,
                                      //FacilityId = CA.FacilityId,
                                      //Facility = C.CompanyName + " - " + F.FacilityName,
                                      OrderSequence = CA.OrderSequence,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_ConsequenceLevel>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_ConsequenceLevel>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)riskLevelCalculationParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((riskLevelCalculationParams.PageIndex - 1) * riskLevelCalculationParams.PageSize)
                    .Take(riskLevelCalculationParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IM_ConsequenceLevel>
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
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllConcequenceLevel", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_ConsequenceLevel>> CreateConsequenceLevel(IM_ConsequenceLevel consequenceLevel)
        {
            try
            {
                //if (string.IsNullOrEmpty(consequenceLevel.FacilityIds))
                //{
                //    throw new Exception("FacilityNull");
                //}

                //var facilityIds = consequenceLevel.FacilityIds.Split(',')
                //                   .Select(id => id.Trim())
                //                   .Where(id => long.TryParse(id, out _))
                //                   .Select(long.Parse)
                //                   .ToList();

                //if (!facilityIds.Any())
                //{
                //    throw new Exception("FacilityInvalid");
                //}


                var consequenceLevelList = new List<IM_ConsequenceLevel>();

                //foreach (var facilityId in facilityIds)
                //{
                // Check if the record CL already exists for the given facility
                var existingRecord = await _context.ConsequenceLevel
                    .Where(x => x.IsDelete == false
                                //&& x.FacilityId == facilityId
                                && x.ConsequenceLevel == consequenceLevel.ConsequenceLevel).FirstOrDefaultAsync();

                if (existingRecord != null)
                {
                    // Skip adding if record exists
                    throw new Exception("Exist");
                }
                // Check if the record Score already exists for the given facility
                var Score = await _context.ConsequenceLevel
                    .Where(x => x.IsDelete == false
                                //&& x.FacilityId == facilityId
                                && x.Score == consequenceLevel.Score)
                    .FirstOrDefaultAsync();

                if (Score != null)
                {
                    // Skip adding if record exists
                    throw new Exception("ScoreExist");
                }
                var maxOrderSequence = await _context.ConsequenceLevel
                                       .Where(x => x.IsDelete == false)
                                       .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                var newConsequenceLevel = new IM_ConsequenceLevel
                {

                    ConsequenceLevel = consequenceLevel.ConsequenceLevel,
                    Score = consequenceLevel.Score,
                    //FacilityId = facilityId,
                    OrderSequence = maxOrderSequence + 1,
                    CreatedDate = DateTime.Now,
                    CreatedBy = consequenceLevel.LoginUserId,
                    IsDelete = false
                };

                consequenceLevelList.Add(newConsequenceLevel);
                //}

                // Add new records to the context
                if (consequenceLevelList.Any())
                {
                    _context.ConsequenceLevel.AddRange(consequenceLevelList);
                    await _context.SaveChangesAsync();
                }

                return consequenceLevelList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(consequenceLevel.ModuleId, consequenceLevel.MenuId, "CreateConsequenceLevel - Repository", ex.Message, ex.StackTrace, consequenceLevel.LoginUserId);
                throw;
            }

        }
        public async Task<object> GetConsequenceLevelById(int ConsequenceLevelId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var ConsequenceLevel = await (from CA in _context.ConsequenceLevel
                                                  //join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                                  //join C in _context.Company on F.CompanyId equals C.CompanyId
                                              join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                              join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                              from MB in MBgroup.DefaultIfEmpty()
                                              where CA.ConsequenceLevelId == ConsequenceLevelId && CA.IsDelete == false
                                              //&& F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                              select new
                                              {
                                                  CA.ConsequenceLevelId,
                                                  CA.ConsequenceLevel,
                                                  CA.Score,
                                                  //CA.FacilityId,
                                                  //Facility = C.CompanyName + " - " + F.FacilityName,
                                                  CA.OrderSequence,
                                                  CreatedByName = CB.UserName,
                                                  CA.CreatedDate,
                                                  ModifiedByName = MB.UserName,
                                                  CA.ModifiedDate,
                                                  CA.IsDelete,
                                              }).FirstOrDefaultAsync();


                return ConsequenceLevel;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetConsequenceLevelId", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IM_ConsequenceLevel> UpdateConsequenceLevel(IM_ConsequenceLevel consequenceLevel)
        {
            var existing = await _context.ConsequenceLevel.FindAsync(consequenceLevel.ConsequenceLevelId);

            if (existing == null)
            {
                return null; // Consequence Level not found
            }
            var existingRecord = await _context.ConsequenceLevel
                       .Where(x => x.IsDelete == false
                                   //&& x.FacilityId == categoryAffected.FacilityId
                                   && x.ConsequenceLevel == consequenceLevel.ConsequenceLevel
                                   && x.ConsequenceLevelId != consequenceLevel.ConsequenceLevelId)
                       .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("Exist");
            }
            var duplicateScore = await _context.ConsequenceLevel
                       .Where(x => x.IsDelete == false
                                   //&& x.FacilityId == categoryAffected.FacilityId
                                   && x.Score == consequenceLevel.Score
                                   && x.ConsequenceLevelId != consequenceLevel.ConsequenceLevelId)
                       .FirstOrDefaultAsync();

            if (duplicateScore != null)
            {
                // if record exists
                throw new Exception("ScoreExist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            // Update the values from the provided consequence level object
            _context.Entry(existing).CurrentValues.SetValues(consequenceLevel);

            // Set metadata for tracking
            existing.IsDelete = existing.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = consequenceLevel.LoginUserId;
            existing.OrderSequence = olddata.OrderSequence;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(consequenceLevel.ModuleId, consequenceLevel.MenuId, "UpdateConsequenceLevel - Repository", ex.Message, ex.StackTrace, consequenceLevel.LoginUserId);
                throw;
            }
        }
        public async Task<IM_ConsequenceLevel> DeleteConsequenceLevel(int ConsequenceLevelId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.ConsequenceLevel
                .FirstOrDefaultAsync(u => u.ConsequenceLevelId == ConsequenceLevelId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteConsequenceLevelId - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_ConsequenceLevel>> ReorderConsequenceLevel(List<IM_ConsequenceLevel> consequenceLevels)
        {
            try
            {
                foreach (var consequenceLevel in consequenceLevels)
                {
                    var existingCL = await _context.ConsequenceLevel.FindAsync(consequenceLevel.ConsequenceLevelId);

                    if (existingCL != null)
                    {
                        existingCL.OrderSequence = consequenceLevel.OrderSequence;
                        existingCL.ModifiedBy = consequenceLevel.LoginUserId;
                        existingCL.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return consequenceLevels;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Consequence
        public async Task<PaginatedResponse<IM_Consequence>> GetAllConsequence(ConsequenceParams riskLevelCalculationParams)
        {
            try
            {
                var query = _context.Consequence.AsQueryable();

                var filters = new List<Expression<Func<IM_Consequence, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==riskLevelCalculationParams.HeaderFacility
                };
                //if (!string.IsNullOrEmpty(riskLevelCalculationParams.FacilityId))
                //{
                //    var facilityIds = riskLevelCalculationParams.FacilityId
                //                        .Split(',')
                //                        .Select(id => int.Parse(id.Trim()))
                //                        .ToList();

                //    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                //}
                //else
                //{
                //    filters.Add(c => c.FacilityId == riskLevelCalculationParams.HeaderFacility);
                //}
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
                //var Catafftected = await _context.CategoryAffected.Where(c => c.IsDelete == false).ToListAsync();

                var resultQuery = from CA in query
                                  join CAT in _context.CategoryAffected on CA.CategoryAffectedId equals CAT.CategoryAffectedId
                                  join CL in _context.ConsequenceLevel on CA.ConsequenceLevelId equals CL.ConsequenceLevelId
                                  //join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  //join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where
                                  //F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  CB.IsDelete == false && CB.ActiveStatus == "Active" && CAT.IsDelete == false && CL.IsDelete == false
                                  orderby CA.OrderSequence
                                  select new IM_Consequence
                                  {
                                      ConsequenceId = CA.ConsequenceId,
                                      Consequence = CA.Consequence,
                                      CategoryAffected = CAT.CategoryAffected,
                                      ConsequenceLevel = CL.ConsequenceLevel,
                                      CategoryAffectedId = CA.CategoryAffectedId,
                                      ConsequenceLevelId = CA.ConsequenceLevelId,
                                      //FacilityId = CA.FacilityId,
                                      //Facility = C.CompanyName + " - " + F.FacilityName,
                                      OrderSequence = CA.OrderSequence,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_Consequence>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_Consequence>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)riskLevelCalculationParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((riskLevelCalculationParams.PageIndex - 1) * riskLevelCalculationParams.PageSize)
                    .Take(riskLevelCalculationParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IM_Consequence>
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
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllConsequence", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_Consequence>> CreateConsequence(IM_Consequence consequence)
        {
            try
            {
                //if (string.IsNullOrEmpty(consequence.FacilityIds))
                //{
                //    throw new Exception("FacilityNull");
                //}

                //var facilityIds = consequence.FacilityIds.Split(',')
                //                   .Select(id => id.Trim())
                //                   .Where(id => long.TryParse(id, out _))
                //                   .Select(long.Parse)
                //                   .ToList();

                //if (!facilityIds.Any())
                //{
                //    throw new Exception("FacilityInvalid");
                //}


                var consequenceList = new List<IM_Consequence>();

                //foreach (var facilityId in facilityIds)
                //{
                // Check if the record already exists for the given facility
                var existingRecord = await _context.Consequence
                    .Where(x => x.IsDelete == false
                                // && x.FacilityId == facilityId
                                && x.ConsequenceLevelId == consequence.ConsequenceLevelId
                                && x.CategoryAffectedId == consequence.CategoryAffectedId
                                && x.Consequence == consequence.Consequence).FirstOrDefaultAsync();

                if (existingRecord != null)
                {
                    // Skip adding if record exists
                    throw new Exception("Exist");
                }
                var maxOrderSequence = await _context.Consequence
                                       .Where(x => x.IsDelete == false)
                                       .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                var newConsequence = new IM_Consequence
                {

                    Consequence = consequence.Consequence,
                    CategoryAffectedId = consequence.CategoryAffectedId,
                    ConsequenceLevelId = consequence.ConsequenceLevelId,
                    //FacilityId = facilityId,
                    OrderSequence = maxOrderSequence + 1,
                    CreatedDate = DateTime.Now,
                    CreatedBy = consequence.LoginUserId,
                    IsDelete = false
                };

                consequenceList.Add(newConsequence);
                //}

                // Add new records to the context
                if (consequenceList.Any())
                {
                    _context.Consequence.AddRange(consequenceList);
                    await _context.SaveChangesAsync();
                }

                return consequenceList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(consequence.ModuleId, consequence.MenuId, "CreateConsequence - Repository", ex.Message, ex.StackTrace, consequence.LoginUserId);
                throw;
            }

        }
        public async Task<object> GetConsequenceById(int ConsequenceId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var Consequence = await (from CA in _context.Consequence
                                         join CAT in _context.CategoryAffected on CA.CategoryAffectedId equals CAT.CategoryAffectedId
                                         join CL in _context.ConsequenceLevel on CA.ConsequenceLevelId equals CL.ConsequenceLevelId
                                         //join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                         //join C in _context.Company on F.CompanyId equals C.CompanyId
                                         join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                         join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                         from MB in MBgroup.DefaultIfEmpty()
                                         where CA.ConsequenceId == ConsequenceId && CA.IsDelete == false
                                         //&& F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                         && CAT.IsDelete == false && CL.IsDelete == false
                                         select new
                                         {
                                             CA.ConsequenceId,
                                             CA.Consequence,
                                             CA.CategoryAffectedId,
                                             CAT.CategoryAffected,
                                             CA.ConsequenceLevelId,
                                             CL.ConsequenceLevel,
                                             //CA.FacilityId,
                                             //Facility = C.CompanyName + " - " + F.FacilityName,
                                             CA.OrderSequence,
                                             CreatedByName = CB.UserName,
                                             CA.CreatedDate,
                                             ModifiedByName = MB.UserName,
                                             CA.ModifiedDate,
                                             CA.IsDelete,
                                         }).FirstOrDefaultAsync();


                return Consequence;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetConsequenceId", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IM_Consequence> UpdateConsequence(IM_Consequence consequence)
        {
            var existing = await _context.Consequence.FindAsync(consequence.ConsequenceId);

            if (existing == null)
            {
                return null; // Consequence not found
            }

            var existingRecord = await _context.Consequence
                       .Where(x => x.IsDelete == false
                                   && x.ConsequenceLevelId == consequence.ConsequenceLevelId
                                   && x.Consequence == consequence.Consequence
                                   && x.ConsequenceId != consequence.ConsequenceId)
                       .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("Exist");
            }
            var olddata = existing.Clone();

            _context.Entry(existing).CurrentValues.SetValues(consequence);

            // Set metadata for tracking
            existing.IsDelete = existing.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = consequence.LoginUserId;
            existing.OrderSequence = olddata.OrderSequence;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(consequence.ModuleId, consequence.MenuId, "UpdateConsequence - Repository", ex.Message, ex.StackTrace, consequence.LoginUserId);
                throw;
            }
        }
        public async Task<IM_Consequence> DeleteConsequence(int ConsequenceId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.Consequence
                .FirstOrDefaultAsync(u => u.ConsequenceId == ConsequenceId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteConsequenceId - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_Consequence>> ReorderConsequence(List<IM_Consequence> consequences)
        {
            try
            {
                foreach (var consequence in consequences)
                {
                    var existing = await _context.Consequence.FindAsync(consequence.ConsequenceId);

                    if (existing != null)
                    {
                        existing.OrderSequence = consequence.OrderSequence;
                        existing.ModifiedBy = consequence.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return consequences;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Likelihood
        public async Task<PaginatedResponse<IM_Likelihood>> GetAllLikelihood(LikelihoodParams riskLevelCalculationParams)
        {
            try
            {
                var query = _context.Likelihood.AsQueryable();

                var filters = new List<Expression<Func<IM_Likelihood, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==riskLevelCalculationParams.HeaderFacility
                };
                //if (!string.IsNullOrEmpty(riskLevelCalculationParams.FacilityId))
                //{
                //    var facilityIds = riskLevelCalculationParams.FacilityId
                //                        .Split(',')
                //                        .Select(id => int.Parse(id.Trim()))
                //                        .ToList();

                //    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                //}
                //else
                //{
                //    filters.Add(c => c.FacilityId == riskLevelCalculationParams.HeaderFacility);
                //}
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
                //var Catafftected = await _context.CategoryAffected.Where(c => c.IsDelete == false).ToListAsync();

                var resultQuery = from CA in query
                                      //join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                      //join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where
                                  //F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby CA.Score descending
                                  select new IM_Likelihood
                                  {
                                      LikelihoodId = CA.LikelihoodId,
                                      Likelihood = CA.Likelihood,
                                      LikelihoodDefinition = CA.LikelihoodDefinition,
                                      Score = CA.Score,
                                      //FacilityId = CA.FacilityId,
                                      //Facility = C.CompanyName + " - " + F.FacilityName,
                                      OrderSequence = CA.OrderSequence,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_Likelihood>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_Likelihood>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)riskLevelCalculationParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((riskLevelCalculationParams.PageIndex - 1) * riskLevelCalculationParams.PageSize)
                    .Take(riskLevelCalculationParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IM_Likelihood>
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
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllLikelihood", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_Likelihood>> CreateLikelihood(IM_Likelihood likelihood)
        {
            try
            {
                //if (string.IsNullOrEmpty(likelihood.FacilityIds))
                //{
                //    throw new Exception("FacilityNull");
                //}

                //var facilityIds = likelihood.FacilityIds.Split(',')
                //                   .Select(id => id.Trim())
                //                   .Where(id => long.TryParse(id, out _))
                //                   .Select(long.Parse)
                //                   .ToList();

                //if (!facilityIds.Any())
                //{
                //    throw new Exception("FacilityInvalid");
                //}


                var LikelihoodList = new List<IM_Likelihood>();

                //foreach (var facilityId in facilityIds)
                //{
                // Check if the record already exists for the given facility
                var existingRecord = await _context.Likelihood
                    .Where(x => x.IsDelete == false
                                //&& x.FacilityId == facilityId
                                && x.Likelihood == likelihood.Likelihood)
                    .FirstOrDefaultAsync();

                if (existingRecord != null)
                {
                    // Skip adding if record exists
                    throw new Exception("Exist");
                }
                var Score = await _context.Likelihood
                  .Where(x => x.IsDelete == false
                              //&& x.FacilityId == facilityId
                              && x.Score == likelihood.Score)
                  .FirstOrDefaultAsync();

                if (Score != null)
                {
                    // Skip adding if record exists
                    throw new Exception("ScoreExist");
                }
                var maxOrderSequence = await _context.Likelihood
                                       .Where(x => x.IsDelete == false)
                                       .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                var newLikelihood = new IM_Likelihood
                {

                    Likelihood = likelihood.Likelihood,
                    LikelihoodDefinition = likelihood.LikelihoodDefinition,
                    Score = likelihood.Score,
                    //FacilityId = facilityId,
                    OrderSequence = maxOrderSequence + 1,
                    CreatedDate = DateTime.Now,
                    CreatedBy = likelihood.LoginUserId,
                    IsDelete = false
                };

                LikelihoodList.Add(newLikelihood);
                //}

                // Add new records to the context
                if (LikelihoodList.Any())
                {
                    _context.Likelihood.AddRange(LikelihoodList);
                    await _context.SaveChangesAsync();
                }

                return LikelihoodList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(likelihood.ModuleId, likelihood.MenuId, "CreateLikelihood - Repository", ex.Message, ex.StackTrace, likelihood.LoginUserId);
                throw;
            }

        }
        public async Task<object> GetLikelihoodById(int LikelihoodId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var Likelihood = await (from CA in _context.Likelihood
                                            //join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                            //      join C in _context.Company on F.CompanyId equals C.CompanyId
                                        join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                        join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                        from MB in MBgroup.DefaultIfEmpty()
                                        where CA.LikelihoodId == LikelihoodId && CA.IsDelete == false
                                        //F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                        select new
                                        {
                                            CA.LikelihoodId,
                                            CA.Likelihood,
                                            CA.LikelihoodDefinition,
                                            CA.Score,
                                            //CA.FacilityId,
                                            //Facility = C.CompanyName + " - " + F.FacilityName,
                                            CA.OrderSequence,
                                            CreatedByName = CB.UserName,
                                            CA.CreatedDate,
                                            ModifiedByName = MB.UserName,
                                            CA.ModifiedDate,
                                            CA.IsDelete,
                                        }).FirstOrDefaultAsync();


                return Likelihood;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetLikelihoodId", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IM_Likelihood> UpdateLikelihood(IM_Likelihood likelihood)
        {
            var existing = await _context.Likelihood.FindAsync(likelihood.LikelihoodId);

            if (existing == null)
            {
                return null; // Likelihood not found
            }

            var existingRecord = await _context.Likelihood
                       .Where(x => x.IsDelete == false
                                   && x.Likelihood == likelihood.Likelihood
                                   && x.LikelihoodId != likelihood.LikelihoodId)
                       .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("LHExist");
            }

            var duplicateScore = await _context.Likelihood
                      .Where(x => x.IsDelete == false
                                  && x.Score == likelihood.Score
                                  && x.LikelihoodId != likelihood.LikelihoodId)
                      .FirstOrDefaultAsync();

            if (duplicateScore != null)
            {
                // if record exists
                throw new Exception("ScoreExist");
            }
            var olddata = existing.Clone();  //Cloning original for comparison

            // Update the values from the provided Likelihood object
            _context.Entry(existing).CurrentValues.SetValues(likelihood);

            // Set metadata for tracking
            existing.IsDelete = existing.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = likelihood.LoginUserId;
            existing.OrderSequence = olddata.OrderSequence;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(likelihood.ModuleId, likelihood.MenuId, "UpdateLikelihood - Repository", ex.Message, ex.StackTrace, likelihood.LoginUserId);
                throw;
            }
        }
        public async Task<IM_Likelihood> DeleteLikelihood(int LikelihoodId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.Likelihood
                .FirstOrDefaultAsync(u => u.LikelihoodId == LikelihoodId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteLikelihood - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_Likelihood>> ReorderLikelihood(List<IM_Likelihood> likelihoods)
        {
            try
            {
                foreach (var likelihood in likelihoods)
                {
                    var existing = await _context.Likelihood.FindAsync(likelihood.LikelihoodId);

                    if (existing != null)
                    {
                        existing.OrderSequence = likelihood.OrderSequence;
                        existing.ModifiedBy = likelihood.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return likelihoods;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Incident Risk Level
        public async Task<PaginatedResponse<IM_IncidentRiskLevel>> GetAllIncidentRiskLevel(IncidentRiskLevelParams riskLevelCalculationParams)
        {
            try
            {
                var query = _context.IncidentRiskLevel.AsQueryable();

                var filters = new List<Expression<Func<IM_IncidentRiskLevel, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==riskLevelCalculationParams.HeaderFacility
                };
                //if (!string.IsNullOrEmpty(riskLevelCalculationParams.FacilityId))
                //{
                //    var facilityIds = riskLevelCalculationParams.FacilityId
                //                        .Split(',')
                //                        .Select(id => int.Parse(id.Trim()))
                //                        .ToList();

                //    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                //}
                //else
                //{
                //    filters.Add(c => c.FacilityId == riskLevelCalculationParams.HeaderFacility);
                //}
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
                //var Catafftected = await _context.CategoryAffected.Where(c => c.IsDelete == false).ToListAsync();

                var resultQuery = from CA in query
                                      //join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                      //join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where
                                  //F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby CA.OrderSequence
                                  select new IM_IncidentRiskLevel
                                  {
                                      IncidentRiskLevelId = CA.IncidentRiskLevelId,
                                      IncidentRiskLevel = CA.IncidentRiskLevel,
                                      ActionToBeTaken = CA.ActionToBeTaken,
                                      ScoreRange = CA.GreaterScoreRange + " - " + CA.LesserScoreRange,
                                      GreaterScoreRange = CA.GreaterScoreRange,
                                      LesserScoreRange = CA.LesserScoreRange,
                                      BackgroundColorCode = CA.BackgroundColorCode,
                                      IsRCARequired = CA.IsRCARequired,

                                      //FacilityId = CA.FacilityId,
                                      //Facility = C.CompanyName + " - " + F.FacilityName,
                                      OrderSequence = CA.OrderSequence,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_IncidentRiskLevel>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_IncidentRiskLevel>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)riskLevelCalculationParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((riskLevelCalculationParams.PageIndex - 1) * riskLevelCalculationParams.PageSize)
                    .Take(riskLevelCalculationParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IM_IncidentRiskLevel>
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
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevel", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_IncidentRiskLevel>> CreateIncidentRiskLevel(IM_IncidentRiskLevel incidentRiskLevel)
        {
            try
            {
                //if (string.IsNullOrEmpty(incidentRiskLevel.FacilityIds))
                //{
                //    throw new Exception("FacilityNull");
                //}

                //var facilityIds = incidentRiskLevel.FacilityIds.Split(',')
                //                   .Select(id => id.Trim())
                //                   .Where(id => long.TryParse(id, out _))
                //                   .Select(long.Parse)
                //                   .ToList();

                //if (!facilityIds.Any())
                //{
                //    throw new Exception("FacilityInvalid");
                //}


                var IncidentRiskLevelList = new List<IM_IncidentRiskLevel>();

                //foreach (var facilityId in facilityIds)
                //{
                // Check if the record already exists for the given facility
                var existingRecord = await _context.IncidentRiskLevel
                    .Where(x => x.IsDelete == false
                                //&& x.FacilityId == facilityId
                                && x.IncidentRiskLevel == incidentRiskLevel.IncidentRiskLevel)
                    .FirstOrDefaultAsync();

                if (existingRecord != null)
                {
                    // Skip adding if record exists
                    throw new Exception("Exist");
                }
                var Score = await _context.IncidentRiskLevel
                   .Where(x => x.IsDelete == false
                               //&& x.FacilityId == facilityId
                               && (
                // Check if the input range overlaps with any existing range
                (incidentRiskLevel.GreaterScoreRange >= x.GreaterScoreRange && incidentRiskLevel.GreaterScoreRange <= x.LesserScoreRange) ||
                (incidentRiskLevel.LesserScoreRange >= x.GreaterScoreRange && incidentRiskLevel.LesserScoreRange <= x.LesserScoreRange) ||
                (incidentRiskLevel.GreaterScoreRange <= x.GreaterScoreRange && incidentRiskLevel.LesserScoreRange >= x.LesserScoreRange)
            )).FirstOrDefaultAsync();

                if (Score != null)
                {
                    // Skip adding if record exists
                    throw new Exception("ScoreExist");
                }
                var maxOrderSequence = await _context.IncidentRiskLevel
                                       .Where(x => x.IsDelete == false)
                                       .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                var newIncidentRiskLevel = new IM_IncidentRiskLevel
                {

                    IncidentRiskLevel = incidentRiskLevel.IncidentRiskLevel,
                    ActionToBeTaken = incidentRiskLevel.ActionToBeTaken,
                    GreaterScoreRange = incidentRiskLevel.GreaterScoreRange,
                    LesserScoreRange = incidentRiskLevel.LesserScoreRange,
                    BackgroundColorCode = incidentRiskLevel.BackgroundColorCode,
                    IsRCARequired = incidentRiskLevel.IsRCARequired,
                    //FacilityId = facilityId,
                    OrderSequence = maxOrderSequence + 1,
                    CreatedDate = DateTime.Now,
                    CreatedBy = incidentRiskLevel.LoginUserId,
                    IsDelete = false
                };

                IncidentRiskLevelList.Add(newIncidentRiskLevel);
                //}

                // Add new records to the context
                if (IncidentRiskLevelList.Any())
                {
                    _context.IncidentRiskLevel.AddRange(IncidentRiskLevelList);
                    await _context.SaveChangesAsync();
                }

                return IncidentRiskLevelList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(incidentRiskLevel.ModuleId, incidentRiskLevel.MenuId, "CreateIncidentRiskLevel - Repository", ex.Message, ex.StackTrace, incidentRiskLevel.LoginUserId);
                throw;
            }

        }
        public async Task<object> GetIncidentRiskLevelById(int IncidentRiskLevelId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var Likelihood = await (from CA in _context.IncidentRiskLevel
                                            //join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                            //join C in _context.Company on F.CompanyId equals C.CompanyId
                                        join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                        join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                        from MB in MBgroup.DefaultIfEmpty()
                                        where CA.IncidentRiskLevelId == IncidentRiskLevelId && CA.IsDelete == false
                                        //F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                        select new
                                        {
                                            CA.IncidentRiskLevelId,
                                            CA.IncidentRiskLevel,
                                            CA.ActionToBeTaken,
                                            CA.GreaterScoreRange,
                                            CA.LesserScoreRange,
                                            CA.BackgroundColorCode,
                                            CA.IsRCARequired,
                                            //CA.FacilityId,
                                            //Facility = C.CompanyName + " - " + F.FacilityName,
                                            CA.OrderSequence,
                                            CreatedByName = CB.UserName,
                                            CA.CreatedDate,
                                            ModifiedByName = MB.UserName,
                                            CA.ModifiedDate,
                                            CA.IsDelete,
                                        }).FirstOrDefaultAsync();


                return Likelihood;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetLikelihoodId", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IM_IncidentRiskLevel> UpdateIncidentRiskLevel(IM_IncidentRiskLevel incidentRiskLevel)
        {
            var existing = await _context.IncidentRiskLevel.FindAsync(incidentRiskLevel.IncidentRiskLevelId);

            if (existing == null)
            {
                return null; // IncidentRiskLevel not found
            }

            var existingRecord = await _context.IncidentRiskLevel
                       .Where(x => x.IsDelete == false
                                   && x.IncidentRiskLevel == incidentRiskLevel.IncidentRiskLevel
                                   && x.IncidentRiskLevelId != incidentRiskLevel.IncidentRiskLevelId)
                       .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("Exist");
            }
            var duplicateScore = await _context.IncidentRiskLevel
                       .Where(x => x.IsDelete == false
                                   //&& x.FacilityId == incidentRiskLevel.FacilityId
                                   && x.IncidentRiskLevelId != incidentRiskLevel.IncidentRiskLevelId
                                   && (
                    // Check if the input range overlaps with any existing range
                    (incidentRiskLevel.GreaterScoreRange >= x.GreaterScoreRange && incidentRiskLevel.GreaterScoreRange <= x.LesserScoreRange) ||
                    (incidentRiskLevel.LesserScoreRange >= x.GreaterScoreRange && incidentRiskLevel.LesserScoreRange <= x.LesserScoreRange) ||
                    (incidentRiskLevel.GreaterScoreRange <= x.GreaterScoreRange && incidentRiskLevel.LesserScoreRange >= x.LesserScoreRange)
                )).FirstOrDefaultAsync();
            if (duplicateScore != null)
            {
                throw new Exception("ScoreExist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            // Update the values from the provided IncidentRiskLevel object
            _context.Entry(existing).CurrentValues.SetValues(incidentRiskLevel);

            // Set metadata for tracking
            existing.IsDelete = existing.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = incidentRiskLevel.LoginUserId;
            existing.OrderSequence = olddata.OrderSequence;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(incidentRiskLevel.ModuleId, incidentRiskLevel.MenuId, "UpdateIncidentRiskLevel - Repository", ex.Message, ex.StackTrace, incidentRiskLevel.LoginUserId);
                throw;
            }
        }
        public async Task<IM_IncidentRiskLevel> DeleteIncidentRiskLevel(int IncidentRiskLevelId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.IncidentRiskLevel
                .FirstOrDefaultAsync(u => u.IncidentRiskLevelId == IncidentRiskLevelId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteIncidentRiskLevel - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_IncidentRiskLevel>> ReorderIncidentRiskLevel(List<IM_IncidentRiskLevel> incidentRiskLevels)
        {
            try
            {
                foreach (var incidentRiskLevel in incidentRiskLevels)
                {
                    var existing = await _context.IncidentRiskLevel.FindAsync(incidentRiskLevel.IncidentRiskLevelId);

                    if (existing != null)
                    {
                        existing.OrderSequence = incidentRiskLevel.OrderSequence;
                        existing.ModifiedBy = incidentRiskLevel.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }
                await _context.SaveChangesAsync();
                return incidentRiskLevels;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Incident Risk Level Calculation


        //public async Task<object> GetAllIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams riskLevelCalculationParams)
        //{
        //    try
        //    {
        //        var query = _context.IncidentRiskLevelCalculation.AsQueryable();

        //        var filters = new List<Expression<Func<IM_IncidentRiskLevelCalculation, bool>>>
        //{
        //    c => c.IsDelete == false //&& c.FacilityId==riskLevelCalculationParams.HeaderFacility
        //};
        //        foreach (var filter in filters)
        //        {
        //            query = query.Where(filter);
        //        }

        //        var resultQuery = from IRLC in query
        //                          join CL in _context.ConsequenceLevel on IRLC.ConsequenceLevelId equals CL.ConsequenceLevelId
        //                          join CON in _context.Consequence on CL.ConsequenceLevelId equals CON.ConsequenceLevelId
        //                          join CA in _context.CategoryAffected on CON.CategoryAffectedId equals CA.CategoryAffectedId
        //                          join LH in _context.Likelihood on IRLC.LikelihoodId equals LH.LikelihoodId
        //                          join IRL in _context.IncidentRiskLevel on IRLC.IncidentRiskLevelId equals IRL.IncidentRiskLevelId
        //                          where CL.IsDelete == false && CON.IsDelete == false
        //                                && CA.IsDelete == false && LH.IsDelete == false
        //                                && IRL.IsDelete == false && IRLC.IsDelete == false
        //                          select new
        //                          {
        //                              RiskCalculationId = IRLC.RiskCalculationId,
        //                              ConsequenceLevelId = IRLC.ConsequenceLevelId,
        //                              ConsequenceLevel = CL.ConsequenceLevel,
        //                              LikelihoodId = IRLC.LikelihoodId,
        //                              Likelihood = LH.Likelihood,
        //                              IncidentRiskLevelId = IRLC.IncidentRiskLevelId,
        //                              IncidentRiskLevel = IRL.IncidentRiskLevel,
        //                              Consequence = CON.Consequence,
        //                              CategoryAffected = CA.CategoryAffected,
        //                              IRLBackgroundColorCode = IRL.BackgroundColorCode,
        //                              CreatedByName = CB.UserName,
        //                              CreatedDate = IRLC.CreatedDate,
        //                              ModifiedByName = MB.UserName,
        //                              ModifiedDate = IRLC.ModifiedDate,
        //                              IsDelete = IRLC.IsDelete
        //                          };

        //        var data = await resultQuery.ToListAsync();

        //        return new
        //        {
        //            Data = data
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevelCalculation", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
        //        return new
        //        {
        //            Success = false,
        //            Message = "An error occurred while fetching data",
        //            Data = new List<object>() // Return an empty list in case of an error
        //        };
        //    }
        //}

        //public async Task<object> GetAllIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams riskLevelCalculationParams)
        //{
        //    try
        //    {
        //        var query = _context.IncidentRiskLevelCalculation.AsQueryable();

        //        var filters = new List<Expression<Func<IM_IncidentRiskLevelCalculation, bool>>>
        //{
        //    c => c.IsDelete == false // Uncomment if FacilityId filtering is needed
        //};

        //        foreach (var filter in filters)
        //        {
        //            query = query.Where(filter);
        //        }

        //        var resultQuery = from IRLC in query
        //                          join CL in _context.ConsequenceLevel on IRLC.ConsequenceLevelId equals CL.ConsequenceLevelId
        //                          join CON in _context.Consequence on CL.ConsequenceLevelId equals CON.ConsequenceLevelId
        //                          join CA in _context.CategoryAffected on CON.CategoryAffectedId equals CA.CategoryAffectedId
        //                          join LH in _context.Likelihood on IRLC.LikelihoodId equals LH.LikelihoodId
        //                          join IRL in _context.IncidentRiskLevel on IRLC.IncidentRiskLevelId equals IRL.IncidentRiskLevelId
        //                          where CL.IsDelete == false && CON.IsDelete == false
        //                                && CA.IsDelete == false && LH.IsDelete == false
        //                                && IRL.IsDelete == false && IRLC.IsDelete == false
        //                          let calculatedScore = CL.Score * LH.Score
        //                          let matchedRiskLevel = _context.IncidentRiskLevel
        //                                                 .Where(r => calculatedScore >= r.LesserScoreRange && calculatedScore <= r.GreaterScoreRange)
        //                                                 .OrderByDescending(r => r.GreaterScoreRange) // Ensuring the highest match is picked
        //                                                 .FirstOrDefault()
        //                          select new
        //                          {
        //                              ConsequenceLevelID = IRLC.ConsequenceLevelId,
        //                              ConsequenceLevel = CL.ConsequenceLevel,
        //                              LikelihoodId = LH.LikelihoodId,
        //                              Likelihood = LH.Likelihood,
        //                              scoreLevelID = matchedRiskLevel != null ? matchedRiskLevel.IncidentRiskLevelId : (int?)null, // Handling null case
        //                              score = calculatedScore,
        //                              scoreLevel = matchedRiskLevel != null ? matchedRiskLevel.BackgroundColorCode : null // Assigning corresponding risk level
        //                          };


        //        var data = await resultQuery.ToListAsync();

        //        return new
        //        {
        //            data
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevelCalculation", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
        //        return new
        //        {
        //            Success = false,
        //            Message = "An error occurred while fetching data",
        //            incidentRiskLevelCalculation = new List<object>() // Returning an empty list in case of an error
        //        };
        //    }
        //}

        public async Task<object> GetAllIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams riskLevelCalculationParams)
        {
            try
            {
                // Fetch all active consequence levels and likelihoods
                var consequenceLevels = await _context.ConsequenceLevel.Where(cl => !cl.IsDelete).ToListAsync();
                var likelihoods = await _context.Likelihood.Where(lh => !lh.IsDelete).ToListAsync();
                var riskLevels = await _context.IncidentRiskLevel.Where(irl => !irl.IsDelete).ToListAsync();
                var savedCalculations = await _context.IncidentRiskLevelCalculation.Where(irlc => !irlc.IsDelete).ToListAsync();

                var result = new List<object>();

                foreach (var cl in consequenceLevels)
                {
                    foreach (var lh in likelihoods)
                    {
                        // Calculate risk score
                        var calculatedScore = cl.Score * lh.Score;

                        // Check if already saved in calculation table
                        var existingRecord = savedCalculations
                            .FirstOrDefault(irlc => irlc.ConsequenceLevelId == cl.ConsequenceLevelId &&
                                                    irlc.LikelihoodId == lh.LikelihoodId);


                        object row;
                        if (existingRecord == null)
                        {
                            // Find matching risk level
                            //var matchedRiskLevel = riskLevels
                            //    .Where(r => calculatedScore >= r.LesserScoreRange && calculatedScore <= r.GreaterScoreRange)
                            //    .OrderByDescending(r => r.GreaterScoreRange)
                            //    .FirstOrDefault();
                            var matchedRiskLevel = riskLevels
                            .Where(r => calculatedScore >= r.GreaterScoreRange && calculatedScore <= r.LesserScoreRange)
                            .OrderBy(r => r.LesserScoreRange)  // Sort by LesserScoreRange for correct prioritization
                            .FirstOrDefault();


                            row = new
                            {
                                ConsequenceLevelID = cl.ConsequenceLevelId,
                                ConsequenceLevel = cl.ConsequenceLevel,
                                LikelihoodId = lh.LikelihoodId,
                                Likelihood = lh.Likelihood,
                                RiskLevelID = matchedRiskLevel?.IncidentRiskLevelId,
                                scoreLevel = matchedRiskLevel?.BackgroundColorCode ?? "#ffffff",
                                RiskLevel = matchedRiskLevel?.IncidentRiskLevel,
                                RiskCalculationId = 0,
                            };
                        }
                        else
                        {
                            var isexisitrisklevel = riskLevels.FirstOrDefault(x => x.IncidentRiskLevelId == existingRecord.IncidentRiskLevelId && !x.IsDelete);
                            if (isexisitrisklevel != null)
                            {
                                row = new
                                {
                                    ConsequenceLevelID = cl.ConsequenceLevelId,
                                    ConsequenceLevel = cl.ConsequenceLevel,
                                    LikelihoodId = lh.LikelihoodId,
                                    Likelihood = lh.Likelihood,
                                    RiskLevelID = isexisitrisklevel.IncidentRiskLevelId,
                                    scoreLevel = isexisitrisklevel.BackgroundColorCode ?? "#ffffff",
                                    RiskLevel = isexisitrisklevel.IncidentRiskLevel,
                                    RiskCalculationId = existingRecord.RiskCalculationId,
                                };
                            }
                            else
                            {
                                row = null;
                            }

                        }
                        if (row != null)
                        {
                            result.Add(row);
                        }                        
                    }
                }
                //         var orderedResult = result
                //.OrderBy(r => ((dynamic)r).RiskCalculationId) // Use dynamic to access the property
                //.ToList();
                return new { data = result };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    riskLevelCalculationParams.ModuleId,
                    riskLevelCalculationParams.MenuId,
                    "GetAllIncidentRiskLevelCalculation",
                    ex.Message,
                    ex.StackTrace,
                    riskLevelCalculationParams.LoginUserId
                );

                return new
                {
                    Success = false,
                    Message = "An error occurred while fetching data",
                    incidentRiskLevelCalculation = new List<object>()
                };
            }
        }

        public async Task<List<IM_IncidentRiskLevelCalculation>> SaveIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams incidentRiskLevelCalculationParams)
        {

            try
            {
                List<IM_IncidentRiskLevelCalculation> _risklevelcalcualtions = new List<IM_IncidentRiskLevelCalculation>();
                if (incidentRiskLevelCalculationParams.IncidentRiskLevelCalculations == null ||
                    !incidentRiskLevelCalculationParams.IncidentRiskLevelCalculations.Any())
                {
                    throw new Exception("No risk level calculations provided.");
                }

                foreach (var riskData in incidentRiskLevelCalculationParams.IncidentRiskLevelCalculations)
                {
                    // Check if record already exists
                    var existingRecord = await _context.IncidentRiskLevelCalculation
                        .FirstOrDefaultAsync(irlc => irlc.ConsequenceLevelId == riskData.ConsequenceLevelId &&
                                                     irlc.LikelihoodId == riskData.LikelihoodId &&
                                                     irlc.FacilityId == incidentRiskLevelCalculationParams.HeaderFacility);

                    if (existingRecord != null)
                    {
                        existingRecord.IncidentRiskLevelId = riskData.IncidentRiskLevelId;
                        existingRecord.ModifiedBy = incidentRiskLevelCalculationParams.LoginUserId;
                        existingRecord.ModifiedDate = DateTime.Now;

                        _context.IncidentRiskLevelCalculation.Update(existingRecord);
                    }
                    else
                    {
                        // Insert new record
                        var newRecord = new IM_IncidentRiskLevelCalculation
                        {
                            ConsequenceLevelId = riskData.ConsequenceLevelId,
                            LikelihoodId = riskData.LikelihoodId,
                            IncidentRiskLevelId = riskData.IncidentRiskLevelId,
                            FacilityId = incidentRiskLevelCalculationParams.HeaderFacility,
                            CreatedBy = incidentRiskLevelCalculationParams.LoginUserId,
                            CreatedDate = DateTime.Now,
                            IsDelete = false
                        };

                        await _context.IncidentRiskLevelCalculation.AddAsync(newRecord);
                    }
                }

                // Save changes
                await _context.SaveChangesAsync();

                _risklevelcalcualtions = await _context.IncidentRiskLevelCalculation.Where(x => !x.IsDelete).ToListAsync();
                return _risklevelcalcualtions;
            }
            catch (Exception ex)
            {


                // Log the error
                await _errorLogService.LogErrorAsync(
                    incidentRiskLevelCalculationParams.ModuleId,
                    incidentRiskLevelCalculationParams.MenuId,
                    "SaveIncidentRiskLevelCalculation",
                    ex.Message,
                    ex.StackTrace,
                    incidentRiskLevelCalculationParams.LoginUserId
                );

                throw;
            }

        }


        //public async Task<object> GetAllIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams riskLevelCalculationParams)
        //{
        //    try
        //    {
        //        var consequenceLevels = await _context.ConsequenceLevel
        //            .Where(cl => !cl.IsDelete)
        //            .ToListAsync();

        //        var likelihoods = await _context.Likelihood
        //            .Where(lh => !lh.IsDelete)
        //            .ToListAsync();

        //        var riskLevels = await _context.IncidentRiskLevel
        //            .Where(irl => !irl.IsDelete)
        //            .ToListAsync();

        //        var result = new List<object>();

        //        foreach (var cl in consequenceLevels)
        //        {
        //            var row = new Dictionary<string, object>
        //    {
        //        { "ConsequenceLevelId", cl.ConsequenceLevelId },
        //        { "ConsequenceLevel", cl.ConsequenceLevel }
        //    };

        //            foreach (var lh in likelihoods)
        //            {
        //                var calculatedScore = cl.Score * lh.Score;
        //                var matchedRiskLevel = riskLevels
        //                    .Where(r => calculatedScore >= r.LesserScoreRange && calculatedScore <= r.GreaterScoreRange)
        //                    .OrderByDescending(r => r.GreaterScoreRange)
        //                    .FirstOrDefault();

        //                var key = $"{lh.LikelihoodId}_{lh.Likelihood}";

        //                row.Add(key, new
        //                {
        //                    LikelihoodId = lh.LikelihoodId,
        //                    RiskLevelId = matchedRiskLevel?.IncidentRiskLevelId,
        //                    Color = matchedRiskLevel?.BackgroundColorCode ?? "#ffffff"
        //                });
        //            }

        //            result.Add(row);
        //        }

        //        return new { data = result };
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogService.LogErrorAsync(
        //            riskLevelCalculationParams.ModuleId,
        //            riskLevelCalculationParams.MenuId,
        //            "GetAllIncidentRiskLevelCalculation",
        //            ex.Message,
        //            ex.StackTrace,
        //            riskLevelCalculationParams.LoginUserId);

        //        return new
        //        {
        //            Success = false,
        //            Message = "An error occurred while fetching data",
        //            incidentRiskLevelCalculation = new List<object>()
        //        };
        //    }
        //}

        //public async Task<object> GetAllIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams riskLevelCalculationParams)
        //{
        //    try
        //    {
        //        // Start from ConsequenceLevel and Likelihood to ensure all combinations are considered
        //        var consequenceLevels = _context.ConsequenceLevel.Where(cl => cl.IsDelete == false);
        //        var likelihoods = _context.Likelihood.Where(lh => lh.IsDelete == false);

        //        // Cross join ConsequenceLevel and Likelihood to get all possible combinations
        //        var resultQuery = from CL in consequenceLevels
        //                          from LH in likelihoods
        //                          let calculatedScore = CL.Score * LH.Score
        //                          let matchedRiskLevel = _context.IncidentRiskLevel
        //                                                 .Where(r => calculatedScore >= r.LesserScoreRange && calculatedScore <= r.GreaterScoreRange)
        //                                                 .OrderByDescending(r => r.GreaterScoreRange) // Ensuring the highest match is picked
        //                                                 .FirstOrDefault()
        //                          select new
        //                          {
        //                              ConsequenceLevelID = CL.ConsequenceLevelId,
        //                              ConsequenceLevel = CL.ConsequenceLevel,
        //                              LikelihoodId = LH.LikelihoodId,
        //                              Likelihood = LH.Likelihood,
        //                              scoreLevelID = matchedRiskLevel != null ? matchedRiskLevel.IncidentRiskLevelId : (int?)null, // Handling null case
        //                              score = calculatedScore,
        //                              scoreLevel = matchedRiskLevel != null ? matchedRiskLevel.BackgroundColorCode : "#ffffff" // Assigning corresponding risk level
        //                          };

        //        // Use Distinct to remove duplicates
        //        var distinctResultQuery = resultQuery.Distinct();

        //        var groupedResultQuery = resultQuery.GroupBy(x => new { x.ConsequenceLevelID, x.LikelihoodId }).Select(g => g.First());

        //        var data = await groupedResultQuery.ToListAsync();

        //        return new
        //        {
        //            data
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevelCalculation", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
        //        return new
        //        {
        //            Success = false,
        //            Message = "An error occurred while fetching data",
        //            incidentRiskLevelCalculation = new List<object>() // Returning an empty list in case of an error
        //        };
        //    }
        //}

        #endregion


    }
}
