using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Implementation.Incident;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace WebAPI.Controllers.Incident
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentClosureController : Controller
    {
        private readonly IIncidentClosureService _incidentClosureService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;

        public IncidentClosureController(AppDbContext context, IErrorLogService errorLogService, IIncidentClosureService incidentClosureService)
        {
            _incidentClosureService = incidentClosureService;
            _errorLogService = errorLogService;
            _context = context;
        }

        #region Listing

        [HttpGet("GetIncidentClosurePageLoadData/{ModuleId}/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> GetIncidentClosurePageLoadData(int MenuId, long LoginUserId, int ModuleId, long HeaderFacilityId)
        {
            try
            {
                var result = await _incidentClosureService.GetIncidentClosurePageLoadData(ModuleId, MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpPost("GetClosurePending")]
        public async Task<IActionResult> GetClosurePending([FromBody] IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                var result = await _incidentClosureService.GetClosurePending(incidentClosureListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "Get Closure Pending", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetClosureCompleted")]
        public async Task<IActionResult> GetClosureCompleted([FromBody] IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                var result = await _incidentClosureService.GetClosureCompleted(incidentClosureListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "Get Closure Completed", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetClosureDrafted")]
        public async Task<IActionResult> GetClosureDrafted([FromBody] IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                var result = await _incidentClosureService.GetClosureDrafted(incidentClosureListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "Get Closure Drafted", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentClosurePending/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentClosurePending([FromBody] IncidentClosureListParams incidentClosureListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentClosureService.DownloadDataIncidentClosurePending(incidentClosureListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentClosureListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentClosurePending_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "DownloadDataIncidentClosurePending", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentClosureCompleted/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentClosureCompleted([FromBody] IncidentClosureListParams incidentClosureListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentClosureService.DownloadDataIncidentClosureCompleted(incidentClosureListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentClosureListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentClosureCompleted_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "DownloadDataIncidentClosureCompleted", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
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

        [HttpGet("GetIncidentClosureEntryData/{IncidentClosureId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentClosureEntryData(long IncidentClosureId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _incidentClosureService.GetIncidentClosureEntryData(IncidentClosureId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentClosureDraftData/{IncidentClosureId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentClosureDraftData(long IncidentClosureId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _incidentClosureService.GetIncidentClosureDraftData(IncidentClosureId, LoginUserId, ModuleId, MenuId);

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

        [HttpPost("GetIncidentRiskLevelClosure")]
        public async Task<IActionResult> GetIncidentRiskLevel([FromBody] IncidentRiskLevelClosureParams incidentRiskLevelClosureParams)
        {
            try
            {
                var result = await _incidentClosureService.GetIncidentRiskLevel(incidentRiskLevelClosureParams);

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
        [HttpPost("SaveClosure")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveClosure([FromForm] string closureSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(closureSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var closureSaveDeserialize = JsonConvert.DeserializeObject<ClosureSave>(closureSave);
            if (closureSaveDeserialize == null)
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

                var result = await _incidentClosureService.SaveClosure(closureSaveDeserialize, attachments);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(closureSaveDeserialize.ModuleId, closureSaveDeserialize.MenuId, "Save Closure", ex.Message, ex.StackTrace, closureSaveDeserialize.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("ClosureFillRCA")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> FillRCA([FromForm] string fillRCAClosureSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(fillRCAClosureSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var closureFillSaveDeserialize = JsonConvert.DeserializeObject<FillRCAClosureSave>(fillRCAClosureSave);
            if (closureFillSaveDeserialize == null)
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

                var result = await _incidentClosureService.FillRCA(closureFillSaveDeserialize, attachments);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(closureFillSaveDeserialize.ModuleId, closureFillSaveDeserialize.MenuId, "Closure Fill RCA", ex.Message, ex.StackTrace, closureFillSaveDeserialize.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("EditClosure")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> EditClosure([FromForm] string closureSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(closureSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var closureSaveDeserialize = JsonConvert.DeserializeObject<EditClosureSave>(closureSave);
            if (closureSaveDeserialize == null)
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

                var result = await _incidentClosureService.EditClosure(closureSaveDeserialize, attachments);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(closureSaveDeserialize.ModuleId, closureSaveDeserialize.MenuId, "Edit Closure", ex.Message, ex.StackTrace, closureSaveDeserialize.LoginUserId);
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

        [HttpGet("GetIncidentClosureViewData/{IncidentId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentClosureViewData(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _incidentClosureService.GetIncidentClosureViewData(IncidentId, LoginUserId, ModuleId, MenuId);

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
