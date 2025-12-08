using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Implementation.Incident;
namespace WebAPI.Controllers.Incident
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentCustomDashboardController : Controller
    {
        private readonly IIncidentCustomDashboardService _incidentCustomDashboardService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public IncidentCustomDashboardController(AppDbContext context, IIncidentCustomDashboardService incidentCustomDashboardService, IErrorLogService errorLogService)
        {
            _incidentCustomDashboardService = incidentCustomDashboardService;
            _errorLogService = errorLogService;
            _context = context;
        }
        [HttpGet("PageLoadActionData/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _incidentCustomDashboardService.PageLoadActionData(ModuleId, MenuId, LoginUserId, FacilityId);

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

 
        [HttpPost("GetCustomDashboardReports")]
        public async Task<IActionResult> GetCustomDashboardReports([FromBody] CustomDashboardFilterParams customDashboardFilterParams)
        {
            try
            {
                var result = await _incidentCustomDashboardService.GetCustomDashboardReports(customDashboardFilterParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(customDashboardFilterParams.ModuleId, customDashboardFilterParams.MenuId, "Get Custom Dashboard Filter reports", ex.Message, ex.StackTrace, customDashboardFilterParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        [HttpPost("GetCustomDashboard")]
        public async Task<IActionResult> GetCustomDashboard([FromBody] CustomDashboardFilterParams customDashboardFilterParams)
        {
            try
            {
                var result = await _incidentCustomDashboardService.GetCustomDashboard(customDashboardFilterParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(customDashboardFilterParams.ModuleId, customDashboardFilterParams.MenuId, "GetCustomDashboard", ex.Message, ex.StackTrace, customDashboardFilterParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("CreateCustomDashboard")]
        public async Task<IActionResult> CreateCustomDashboard([FromBody] CustomDashboardParams customDashboardParams)
        {
            try
            {
                var result = await _incidentCustomDashboardService.CreateCustomDashboard(customDashboardParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(customDashboardParams.ModuleId, customDashboardParams.MenuId, "Create Custom Dashboard", ex.Message, ex.StackTrace, customDashboardParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        [HttpPost("SaveCustomDashboardDetails")]
        public async Task<IActionResult> SaveCustomDashboardDetails([FromBody] CustomDashboardParams customDashboardParams)
        {
            try
            {
                var result = await _incidentCustomDashboardService.SaveCustomDashboardDetails(customDashboardParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(customDashboardParams.ModuleId, customDashboardParams.MenuId, "Save CustomDashboard Details", ex.Message, ex.StackTrace, customDashboardParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }


        [HttpDelete("DeleteCustomDashboardDetailsById/{CustomDashboardDetailsId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteCustomDashboardDetailsById(int CustomDashboardDetailsId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCustomDashboardService.DeleteCustomDashboardDetailsById(CustomDashboardDetailsId, LoginUserId, MenuId);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }


        [HttpDelete("DeleteCustomDashboardById/{CustomDashboardId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteCustomDashboardById(int CustomDashboardId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCustomDashboardService.DeleteCustomDashboards(CustomDashboardId, LoginUserId, MenuId);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }


    }
}
