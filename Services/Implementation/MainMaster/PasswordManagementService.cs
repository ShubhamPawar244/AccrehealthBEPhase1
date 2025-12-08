using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models.MainMaster;
using DocumentFormat.OpenXml.Bibliography;
using System.Text;
using WebAPI.Helpers.Common;
using DocumentFormat.OpenXml.ExtendedProperties;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class PasswordManagementService : IPasswordManagementService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordPolicyRepo _passwordPolicyRepository;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IStaffRepo _staffRepository;
        private readonly IChangePasswordLogRepo _changePasswordLogRepository;

        public PasswordManagementService(AppDbContext context, IPasswordPolicyRepo passwordPolicyRepository, IErrorLogService errorLogService, IEventLogService eventLogService, IStaffRepo staffRepository, IChangePasswordLogRepo changePasswordLogRepository)
        {
            _context = context;
            _passwordPolicyRepository = passwordPolicyRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _staffRepository = staffRepository;
            _changePasswordLogRepository= changePasswordLogRepository;
        }

        #region Password Policy
        public async Task<Result> GetPasswordPolicy(int LoginUserId)
        {
            var existingFieldLabel = await _passwordPolicyRepository.GetPasswordPolicy();

            if (existingFieldLabel == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = ""

                };
            }
            try
            {
                var fieldLabelList = await _passwordPolicyRepository.GetPasswordPolicy();
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = fieldLabelList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 11, "Get Password Policy", "Get Password Policy - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreatePasswordPolicy(PasswordPolicy passwordPolicy)
        {
            try
            {
                long eventId = _eventLogService.LogEvent(passwordPolicy.FacilityId, "",passwordPolicy.ModuleId, passwordPolicy.MenuId, "Create", $"Created Password Policy", passwordPolicy.LoginUserId);

                
                var createdPasswordPolicy = await _passwordPolicyRepository.CreatePasswordPolicy(passwordPolicy);

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = passwordPolicy
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(passwordPolicy.ModuleId, passwordPolicy.MenuId, "Password Policy", "Create Password Policy", ex.Message, passwordPolicy.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdatePasswordPolicy(PasswordPolicy passwordPolicy)
        {
            try
            {
                var existingPasswordPolicy = await _context.PasswordPolicy.FirstOrDefaultAsync();
                if (existingPasswordPolicy == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log the update event
                long eventId = _eventLogService.LogEvent(passwordPolicy.FacilityId, "",passwordPolicy.ModuleId, passwordPolicy.MenuId, "Update", $"Updated Password Policy", passwordPolicy.LoginUserId);

                var updatedPasswordPolicy = await _passwordPolicyRepository.UpdatePasswordPolicy(passwordPolicy);
                if (updatedPasswordPolicy == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = passwordPolicy
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(passwordPolicy.ModuleId, passwordPolicy.MenuId, "Update Password Policy", ex.Message, ex.StackTrace, passwordPolicy.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Password Management
        public async Task<Result> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
                long eventId = _eventLogService.LogEvent(HeaderFacilityId, "",moduleId, (int)MenuId, "PageLoadData", "Searched for Page Load Data ", LoginUserId);

                var dataList = await _staffRepository.PasswordManagementPageLoadData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = dataList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "PasswordManagement", "PageLoadData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdatePassword(PasswordMaster passwordMaster)
        {
            try
            {
                var existingUser = await _context.UserMaster.FindAsync(passwordMaster.UserId);
                if (existingUser == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                

                var decryptedBytes = Convert.FromBase64String(existingUser.Password);
                var originalPassword = Encoding.UTF8.GetString(decryptedBytes);
                var olddata = passwordMaster.Clone();
                     long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == passwordMaster.LoginUserId)
                                                   select (long)um.DefaultFacilityId).FirstOrDefaultAsync();

                var existingPasswordMaster = await _changePasswordLogRepository.GetExistPassword(passwordMaster);
                if (existingPasswordMaster || originalPassword == passwordMaster.password)
                {
                    return new Result
                    {
                        Message = Message.ReusePassword,
                        Status = Status.Success,
                        Data = "Do not reuse a password used last five times."
                    };
                }

                var checkPasswordPolicy = await _passwordPolicyRepository.CheckPasswordPolicy(passwordMaster);
                if (checkPasswordPolicy != "Success")
                {
                    return new Result
                    {
                        Message = Message.Failure,
                        Status = Status.Success,
                        Data = checkPasswordPolicy
                    };
                }

                // Log the update event
               
                var updatedPasswordMaster = await _staffRepository.UpdatePassword(passwordMaster);
                if (updatedPasswordMaster == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                long eventId = _eventLogService.LogEvent(passwordMaster.FacilityId, "", passwordMaster.ModuleId, passwordMaster.MenuId, "Update", $"Updated Password: {existingUser.UserName}", passwordMaster.LoginUserId);
                _context.AddAuditLogs(eventId, DefaultFacility, "", passwordMaster.ModuleId, passwordMaster.MenuId, passwordMaster.LoginUserId, olddata, passwordMaster);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = passwordMaster
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(passwordMaster.ModuleId, passwordMaster.MenuId, "Update Password", ex.Message, ex.StackTrace, passwordMaster.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPasswordData(int ModuleId, int MenuId, long LoginUserId, long UserId)
        {
            try
            {
                var password = await _staffRepository.GetPasswordData(ModuleId, MenuId, LoginUserId, UserId);

                AESEncryption aES = new AESEncryption();
                password = aES.EncryptData(password);
                if (password == "")
                {
                    return new Result
                    {
                        Message = Message.Failure,
                        Status = Status.Failure,
                        Data = ""
                    };
                }
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = password
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 11, "Get Password Data", "Get Password Data - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> StaffCredentialsMailTrigger(string UserIds, int ModuleId, int MenuId, long LoginUserId, long FacilityId)
        {
            try
            {
                var result = await _staffRepository.StaffCredentialsMailTrigger(UserIds, ModuleId, MenuId, LoginUserId, FacilityId);

                if (result == "Success")
                {
                    return new Result
                    {
                        Message = Message.MailSendSuccess,
                        Status = Status.Success,
                        Data = null
                    };
                }
                else {
                    return new Result
                    {
                        Message = Message.Failure,
                        Status = Status.Failure,
                        Data = null
                    };
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 11, "StaffCredentialsMailTrigger", "StaffCredentialsMailTrigger - Service", ex.Message, LoginUserId);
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
                var paginatedResponse = await _staffRepository.GetAllActiveStaff(staffListParams);
                await _eventLogService.LogEventAsync(staffListParams.HeaderFacility, "", staffListParams.ModuleId, staffListParams.MenuId, "GetActiveAllStaff", "Viewed the Password Management screen", staffListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetActiveAllStaff", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return new Result
                {
                    Message = "An error occurred while retrieving Staffs",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
    }
}
