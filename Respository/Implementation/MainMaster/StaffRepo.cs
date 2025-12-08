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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Bibliography;
using WebAPI.Services.Implementation.Common;
using System.Text;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Implementation.Common;
using WebAPI.Helpers.Common;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Reflection;
using Microsoft.AspNetCore.Identity;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;
using DocumentFormat.OpenXml.Spreadsheet;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class StaffRepo : IStaffRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        protected IEventLogService _eventLogService;
        protected ISendNotification _sendNotification;

        public StaffRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, ISendNotification sendNotification)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _sendNotification = sendNotification;
        }

        #region Staff Master
        public async Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
        {
            try
            {
                // Facility List
                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.FacilityId!=1 && F.IsActive==true
                                          orderby C.CompanyName
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = C.CompanyName+"-"+F.FacilityName,
                                              F.FacilityCode
                                          }).OrderBy(f => f.FacilityName).ToListAsync();

                // Department List
                var departmentList = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false && D.FacilityId==HeaderFacilityId
                                            orderby D.DepartmentName
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName
                                            }).OrderBy(f => f.DepartmentName).ToListAsync();

                // Designation List
                var designationList = await (from D in _context.DesignationMaster
                                             where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                             orderby D.DesignationName
                                             select new
                                             {
                                                 D.DesignationId,
                                                 D.DesignationName,
                                                 D.DepartmentId
                                             }).OrderBy(f => f.DesignationName).ToListAsync();

                // Staff Category List
                var staffCategoryList = await (from D in _context.StaffCategory
                                             where D.IsDelete == false && D.StaffCategoryId!= 1 && D.FacilityId == HeaderFacilityId
                                             orderby D.StaffCategoryName
                                               select new
                                             {
                                                 D.StaffCategoryId,
                                                 D.StaffCategoryName,
                                                 D.IsPhysician
                                               }).OrderBy(f => f.StaffCategoryName).ToListAsync();

                // Employment Type List
                var employmentTypeList = await (from D in _context.EmploymentType
                                               where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                               orderby D.EmploymentType
                                                select new
                                               {
                                                   D.EmploymentTypeId,
                                                   D.EmploymentType
                                                }).OrderBy(f => f.EmploymentType).ToListAsync();

                // Employee Sub Type List
                var employeeSubTypeList = await (from D in _context.EmployeeSubType
                                              where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                              orderby D.EmployeeSubType
                                                 select new
                                              {
                                                  D.EmployeeSubTypeId,
                                                  D.EmployeeSubType
                                                 }).OrderBy(f => f.EmployeeSubType).ToListAsync();

                // Physician Level List
                var physicianLevelList = await (from D in _context.PhysicianLevel
                                                 where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                                 orderby D.PhysicianLevel
                                                select new
                                                 {
                                                     D.PhysicianLevelId,
                                                     D.PhysicianLevel
                                                }).OrderBy(f => f.PhysicianLevel).ToListAsync();

                // Gender Section (Hardcoded values)
                var genderList = new List<object>
                    {
                        new { Gender = "Male" },
                        new { Gender = "Female" },
                        new { Gender = "Others" }
                    };

                // Status Section (Hardcoded values)
                var statusList = new List<object>
                    {
                        new { Status = "Active" },
                        new { Status = "Inactive" }
                    };

                // Staff List
                var staffList = await (from user in _context.UserMaster
                                       where user.StaffCategoryId!=1 && user.IsDelete == false
                                       && user.DefaultFacilityId == HeaderFacilityId
                                       orderby user.UserName
                                       select new
                                       {
                                           user.UserId,
                                           user.UserName,
                                           user.EmployeeID,
                                           user.ADUserLogonName,
                                           user.ActiveStatus,
                                           user.DefaultFacilityId
                                       }).OrderBy(f => f.UserName).ToListAsync();

                // HOD Department List
                var hODDepartmentList = await (from D in _context.DepartmentMaster
                                               where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                               orderby D.DepartmentName
                                               select new
                                               {
                                                   D.DepartmentId,
                                                   D.DepartmentName,
                                                   DataVisible = (D.HodId ?? 0) > 0 ? "Hide" : "Show"
                                               }).OrderBy(f => f.DepartmentName).ToListAsync();

                // Construct the final JSON response
                var response = new
                {
                    FacilityList = facilityList,
                    DepartmentList = departmentList,
                    DesignationList = designationList,
                    GenderList = genderList,
                    StatusList = statusList,
                    StaffCategoryList = staffCategoryList,
                    EmployeeTypeList= employmentTypeList,
                    EmployeeSubTypeList = employeeSubTypeList,
                    PhysicianLevelList = physicianLevelList,
                    HODDepartmentList = hODDepartmentList,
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

        public async Task<UserMaster> CreateStaff(UserMaster userMaster)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Insert UserMaster record
                    userMaster.IsUserLocked = false;
                    userMaster.IsCreatedByDataSync = false;
                    userMaster.InActiveDate = null;
                    userMaster.CreatedDate = DateTime.Now;
                    userMaster.ModifiedDate = DateTime.Now;
                    userMaster.CreatedBy = userMaster.LoginUserId;
                    userMaster.ModifiedBy = userMaster.LoginUserId;
                    userMaster.IsDelete = false;
                    if (!userMaster.FormBuilderData.IsNullOrEmpty())
                    {
                        if (userMaster.FormBuilderData.Count > 0)
                            userMaster.FormData = JsonConvert.SerializeObject(userMaster.FormBuilderData);
                    }
                    _context.UserMaster.Add(userMaster);
                    await _context.SaveChangesAsync();

                    // Get the inserted UserId
                    long insertedUserId = userMaster.UserId;

                    var roleIds = await _context.ApplicatoinRoleCategoryMapping.Where(x => x.StaffCategoryId == userMaster.StaffCategoryId).Select(x => x.RoleId).FirstOrDefaultAsync();

                    if (!string.IsNullOrWhiteSpace(roleIds))
                    {
                        // Split the RoleIds by comma and loop through each roleId
                        var roleIdList = roleIds.Split(',').Select(x => int.Parse(x.Trim())).ToList();

                        foreach (var roleId in roleIdList)
                        {
                            // Create a new MM_UserAssignment entry for each RoleId
                            var userAssignment = new MM_UserAssignment
                            {
                                UserId = insertedUserId,
                                RoleId = roleId, // Insert each RoleId as an integer
                                DefaultFacilityId = userMaster.DefaultFacilityId,
                                AdditionalFacilityId = userMaster.DefaultFacilityId.ToString(), 
                                CreatedBy = userMaster.LoginUserId,
                                CreatedDate = DateTime.Now,
                                ModifiedBy = userMaster.LoginUserId,
                                ModifiedDate = DateTime.Now,
                                IsDelete = false
                            };

                            // Insert the UserAssignment record
                            _context.UserAssignment.Add(userAssignment);
                        }

                        // Save all the new UserAssignment records
                        await _context.SaveChangesAsync();
                    }


                    //Update Department HOD in Department Master
                    if (!userMaster.DepartmentHod.IsNullOrEmpty())
                    {
                        var departmentHodList = userMaster.DepartmentHod.Split(',').Select(d => int.Parse(d.Trim())).ToList();
                        foreach (var deptId in departmentHodList)
                        {
                            var existingDepartment = _context.DepartmentMaster.Where(dp => dp.DepartmentId == deptId).FirstOrDefault();
                            if (existingDepartment != null)
                            {
                                existingDepartment.HodId = userMaster.UserId;
                                _context.DepartmentMaster.Update(existingDepartment);
                                await _context.SaveChangesAsync();
                            }
                        }

                    }

                    //Update Department Incharge in Department Master
                    if (!userMaster.DepartmentIncharge.IsNullOrEmpty())
                    {
                        var departmentInchargeList = userMaster.DepartmentIncharge.Split(',').Select(d => long.Parse(d.Trim())).ToList();
                        foreach (var deptId in departmentInchargeList)
                        {
                            var existingDepartment = _context.DepartmentMaster.Where(dp => dp.DepartmentId == deptId).FirstOrDefault();
                            if (existingDepartment != null)
                            {
                                var deptIncharge = existingDepartment.InCharge;
                                if (!deptIncharge.IsNullOrEmpty())
                                {
                                    var deptInchargeList = deptIncharge.Split(',').Select(i => long.Parse(i.Trim())).ToList();
                                    if (!deptInchargeList.Contains(userMaster.UserId))
                                    {
                                        existingDepartment.InCharge = existingDepartment.InCharge + "," + userMaster.UserId.ToString();
                                    }
                                    else
                                    {
                                        existingDepartment.InCharge = existingDepartment.InCharge;
                                    }
                                }
                                else
                                {
                                    existingDepartment.InCharge = userMaster.UserId.ToString();
                                }
                                _context.DepartmentMaster.Update(existingDepartment);
                                await _context.SaveChangesAsync();
                            }
                        }

                    }

                    // Commit the transaction
                    await transaction.CommitAsync();
                    if (userMaster != null)
                    {
                        await StaffCreationMailTrigger(userMaster);
                    }
                        return userMaster;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction
                    await transaction.RollbackAsync();

                    // Log the database-specific error
                    await _errorLogService.LogErrorAsync(userMaster.ModuleId, userMaster.MenuId, "Create Staff - Repository", ex.Message, ex.StackTrace, userMaster.LoginUserId);
                    throw;
                }
                catch (Exception ex)
                {
                    // Rollback the transaction for any other type of error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(userMaster.ModuleId, userMaster.MenuId, "Create Staff - Repository", ex.Message, ex.StackTrace, userMaster.LoginUserId);
                    throw;
                }
            }
        }

        private async Task StaffCreationMailTrigger(UserMaster userMaster)
        {
            try
            {
                // Passing MailTaskId = 1
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(1);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(1, (int)userMaster.DefaultFacilityId, userMaster.ModuleId, userMaster.MenuId, userMaster.LoginUserId);
                if (notificationTemplates != null)
                {
                    //Decrypt the password
                    var base64EncodedBytes = Convert.FromBase64String(userMaster.Password);
                    var password= Encoding.UTF8.GetString(base64EncodedBytes);

                    var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;
                    existingTemplate = existingTemplate.Replace("{{StaffName}}", userMaster.UserName)
                                   .Replace("{{EmployeeId}}", userMaster.EmployeeID)
                                   .Replace("{{Password}}", password)
                                   .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss"))
                                   .Trim('"');
                    // Prepare mail parameters
                    var sendMailParams = new SendMailParams
                    {
                        FacilityId = (int)userMaster.DefaultFacilityId,
                        ModuleId = userMaster.ModuleId,
                        MenuId = userMaster.MenuId,
                        TemplateId = notificationTemplates.TemplateId,
                        ToUser = new List<ToUserList>
                    {
                        new ToUserList { ToMailId = userMaster.MailId, ToUserId = userMaster.UserId }
                    },
                        CCMailId = null,
                        MailSubject = notificationTemplates.MailSubject,
                        HTMLTemplate = existingTemplate,
                        LoginUserId = userMaster.LoginUserId
                        // Add additional parameters as needed
                    };

                    // Send the mail asynchronously
                    Task.Run(() => _sendNotification.SendMailNotification(sendMailParams));
                   // await _sendNotification.SendMailNotification(sendMailParams);
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(userMaster.ModuleId, userMaster.MenuId, "StaffCreationMailTrigger - Repository", ex.Message, ex.StackTrace, userMaster.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }

        public async Task<UserMaster> UpdateStaff(UserMaster userMaster)
        {            

            try
            {
                if (!userMaster.FormBuilderData.IsNullOrEmpty())
                {
                    if (userMaster.FormBuilderData.Count > 0)
                        userMaster.FormData = JsonConvert.SerializeObject(userMaster.FormBuilderData);
                }
                await _context.SaveChangesAsync();
                return userMaster;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(userMaster.ModuleId, userMaster.MenuId, "Update Staff - Repository", ex.Message, ex.StackTrace, userMaster.LoginUserId);
                throw;
            }

        }

        public async Task<UserMaster> DeleteStaff(long UserId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var entity = await _context.UserMaster.Where(u => u.UserId == Convert.ToInt64(UserId)).FirstAsync();
                entity.IsDelete = true;
                entity.ModifiedDate = System.DateTime.Now;
                entity.ModifiedBy = LoginUserId;
                _context.SaveChanges();
                //Update Department HOD in Department Master
                if (!entity.DepartmentHod.IsNullOrEmpty())
                {
                    var departmentHodList = entity.DepartmentHod.Split(',').Select(d => int.Parse(d.Trim())).ToList();
                    foreach (var deptId in departmentHodList)
                    {
                        var existingDepartment = _context.DepartmentMaster.Where(dp => dp.DepartmentId == deptId).FirstOrDefault();
                        if (existingDepartment != null && existingDepartment.HodId == entity.UserId)
                        {
                            existingDepartment.HodId = null;
                            _context.DepartmentMaster.Update(existingDepartment);
                            await _context.SaveChangesAsync();
                        }
                    }

                }

                //Update Department Incharge in Department Master
                if (!entity.DepartmentIncharge.IsNullOrEmpty())
                {
                    var departmentInchargeList = entity.DepartmentIncharge.Split(',').Select(d => long.Parse(d.Trim())).ToList();
                    foreach (var deptId in departmentInchargeList)
                    {
                        var existingDepartment = _context.DepartmentMaster.Where(dp => dp.DepartmentId == deptId).FirstOrDefault();
                        if (existingDepartment != null)
                        {
                            var deptIncharge = existingDepartment.InCharge;
                            if (!string.IsNullOrWhiteSpace(deptIncharge)) // Ensure deptIncharge is not null or empty
                            {
                                // Split the string, trim whitespace, parse into long, and create a list
                                var deptInchargeList = deptIncharge.Split(',').Select(i => long.Parse(i.Trim())).ToList();

                                // Remove the entity.UserId from the list if it exists
                                if (deptInchargeList.Contains(entity.UserId))
                                {
                                    deptInchargeList.Remove(entity.UserId);
                                }

                                // Join the remaining user IDs back into a comma-separated string
                                existingDepartment.InCharge = string.Join(",", deptInchargeList);
                            }

                            _context.DepartmentMaster.Update(existingDepartment);
                            await _context.SaveChangesAsync();
                        }
                    }

                }
                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "DeleteStaff", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }

        }


        public async Task<PaginatedResponse<object>> GetAllStaff(StaffListParams staffListParams)
        {
            try
            {
                // Get the query result using the new method
                var queryResult = await GetQueryExecution(staffListParams);

                var totalRecords = queryResult.Count;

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
                if (staffListParams.PageSize <= 0)
                {
                    staffListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }

                // Calculate pagination
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffListParams.PageSize);

                // Paginate the records
                var paginatedRecords = queryResult
                    .Skip((staffListParams.PageIndex - 1) * staffListParams.PageSize)
                    .Take(staffListParams.PageSize)
                    .Select(r => new
                    {
                        // Select only the needed columns from the queryResult
                        UserId = ((dynamic)r).UserId,
                        StaffName = ((dynamic)r).StaffName,
                        EmployeeId = ((dynamic)r).EmployeeID,
                        Facility = ((dynamic)r).FacilityName,
                        PrimaryDesignation = ((dynamic)r).PrimaryDesignation,
                        SecondaryDesignation = ((dynamic)r).SecondaryDesignation,
                        Department = ((dynamic)r).DepartmentName,
                        EmployeeType = ((dynamic)r).EmployeeType,
                        StaffCategory = ((dynamic)r).StaffCategoryName,
                        Added_EditedBy = ((dynamic)r).Added_EditedBy,
                        Added_EditedDate = ((dynamic)r).Added_EditedDate,
                        Status = ((dynamic)r).ActiveStatus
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
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetAllStaff - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }


        public async Task<List<object>> GetQueryExecution(StaffListParams staffListParams)
        {
            try
            {
                var query = _context.UserMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<UserMaster, bool>>>
                {
                    c => c.IsDelete == false && c.StaffCategoryId!=1
                };

                if (!string.IsNullOrEmpty(staffListParams.FacilityId))
                {
                    var facilityIds = staffListParams.FacilityId
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.DefaultFacilityId));
                }
                else
                {
                    filters.Add(c => c.DefaultFacilityId == staffListParams.HeaderFacility);
                }

                if (staffListParams.SearchStaffId > 0)
                {
                    filters.Add(c => c.UserId == staffListParams.SearchStaffId);
                }

                if (staffListParams.EmploymentTypeId > 0)
                {
                    filters.Add(c => c.EmploymentTypeId == staffListParams.EmploymentTypeId);
                }

                if (staffListParams.StaffCategoryId > 0)
                {
                    filters.Add(c => c.StaffCategoryId == staffListParams.StaffCategoryId);
                }

                if (staffListParams.DepartmentId > 0)
                {
                    filters.Add(c => c.DepartmentId == staffListParams.DepartmentId);
                }

                if (staffListParams.DesignationId > 0)
                {
                    filters.Add(c => c.DesignationId == staffListParams.DesignationId);
                }

                if (!string.IsNullOrEmpty(staffListParams.ActiveStatus))
                {
                    filters.Add(c => c.ActiveStatus == staffListParams.ActiveStatus);
                }

                if (!string.IsNullOrEmpty(staffListParams.ADUserLogonName))
                {
                    filters.Add(c => c.ADUserLogonName == staffListParams.ADUserLogonName);
                }

                if (!string.IsNullOrEmpty(staffListParams.EmployeeId))
                {
                    filters.Add(c => c.EmployeeID == staffListParams.EmployeeId);
                }

                if (staffListParams.DepartmentId > 0)
                {
                    filters.Add(c => c.DepartmentId == staffListParams.DepartmentId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery =  from user in query
                                   join F in _context.Facility on user.DefaultFacilityId equals F.FacilityId
                                              join C in _context.Company on F.CompanyId equals C.CompanyId
                                              join Dpt in _context.DepartmentMaster on user.DepartmentId equals (int)Dpt.DepartmentId
                                              join PD in _context.DesignationMaster on user.DesignationId equals (int)PD.DesignationId
                                              join SC in _context.StaffCategory on user.StaffCategoryId equals (int)SC.StaffCategoryId
                                              join ET in _context.EmploymentType on user.EmploymentTypeId equals ET.EmploymentTypeId
                                              // Group join for left join between user and UserMaster
                                              join US in _context.UserMaster on user.ModifiedBy equals US.UserId into userModGroup
                                              from US in userModGroup.DefaultIfEmpty() // Left join, US will be null if no match found
                                              select new
                                              {
                                                  user,
                                                  FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                                  DepartmentName = Dpt.DepartmentName,
                                                  PrimaryDesignation = PD.DesignationName,
                                                  StaffCategoryName = SC.StaffCategoryName,
                                                  EmployeeType = ET.EmploymentType,
                                                  EditedByName = US != null ? US.UserName : string.Empty // Empty string if no match found
                                              };


                var resultList = await resultQuery.OrderByDescending(r => r.user.ModifiedDate).ToListAsync();

                // Handle SecondaryDesignationID split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    // Split the SecondaryDesignationID string, filter out invalid or empty entries
                    var secondaryDesignationIds = r.user.SecondaryDesignationID?.Split(',')
                        .Where(id => !string.IsNullOrWhiteSpace(id) && int.TryParse(id, out _)) // Filter valid numeric strings
                        .Select(int.Parse) // Safely parse them
                        .ToList() ?? new List<int>();

                    // Fetch secondary designations based on IDs
                    var secondaryDesignations = _context.DesignationMaster
                        .Where(SD => secondaryDesignationIds.Contains(SD.DesignationId))
                        .Select(SD => SD.DesignationName)
                        .ToList();

                    return new
                    {
                        r.user.UserId,
                        r.FacilityName,
                        StaffName = r.user.UserName,
                        r.user.EmployeeID,
                        r.DepartmentName,
                        r.PrimaryDesignation,
                        SecondaryDesignation = string.Join(",", secondaryDesignations),
                        r.StaffCategoryName,
                        r.EmployeeType,
                        r.user.MailId,
                        r.user.Dob,
                        r.user.Age,
                        r.user.Gender,
                        r.user.IsPhysician,
                        r.user.Doh,
                        r.user.ActiveStatus,
                        r.user.ADUserLogonName,
                        r.user.IsUserLocked,
                        r.user.IsCreatedByDataSync,
                       // r.user.LastLoginDateTime,
                        Added_EditedBy = r.EditedByName,
                        Added_EditedDate = r.user.ModifiedDate,
                        r.user.InActiveDate
                    };
                }).ToList();


                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }


        public async Task<List<object>> DownloadData(StaffListParams staffListParams, string downloadType)
        {
            try
            {
             
                var query = _context.UserMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<UserMaster, bool>>>
                {
                    c => c.IsDelete == false && c.StaffCategoryId!=1
                };

                if (!string.IsNullOrEmpty(staffListParams.FacilityId))
                {
                    var facilityIds = staffListParams.FacilityId
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.DefaultFacilityId));
                }
                else
                {
                    filters.Add(c => c.DefaultFacilityId == staffListParams.HeaderFacility);
                }

                if (staffListParams.SearchStaffId > 0)
                {
                    filters.Add(c => c.UserId == staffListParams.SearchStaffId);
                }

                if (staffListParams.EmploymentTypeId > 0)
                {
                    filters.Add(c => c.EmploymentTypeId == staffListParams.EmploymentTypeId);
                }

                if (staffListParams.StaffCategoryId > 0)
                {
                    filters.Add(c => c.StaffCategoryId == staffListParams.StaffCategoryId);
                }

                if (staffListParams.DepartmentId > 0)
                {
                    filters.Add(c => c.DepartmentId == staffListParams.DepartmentId);
                }

                if (staffListParams.DesignationId > 0)
                {
                    filters.Add(c => c.DesignationId == staffListParams.DesignationId);
                }

                if (!string.IsNullOrEmpty(staffListParams.ActiveStatus))
                {
                    filters.Add(c => c.ActiveStatus == staffListParams.ActiveStatus);
                }

                if (!string.IsNullOrEmpty(staffListParams.ADUserLogonName))
                {
                    filters.Add(c => c.ADUserLogonName == staffListParams.ADUserLogonName);
                }

                if (!string.IsNullOrEmpty(staffListParams.EmployeeId))
                {
                    filters.Add(c => c.EmployeeID == staffListParams.EmployeeId);
                }

                if (staffListParams.DepartmentId > 0)
                {
                    filters.Add(c => c.DepartmentId == staffListParams.DepartmentId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from user in query
                                  join F in _context.Facility on user.DefaultFacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join Dpt in _context.DepartmentMaster on user.DepartmentId equals (int)Dpt.DepartmentId
                                  join PD in _context.DesignationMaster on user.DesignationId equals (int)PD.DesignationId
                                  join SC in _context.StaffCategory on user.StaffCategoryId equals (int)SC.StaffCategoryId
                                  join ET in _context.EmploymentType on user.EmploymentTypeId equals ET.EmploymentTypeId
                                  // Group join for left join between user and UserMaster
                                  join US in _context.UserMaster on user.ModifiedBy equals US.UserId into userModGroup
                                  from US in userModGroup.DefaultIfEmpty() // Left join, US will be null if no match found
                                  select new
                                  {
                                      user,
                                      FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                      DepartmentName = Dpt.DepartmentName,
                                      PrimaryDesignation = PD.DesignationName,
                                      StaffCategoryName = SC.StaffCategoryName,
                                      EmployeeType = ET.EmploymentType,
                                      EditedByName = US != null ? US.UserName : string.Empty // Empty string if no match found
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.user.ModifiedDate).ToListAsync();

                // Handle SecondaryDesignationID split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    // Parse and fetch secondary designations
                    var secondaryDesignationIds = r.user.SecondaryDesignationID?.Split(',')
                        .Where(id => !string.IsNullOrWhiteSpace(id) && int.TryParse(id, out _)) // Filter valid numeric strings
                        .Select(int.Parse) // Safely parse them
                        .ToList() ?? new List<int>();

                    var secondaryDesignations = _context.DesignationMaster
                        .Where(SD => secondaryDesignationIds.Contains(SD.DesignationId))
                        .Select(SD => SD.DesignationName)
                        .ToList();

                    // Return different sets of fields based on downloadType
                    dynamic result;
                    if (downloadType.ToUpper() == "PDF")
                    {
                        result = new
                        {
                            r.FacilityName,
                            r.user.UserName,
                            r.user.EmployeeID,
                            r.DepartmentName,
                            r.PrimaryDesignation,
                            SecondaryDesignation = string.Join(",", secondaryDesignations),
                            r.StaffCategoryName,
                            r.user.MailId,
                            Dob = r.user.Dob.HasValue ? r.user.Dob.Value.ToString("dd-MM-yyyy") : null,
                            r.user.Gender
                        };
                    }
                    else
                    {
                        result = new
                        {
                            r.FacilityName,
                            r.user.UserName,
                            r.user.EmployeeID,
                            r.DepartmentName,
                            r.PrimaryDesignation,
                            SecondaryDesignation = string.Join(",", secondaryDesignations),
                            r.StaffCategoryName,
                            r.EmployeeType,
                            r.user.MailId,
                            r.user.Dob,
                            r.user.Age,
                            r.user.Gender,
                            r.user.IsPhysician,
                            r.user.Doh,
                            r.user.ActiveStatus,
                            r.user.ADUserLogonName,
                            r.user.IsUserLocked,
                            r.user.IsCreatedByDataSync,
                            r.user.LastLoginDateTime,
                            Added_EditedBy = r.EditedByName,
                            Added_EditedDate = r.user.ModifiedDate,
                            r.user.InActiveDate
                        };
                    }

                    return result;
                }).ToList();


                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }

        public async Task<UserMaster> GetStaffbyID(long UserId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var staffList = await _context.UserMaster.Where(u => u.UserId == UserId && u.IsDelete == false).FirstAsync();

                if (staffList.FormData != "" && staffList.FormData != null)
                    staffList.FormBuilderData = JsonConvert.DeserializeObject<List<FormMetaData>>(staffList.FormData);

                return staffList;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetStaffbyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<object> GetStaffUnlockList(long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                //var staffList = await _context.UserMaster.Where(u => u.IsUserLocked == true && u.IsDelete == false).FirstAsync();
                var staffList = from user in _context.UserMaster
                               join F in _context.Facility on user.DefaultFacilityId equals F.FacilityId
                               join C in _context.Company on F.CompanyId equals C.CompanyId
                               join Dpt in _context.DepartmentMaster on user.DepartmentId equals (int)Dpt.DepartmentId
                               where user.IsUserLocked==true && user.IsDelete==false
                               select new
                               {
                                   user.UserId,
                                   user.UserName,
                                   user.EmployeeID,
                                   user.DefaultFacilityId,
                                   FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                   Dpt.DepartmentName,
                                   user.IsUserLocked
                               };

                return staffList;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetStaffUnlockList - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<UserUnlockList> UnlockStaff(UserUnlockList userUnlockList)
        {
            // Find the user by UserId from the userUnlockList
            var userMaster = await _context.UserMaster
                                           .FirstOrDefaultAsync(u => u.UserId == userUnlockList.UserId);


            // Update the specific column (e.g., IsUserLocked) in UserMaster
            userMaster.IsUserLocked = false;
            userMaster.ModifiedBy = userMaster.LoginUserId;
            userMaster.ModifiedDate = System.DateTime.Now;

            // Mark the entity as modified
            _context.Entry(userMaster).Property(u => u.IsUserLocked).IsModified = true;

            try
            {
                // Save changes to the database
                await _context.SaveChangesAsync();
                return userUnlockList;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log the error and rethrow it
                await _errorLogService.LogErrorAsync(userUnlockList.ModuleId, userUnlockList.MenuId, "Unlock Staff - Repository", ex.Message, ex.StackTrace, userUnlockList.LoginUserId);
                throw;
            }
        }

        public async Task<string> ForgotPasswordMailTrigger(string employeeId)
        {
            string returnMessage = "";
            try
            {
                var MailTaskId = 4;
                int moduleId = 1, menuId = 11;

                // Fetch user details
                var userMaster = await _context.UserMaster
                    .Where(u => u.EmployeeID == employeeId && u.IsDelete == false)
                    .FirstOrDefaultAsync();

                if (userMaster == null)
                {
                    return "Employee Id Not Found";
                }
                else if (string.IsNullOrEmpty(userMaster.MailId))
                {
                    return "Contact System Administrator to Know Your Password";
                }

                // **Check if a reset link already exists for the user**
                var existingResetLog = await _context.ResetPasswordLog
                    .Where(r => r.EmployeeId == employeeId && r.IsPasswordReset == false)
                    .OrderByDescending(r => r.CreatedDate)
                    .FirstOrDefaultAsync();

                if (existingResetLog != null)
                {
                    // **Check if the existing reset link is still valid**
                    if (existingResetLog.LinkExpiryDate >= DateTime.UtcNow)
                    {
                        return "A valid reset link has already been sent. Please check your email.";
                    }
                    else
                    {
                        // **If the existing link is expired, mark it as used**
                        existingResetLog.IsPasswordReset = true;
                        existingResetLog.ModifiedDate = DateTime.UtcNow;
                        _context.Update(existingResetLog);
                        await _context.SaveChangesAsync();
                        return "Reset link has expired. Please request a new one.";
                    }
                }

                byte[] passwordBytes = Encoding.UTF8.GetBytes(employeeId); // Convert to byte array
                string base64String = Convert.ToBase64String(passwordBytes);

                //byte[] decodedBytes = Convert.FromBase64String(userMaster.EmployeeID);
                //string decryptEmployeeId = Encoding.UTF8.GetString(decodedBytes);

                var buttonVariables = await _context.NotificationTaskVariable
                    .Where(n => n.MailTaskId == MailTaskId && !string.IsNullOrEmpty(n.ButtonLink))
                    .Select(n => new { n.VariableName, n.ButtonLink })
                    .FirstOrDefaultAsync();

                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(4);
                var websiteURL = await _context.Facility
                    .Where(f => f.FacilityId == (int)userMaster.DefaultFacilityId)
                    .Select(f => f.WebsiteURL)
                    .FirstOrDefaultAsync();


                // **Generate a new unique reset token**
                string resetPasswordLink = websiteURL + buttonVariables.ButtonLink+ base64String;

                // **Insert new record in tbl_mm_resetPasswordLinkLog**
                var resetLog = new MM_ResetPasswordLog
                {
                    EmployeeId = userMaster.EmployeeID,
                    FacilityId = userMaster.DefaultFacilityId,
                    ResetURLLink = resetPasswordLink,
                    LinkExpiryDate = DateTime.UtcNow.AddHours(24), // Link valid for 24 hours
                    IsPasswordReset = false,
                    CreatedBy = userMaster.UserId,
                    CreatedDate = DateTime.UtcNow
                };

                _context.ResetPasswordLog.Add(resetLog);
                await _context.SaveChangesAsync();

                // **Update Email Template with Reset Password Link**
                var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate)
                    ? notificationTemplates.CustomTemplate
                    : notificationTemplates.DefaultTemplate;

                existingTemplate = existingTemplate.Replace("{{StaffName}}", userMaster.UserName)
                    .Replace("{{EmployeeId}}", userMaster.EmployeeID)
                    .Replace("{{SystemDate}}", DateTime.UtcNow.ToString("dd-MMM-yyyy HH:mm:ss"))
                    .Replace("{{ResetYourPasswordLink}}", resetPasswordLink);

                // **Prepare mail parameters**
                var sendMailParams = new SendMailParams
                {
                    FacilityId = (int)userMaster.DefaultFacilityId,
                    ModuleId = moduleId,
                    MenuId = menuId,
                    TemplateId = notificationTemplates.TemplateId,
                    ToUser = new List<ToUserList> { new ToUserList { ToMailId = userMaster.MailId, ToUserId = userMaster.UserId } },
                    CCMailId = null,
                    MailSubject = notificationTemplates.MailSubject,
                    HTMLTemplate = existingTemplate,
                    LoginUserId = (int)userMaster.UserId
                };

                // **Send Email Asynchronously**
                await Task.Run(() => _sendNotification.SendMailNotification(sendMailParams));

                returnMessage = "Mail Sent";
            }
            catch (Exception ex)
            {
                throw;
            }
            return returnMessage;
        }


        // Insert records into the StaffStaging table
        public async Task AddRangeToStagingAsync(IEnumerable<StaffStaging> staffStagings)
        {
            if (staffStagings == null)
            {
                throw new ArgumentNullException(nameof(staffStagings));
            }

            try
            {
                // Add the records to the staging table
                await _context.StaffStaging.AddRangeAsync(staffStagings);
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

        // Get all records with errors in the StaffStaging table
        public async Task<List<StaffStaging>> GetStagingRecordsWithErrorsAsync()
        {
            return await _context.StaffStaging
                .Where(s => !string.IsNullOrWhiteSpace(s.ErrorMessage))
                .ToListAsync();
        }

        //Get Facility by ID
        public async Task<Facility> GetFacilityByIdAsync(long facilityId)
        {
            return await _context.Facility
                .FirstOrDefaultAsync(f => f.FacilityId == facilityId);
        }

        public async Task<bool> CheckStaffNameDuplicationAsync(string userName)
        {
            return await _context.UserMaster.AnyAsync(u => u.UserName == userName);
        }

        public async Task<bool> CheckEmployeeIdDuplicationAsync(string employeeId)
        {
            return await _context.UserMaster.AnyAsync(u => u.EmployeeID == employeeId);
        }

        public async Task<Facility> GetFacilityByCodeAsync(string facilityCode)
        {
            return await _context.Facility
                        .Where(f => f.FacilityCode.ToLower() == facilityCode.ToLower() && f.IsDelete == false)
                        .FirstOrDefaultAsync();
        }

        public async Task<DepartmentMaster> GetDepartmentByNameAndFacilityAsync(string departmentName, long facilityId)
        {
            return await _context.DepartmentMaster
                .Where(d => d.DepartmentName.ToLower() == departmentName.ToLower()
                            && d.FacilityId == facilityId && d.IsDelete == false)
                .FirstOrDefaultAsync();
        }

        public async Task<DesignationMaster> GetDesignationByNameAndFacilityAndDepartmentAsync(string designationName, long facilityId, int departmentId)
        {
            return await _context.DesignationMaster
                .Where(d => d.DesignationName.ToLower() == designationName.ToLower()
                            && d.FacilityId == facilityId
                            && d.DepartmentId == departmentId
                            && d.IsDelete == false
                            )
                .FirstOrDefaultAsync();
        }

        public async Task<MM_EmploymentType> GetEmployementTypeIdByNameAndFacilityAsync(string employmentType, long facilityId)
        {
            return await _context.EmploymentType
                .Where(d => d.EmploymentType.ToLower() == employmentType.ToLower()
                            && d.FacilityId == facilityId && d.IsDelete == false)
                .FirstOrDefaultAsync();
        }

        public async Task<StaffCategory> GetStaffCategoryIdByNameAndFacilityAsync(string staffCategory, long facilityId)
        {
            return await _context.StaffCategory
                .Where(d => d.StaffCategoryName.ToLower() == staffCategory.ToLower()
                            && d.FacilityId == facilityId && d.IsDelete == false)
                .FirstOrDefaultAsync();
        }

        public async Task<MM_EmployeeSubType> GetEmployeeSubTypeIdByNameAndFacilityAsync(string employeeSubType, long facilityId)
        {
            return await _context.EmployeeSubType
                .Where(d => d.EmployeeSubType.ToLower() == employeeSubType.ToLower()
                            && d.FacilityId == facilityId && d.IsDelete == false)
                .FirstOrDefaultAsync();
        }

        public async Task<MM_PhysicianLevel> GetPhysicianLevelByNameAndFacilityAsync(string physicianLevel, long facilityId)
        {
            return await _context.PhysicianLevel
                .Where(d => d.PhysicianLevel.ToLower() == physicianLevel.ToLower()
                            && d.FacilityId == facilityId && d.IsDelete == false)
                .FirstOrDefaultAsync();
        }

        public async Task<DepartmentMaster> GetReportingToByNameAndFacilityAsync(string reportingTo, long facilityId)
        {
            return await _context.DepartmentMaster
                .Where(d => d.DepartmentName.ToLower() == reportingTo.ToLower()
                            && d.FacilityId == facilityId && d.IsDelete == false)
                .FirstOrDefaultAsync();
        }
        public async Task<DepartmentMaster> GetDepartmentByIdAsync(int departmentId)
        {
            return await _context.DepartmentMaster
                .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);
        }

        public async Task<DesignationMaster> GetDesignationIdByNameAsync(string designationName)
        {
            return await _context.DesignationMaster
                .FirstOrDefaultAsync(d => d.DesignationName.ToLower() == designationName.ToLower());
        }

        public async Task<DepartmentMaster> GetDepartmentHodIdByNameAsync(string departmentMasters)
        {
            return await _context.DepartmentMaster
                .FirstOrDefaultAsync(d => d.DepartmentName.ToLower() == departmentMasters.ToLower());
        }

        public async Task<DepartmentMaster> GetDepartmentInchargeIdByNameAsync(string departmentIncharge)
        {
            return await _context.DepartmentMaster
                .FirstOrDefaultAsync(d => d.DepartmentName.ToLower() == departmentIncharge.ToLower());
        }

        public async Task<IEnumerable<UserMaster>> AddRangeAsync(IEnumerable<UserMaster> users)
        {
            if (users == null)
            {
                throw new ArgumentNullException(nameof(users));
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Add valid records to the main table (UserMaster)
                await _context.UserMaster.AddRangeAsync(users);
                await _context.SaveChangesAsync(); // Commit the changes

                foreach (var userMaster in users)
                {
                    // Get the inserted UserId
                    long insertedUserId = userMaster.UserId;

                    var roleIds = await _context.ApplicatoinRoleCategoryMapping
                                                .Where(x => x.StaffCategoryId == userMaster.StaffCategoryId)
                                                .Select(x => x.RoleId)
                                                .FirstOrDefaultAsync();

                    if (!string.IsNullOrWhiteSpace(roleIds))
                    {
                        // Split the RoleIds by comma and loop through each roleId
                        var roleIdList = roleIds.Split(',').Select(x => int.Parse(x.Trim())).ToList();

                        foreach (var roleId in roleIdList)
                        {
                            // Create a new MM_UserAssignment entry for each RoleId
                            var userAssignment = new MM_UserAssignment
                            {
                                UserId = insertedUserId,
                                RoleId = roleId, // Insert each RoleId as an integer
                                DefaultFacilityId = userMaster.DefaultFacilityId,
                                AdditionalFacilityId = userMaster.DefaultFacilityId.ToString(),
                                CreatedBy = userMaster.LoginUserId,
                                CreatedDate = DateTime.Now,
                                ModifiedBy = userMaster.LoginUserId,
                                ModifiedDate = DateTime.Now,
                                IsDelete = false
                            };

                            // Insert the UserAssignment record
                            _context.UserAssignment.Add(userAssignment);
                        }

                        // Save all the new UserAssignment records
                        await _context.SaveChangesAsync();
                    }

                    // Update Department HOD in Department Master
                    if (!userMaster.DepartmentHod.IsNullOrEmpty())
                    {
                        var departmentHodList = userMaster.DepartmentHod.Split(',').Select(d => int.Parse(d.Trim())).ToList();
                        foreach (var deptId in departmentHodList)
                        {
                            var existingDepartment = await _context.DepartmentMaster
                                                                   .FirstOrDefaultAsync(dp => dp.DepartmentId == deptId);
                            if (existingDepartment != null)
                            {
                                existingDepartment.HodId = userMaster.UserId;
                                _context.DepartmentMaster.Update(existingDepartment);
                            }
                        }
                    }

                    // Update Department Incharge in Department Master
                    if (!userMaster.DepartmentIncharge.IsNullOrEmpty())
                    {
                        var departmentInchargeList = userMaster.DepartmentIncharge.Split(',').Select(d => long.Parse(d.Trim())).ToList();
                        foreach (var deptId in departmentInchargeList)
                        {
                            var existingDepartment = await _context.DepartmentMaster
                                                                   .FirstOrDefaultAsync(dp => dp.DepartmentId == deptId);
                            if (existingDepartment != null)
                            {
                                var deptIncharge = existingDepartment.InCharge;
                                if (!deptIncharge.IsNullOrEmpty())
                                {
                                    var deptInchargeList = deptIncharge.Split(',').Select(i => long.Parse(i.Trim())).ToList();
                                    if (!deptInchargeList.Contains(userMaster.UserId))
                                    {
                                        existingDepartment.InCharge = existingDepartment.InCharge + "," + userMaster.UserId.ToString();
                                    }
                                }
                                else
                                {
                                    existingDepartment.InCharge = userMaster.UserId.ToString();
                                }
                                _context.DepartmentMaster.Update(existingDepartment);
                            }
                        }
                    }

                    // Trigger email after saving user
                    await StaffCreationMailTrigger(userMaster);
                }

                // Commit the transaction if everything is successful
                await transaction.CommitAsync();
                return users;
            }
            catch (DbUpdateException ex)
            {
                // Rollback the transaction in case of an error
                await transaction.RollbackAsync();

                //// Log the database-specific error
                //await _errorLogService.LogErrorAsync(users.FirstOrDefault()?.ModuleId, users.FirstOrDefault()?.MenuId,
                //                                      "Create Staff - Repository", ex.Message, ex.StackTrace,
                //                                      users.FirstOrDefault()?.LoginUserId);
                throw;
            }
            catch (Exception Ex)
            {
                // Log the exception (optional)
                throw new Exception("An error occurred while adding records to the main table.", Ex);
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

        public async Task<List<StaffStaging>> GetStaffStagingDataAsync(DateTime fromDate, DateTime toDate)
        {
            // Query using Entity Framework with filtering and select only necessary fields
            return await _context.StaffStaging
                .Where(x => x.DateTime >= fromDate && x.DateTime <= toDate)
                .Select(x => new StaffStaging
                {
                    FileName = x.FileName,
                    DateTime = x.DateTime,
                    NoOfRecords = x.NoOfRecords,
                    NoOfErrorRecords = x.NoOfErrorRecords,
                    ErrorMessage = x.ErrorMessage
                })
                .ToListAsync();
        }
        #endregion

        #region Password Management
        public async Task<object> PasswordManagementPageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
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

                // Staff List
                var staffList = await (from D in _context.UserMaster
                                             where D.IsDelete == false && D.DefaultFacilityId == HeaderFacilityId
                                       select new
                                             {
                                                 D.UserId,
                                                 D.UserName,
                                                 D.EmployeeID
                                             }).OrderBy(x => x.UserName).ToListAsync();

                // Status Section (Hardcoded values)
                var statusList = new List<object>
                    {
                        new { Status = "Active" },
                        new { Status = "Inactive" }
                    };

                // Construct the final JSON response
                var response = new
                {
                    FacilityList = facilityList,
                    DepartmentList = departmentList,
                    StatusList = statusList,
                    StaffList = staffList
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PasswordManagementPageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllActiveStaff(StaffListParams staffListParams)
        {
            try
            {
                // Get the query result using the new method
                var queryResult = await GetQueryExecution(staffListParams);

                var totalRecords = queryResult.Count;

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
                if (staffListParams.PageSize <= 0)
                {
                    staffListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }

                // Calculate pagination
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffListParams.PageSize);

                // Paginate the records
                var paginatedRecords = queryResult
                    .Where(x=> ((dynamic)x).ActiveStatus == "Active" || (((dynamic)x).ActiveStatus == "Inactive" && ((dynamic)x).InActiveDate >= DateTime.Now))
                    .Skip((staffListParams.PageIndex - 1) * staffListParams.PageSize)
                    .Take(staffListParams.PageSize)
                    .Select(r => new
                    {
                        // Select only the needed columns from the queryResult
                        UserId = ((dynamic)r).UserId,
                        StaffName = ((dynamic)r).StaffName,
                        EmployeeId = ((dynamic)r).EmployeeID,
                        Facility = ((dynamic)r).FacilityName,
                        PrimaryDesignation = ((dynamic)r).PrimaryDesignation,
                        SecondaryDesignation = ((dynamic)r).SecondaryDesignation,
                        Department = ((dynamic)r).DepartmentName,
                        EmployeeType = ((dynamic)r).EmployeeType,
                        StaffCategory = ((dynamic)r).StaffCategoryName,
                        Added_EditedBy = ((dynamic)r).Added_EditedBy,
                        Added_EditedDate = ((dynamic)r).Added_EditedDate,
                        Status = ((dynamic)r).ActiveStatus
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
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetAllStaff - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }

        public async Task<object> UpdatePassword(PasswordMaster passwordMaster)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingPasswordMaster = await _context.UserMaster.FindAsync(passwordMaster.UserId);
            long eventId = _eventLogService.LogEvent((long)existingPasswordMaster.DefaultFacilityId, "",passwordMaster.ModuleId, passwordMaster.MenuId, "Update", $"Update Staff Password Button Clicked for {existingPasswordMaster.UserName}", passwordMaster.LoginUserId);
            if (existingPasswordMaster == null)
            {
                return null; // User not found
            }

            var updateData = existingPasswordMaster;

            // Set metadata for tracking
            updateData.ModifiedBy = passwordMaster.LoginUserId;
            updateData.ModifiedDate = DateTime.Now;
            var pwd = Encoding.UTF8.GetBytes(passwordMaster.password);
            updateData.Password = Convert.ToBase64String(pwd);

            ChangePasswordLog changePasswordLog = new ChangePasswordLog();
            changePasswordLog.OldPassword = existingPasswordMaster.Password;
            changePasswordLog.NewPassword = updateData.Password;
            changePasswordLog.ChangedBy = passwordMaster.LoginUserId;
            changePasswordLog.ChangedDate = DateTime.Now;
            changePasswordLog.UserId = updateData.UserId;
            
            try
            {

                // Update the values from the provided Department object
                _context.Entry(existingPasswordMaster).CurrentValues.SetValues(updateData);
                await _context.SaveChangesAsync();

                _context.ChangePasswordLog.Add(changePasswordLog);
                await _context.SaveChangesAsync();

                _context.AddAuditLogs(eventId, (long)existingPasswordMaster.DefaultFacilityId, "", passwordMaster.ModuleId, passwordMaster.MenuId, passwordMaster.LoginUserId, existingPasswordMaster, updateData);
                await transaction.CommitAsync();

                await StaffPasswordUpdationMailTrigger(updateData, passwordMaster);

                return passwordMaster;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(passwordMaster.ModuleId, passwordMaster.MenuId, "UpdatePassword - Repository", ex.Message, ex.StackTrace, passwordMaster.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task StaffPasswordUpdationMailTrigger(UserMaster userMaster, PasswordMaster passwordMaster)
        {
            try
            {
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(2);
                if (notificationTemplates != null)
                {
                    var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;
                    existingTemplate = existingTemplate.Replace("{{StaffName}}", userMaster.UserName)
                                   .Replace("{{EmployeeId}}", userMaster.EmployeeID)
                                   .Replace("{{Password}}", passwordMaster.password)
                                   .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss"))
                                   .Replace("{{ChangedOn}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss"))
                                   .Trim('"');
                    // Prepare mail parameters
                    var sendMailParams = new SendMailParams
                    {
                        FacilityId = (int)userMaster.DefaultFacilityId,
                        ModuleId = passwordMaster.ModuleId,
                        MenuId = passwordMaster.MenuId,
                        TemplateId = notificationTemplates.TemplateId,
                        ToUser = new List<ToUserList> { new ToUserList { ToMailId = userMaster.MailId, ToUserId = userMaster.UserId } },
                        CCMailId = null,
                        MailSubject = notificationTemplates.MailSubject,
                        HTMLTemplate = existingTemplate,
                        LoginUserId = (int)passwordMaster.LoginUserId
                        // Add additional parameters as needed
                    };

                    // Send the mail asynchronously
                   await Task.Run(() => _sendNotification.SendMailNotification(sendMailParams));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
        public async Task<string> GetPasswordData(int ModuleId, int MenuId, long LoginUserId, long UserId)
        {
            string password = "";
            try 
            {
                string encryptPassword = GetStaffbyID(UserId, LoginUserId, ModuleId, MenuId).Result.Password;

                byte[] decodedBytes = Convert.FromBase64String(encryptPassword);
                password = Encoding.UTF8.GetString(decodedBytes);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetPasswordData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
            return password;
        }

        public async Task<string> StaffCredentialsMailTrigger(string UserIds, int ModuleId, int MenuId, long LoginUserId, long FacilityId)
        {
            try
            {
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(6);

                var staffList = _context.UserMaster.Where(x => x.DefaultFacilityId == FacilityId && x.IsDelete == false && !string.IsNullOrEmpty(x.MailId) && (x.ActiveStatus == "Active" || (x.ActiveStatus == "Inactive" && x.InActiveDate >= DateTime.Now))).ToList();

                if (UserIds != "All")
                {
                    var userIdList = UserIds.Split(",").Select(x => long.Parse(x)).ToList();
                    staffList = staffList.Where(x => userIdList.Contains(x.UserId)).ToList();
                }

                if (notificationTemplates != null)
                {
                    foreach (var userMaster in staffList)
                    {
                        byte[] decodedBytes = Convert.FromBase64String(userMaster.Password);
                        string decryptPassword = Encoding.UTF8.GetString(decodedBytes);

                        var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;
                        existingTemplate = existingTemplate.Replace("{{StaffName}}", userMaster.UserName)
                                       .Replace("{{EmployeeId}}", userMaster.EmployeeID)
                                       .Replace("{{Password}}", decryptPassword)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss"))
                                       //.Replace("{{Link}}", "Link")
                                       .Trim('"');
                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)userMaster.DefaultFacilityId,
                            ModuleId = ModuleId,
                            MenuId = MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = new List<ToUserList>{ new ToUserList { ToMailId = userMaster.MailId, ToUserId = userMaster.UserId } },
                            CCMailId = null,
                            MailSubject = notificationTemplates.MailSubject,
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)LoginUserId
                            // Add additional parameters as needed
                        };

                        // Send the mail asynchronously
                        await Task.Run(() => _sendNotification.SendMailNotification(sendMailParams));
                    }
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "StaffCredentialsMailTrigger - Repository", ex.Message, ex.StackTrace, LoginUserId);
                return "";
            }
            return "Success";
        }
        #endregion

        #region Search keyword

        public async Task<PaginatedResponse<object>> GetPasswordMgmtStaffSearch(SearchStaffListParams staffListParams)
        {
            try
            {
                // Get the query result using the new method
                var queryResult = await GetPasswordMgmtSearchQueryExecution(staffListParams);

                var totalRecords = queryResult.Count;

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
                if (staffListParams.PageSize <= 0)
                {
                    staffListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }

                // Calculate pagination
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffListParams.PageSize);

                // Paginate the records
                var paginatedRecords = queryResult
                    .Skip((staffListParams.PageIndex - 1) * staffListParams.PageSize)
                    .Take(staffListParams.PageSize)
                    .Select(r => new
                    {
                        UserId = ((dynamic)r).UserId,
                        StaffName = ((dynamic)r).StaffName,
                        EmployeeId = ((dynamic)r).EmployeeID,
                        Department = ((dynamic)r).DepartmentName,
                        Status = ((dynamic)r).ActiveStatus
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
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId,
                    staffListParams.MenuId, "GetPasswordMgmtStaffSearch - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> GetPasswordMgmtSearchQueryExecution(SearchStaffListParams staffListParams)
        {
            try
            {
                var query = _context.UserMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<UserMaster, bool>>>
                {
                    c => c.IsDelete == false && c.StaffCategoryId!=1 && c.ActiveStatus=="Active"
                };
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from user in query
                                  join F in _context.Facility on user.DefaultFacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join Dpt in _context.DepartmentMaster on user.DepartmentId equals (int)Dpt.DepartmentId
                                  join PD in _context.DesignationMaster on user.DesignationId equals (int)PD.DesignationId
                                  join SC in _context.StaffCategory on user.StaffCategoryId equals (int)SC.StaffCategoryId
                                  join ET in _context.EmploymentType on user.EmploymentTypeId equals ET.EmploymentTypeId
                                  // Group join for left join between user and UserMaster
                                  join US in _context.UserMaster on user.ModifiedBy equals US.UserId into userModGroup
                                  from US in userModGroup.DefaultIfEmpty() // Left join, US will be null if no match found
                                  select new
                                  {
                                      user,
                                      FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                      DepartmentName = Dpt.DepartmentName,
                                      PrimaryDesignation = PD.DesignationName,
                                      StaffCategoryName = SC.StaffCategoryName,
                                      EmployeeType = ET.EmploymentType,
                                      EditedByName = US != null ? US.UserName : string.Empty
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.user.ModifiedDate).ToListAsync();

                // Handle SecondaryDesignationID split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    // Split the SecondaryDesignationID string, filter out invalid or empty entries
                    var secondaryDesignationIds = r.user.SecondaryDesignationID?.Split(',')
                        .Where(id => !string.IsNullOrWhiteSpace(id) && int.TryParse(id, out _)) // Filter valid numeric strings
                        .Select(int.Parse) // Safely parse them
                        .ToList() ?? new List<int>();

                    // Fetch secondary designations based on IDs
                    var secondaryDesignations = _context.DesignationMaster
                        .Where(SD => secondaryDesignationIds.Contains(SD.DesignationId))
                        .Select(SD => SD.DesignationName)
                        .ToList();

                    return new
                    {
                        r.user.UserId,
                        r.FacilityName,
                        StaffName = r.user.UserName,
                        r.user.EmployeeID,
                        r.DepartmentName,
                        r.PrimaryDesignation,
                        SecondaryDesignation = string.Join(",", secondaryDesignations),
                        r.StaffCategoryName,
                        r.EmployeeType,
                        r.user.MailId,
                        r.user.Dob,
                        r.user.Age,
                        r.user.Gender,
                        r.user.IsPhysician,
                        r.user.Doh,
                        r.user.ActiveStatus,
                        r.user.ADUserLogonName,
                        r.user.IsUserLocked,
                        r.user.IsCreatedByDataSync,
                        r.user.LastLoginDateTime,
                        Added_EditedBy = r.EditedByName,
                        Added_EditedDate = r.user.ModifiedDate,
                        r.user.InActiveDate
                    };
                }).ToList();
                var keyword = staffListParams.Keyword?.Trim().ToLower();
                var filteredProcessedResults = processedResults
                .Where(p =>
                string.IsNullOrWhiteSpace(keyword) ||
                (p.StaffName?.ToLower().Contains(keyword) == true) ||
                (p.EmployeeID?.ToLower().Contains(keyword) == true) ||
                (p.DepartmentName?.ToLower().Contains(keyword) == true) ||
        (p.ActiveStatus?.ToLower().Contains(keyword) == true))
    .ToList();


                return filteredProcessedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, 
                    staffListParams.MenuId, "GetPasswordMgmtSearchQueryExecution - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<object>> GetNotificationStaffSearch(SearchStaffListParams staffListParams)
        {
            try
            {
                // Get the query result using the new method
                var queryResult = await GetNotificationStaffSearchQueryExecution(staffListParams);

                var totalRecords = queryResult.Count;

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
                if (staffListParams.PageSize <= 0)
                {
                    staffListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }

                // Calculate pagination
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffListParams.PageSize);

                // Paginate the records
                var paginatedRecords = queryResult
                    .Skip((staffListParams.PageIndex - 1) * staffListParams.PageSize)
                    .Take(staffListParams.PageSize)
                    .Select(r => new
                    {
                        UserId = ((dynamic)r).UserId,
                        StaffName = ((dynamic)r).StaffName,
                        EmployeeId = ((dynamic)r).EmployeeID,
                        Department = ((dynamic)r).DepartmentName,
                        PrimaryDesignation = ((dynamic)r).PrimaryDesignation,
                        Status = ((dynamic)r).ActiveStatus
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
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId,
                    staffListParams.MenuId, "GetNotificationStaffSearch - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> GetNotificationStaffSearchQueryExecution(SearchStaffListParams staffListParams)
        {
            try
            {
                var query = _context.UserMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<UserMaster, bool>>>
                {
                    c => c.IsDelete == false && c.StaffCategoryId!=1 && c.ActiveStatus=="Active"
                };
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from user in query
                                  join F in _context.Facility on user.DefaultFacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join Dpt in _context.DepartmentMaster on user.DepartmentId equals (int)Dpt.DepartmentId
                                  join PD in _context.DesignationMaster on user.DesignationId equals (int)PD.DesignationId
                                  join SC in _context.StaffCategory on user.StaffCategoryId equals (int)SC.StaffCategoryId
                                  join ET in _context.EmploymentType on user.EmploymentTypeId equals ET.EmploymentTypeId
                                  // Group join for left join between user and UserMaster
                                  join US in _context.UserMaster on user.ModifiedBy equals US.UserId into userModGroup
                                  from US in userModGroup.DefaultIfEmpty() // Left join, US will be null if no match found
                                  select new
                                  {
                                      user,
                                      FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                      DepartmentName = Dpt.DepartmentName,
                                      PrimaryDesignation = PD.DesignationName,
                                      StaffCategoryName = SC.StaffCategoryName,
                                      EmployeeType = ET.EmploymentType,
                                      EditedByName = US != null ? US.UserName : string.Empty
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.user.ModifiedDate).ToListAsync();

                // Handle SecondaryDesignationID split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    // Split the SecondaryDesignationID string, filter out invalid or empty entries
                    var secondaryDesignationIds = r.user.SecondaryDesignationID?.Split(',')
                        .Where(id => !string.IsNullOrWhiteSpace(id) && int.TryParse(id, out _)) // Filter valid numeric strings
                        .Select(int.Parse) // Safely parse them
                        .ToList() ?? new List<int>();

                    // Fetch secondary designations based on IDs
                    var secondaryDesignations = _context.DesignationMaster
                        .Where(SD => secondaryDesignationIds.Contains(SD.DesignationId))
                        .Select(SD => SD.DesignationName)
                        .ToList();

                    return new
                    {
                        r.user.UserId,
                        r.FacilityName,
                        StaffName = r.user.UserName,
                        r.user.EmployeeID,
                        r.DepartmentName,
                        r.PrimaryDesignation,
                        SecondaryDesignation = string.Join(",", secondaryDesignations),
                        r.StaffCategoryName,
                        r.EmployeeType,
                        r.user.MailId,
                        r.user.Dob,
                        r.user.Age,
                        r.user.Gender,
                        r.user.IsPhysician,
                        r.user.Doh,
                        r.user.ActiveStatus,
                        r.user.ADUserLogonName,
                        r.user.IsUserLocked,
                        r.user.IsCreatedByDataSync,
                        r.user.LastLoginDateTime,
                        Added_EditedBy = r.EditedByName,
                        Added_EditedDate = r.user.ModifiedDate,
                        r.user.InActiveDate
                    };
                }).ToList();
              
                var keyword = staffListParams.Keyword?.Trim().ToLower();
                var filteredProcessedResults = processedResults
                .Where(p =>
                string.IsNullOrWhiteSpace(keyword) ||
                (p.StaffName?.ToLower().Contains(keyword) == true) ||
                (p.EmployeeID?.ToLower().Contains(keyword) == true) ||
                (p.PrimaryDesignation?.ToLower().Contains(keyword) == true) ||
                (p.DepartmentName?.ToLower().Contains(keyword) == true) ||
        (p.ActiveStatus?.ToLower().Contains(keyword) == true))
    .ToList();


                return filteredProcessedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, 
                    staffListParams.MenuId, "GetNotificationStaffSearchQueryExecution - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<object>> GetUserAssignmentStaffSearch(SearchStaffListParams staffListParams)
        {
            try
            {
                // Get the query result using the new method
                var queryResult = await GetUserAssignmentStaffSearchQueryExecution(staffListParams);

                var totalRecords = queryResult.Count;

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
                if (staffListParams.PageSize <= 0)
                {
                    staffListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }

                // Calculate pagination
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffListParams.PageSize);

                // Paginate the records
                var paginatedRecords = queryResult
                    .Skip((staffListParams.PageIndex - 1) * staffListParams.PageSize)
                    .Take(staffListParams.PageSize)
                    .Select(r => new
                    {
                        UserId = ((dynamic)r).UserId,
                        StaffName = ((dynamic)r).StaffName,
                        EmployeeId = ((dynamic)r).EmployeeID,
                        Department = ((dynamic)r).DepartmentName,
                        PrimaryDesignation = ((dynamic)r).PrimaryDesignation,
                        Status = ((dynamic)r).ActiveStatus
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
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId,
                    staffListParams.MenuId, "GetUserAssignmentStaffSearch - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> GetUserAssignmentStaffSearchQueryExecution(SearchStaffListParams staffListParams)
        {
            try
            {
                var query = _context.UserMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<UserMaster, bool>>>
                {
                    c => c.IsDelete == false && c.StaffCategoryId!=1 && c.ActiveStatus=="Active"
                };
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from user in query
                                  join F in _context.Facility on user.DefaultFacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join Dpt in _context.DepartmentMaster on user.DepartmentId equals (int)Dpt.DepartmentId
                                  join PD in _context.DesignationMaster on user.DesignationId equals (int)PD.DesignationId
                                  join SC in _context.StaffCategory on user.StaffCategoryId equals (int)SC.StaffCategoryId
                                  join ET in _context.EmploymentType on user.EmploymentTypeId equals ET.EmploymentTypeId
                                  // Group join for left join between user and UserMaster
                                  join US in _context.UserMaster on user.ModifiedBy equals US.UserId into userModGroup
                                  from US in userModGroup.DefaultIfEmpty() // Left join, US will be null if no match found
                                  select new
                                  {
                                      user,
                                      FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                      DepartmentName = Dpt.DepartmentName,
                                      PrimaryDesignation = PD.DesignationName,
                                      StaffCategoryName = SC.StaffCategoryName,
                                      EmployeeType = ET.EmploymentType,
                                      EditedByName = US != null ? US.UserName : string.Empty
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.user.ModifiedDate).ToListAsync();

                // Handle SecondaryDesignationID split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    // Split the SecondaryDesignationID string, filter out invalid or empty entries
                    var secondaryDesignationIds = r.user.SecondaryDesignationID?.Split(',')
                        .Where(id => !string.IsNullOrWhiteSpace(id) && int.TryParse(id, out _)) // Filter valid numeric strings
                        .Select(int.Parse) // Safely parse them
                        .ToList() ?? new List<int>();

                    // Fetch secondary designations based on IDs
                    var secondaryDesignations = _context.DesignationMaster
                        .Where(SD => secondaryDesignationIds.Contains(SD.DesignationId))
                        .Select(SD => SD.DesignationName)
                        .ToList();

                    return new
                    {
                        r.user.UserId,
                        r.FacilityName,
                        StaffName = r.user.UserName,
                        r.user.EmployeeID,
                        r.DepartmentName,
                        r.PrimaryDesignation,
                        SecondaryDesignation = string.Join(",", secondaryDesignations),
                        r.StaffCategoryName,
                        r.EmployeeType,
                        r.user.MailId,
                        r.user.Dob,
                        r.user.Age,
                        r.user.Gender,
                        r.user.IsPhysician,
                        r.user.Doh,
                        r.user.ActiveStatus,
                        r.user.ADUserLogonName,
                        r.user.IsUserLocked,
                        r.user.IsCreatedByDataSync,
                        r.user.LastLoginDateTime,
                        Added_EditedBy = r.EditedByName,
                        Added_EditedDate = r.user.ModifiedDate,
                        r.user.InActiveDate
                    };
                }).ToList();
                var keyword = staffListParams.Keyword?.Trim().ToLower();
                var filteredProcessedResults = processedResults
                .Where(p =>
                string.IsNullOrWhiteSpace(keyword) ||
                (p.StaffName?.ToLower().Contains(keyword) == true) ||
                (p.EmployeeID?.ToLower().Contains(keyword) == true) ||
                (p.PrimaryDesignation?.ToLower().Contains(keyword) == true) ||
                (p.DepartmentName?.ToLower().Contains(keyword) == true) ||
        (p.ActiveStatus?.ToLower().Contains(keyword) == true))
    .ToList();


                return filteredProcessedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, 
                    staffListParams.MenuId, "GetUserAssignmentStaffSearchQueryExecution - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<object>> GetReportGeneratorStaffSearch(SearchStaffListParams staffListParams)
        {
            try
            {
                // Get the query result using the new method
                var queryResult = await GetReportGeneratorStaffSearchQueryExecution(staffListParams);

                var totalRecords = queryResult.Count;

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
                if (staffListParams.PageSize <= 0)
                {
                    staffListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }

                // Calculate pagination
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffListParams.PageSize);

                // Paginate the records
                var paginatedRecords = queryResult
                    .Skip((staffListParams.PageIndex - 1) * staffListParams.PageSize)
                    .Take(staffListParams.PageSize)
                    .Select(r => new
                    {
                        UserId = ((dynamic)r).UserId,
                        StaffName = ((dynamic)r).StaffName,
                        EmployeeId = ((dynamic)r).EmployeeID,
                        Department = ((dynamic)r).DepartmentName,
                        PrimaryDesignation = ((dynamic)r).PrimaryDesignation,
                        Status = ((dynamic)r).ActiveStatus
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
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId,
                    staffListParams.MenuId, "GetReportGeneratorStaffSearch - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> GetReportGeneratorStaffSearchQueryExecution(SearchStaffListParams staffListParams)
        {
            try
            {
                var query = _context.UserMaster.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<UserMaster, bool>>>
                {
                    c => c.IsDelete == false && c.StaffCategoryId!=1 && c.ActiveStatus=="Active"
                };
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from user in query
                                  join F in _context.Facility on user.DefaultFacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join Dpt in _context.DepartmentMaster on user.DepartmentId equals (int)Dpt.DepartmentId
                                  join PD in _context.DesignationMaster on user.DesignationId equals (int)PD.DesignationId
                                  join SC in _context.StaffCategory on user.StaffCategoryId equals (int)SC.StaffCategoryId
                                  join ET in _context.EmploymentType on user.EmploymentTypeId equals ET.EmploymentTypeId
                                  // Group join for left join between user and UserMaster
                                  join US in _context.UserMaster on user.ModifiedBy equals US.UserId into userModGroup
                                  from US in userModGroup.DefaultIfEmpty() // Left join, US will be null if no match found
                                  select new
                                  {
                                      user,
                                      FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                      DepartmentName = Dpt.DepartmentName,
                                      PrimaryDesignation = PD.DesignationName,
                                      StaffCategoryName = SC.StaffCategoryName,
                                      EmployeeType = ET.EmploymentType,
                                      EditedByName = US != null ? US.UserName : string.Empty
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.user.ModifiedDate).ToListAsync();

                // Handle SecondaryDesignationID split and fetch related designations
                var processedResults = resultList.Select(r =>
                {
                    // Split the SecondaryDesignationID string, filter out invalid or empty entries
                    var secondaryDesignationIds = r.user.SecondaryDesignationID?.Split(',')
                        .Where(id => !string.IsNullOrWhiteSpace(id) && int.TryParse(id, out _)) // Filter valid numeric strings
                        .Select(int.Parse) // Safely parse them
                        .ToList() ?? new List<int>();

                    // Fetch secondary designations based on IDs
                    var secondaryDesignations = _context.DesignationMaster
                        .Where(SD => secondaryDesignationIds.Contains(SD.DesignationId))
                        .Select(SD => SD.DesignationName)
                        .ToList();

                    return new
                    {
                        r.user.UserId,
                        r.FacilityName,
                        StaffName = r.user.UserName,
                        r.user.EmployeeID,
                        r.DepartmentName,
                        r.PrimaryDesignation,
                        SecondaryDesignation = string.Join(",", secondaryDesignations),
                        r.StaffCategoryName,
                        r.EmployeeType,
                        r.user.MailId,
                        r.user.Dob,
                        r.user.Age,
                        r.user.Gender,
                        r.user.IsPhysician,
                        r.user.Doh,
                        r.user.ActiveStatus,
                        r.user.ADUserLogonName,
                        r.user.IsUserLocked,
                        r.user.IsCreatedByDataSync,
                        r.user.LastLoginDateTime,
                        Added_EditedBy = r.EditedByName,
                        Added_EditedDate = r.user.ModifiedDate,
                        r.user.InActiveDate
                    };
                }).ToList();
                var keyword = staffListParams.Keyword?.Trim().ToLower();
                var filteredProcessedResults = processedResults
                .Where(p =>
                string.IsNullOrWhiteSpace(keyword) ||
                (p.StaffName?.ToLower().Contains(keyword) == true) ||
                (p.EmployeeID?.ToLower().Contains(keyword) == true) ||
                (p.PrimaryDesignation?.ToLower().Contains(keyword) == true) ||
                (p.DepartmentName?.ToLower().Contains(keyword) == true) ||
        (p.ActiveStatus?.ToLower().Contains(keyword) == true))
    .ToList();


                return filteredProcessedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, 
                    staffListParams.MenuId, "GetReportGeneratorStaffSearchQueryExecution - Repository", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                throw;
            }
        }

        #endregion

        #region Merge User
        public async Task<MergeUserSave> MergeUser(MergeUserSave mergeUserSave)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();            
            try
            {
                var fromUser = await _context.UserMaster.Where(x => x.UserId == mergeUserSave.FromUserId).FirstOrDefaultAsync();
                var toUser = await _context.UserMaster.Where(x => x.UserId == mergeUserSave.ToUserId).FirstOrDefaultAsync();
                var stagingUser = await _context.User_ADStaging.Where(x => x.EmployeeId == fromUser.EmployeeID).FirstOrDefaultAsync();

                long eventId = _eventLogService.LogEvent((long)mergeUserSave.FacilityId, "", mergeUserSave.ModuleId, mergeUserSave.MenuId, "Update", $"{fromUser.UserName} User is Merged to {toUser.UserName}", mergeUserSave.LoginUserId);
                if (fromUser == null || toUser == null)
                {

                    return null; // User not found
                }

                fromUser.ADUserLogonName = toUser.ADUserLogonName; fromUser.EmployeeID = toUser.EmployeeID; fromUser.Doh = toUser.Doh;
                fromUser.UserName = toUser.UserName; fromUser.MailId = toUser.MailId; fromUser.DefaultFacilityId = toUser.DefaultFacilityId;
                fromUser.DepartmentId = toUser.DepartmentId; fromUser.DesignationId = toUser.DesignationId; fromUser.Dob = toUser.Dob;
                fromUser.ActiveStatus = toUser.ActiveStatus; fromUser.InActiveDate = toUser.InActiveDate; fromUser.ModifiedBy = mergeUserSave.LoginUserId;
                fromUser.ModifiedDate = DateTime.Now;

                toUser.IsDelete = true;

                UserMergeLog userMergeLog = new UserMergeLog();
                userMergeLog.FacilityId = mergeUserSave.FacilityId; userMergeLog.FromUserId = mergeUserSave.FromUserId;
                userMergeLog.ToUserId = mergeUserSave.ToUserId; userMergeLog.Remarks = mergeUserSave.Remarks;
                userMergeLog.CreatedBy = mergeUserSave.LoginUserId; userMergeLog.CreatedDate = DateTime.Now;

                _context.UserMergeLog.Add(userMergeLog);
                _context.UserMaster.Update(fromUser);
                _context.UserMaster.Update(toUser);

                if (stagingUser != null)
                    _context.User_ADStaging.Remove(stagingUser);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return mergeUserSave;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(mergeUserSave.ModuleId, mergeUserSave.MenuId, "MergeUser - Repository", ex.Message, ex.StackTrace, mergeUserSave.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }
        #endregion
    }
}
