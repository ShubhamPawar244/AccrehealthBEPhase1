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
    public class IncidentOpinionController:Controller
    {
        private readonly IIncidentOpinionService _IncidentOpinionService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public IncidentOpinionController(AppDbContext context, IIncidentOpinionService IncidentOpinionService, IErrorLogService errorLogService)
        {
            _IncidentOpinionService = IncidentOpinionService;
            _errorLogService = errorLogService;
            _context = context;
        }
        [HttpGet("PageLoadOpinionData/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> PageLoadOpinionData(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _IncidentOpinionService.PageLoadOpinionData(ModuleId, MenuId, LoginUserId, FacilityId);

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

        [HttpPost("GetIncidentOpinionPending")]
        public async Task<IActionResult> GetIncidentOpinionPending([FromBody] IncidentOpinionListParams incidentOpinionListParams)
        {
            try
            {
                var result = await _IncidentOpinionService.GetIncidentOpinionPending(incidentOpinionListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "Get Incidents Opinion Pending", ex.Message, ex.StackTrace, incidentOpinionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetIncidentOpinionComplete")]
        public async Task<IActionResult> GetIncidentOpinionComplete([FromBody] IncidentOpinionListParams incidentOpinionListParams)
        {
            try
            {
                var result = await _IncidentOpinionService.GetIncidentOpinionComplete(incidentOpinionListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "Get Incidents Opinion Pending", ex.Message, ex.StackTrace, incidentOpinionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentOpinionPending/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentOpinionPending([FromBody] IncidentOpinionListParams incidentOpinionListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentOpinionService.DownloadDataIncidentOpinionPending(incidentOpinionListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentOpinionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"InvestigationPendingReport_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, incidentOpinionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentOpinionComplete/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentOpinionComplete([FromBody] IncidentOpinionListParams incidentOpinionListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentOpinionService.DownloadDataIncidentOpinionComplete(incidentOpinionListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentOpinionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"InvestigationPendingReport_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentOpinionListParams.ModuleId, incidentOpinionListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, incidentOpinionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentOpinionDetilsPendingById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentOpinionDetilsPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                var result = await _IncidentOpinionService.GetIncidentOpinionDetailsPendingById(IncidentId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentApprovalPendingById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentApprovalPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                var result = await _IncidentOpinionService.GetIncidentApprovalPendingById(IncidentId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentOpinionCompletedById/{OpinionId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentOpinionCompletedById(long OpinionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                var result = await _IncidentOpinionService.GetIncidentOpinionCompletedById(OpinionId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentOpinionPendingById/{OpinionId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentOpinionPendingById(long OpinionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                var result = await _IncidentOpinionService.GetIncidentOpinionPendingtabById(OpinionId, LoginUserId, ModuleId, MenuId);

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

        [HttpPut]
        public async Task<IActionResult> UpdateOpinionPending([FromBody] IncidentOpinion incidentOpinion)
        {
            if (incidentOpinion == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _IncidentOpinionService.UpdateOpinionPending(incidentOpinion);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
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
