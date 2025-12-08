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
    public class IncidentDashboardController : Controller
    {
        private readonly IIncidentDashboardService _incidentDashboardService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public IncidentDashboardController(AppDbContext context, IIncidentDashboardService incidentDashboardService, IErrorLogService errorLogService)
        {
            _incidentDashboardService = incidentDashboardService;
            _errorLogService = errorLogService;
            _context = context;
        }
        [HttpGet("PageLoadActionData/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _incidentDashboardService.PageLoadActionData(ModuleId, MenuId, LoginUserId, FacilityId);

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

        [HttpPost("GenerateIncidentDashBoardFilterReport")]
        public async Task<IActionResult> GenerateIncidentDashBoardFilterReport([FromBody] IncidentDashboardReportParams incidentDashboardReportParams)
        {
            try
            {
                var result = await _incidentDashboardService.GenerateIncidentDashBoardFilterReport(incidentDashboardReportParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDashboardReportParams.ModuleId, incidentDashboardReportParams.MenuId, "Get Dashboard Filter reports", ex.Message, ex.StackTrace, incidentDashboardReportParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetIncidentDetails")]
        public async Task<IActionResult> GetIncidentDetails([FromBody] IncidentDashboardReportParams incidentDashboardReportParams)
        {
            try
            {
                var result = await _incidentDashboardService.GetIncidentDetails(incidentDashboardReportParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDashboardReportParams.ModuleId, incidentDashboardReportParams.MenuId, "Get Incident Details", ex.Message, ex.StackTrace, incidentDashboardReportParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDashboardFilterReports/{DownloadType}")]
        public async Task<IActionResult> DownloadDashboardFilterReports([FromBody] IncidentDashboardReportParams incidentDashboardReportParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentDashboardService.DownloadDashboardFilterReports(incidentDashboardReportParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentDashboardReportParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"{incidentDashboardReportParams.SelectedGraphType}_Reports_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDashboardReportParams.ModuleId, incidentDashboardReportParams.MenuId, "DownloadDashboardFilterReports", ex.Message, ex.StackTrace, incidentDashboardReportParams.LoginUserId);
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
