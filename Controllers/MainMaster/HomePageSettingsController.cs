using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SQLitePCL;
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
    public class HomePageSettingsController : Controller
    {
        private readonly IHomePageSettingsService _homePageSettingService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        public HomePageSettingsController(AppDbContext context, IHomePageSettingsService homePageSettingService, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _homePageSettingService = homePageSettingService;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }
        
        [HttpGet("PageLoadData/{LoginUserId}")]
        public async Task<IActionResult> PageLoadData(long LoginUserId)
        {
            try
            {
                var result = await _homePageSettingService.PageLoadData(LoginUserId);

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

        [HttpGet("GetOrganizationMenu/{LoginUserId}")]
        public async Task<IActionResult> GetOrganizationMenu(long LoginUserId)
        {
            try
            {
                var result = await _homePageSettingService.GetOrganizationMenu(LoginUserId);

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

        [HttpGet("GetUserMenu/{LoginUserId}")]
        public async Task<IActionResult> GetUserMenu(long LoginUserId)
        {
            try
            {
                var result = await _homePageSettingService.GetUserMenu(LoginUserId);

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

        [HttpPost("CreateOrganizationLevelMenu")]
        public async Task<IActionResult> CreateOrganizationMenu([FromBody] List<MM_HomePageSetting_Organization> organizations)
        {
            if (organizations == null || !organizations.Any())
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _homePageSettingService.CreateOrganizationMenus(organizations);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(CreateOrganizationMenu), null, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    organizations?.FirstOrDefault()?.ModuleId ?? 0,
                    organizations?.FirstOrDefault()?.MenuId ?? 0,
                    "CreateOrganizationMenu - Controller",
                    ex.Message,
                    ex.StackTrace,
                    organizations?.FirstOrDefault()?.LoginUserId ?? 0
                );

                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPost("CreateUserLevelMenu")]
        public async Task<IActionResult> CreateUserLevelMenus([FromBody] List<MM_HomePageSetting_User> userLevels)
        {
            if (userLevels == null || !userLevels.Any())
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _homePageSettingService.CreateUserLevelMenus(userLevels);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(CreateUserLevelMenus), null, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    userLevels?.FirstOrDefault()?.ModuleId ?? 0,
                    userLevels?.FirstOrDefault()?.MenuId ?? 0,
                    "CreateUserLevelMenu - Controller",
                    ex.Message,
                    ex.StackTrace,
                    userLevels?.FirstOrDefault()?.LoginUserId ?? 0
                );

                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpGet("GetPendingTasks/{LoginUserId}")]
        public async Task<IActionResult> GetPendingTasks(long LoginUserId)
        {
            try
            {
                var result = await _homePageSettingService.GetPendingTasks(LoginUserId);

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

        [HttpPut("UpdatePendingTasks")]
        public async Task<IActionResult> UpdatePendingTasks([FromBody] HomePageList homePageList)
        {
            if (homePageList == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid User data",
                    Data = null
                });
            }

            try
            {
                var result = await _homePageSettingService.UpdatePendingTasks(homePageList);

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

    }
}
