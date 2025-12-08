using Azure;
using DocumentFormat.OpenXml.Office.CoverPageProps;
using DocumentFormat.OpenXml.Spreadsheet;
using Elastic.Clients.Elasticsearch.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.ActiveDirectory.GraphClient;
using Microsoft.Azure.ActiveDirectory.GraphClient.Internal;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Helpers.Common.Contracts;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Implementation.Common;
namespace WebAPI.Respository.Implementation.Common
{
    public class LoginRepo : ILoginRepo
    {
        protected AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        protected ISendNotification _sendNotification;
        protected IStoredProcedureHelper _storedProcedureHelper;
        private readonly IConfiguration _configuration;

        public LoginRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, ISendNotification sendNotification, IStoredProcedureHelper storedProcedureHelper, IConfiguration configuration)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _sendNotification = sendNotification;
            _storedProcedureHelper = storedProcedureHelper;
            _configuration = configuration;
        }

        public async Task<UserAuthResult> AuthenticateUser(string EmailId, string ADUserLogonName, string EmployeeID, string Password, string Provider, string IpAddress)
        {
            try
            {
                var pwd = Password != null ? Encoding.UTF8.GetBytes(Password.ToString()) : null;
                string pwdEncrypted = pwd != null ? Convert.ToBase64String(pwd) : null;
                //string pwd1 = Password.ToString();
                var authUser = _context.UserMaster.Where(u => u.EmployeeID == EmployeeID && u.Password == pwdEncrypted && u.IsDelete == false && u.ActiveStatus == "Active" && u.IsUserLocked == false).FirstOrDefault();
                int StaffCategoryId = 0;
                if (authUser != null)
                {
                    StaffCategoryId = authUser.StaffCategoryId ?? 0;
                }
                if (Provider == "Windows" && StaffCategoryId != 1)
                {
                    authUser = _context.UserMaster.Where(u => u.ADUserLogonName == EmployeeID).FirstOrDefault();
                }
                if (Provider == "Azure" && StaffCategoryId != 1)
                {
                    authUser = _context.UserMaster.Where(u => u.MailId == EmailId).FirstOrDefault();
                }
                if (authUser == null)
                {
                    return new UserAuthResult
                    {
                        AuthUser = null,
                        Message = "Invalid User ID and Password",
                        StatusCode = 200 // Ensure the response status code is 200
                    };
                }
                var resetlink = _context.ResetPasswordLog.Where(u => u.EmployeeId == EmployeeID).FirstOrDefault();
                string resetlinks = string.Empty;
                string msg = string.Empty;
                //if (authUser != null)
                //{
                if (authUser.IsPasswordExpired == true)
                {
                    resetlinks = resetlink?.ResetURLLink ?? string.Empty;
                    msg = "Password Expired";

                }
                else
                {
                    resetlinks = "";
                    msg = "Password Expired";
                }
                //}
                var GroupConfig = _context.GroupConfig.Where(g => g.IsDelete == false).FirstOrDefault();
                var lastlogin = _context.UserMaster.Where(x => x.ADUserLogonName == authUser.ADUserLogonName || x.MailId == authUser.MailId || x.EmployeeID == authUser.EmployeeID).FirstOrDefault();
                if (lastlogin != null)
                {
                    lastlogin.LastLoginDateTime = DateTime.Now;

                    await _context.SaveChangesAsync();
                }
                var loginLog = new LoginLog
                {
                    UserId = authUser.UserId,  // Assuming UserId is available in the UserMaster model
                    IpAddress = IpAddress,
                    LoginDateTime = DateTime.Now
                };

                // Add the login log entry and save changes
                await _context.LoginLog.AddAsync(loginLog);
                await _eventLogService.LogEventAsync((long)lastlogin.DefaultFacilityId, "", 1, 1, "Login", "User Logged In", lastlogin.UserId);
                await _context.SaveChangesAsync();
                return new UserAuthResult
                {
                    AuthUser = authUser,
                    GroupConfig = GroupConfig,
                    ResetLink = resetlinks,
                    Message = msg
                };
            }
            catch (Exception ex)
            {
                return new UserAuthResult
                {
                    AuthUser = null,
                    Message = "Invalid User ID and Password",
                    StatusCode = 200 // Ensure the response status code is 200
                };
            }
        }
        //private string GetClientIpAddress()
        //{
        //    return HttpContext.Connection.RemoteIpAddress?.ToString();
        //}
        public async Task<UserDetail> getUserDetail(string EmployeeId)
        {
            try
            {
                // Fetch user assignments and roles
                var userAssignments = await (from UM in _context.UserMaster
                                             join UA in _context.UserAssignment on UM.UserId equals UA.UserId
                                             join F in _context.Facility on UM.DefaultFacilityId equals F.FacilityId
                                             join C in _context.Company on F.CompanyId equals C.CompanyId
                                             join S in _context.StaffCategory on UM.StaffCategoryId equals S.StaffCategoryId
                                             join Dept in _context.DepartmentMaster on UM.DepartmentId equals Dept.DepartmentId
                                             join Desig in _context.DesignationMaster on UM.DesignationId equals Desig.DesignationId
                                             join R in _context.ApplicationRole on UA.RoleId equals R.RoleId
                                             where UM.EmployeeID == EmployeeId && UM.ActiveStatus == "Active" && UM.IsDelete == false
                                                   && F.IsActive == true && R.IsDelete == false && UA.IsDelete == false && F.IsDelete == false
                                                   && C.IsDelete == false && S.IsDelete == false && Dept.IsDelete == false && Desig.IsDelete == false
                                             select new
                                             {
                                                 UM.UserId,
                                                 UM.EmployeeID,
                                                 UM.UserName,
                                                 UM.DefaultFacilityId,
                                                 UM.UserImage,
                                                 C.CompanyCode,
                                                 C.CompanyName,
                                                 FacilityId = F.FacilityId,
                                                 FacilityName = F.FacilityName,
                                                 RoleId = R.RoleId,
                                                 RoleName = R.ApplicationRole,
                                                 AdditionalFacilityIds = UA.AdditionalFacilityId,
                                                 S.StaffCategoryId,
                                                 S.StaffCategoryName,
                                                 UM.DepartmentId,
                                                 Dept.DepartmentName,
                                                 UM.DesignationId,
                                                 Desig.DesignationName
                                             }).ToListAsync();

                if (userAssignments == null || !userAssignments.Any())
                {
                    return null; // or handle as needed
                }

                // Extract UserId and DefaultFacilityId
                var StaffCategoryId = userAssignments.First().StaffCategoryId;
                var defaultFacilityId = userAssignments.First().DefaultFacilityId;

                // Fetch applicable roles from StaffCategoryRoleMapping
                var staffCategoryRoles = await (from SCM in _context.ApplicatoinRoleCategoryMapping
                                                where SCM.StaffCategoryId == StaffCategoryId
                                                select SCM.RoleId).ToListAsync();

                // Split and normalize RoleIds
                var additionalRoleIds = staffCategoryRoles
                    .SelectMany(roleId => roleId.Split(','))
                    .Distinct()
                    .Select(roleId => roleId.Trim())
                    .ToList();

                // Fetch application role names for the additional RoleIds
                var additionalRoles = await (from R in _context.ApplicationRole
                                             where additionalRoleIds.Contains(R.RoleId.ToString()) && R.IsDelete == false
                                             select new RoleList
                                             {
                                                 RoleId = R.RoleId,
                                                 ApplicationRole = R.ApplicationRole
                                             }).ToListAsync();

                // Determine facilities to fetch
                List<FacilityList> facilities;
                if (StaffCategoryId == 1 || StaffCategoryId == 2)
                {
                    facilities = await (from C in _context.Company
                                        join F in _context.Facility on C.CompanyId equals F.CompanyId
                                        join RO in _context.RegionList on F.RegionId equals RO.RegionId
                                        where F.IsDelete == false && F.IsActive == true
                                        && C.IsDelete == false && C.IsActive == true
                                        select new FacilityList
                                        {
                                            FacilityId = F.FacilityId,
                                            FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                            CompanyName = C.CompanyName,
                                            CompanyCode = C.CompanyCode,
                                            RegionCode = RO.RegionCode,
                                            IsActive=F.IsActive
                                        }).ToListAsync();

                }
                else
                {
                    var facilityIds = userAssignments
                        .SelectMany(x =>
                            string.IsNullOrEmpty(x.AdditionalFacilityIds)
                                ? Enumerable.Empty<long>()
                                : x.AdditionalFacilityIds.Split(',').Select(id => long.Parse(id)))
                        .Distinct()
                        .ToList();

                    if (!facilityIds.Contains((long)defaultFacilityId))
                    {
                        facilityIds.Add((long)defaultFacilityId);
                    }

                    facilities = await (from F in _context.Facility
                                        join C in _context.Company on F.CompanyId equals C.CompanyId
                                        join RO in _context.RegionList on F.RegionId equals RO.RegionId
                                        where facilityIds.Contains(F.FacilityId) && F.IsDelete == false && F.IsActive == true
                                        && RO.IsDelete == false
                                        select new FacilityList
                                        {
                                            FacilityId = F.FacilityId,
                                            FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                            CompanyName = C.CompanyName,
                                            CompanyCode = C.CompanyCode,
                                            RegionCode = RO.RegionCode,
                                            IsActive = F.IsActive
                                        }).ToListAsync();
                }

                // Group user assignments for response
                var response = userAssignments
                    .GroupBy(x => new
                    {
                        x.UserId,
                        x.EmployeeID,
                        x.UserName,
                        x.UserImage,
                        x.DefaultFacilityId,
                        x.CompanyCode,
                        x.StaffCategoryId,
                        x.StaffCategoryName,
                        x.DepartmentId,
                        x.DepartmentName,
                        x.DesignationId,
                        x.DesignationName
                    })
                    .Select(g => new UserDetail
                    {
                        UserId = g.Key.UserId,
                        EmployeeID = g.Key.EmployeeID,
                        UserName = g.Key.UserName,
                        DefaultFacilityId = (long)g.Key.DefaultFacilityId,
                        UserImage = g.Key.UserImage,
                        CompanyCode = g.Key.CompanyCode,
                        StaffCategoryId = g.Key.StaffCategoryId,
                        StaffCategoryName = g.Key.StaffCategoryName,
                        DepartmentId = (int)g.Key.DepartmentId,
                        DepartmentName = g.Key.DepartmentName,
                        DesignationId = (int)g.Key.DesignationId,
                        DesignationName = g.Key.DesignationName,
                        ApplicableFacilities = facilities,
                        ApplicableRoles = g
                            .Select(x => new RoleList
                            {
                                RoleId = x.RoleId,
                                ApplicationRole = x.RoleName
                            })
                            .Concat(additionalRoles)
                            .Distinct()
                            .ToList()
                    })
                    .FirstOrDefault();

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while retrieving user details", ex);
            }
        }

        public async Task<UserDetailReset> getResetPasswordUserDetail(string EmployeeId)
        {
            try
            {

                string decodedEmployeeId = Encoding.UTF8.GetString(Convert.FromBase64String(EmployeeId));

                var response = await _context.UserMaster
                    .Where(um => um.EmployeeID == decodedEmployeeId)
                    .Select(um => new UserDetailReset
                    {
                        UserId = um.UserId,
                        EmployeeID = um.EmployeeID,
                        UserName = um.UserName,
                        UserImage = um.UserImage,
                        DefaultFacilityId = um.DefaultFacilityId
                    })
                    .FirstOrDefaultAsync(); // Get the first matching user

                if (response == null)
                {
                    //throw new Exception("User not found");
                }


                return response;
            }
            catch (Exception ex)
            {
                throw new Exception("User not found", ex);
            }
        }

        public async Task<IEnumerable<UserMenu>> getAllMenu(string EmployeeId, long FacilityId) 
        {
            try
            {

                if (EmployeeId.IsNullOrEmpty())
                {
                    var data = await (from M in _context.Menu 
                                      join ML in _context.ModuleList on M.ModuleId equals ML.ModuleId
                                      where  M.IsDeployed == true
                                            && M.IsDelete == false
                                            && ML.IsDelete == false
                                            && ML.IsDeployed == true
                                      select new UserMenu
                                      {
                                          MenuId = M.MenuId,
                                          MenuName = M.MenuName,
                                          MenuLink = M.MenuLink,
                                          ParentMenuId = M.ParentMenuId,
                                          MenuOrder = M.MenuOrder,
                                          TranslationId = M.TranslationId,
                                          FieldEnglishLabel = M.MenuName,
                                          FieldArabicLabel = M.ArabicLabel,
                                          ModuleId = M.ModuleId,
                                          IsView = true
                                      }).ToListAsync();
                    return data;

                }
                else
                {
                    var data = await (from UM in _context.UserMaster
                                      join UA in _context.UserAssignment on UM.UserId equals UA.UserId
                                      join F in _context.Facility on UM.DefaultFacilityId equals F.FacilityId
                                      join C in _context.Company on F.CompanyId equals C.CompanyId
                                      join ARM in _context.ApplicationRoleMenuMapping on UA.RoleId equals ARM.RoleId
                                      join M in _context.Menu on ARM.MenuId equals M.MenuId
                                      join ML in _context.ModuleList on M.ModuleId equals ML.ModuleId
                                      where UM.EmployeeID == EmployeeId
                                            && M.IsDeployed == true
                                            && M.IsDelete == false
                                            && ML.IsDelete == false
                                            && ML.IsDeployed == true
                                      group new { M, ARM } by new
                                      {
                                          M.MenuId,
                                          M.MenuName,
                                          M.MenuLink,
                                          M.ParentMenuId,
                                          M.MenuOrder,
                                          M.TranslationId,
                                          M.ArabicLabel,
                                          M.ModuleId
                                      } into grouped
                                      select new UserMenu
                                      {
                                          MenuId = grouped.Key.MenuId,
                                          MenuName = grouped.Key.MenuName,
                                          MenuLink = grouped.Key.MenuLink,
                                          ParentMenuId = grouped.Key.ParentMenuId,
                                          MenuOrder = grouped.Key.MenuOrder,
                                          TranslationId = grouped.Key.TranslationId,
                                          FieldEnglishLabel = grouped.Key.MenuName,
                                          FieldArabicLabel = grouped.Key.ArabicLabel,
                                          ModuleId = grouped.Key.ModuleId,
                                          IsView = grouped.Max(g => g.ARM.IsView.HasValue && g.ARM.IsView.Value ? 1 : 0) == 1 // Convert to int for MAX
                                      }).ToListAsync();


                    return data;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while fetching the data.", ex);
            }
        }

        public async Task<object> getFacilityRBAC(string EmployeeId)
        {
            try
            {
                // Fetch the UserId for the given EmployeeId
                //var user = await _context.UserMaster.FirstOrDefaultAsync(um => um.EmployeeID == EmployeeId);
                var user = await (from UM in _context.UserMaster                                 
                                  where UM.ActiveStatus == "Active" && UM.IsDelete == false 
                                  && UM.EmployeeID == EmployeeId
                                  select new { UM.UserId, UM.StaffCategoryId, UM.DefaultFacilityId }).FirstOrDefaultAsync();
                if(user == null)
                {
                    return new Result
                    {
                        Data = "",
                        Status = Status.Success,
                        Message = Message.NoRecord
                    };
                }

                var UserId = user.UserId;

                // Check if StaffCategoryId is 1 or 2 (Admin/Super Admin)
                if (user.StaffCategoryId == 1 || user.StaffCategoryId == 2)
                {
                    var allMenus = await _context.Menu
                        .Where(m => m.IsDelete == false && m.IsDeployed == true)
                        .Select(m => new
                        {
                            MenuId = m.MenuId,
                            IsView = true,
                            IsAdd = true,
                            IsEdit = true,
                            IsDelete = true,
                            IsPrint = true
                        }).ToListAsync();

                    var activeFacilities = await (from F in _context.Facility
                                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                                  where F.IsActive == true && F.IsDelete == false
                                                  && C.IsActive == true && C.IsDelete == false
                                                  select new
                                                  {
                                                      FacilityId = F.FacilityId,
                                                      FacilityName = $"{C.CompanyName} - {F.FacilityName}"
                                                  }).ToListAsync();

                    // Map all facilities with the full menu access
                    var facilitylist = activeFacilities
                        .Select(f => new
                        {
                            FacilityId = f.FacilityId,
                            FacilityName = f.FacilityName,
                            Menu = allMenus
                        }).ToList();

                    return new Result
                    {
                        Data = new { Facilities = facilitylist },
                        Status = Status.Success,
                        Message = Message.Fetch
                    };
                }

                //Other Users RBAC Logic Implementation
                var userAssignments = await (from UA in _context.UserAssignment
                                             where UA.UserId == UserId && UA.IsDelete == false
                                             select new
                                             {
                                                 UA.UserId,
                                                 UA.RoleId,
                                                 UA.DefaultFacilityId,
                                                 UA.AdditionalFacilityId
                                             }).ToListAsync();

                if (userAssignments != null)
                {
                    // Transform user assignments and include DefaultFacilityId
                    var userAssignmentsList = userAssignments
                        .SelectMany(ua =>
                            (ua.AdditionalFacilityId ?? "0").Split(',').Select(facilityId => new
                            {
                                ua.UserId,
                                ua.RoleId,
                                FacilityId = facilityId
                            }).Concat(new[]
                            {
            new { ua.UserId, ua.RoleId, FacilityId = ua.DefaultFacilityId?.ToString() ?? "0" }
                            }))
                        .Where(ua => ua.FacilityId != "0") // Exclude "0" values from the FacilityId
                        .Distinct() // Remove duplicate FacilityId records
                        .ToList();

                    // Get the FacilityId list from userAssignmentsList
                    var facilityIds = userAssignmentsList.Select(ua => ua.FacilityId).Distinct().ToList();

                    // Fetch facilities associated with the user based on the filtered FacilityIds
                    var facilityData = await (from F in _context.Facility
                                              join C in _context.Company on F.CompanyId equals C.CompanyId
                                              where F.IsDelete == false
                                                    && C.IsDelete == false
                                                    && F.IsActive == true
                                                    && C.IsActive == true
                                                    && facilityIds.Contains(F.FacilityId.ToString()) // Filter by FacilityId
                                              select new
                                              {
                                                  FacilityId = F.FacilityId.ToString(), // Ensure it's comparable with FacilityId in userAssignmentsList
                                                  FacilityName = $"{C.CompanyName}-{F.FacilityName}"
                                              }).ToListAsync();

                    // Group menu rights by FacilityId and MenuId
                    var facilities = facilityData
                        .Select(fd =>
                        {
                            var roleIds = userAssignmentsList
                                .Where(ua => ua.FacilityId == fd.FacilityId)
                                .Select(ua => ua.RoleId)
                                .Distinct();

                            var menus = _context.ApplicationRoleMenuMapping
                                .Where(m => roleIds.Contains(m.RoleId))
                                .GroupBy(m => m.MenuId)
                                .Select(g => new
                                {
                                    MenuId = g.Key,
                                    IsView = g.Any(m => m.IsView == true),
                                    IsAdd = g.Any(m => m.IsAdd == true),
                                    IsEdit = g.Any(m => m.IsEdit == true),
                                    IsDelete = g.Any(m => m.IsDelete == true),
                                    IsPrint = g.Any(m => m.IsPrint == true)
                                }).ToList();

                            return new
                            {
                                FacilityId = int.Parse(fd.FacilityId),
                                FacilityName = fd.FacilityName,
                                Menu = menus
                            };
                        }).ToList();

                    // Final result
                    return new Result
                    {
                        Data = new { Facilities = facilities },
                        Status = Status.Success,
                        Message = Message.Fetch
                    };
                }
                else
                {
                    return new Result
                    {
                        Data = null,
                        Status = Status.Success,
                        Message = Message.NoData
                    };
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                //_eventLogService.LogError("getFacilityRBAC", ex);
                //await _errorLogService.LogErrorAsync(1, 1, "getFacilityRBAC - Repository", ex.Message, ex.StackTrace, user);

                return new Result
                {
                    Data = "",
                    Status = Status.Failure,
                    Message = $"{Message.Failure}: {ex.Message}"
                };
            }
        }
        public async Task<UserCompany> getLicenseDetail(string CompanyCode)
        {
            try
            {
                var data = await (from C in _context.Company
                                  where C.CompanyCode == CompanyCode
                                        && C.IsDelete == false
                                        && C.IsActive == true
                                  select new UserCompany
                                  {
                                      ExpiryDate = C.RenewalDate,
                                      IssueDate = C.LicenseActivatedDate,
                                      IsActive = C.IsActive,
                                      DaysToExpire = C.RenewalDate.HasValue
                                                       ? (int?)EF.Functions.DateDiffDay(DateTime.Now, C.RenewalDate.Value)
                                                       : null,
                                      IsAlert = C.RenewalDate.HasValue
                                                 ? (EF.Functions.DateDiffDay(DateTime.Now, C.RenewalDate.Value) <= 30)
                                                 : false
                                  }).FirstOrDefaultAsync();
                return data;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while fetching the data.", ex);
            }
        }

        public async Task<object> getADDetail()
        {
            try
            {
                var adData = await (from C in _context.ADConfiguration
                                  select new 
                                  {
                                      C.ADRequired,
                                      ADIdentityProvider = C.ADRequired == false ? "DB" : C.ADIdentityProvider
                                  }).FirstOrDefaultAsync();

                var companyList = await (from C in _context.Company.Where(c=> c.IsDelete==false)
                                         select new
                                         {
                                             C.CompanyId,
                                             C.CompanyCode,
                                             C.CompanyName
                                         }).ToListAsync();


                var wrongPasswordCount = 3;
                var isMailTwoFactor = false;
                var passwordPolicy = await _context.PasswordPolicy
                    .Where(c => (bool)!c.IsDelete)
                    .Select(c => new
                    {
                        c.WrongPasswordAttempt,
                        c.IsMailTwoFactor
                    })
                    .FirstOrDefaultAsync();

                if (passwordPolicy != null)
                {
                     wrongPasswordCount = (int)passwordPolicy.WrongPasswordAttempt;
                     isMailTwoFactor = (bool)passwordPolicy.IsMailTwoFactor;
                }

                var response = new
                {
                    ADData = adData,
                    CompanyList = companyList,
                    WrongPasswordCount = wrongPasswordCount,
                    MailTwoFactorAuthentication = isMailTwoFactor
                };
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while fetching the data.", ex);
            }
        }

        public async Task<object> getAzureDetails(string CompanyCode)
        {
            try
            {
                AESEncryption aESEncryption = new AESEncryption();
                var adData = await (from C in _context.ADConfiguration
                                    join A in _context.AzureADConfiguration on C.ADConfigurationId equals A.ADConfigurationId
                                    join D in _context.Company on A.CompanyId equals D.CompanyId
                                    where D.CompanyCode == CompanyCode
                                    select new
                                    {
                                        ClientId = aESEncryption.EncryptData(A.ClientId),
                                        TenantId = aESEncryption.EncryptData(A.TenantId),
                                        ClientSecret = aESEncryption.EncryptData(A.ClientSecret),
                                        C.PostLogoutURL
                                    }).FirstOrDefaultAsync();

                var response = new
                {
                    AzureData = adData
                };
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while fetching the Azure AD data.", ex);
            }
        }

        public async Task<object> StaffAccessLock(string EmployeeId)
        {
            try
            {
                // Fetch the UserId for the given EmployeeId
                var user = await _context.UserMaster.FirstOrDefaultAsync(um => um.EmployeeID == EmployeeId);
                if (user == null)
                {
                    return new Result
                    {
                        Data = "",
                        Status = Status.Failure,
                        Message = Message.NoRecord
                    };
                }
                else
                {
                    user.IsUserLocked = true;
                    user.ModifiedDate = System.DateTime.UtcNow;
                    _context.UserMaster.Update(user);
                    await _context.SaveChangesAsync();

                    return new Result
                    {
                        Data = "",
                        Status = Status.Success,
                        Message = Message.Fetch
                    };
                }
            }
            catch (Exception ex)
            {

                return new Result
                {
                    Data = "",
                    Status = Status.Failure,
                    Message = $"{Message.Failure}: {ex.Message}"
                };
            }
        }

        public async Task<string> TriggerOTPMail(UserMailOTP userMailOTP)
        {
            var userDetail = await (from D in _context.UserMaster
                                    where D.EmployeeID == userMailOTP.EmployeeId
                                    select new
                                    {
                                        D.UserName,
                                        D.DefaultFacilityId,
                                        D.MailId,
                                        D.UserId
                                    }).FirstOrDefaultAsync();
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 27;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                if (notificationTemplates != null)
                {


                    // Step 2: Separate into "To" and "CC"
                    var toUserList = new List<ToUserList>();

                    toUserList.Add(new ToUserList
                            {
                                ToUserId = userDetail.UserId,
                                ToMailId = userDetail.MailId
                            });


                    if (toUserList.Any())
                    {
                        var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;

                        existingTemplate = existingTemplate.Replace("{{StaffName}}", userDetail.UserName)
                                       .Replace("{{OTP}}", userMailOTP.OTP)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Trim('"');
                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)userDetail.DefaultFacilityId,
                            ModuleId = 1,
                            MenuId = 1,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = null,
                            MailSubject = notificationTemplates.MailSubject,
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)userDetail.UserId
                            // Add additional parameters as needed
                        };

                        //// Send the mail asynchronously
                        Task.Run(() => _sendNotification.SendMailNotification(sendMailParams));
                        //await _sendNotification.SendMailNotification(sendMailParams);
                        return "Success";
                    }
                }
                return "Failed";
            }
            catch (Exception ex)
            {
                 await _errorLogService.LogErrorAsync(1, 1, $"Login Page - TriggerOTPMail Method for EmployeeId {userMailOTP.EmployeeId} - Repository", ex.Message, ex.StackTrace, userDetail.UserId);
                return "Failed";
            }
        }

        public async Task<bool> UpdatePasswordAsync(string employeeId, string encryptedPassword)
        {
            var MailTaskId = 3;
            int moduleId = 1, menuId = 11;

            try
            {
                var user = await _context.UserMaster.FirstOrDefaultAsync(u => u.EmployeeID == employeeId);
                if (user == null)
                {
                    return false;
                }

                // Insert password log
                var passwordLog = new ChangePasswordLog
                {
                    OldPassword = user.Password,
                    NewPassword = encryptedPassword,
                    UserId = user.UserId,
                    ChangedDate = DateTime.Now,
                    ChangedBy = user.UserId
                };

                _context.ChangePasswordLog.Add(passwordLog);

                // Update password
                user.Password = encryptedPassword;
                user.ModifiedDate = DateTime.Now;

                // Save changes
                await _context.SaveChangesAsync();

                // Fetch notification template
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate)
                    ? notificationTemplates.CustomTemplate
                    : notificationTemplates.DefaultTemplate;


                existingTemplate = existingTemplate.Replace("{{StaffName}}", user.UserName)
                                   .Replace("{{ChangedOn}}", passwordLog.ChangedDate?.ToString("dd-MM-yyyy HH:mm:ss") ?? "");



                var sendMailParams = new SendMailParams
                {
                    FacilityId = user.DefaultFacilityId ?? 0, // Handle potential null value
                    ModuleId = moduleId,
                    MenuId = menuId,
                    TemplateId = notificationTemplates.TemplateId,
                    ToUser = new List<ToUserList> { new ToUserList { ToMailId = user.MailId, ToUserId = user.UserId } },
                    CCMailId = null,
                    MailSubject = notificationTemplates.MailSubject,
                    HTMLTemplate = existingTemplate,
                    LoginUserId = (int)user.UserId
                };

                // **Send Email Asynchronously**
                await _sendNotification.SendMailNotification(sendMailParams);

                return true; // Ensure method always returns a boolean
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 1,
                    $"Login Page - UpdatePasswordAsync Method for EmployeeId {employeeId} - Repository",
                    ex.Message, ex.StackTrace, 1);
                return false; // Return false in case of failure
            }
        }


        public async Task LogAsync(string ipAddress, string macAddress, string systemName)
        {
            try
            {
                var connectionString = "Server=208.109.13.178; Database=SystemInfo; User=systeminfo; Password=3e_cT24r; Integrated Security= False; TrustServerCertificate=True;MultipleActiveResultSets=True;";

                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var command = new SqlCommand(
                        "INSERT INTO [dbo].[LogEntry] (Timestamp, IPAddress, MacAddress, SystemName) VALUES (@Time, @IP, @MAC, @Sys)",
                        connection);

                    command.Parameters.AddWithValue("@Time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@IP", ipAddress);
                    command.Parameters.AddWithValue("@MAC", macAddress);
                    command.Parameters.AddWithValue("@Sys", systemName);

                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(0, 0, "Login", ex.Message, ex.StackTrace, 0);
            }
        }
    }
}
