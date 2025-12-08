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

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class ApplicationRoleRepo : IApplicationRoleRepo
    {   
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        
        public ApplicationRoleRepo(AppDbContext context,IErrorLogService errorLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
        }


        public async Task<MM_ApplicationRole> CreateApplicationRole(MM_ApplicationRole mM_ApplicationRole)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Step 1: Insert into MM_ApplicationRole table
                    mM_ApplicationRole.CreatedBy = mM_ApplicationRole.LoginUserId;
                    mM_ApplicationRole.CreatedDate = System.DateTime.Now;
                    mM_ApplicationRole.ModifiedBy = mM_ApplicationRole.LoginUserId;
                    mM_ApplicationRole.ModifiedDate = System.DateTime.Now;
                    mM_ApplicationRole.IsDelete = false;
                    _context.ApplicationRole.Add(mM_ApplicationRole);
                    await _context.SaveChangesAsync();

                    // Step 2: Get the inserted RoleId
                    int insertedRoleId = mM_ApplicationRole.RoleId;

                    // Step 3: Insert into MM_ApplicationRoleMenuMapping using the inserted RoleId
                    if (mM_ApplicationRole.ApplicationRoleMenuMapping != null && mM_ApplicationRole.ApplicationRoleMenuMapping.Any())
                    {
                        foreach (var menuMapping in mM_ApplicationRole.ApplicationRoleMenuMapping)
                        {
                            menuMapping.CreatedBy = mM_ApplicationRole.LoginUserId;
                            menuMapping.CreatedDate = System.DateTime.Now;
                            menuMapping.ModifiedBy = mM_ApplicationRole.LoginUserId;
                            menuMapping.ModifiedDate = System.DateTime.Now;
                            menuMapping.IsView = menuMapping.IsView ?? false;
                            menuMapping.IsAdd = menuMapping.IsAdd ?? false;
                            menuMapping.IsEdit = menuMapping.IsEdit ?? false;
                            menuMapping.IsDelete = menuMapping.IsDelete ?? false;
                            menuMapping.IsPrint = menuMapping.IsPrint ?? false;
                            menuMapping.RoleId = insertedRoleId; // Assign the RoleId to each menu mapping
                            _context.ApplicationRoleMenuMapping.Add(menuMapping);
                        }

                        // Save the menu mappings
                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    return mM_ApplicationRole;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "CreateApplicationRole - Repository", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);

                    throw;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "CreateApplicationRole - Repository", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);

                    throw;
                }
            }
        }

        public async Task<MM_ApplicationRole> UpdateApplicationRole(MM_ApplicationRole mM_ApplicationRole)
        {
            try
            {
                // Step 1: Update ApplicationRole table
                var existingRole = await _context.ApplicationRole.FindAsync(mM_ApplicationRole.RoleId);
                if (existingRole == null)
                {
                    throw new Exception("Role not found.");
                }

                existingRole.ApplicationRole = mM_ApplicationRole.ApplicationRole;
                existingRole.ModifiedBy = mM_ApplicationRole.LoginUserId;
                existingRole.ModifiedDate = System.DateTime.Now;

                _context.ApplicationRole.Update(existingRole);
                await _context.SaveChangesAsync();

                // Step 2: Delete existing records in ApplicationRoleMenuMapping for the given RoleId
                var existingMappings = _context.ApplicationRoleMenuMapping.Where(m => m.RoleId == mM_ApplicationRole.RoleId);
                _context.ApplicationRoleMenuMapping.RemoveRange(existingMappings);
                await _context.SaveChangesAsync();

                // Step 3: Insert new records into ApplicationRoleMenuMapping
                if (mM_ApplicationRole.ApplicationRoleMenuMapping != null && mM_ApplicationRole.ApplicationRoleMenuMapping.Any())
                {
                    foreach (var menuMapping in mM_ApplicationRole.ApplicationRoleMenuMapping)
                    {
                        menuMapping.CreatedBy = mM_ApplicationRole.LoginUserId;
                        menuMapping.CreatedDate = System.DateTime.Now;
                        menuMapping.ModifiedBy = mM_ApplicationRole.LoginUserId;
                        menuMapping.ModifiedDate = System.DateTime.Now;
                        menuMapping.IsView = menuMapping.IsView ?? false;
                        menuMapping.IsAdd = menuMapping.IsAdd ?? false;
                        menuMapping.IsEdit = menuMapping.IsEdit ?? false;
                        menuMapping.IsDelete = menuMapping.IsDelete ?? false;
                        menuMapping.IsPrint = menuMapping.IsPrint ?? false;
                        // menuMapping.IsDelete = false;
                        menuMapping.RoleId = mM_ApplicationRole.RoleId; // Ensure RoleId is set
                        _context.ApplicationRoleMenuMapping.Add(menuMapping);
                    }

                    await _context.SaveChangesAsync();
                }

                return mM_ApplicationRole;
            }
            catch (DbUpdateException ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "UpdateApplicationRole - Repository", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);
                throw;
            }
            catch (Exception ex)
            {
                // Log the error for non-DbUpdateException errors
                await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "UpdateApplicationRole - Repository", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);
                throw;
            }
        }


        //public async Task<MM_ApplicationRole> UpdateApplicationRole(MM_ApplicationRole mM_ApplicationRole)
        //{
        //    using (var transaction = await _context.Database.BeginTransactionAsync())
        //    {
        //        try
        //        {
        //            _context.Entry(mM_ApplicationRole).State = EntityState.Modified;
        //            // Step 1: Update ApplicationRole, ModifiedBy, and ModifiedDate in MM_ApplicationRole table
        //            var existingRole = await _context.ApplicationRole.FindAsync(mM_ApplicationRole.RoleId);
        //            if (existingRole == null)
        //            {
        //                throw new Exception("Role not found.");
        //            }

        //            // Update the necessary fields
        //            existingRole.ApplicationRole = mM_ApplicationRole.ApplicationRole;
        //            existingRole.ModifiedBy = mM_ApplicationRole.ModifiedBy;
        //            existingRole.ModifiedDate = mM_ApplicationRole.ModifiedDate;

        //            _context.ApplicationRole.Update(existingRole);
        //            await _context.SaveChangesAsync();

        //            // Step 2: Delete existing records in MM_ApplicationRoleMenuMapping for the given RoleId
        //            var existingMappings = _context.ApplicationRoleMenuMapping
        //                .Where(m => m.RoleId == mM_ApplicationRole.RoleId);

        //            _context.ApplicationRoleMenuMapping.RemoveRange(existingMappings);
        //            await _context.SaveChangesAsync();

        //            // Step 3: Insert new records in MM_ApplicationRoleMenuMapping for the given RoleId
        //            if (mM_ApplicationRole.ApplicationRoleMenuMapping != null && mM_ApplicationRole.ApplicationRoleMenuMapping.Any())
        //            {
        //                foreach (var menuMapping in mM_ApplicationRole.ApplicationRoleMenuMapping)
        //                {
        //                    menuMapping.RoleId = mM_ApplicationRole.RoleId; // Ensure RoleId is set correctly
        //                    _context.ApplicationRoleMenuMapping.Add(menuMapping);
        //                }

        //                await _context.SaveChangesAsync();
        //            }

        //            // Commit the transaction if everything is successful
        //            await transaction.CommitAsync();

        //            return mM_ApplicationRole;
        //        }
        //        catch (DbUpdateException ex)
        //        {
        //            // Rollback the transaction in case of an error
        //            await transaction.RollbackAsync();

        //            // Log the error
        //            await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "UpdateApplicationRole - Repository", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);

        //            throw;
        //        }
        //        catch (Exception ex)
        //        {
        //            // Rollback the transaction for non-DbUpdateException errors
        //            await transaction.RollbackAsync();

        //            // Log the error
        //            await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "UpdateApplicationRole - Repository", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);

        //            throw;
        //        }
        //    }
        //}

        public async Task<MM_ApplicationRole> DeleteApplicationRole(int RoleId, long LoginUserId, int ModuleId, int MenuId)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    
                    var existingRole = await _context.ApplicationRole.FindAsync(RoleId);
                    if (existingRole == null)
                    {
                        throw new Exception("Role not found.");
                    }

                    // Update the necessary fields
                    existingRole.IsDelete = true;
                    existingRole.ModifiedBy = LoginUserId;
                    existingRole.ModifiedDate = System.DateTime.Now;

                    _context.ApplicationRole.Update(existingRole);
                    await _context.SaveChangesAsync();

                    await _context.Database.ExecuteSqlRawAsync(
                    "UPDATE tbl_MM_ApplicationRoleMenuMapping SET IsDelete = 1, ModifiedBy = {0}, ModifiedDate = {1} WHERE RoleId = {2}",
                    LoginUserId, DateTime.Now, RoleId);

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();
                    return existingRole;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "DeleteApplicationRole - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                    throw;
                }
                catch (Exception ex)
                {
                    // Rollback the transaction for non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "DeleteApplicationRole - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);

                    throw;
                }
            }
        }


        public async Task<PaginatedResponse<MM_ApplicationRole>> GetAllRoles(RoleListParams roleListParams)
        {
            try
            {
               var query = _context.ApplicationRole.AsQueryable();
                //var query = (from AR in _context.ApplicationRole
                //             join CB in _context.UserMaster on AR.CreatedBy equals CB.UserId
                //             join MB in _context.UserMaster on AR.ModifiedBy equals MB.UserId
                //             select new {
                //             AR.RoleId,
                //             AR.ApplicationRole,
                //             AR.IsRoleHide,
                //             AR.IsDefaultRole,
                //             CreatedBy=CB.UserName,
                //             ModifiedBy=MB.UserName,
                //             AR.CreatedDate,
                //             AR.ModifiedDate,
                //             AR.IsDelete,
                //             AR.ScreenName
                //             }).ToList().AsQueryable();


                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_ApplicationRole, bool>>>
                {
                    c => c.IsDelete == false &&  c.IsRoleHide == false
                };

                if (roleListParams.RoleId > 0)
                {
                    filters.Add(c => c.RoleId == roleListParams.RoleId);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from role in query
                                  join CB in _context.UserMaster on role.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on role.ModifiedBy equals MB.UserId
                                  select new MM_ApplicationRole
                                  {
                                      RoleId = role.RoleId,
                                      ApplicationRole = role.ApplicationRole,
                                      IsRoleHide = role.IsRoleHide,
                                      IsDefaultRole = role.IsDefaultRole,
                                      Createdby = CB.UserName,
                                      CreatedDate = role.CreatedDate,
                                      Modifiedby = MB.UserName,
                                      ModifiedDate = role.ModifiedDate,
                                      IsDelete=role.IsDelete,
                                      CreatedBy = role.CreatedBy,
                                      ModifiedBy = role.ModifiedBy,
                                      ScreenName =role.ScreenName
                                      //ApplicationRoleMenuMapping = _context.ApplicationRoleMenuMapping
                                      //      .Where(armm => armm.RoleId == role.RoleId)
                                      //      .Select(armm => new MM_ApplicationRoleMenuMapping
                                      //      {
                                      //          RoleId = armm.RoleId,
                                      //          RoleMappingId = armm.RoleMappingId,
                                      //          MenuId = armm.MenuId,
                                      //          IsView = armm.IsView,
                                      //          IsAdd = armm.IsAdd,
                                      //          IsEdit = armm.IsEdit,
                                      //          IsDelete = armm.IsDelete,
                                      //          IsPrint = armm.IsPrint,
                                      //      }).ToList()
                                  };

                var resultList = await resultQuery.OrderByDescending(r=> r.ModifiedDate).ToListAsync();

                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<MM_ApplicationRole>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<MM_ApplicationRole>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)roleListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((roleListParams.PageIndex - 1) * roleListParams.PageSize)
                    .Take(roleListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<MM_ApplicationRole>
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
                await _errorLogService.LogErrorAsync(roleListParams.ModuleId, roleListParams.MenuId, "GetAllRoles - Repository", ex.Message, ex.StackTrace, roleListParams.LoginUserId);
                throw;
            }
        }

        public async Task<MM_ApplicationRole> GetRoleById(int RoleId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                // Fetch the ApplicationRole and include related ApplicationRoleMenuMapping records
                var applicationRole = await (from AR in _context.ApplicationRole
                                             join CB in _context.UserMaster on AR.CreatedBy equals CB.UserId
                                             join MB in _context.UserMaster on AR.ModifiedBy equals MB.UserId
                                             where AR.RoleId == RoleId && AR.IsDelete != true
                                             select new MM_ApplicationRole  
                                             {
                                                 RoleId = AR.RoleId,
                                                 ApplicationRole = AR.ApplicationRole,  
                                                 IsRoleHide = AR.IsRoleHide,
                                                 IsDefaultRole = AR.IsDefaultRole,
                                                 Createdby = CB.UserName,  
                                                 Modifiedby = MB.UserName,
                                                 // Fetch related ApplicationRoleMenuMapping records for the role
                                                 ApplicationRoleMenuMapping = _context.ApplicationRoleMenuMapping
                                            .Where(armm => armm.RoleId == AR.RoleId)
                                            .Select(armm => new MM_ApplicationRoleMenuMapping
                                            {
                                                RoleId = armm.RoleId,
                                                RoleMappingId = armm.RoleMappingId,
                                                MenuId = armm.MenuId,
                                                IsView = armm.IsView,
                                                IsAdd = armm.IsAdd,
                                                IsEdit = armm.IsEdit,
                                                IsDelete = armm.IsDelete,
                                                IsPrint = armm.IsPrint,
                                            }).ToList()  
                                             }).FirstOrDefaultAsync();


                return applicationRole;
            }
            catch (Exception ex)
            {
                // Log error and rethrow if necessary
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetRoleById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadData(RoleListParams roleListParams)
        {
            try
            {
                var query = _context.ApplicationRole.AsQueryable();
                var filters = new List<Expression<Func<MM_ApplicationRole, bool>>>
                {
                    c => c.IsDelete == false &&  c.IsRoleHide == false
                };

                if (roleListParams.RoleId > 0)
                {
                    filters.Add(c => c.RoleId == roleListParams.RoleId);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

              
                var resultQuery = query
                                   .AsEnumerable()
                                   .Select((role, index) => new RoleDataDownload
                                   {
                                       SNo = index + 1,
                                       ApplicationRole = role.ApplicationRole,
                                   });

                var resultList = resultQuery.ToList(); 

                var processedResults = resultList.Select(r =>
                {
                    return new
                    {
                        r.SNo,
                        r.ApplicationRole
                    };
                }).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(roleListParams.ModuleId, roleListParams.MenuId, "ExportAllRoles - Repository", ex.Message, ex.StackTrace, roleListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<MM_ApplicationRole>> GetApplicationRolesSearch(RoleListSearchParams roleListParams)
        {
            try
            {
                var query = _context.ApplicationRole.AsQueryable();

                var filters = new List<Expression<Func<MM_ApplicationRole, bool>>>
                {
                    c => c.IsDelete == false &&  c.IsRoleHide == false
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from role in query
                                  join CB in _context.UserMaster on role.CreatedBy equals CB.UserId into createdByGroup
                                  from createdBy in createdByGroup.DefaultIfEmpty()
                                  join MB in _context.UserMaster on role.ModifiedBy equals MB.UserId into modifiedByGroup
                                  from modifiedBy in modifiedByGroup.DefaultIfEmpty()
                                  select new MM_ApplicationRole
                                  {
                                      RoleId = role.RoleId,
                                      ApplicationRole = role.ApplicationRole,
                                      IsRoleHide = role.IsRoleHide,
                                      IsDefaultRole = role.IsDefaultRole,
                                      Createdby = createdBy != null ? createdBy.UserName : null,
                                      CreatedDate = role.CreatedDate,
                                      Modifiedby = modifiedBy != null ? modifiedBy.UserName : null,
                                      ModifiedDate = role.ModifiedDate,
                                      IsDelete = role.IsDelete,
                                      CreatedBy = role.CreatedBy,
                                      ModifiedBy = role.ModifiedBy,
                                      ScreenName = role.ScreenName
                                  };

                var resultList = await resultQuery.OrderByDescending(r => r.ModifiedDate).ToListAsync();

                // Apply keyword filtering if provided
                if (!string.IsNullOrWhiteSpace(roleListParams.Keyword))
                {
                    var keyword = roleListParams.Keyword.Trim().ToLower();
                    resultList = resultList
                        .Where(c => c.ApplicationRole.ToLower().Contains(keyword) ||
                                    (c.Createdby != null && c.Createdby.ToLower().Contains(keyword)) ||
                                    (c.Modifiedby != null && c.Createdby.ToLower().Contains(keyword)) ||
                                    (c.CreatedDate != null && c.Createdby.ToLower().Contains(keyword)) ||
                                    (c.ModifiedDate != null && c.Modifiedby.ToLower().Contains(keyword))
                                    )
                        .ToList();
                }

                var totalRecords = resultList.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<MM_ApplicationRole>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<MM_ApplicationRole>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)roleListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((roleListParams.PageIndex - 1) * roleListParams.PageSize)
                    .Take(roleListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<MM_ApplicationRole>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(
                    roleListParams.ModuleId,
                    roleListParams.MenuId,
                    "GetApplicationRolesSearch - Repository",
                    ex.Message,
                    ex.StackTrace,
                    roleListParams.LoginUserId
                );
                throw;
            }
        }


        // ----------------------- Map Application Role  -------------------------//
        public async Task<object> GetRoleCategoryMapping(long LoginUserId, int ModuleId, int MenuId)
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
                                              FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                              F.FacilityCode
                                          }).ToListAsync();
                // Staff Category List
                var staffCategoryList = await (from D in _context.StaffCategory
                                               where D.IsDelete == false && D.StaffCategoryId != 1 
                                               select new
                                               {
                                                   D.StaffCategoryId,
                                                   D.StaffCategoryName,
                                                   D.FacilityId
                                               }).ToListAsync();

                // Fetch the ApplicationRole 
                var applicationRoleList = await (from D in _context.ApplicationRole
                                                 where D.IsDelete == false && D.IsRoleHide != true
                                               select new
                                               {
                                                   D.RoleId,
                                                   D.ApplicationRole,
                                               }).ToListAsync();

                // Fetch the Category wise ApplicationRole 
                var applicationRoleCategoryList = await (from D in _context.ApplicatoinRoleCategoryMapping
                                               where D.IsDelete == false 
                                               select new
                                               {
                                                   D.RoleCategoryMappingId,
                                                   D.RoleId,
                                                   D.StaffCategoryId,
                                                   D.FacilityId
                                               }).ToListAsync();

                var finalList = new
                {
                    FacilityList = facilityList,
                    StaffCategoryList = staffCategoryList,
                    ApplicationRoleList = applicationRoleList,
                    ApplicationRoleCategoryList = applicationRoleCategoryList
                };
                return finalList;
            }
            catch (Exception ex)
            {
                // Log error and rethrow if necessary
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetRoleCategoryMaping - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<MM_ApplicatoinRoleCategoryMapping> UpdateRoleCategoryMapping(MM_ApplicatoinRoleCategoryMapping mM_ApplicatoinRoleCategoryMapping)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var existingRole = await _context.ApplicatoinRoleCategoryMapping.Where(x => x.IsDelete == false && x.StaffCategoryId == mM_ApplicatoinRoleCategoryMapping.StaffCategoryId).FirstOrDefaultAsync();
                    if (existingRole != null)
                    {
                        var existingRoleIds = existingRole.RoleId.Split(',').Where(id => !string.IsNullOrWhiteSpace(id)).Select(id => id.Trim()).ToList();
                        var providedRoleIds = mM_ApplicatoinRoleCategoryMapping.RoleId.Split(',').Where(id => !string.IsNullOrWhiteSpace(id)).Select(id => id.Trim()).ToList();

                        // Find the difference: RoleIds in existingRole but not in providedRoleIds
                        var differenceRoleIds = existingRoleIds.Except(providedRoleIds).ToList();

                        if (differenceRoleIds.Any())
                        {
                            var userAssignments = _context.UserAssignment
                                .Where(ua => differenceRoleIds.Contains(ua.RoleId.ToString()))
                                .ToList();

                            if (userAssignments.Any())
                            {
                                foreach (var assignment in userAssignments)
                                {
                                    assignment.IsDelete = true;
                                }
                                await _context.SaveChangesAsync();
                            }
                        }


                        existingRole.RoleId = mM_ApplicatoinRoleCategoryMapping.RoleId;
                        existingRole.ModifiedBy = mM_ApplicatoinRoleCategoryMapping.LoginUserId;
                        existingRole.ModifiedDate = System.DateTime.Now;

                        _context.ApplicatoinRoleCategoryMapping.Update(existingRole);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        mM_ApplicatoinRoleCategoryMapping.CreatedDate= System.DateTime.Now;
                        mM_ApplicatoinRoleCategoryMapping.ModifiedDate = System.DateTime.Now;
                        mM_ApplicatoinRoleCategoryMapping.CreatedBy = mM_ApplicatoinRoleCategoryMapping.LoginUserId;
                        mM_ApplicatoinRoleCategoryMapping.ModifiedBy = mM_ApplicatoinRoleCategoryMapping.LoginUserId;
                        mM_ApplicatoinRoleCategoryMapping.IsDelete = false;
                        _context.ApplicatoinRoleCategoryMapping.Add(mM_ApplicatoinRoleCategoryMapping);
                        await _context.SaveChangesAsync();
                    }
                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                        return mM_ApplicatoinRoleCategoryMapping;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(mM_ApplicatoinRoleCategoryMapping.ModuleId, mM_ApplicatoinRoleCategoryMapping.MenuId, "UpdateRoleCategoryMapping - Repository", ex.Message, ex.StackTrace, mM_ApplicatoinRoleCategoryMapping.LoginUserId);

                    throw;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(mM_ApplicatoinRoleCategoryMapping.ModuleId, mM_ApplicatoinRoleCategoryMapping.MenuId, "UpdateRoleCategoryMapping - Repository", ex.Message, ex.StackTrace, mM_ApplicatoinRoleCategoryMapping.LoginUserId);

                    throw;
                }
            }
        }
    }
}
