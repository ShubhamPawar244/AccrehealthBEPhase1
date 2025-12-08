using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using OfficeOpenXml;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using System.IO;
using Microsoft.AspNetCore.Http;
using ClosedXML;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepo _staffRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IEmploymentTypeRepo _employmentTypeRepository;
        private readonly IStaffCategoryRepo _staffCategoryRepository;
        private readonly IPhysicianLevelRepo _physicianLevelRepository;
        private readonly IEmployeeSubTypeRepo _employeeSubTypeRepository;
        

        public StaffService(AppDbContext context, IStaffRepo staffRepository, IErrorLogService errorLogService, IEventLogService eventLogService, IEmploymentTypeRepo employmentTypeRepository, IStaffCategoryRepo staffCategoryRepository, IPhysicianLevelRepo physicianLevelRepository, IEmployeeSubTypeRepo employeeSubTypeRepository)
        {
            _context = context;
            _staffRepository = staffRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _employmentTypeRepository = employmentTypeRepository;
            _staffCategoryRepository = staffCategoryRepository;
            _physicianLevelRepository = physicianLevelRepository;
            _employeeSubTypeRepository = employeeSubTypeRepository;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public async Task<Result> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
               

                var staffList = await _staffRepository.PageLoadData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                //await _eventLogService.LogEventAsync(HeaderFacilityId, "", moduleId, (int)MenuId, "PageLoadData", "Staff Master Page Load", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = staffList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "Staff", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> GetAllStaff(StaffListParams staffListParams)
        {
            try
            {

                
                var paginatedResponse = await _staffRepository.GetAllStaff(staffListParams);
                await _eventLogService.LogEventAsync(staffListParams.HeaderFacility, "", staffListParams.ModuleId, staffListParams.MenuId, "GetAllStaff", "Viewed the Staff Master screen", staffListParams.LoginUserId);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.Fetch,
                        Data = paginatedResponse
                    };
                }

            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetAllStaff", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return new Result
                {
                    Message = "An error occurred while retrieving Staffs",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        
        public async Task<Result> CreateStaff(UserMaster userMaster)
        {
            try
            {
                // Check both: IsSameEmail flag and MailId existence in one query
                var existingUser = await (
                    from gc in _context.GroupConfig
                    where gc.IsDelete == false && gc.IsSameEmail == false
                    from um in _context.UserMaster
                        .Where(u => u.MailId == userMaster.MailId && u.IsDelete == false)
                        .DefaultIfEmpty()
                    select um
                ).FirstOrDefaultAsync();

                // If IsSameEmail is false and the MailId exists
                if (existingUser != null)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = userMaster.MailId +" - "+ Message.Exist,
                        Data = null
                    };
                }

                // Check for duplicate EmployeeID
                var existingEmployeeId = await _context.UserMaster
                    .AnyAsync(u => u.EmployeeID == userMaster.EmployeeID && u.IsDelete == false);

                if (existingEmployeeId)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = userMaster.EmployeeID + " - " + Message.Exist,
                        Data = null
                    };
                }
                // Check for duplicate AD LogonID
                var existingADLoginId = await _context.UserMaster
                    .AnyAsync(u => !string.IsNullOrEmpty(u.ADUserLogonName)
                     && u.ADUserLogonName == userMaster.ADUserLogonName
                     && u.IsDelete == false);

                if (existingADLoginId)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = userMaster.ADUserLogonName + " - " + Message.Exist,
                        Data = null
                    };
                }
                //Calculate Age
                var dob = userMaster.Dob;
                if (dob.HasValue) // Check if dob is not null
                {
                    var today = DateTime.Today;
                    var age = today.Year - dob.Value.Year;

                    // Adjust if the birthday hasn't occurred yet this year
                    if (dob.Value.Date > today.AddYears(-age))
                    {
                        age--;
                    }
                    userMaster.Age = age;
                }
                //Generate default password 
                var pwd = Encoding.UTF8.GetBytes(GeneratePassword());
                userMaster.Password = Convert.ToBase64String(pwd);

                // Proceed with staff creation if validation passes
                var createStaff = await _staffRepository.CreateStaff(userMaster);

                // Log the creation event
                long eventId = _eventLogService.LogEvent((long)userMaster.DefaultFacilityId, "", userMaster.ModuleId, userMaster.MenuId, "Create", $"Created Staff: {userMaster.UserName}", userMaster.LoginUserId);

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Add,
                    Data = userMaster
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(userMaster.ModuleId, userMaster.MenuId, "Staff", "Create Staff - Service", ex.Message, userMaster.LoginUserId);
                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                };
            }
        }
        public static string GeneratePassword(int length = 8)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            Random random = new Random();

            return new string(Enumerable.Range(0, length)
                                        .Select(_ => validChars[random.Next(validChars.Length)])
                                        .ToArray());
        }
        public async Task<Result> UpdateStaff(UserMaster userMaster)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingUser = await _context.UserMaster.FindAsync(userMaster.UserId);
                if (existingUser == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = userMaster
                    };
                }

                var existingUserMail = await (
                        from gc in _context.GroupConfig
                        where gc.IsDelete == false && gc.IsSameEmail == false
                        from um in _context.UserMaster
                            .Where(u => u.MailId == userMaster.MailId && u.IsDelete == false && u.UserId != userMaster.UserId)
                            .DefaultIfEmpty()
                        select um
                    ).FirstOrDefaultAsync();

                // If IsSameEmail is false and the MailId exists
                if (existingUserMail != null)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = userMaster.MailId + " - " + Message.Exist,
                        Data = null
                    };
                }

                // Check for duplicate AD LogonID
                var existingADLoginId = await _context.UserMaster
                    .AnyAsync(u => !string.IsNullOrEmpty(u.ADUserLogonName)
                     && u.ADUserLogonName == userMaster.ADUserLogonName
                     && u.IsDelete == false && u.UserId != userMaster.UserId);

                if (existingADLoginId)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = userMaster.ADUserLogonName + " - " + Message.Exist,
                        Data = null
                    };
                }

                //For Event Log
                var olduserdata = existingUser.Clone();
                // Calculate Age
                var dob = userMaster.Dob;
                if (dob.HasValue)
                {
                    var today = DateTime.Today;
                    var age = today.Year - dob.Value.Year;
                    if (dob.Value.Date > today.AddYears(-age)) age--;
                    userMaster.Age = age;
                }

                // Inactive status handling
                if (userMaster.ActiveStatus.ToLower() == "inactive" && existingUser.InActiveDate == null)
                {
                    userMaster.InActiveDate = DateTime.Now;
                }
                var existingStaffCategoryId = existingUser.StaffCategoryId;
                var existingDefaultFacilityId = existingUser.DefaultFacilityId;

                // Preserve unmodifiable fields
                userMaster.LastLoginDateTime = existingUser.LastLoginDateTime;
                userMaster.IsUserLocked = existingUser.IsUserLocked;
                userMaster.IsCreatedByDataSync = existingUser.IsCreatedByDataSync;
                userMaster.Password = existingUser.Password;
                userMaster.IsDelete = existingUser.IsDelete;
                userMaster.CreatedBy = existingUser.CreatedBy;
                userMaster.CreatedDate = existingUser.CreatedDate;
                userMaster.ModifiedBy = userMaster.LoginUserId;
                userMaster.ModifiedDate = DateTime.Now;
                if (!userMaster.FormBuilderData.IsNullOrEmpty())
                {
                    if (userMaster.FormBuilderData.Count > 0)
                        userMaster.FormData = JsonConvert.SerializeObject(userMaster.FormBuilderData);
                }
                
                // Update existing user
                _context.Entry(existingUser).CurrentValues.SetValues(userMaster);
                _context.Entry(existingUser).State = EntityState.Modified;
               
                await _context.SaveChangesAsync();

               
                // Handle StaffCategoryId change and update UserAssignment
                if (existingStaffCategoryId != userMaster.StaffCategoryId)
                {
                    var existingRoleIds = await _context.ApplicatoinRoleCategoryMapping
                    .Where(x => x.StaffCategoryId == existingStaffCategoryId)
                    .Select(x => x.RoleId)
                    .FirstOrDefaultAsync();
                    var roleIds = await _context.ApplicatoinRoleCategoryMapping
                        .Where(x => x.StaffCategoryId == userMaster.StaffCategoryId)
                        .Select(x => x.RoleId)
                        .FirstOrDefaultAsync();

                    if (!string.IsNullOrEmpty(roleIds))
                    {
                        // Mark existing assignments as deleted
                        // Split the existingRoleIds string into a list of integers
                        var existingRoleIdList = existingRoleIds.Split(',').Select(int.Parse).ToList();

                        // Prepare parameters
                        var parameters = new List<object>();
                        for (int i = 0; i < existingRoleIdList.Count; i++)
                        {
                            parameters.Add(new SqlParameter($"@RoleId{i}", existingRoleIdList[i]));
                        }

                        // Add parameters for UserId and other values
                        parameters.Add(new SqlParameter("@UserId", userMaster.UserId));
                        parameters.Add(new SqlParameter("@LoginUserId", userMaster.LoginUserId));
                        parameters.Add(new SqlParameter("@ModifiedDate", DateTime.Now));

                        // Create the dynamic SQL query with placeholders
                        var sqlQuery = $@"
                        UPDATE tbl_MM_UserAssignment
                        SET IsDelete = 1, ModifiedBy = @LoginUserId, ModifiedDate = @ModifiedDate
                        WHERE RoleId IN ({string.Join(",", existingRoleIdList.Select((r, i) => $"@RoleId{i}"))}) AND UserId = @UserId";

                        // Execute the query with parameters
                        await _context.Database.ExecuteSqlRawAsync(sqlQuery, parameters.ToArray());

                        // Split roleIds and insert new records
                        var roleIdList = roleIds.Split(',').Select(x => int.Parse(x.Trim())).ToList();

                        foreach (var roleId in roleIdList)
                        {
                            var userAssignment = new MM_UserAssignment
                            {
                                UserId = userMaster.UserId,
                                RoleId = roleId,
                                DefaultFacilityId = userMaster.DefaultFacilityId,
                                AdditionalFacilityId = null,
                                CreatedBy = userMaster.LoginUserId,
                                CreatedDate = DateTime.Now,
                                ModifiedBy = userMaster.LoginUserId,
                                ModifiedDate = DateTime.Now,
                                IsDelete = false
                            };

                            _context.UserAssignment.Add(userAssignment);
                        }

                        await _context.SaveChangesAsync();

                       
                    }
                }

                //If DefaultFacilityId modified
                if (existingDefaultFacilityId != userMaster.DefaultFacilityId)
                {
                    await _context.Database.ExecuteSqlRawAsync(
                    "UPDATE tbl_MM_UserAssignment SET DefaultFacilityId = {0} where UserId = {1}", userMaster.DefaultFacilityId, userMaster.UserId);
                }
                //Update Department HOD in Department Master
                if (!userMaster.DepartmentHod.IsNullOrEmpty())
                {
                    await _context.Database.ExecuteSqlRawAsync(
                    "UPDATE tbl_MM_Department SET HODId = {0} where HODId = {1}", "0", userMaster.UserId);
                    var departmentHodList = userMaster.DepartmentHod.Split(',').Select(d => int.Parse(d.Trim())).ToList();
                    foreach (var deptId in departmentHodList)
                    {
                        var existingDepartment = _context.DepartmentMaster.Where(dp => dp.DepartmentId == deptId).FirstOrDefault();
                        if (existingDepartment != null && existingDepartment.HodId!=userMaster.UserId)
                        {
                            existingDepartment.HodId = userMaster.UserId;
                            _context.DepartmentMaster.Update(existingDepartment);
                            await _context.SaveChangesAsync();
                        }
                    }

                }
                if (userMaster.DepartmentHod.IsNullOrEmpty() && !olduserdata.DepartmentHod.IsNullOrEmpty())
                {
                        var existingDepartment = await _context.DepartmentMaster.Where(dp => dp.HodId == userMaster.UserId).ToListAsync();
                    if (existingDepartment != null)
                    {
                        foreach (var deptRecord in existingDepartment)
                        {
                            deptRecord.HodId = 0;
                            _context.DepartmentMaster.Update(deptRecord);
                            await _context.SaveChangesAsync();
                        }
                            //await _context.Database.ExecuteSqlRawAsync(
                            //"UPDATE tbl_MM_Department SET HODId = {0} where HODId = {1}", "0", userMaster.UserId);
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
                //Removing Department Incharge in Department Master for non mapped departments
                if (((userMaster.DepartmentIncharge != olduserdata.DepartmentIncharge) && (!userMaster.DepartmentIncharge.IsNullOrEmpty()) && (!olduserdata.DepartmentIncharge.IsNullOrEmpty())))
                {
                    var departmentInchargeList = userMaster.DepartmentIncharge.Split(',').Select(d => long.Parse(d.Trim())).ToList();
                    var existingUserList = olduserdata.DepartmentIncharge.Split(',').Select(long.Parse).ToList();
                    var nonMatchingList = existingUserList.Except(departmentInchargeList).ToList();
                    foreach (var deptId in nonMatchingList)
                    {
                        var existingDepartment = _context.DepartmentMaster.Where(dp => dp.DepartmentId == deptId).FirstOrDefault();
                        if (existingDepartment != null)
                        {
                            var deptIncharge = existingDepartment.InCharge;
                            if (!deptIncharge.IsNullOrEmpty())
                            {
                                var newInchargeList = "";
                                var deptInchargeList = deptIncharge.Split(',').Select(i => long.Parse(i.Trim())).ToList();
                                foreach (var inchargeCounter in deptInchargeList)
                                {
                                    if (inchargeCounter != userMaster.UserId)
                                    {
                                        if (newInchargeList != "")
                                            newInchargeList = newInchargeList + "," + inchargeCounter.ToString();
                                        else
                                            newInchargeList = inchargeCounter.ToString();
                                    }
                                }
                                existingDepartment.InCharge = newInchargeList;
                            }
                            _context.DepartmentMaster.Update(existingDepartment);
                            await _context.SaveChangesAsync();
                        }
                    }
                }

                //Update Department Incharge if Latest incharge marked as empty but already department mapped
                if (userMaster.DepartmentIncharge.IsNullOrEmpty() && !olduserdata.DepartmentIncharge.IsNullOrEmpty())
                {
                    var departmentInchargeList = olduserdata.DepartmentIncharge.Split(',').Select(d => long.Parse(d.Trim())).ToList();
                    foreach (var deptId in departmentInchargeList)
                    {
                        var existingDepartment = _context.DepartmentMaster.Where(dp => dp.DepartmentId == deptId).FirstOrDefault();
                        if (existingDepartment != null)
                        {
                            var deptIncharge = existingDepartment.InCharge;
                            if (!deptIncharge.IsNullOrEmpty())
                            {
                                var deptInchargeList = deptIncharge.Split(',').Select(i => long.Parse(i.Trim())).ToList();
                                var newInchargeRecord = "";
                                foreach (var individualUser in deptInchargeList)
                                {
                                    if (individualUser != userMaster.UserId)
                                    {
                                        if(newInchargeRecord!="")
                                        newInchargeRecord = newInchargeRecord + "," + individualUser.ToString();
                                        else
                                        newInchargeRecord = individualUser.ToString();
                                    }
                                }
                                existingDepartment.InCharge = newInchargeRecord;

                            }
                            _context.DepartmentMaster.Update(existingDepartment);
                            await _context.SaveChangesAsync();
                        }
                    }

                }
                await transaction.CommitAsync();
                // Log the update event
                long eventId = _eventLogService.LogEvent((long)existingDefaultFacilityId, "", userMaster.ModuleId, userMaster.MenuId, "Update", $"Update Staff button clicked : {userMaster.UserName}", userMaster.LoginUserId);
                _context.AddAuditLogs(eventId, (long)existingDefaultFacilityId, "", userMaster.ModuleId, userMaster.MenuId, userMaster.LoginUserId, olduserdata, userMaster);

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = userMaster
                };
            }
            catch (Exception ex)
            {
                // Rollback transaction on exception
                await transaction.RollbackAsync();

                // Log the error
                await _errorLogService.LogErrorAsync(userMaster.ModuleId, userMaster.MenuId, "Update Staff", ex.Message, ex.StackTrace, userMaster.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> DeleteStaff(long UserId, long LoginUserId, int MenuId)
        {
            var existingUser = await (from um in _context.UserMaster
                    .Where(u => u.UserId == UserId)
                    .DefaultIfEmpty()
                                      select um
            ).FirstOrDefaultAsync();

            if (existingUser == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = UserId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string userName = await (from um in _context.UserMaster
               .Where(u => u.UserId == UserId)
                                         select um.UserName).FirstOrDefaultAsync();

                await _staffRepository.DeleteStaff(UserId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent((long)existingUser.DefaultFacilityId, "",moduleId, MenuId, "Delete", $"Deleted Staff - {userName}", (int)LoginUserId);

              //  _context.AddAuditLogs(eventId, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = UserId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Staff", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffById(long UserId, long LoginUserId, int MenuId)
        {
            var existingUser = await (from um in _context.UserMaster
           .Where(u => u.UserId == UserId)
           .DefaultIfEmpty() select um).FirstOrDefaultAsync();

            if (existingUser == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = UserId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string userName = await (from um in _context.UserMaster
                .Where(u => u.UserId == UserId)
                                         select um.UserName).FirstOrDefaultAsync();              

                var staffList = await _staffRepository.GetStaffbyID(UserId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync((long)existingUser.DefaultFacilityId, "",moduleId, MenuId, "Get Staff By Id", $"Searched for Staff - {userName}", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = staffList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Staff", "Get By Staff Id - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> DownloadData(StaffListParams staffListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync((long)staffListParams.HeaderFacility, "",staffListParams.ModuleId, staffListParams.MenuId, "DownloadData", "Initiated Staff records download", staffListParams.LoginUserId);

                // Fetch query results
                var records = await _staffRepository.DownloadData(staffListParams, downloadType);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == staffListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == staffListParams.HeaderFacility
                                     select new {Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName=await _context.UserMaster.Where(x => x.UserId == staffListParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 8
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
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName, formattedMapping);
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
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, staffListParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }


        public async Task<Result> GetStaffUnlockList(long MenuId, long LoginUserId)
        {
            var existingUser = await (from um in _context.UserMaster
           .Where(u => u.IsUserLocked == true && u.IsDelete == false)
           .DefaultIfEmpty() select um).FirstOrDefaultAsync();

            if (existingUser == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null

                };
            }
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                       select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
                await _eventLogService.LogEventAsync((long)existingUser.DefaultFacilityId, "",moduleId, (int)MenuId, "Get Staff Unlock List", "Viewed Staff Unlock List ", (int)LoginUserId);

                var staffList = await _staffRepository.GetStaffUnlockList(LoginUserId, moduleId, (int)MenuId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = staffList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "Staff", "GetStaffUnlockList - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UnlockStaff(UserUnlockList userUnlockList)
        {
            try
            {
                var userName = await _context.UserMaster
                                             .Where(u => u.UserId == userUnlockList.UserId)
                                             .Select(u => u.UserName)
                                             .FirstOrDefaultAsync();
                if (userName == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = userUnlockList
                    };
                }
                var staffList = await _staffRepository.UnlockStaff(userUnlockList);
                await _eventLogService.LogEventAsync(2, "",userUnlockList.ModuleId, userUnlockList.MenuId, "Unlock Staff", $"Staff Unlocked - {userName} ", userUnlockList.LoginUserId);
                return new Result
                {
                    Message = $"{userName} Unlocked successfully",
                    Status = Status.Success,
                    Data = userUnlockList
                };

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(userUnlockList.ModuleId, userUnlockList.MenuId, "UnlockStaff - Service", ex.Message, ex.StackTrace, userUnlockList.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetImportData(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var staffData = await _staffRepository.GetStaffStagingDataAsync(fromDate, toDate);

                if (staffData == null || !staffData.Any())
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Project only the required columns
                var projectedData = staffData.Select(x => new
                {
                    FileName = x.FileName,
                    DateTime = x.DateTime,
                    NoOfRecords = x.NoOfRecords,
                    NoOfErrorRecords = x.NoOfErrorRecords,
                    ErrorMessage = x.ErrorMessage
                }).ToList();

                return new Result
                {
                    Message = Message.Success,
                    Status = Status.Success,
                    Data = projectedData
                };
            }
            catch (Exception ex)
            {
                return new Result
                {
                    Message = ex.Message,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<(bool Success, List<UserMaster> Data, string ErrorMessage)> ImportExcelData(IFormFile file)
        {
            var users = new List<UserMaster>();
            var errorMessages = new List<string>();
            var stagingRecords = new List<StaffStaging>();
            var guid = Guid.NewGuid();
            int totalRecords = 0;
            int errorRecords = 0;
            //TimeZoneInfo indianTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            //DateTime istDateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, indianTimeZone);

            if (file == null || file.Length == 0 || !file.FileName.EndsWith(".xlsx"))
            {
                return (false, null, Message.ExcelFormat);
            }

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0]; // Read the first sheet
                        if (worksheet == null || worksheet.Dimension?.Rows <= 1)
                        {
                            return (false, null, Message.NoData);
                        }
                        var rowCount = worksheet.Dimension?.Rows ?? 0;

                        for (int row = 2; row <= rowCount; row++) // Assuming the first row is the header
                        {
                            var user = new UserMaster
                            {
                                UserName = worksheet.Cells[row, 1].Text,
                                EmployeeID = worksheet.Cells[row, 3].Text,
                                MobileNumber = worksheet.Cells[row, 4].Text,
                                MailId = worksheet.Cells[row, 5].Text,
                                Dob = DateTime.TryParse(worksheet.Cells[row, 6].Text, out var dob) ? dob : (DateTime?)null,
                                Age = int.TryParse(worksheet.Cells[row, 7].Text, out var age) ? age : (int?)null,
                                Gender = worksheet.Cells[row, 10].Text,
                                //EmploymentTypeId = int.TryParse(worksheet.Cells[row, 12].Text, out var employmentTypeId) ? employmentTypeId : (int?)null,
                                //StaffCategoryId = int.TryParse(worksheet.Cells[row, 13].Text, out var staffCategoryId) ? staffCategoryId : (int?)null,
                                //ReportingTo = long.TryParse(worksheet.Cells[row, 14].Text, out var reportingTo) ? reportingTo : (long?)null,
                                //SecondaryDesignationID = worksheet.Cells[row, 15].Text,
                                //PhysicianLevelId = int.TryParse(worksheet.Cells[row, 16].Text, out var physicianLevelId) ? physicianLevelId : (int?)null,
                                //EmployeeSubTypeId = int.TryParse(worksheet.Cells[row, 17].Text, out var employeeSubTypeId) ? employeeSubTypeId : (int?)null,
                                ActiveStatus = worksheet.Cells[row, 17].Text,
                                InActiveDate = DateTime.TryParse(worksheet.Cells[row, 18].Text, out var inActiveDate) ? inActiveDate : (DateTime?)null,
                                //DepartmentHod = worksheet.Cells[row, 20].Text,
                                //DepartmentIncharge = worksheet.Cells[row, 21].Text,
                                ADUserLogonName = worksheet.Cells[row, 21].Text,
                                //Doh = DateTime.TryParse(worksheet.Cells[row, 22].Text, out var doh) ? doh : (DateTime?)null,
                            };

                            var errorMessage = string.Empty;

                            // Mandatory field checks
                            if (string.IsNullOrWhiteSpace(user.UserName))
                                errorMessage += "Staff Name is mandatory. ";
                            if (string.IsNullOrWhiteSpace(user.EmployeeID))
                                errorMessage += "Employee ID is mandatory. ";
                            if (string.IsNullOrWhiteSpace(user.MailId))
                                errorMessage += "Mail ID is mandatory. ";
                            //if (string.IsNullOrWhiteSpace(user.PrimaryDesignation))
                            //    errorMessage += "Primary Designation is mandatory. ";
                            if (string.IsNullOrWhiteSpace(user.ActiveStatus))
                                errorMessage += "Status is mandatory. ";

                            // Check for staff name duplication
                            if (!string.IsNullOrEmpty(user.UserName))
                            {
                                var isDuplicate = await _staffRepository.CheckStaffNameDuplicationAsync(user.UserName);
                                if (isDuplicate)
                                {
                                    errorMessage += $"Staff Name '{user.UserName}' already exists";
                                }
                            }

                            // Check for Employee Code duplication
                            if (!string.IsNullOrEmpty(user.EmployeeID))
                            {
                                var isDuplicate = await _staffRepository.CheckEmployeeIdDuplicationAsync(user.EmployeeID);
                                if (isDuplicate)
                                {
                                    errorMessage += $"Employee Id '{user.EmployeeID}' already exists";
                                }
                            }

                            // Map the Facility name to its corresponding ID
                            var facilityCode = worksheet.Cells[row, 2].Text; // Assuming the facility name is in the 3rd column
                            var facility = await _staffRepository.GetFacilityByCodeAsync(facilityCode);

                            if (facility == null)
                            {
                                errorMessage += $"Facility Code '{facilityCode}' not found. ";
                            }
                            else
                            {
                                user.DefaultFacilityId = facility.FacilityId;
                            }

                            //Department
                            if (facility == null)
                            {
                                var departmentName = worksheet.Cells[row, 8].Text;
                                errorMessage += $"Department Name '{departmentName}' not found for the Facility Code '{facilityCode}'.";
                            }
                            else
                            {
                                var departmentName = worksheet.Cells[row, 8].Text;
                                var department = await _staffRepository.GetDepartmentByNameAndFacilityAsync(departmentName, facility.FacilityId);

                                if (department == null)
                                {
                                    errorMessage += $"Department '{departmentName}' does not exist for the given Facility Code '{facilityCode}'. ";
                                }
                                else
                                {
                                    user.DepartmentId = department.DepartmentId;
                                }
                            }

                            //Primary Designation
                            if (facility == null)
                            {
                                var departmentName = worksheet.Cells[row, 8].Text;
                                var designationCode = worksheet.Cells[row, 9].Text;
                                errorMessage += $"Department Name '{departmentName}' and Code '{designationCode}' not found for the Facility Code '{facilityCode}'. ";
                            }
                            else
                            {
                                var departmentName = worksheet.Cells[row, 8].Text;
                                var department = await _staffRepository.GetDepartmentByNameAndFacilityAsync(departmentName, facility.FacilityId);
                                var designationCode = worksheet.Cells[row, 9].Text; // Designation code from the Excel
                                var designation = await _staffRepository.GetDesignationByNameAndFacilityAndDepartmentAsync(designationCode, facility.FacilityId, department.DepartmentId);

                                if (designation == null)
                                {
                                    errorMessage += $"Designation '{designationCode}' does not exist for the given Facility Code '{facilityCode}' and Department Name {departmentName}. ";
                                }
                                else
                                {
                                    user.DesignationId = designation.DesignationId; // Map the valid DesignationId
                                }
                            }

                            //EmployeeType                            
                            if (facility == null)
                            {
                                var employmentType = worksheet.Cells[row, 11].Text;
                                errorMessage += $"Employement Type '{employmentType}' not found for the Facility Code '{facilityCode}'";
                            }
                            else
                            {
                                var employmentType = worksheet.Cells[row, 11].Text;
                                var EmployementType = await _staffRepository.GetEmployementTypeIdByNameAndFacilityAsync(employmentType, facility.FacilityId);

                                if (EmployementType == null)
                                {
                                    errorMessage += $"EmploymentType '{employmentType}' does not exist for the given Facility Code '{facilityCode}'. ";
                                }
                                else
                                {
                                    user.EmploymentTypeId = EmployementType.EmploymentTypeId;
                                }
                            }
                            //Staff Category
                            if (facility == null)
                            {
                                var staffCategory = worksheet.Cells[row, 12].Text;
                                errorMessage += $"Staff Category '{staffCategory}' not found for the Facility Code '{facilityCode}'. ";
                            }
                            else
                            {
                                var staffCategory = worksheet.Cells[row, 12].Text;
                                var StaffCategory = await _staffRepository.GetStaffCategoryIdByNameAndFacilityAsync(staffCategory, facility.FacilityId);

                                if (StaffCategory == null)
                                {
                                    errorMessage += $"Staff Category '{staffCategory}' does not exist for the given Facility Code '{facilityCode}'. ";
                                }
                                else
                                {
                                    user.StaffCategoryId = StaffCategory.StaffCategoryId;
                                }
                            }

                            //Reporting To
                            if (facility == null)
                            {
                                var reportingTo = worksheet.Cells[row, 13].Text;
                                errorMessage += $"Reporting To '{reportingTo}' not found for the Facility Code '{facilityCode}'. ";
                            }
                            else
                            {
                                var reportingTo = worksheet.Cells[row, 13].Text;
                                var ReportingTo = await _staffRepository.GetReportingToByNameAndFacilityAsync(reportingTo, facility.FacilityId);

                                if (ReportingTo == null)
                                {
                                    errorMessage += $"Reporting To '{reportingTo}' does not exist for the given Facility Code '{facilityCode}'. ";
                                }
                                else
                                {
                                    user.ReportingTo = ReportingTo.DepartmentId;
                                }
                            }

                            //Physician Level
                            if (facility == null)
                            {
                                var physicianLevel = worksheet.Cells[row, 15].Text;
                                errorMessage += $"Physician Level '{physicianLevel}' not found for the Facility Code '{facilityCode}'. ";
                            }
                            else
                            {
                                var physicianLevel = worksheet.Cells[row, 15].Text;
                                var PhysicianLevel = await _staffRepository.GetPhysicianLevelByNameAndFacilityAsync(physicianLevel, facility.FacilityId);

                                if (PhysicianLevel == null)
                                {
                                    errorMessage += $"Physician Level '{physicianLevel}' does not exist for the given Facility Code '{facilityCode}'. ";
                                }
                                else
                                {
                                    user.PhysicianLevelId = PhysicianLevel.PhysicianLevelId;
                                }
                            }

                            //Employee Sub Type
                            if (facility == null)
                            {
                                var employeeSubType = worksheet.Cells[row, 16].Text;
                                errorMessage += $"Employee Sub Type '{employeeSubType}' not found for the Facility Code '{facilityCode}'.";
                            }
                            else
                            {
                                var employeeSubType = worksheet.Cells[row, 16].Text;
                                var EmployeeSubType = await _staffRepository.GetEmployeeSubTypeIdByNameAndFacilityAsync(employeeSubType, facility.FacilityId);

                                if (EmployeeSubType == null)
                                {
                                    errorMessage += $"Employee Sub Type '{employeeSubType}' does not exist for the given Facility Code '{facilityCode}'. ";
                                }
                                else
                                {
                                    user.EmployeeSubTypeId = EmployeeSubType.EmployeeSubTypeId;
                                }
                            }

                            //SecondaryDesignationID
                            if (facility == null)
                            {
                                var secondaryDesignationsText = worksheet.Cells[row, 14].Text;
                                errorMessage += $"Secondary Designation '{secondaryDesignationsText}' not found for the Facility Code '{facilityCode}'. ";
                            }
                            else
                            {
                                var secondaryDesignationsText = worksheet.Cells[row, 14].Text; // SecondaryDesignationID from Excel
                                if (!string.IsNullOrWhiteSpace(secondaryDesignationsText))
                                {
                                    var secondaryDesignationIds = new List<int>();
                                    var secondaryDesignationNames = secondaryDesignationsText.Split(',', StringSplitOptions.RemoveEmptyEntries);

                                    foreach (var name in secondaryDesignationNames)
                                    {
                                        var trimmedName = name.Trim();
                                        var designationMaster = await _staffRepository.GetDesignationIdByNameAsync(trimmedName);

                                        if (designationMaster == null)
                                        {
                                            errorMessage += $"Secondary designation '{trimmedName}'" + Message.NotExist;
                                        }
                                        else
                                        {
                                            secondaryDesignationIds.Add(designationMaster.DesignationId);
                                        }
                                    }

                                    user.SecondaryDesignationID = string.Join(",", secondaryDesignationIds);
                                }
                            }

                            //Department HOD
                            if (facility == null)
                            {
                                var DepartmentHods = worksheet.Cells[row, 19].Text;
                                errorMessage += $"Department '{DepartmentHods}'" + Message.NotExist + "for the Facility Code '{facilityCode}'";
                            }
                            else
                            {
                                var DepartmentHods = worksheet.Cells[row, 19].Text;
                                if (!string.IsNullOrWhiteSpace(DepartmentHods))
                                {
                                    var DepartmentHodId = new List<int>();
                                    var DepartmentHodName = DepartmentHods.Split(',', StringSplitOptions.RemoveEmptyEntries);

                                    foreach (var name in DepartmentHodName)
                                    {
                                        var trimmedName = name.Trim();
                                        var departmentMasters = await _staffRepository.GetDepartmentHodIdByNameAsync(trimmedName);

                                        if (departmentMasters == null)
                                        {
                                            errorMessage += $"Department HOD '{trimmedName}'" + Message.NotExist;
                                        }
                                        else
                                        {
                                            DepartmentHodId.Add(departmentMasters.DepartmentId);
                                        }
                                    }
                                    user.DepartmentHod = string.Join(",", DepartmentHodId);
                                }
                            }

                            //Department Incharge
                            if (facility == null)
                            {
                                var DepartmentIncharges = worksheet.Cells[row, 20].Text;
                                errorMessage += $"Department Incharge '{DepartmentIncharges}' not found for the Facility Code '{facilityCode}'. ";
                            }
                            else
                            {
                                var DepartmentIncharges = worksheet.Cells[row, 20].Text;
                                if (!string.IsNullOrWhiteSpace(DepartmentIncharges))
                                {
                                    var DepartmentInchargeId = new List<int>();
                                    var DepartmentInchargesName = DepartmentIncharges.Split(',', StringSplitOptions.RemoveEmptyEntries);

                                    foreach (var name in DepartmentInchargesName)
                                    {
                                        var trimmedName = name.Trim();
                                        var departmentIncharge = await _staffRepository.GetDepartmentInchargeIdByNameAsync(trimmedName);

                                        if (departmentIncharge == null)
                                        {
                                            errorMessage += $"Department Incharge '{trimmedName}'" + Message.NotExist;
                                        }
                                        else
                                        {
                                            DepartmentInchargeId.Add(departmentIncharge.DepartmentId);
                                        }
                                    }
                                    user.DepartmentIncharge = string.Join(",", DepartmentInchargeId);
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(errorMessage))
                            {
                                errorMessages.Add($"Row {row}: {errorMessage}");
                                errorRecords++;
                            }

                            totalRecords++;

                            var pwd = Encoding.UTF8.GetBytes(user.EmployeeID.ToString());
                            user.Password = Convert.ToBase64String(pwd);

                            var stagingRecord = new StaffStaging
                            {
                                GUID = guid,
                                StaffName = user.UserName,
                                Facility = user.DefaultFacilityId,
                                EmployeeId = user.EmployeeID,
                                MobileNumber = user.MobileNumber,
                                MailId = user.MailId,
                                DOB = user.Dob,
                                Age = user.Age,
                                Department = user.DepartmentId,
                                PrimaryDesignation = user.DesignationId,
                                Gender = user.Gender,
                                //Password = user.Password,
                                EmploymentType = user.EmploymentTypeId,
                                StaffCategory = user.StaffCategoryId,
                                ReportingTo = user.ReportingTo,
                                SecondaryDesignation = user.SecondaryDesignationID,
                                PhysicianLevel = user.PhysicianLevelId,
                                EmployeeSubtype = user.EmployeeSubTypeId,
                                Status = user.ActiveStatus,
                                InactiveDate = user.InActiveDate,
                                DepartmentHOD = user.DepartmentHod,
                                DepartmentIncharge = user.DepartmentIncharge,
                                ADUserLogonName = user.ADUserLogonName,
                                FileName = file.FileName,
                                DateTime = System.DateTime.Now,
                                ErrorMessage = errorMessage,
                                NewRecordFlag = true,
                                UpdateRecordFlag = false,
                                DOH = System.DateTime.Now
                            };

                            stagingRecords.Add(stagingRecord);
                        }
                    }
                }
                foreach (var record in stagingRecords)
                {
                    record.NoOfRecords = totalRecords;
                    record.NoOfErrorRecords = errorRecords;
                }

                // Insert the records into the staging table
                await _staffRepository.AddRangeToStagingAsync(stagingRecords);

                if (errorMessages.Any())
                {
                    return (false, null, string.Join(", ", errorMessages));
                }

                //var stagingRecordsWithErrors = await _staffRepository.GetStagingRecordsWithErrorsAsync();
                //if (stagingRecordsWithErrors.Any())
                //{
                //    return (false, null, "Validation errors exist in the staging table. No records will be inserted into the main table.");
                //}                 

                var validUserMasters = stagingRecords
                    .Where(r => string.IsNullOrWhiteSpace(r.ErrorMessage))
                    .Select(r => new UserMaster
                    {
                        UserName = r.StaffName,
                        DefaultFacilityId = r.Facility,
                        EmployeeID = r.EmployeeId,
                        MobileNumber = r.MobileNumber,
                        MailId = r.MailId,
                        Dob = r.DOB,
                        Age = r.Age,
                        DepartmentId = r.Department,
                        DesignationId = r.PrimaryDesignation,
                        Gender = r.Gender,
                        Password = Convert.ToBase64String(Encoding.UTF8.GetBytes(r.EmployeeId.ToString())),
                        EmploymentTypeId = r.EmploymentType,
                        StaffCategoryId = r.StaffCategory,
                        ReportingTo = r.ReportingTo,
                        SecondaryDesignationID = r.SecondaryDesignation,
                        PhysicianLevelId = r.PhysicianLevel,
                        EmployeeSubTypeId = r.EmployeeSubtype,
                        ActiveStatus = r.Status,
                        InActiveDate = r.InactiveDate,
                        DepartmentHod = r.DepartmentHOD,
                        DepartmentIncharge = r.DepartmentIncharge,
                        ADUserLogonName = r.ADUserLogonName,
                        CreatedBy = 1,
                        CreatedDate = System.DateTime.Now,
                        ModifiedBy = 1,
                        ModifiedDate = System.DateTime.Now,
                        IsDelete = false,
                        Doh = r.DOH
                    })
                    .ToList();

                await _staffRepository.AddRangeAsync(validUserMasters);

                return (true, validUserMasters, Message.Success);
            }
            catch (Exception ex)
            {
                return (false, null,$"{Message.ProcessingError}: {ex.Message}");
            }
        }

        #region Staff Master SubMaster
        #region Employment Type
        public async Task<Result> GetAllEmploymentTypes(EmploymentTypeListParams employmentTypeListParams)
        {
            try
            {
                var paginatedResponse = await _employmentTypeRepository.GetAllEmploymentTypes(employmentTypeListParams);
                await _eventLogService.LogEventAsync(employmentTypeListParams.HeaderFacilityId, "", employmentTypeListParams.ModuleId, employmentTypeListParams.MenuId, "Employment Type", "Get All Employment Type", employmentTypeListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(employmentTypeListParams.ModuleId, employmentTypeListParams.MenuId, "GetAllEmploymentTypes", ex.Message, ex.StackTrace, employmentTypeListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetAllEmploymentTypesSearch(EmploymentTypeListParams employmentTypeListParams)
        {
            try
            {
                var paginatedResponse = await _employmentTypeRepository.GetAllEmploymentTypesSearch(employmentTypeListParams);
                await _eventLogService.LogEventAsync(employmentTypeListParams.HeaderFacilityId, "", employmentTypeListParams.ModuleId, employmentTypeListParams.MenuId, "Employment Type", "Get All Employment Type Search", employmentTypeListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(employmentTypeListParams.ModuleId, employmentTypeListParams.MenuId, "GetAllEmploymentTypesSearch", ex.Message, ex.StackTrace, employmentTypeListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateEmploymentType(MM_EmploymentType employmentType)
        {
            try
            {
                //long eventId = _eventLogService.LogEvent(employmentType.HeaderFacilityId, "", employmentType.ModuleId, employmentType.MenuId, "Create", $"Created Employment Type: {employmentType.EmploymentType}", employmentType.LoginUserId);

                // Check for existing Employment Type by code
                //var existingEmploymentType = await _employmentTypeRepository.IsEmploymentTypeExists(employmentType);

                //if (existingEmploymentType)
                //{
                //    return new Result
                //    {
                //        Message = Message.Exist,
                //        Status = Status.Success,
                //        Data = employmentType.EmploymentType
                //    };
                //}

                var createdEmploymentType = await _employmentTypeRepository.CreateEmploymentType(employmentType);
                long eventId = _eventLogService.LogEvent((long)employmentType.FacilityId, "", employmentType.ModuleId, employmentType.MenuId, "Create", $"Create Employment Type - : {employmentType.EmploymentType}", employmentType.LoginUserId);
                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = employmentType
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employmentType.ModuleId, employmentType.MenuId, "Employment Type", "Create Employment Type", ex.Message, employmentType.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateEmploymentType(MM_EmploymentType employmentType)
        {
            try
            {
                var existingEmploymentType = await _context.EmploymentType.FindAsync(employmentType.EmploymentTypeId);


                //For Event Log
                var olduserdata = existingEmploymentType.Clone();
                if (existingEmploymentType == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = employmentType
                    };
                }

                // Check for existing Employment Type by code
                bool isExistingEmploymentType = await _employmentTypeRepository.IsEmploymentTypeExists(employmentType);
                if (isExistingEmploymentType)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = employmentType.EmploymentType
                    };
                }

                // Log the update event
                
                var updatedEmploymentType = await _employmentTypeRepository.UpdateEmploymentType(employmentType);
                long eventId = _eventLogService.LogEvent((long)existingEmploymentType.FacilityId, "", employmentType.ModuleId, employmentType.MenuId, "Update", $"Update Employment Type button clicked: {employmentType.EmploymentType}", employmentType.LoginUserId);
                _context.AddAuditLogs(eventId, (long)existingEmploymentType.FacilityId, "", employmentType.ModuleId, employmentType.MenuId, employmentType.LoginUserId, olduserdata, employmentType);
                if (updatedEmploymentType == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = employmentType
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employmentType.ModuleId, employmentType.MenuId, "Update Employment Type", ex.Message, ex.StackTrace, employmentType.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteEmploymentType(int EmploymentTypeId, long LoginUserId, int MenuId)
        {
            var existingEmploymentType = await (from um in _context.EmploymentType
                    .Where(u => u.EmploymentTypeId == EmploymentTypeId)
                    .DefaultIfEmpty()
                                                 select um
            ).FirstOrDefaultAsync();

            if (existingEmploymentType == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = EmploymentTypeId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string employmentType = await (from um in _context.EmploymentType
               .Where(u => u.EmploymentTypeId == EmploymentTypeId)
                                                    select um.EmploymentType).FirstOrDefaultAsync();

                await _employmentTypeRepository.DeleteEmploymentType(EmploymentTypeId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent((long)existingEmploymentType.FacilityId, "",moduleId, MenuId, "Delete", $"Deleted Employment Type - {employmentType}", (int)LoginUserId);
                //_context.AddAuditLogs(eventId, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = EmploymentTypeId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Employment Type", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetEmploymentTypeById(int EmploymentTypeId, long LoginUserId, int MenuId)
        {
            var existingEmploymentType = await (from um in _context.EmploymentType
           .Where(u => u.EmploymentTypeId == EmploymentTypeId)
           .DefaultIfEmpty()
                                                 select um).FirstOrDefaultAsync();

            if (existingEmploymentType == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = EmploymentTypeId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string employmentType = await (from um in _context.EmploymentType
                .Where(u => u.EmploymentTypeId == EmploymentTypeId)
                                                    select um.EmploymentType).FirstOrDefaultAsync();

                var employmentTypeList = await _employmentTypeRepository.GetEmploymentTypebyID(EmploymentTypeId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync((long)existingEmploymentType.FacilityId, "",moduleId, MenuId, "Get Employment Type By Id", $"Searched for Employment Type - {employmentType} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = employmentTypeList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Employment Type", "Get Employment Type By Id - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
        #region Staff Category
        public async Task<Result> GetAllStaffCategorys(StaffCategoryListParams staffCategoryListParams)
        {
            try
            {
                var paginatedResponse = await _staffCategoryRepository.GetAllStaffCategorys(staffCategoryListParams);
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
                await _errorLogService.LogErrorAsync(staffCategoryListParams.ModuleId, staffCategoryListParams.MenuId, "GetAllStaffCategorys", ex.Message, ex.StackTrace, staffCategoryListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetAllStaffCategorySearch(StaffCategoryListParams staffCategoryListParams)
        {
            try
            {
                var paginatedResponse = await _staffCategoryRepository.GetAllStaffCategorySearch(staffCategoryListParams);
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
                await _errorLogService.LogErrorAsync(staffCategoryListParams.ModuleId, staffCategoryListParams.MenuId, "GetAllStaffCategorySearch", ex.Message, ex.StackTrace, staffCategoryListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateStaffCategory(StaffCategory staffCategory)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(staffCategory.HeaderFacilityId, "", staffCategory.ModuleId, staffCategory.MenuId, "Create", $"Created Staff Category: {staffCategory.StaffCategoryName}", staffCategory.LoginUserId);

                // Check for existing Staff Category by code
                //var existingStaffCategory = await _staffCategoryRepository.IsStaffCategoryExists(staffCategory);

                //if (existingStaffCategory)
                //{
                //    return new Result
                //    {
                //        Message = Message.Exist,
                //        Status = Status.Success,
                //        Data = staffCategory.StaffCategoryName
                //    };
                //}

                var createdStaffCategory = await _staffCategoryRepository.CreateStaffCategory(staffCategory);

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = staffCategory
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffCategory.ModuleId, staffCategory.MenuId, "Staff Category", "Create Staff Category", ex.Message, staffCategory.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateStaffCategory(StaffCategory staffCategory)
        {
            try
            {
                var existingStaffCategory = await _context.StaffCategory.FindAsync(staffCategory.StaffCategoryId);
                if (existingStaffCategory == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = staffCategory
                    };
                }

                // Check for existing Staff Category by code
                bool isExistingStaffCategory = await _staffCategoryRepository.IsStaffCategoryExists(staffCategory);
                if (isExistingStaffCategory)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = staffCategory.StaffCategoryName
                    };
                }

                // Log the update event
                long eventId = _eventLogService.LogEvent(staffCategory.HeaderFacilityId, "",staffCategory.ModuleId, staffCategory.MenuId, "Update", $"Updated Staff Category: {staffCategory.StaffCategoryName}", staffCategory.LoginUserId);

                var updatedStaffCategory = await _staffCategoryRepository.UpdateStaffCategory(staffCategory);
                if (updatedStaffCategory == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = staffCategory
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffCategory.ModuleId, staffCategory.MenuId, "Update Staff Category", ex.Message, ex.StackTrace, staffCategory.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteStaffCategory(int StaffCategoryId, long LoginUserId, int MenuId)
        {
            var existingStaffCategory = await (from um in _context.StaffCategory
                    .Where(u => u.StaffCategoryId == StaffCategoryId)
                    .DefaultIfEmpty()
                                                select um
            ).FirstOrDefaultAsync();

            if (existingStaffCategory == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = StaffCategoryId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string staffCategory = await (from um in _context.StaffCategory
               .Where(u => u.StaffCategoryId == StaffCategoryId)
                                               select um.StaffCategoryName).FirstOrDefaultAsync();

                await _staffCategoryRepository.DeleteStaffCategory(StaffCategoryId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent((long)existingStaffCategory.FacilityId, "",moduleId, MenuId, "Delete", $"Deleted Staff Category - {staffCategory}", (int)LoginUserId);
                //_context.AddAuditLogs(eventId, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = StaffCategoryId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Staff Category", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetStaffCategoryById(int StaffCategoryId, long LoginUserId, int MenuId)
        {
            var existingStaffCategory = await (from um in _context.StaffCategory
           .Where(u => u.StaffCategoryId == StaffCategoryId)
           .DefaultIfEmpty()
                                                select um).FirstOrDefaultAsync();

            if (existingStaffCategory == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = StaffCategoryId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string staffCategory = await (from um in _context.StaffCategory
                .Where(u => u.StaffCategoryId == StaffCategoryId)
                                               select um.StaffCategoryName).FirstOrDefaultAsync();

                var staffCategoryList = await _staffCategoryRepository.GetStaffCategorybyID(StaffCategoryId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync((long)existingStaffCategory.FacilityId, "",moduleId, MenuId, "Get Staff Category By Id", $"Searched for Staff Category - {staffCategory} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = staffCategoryList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Staff Category", "Get Staff Category By Id - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
        #region Physician Level
        public async Task<Result> GetAllPhysicianLevels(PhysicianLevelListParams physicianLevelListParams)
        {
            try
            {
                var paginatedResponse = await _physicianLevelRepository.GetAllPhysicianLevels(physicianLevelListParams);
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
                await _errorLogService.LogErrorAsync(physicianLevelListParams.ModuleId, physicianLevelListParams.MenuId, "GetAllPhysicianLevels", ex.Message, ex.StackTrace, physicianLevelListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetAllPhysicianLevelSearch(PhysicianLevelListParams physicianLevelListParams)
        {
            try
            {
                var paginatedResponse = await _physicianLevelRepository.GetAllPhysicianLevelSearch(physicianLevelListParams);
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
                await _errorLogService.LogErrorAsync(physicianLevelListParams.ModuleId, physicianLevelListParams.MenuId, "GetAllPhysicianLevelSearch", ex.Message, ex.StackTrace, physicianLevelListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreatePhysicianLevel(MM_PhysicianLevel physicianLevel)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(physicianLevel.HeaderFacilityId, "", physicianLevel.ModuleId, physicianLevel.MenuId, "Create", $"Created Physician Level: {physicianLevel.PhysicianLevel}", physicianLevel.LoginUserId);

                // Check for existing Physician Level by code
                //var existingPhysicianLevel = await _physicianLevelRepository.IsPhysicianLevelExists(physicianLevel);

                //if (existingPhysicianLevel)
                //{
                //    return new Result
                //    {
                //        Message = Message.Exist,
                //        Status = Status.Success,
                //        Data = physicianLevel.PhysicianLevel
                //    };
                //}

                var createdPhysicianLevel = await _physicianLevelRepository.CreatePhysicianLevel(physicianLevel);

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = physicianLevel
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(physicianLevel.ModuleId, physicianLevel.MenuId, "Physician Level", "Create Physician Level", ex.Message, physicianLevel.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdatePhysicianLevel(MM_PhysicianLevel physicianLevel)
        {
            try
            {
                var existingPhysicianLevel = await _context.PhysicianLevel.FindAsync(physicianLevel.PhysicianLevelId);
                if (existingPhysicianLevel == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = physicianLevel
                    };
                }

                // Check for existing Physician Level by code
                bool isExistingPhysicianLevel = await _physicianLevelRepository.IsPhysicianLevelExists(physicianLevel);
                if (isExistingPhysicianLevel)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = physicianLevel.PhysicianLevel
                    };
                }

                // Log the update event
                long eventId = _eventLogService.LogEvent(physicianLevel.HeaderFacilityId, "", physicianLevel.ModuleId, physicianLevel.MenuId, "Update", $"Updated Physician Level: {physicianLevel.PhysicianLevel}", physicianLevel.LoginUserId);

                var updatedPhysicianLevel = await _physicianLevelRepository.UpdatePhysicianLevel(physicianLevel);
                if (updatedPhysicianLevel == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = physicianLevel
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(physicianLevel.ModuleId, physicianLevel.MenuId, "Update Physician Level", ex.Message, ex.StackTrace, physicianLevel.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeletePhysicianLevel(int PhysicianLevelId, long LoginUserId, int MenuId)
        {
            var existingPhysicianLevel = await (from um in _context.PhysicianLevel
                    .Where(u => u.PhysicianLevelId == PhysicianLevelId)
                    .DefaultIfEmpty()
                                               select um
            ).FirstOrDefaultAsync();

            if (existingPhysicianLevel == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = PhysicianLevelId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string physicianLevel = await (from um in _context.PhysicianLevel
               .Where(u => u.PhysicianLevelId == PhysicianLevelId)
                                              select um.PhysicianLevel).FirstOrDefaultAsync();

                await _physicianLevelRepository.DeletePhysicianLevel(PhysicianLevelId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent((long)existingPhysicianLevel.FacilityId, "",moduleId, MenuId, "Delete", $"Deleted Physician Level - {physicianLevel}", (int)LoginUserId);
                //_context.AddAuditLogs(eventId, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = PhysicianLevelId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Physician Level", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPhysicianLevelById(int PhysicianLevelId, long LoginUserId, int MenuId)
        {
            var existingPhysicianLevel = await (from um in _context.PhysicianLevel
           .Where(u => u.PhysicianLevelId == PhysicianLevelId)
           .DefaultIfEmpty()
                                               select um).FirstOrDefaultAsync();

            if (existingPhysicianLevel == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = PhysicianLevelId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string physicianLevel = await (from um in _context.PhysicianLevel
                .Where(u => u.PhysicianLevelId == PhysicianLevelId)
                                              select um.PhysicianLevel).FirstOrDefaultAsync();

                var physicianLevelList = await _physicianLevelRepository.GetPhysicianLevelbyID(PhysicianLevelId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync((long)existingPhysicianLevel.FacilityId, "",moduleId, MenuId, "Get Physician Level By Id", $"Searched for Physician Level - {physicianLevel} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = physicianLevelList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Physician Level", "Get Physician Level By Id - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
        #region Employee Sub Type
        public async Task<Result> GetAllEmployeeSubTypes(EmployeeSubTypeListParams employeeSubTypeListParams)
        {
            try
            {
                var paginatedResponse = await _employeeSubTypeRepository.GetAllEmployeeSubTypes(employeeSubTypeListParams);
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
                await _errorLogService.LogErrorAsync(employeeSubTypeListParams.ModuleId, employeeSubTypeListParams.MenuId, "GetAllEmployeeSubTypes", ex.Message, ex.StackTrace, employeeSubTypeListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
         public async Task<Result> GetAllEmployeeSubTypesSearch(EmployeeSubTypeListParams employeeSubTypeListParams)
        {
            try
            {
                var paginatedResponse = await _employeeSubTypeRepository.GetAllEmployeeSubTypesSearch(employeeSubTypeListParams);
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
                await _errorLogService.LogErrorAsync(employeeSubTypeListParams.ModuleId, employeeSubTypeListParams.MenuId, "GetAllEmployeeSubTypesSearch", ex.Message, ex.StackTrace, employeeSubTypeListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateEmployeeSubType(MM_EmployeeSubType employeeSubType)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(employeeSubType.HeaderFacilityId, "", employeeSubType.ModuleId, employeeSubType.MenuId, "Create", $"Created Employee Sub Type: {employeeSubType.EmployeeSubType}", employeeSubType.LoginUserId);

                // Check for existing Employee Sub Type by code
                //var existingEmployeeSubType = await _employeeSubTypeRepository.IsEmployeeSubTypeExists(employeeSubType);

                //if (existingEmployeeSubType)
                //{
                //    return new Result
                //    {
                //        Message = Message.Exist,
                //        Status = Status.Success,
                //        Data = employeeSubType.EmployeeSubType
                //    };
                //}

                var createdEmployeeSubType = await _employeeSubTypeRepository.CreateEmployeeSubType(employeeSubType);

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = employeeSubType
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employeeSubType.ModuleId, employeeSubType.MenuId, "Employee Sub Type", "Create Employee Sub Type", ex.Message, employeeSubType.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateEmployeeSubType(MM_EmployeeSubType employeeSubType)
        {
            try
            {
                var existingEmployeeSubType = await _context.EmployeeSubType.FindAsync(employeeSubType.EmployeeSubTypeId);
                if (existingEmployeeSubType == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = employeeSubType
                    };
                }

                // Check for existing Employee Sub Type by code
                bool isExistingEmployeeSubType = await _employeeSubTypeRepository.IsEmployeeSubTypeExists(employeeSubType);
                if (isExistingEmployeeSubType)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = employeeSubType.EmployeeSubType
                    };
                }

                // Log the update event
                long eventId = _eventLogService.LogEvent(employeeSubType.HeaderFacilityId, "", employeeSubType.ModuleId, employeeSubType.MenuId, "Update", $"Updated Employee Sub Type: {employeeSubType.EmployeeSubType}", employeeSubType.LoginUserId);

                var updatedEmployeeSubType = await _employeeSubTypeRepository.UpdateEmployeeSubType(employeeSubType);
                if (updatedEmployeeSubType == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = employeeSubType
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employeeSubType.ModuleId, employeeSubType.MenuId, "Update Employee Sub Type", ex.Message, ex.StackTrace, employeeSubType.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteEmployeeSubType(int EmployeeSubTypeId, long LoginUserId, int MenuId)
        {
            var existingEmployeeSubType = await (from um in _context.EmployeeSubType
                    .Where(u => u.EmployeeSubTypeId == EmployeeSubTypeId)
                    .DefaultIfEmpty()
                                                select um
            ).FirstOrDefaultAsync();

            if (existingEmployeeSubType == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = EmployeeSubTypeId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string employeeSubType = await (from um in _context.EmployeeSubType
               .Where(u => u.EmployeeSubTypeId == EmployeeSubTypeId)
                                               select um.EmployeeSubType).FirstOrDefaultAsync();

                await _employeeSubTypeRepository.DeleteEmployeeSubType(EmployeeSubTypeId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existingEmployeeSubType.HeaderFacilityId, "",moduleId, MenuId, "Delete", $"Deleted Employee Sub Type - {employeeSubType}", (int)LoginUserId);
                //_context.AddAuditLogs(eventId, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = EmployeeSubTypeId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Employee Sub Type", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetEmployeeSubTypeById(int EmployeeSubTypeId, long LoginUserId, int MenuId)
        {
            var existingEmployeeSubType = await (from um in _context.EmployeeSubType
           .Where(u => u.EmployeeSubTypeId == EmployeeSubTypeId)
           .DefaultIfEmpty()
                                                select um).FirstOrDefaultAsync();

            if (existingEmployeeSubType == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Failure,
                    Data = EmployeeSubTypeId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string employeeSubType = await (from um in _context.EmployeeSubType
                .Where(u => u.EmployeeSubTypeId == EmployeeSubTypeId)
                                               select um.EmployeeSubType).FirstOrDefaultAsync();

                var employeeSubTypeList = await _employeeSubTypeRepository.GetEmployeeSubTypebyID(EmployeeSubTypeId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync((long)existingEmployeeSubType.FacilityId, "",moduleId, MenuId, "Get Employee Sub Type By Id", $"Searched for Employee Sub Type - {employeeSubType} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = employeeSubTypeList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Employee Sub Type", "Get Employee Sub Type By Id - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
        #endregion


        #region Search keyword
        public async Task<Result> GetPasswordMgmtStaffSearch(SearchStaffListParams staffListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetPasswordMgmtStaffSearch(staffListParams);
                await _eventLogService.LogEventAsync(staffListParams.HeaderFacility, "", staffListParams.ModuleId, staffListParams.MenuId, "GetPasswordMgmtStaffSearch", "Searched staff in password management", staffListParams.LoginUserId);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.Fetch,
                        Data = paginatedResponse
                    };
                }

            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetPasswordMgmtStaffSearch", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return new Result
                {
                    Message = "An error occurred while retrieving Staffs",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetNotificationStaffSearch(SearchStaffListParams staffListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetNotificationStaffSearch(staffListParams);
                await _eventLogService.LogEventAsync(staffListParams.HeaderFacility, "", 
                    staffListParams.ModuleId, staffListParams.MenuId, "GetNotificationStaffSearch", "Searched staff", staffListParams.LoginUserId);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.Fetch,
                        Data = paginatedResponse
                    };
                }

            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetNotificationStaffSearch", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return new Result
                {
                    Message = "An error occurred while retrieving Staffs",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetUserAssignmentStaffSearch(SearchStaffListParams staffListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetUserAssignmentStaffSearch(staffListParams);
                await _eventLogService.LogEventAsync(staffListParams.HeaderFacility, "", staffListParams.ModuleId, staffListParams.MenuId, "GetUserAssignmentStaffSearch", "Searched staff", staffListParams.LoginUserId);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.Fetch,
                        Data = paginatedResponse
                    };
                }

            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetUserAssignmentStaffSearch", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return new Result
                {
                    Message = "An error occurred while retrieving Staffs",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetReportGeneratorStaffSearch(SearchStaffListParams staffListParams)
        {
            try
            {


                var paginatedResponse = await _staffRepository.GetReportGeneratorStaffSearch(staffListParams);
                await _eventLogService.LogEventAsync(staffListParams.HeaderFacility, "", staffListParams.ModuleId, staffListParams.MenuId, "GetReportGeneratorStaffSearch", "Searched staff", staffListParams.LoginUserId);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.Fetch,
                        Data = paginatedResponse
                    };
                }

            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetReportGeneratorStaffSearch", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return new Result
                {
                    Message = "An error occurred while retrieving Staffs",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Merge User
        public async Task<Result> MergeUser(MergeUserSave mergeUserSave)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(mergeUserSave.FacilityId, "", mergeUserSave.ModuleId, mergeUserSave.MenuId, "Merge", $"Merge Two Staff", mergeUserSave.LoginUserId);

                // Check for existing Employment Type by code
                var mergedRecord = await _staffRepository.MergeUser(mergeUserSave);

                return new Result
                {
                    Message = Message.UserMerge,
                    Status = Status.Success,
                    Data = mergeUserSave
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mergeUserSave.ModuleId, mergeUserSave.MenuId, "Merge User", "Merge User", ex.Message, mergeUserSave.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
    }

}
