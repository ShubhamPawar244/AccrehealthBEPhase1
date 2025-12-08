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
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Implementation.Common;
using WebAPI.Services.Implementation.Incident;

namespace WebAPI.Controllers.Incident
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentInvestigationApprovalController : Controller
    {       
        private readonly IIncidentInvestigationApprovalService _IncidentInvestigationApprovalService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public IncidentInvestigationApprovalController(AppDbContext context, IIncidentInvestigationApprovalService IncidentInvestigationApprovalService, IErrorLogService errorLogService)
        {
            _IncidentInvestigationApprovalService = IncidentInvestigationApprovalService;
            _errorLogService = errorLogService;
            _context = context;
        }

        [HttpGet("PageLoadData/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _IncidentInvestigationApprovalService.PageLoadData(ModuleId, MenuId, LoginUserId, FacilityId);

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

        [HttpPost("GetIncidentInvestigationApprovalPending")]
        public async Task<IActionResult> GetIncidentInvestigationApprovalPending([FromBody] IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams)
        {
            try
            {
                var result = await _IncidentInvestigationApprovalService.GetIncidentInvestigationApprovalPending(incidentInvestigationApprovalListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "Get Incident Investigation Approval Pending", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetIncidentInvestigationApprovalCompleted")]
        public async Task<IActionResult> GetIncidentInvestigationApprovalCompleted([FromBody] IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams)
        {
            try
            {
                var result = await _IncidentInvestigationApprovalService.GetIncidentInvestigationApprovalCompleted(incidentInvestigationApprovalListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "Get Incident Investigation Approval Completed", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentDetailsById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                var result = await _IncidentInvestigationApprovalService.GetIncidentDetailsById(IncidentId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentApprovalDetailsById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                var result = await _IncidentInvestigationApprovalService.GetIncidentApprovalDetailsById(IncidentId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentInvestigationDetailsById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentInvestigationDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _IncidentInvestigationApprovalService.GetIncidentInvestigationDetailsById(IncidentId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentInvestigationApprovalDetailsById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentInvestigationApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _IncidentInvestigationApprovalService.GetIncidentInvestigationApprovalDetailsById(IncidentId, LoginUserId, ModuleId, MenuId);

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

        [HttpPut("UpdateIncidentInvestigationApproval")]
        public async Task<IActionResult> UpdateIncidentInvestigationApprovalAsync([FromQuery] long incidentId, [FromQuery] long loginUserId, [FromQuery] int moduleId, [FromQuery] int menuId, string approverStatus, string approverRemarks)
        {
            try
            {
                var result = await _IncidentInvestigationApprovalService.UpdateIncidentInvestigationApprovalAsync(incidentId, loginUserId, moduleId, menuId, approverStatus, approverRemarks);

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

        [HttpPost("DownloadInvestigationApprovalPending/{DownloadType}")]
        public async Task<IActionResult> DownloadInvestigationApprovalPending([FromBody] IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentInvestigationApprovalService.DownloadInvestigationApprovalPending(incidentInvestigationApprovalListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"InvestigationPendingReport_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadInvestigationApprovalCompleted/{DownloadType}")]
        public async Task<IActionResult> DownloadInvestigationApprovalCompleted([FromBody] IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentInvestigationApprovalService.DownloadInvestigationApprovalCompleted(incidentInvestigationApprovalListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"InvestigationApprovalCompletedReport_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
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
