using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class ApplicationRoleService : IApplicationRoleService
    {
        private readonly IApplicationRoleRepo _applicationRoleRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public ApplicationRoleService(AppDbContext context, IApplicationRoleRepo applicationRoleRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _applicationRoleRepository = applicationRoleRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        
        public async Task<Result> GetAllRoles(RoleListParams roleListParams)
        {
            try
            {

                var paginatedResponse = await _applicationRoleRepository.GetAllRoles(roleListParams);
                var responseMessage = "";
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(roleListParams.HeaderFacilityId, "", roleListParams.ModuleId, roleListParams.MenuId, "Get All Roles", "Searched for all Application Roles", roleListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(roleListParams.ModuleId, roleListParams.MenuId, "GetAllRoles - Service", ex.Message, ex.StackTrace, roleListParams.LoginUserId);
                return new Result
                {
                    Message = "An error occurred while retrieving Application Roles",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetRoleById(int RoleId, long LoginUserId, int MenuId)
        {
            var roleName =await _context.ApplicationRole.FindAsync(RoleId);

            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            long DefaultFacility = await (from um in _context.UserMaster
          .Where(u => u.UserId == LoginUserId)
                                          select (long)um.DefaultFacilityId).FirstOrDefaultAsync();
            try
            {
            var roleList = await _applicationRoleRepository.GetRoleById(RoleId, LoginUserId, MenuId, moduleId);
            if (roleList == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = null
                };
            }
                await _eventLogService.LogEventAsync(DefaultFacility, "",moduleId, MenuId, "Get Role By Id", $"Searched for Application Role -  {roleName} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = roleList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Get Role By Id", $"Search By Id - {roleName}", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateApplicationRole(MM_ApplicationRole mM_ApplicationRole)
        {
            try
            {
                // Check for existing Role
                var existingRole = await _context.ApplicationRole.Where(x => x.IsDelete == false && x.ApplicationRole == mM_ApplicationRole.ApplicationRole).FirstOrDefaultAsync();

                if (existingRole != null)
                {
                    return new Result
                    {

                        Status = Status.Success,
                        Message =  existingRole.ApplicationRole +" - "+Message.Exist ,
                        Data = existingRole.ApplicationRole
                    };
                }
                long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == mM_ApplicationRole.LoginUserId)
                select (long)um.DefaultFacilityId).FirstOrDefaultAsync();

                var createdRole = await _applicationRoleRepository.CreateApplicationRole(mM_ApplicationRole);

                long eventId = _eventLogService.LogEvent(DefaultFacility, "",mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "Create", $"Created Application Role: {mM_ApplicationRole.ApplicationRole}", mM_ApplicationRole.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Add,
                    Data = new { mM_ApplicationRole.RoleId, mM_ApplicationRole.ApplicationRole }
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "CreateApplicationRole - Service", "Create Application Role", ex.Message, mM_ApplicationRole.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateApplicationRole(MM_ApplicationRole mM_ApplicationRole)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Step 1: Fetch existing Application Role
                var existingRole = await _context.ApplicationRole.FindAsync(mM_ApplicationRole.RoleId);
                if (existingRole == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                var oldroledata = existingRole.Clone();
                // Step 3: Delegate the update to the repository
                var result = await _applicationRoleRepository.UpdateApplicationRole(mM_ApplicationRole);

                //_context.Entry(existingRole).CurrentValues.SetValues(mM_ApplicationRole);
                //_context.Entry(existingRole).State = EntityState.Modified;

                // Step 4: Capture audit logs only once the repository updates are done
                //_context.AddAuditLogs(eventId, mM_ApplicationRole.LoginUserId);
                await _context.SaveChangesAsync();

                // Step 5: Commit transaction
                await transaction.CommitAsync();
                long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == mM_ApplicationRole.LoginUserId)
                                              select (long)um.DefaultFacilityId).FirstOrDefaultAsync();
                // Step 2: Log the update event
                long eventId = _eventLogService.LogEvent(DefaultFacility, "", mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "Update", $"Updated Application Role for {mM_ApplicationRole.ApplicationRole}", mM_ApplicationRole.LoginUserId);
                _context.AddAuditLogs(eventId, DefaultFacility, "", mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, mM_ApplicationRole.LoginUserId, oldroledata, mM_ApplicationRole);
                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Update,
                    Data = new { mM_ApplicationRole.RoleId, mM_ApplicationRole.ApplicationRole }
                };
            }
            catch (Exception ex)
            {
                // Rollback transaction in case of an error
                await transaction.RollbackAsync();

                // Log the error
                await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "UpdateApplicationRole - Service", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteApplicationRole(int RoleId, long LoginUserId, int MenuId)
        {
            // Step 1: Check if the Application Role exists
            var existingRole = await _context.ApplicationRole.FindAsync(RoleId);
            if (existingRole == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = null
                };
            }

            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            long DefaultFacility = await (from um in _context.UserMaster
            .Where(u => u.UserId == LoginUserId)
            select (long)um.DefaultFacilityId).FirstOrDefaultAsync();

            try
            {

                // Step 2: Call the repository to delete the Application Role
                var result = await _applicationRoleRepository.DeleteApplicationRole(RoleId, LoginUserId, moduleId, MenuId);

                // Step 3: Log the delete event
                long eventId = _eventLogService.LogEvent(DefaultFacility, "",moduleId, MenuId, "Delete", $"Deleted Application Role - {existingRole.ApplicationRole}", (int)LoginUserId );

                // Step 4: Return success result
                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Delete,
                    Data = new { RoleId }
                };
            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteApplicationRole - Service", ex.Message, ex.StackTrace, (int)LoginUserId);

                // Return failure result
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetApplicationRolesSearch(RoleListSearchParams roleListParams)
        {
            try
            {

                var paginatedResponse = await _applicationRoleRepository.GetApplicationRolesSearch(roleListParams);
                var responseMessage = "";
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(roleListParams.HeaderFacilityId, "", roleListParams.ModuleId, roleListParams.MenuId, "GetApplicationRolesSearch", "Searched for Application Roles", roleListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(roleListParams.ModuleId, roleListParams.MenuId, "GetApplicationRolesSearch - Service", ex.Message, ex.StackTrace, roleListParams.LoginUserId);
                return new Result
                {
                    Message = "An error occurred while retrieving Application Roles",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        // ----------------------- Map Application Role  -------------------------//

        public async Task<Result> GetRoleCategoryMapping( long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
                var roleList = await _applicationRoleRepository.GetRoleCategoryMapping(LoginUserId, MenuId, moduleId);
                if (roleList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == LoginUserId)
                 select (long)um.DefaultFacilityId).FirstOrDefaultAsync();
                await _eventLogService.LogEventAsync(DefaultFacility, "",moduleId, MenuId, "Get Application Role Mapping", "Viewed the ApplicationRole Mapping Screen ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = roleList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Get Application Role Mapping - Service", "Get Application Role Mapping", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateRoleCategoryMapping(MM_ApplicatoinRoleCategoryMapping mM_ApplicatoinRoleCategoryMapping)
        {
            try
            {

                var staffCategoryName = await _context.StaffCategory.Where(x => x.StaffCategoryId == mM_ApplicatoinRoleCategoryMapping.StaffCategoryId).Select(x=> x.StaffCategoryName).FirstOrDefaultAsync();
                var existingRolecat = await _context.ApplicatoinRoleCategoryMapping.Where(x => x.IsDelete == false && x.StaffCategoryId == mM_ApplicatoinRoleCategoryMapping.StaffCategoryId).FirstOrDefaultAsync();
                var createdRole = await _applicationRoleRepository.UpdateRoleCategoryMapping(mM_ApplicatoinRoleCategoryMapping);

                var oldrolecatdata = existingRolecat.Clone();

                long eventId = _eventLogService.LogEvent(mM_ApplicatoinRoleCategoryMapping.FacilityId, "",mM_ApplicatoinRoleCategoryMapping.ModuleId, mM_ApplicatoinRoleCategoryMapping.MenuId, "Update", $"Application Role Mapped for : {staffCategoryName} Staff Category", mM_ApplicatoinRoleCategoryMapping.LoginUserId);
                _context.AddAuditLogs(eventId, mM_ApplicatoinRoleCategoryMapping.FacilityId, "", mM_ApplicatoinRoleCategoryMapping.ModuleId, mM_ApplicatoinRoleCategoryMapping.MenuId, mM_ApplicatoinRoleCategoryMapping.LoginUserId, oldrolecatdata, mM_ApplicatoinRoleCategoryMapping);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Update,
                    Data = new { mM_ApplicatoinRoleCategoryMapping.RoleId, mM_ApplicatoinRoleCategoryMapping.StaffCategoryName }
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mM_ApplicatoinRoleCategoryMapping.ModuleId, mM_ApplicatoinRoleCategoryMapping.MenuId, "UpdateRoleCategoryMapping - Service", "Application Role Mapped with Staff Category", ex.Message, mM_ApplicatoinRoleCategoryMapping.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(RoleListParams roleListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(1, "", roleListParams.ModuleId, roleListParams.MenuId, "DownloadData", "Initiated Application role records download", roleListParams.LoginUserId);

                // Fetch query results
                var records = await _applicationRoleRepository.DownloadData(roleListParams);

                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == roleListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == roleListParams.HeaderFacilityId
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == roleListParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 9
                                                            && !string.IsNullOrEmpty(lr.TableColumnMapping)
                                                            && pu.ScreenSection != "Search"
                                                      select new
                                                      {
                                                          lr.FieldEnglishLabel,
                                                          lr.TableColumnMapping,
                                                          IsShow = pu.IsShow ?? true // Convert nullable bool to non-nullable
                                                      })
                                 .Distinct()
                                 .ToListAsync();
                    var formattedMapping = labelResourceMapping
                    .Select(lr => (lr.TableColumnMapping, lr.FieldEnglishLabel, lr.IsShow))
                    .ToList();

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company,UserName, formattedMapping);
                        fileBytes = pdfFile.FileContents;
                        mimeType = PDFDownload.PdfMimeType;
                        fileExtension = "pdf";
                    }
                    else // Default to Excel
                    {
                        var excelFile = ExcelDownload.GenerateExcelFile(records, formattedMapping);
                        fileBytes = excelFile.FileContents;
                        mimeType = ExcelDownload.ExcelMimeType;
                        fileExtension = "xlsx";
                    }
                    long eventId = _eventLogService.LogEvent(roleListParams.HeaderFacilityId, "", roleListParams.ModuleId, roleListParams.MenuId, "Download", $"Application Role Mapped Category downloaded as {downloadType}", roleListParams.LoginUserId);
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.FileSuccess,
                        Data = new { fileBytes, mimeType, fileExtension }
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = null
                    };
                }
            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(roleListParams.ModuleId, roleListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, roleListParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

    }

}
