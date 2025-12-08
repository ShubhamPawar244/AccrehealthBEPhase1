using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationRoleController : ControllerBase
    {
        private readonly IApplicationRoleService _applicationRoleService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public ApplicationRoleController(AppDbContext context, IApplicationRoleService applicationRoleService, IErrorLogService errorLogService) 
        {
            _applicationRoleService = applicationRoleService;
            _errorLogService = errorLogService;
            _context = context;
        }
       
        
        [HttpPost("GetAllRoles")]
        public async Task<IActionResult> GetAllRoles([FromBody] RoleListParams roleListParams)
        {
            try
            {                
                var result = await _applicationRoleService.GetAllRoles(roleListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(roleListParams.ModuleId, roleListParams.MenuId, "GetAllRoles", ex.Message, ex.StackTrace, roleListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }



        [HttpGet("GetRoleById/{RoleId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetRoleById(int RoleId, long LoginUserId, int MenuId)
        {
            try
            {

                var result = await _applicationRoleService.GetRoleById(RoleId, LoginUserId, MenuId);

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


        [HttpPost]
        public async Task<IActionResult> CreateApplicationRole([FromBody] MM_ApplicationRole mM_ApplicationRole)
        {
            if (mM_ApplicationRole == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Application Role data",
                    Data = null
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
                var result = await _applicationRoleService.CreateApplicationRole(mM_ApplicationRole);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "CreateApplicationRole - Controller", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }


        [HttpPut]
        public async Task<IActionResult> UpdateApplicationRole([FromBody] MM_ApplicationRole mM_ApplicationRole)
        {
            if (mM_ApplicationRole == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Application Role data",
                    Data = null
                });
            }

            try
            {

                var result = await _applicationRoleService.UpdateApplicationRole(mM_ApplicationRole);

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


        [HttpDelete("{RoleId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteApplicationRole(int RoleId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _applicationRoleService.DeleteApplicationRole(RoleId, LoginUserId, MenuId);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        // ----------------------- Map Application Role  -------------------------//

        [HttpGet("GetRoleCategoryMaping/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetRoleCategoryMapping(long LoginUserId, int MenuId)
        {
            try
            {

                var result = await _applicationRoleService.GetRoleCategoryMapping(LoginUserId, MenuId);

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

        [HttpPut("UpdateRoleCategoryMapping")]
        public async Task<IActionResult> UpdateRoleCategoryMapping([FromBody] MM_ApplicatoinRoleCategoryMapping mM_ApplicatoinRoleCategoryMapping)
        {
            if (mM_ApplicatoinRoleCategoryMapping == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid data",
                    Data = null
                });
            }

            try
            {

                var result = await _applicationRoleService.UpdateRoleCategoryMapping(mM_ApplicatoinRoleCategoryMapping);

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

        [HttpPost("DownloadData/{DownloadType}")]
        public async Task<IActionResult> DownloadData([FromBody] RoleListParams roleListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _applicationRoleService.DownloadData(roleListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == roleListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(roleListParams.ModuleId, roleListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, roleListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("GetApplicationRolesSearch")]
        public async Task<IActionResult> GetApplicationRolesSearch([FromBody] RoleListSearchParams roleListParams)
        {
            try
            {
                var result = await _applicationRoleService.GetApplicationRolesSearch(roleListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(roleListParams.ModuleId, roleListParams.MenuId, "GetApplicationRolesSearch", ex.Message, ex.StackTrace, roleListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

    }
}
