using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using Microsoft.EntityFrameworkCore;
using Serilog;
using WebAPI.Helpers.Common;

namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordManagementController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPasswordManagementService _passwordManagementService;
        private readonly IEventLogService _eventLogService;
        protected IErrorLogService _errorLogService;


        public PasswordManagementController(AppDbContext context, IPasswordManagementService passwordManagementService, IEventLogService eventLogService, IErrorLogService errorLogService)
        {

            _context = context;
            _passwordManagementService = passwordManagementService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        #region Password Policy
        [HttpPost("GetPasswordPolicy/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> GetPasswordPolicy(int LoginUserId, long HeaderFacilityId)
        {
            try
            {
                var result = await _passwordManagementService.GetPasswordPolicy(LoginUserId);
                await _eventLogService.LogEventAsync(HeaderFacilityId, "", 1, 11, "SearchPasswordPolicy", $"Searched for Password Policy", LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 11, "GetPasswordPolicy", ex.Message, ex.StackTrace, LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }


        [AllowAnonymous]
        [HttpPost("GetPasswordPolicyReset/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> GetPasswordPolicyReset(int LoginUserId, long HeaderFacilityId)
        {
            try
            {
                var result = await _passwordManagementService.GetPasswordPolicy(LoginUserId);
                await _eventLogService.LogEventAsync(HeaderFacilityId, "", 1, 1, "SearchPasswordPolicy", $"Searched for Password Policy", LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 1, "GetPasswordPolicy", ex.Message, ex.StackTrace, LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("CreatePasswordPolicy")]
        public async Task<IActionResult> CreatePasswordPolicy([FromBody] PasswordPolicy passwordPolicy)
        {
            if (passwordPolicy == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Password Policy data",
                    Data = null
                });
            }

            var existData = await _context.PasswordPolicy.FirstOrDefaultAsync();

            if (existData != null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
                    Message = Message.Exist,
                    Data = "Password Policy"
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Model validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _passwordManagementService.CreatePasswordPolicy(passwordPolicy);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("UpdatePasswordPolicy")]
        public async Task<IActionResult> UpdatePasswordPolicy([FromBody] PasswordPolicy passwordPolicy)
        {
            if (passwordPolicy == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Password Policy data",
                    Data = null
                });
            }

            try
            {
                var result = await _passwordManagementService.UpdatePasswordPolicy(passwordPolicy);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, new Result { Status = Status.Failure, Message = result.Message, Data = null });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Password Management
        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _passwordManagementService.PageLoadData(MenuId, LoginUserId, HeaderFacilityId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = ex.Message });
            }
        }

        [HttpPut("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword([FromBody] PasswordMaster passwordMaster)
        {
            if (passwordMaster == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Staff data",
                    Data = null
                });
            }

            try
            {
                AESEncryption aES = new AESEncryption();
                passwordMaster.password = aES.DecryptData(passwordMaster.password);

                var result = await _passwordManagementService.UpdatePassword(passwordMaster);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, new Result { Status = Status.Failure, Message = result.Message, Data = null });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetPasswordData/{ModuleId}/{MenuId}/{LoginUserId}/{UserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> GetPasswordData(int ModuleId, int MenuId, long LoginUserId, long UserId, long HeaderFacilityId)
        {
            try
            {
                var result = await _passwordManagementService.GetPasswordData(ModuleId, MenuId, LoginUserId, UserId);
                await _eventLogService.LogEventAsync(HeaderFacilityId, "",ModuleId, MenuId, "SearchPasswordData", $"Searched for Password Data", LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 11, "GetPasswordData", ex.Message, ex.StackTrace, LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("StaffCredentialsMailTrigger/{UserIds}/{ModuleId}/{MenuId}/{LoginUserId}/{HeaderFacilityId}/{FacilityId}")]
        public async Task<IActionResult> StaffCredentialsMailTrigger(string UserIds, int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId, long FacilityId)
        {
            try
            {
                var result = await _passwordManagementService.StaffCredentialsMailTrigger(UserIds, ModuleId, MenuId, LoginUserId, FacilityId);
                await _eventLogService.LogEventAsync(HeaderFacilityId, "", ModuleId, MenuId, "StaffCredentialsMailTrigger", $"Staff Credentials Mail Trigger", LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 11, "StaffCredentialsMailTrigger", ex.Message, ex.StackTrace, LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetActiveAllStaff")]
        public async Task<IActionResult> GetActiveAllStaff([FromBody] StaffListParams staffListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _passwordManagementService.GetAllStaff(staffListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetActiveAllStaff", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

    }
}
