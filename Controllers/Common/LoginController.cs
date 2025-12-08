using Azure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Respository;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Controllers.Common
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly LoginService _userRepository;
        private readonly IConfiguration _configuration;
        protected IErrorLogService _errorLogService;
        protected AppDbContext _context;
        private readonly IADConfigurationRepo _adConfigurationRepository;
        
        public LoginController(LoginService accountService, IConfiguration configuration, IErrorLogService errorLogService, AppDbContext context,IADConfigurationRepo adConfigurationRepository)
        {
            _userRepository = accountService;
            _configuration = configuration;
            _errorLogService = errorLogService;
            _context = context;
            _adConfigurationRepository = adConfigurationRepository;
        }

        // GET: api/tbl_UserMst
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(UserMaster login)
        {
            try
            {
                // Retrieve the client's IP address
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                AESEncryption aES = new AESEncryption();
                string usr = aES.EncryptData(login.EmployeeID);
                string pwd = aES.EncryptData(login.Password);
                if (!login.ADUserLogonName.IsNullOrEmpty())
                {
                    login.ADUserLogonName = aES.DecryptData(login.ADUserLogonName);
                }
                if (!login.EmployeeID.IsNullOrEmpty())
                {
                    login.EmployeeID = aES.DecryptData(login.EmployeeID);
                    login.Password = aES.DecryptData(login.Password);
                }
                if (!login.MailId.IsNullOrEmpty())
                {
                    login.MailId = aES.DecryptData(login.MailId);
                }
                // AD Authentication Configuration
                var adConfig = await _adConfigurationRepository.GetADConfiguration();
                if (login.IsAccreAdmin == true)
                {
                    return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "DB", ipAddress);
                }
                else if (adConfig != null && adConfig.ADRequired)
                {
                    
                    if (adConfig.ADIdentityProvider == "Windows")
                    {
                        if (login.EmployeeID.IsNullOrEmpty() && !login.ADUserLogonName.IsNullOrEmpty())
                        {
                            return await HandleWindowsLogin(login, ipAddress);
                        }
                        else
                        {
                            return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "DB", ipAddress);
                        }
                    }
                    else if (adConfig.ADIdentityProvider == "Azure")
                    {
                        return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "Azure", ipAddress);
                    }
                }
                else
                {
                    return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "DB", ipAddress);
                }

                return Unauthorized(new { Data = "", Token = "", Message = "Authentication failed." });
            }
            catch (Exception ex)
            {
                // Log the error (uncomment if needed)
                // await _errorLogService.LogErrorAsync(login.ModuleId, login.MenuId, "Login", ex.Message, ex.StackTrace, login.UserId);
                return StatusCode(500, new { Status = "Failure", Message = ex.Message });
            }
        }

        // Helper method for Windows AD login
        private async Task<IActionResult> HandleWindowsLogin(UserMaster login, string IpAddress)
        {
            using (var context = new PrincipalContext(ContextType.Domain))
            {
                bool valid = context.ValidateCredentials(login.EmployeeID, login.Password);
                if (valid)
                {
                    return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "Windows", IpAddress);
                }
                else
                {
                    return Ok(new { Data = "", Token = "", Message = "Invalid AD Username/Password." });
                }
            }
        }

        // Helper method for successful login response
        private IActionResult GenerateSuccessResponse(UserAuthResult user, string refreshToken)
        {
            if (user.AuthUser == null)
            {
                return Ok(new
                {
                    Status = "Error",
                    Message = "Invalid User ID and Password"
                });
            }

            var EmpId = user.AuthUser.EmployeeID;
            var Passwordflag = user.AuthUser.IsPasswordExpired;
            var ResetLink = user.ResetLink;
            var ResetMessage = user.Message;
            var tokenString = GenerateJwtToken(user.AuthUser.EmployeeID);
            TokenRes tokenResponse = JsonSerializer.Deserialize<TokenRes>(tokenString);

            var SessionTimeout = user.GroupConfig?.SessionIdleTimeInMinutes * 60 * 1000 ?? 0;
            var HeaderSkinColor = user.GroupConfig?.HeaderSkinColor ?? "";
            var SidebarSkinColor = user.GroupConfig?.SidebarSkinColor ?? "";
            var IsGroupwiseMaster = user.GroupConfig?.IsGroupwiseMaster ?? false;
            var HomePagePendingTile = user.GroupConfig?.HomePagePendingTile ?? false;

            return Ok(new
            {
                Data = new[] { new { EmployeeId = EmpId } },
                SessionTimeout,
                Passwordflag,
                ResetLink,
                ResetMessage,
                HeaderSkinColor,
                SidebarSkinColor,
                IsGroupwiseMaster,
                HomePagePendingTile,
                Status = "Success",
                AccessToken = tokenResponse.Token,
                ExpiryDate = tokenResponse.ExpirationTime,
                RefreshTok = refreshToken,
                Message = "Login Success"
            });
        }


        // Helper method for user authentication and response generation
        private async Task<IActionResult> AuthenticateAndGenerateResponse(string mailId, string adUserLogonName, string employeeId, string password, string provider, string IpAddress)
        {
            var user = await _userRepository.AuthenticateUser(mailId, adUserLogonName, employeeId, password, provider, IpAddress);
            if (user != null)
            {
                  //etUserRolesAsync(user.AuthUser.UserId);
                var refreshToken = GenerateRefreshToken();
                Response.Headers.Add("Refresh-Token", refreshToken);
                return GenerateSuccessResponse(user, refreshToken);
            }
            else
            {
                return Ok(new { Data = "", Token = "", Message = "User isn't mapped or blocked with our Application" });
            }
        }

        private string GenerateRefreshToken()
        {
            // Generate and return the refresh token
            return Guid.NewGuid().ToString();
        }

        [AllowAnonymous]
        [HttpPost("ReGenerateJwtToken")]
        public Task<IActionResult> ReGenerateJwtToken(string user)
        {
            IActionResult response = Unauthorized();
            try
            {
                var secretKey = _configuration["Jwt:Secret"];
                var issuer = _configuration["Jwt:Issuer"];
                var audience = _configuration["Jwt:Audience"];
                int expirytime = Convert.ToInt32(_configuration["Jwt:ExpirationHours"]);

                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var tokenHandler = new JwtSecurityTokenHandler();

                var claims = new[]
                {
            new Claim(JwtRegisteredClaimNames.Sub, user),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims,
                    expires: DateTime.Now.AddHours(expirytime),
                    signingCredentials: credentials
                );
                var tokenString = tokenHandler.WriteToken(token);

                var tokenResponse = new
                {
                    Token = tokenString,
                    ExpirationTime = token.ValidTo
                };

                // Serialize the anonymous object to JSON
                string jsonString = JsonSerializer.Serialize(tokenResponse);

                return Task.FromResult(response = Ok(new { success = true, token = jsonString, message = "" }));
                //return tokenString;
            }
            catch (Exception ex)
            {
                return Task.FromResult(response = Ok(new { success = false, token = "", message = ex.Message }));
            }
        }

        private string GenerateJwtToken(string user)
        {
            try
            {
                // Use your secret key, issuer, and audience from appsettings
                //var secretKey = "KvTech2015";
                //var issuer = "https://localhost:44383/";
                //var audience = "https://localhost:44383/";
                var secretKey = _configuration["Jwt:Secret"];
                var issuer = _configuration["Jwt:Issuer"];
                var audience = _configuration["Jwt:Audience"];
                int expirytime = Convert.ToInt32(_configuration["Jwt:ExpirationHours"]);

                //var key = new byte[32]; // 256 bits
                //using (var generator = RandomNumberGenerator.Create())
                //{
                //    generator.GetBytes(key);
                //}
                //var securityKey = new SymmetricSecurityKey(key);
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var tokenHandler = new JwtSecurityTokenHandler();

                var claims = new[]
                {

            new Claim(JwtRegisteredClaimNames.Sub, user),
            new Claim("UserName",user),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims,
                    expires: DateTime.UtcNow.AddHours(expirytime),
                    signingCredentials: credentials
                );
                var tokenString = tokenHandler.WriteToken(token);
                TimeZoneInfo indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                var expirationTimeIst = TimeZoneInfo.ConvertTimeFromUtc(token.ValidTo, indiaTimeZone);
                var tokenResponse = new
                {
                    Token = tokenString,
                    ExpirationTime = expirationTimeIst
                };

                // Serialize the anonymous object to JSON
                string jsonString = JsonSerializer.Serialize(tokenResponse);
                return jsonString;
                //  return new JwtSecurityTokenHandler().WriteToken(token);
                // return tokenString;
            }
            catch (Exception ex) {
                return "";
            }
            
        }

        [HttpGet("getUserDetail/{EmployeeId}")]
        public async Task<IActionResult> getUserDetail(string EmployeeId)
        {
            try
            {
                // Fetch user detail from the repository
                var userDetail = await _userRepository.getUserDetail(EmployeeId);

                if (userDetail == null)
                {
                    // Return a response indicating the user was not found
                    return Ok(new { Data = "", Status = "Failure", Message = "User not found" });
                }

                // Return the user detail as JSON in the required format
                return Ok(new
                {
                    Data =  userDetail ,
                    Status = "Success",
                    Message = "User detail fetched successfully"
                });
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = "Error",
                    Message = "An error occurred",
                    ErrorDetails = ex.Message
                });
            }
        }


        [AllowAnonymous]
        [HttpGet("getResetPasswordUserDetail/{EmployeeId}")]
        public async Task<IActionResult> getResetPasswordUserDetail(string EmployeeId)
        {
            try
            {

                // Fetch user detail from the repository
                var userDetail = await _userRepository.getResetPasswordUserDetail(EmployeeId);

                if (userDetail == null)
                {
                    // Return a response indicating the user was not found
                    return Ok(new { Data = "", Status = "Failure", Message = "User not found" });
                }

                // Return the user detail as JSON in the required format
                return Ok(new
                {
                    Data = userDetail,
                    Status = "Success",
                    Message = "User detail fetched successfully"
                });
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = "Error",
                    Message = "An error occurred",
                    ErrorDetails = ex.Message
                });
            }
        }

        [HttpGet("getAllMenu")]
        public async Task<IActionResult> getAllMenu(string EmployeeId, long FacilityId)
        {
            try
            {
                var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var Menulist = await _userRepository.getAllMenu(EmployeeId, FacilityId);

                if (Menulist == null)
                {
                    // Return a response indicating the user was not found
                    return BadRequest(new { Data = "", Status = "Failure", Message = "Menu not found" });
                }

                // Return the user detail as JSON in the required format
                return Ok(Menulist);
              
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = "Error",
                    Message = "An error occurred",
                    ErrorDetails = ex.Message
                });
            }
        }

        [HttpGet("getFacilityRBAC/{EmployeeId}")]
        public async Task<IActionResult> getFacilityRBAC(string EmployeeId)
        {
            try
            {
                // Fetch user detail from the repository
                var facilityDetail = await _userRepository.getFacilityRBAC(EmployeeId);

                if (facilityDetail == null)
                {
                    // Return a response indicating the user was not found
                    return NotFound(facilityDetail);
                }

                // Return the user detail as JSON in the required format
                return Ok(facilityDetail);
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = Status.Failure,
                    Message = "An error occurred",
                });
            }
        }

        [HttpGet("getLicenseDetail/{CompanyCode}")]
        public async Task<IActionResult> getLicenseDetail(string CompanyCode)
        {
            try
            {
                // Fetch user detail from the repository
                var LicenseDetail = await _userRepository.getLicenseDetail(CompanyCode);

                if (LicenseDetail == null)
                {
                    // Return a response indicating the user was not found
                    return Ok(new { Data = "", Status = Status.Failure, Message = "Facility not found" });
                }

                // Return the user detail as JSON in the required format
                return Ok(LicenseDetail);
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = Status.Failure,
                    Message = "An error occurred",
                });
            }
        }
        
        [AllowAnonymous]
        [HttpGet("PageLoadData")]
        public async Task<IActionResult> PageLoadData()
        {
            try
            {
                // Fetch AD detail from the repository
                var adDetail = await _userRepository.getADDetail();

                if (adDetail == null)
                {
                    return Ok(new { Data = "", Status = Status.Failure, Message = "AD Configuration Details not found" });
                }

                return Ok(adDetail);
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = Status.Failure,
                    Message = "An error occurred",
                });
            }
        }

        [AllowAnonymous]
        [HttpGet("getAzureDetails/{CompanyCode}")]
        public async Task<IActionResult> getAzureDetails(string CompanyCode)
        {
            try
            {
                var AzureDetail = await _userRepository.getAzureDetails(CompanyCode);

                if (AzureDetail == null)
                {
                    return Ok(new { Data = "", Status = Status.Failure, Message = "Azure Detail not found" });
                }

                return Ok(AzureDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = Status.Failure,
                    Message = "An error occurred",
                });
            }
        }

        [AllowAnonymous]
        [HttpGet("ForgotPasswordMailTrigger/{EmployeeId}")]
        public async Task<IActionResult> ForgotPasswordMailTrigger(string EmployeeId)
        {
            try
            {
                var result = await _userRepository.ForgotPasswordMailTrigger(EmployeeId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = Status.Failure,
                    Message = "An error occurred",
                });
            }
        }

        [AllowAnonymous]
        [HttpGet("StaffAccessLock/{EmployeeId}")]
        public async Task<IActionResult> StaffAccessLock(string EmployeeId)
        {
            try
            {
                // Fetch user detail from the repository
                var staffAccessLock = await _userRepository.StaffAccessLock(EmployeeId);

                if (staffAccessLock == null)
                {
                    // Return a response indicating the user was not found
                    return NotFound(staffAccessLock);
                }

                // Return the user detail as JSON in the required format
                return Ok(staffAccessLock);
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = Status.Failure,
                    Message = "An error occurred",
                });
            }
        }
        [AllowAnonymous]
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
        {
            try
            {
                if (model == null || string.IsNullOrEmpty(model.EmployeeId) || string.IsNullOrEmpty(model.Password))
                {
                    return BadRequest(new { message = "Invalid request data." });
                }

                var result = await _userRepository.ResetPasswordAsync(model);
                if (result == null) // Ensure result is not null
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new
                    {
                        Data = "",
                        Status = "Error",
                        Message = "Failed to process request"
                    });
                }
                return Ok(new { message = result.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = "Error",
                    Message = "An unexpected error occurred. Please try again later.",
                    ErrorDetails = ex.Message // You may remove this in production
                });
            }
        }


        [HttpPost("TriggerOTPMail")]
        public async Task<IActionResult> TriggerOTPMail(UserMailOTP userMailOTP)
        {
            try
            {
                AESEncryption aES = new AESEncryption();
                userMailOTP.OTP = aES.DecryptData(userMailOTP.OTP);

                var optDetail = await _userRepository.TriggerOTPMail(userMailOTP);

                if (optDetail == null)
                {
                    // Return a response indicating the user was not found
                    return Ok(new { Data = "", Status = "Failure", Message = Message.Success });
                }

                // Return the user detail as JSON in the required format
                return Ok(new
                {
                    Data = "",
                    Status = "Success",
                    Message = Message.Success
                });
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = "Error",
                    Message = "An error occurred",
                    ErrorDetails = ex.Message
                });
            }
        }

    }
    


    internal class TokenRes
    {
        public string Token { get; set; }
        public DateTime ExpirationTime { get; set; }
    }
}


// using Azure;
// using Microsoft.AspNetCore.Authentication;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Configuration;
// using Microsoft.IdentityModel.Tokens;
// using Serilog;
// using System;
// using System.Collections.Generic;
// using System.DirectoryServices.AccountManagement;
// using System.IdentityModel.Tokens.Jwt;
// using System.Linq;
// using System.Net.NetworkInformation;
// using System.Security.Claims;
// using System.Security.Principal;
// using System.Text;
// using System.Text.Json;
// using System.Threading.Tasks;
// using WebAPI.Helpers.Common;
// using WebAPI.Models.Common;
// using WebAPI.Respository;
// using WebAPI.Respository.Contracts.Common;
// using WebAPI.Services.Contracts.Common;
// using WebAPI.Services.Implementation.Common;

// namespace A
// {
//     [Authorize]
//     [Route("api/[controller]")]
//     [ApiController]
//     public class LoginController : ControllerBase
//     {
//         private readonly LoginService _userRepository;
//         private readonly IConfiguration _configuration;
//         protected IErrorLogService _errorLogService;
//         protected AppDbContext _context;
//         private readonly IADConfigurationRepo _adConfigurationRepository;
        
//         public LoginController(LoginService accountService, IConfiguration configuration, IErrorLogService errorLogService, AppDbContext context,IADConfigurationRepo adConfigurationRepository)
//         {
//             _userRepository = accountService;
//             _configuration = configuration;
//             _errorLogService = errorLogService;
//             _context = context;
//             _adConfigurationRepository = adConfigurationRepository;
//         }

//         // GET: api/tbl_UserMst
//         [AllowAnonymous]
//         [HttpPost("Login")]
//         public async Task<IActionResult> Login(UserMaster login)
//         {
//             try
//             {
//                 // Retrieve the client's IP address
//                 var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
//                 AESEncryption aES = new AESEncryption();
//                 string usr = aES.EncryptData(login.EmployeeID);
//                 string pwd = aES.EncryptData(login.Password);
//                 if (!login.ADUserLogonName.IsNullOrEmpty())
//                 {
//                     login.ADUserLogonName = aES.DecryptData(login.ADUserLogonName);
//                 }
//                 if (!login.EmployeeID.IsNullOrEmpty())
//                 {
//                     login.EmployeeID = aES.DecryptData(login.EmployeeID);
//                     login.Password = aES.DecryptData(login.Password);
//                 }
//                 if (!login.MailId.IsNullOrEmpty())
//                 {
//                     login.MailId = aES.DecryptData(login.MailId);
//                 }
//                 // AD Authentication Configuration
//                 var adConfig = await _adConfigurationRepository.GetADConfiguration();
//                 if (login.IsAccreAdmin == true)
//                 {
//                     return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "DB", ipAddress);
//                 }
//                 else if (adConfig != null && adConfig.ADRequired)
//                 {
                    
//                     if (adConfig.ADIdentityProvider == "Windows")
//                     {
//                         if (login.EmployeeID.IsNullOrEmpty() && !login.ADUserLogonName.IsNullOrEmpty())
//                         {
//                             return await HandleWindowsLogin(login, ipAddress);
//                         }
//                         else
//                         {
//                             return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "DB", ipAddress);
//                         }
//                     }
//                     else if (adConfig.ADIdentityProvider == "Azure")
//                     {
//                         return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "Azure", ipAddress);
//                     }
//                 }
//                 else
//                 {
//                     return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "DB", ipAddress);
//                 }

//                 return Unauthorized(new { Data = "", Token = "", Message = "Authentication failed." });
//             }
//             catch (Exception ex)
//             {
//                 // Log the error (uncomment if needed)
//                 // await _errorLogService.LogErrorAsync(login.ModuleId, login.MenuId, "Login", ex.Message, ex.StackTrace, login.UserId);
//                 return StatusCode(500, new { Status = "Failure", Message = ex.Message });
//             }
//         }

//         // Helper method for Windows AD login
//         private async Task<IActionResult> HandleWindowsLogin(UserMaster login, string IpAddress)
//         {
//             using (var context = new PrincipalContext(ContextType.Domain))
//             {
//                 bool valid = context.ValidateCredentials(login.EmployeeID, login.Password);
//                 if (valid)
//                 {
//                     return await AuthenticateAndGenerateResponse(login.MailId, login.ADUserLogonName, login.EmployeeID, login.Password, "Windows", IpAddress);
//                 }
//                 else
//                 {
//                     return Ok(new { Data = "", Token = "", Message = "Invalid AD Username/Password." });
//                 }
//             }
//         }

//         // Helper method for successful login response - UPDATED WITH ROLES
//         private IActionResult GenerateSuccessResponse(UserAuthResult user, string refreshToken, List<string> roles)
//         {
//             if (user.AuthUser == null)
//             {
//                 return Ok(new
//                 {
//                     Status = "Error",
//                     Message = "Invalid User ID and Password"
//                 });
//             }

//             var EmpId = user.AuthUser.EmployeeID;
//             var Passwordflag = user.AuthUser.IsPasswordExpired;
//             var ResetLink = user.ResetLink;
//             var ResetMessage = user.Message;
            
//             // ✅ PASS ROLES TO TOKEN GENERATION
//             var tokenString = GenerateJwtToken(user.AuthUser.EmployeeID, roles);
//             TokenRes tokenResponse = JsonSerializer.Deserialize<TokenRes>(tokenString);

//             var SessionTimeout = user.GroupConfig?.SessionIdleTimeInMinutes * 60 * 1000 ?? 0;
//             var HeaderSkinColor = user.GroupConfig?.HeaderSkinColor ?? "";
//             var SidebarSkinColor = user.GroupConfig?.SidebarSkinColor ?? "";
//             var IsGroupwiseMaster = user.GroupConfig?.IsGroupwiseMaster ?? false;
//             var HomePagePendingTile = user.GroupConfig?.HomePagePendingTile ?? false;

//             return Ok(new
//             {
//                 Data = new[] { new { 
//                     EmployeeId = EmpId,
//                     Roles = roles // ✅ INCLUDE ROLES IN RESPONSE
//                 }},
//                 SessionTimeout,
//                 Passwordflag,
//                 ResetLink,
//                 ResetMessage,
//                 HeaderSkinColor,
//                 SidebarSkinColor,
//                 IsGroupwiseMaster,
//                 HomePagePendingTile,
//                 Status = "Success",
//                 AccessToken = tokenResponse.Token,
//                 ExpiryDate = tokenResponse.ExpirationTime,
//                 RefreshTok = refreshToken,
//                 Message = "Login Success"
//             });
//         }

//         // Helper method for user authentication and response generation - UPDATED WITH ROLES
//         private async Task<IActionResult> AuthenticateAndGenerateResponse(string mailId, string adUserLogonName, string employeeId, string password, string provider, string IpAddress)
//         {
//             var user = await _userRepository.AuthenticateUser(mailId, adUserLogonName, employeeId, password, provider, IpAddress);
//             if (user != null)
//             {
//                 // ✅ GET USER ROLES FROM USER DETAIL
//                 var userDetail = await _userRepository.getUserDetail(employeeId);
//                 var userRoles = ExtractRolesFromUserDetail(userDetail);
                
//                 // ✅ DEBUG: Check what roles we're getting
//                 Console.WriteLine($"🔍 Roles extracted: {string.Join(", ", userRoles)}");
                
//                 var refreshToken = GenerateRefreshToken();
//                 Response.Headers.Add("Refresh-Token", refreshToken);
//                 return GenerateSuccessResponse(user, refreshToken, userRoles);
//             }
//             else
//             {
//                 return Ok(new { Data = "", Token = "", Message = "User isn't mapped or blocked with our Application" });
//             }
//         }

//         // ✅ ADD THIS METHOD TO EXTRACT ROLES FROM USERDETAIL
//         private List<string> ExtractRolesFromUserDetail(UserDetail userDetail)
//         {
//             var roles = new List<string>();

//             if (userDetail == null)
//             {
//                 Console.WriteLine("❌ UserDetail is null");
//                 return new List<string> { "User" };
//             }

//             Console.WriteLine($"🔍 UserDetail ApplicableRoles count: {userDetail.ApplicableRoles?.Count}");

//             // ✅ EXTRACT FROM ApplicableRoles
//             if (userDetail.ApplicableRoles != null && userDetail.ApplicableRoles.Any())
//             {
//                 // Get unique role names from ApplicableRoles
//                 roles = userDetail.ApplicableRoles
//                     .Where(role => !string.IsNullOrEmpty(role.ApplicationRole))
//                     .Select(role => role.ApplicationRole)
//                     .Distinct()
//                     .ToList();
                
//                 Console.WriteLine($"✅ Extracted roles: {string.Join(", ", roles)}");
//             }
//             else
//             {
//                 Console.WriteLine("❌ No ApplicableRoles found");
//             }

//             // ✅ ALSO CHECK StaffCategoryName as a fallback role
//             if (!string.IsNullOrEmpty(userDetail.StaffCategoryName) && !roles.Contains(userDetail.StaffCategoryName))
//             {
//                 roles.Add(userDetail.StaffCategoryName);
//                 Console.WriteLine($"✅ Added StaffCategoryName as role: {userDetail.StaffCategoryName}");
//             }

//             return roles.Any() ? roles : new List<string> { "User" };
//         }

//         private string GenerateRefreshToken()
//         {
//             // Generate and return the refresh token
//             return Guid.NewGuid().ToString();
//         }

//         [AllowAnonymous]
//         [HttpPost("ReGenerateJwtToken")]
//         public Task<IActionResult> ReGenerateJwtToken(string user)
//         {
//             IActionResult response = Unauthorized();
//             try
//             {
//                 var secretKey = _configuration["Jwt:Secret"];
//                 var issuer = _configuration["Jwt:Issuer"];
//                 var audience = _configuration["Jwt:Audience"];
//                 int expirytime = Convert.ToInt32(_configuration["Jwt:ExpirationHours"]);

//                 var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
//                 var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

//                 var tokenHandler = new JwtSecurityTokenHandler();

//                 var claims = new[]
//                 {
//             new Claim(JwtRegisteredClaimNames.Sub, user),
//             new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
//                 };

//                 var token = new JwtSecurityToken(
//                     issuer: issuer,
//                     audience: audience,
//                     claims,
//                     expires: DateTime.Now.AddHours(expirytime),
//                     signingCredentials: credentials
//                 );
//                 var tokenString = tokenHandler.WriteToken(token);

//                 var tokenResponse = new
//                 {
//                     Token = tokenString,
//                     ExpirationTime = token.ValidTo
//                 };

//                 // Serialize the anonymous object to JSON
//                 string jsonString = JsonSerializer.Serialize(tokenResponse);

//                 return Task.FromResult(response = Ok(new { success = true, token = jsonString, message = "" }));
//                 //return tokenString;
//             }
//             catch (Exception ex)
//             {
//                 return Task.FromResult(response = Ok(new { success = false, token = "", message = ex.Message }));
//             }
//         }

//         // ✅ UPDATED JWT TOKEN GENERATION WITH ROLES
//         private string GenerateJwtToken(string user, List<string> roles = null)
//         {
//             try
//             {
//                 var secretKey = _configuration["Jwt:Secret"];
//                 var issuer = _configuration["Jwt:Issuer"];
//                 var audience = _configuration["Jwt:Audience"];
//                 int expirytime = Convert.ToInt32(_configuration["Jwt:ExpirationHours"]);

//                 var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
//                 var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

//                 var tokenHandler = new JwtSecurityTokenHandler();

//                 // ✅ CHANGE TO List<Claim> SO WE CAN ADD ROLES DYNAMICALLY
//                 var claims = new List<Claim>
//                 {
//                     new Claim(JwtRegisteredClaimNames.Sub, user),
//                     new Claim("UserName", user),
//                     new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
//                 };

//                 // ✅ CRITICAL: ADD ROLES TO CLAIMS
//                 if (roles != null && roles.Any())
//                 {
//                     foreach (var role in roles)
//                     {
//                         claims.Add(new Claim(ClaimTypes.Role, role));
//                         Console.WriteLine($"✅ Adding role to token: {role}");
//                     }
//                 }
//                 else
//                 {
//                     Console.WriteLine("⚠️ No roles provided for token generation");
//                 }

//                 var token = new JwtSecurityToken(
//                     issuer: issuer,
//                     audience: audience,
//                     claims: claims, // ✅ NOW INCLUDES ROLES
//                     expires: DateTime.UtcNow.AddHours(expirytime),
//                     signingCredentials: credentials
//                 );
                
//                 var tokenString = tokenHandler.WriteToken(token);
//                 TimeZoneInfo indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
//                 var expirationTimeIst = TimeZoneInfo.ConvertTimeFromUtc(token.ValidTo, indiaTimeZone);
                
//                 var tokenResponse = new
//                 {
//                     Token = tokenString,
//                     ExpirationTime = expirationTimeIst
//                 };

//                 // ✅ DEBUG: Verify token contents
//                 DebugTokenContents(tokenString);

//                 return JsonSerializer.Serialize(tokenResponse);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"❌ Token generation error: {ex.Message}");
//                 return "";
//             }
//         }

//         // ✅ ADD THIS DEBUG METHOD
//         private void DebugTokenContents(string token)
//         {
//             try
//             {
//                 var handler = new JwtSecurityTokenHandler();
//                 var jwtToken = handler.ReadJwtToken(token);
                
//                 Console.WriteLine("🔍 JWT TOKEN CLAIMS:");
//                 foreach (var claim in jwtToken.Claims)
//                 {
//                     Console.WriteLine($"  {claim.Type}: {claim.Value}");
//                 }
                
//                 // Check specifically for role claims
//                 var roleClaims = jwtToken.Claims.Where(c => c.Type == ClaimTypes.Role || c.Type == "role").ToList();
//                 if (roleClaims.Any())
//                 {
//                     Console.WriteLine($"✅ ROLE CLAIMS FOUND: {string.Join(", ", roleClaims.Select(c => c.Value))}");
//                 }
//                 else
//                 {
//                     Console.WriteLine("❌ NO ROLE CLAIMS FOUND IN TOKEN");
//                 }
//                 Console.WriteLine("----------------------------------------");
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"❌ Error reading token: {ex.Message}");
//             }
//         }

//         [HttpGet("getUserDetail/{EmployeeId}")]
//         public async Task<IActionResult> getUserDetail(string EmployeeId)
//         {
//             try
//             {
//                 // Fetch user detail from the repository
//                 var userDetail = await _userRepository.getUserDetail(EmployeeId);

//                 if (userDetail == null)
//                 {
//                     // Return a response indicating the user was not found
//                     return Ok(new { Data = "", Status = "Failure", Message = "User not found" });
//                 }

//                 // Return the user detail as JSON in the required format
//                 return Ok(new
//                 {
//                     Data =  userDetail ,
//                     Status = "Success",
//                     Message = "User detail fetched successfully"
//                 });
//             }
//             catch (Exception ex)
//             {
//                 // Handle exceptions and return an error response
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = "Error",
//                     Message = "An error occurred",
//                     ErrorDetails = ex.Message
//                 });
//             }
//         }

//         [AllowAnonymous]
//         [HttpGet("getResetPasswordUserDetail/{EmployeeId}")]
//         public async Task<IActionResult> getResetPasswordUserDetail(string EmployeeId)
//         {
//             try
//             {

//                 // Fetch user detail from the repository
//                 var userDetail = await _userRepository.getResetPasswordUserDetail(EmployeeId);

//                 if (userDetail == null)
//                 {
//                     // Return a response indicating the user was not found
//                     return Ok(new { Data = "", Status = "Failure", Message = "User not found" });
//                 }

//                 // Return the user detail as JSON in the required format
//                 return Ok(new
//                 {
//                     Data = userDetail,
//                     Status = "Success",
//                     Message = "User detail fetched successfully"
//                 });
//             }
//             catch (Exception ex)
//             {
//                 // Handle exceptions and return an error response
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = "Error",
//                     Message = "An error occurred",
//                     ErrorDetails = ex.Message
//                 });
//             }
//         }

//         [HttpGet("getAllMenu")]
//         public async Task<IActionResult> getAllMenu(string EmployeeId, long FacilityId)
//         {
//             try
//             {
//                 var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
//                 var Menulist = await _userRepository.getAllMenu(EmployeeId, FacilityId);

//                 if (Menulist == null)
//                 {
//                     // Return a response indicating the user was not found
//                     return BadRequest(new { Data = "", Status = "Failure", Message = "Menu not found" });
//                 }

//                 // Return the user detail as JSON in the required format
//                 return Ok(Menulist);
              
//             }
//             catch (Exception ex)
//             {
//                 // Handle exceptions and return an error response
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = "Error",
//                     Message = "An error occurred",
//                     ErrorDetails = ex.Message
//                 });
//             }
//         }

//         [HttpGet("getFacilityRBAC/{EmployeeId}")]
//         public async Task<IActionResult> getFacilityRBAC(string EmployeeId)
//         {
//             try
//             {
//                 // Fetch user detail from the repository
//                 var facilityDetail = await _userRepository.getFacilityRBAC(EmployeeId);

//                 if (facilityDetail == null)
//                 {
//                     // Return a response indicating the user was not found
//                     return NotFound(facilityDetail);
//                 }

//                 // Return the user detail as JSON in the required format
//                 return Ok(facilityDetail);
//             }
//             catch (Exception ex)
//             {
//                 // Handle exceptions and return an error response
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = Status.Failure,
//                     Message = "An error occurred",
//                 });
//             }
//         }

//         [HttpGet("getLicenseDetail/{CompanyCode}")]
//         public async Task<IActionResult> getLicenseDetail(string CompanyCode)
//         {
//             try
//             {
//                 // Fetch user detail from the repository
//                 var LicenseDetail = await _userRepository.getLicenseDetail(CompanyCode);

//                 if (LicenseDetail == null)
//                 {
//                     // Return a response indicating the user was not found
//                     return Ok(new { Data = "", Status = Status.Failure, Message = "Facility not found" });
//                 }

//                 // Return the user detail as JSON in the required format
//                 return Ok(LicenseDetail);
//             }
//             catch (Exception ex)
//             {
//                 // Handle exceptions and return an error response
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = Status.Failure,
//                     Message = "An error occurred",
//                 });
//             }
//         }
        
//         [AllowAnonymous]
//         [HttpGet("PageLoadData")]
//         public async Task<IActionResult> PageLoadData()
//         {
//             try
//             {
//                 // Fetch AD detail from the repository
//                 var adDetail = await _userRepository.getADDetail();

//                 if (adDetail == null)
//                 {
//                     return Ok(new { Data = "", Status = Status.Failure, Message = "AD Configuration Details not found" });
//                 }

//                 return Ok(adDetail);
//             }
//             catch (Exception ex)
//             {
//                 // Handle exceptions and return an error response
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = Status.Failure,
//                     Message = "An error occurred",
//                 });
//             }
//         }

//         [AllowAnonymous]
//         [HttpGet("getAzureDetails/{CompanyCode}")]
//         public async Task<IActionResult> getAzureDetails(string CompanyCode)
//         {
//             try
//             {
//                 var AzureDetail = await _userRepository.getAzureDetails(CompanyCode);

//                 if (AzureDetail == null)
//                 {
//                     return Ok(new { Data = "", Status = Status.Failure, Message = "Azure Detail not found" });
//                 }

//                 return Ok(AzureDetail);
//             }
//             catch (Exception ex)
//             {
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = Status.Failure,
//                     Message = "An error occurred",
//                 });
//             }
//         }

//         [AllowAnonymous]
//         [HttpGet("ForgotPasswordMailTrigger/{EmployeeId}")]
//         public async Task<IActionResult> ForgotPasswordMailTrigger(string EmployeeId)
//         {
//             try
//             {
//                 var result = await _userRepository.ForgotPasswordMailTrigger(EmployeeId);

//                 return Ok(result);
//             }
//             catch (Exception ex)
//             {
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = Status.Failure,
//                     Message = "An error occurred",
//                 });
//             }
//         }

//         [AllowAnonymous]
//         [HttpGet("StaffAccessLock/{EmployeeId}")]
//         public async Task<IActionResult> StaffAccessLock(string EmployeeId)
//         {
//             try
//             {
//                 // Fetch user detail from the repository
//                 var staffAccessLock = await _userRepository.StaffAccessLock(EmployeeId);

//                 if (staffAccessLock == null)
//                 {
//                     // Return a response indicating the user was not found
//                     return NotFound(staffAccessLock);
//                 }

//                 // Return the user detail as JSON in the required format
//                 return Ok(staffAccessLock);
//             }
//             catch (Exception ex)
//             {
//                 // Handle exceptions and return an error response
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = Status.Failure,
//                     Message = "An error occurred",
//                 });
//             }
//         }
//         [AllowAnonymous]
//         [HttpPost("ResetPassword")]
//         public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
//         {
//             try
//             {
//                 if (model == null || string.IsNullOrEmpty(model.EmployeeId) || string.IsNullOrEmpty(model.Password))
//                 {
//                     return BadRequest(new { message = "Invalid request data." });
//                 }

//                 var result = await _userRepository.ResetPasswordAsync(model);
//                 if (result == null) // Ensure result is not null
//                 {
//                     return StatusCode(StatusCodes.Status500InternalServerError, new
//                     {
//                         Data = "",
//                         Status = "Error",
//                         Message = "Failed to process request"
//                     });
//                 }
//                 return Ok(new { message = result.Message });
//             }
//             catch (Exception ex)
//             {
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = "Error",
//                     Message = "An unexpected error occurred. Please try again later.",
//                     ErrorDetails = ex.Message // You may remove this in production
//                 });
//             }
//         }

//         [HttpPost("TriggerOTPMail")]
//         public async Task<IActionResult> TriggerOTPMail(UserMailOTP userMailOTP)
//         {
//             try
//             {
//                 AESEncryption aES = new AESEncryption();
//                 userMailOTP.OTP = aES.DecryptData(userMailOTP.OTP);

//                 var optDetail = await _userRepository.TriggerOTPMail(userMailOTP);

//                 if (optDetail == null)
//                 {
//                     // Return a response indicating the user was not found
//                     return Ok(new { Data = "", Status = "Failure", Message = Message.Success });
//                 }

//                 // Return the user detail as JSON in the required format
//                 return Ok(new
//                 {
//                     Data = "",
//                     Status = "Success",
//                     Message = Message.Success
//                 });
//             }
//             catch (Exception ex)
//             {
//                 // Handle exceptions and return an error response
//                 return StatusCode(StatusCodes.Status500InternalServerError, new
//                 {
//                     Data = "",
//                     Status = "Error",
//                     Message = "An error occurred",
//                     ErrorDetails = ex.Message
//                 });
//             }
//         }
//     }

//     internal class TokenRes
//     {
//         public string Token { get; set; }
//         public DateTime ExpirationTime { get; set; }
//     }
// }