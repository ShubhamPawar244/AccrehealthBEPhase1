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

namespace WebAPI.Controllers.Common
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        public DashboardController(AppDbContext context, IDashboardService dashboardService, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _dashboardService = dashboardService;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        [HttpGet("GetFavouritePages/{LoginUserId}")]
        public async Task<IActionResult> GetFavouritePages(long LoginUserId)
        {
            try
            {
                var result = await _dashboardService.GetFavouritePages(LoginUserId);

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

        [HttpPost("GetDashboardMenus")]
        public async Task<IActionResult> GetDashboardMenus([FromBody] HomePageDashboardParam homePageDashboardParam)
        {
            try
            {
                var result = await _dashboardService.GetHomeDashboardTilesCount(homePageDashboardParam);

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

    }
}
