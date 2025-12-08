using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    public class IncidentRCAController : ControllerBase
    {
        private readonly IIncidentRCAService _incidentRCAService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;

        public IncidentRCAController(AppDbContext context, IErrorLogService errorLogService, IIncidentRCAService incidentRCAService)
        {
            _incidentRCAService = incidentRCAService;
            _errorLogService = errorLogService;
            _context = context;
        }

        #region Listing

        [HttpGet("GetIncidentRCAPageLoadData/{ModuleId}/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> GetIncidentRCAPageLoadData(int MenuId, long LoginUserId, int ModuleId, long HeaderFacilityId)
        {
            try
            {
                var result = await _incidentRCAService.GetIncidentRCAPageLoadData(ModuleId, MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpPost("GetRCAPending")]
        public async Task<IActionResult> GetRCAPending([FromBody] IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                var result = await _incidentRCAService.GetRCAPending(incidentRCAListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "Get RCA Pending", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetRCACompleted")]
        public async Task<IActionResult> GetRCACompleted([FromBody] IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                var result = await _incidentRCAService.GetRCACompleted(incidentRCAListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "Get RCA Completed", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetRCADrafted")]
        public async Task<IActionResult> GetRCADrafted([FromBody] IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                var result = await _incidentRCAService.GetRCADrafted(incidentRCAListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "Get RCA Drafted", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentRCAPending/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentRCAPending([FromBody] IncidentRCAListParams incidentRCAListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentRCAService.DownloadDataIncidentRCAPending(incidentRCAListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentRCAListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentRCAPending_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "DownloadDataIncidentRCAPending", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentRCACompleted/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentRCACompleted([FromBody] IncidentRCAListParams incidentRCAListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentRCAService.DownloadDataIncidentRCACompleted(incidentRCAListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentRCAListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentRCACompleted_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "DownloadDataIncidentRCACompleted", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        #endregion

        #region Detail

        [HttpGet("GetIncidentRCAEntryData/{RCAId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentRCAEntryData(long RCAId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _incidentRCAService.GetIncidentRCAEntryData(RCAId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentRCADraftData/{RCAId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentRCADraftData(long RCAId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _incidentRCAService.GetIncidentRCADraftData(RCAId, LoginUserId, ModuleId, MenuId);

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
        #endregion

        #region Save
        [HttpPost("SaveRCA")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveRCA([FromForm] string rcaSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(rcaSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var rcaSaveDeserialize = JsonConvert.DeserializeObject<RCASave>(rcaSave);
            if (rcaSaveDeserialize == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            try
            {               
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

                var result = await _incidentRCAService.SaveRCA(rcaSaveDeserialize, attachments);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(rcaSaveDeserialize.ModuleId, rcaSaveDeserialize.MenuId, "Save RCA", ex.Message, ex.StackTrace, rcaSaveDeserialize.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("PreviewSaveRCA")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> PreviewSaveRCA([FromForm] string rcaSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(rcaSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var rcaSaveDeserialize = JsonConvert.DeserializeObject<PreviewRCASave>(rcaSave);
            if (rcaSaveDeserialize == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            try
            {              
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

                var result = await _incidentRCAService.PreviewSaveRCA(rcaSaveDeserialize, attachments);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(rcaSaveDeserialize.ModuleId, rcaSaveDeserialize.MenuId, "Preview Save RCA", ex.Message, ex.StackTrace, rcaSaveDeserialize.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region View
        [HttpGet("GetIncidentRCAViewData/{IncidentId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentRCAViewData(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _incidentRCAService.GetIncidentRCAViewData(IncidentId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("PreviewIncidentRCA/{RCAId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> PreviewIncidentRCA(long RCAId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _incidentRCAService.GetPreviewIncidentRCAViewData(RCAId, LoginUserId, ModuleId, MenuId);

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
        #endregion
    }
}
