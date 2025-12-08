using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Models.MainMaster;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class UserAssignmentRepo : IUserAssignmentRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;

        public UserAssignmentRepo(AppDbContext context, IErrorLogService errorLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
        }
        public async Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
        {
            try
            {
                // Department List
                var departmentList = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName
                                            }).OrderBy(f => f.DepartmentName).ToListAsync();

                // Staff List and EmployeeID List
                var staffList = await (from user in _context.UserMaster
                                       where user.StaffCategoryId != 1 && user.IsDelete == false && user.ActiveStatus == "Active"
                                       && user.DefaultFacilityId==HeaderFacilityId
                                       select new
                                       {
                                           user.UserId,
                                           user.UserName,
                                           user.EmployeeID,
                                           user.ADUserLogonName
                                       }).OrderBy(f => f.UserName).ToListAsync();

                // Facility List
                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.IsActive==true && F.FacilityId != 1
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = C.CompanyName+"-"+F.FacilityName,
                                              F.FacilityCode
                                          }).OrderBy(f => f.FacilityName).ToListAsync();


                // Staff Category List
                var staffCategoryList = await (from D in _context.StaffCategory
                                               where D.IsDelete == false && D.StaffCategoryId != 1 && D.FacilityId == HeaderFacilityId
                                               select new
                                               {
                                                   D.StaffCategoryId,
                                                   D.StaffCategoryName,
                                                   D.IsPhysician
                                               }).OrderBy(f => f.StaffCategoryName).ToListAsync();

                // Status Section (Hardcoded values)
                var statusList = new List<object>
                    {
                        new { Status = "Active" },
                        new { Status = "Inactive" }
                    };

                // Designation List
                var designationList = await (from D in _context.DesignationMaster
                                             where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                             select new
                                             {
                                                 D.DesignationId,
                                                 D.DesignationName
                                             }).OrderBy(f => f.DesignationName).ToListAsync();

                var ApplicationRoleList = await (from AR in _context.ApplicationRole
                                                 where AR.IsDelete == false && AR.IsRoleHide == false
                                                 select new
                                                 {
                                                     AR.RoleId,
                                                     AR.ApplicationRole,
                                                     AR.IsRoleHide,
                                                     AR.IsDefaultRole
                                                 }).OrderBy(f => f.ApplicationRole).ToListAsync();
                // Construct the final JSON response
                var response = new
                {
                    StaffList = staffList,
                    FacilityList = facilityList,
                    StaffCategoryList = staffCategoryList,
                    StatusList = statusList,
                    DesignationList = designationList,
                    ApplicationRoleList = ApplicationRoleList,
                    DepartmentList= departmentList,
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllUserAssignment(UserAssignmentListParams userAssignmentListParams)
        {
            try
            {
                var processedResults = await GetQueryExecution(userAssignmentListParams);
                var totalRecords = processedResults.Count;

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
                // Ensure PageSize is valid (greater than 0) to avoid division by zero
                if (userAssignmentListParams.PageSize <= 0)
                {
                    userAssignmentListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)userAssignmentListParams.PageSize);

                // Paginate the records
                var paginatedRecords = processedResults
                    .Skip((userAssignmentListParams.PageIndex - 1) * userAssignmentListParams.PageSize)
                    .Take(userAssignmentListParams.PageSize)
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
                await _errorLogService.LogErrorAsync(userAssignmentListParams.ModuleId, userAssignmentListParams.MenuId, "GetAllUserAssignment - Repository", ex.Message, ex.StackTrace, userAssignmentListParams.LoginUserId);
                throw;
            }
        }


        public async Task<List<object>> GetQueryExecution(UserAssignmentListParams userAssignmentListParams)
        {
            try
            {
                var query = (from UA in _context.UserAssignment
                             join UM in _context.UserMaster on UA.UserId equals UM.UserId
                             where UA.IsDelete == false && UM.IsDelete == false && UM.ActiveStatus=="Active"
                             select new
                             {
                                 UM.EmployeeID,
                                 UM.DesignationId,
                                 UM.DepartmentId,
                                 UM.UserId,
                                 UM.StaffCategoryId,
                                 UM.ActiveStatus,
                                 UA.RoleId,
                                 UA.AdditionalFacilityId,
                                 UA.CreatedBy,
                                 UA.ModifiedBy,
                                 UA.IsDelete,
                                 UA.CreatedDate,
                                 UA.ModifiedDate,
                                 UA.ScreenName,
                                 UM.DefaultFacilityId
                                 //Facility=string.Join(",",(from F in _context.Facility select F.FacilityName))
                             }).AsQueryable();
                //var filters = new List<Expression<Func<MM_UserAssignment, bool>>>
                //{
                //    c => c.IsDelete == false
                //};

                if (userAssignmentListParams.SearchStaffId > 0)
                {
                    query = query.Where(c => c.UserId == userAssignmentListParams.SearchStaffId);
                }
                if (!string.IsNullOrEmpty(userAssignmentListParams.FacilityId))
                {
                    query = query.Where(c => c.DefaultFacilityId == Convert.ToInt64(userAssignmentListParams.FacilityId));
                }
                if (userAssignmentListParams.ApplicationRole > 0)
                {
                    // Filter users by RoleId but still fetch all roles for matching users
                    var filteredUserIds = query
                        .Where(c => c.RoleId == userAssignmentListParams.ApplicationRole)
                        .Select(c => c.UserId)
                        .Distinct()
                        .ToList();

                    query = query.Where(c => filteredUserIds.Contains(c.UserId));
                }
                if (userAssignmentListParams.StaffCategoryId > 0)
                {
                    query = query.Where(c => c.StaffCategoryId == userAssignmentListParams.StaffCategoryId);
                }

                if (userAssignmentListParams.DepartmentId > 0)
                {
                    query = query.Where(c => c.DepartmentId == userAssignmentListParams.DepartmentId);
                }

                if (userAssignmentListParams.DesignationId > 0)
                {
                    query = query.Where(c => c.DesignationId == userAssignmentListParams.DesignationId);
                }

                if (!string.IsNullOrEmpty(userAssignmentListParams.ActiveStatus))
                {
                    query = query.Where(c => c.ActiveStatus == userAssignmentListParams.ActiveStatus);
                }

                if (!string.IsNullOrEmpty(userAssignmentListParams.EmployeeId))
                {
                    query = query.Where(c => c.EmployeeID == userAssignmentListParams.EmployeeId);
                }

                // Apply optional filters dynamically
                query = query.Where(c => c.IsDelete == false);

                // Fetch user assignments along with their roles and user details
                var resultQuery = from UA in query
                                  join AR in _context.ApplicationRole on UA.RoleId equals AR.RoleId
                                  join U in _context.UserMaster on UA.UserId equals U.UserId
                                  join CB in _context.UserMaster on UA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on UA.ModifiedBy equals MB.UserId
                                  join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                                  join De in _context.DesignationMaster on U.DesignationId equals De.DesignationId
                                  join F in _context.Facility on U.DefaultFacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join SC in _context.StaffCategory on U.StaffCategoryId equals SC.StaffCategoryId
                                  where UA.IsDelete == false
                                  select new
                                  {
                                      UA.UserId,
                                      UA.RoleId,
                                      U.DefaultFacilityId,
                                      DefaultFacility = C.CompanyName + " - " + F.FacilityName,
                                      UA.AdditionalFacilityId,
                                      U.UserName,
                                      U.EmployeeID,
                                      D.DepartmentName,
                                      De.DesignationName,
                                      SC.StaffCategoryName,
                                      AR.ApplicationRole,
                                      UA.IsDelete,
                                      U.ActiveStatus,
                                      UA.ScreenName,
                                      UA.CreatedBy,
                                      UA.ModifiedBy,
                                      CreatedUser = CB.UserName,
                                      ModifiedUser = MB.UserName,
                                      UA.CreatedDate,
                                      UA.ModifiedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(u=> u.ModifiedDate).ToListAsync();

                // Group by UserId and concatenate RoleId and AdditionalFacilityId
                var groupedResults = resultList
                    .GroupBy(r => new { r.UserId, r.UserName })
                    .Select(g => new MM_UserAssignment
                    {

                        UserId = g.Key.UserId,
                        UserName = g.Key.UserName,
                        EmployeeID = g.First().EmployeeID,
                        DesignationName = g.First().DesignationName,
                        DepartmentName = g.First().DepartmentName,
                        DefaultFacilityId = g.First().DefaultFacilityId,
                        DefaultFacility = g.First().DefaultFacility,
                        //RoleId = string.Join(",", g.Select(x => x.RoleId.ToString()).Distinct()),
                        AdditionalFacilityId = string.Join(",", g.SelectMany(x => x.AdditionalFacilityId?.Split(',').Select(f => f.Trim()) ?? new List<string>()).Distinct()),
                        AssignedRoles = string.Join(",", g.Select(x => x.ApplicationRole).Distinct()),
                        ActiveStatus = g.First().ActiveStatus,
                        // Facility = g.First().Facility,
                        StaffCategoryName = g.First().StaffCategoryName,
                        IsDelete = g.First().IsDelete,
                        ScreenName = g.First().ScreenName,
                        CreatedBy = g.First().CreatedBy,
                        CreatedUser = g.First().CreatedUser,
                        ModifiedBy = g.First().ModifiedBy,
                        ModifiedUser = g.First().ModifiedUser,
                        CreatedDate = g.First().CreatedDate,
                        ModifiedDate = g.First().ModifiedDate
                    })
                    .ToList();

                // Extract distinct facility IDs from the concatenated AdditionalFacilityId field
                var facilityIds = groupedResults
                    .SelectMany(x => x.AdditionalFacilityId?.Split(',')
                    .Select(id =>
                    {
                        long facilityId;
                        return long.TryParse(id, out facilityId) ? facilityId : (long?)null;
                    })
                    .Where(id => id.HasValue)
                    .Select(id => id.Value) ?? new List<long>())
                    .Distinct()
                    .ToList();

                // Fetch facilities and join with their respective companies
                var facilities = await (from F in _context.Facility
                                        join C in _context.Company on F.CompanyId equals C.CompanyId into cgroup
                                        from C in cgroup.DefaultIfEmpty()
                                        where facilityIds.Contains(F.FacilityId)
                                        select new UserAssignFacility
                                        {
                                            FacilityId = F.FacilityId,
                                            FacilityName = $"{C.CompanyName}-{F.FacilityName}"
                                        }).ToListAsync();
                
                // Process results and assign facilities to each user assignment
                var processedResults = groupedResults.Select(r =>
                {
                    var assignedFacilities = facilities
                        .Where(f => r.AdditionalFacilityId?.Split(',').Contains(f.FacilityId.ToString()) ?? false)
                        .ToList();

                    return new MM_UserAssignment
                    {
                        UserAssignmentId = r.UserAssignmentId,
                        RoleId = r.RoleId,
                        EmployeeID = r.EmployeeID,
                        DepartmentName = r.DepartmentName,
                        DesignationName = r.DesignationName,
                        AssignedRoles = r.AssignedRoles,
                        DefaultFacilityId = r.DefaultFacilityId,
                        DefaultFacility = r.DefaultFacility,
                        AdditionalFacilityId = r.AdditionalFacilityId,
                        ActiveStatus = r.ActiveStatus,
                        Facility = r.Facility,
                        StaffCategoryName = r.StaffCategoryName,
                        UserId = r.UserId,
                        UserName = r.UserName,
                        IsDelete = r.IsDelete,
                        ScreenName = r.ScreenName,
                        Facilities = assignedFacilities,
                        CreatedBy = r.CreatedBy,
                        CreatedUser = r.CreatedUser,
                        ModifiedUser = r.ModifiedUser,
                        ModifiedBy = r.ModifiedBy,
                        CreatedDate = r.CreatedDate,
                        ModifiedDate = r.ModifiedDate
                    };
                }).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(userAssignmentListParams.ModuleId, userAssignmentListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, userAssignmentListParams.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetUserAssignmentByID(long UserId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var userAssignments = await (from UM in _context.UserMaster
                                      join UA in _context.UserAssignment on UM.UserId equals UA.UserId
                                      join F in _context.Facility on UM.DefaultFacilityId equals F.FacilityId
                                      join C in _context.Company on F.CompanyId equals C.CompanyId
                                      join D in _context.DepartmentMaster on UM.DepartmentId equals D.DepartmentId
                                      join DM in _context.DesignationMaster on UM.DesignationId equals DM.DesignationId
                                      join AR in _context.ApplicationRole on UA.RoleId equals AR.RoleId
                                      where UA.UserId == UserId && UA.IsDelete == false
                                      select new
                                      {
                                          UA.UserId,
                                          UM.DefaultFacilityId,
                                          DefaultFacility=C.CompanyName+" - "+F.FacilityName,
                                          UM.UserName,
                                          UM.EmployeeID,
                                          UM.DepartmentId,
                                          D.DepartmentName,
                                          UM.DesignationId,
                                          DM.DesignationName,
                                          UM.ActiveStatus,
                                          UA.RoleId,
                                          AR.ApplicationRole,
                                          UA.AdditionalFacilityId
                                      }).ToListAsync();

                // Collect the list of all facility IDs per role
                var facilitiesByRole = userAssignments
                    .Select(x => new
                    {
                        x.RoleId,
                        FacilityIds = (x.AdditionalFacilityId ?? string.Empty)
                            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(facilityId => long.Parse(facilityId))
                            .ToList()
                    })
                    .ToList();

                // Fetch facility details based on the collected IDs
                var allFacilityIds = facilitiesByRole.SelectMany(f => f.FacilityIds).Distinct().ToList();
                var facilities = await (from F in _context.Facility
                                        join C in _context.Company on F.CompanyId equals C.CompanyId
                                        where allFacilityIds.Contains(F.FacilityId)
                                        select new
                                        {
                                            FacilityId = F.FacilityId,
                                            FacilityName = $"{C.CompanyName}-{F.FacilityName}"
                                        }).ToListAsync();

                // Group the user assignments by RoleId and map the facilities
                var groupedRoles = userAssignments.GroupBy(x => new { x.RoleId, x.ApplicationRole })
                    .Select(roleGroup => new
                    {
                        RoleId = roleGroup.Key.RoleId,
                        ApplicationRole = roleGroup.Key.ApplicationRole,
                        Facilities = facilitiesByRole
                            .Where(f => f.RoleId == roleGroup.Key.RoleId)
                            .SelectMany(f => f.FacilityIds)
                            .Distinct()
                            .Select(facilityId => facilities
                                .FirstOrDefault(f => f.FacilityId == facilityId))
                            .Where(f => f != null)
                            .ToList()
                    })
                    .ToList();

                // Build the final response object
                var response = new
                {
                    DefaultFacilityId = userAssignments.FirstOrDefault()?.DefaultFacilityId ?? 0,
                    UserId = UserId,
                    UserName = userAssignments.FirstOrDefault()?.UserName ?? string.Empty,
                    EmployeeID = userAssignments.FirstOrDefault()?.EmployeeID ?? string.Empty,
                    DepartmentName = userAssignments.FirstOrDefault()?.DepartmentName ?? string.Empty,
                    DesignationName = userAssignments.FirstOrDefault()?.DesignationName ?? string.Empty,
                    Status = userAssignments.FirstOrDefault()?.ActiveStatus??string.Empty,
                    ModuleId = ModuleId,
                    MenuId = MenuId,
                    LoginUserId = LoginUserId,
                    Roles = groupedRoles
                };

                return response;

                //var UserAssignment = await _context.UserAssignment.Where(u => u.UserId == UserId && u.IsDelete == false).ToListAsync();

                
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetUserAssignmentByID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<MM_UserAssignment> GetUserAssignmentByUserAndRoleAsync(int userId, int roleId)
        {
            return await _context.UserAssignment
                .FirstOrDefaultAsync(x => x.UserId == userId && x.RoleId == roleId);
        }

        public async Task AddUserAssignmentAsync(MM_UserAssignment userAssignment)
        {
            await _context.UserAssignment.AddAsync(userAssignment);
        }

        public async Task UpdateUserAssignmentAsync(MM_UserAssignment userAssignment)
        {
            _context.UserAssignment.Update(userAssignment);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<UpdateUserAssignment> UpdateUserAssignment(UpdateUserAssignment userAssignment)
        {

            try
            {
                await _context.SaveChangesAsync();
                return userAssignment;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(userAssignment.ModuleId, userAssignment.MenuId, "Update User Assignment - Repository", ex.Message, ex.StackTrace, userAssignment.LoginUserId);
                throw;
            }

        }

        public async Task<List<object>> DownloadData(UserAssignmentListParams userAssignmentListParams)
        {
            try
            {
                var query = (from UA in _context.UserAssignment
                             join UM in _context.UserMaster on UA.UserId equals UM.UserId
                             where UA.IsDelete == false && UM.IsDelete == false
                             select new
                             {
                                 UM.EmployeeID,
                                 UM.DesignationId,
                                 UM.DepartmentId,
                                 UM.UserId,
                                 UM.StaffCategoryId,
                                 UM.ActiveStatus,
                                 UA.RoleId,
                                 UA.AdditionalFacilityId,
                                 UA.CreatedBy,
                                 UA.ModifiedBy,
                                 UA.IsDelete,
                                 UA.CreatedDate,
                                 UA.ModifiedDate,
                                 UA.ScreenName,
                                 UM.DefaultFacilityId
                                 //Facility=string.Join(",",(from F in _context.Facility select F.FacilityName))
                             }).AsQueryable();
                //var filters = new List<Expression<Func<MM_UserAssignment, bool>>>
                //{
                //    c => c.IsDelete == false
                //};

                if (userAssignmentListParams.SearchStaffId > 0)
                {
                    query = query.Where(c => c.UserId == userAssignmentListParams.SearchStaffId);
                }
                if (!string.IsNullOrEmpty(userAssignmentListParams.FacilityId))
                {
                    query = query.Where(c => c.DefaultFacilityId == Convert.ToInt64(userAssignmentListParams.FacilityId));
                }

                if (userAssignmentListParams.ApplicationRole > 0)
                {
                    query = query.Where(c => c.RoleId == userAssignmentListParams.ApplicationRole);
                }
                if (userAssignmentListParams.StaffCategoryId > 0)
                {
                    query = query.Where(c => c.StaffCategoryId == userAssignmentListParams.StaffCategoryId);
                }

                if (userAssignmentListParams.DepartmentId > 0)
                {
                    query = query.Where(c => c.DepartmentId == userAssignmentListParams.DepartmentId);
                }

                if (userAssignmentListParams.DesignationId > 0)
                {
                    query = query.Where(c => c.DesignationId == userAssignmentListParams.DesignationId);
                }

                if (!string.IsNullOrEmpty(userAssignmentListParams.ActiveStatus))
                {
                    query = query.Where(c => c.ActiveStatus == userAssignmentListParams.ActiveStatus);
                }

                if (!string.IsNullOrEmpty(userAssignmentListParams.EmployeeId))
                {
                    query = query.Where(c => c.EmployeeID == userAssignmentListParams.EmployeeId);
                }

                // Apply optional filters dynamically
                query = query.Where(c => c.IsDelete == false);

                // Fetch user assignments along with their roles and user details
                var resultQuery = from UA in query
                                  join AR in _context.ApplicationRole on UA.RoleId equals AR.RoleId
                                  join U in _context.UserMaster on UA.UserId equals U.UserId
                                  join CB in _context.UserMaster on UA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on UA.ModifiedBy equals MB.UserId
                                  join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                                  join De in _context.DesignationMaster on U.DesignationId equals De.DesignationId
                                  join F in _context.Facility on U.DefaultFacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join SC in _context.StaffCategory on U.StaffCategoryId equals SC.StaffCategoryId
                                  where UA.IsDelete == false
                                  select new
                                  {
                                      UA.UserId,
                                      UA.RoleId,
                                      U.DefaultFacilityId,
                                      DefaultFacility = C.CompanyName + " - " + F.FacilityName,
                                      UA.AdditionalFacilityId,
                                      U.UserName,
                                      U.EmployeeID,
                                      D.DepartmentName,
                                      De.DesignationName,
                                      SC.StaffCategoryName,
                                      AR.ApplicationRole,
                                      UA.IsDelete,
                                      U.ActiveStatus,
                                      UA.ScreenName,
                                      UA.CreatedBy,
                                      UA.ModifiedBy,
                                      CreatedUser = CB.UserName,
                                      ModifiedUser = MB.UserName,
                                      UA.CreatedDate,
                                      UA.ModifiedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(u => u.ModifiedDate).ToListAsync();

                // Group by UserId and concatenate RoleId and AdditionalFacilityId
                var groupedResults = resultList
                    .GroupBy(r => new { r.UserId, r.UserName })
                    .Select(g => new MM_UserAssignment
                    {

                        UserId = g.Key.UserId,
                        UserName = g.Key.UserName,
                        EmployeeID = g.First().EmployeeID,
                        DesignationName = g.First().DesignationName,
                        DepartmentName = g.First().DepartmentName,
                        DefaultFacilityId = g.First().DefaultFacilityId,
                        DefaultFacility = g.First().DefaultFacility,
                        //RoleId = string.Join(",", g.Select(x => x.RoleId.ToString()).Distinct()),
                        AdditionalFacilityId = string.Join(",", g.SelectMany(x => x.AdditionalFacilityId?.Split(',').Select(f => f.Trim()) ?? new List<string>()).Distinct()),
                        AssignedRoles = string.Join(",", g.Select(x => x.ApplicationRole).Distinct()),
                        ActiveStatus = g.First().ActiveStatus,
                        // Facility = g.First().Facility,
                        StaffCategoryName = g.First().StaffCategoryName,
                        IsDelete = g.First().IsDelete,
                        ScreenName = g.First().ScreenName,
                        CreatedBy = g.First().CreatedBy,
                        CreatedUser = g.First().CreatedUser,
                        ModifiedBy = g.First().ModifiedBy,
                        ModifiedUser = g.First().ModifiedUser,
                        CreatedDate = g.First().CreatedDate,
                        ModifiedDate = g.First().ModifiedDate
                    })
                    .ToList();

                // Extract distinct facility IDs from the concatenated AdditionalFacilityId field
                var facilityIds = groupedResults
                    .SelectMany(x => x.AdditionalFacilityId?.Split(',')
                    .Select(id =>
                    {
                        long facilityId;
                        return long.TryParse(id, out facilityId) ? facilityId : (long?)null;
                    })
                    .Where(id => id.HasValue)
                    .Select(id => id.Value) ?? new List<long>())
                    .Distinct()
                    .ToList();

                // Fetch facilities and join with their respective companies
                var facilities = await (from F in _context.Facility
                                        join C in _context.Company on F.CompanyId equals C.CompanyId into cgroup
                                        from C in cgroup.DefaultIfEmpty()
                                        where facilityIds.Contains(F.FacilityId)
                                        select new UserAssignFacility
                                        {
                                            FacilityId = F.FacilityId,
                                            FacilityName = $"{C.CompanyName}-{F.FacilityName}"
                                        }).ToListAsync();

                // Process results and assign facilities to each user assignment
                var processedResults = groupedResults.Select((r,index) =>
                {
                    var assignedFacilities = facilities
                        .Where(f => r.AdditionalFacilityId?.Split(',').Contains(f.FacilityId.ToString()) ?? false)
                        .ToList();
                    var assignedFacilityNames = string.Join(",", assignedFacilities.Select(f => f.FacilityName));

                    return new DownloadData
                    {
                        SNo = index + 1,
                        Facility = assignedFacilityNames,
                        EmployeeName=r.UserName,
                        EmployeeID = r.EmployeeID,
                        Department = r.DepartmentName,
                        Designation = r.DesignationName,
                        StaffCategory=r.StaffCategoryName,
                        AssignedRoles = r.AssignedRoles,
                        Status = r.ActiveStatus
                    };
                }).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(userAssignmentListParams.ModuleId, userAssignmentListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, userAssignmentListParams.LoginUserId);
                throw;
            }
        }

    }
}
