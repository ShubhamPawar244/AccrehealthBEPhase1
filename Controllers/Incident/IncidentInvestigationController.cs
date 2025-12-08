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
    public class IncidentInvestigationController : Controller
    {
        private readonly IIncidentInvestigationService _IncidentInvestigationService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public IncidentInvestigationController(AppDbContext context, IIncidentInvestigationService IncidentInvestigationService, IErrorLogService errorLogService)
        {
            _IncidentInvestigationService = IncidentInvestigationService;
            _errorLogService = errorLogService;
            _context = context;
        }
        [HttpGet("PageLoadData/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _IncidentInvestigationService.PageLoadData(ModuleId, MenuId, LoginUserId, FacilityId);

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

        [HttpPost("GetIncidentInvestigationPending")]
        public async Task<IActionResult> GetIncidentInvestigationPending([FromBody] IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {
                var result = await _IncidentInvestigationService.GetIncidentInvestigationPending(incidentInvestigationListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "Get Incidents Investigation Pending", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetIncidentInvestigationCompleted")]
        public async Task<IActionResult> GetIncidentInvestigationCompleted([FromBody] IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {
                var result = await _IncidentInvestigationService.GetIncidentInvestigationCompleted(incidentInvestigationListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "Get Incidents Investigation Completed", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }



        [HttpPost("GetIncidentInvestigationRejected")]
        public async Task<IActionResult> GetIncidentInvestigationRejected([FromBody] IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {
                var result = await _IncidentInvestigationService.GetIncidentInvestigationRejected(incidentInvestigationListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "Get Incidents Investigation Completed", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }



        [HttpPost("DownloadDataInvestigationPending/{DownloadType}")]
        public async Task<IActionResult> DownloadDataInvestigationPending([FromBody] IncidentInvestigationListParams incidentInvestigationListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentInvestigationService.DownloadDataInvestigationPending(incidentInvestigationListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"InvestigationPendingReport_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataInvestigationComplete/{DownloadType}")]
        public async Task<IActionResult> DownloadDataInvestigationComplete([FromBody] IncidentInvestigationListParams incidentInvestigationListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentInvestigationService.DownloadDataInvestigationComplete(incidentInvestigationListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"InvestigationCompleteReport_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataInvestigationReject/{DownloadType}")]
        public async Task<IActionResult> DownloadDataInvestigationReject([FromBody] IncidentInvestigationListParams incidentInvestigationListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentInvestigationService.DownloadDataInvestigationReject(incidentInvestigationListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentInvestigationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"InvestigationRejecteReport_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentDetilsPendingById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentDetilsPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetIncidentInvestigationPendingById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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

        [HttpGet("GetIncidentDetilsCompletedById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentDetilsCompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetIncidentInvestigationDetailsCompletedById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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

        [HttpGet("GetIncidentDetilsRejectedById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentDetilsRejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetIncidentInvestigationDetailsRejectedById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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
        public async Task<IActionResult> GetIncidentApprovalPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetIncidentApprovalPendingById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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

        [HttpGet("GetIncidentApprovalCompletedById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentApprovalCompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetIncidentApprovalCompletedById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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

        [HttpGet("GetRejectionHistory/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetRejectionHistory(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident = false)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetIncidentInvestigationRejectionById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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

        [HttpGet("GetIncidentApprovalRejectedById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentApprovalRejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetIncidentApprovalRejectedById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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

        [HttpGet("GetOpinionInvestigationById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetOpinionInvestigationById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetOpinionInvestigationById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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

        [HttpGet("GetIncidentInvestigationPendingById/{IncidentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentInvestigationPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetIncidentInvestigationDetailsPendingById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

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

        [HttpPost("UpdateIncidentInvestigation")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateIncidentInvestigation([FromForm] string investigationUpdate, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(investigationUpdate))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var reportIncident = JsonConvert.DeserializeObject<InvestigationUpdate>(investigationUpdate);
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
                var result = await _IncidentInvestigationService.UpdateIncidentInvestigation(reportIncident, attachments);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportIncident.incidentInvestigationMaster.ModuleId, reportIncident.incidentInvestigationMaster.MenuId, "UpdateReportIncident - Controller", ex.Message, ex.StackTrace, reportIncident.incidentInvestigationMaster.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }
        [HttpPost("CreateRequestOpinion")]
        public async Task<IActionResult> CreateRequestOpinion([FromBody] IncidentOpinion incidentopinion)
        {
            if (incidentopinion == null)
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
                var result = await _IncidentInvestigationService.CreateRequestOpinion(incidentopinion);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(CreateRequestOpinion), new { OpinionId = ((IncidentOpinion)result.Data).OpinionId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentopinion.ModuleId, incidentopinion.MenuId, "CreateRequestOpinion - Controller", ex.Message, ex.StackTrace, incidentopinion.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPost("CreateReassignOpinion")]
        public async Task<IActionResult> CreateReassignOpinion([FromBody] ReassignSave reassignSave)
        {
            if (reassignSave == null)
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
                var result = await _IncidentInvestigationService.CreateReassignOpinion(reassignSave);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                // Check if opinionReassign is not empty
                var opinionReassignData = ((ReassignSave)result.Data).opinionReassign;
                if (opinionReassignData != null && opinionReassignData.Count > 0)
                {
                    // Return the first opinionId or any other meaningful value based on your requirement
                    return CreatedAtAction(nameof(CreateReassignOpinion), new { ReAssignedOpinionLogId = opinionReassignData[0].OpinionId }, result);
                }
                else
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "No opinion details found.",
                        Data = null
                    });
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reassignSave.ModuleId, reassignSave.MenuId, "CreateReassignOpinion - Controller", ex.Message, ex.StackTrace, reassignSave.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }


        [HttpPost("CreateInvestigationEvent")]
        public async Task<IActionResult> CreateInvestigationEvent([FromBody] InvestigationEventSequence investigationEventSequence)
        {
            if (investigationEventSequence == null)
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
                var result = await _IncidentInvestigationService.CreateInvestigationEvent(investigationEventSequence);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(CreateInvestigationEvent), new { EventSequenceId = ((InvestigationEventSequence)result.Data).EventSequenceId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(investigationEventSequence.ModuleId, investigationEventSequence.MenuId, "CreateInvestigationEvent - Controller", ex.Message, ex.StackTrace, investigationEventSequence.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpDelete("{EventSequenceId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteDemography(int EventSequenceId, long LoginUserId, int MenuId)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _IncidentInvestigationService.DeleteInvestigationEvent(EventSequenceId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("GetAllEventSequence")]
        public async Task<IActionResult> GetAllEventSequence([FromBody] EventSequenceListParams eventSequenceListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _IncidentInvestigationService.GetAllEventSequence(eventSequenceListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(eventSequenceListParams.ModuleId, eventSequenceListParams.MenuId, "GetAllEvent", ex.Message, ex.StackTrace, eventSequenceListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetAllEventSequenceOrderBy")]
        public async Task<IActionResult> GetAllEventSequenceOrderBy([FromBody] EventSequenceListParams eventSequenceListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _IncidentInvestigationService.GetAllEventSequenceOrderBy(eventSequenceListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(eventSequenceListParams.ModuleId, eventSequenceListParams.MenuId, "GetAllEvent", ex.Message, ex.StackTrace, eventSequenceListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetEventSequenceById/{IncidentId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetEventSequenceById(int IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident = false)
        {
            try
            {

                var result = await _IncidentInvestigationService.GetEventSequenceById(IncidentId, LoginUserId, ModuleId, MenuId, IsDeletedIncident);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }
        [HttpPut("IncidentInvestigation/UpdateRejectInvestigation")]
        public async Task<IActionResult> UpdateRejectInvestigation([FromBody] IncidentInvestigationMaster incidentInvestigationMaster)
        {
            if (incidentInvestigationMaster == null)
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
                var result = await _IncidentInvestigationService.UpdateRejectInvestigation(incidentInvestigationMaster);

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

        [HttpPost("CreateIncidentInvestigation")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateIncidentInvestigation([FromForm] string investigationUpdate, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(investigationUpdate))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var reportIncident = JsonConvert.DeserializeObject<InvestigationUpdate>(investigationUpdate);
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
                var result = await _IncidentInvestigationService.CreateIncidentInvestigation(reportIncident, attachments);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportIncident.incidentInvestigationMaster.ModuleId, reportIncident.incidentInvestigationMaster.MenuId, "CreateReportIncident - Controller", ex.Message, ex.StackTrace, reportIncident.incidentInvestigationMaster.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }

        [HttpPost("GetMainCategoryFormBuilderById")]
        public async Task<IActionResult> GetMainCategoryFormBuilderById([FromBody] MainCategoryQuestionsParams mainCategoryQuestionsParams)
        {
            try
            {
                var result = await _IncidentInvestigationService.GetMainCategoryFormBuilderById(mainCategoryQuestionsParams);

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

        [HttpPost("GetSubCategoryFormBuilderById")]
        public async Task<IActionResult> GetSubCategoryFormBuilderById([FromBody] SubCategoryQuestionsParams subCategoryQuestionsParams)
        {
            try
            {
                var result = await _IncidentInvestigationService.GetSubCategoryFormBuilderById(subCategoryQuestionsParams);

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

        [HttpPost("GetIncidentDetailFormBuilderById")]
        public async Task<IActionResult> GetIncidentDetailFormBuilderById([FromBody] IncidentDetailQuestionsParams incidentDetailQuestionsParams)
        {
            try
            {
                var result = await _IncidentInvestigationService.GetIncidentDetailFormBuilderById(incidentDetailQuestionsParams);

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
