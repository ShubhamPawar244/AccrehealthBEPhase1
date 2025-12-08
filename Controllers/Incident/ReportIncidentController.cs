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
    public class ReportIncidentController : ControllerBase
    {
        private readonly IReportIncidentService _reportIncidentService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        private readonly AttachmentDownload _attachmentDownload;
        public ReportIncidentController(AppDbContext context, IReportIncidentService reportIncidentService, IErrorLogService errorLogService) 
        {
            _reportIncidentService = reportIncidentService;
            _errorLogService = errorLogService;
            _context = context;
            _attachmentDownload = new AttachmentDownload();
        }

        [AllowAnonymous]
        [HttpGet("BriefPageLoadData")]
        public async Task<IActionResult> BriefPageLoadData()
        {
            try
            {
                var result = await _reportIncidentService.BriefPageLoadData();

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

        [AllowAnonymous]
        [HttpGet("BriefLoadDesignation/{DepartmentId}")]
        public async Task<IActionResult> BriefLoadDesignation(int DepartmentId)
        {
            try
            {
                var result = await _reportIncidentService.BriefLoadDesignation(DepartmentId);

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

        [AllowAnonymous]
        [HttpGet("BriefLoadStaff/{FacilityId}")]
        public async Task<IActionResult> BriefLoadStaff(int FacilityId)
        {
            try
            {
                var result = await _reportIncidentService.BriefLoadStaff(FacilityId);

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


        [AllowAnonymous]
        [HttpPost("CreateBriefIncident")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateBriefIncident([FromForm] string briefIncidentSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(briefIncidentSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var briefIncident = JsonConvert.DeserializeObject<BriefIncidentSave>(briefIncidentSave);
            if (briefIncident == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            } 
            // Check if attachments are uploaded
            if (attachments != null)
            {
                // Validate total size of attachments
                long totalSize = attachments.Sum(file => file.Length);
                if (totalSize > 100 * 1024 * 1024) // 100 MB limit for all files combined
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Total file size exceeds 100 MB.",
                        Data = null
                    });
                }
                    // return BadRequest(new { message =  });

                // Validate individual file types
                var allowedExtensions = new[] { ".png", ".jpeg", ".jpg", ".pdf", ".doc", ".docx", ".xlsx" };
                foreach (var file in attachments)
                {
                    var extension = Path.GetExtension(file.FileName).ToLower();
                    if (!allowedExtensions.Contains(extension))
                        return BadRequest(new Result
                        {
                            Status = Status.Success,
                            Message = Message.InvalidFileType,
                            Data = null
                        });
                    // return BadRequest(new { message = $"Invalid file type: {extension}. Only Images, PDF, Word and Excel files are allowed." });
                }
            }
            try
            {
                var result = await _reportIncidentService.CreateBriefIncident(briefIncident, attachments);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(briefIncident.reportIncident.ModuleId, briefIncident.reportIncident.MenuId, "CreateBriefIncident - Controller", ex.Message, ex.StackTrace, briefIncident.reportIncident.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }

        //---------------------- Report Incident----------------------//
        [HttpGet("PageLoadData/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _reportIncidentService.PageLoadData(ModuleId, MenuId, LoginUserId, FacilityId);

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

        [HttpPost("GetSavedIncidents")]
        public async Task<IActionResult> GetSavedIncidents([FromBody] ReportIncidentListParams reportIncidentListParams)
        {
            try
            {
                var result = await _reportIncidentService.GetSavedIncidents(reportIncidentListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportIncidentListParams.ModuleId, reportIncidentListParams.MenuId, "Get Saved Incidents", ex.Message, ex.StackTrace, reportIncidentListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("CreateReportIncident")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateReportIncident([FromForm] string reportIncidentSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(reportIncidentSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var reportIncident = JsonConvert.DeserializeObject<ReportIncidentSave>(reportIncidentSave);
            if (reportIncident == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }
            // Check if attachments are uploaded
            if (attachments != null)
            {
                // Validate total size of attachments
                long totalSize = attachments.Sum(file => file.Length);
                if (totalSize > 100 * 1024 * 1024) // 100 MB limit for all files combined
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Total file size exceeds 100 MB.",
                        Data = null
                    });
                }
                // return BadRequest(new { message =  });

                // Validate individual file types
                var allowedExtensions = new[] { ".png", ".jpeg", ".jpg", ".pdf", ".doc", ".docx", ".xlsx" };
                foreach (var file in attachments)
                {
                    var extension = Path.GetExtension(file.FileName).ToLower();
                    if (!allowedExtensions.Contains(extension))
                        return BadRequest(new Result
                        {
                            Status = Status.Success,
                            Message = Message.InvalidFileType,
                            Data = null
                        });
                    // return BadRequest(new { message = $"Invalid file type: {extension}. Only Images, PDF, Word and Excel files are allowed." });
                }
            }
            try
            {
                var result = await _reportIncidentService.CreateReportIncident(reportIncident, attachments);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportIncident.reportIncident.ModuleId, reportIncident.reportIncident.MenuId, "CreateReportIncident - Controller", ex.Message, ex.StackTrace, reportIncident.reportIncident.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }

        [HttpGet("GetIncidentById/{IncidentId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident = false)
        {
            try
            {

                var result = await _reportIncidentService.GetIncidentById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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

        [HttpPost("UpdateReportIncident")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateReportIncident([FromForm] string reportIncidentSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(reportIncidentSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var reportIncident = JsonConvert.DeserializeObject<ReportIncidentSave>(reportIncidentSave);
            if (reportIncident == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }
            // Check if attachments are uploaded
            if (attachments != null)
            {
                // Validate total size of attachments
                long totalSize = attachments.Sum(file => file.Length);
                if (totalSize > 100 * 1024 * 1024) // 100 MB limit for all files combined
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Total file size exceeds 100 MB.",
                        Data = null
                    });
                }
                // return BadRequest(new { message =  });

                // Validate individual file types
                var allowedExtensions = new[] { ".png", ".jpeg", ".jpg", ".pdf", ".doc", ".docx", ".xlsx" };
                foreach (var file in attachments)
                {
                    var extension = Path.GetExtension(file.FileName).ToLower();
                    if (!allowedExtensions.Contains(extension))
                        return BadRequest(new Result
                        {
                            Status = Status.Success,
                            Message = Message.InvalidFileType,
                            Data = null
                        });
                    // return BadRequest(new { message = $"Invalid file type: {extension}. Only Images, PDF, Word and Excel files are allowed." });
                }
            }
            try
            {
                var result = await _reportIncidentService.UpdateReportIncident(reportIncident, attachments);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportIncident.reportIncident.ModuleId, reportIncident.reportIncident.MenuId, "UpdateReportIncident - Controller", ex.Message, ex.StackTrace, reportIncident.reportIncident.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }

        [HttpDelete("{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DiscardIncident(long IncidentId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _reportIncidentService.DiscardIncident(IncidentId, LoginUserId, MenuId);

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
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("AttachmentDownload/{AutogenFileURL}/{OriginalFileName}")]
        public async Task<IActionResult> AttachmentDownload([FromQuery] string AutogenFileURL, string OriginalFileName)
        {
            if (string.IsNullOrWhiteSpace(AutogenFileURL))
            {
                return BadRequest("File URL cannot be null or empty.");
            }

            try
            {
                var fileBytes = await _attachmentDownload.DownloadFileAsync(AutogenFileURL);

                // Return the file as a download with a placeholder filename
                return File(fileBytes, "application/octet-stream", OriginalFileName);
            }
            catch (Exception ex)
            {
                // Return an error response
                return NotFound(new { message = ex.Message });
            }
        }

    }
}
