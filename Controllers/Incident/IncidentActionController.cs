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
namespace WebAPI.Controllers.Incident
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentActionController : Controller
    {
        private readonly IIncidentActionService _IncidentActionService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public IncidentActionController(AppDbContext context, IIncidentActionService IncidentActionService, IErrorLogService errorLogService)
        {
            _IncidentActionService = IncidentActionService;
            _errorLogService = errorLogService;
            _context = context;
        }

        #region Listing

        [HttpGet("PageLoadActionData/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _IncidentActionService.PageLoadActionData(ModuleId, MenuId, LoginUserId, FacilityId);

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

        [HttpPost("GetApprovalPendingActions")]
        public async Task<IActionResult> GetApprovalPendingActions([FromBody] IncidentActionListParams incidentActionListParams)
        {
            try
            {
                var result = await _IncidentActionService.GetApprovalPendingActions(incidentActionListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "Get Approval Pending Actions", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetCompletedActions")]
        public async Task<IActionResult> GetCompletedActions([FromBody] IncidentActionListParams incidentActionListParams)
        {
            try
            {
                var result = await _IncidentActionService.GetCompletedActions(incidentActionListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "Get Approval Completed", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetPendingActions")]
        public async Task<IActionResult> GetPendingActions([FromBody] IncidentActionListParams incidentActionListParams)
        {
            try
            {
                var result = await _IncidentActionService.GetPendingActions(incidentActionListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "Get Pending Actions", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataApprovalPendingActions/{DownloadType}")]
        public async Task<IActionResult> DownloadDataApprovalPendingActions([FromBody] IncidentActionListParams incidentActionListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentActionService.DownloadDataApprovalPendingActions(incidentActionListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentActionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentActionsApprovalPending_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadDataApprovalPendingActions", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataPendingIncidentActions/{DownloadType}")]
        public async Task<IActionResult> DownloadDataPendingIncidentActions([FromBody] IncidentActionListParams incidentActionListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentActionService.DownloadDataPendingIncidentActions(incidentActionListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentActionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentActionPending_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadDataPendingIncidentActions", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataCompletedIncidentActions/{DownloadType}")]
        public async Task<IActionResult> DownloadDataCompletedIncidentActions([FromBody] IncidentActionListParams incidentActionListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _IncidentActionService.DownloadDataCompletedIncidentActions(incidentActionListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentActionListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentActionsCompleted_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadDataCompletedIncidentActions", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        [HttpPost("ReAssignIncidentActions")]
        public async Task<IActionResult> ReAssignIncidentActions([FromBody] ReAssignIncidentActions reAssignIncidentActions)
        {
            try
            {
                var result = await _IncidentActionService.ReAssignActions(reAssignIncidentActions);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reAssignIncidentActions.ModuleId, reAssignIncidentActions.MenuId, "Re-Assign IncidentActions", ex.Message, ex.StackTrace, reAssignIncidentActions.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        //[HttpPost("SaveReAssignActionIncidents")]
        //public async Task<IActionResult> SaveReAssignActionIncidents([FromBody] IncidentActionListParams incidentActionListParams)
        //{
        //    try
        //    {
        //        var result = await _IncidentActionService.GetApprovalPendingActions(incidentActionListParams);

        //        if (result.Status == Status.Failure)
        //        {
        //            return StatusCode(500, result);
        //        }

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "Get Approval Pending Actions", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
        //        return StatusCode(500, new Result
        //        {
        //            Status = Status.Failure,
        //            Message = ex.Message,
        //            Data = null
        //        });
        //    }
        //}

        [AllowAnonymous]
        [HttpPost("UpdateCompleteActionStatus")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateCompleteActionStatus([FromForm] string incidentActionsSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(incidentActionsSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var incidentActionSave = JsonConvert.DeserializeObject<IncidentActionSave>(incidentActionsSave);
            if (incidentActionSave == null)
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
                var result = await _IncidentActionService.CompleteActions(incidentActionSave, attachments);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionSave.ModuleId, incidentActionSave.MenuId, "Update ActionStatus - Controller", ex.Message, ex.StackTrace, incidentActionSave.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }


        [AllowAnonymous]
        [HttpPost("UpdateApproveRejectActionStatus")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateApproveRejectActionStatus([FromForm] string incidentActionsSave, [FromForm] List<IFormFile> attachments)
        {
            if (string.IsNullOrWhiteSpace(incidentActionsSave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }

            // Deserialize the JSON payload into the expected object
            var incidentActionSave = JsonConvert.DeserializeObject<IncidentActionSave>(incidentActionsSave);
            if (incidentActionSave == null)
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
                var result = await _IncidentActionService.ApproveRejectActions(incidentActionSave, attachments);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionSave.ModuleId, incidentActionSave.MenuId, "Update Approve/Reject ActionStatus - Controller", ex.Message, ex.StackTrace, incidentActionSave.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }

        [HttpGet("GetReAssignHistoryDetails/{HeaderFacilityId}/{ActionId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetReAssignHistoryDetails(long HeaderFacilityId, long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _IncidentActionService.GetReAssignDetails(HeaderFacilityId,ActionId, LoginUserId, ModuleId, MenuId);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = ex.Message });
            }
        }

        //[HttpGet("ViewAttachmentActionCompleted/{ActionId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        //public async Task<IActionResult> ViewAttachmentActionCompleted(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        //{
        //    try
        //    {
        //        var result = await _IncidentActionService.GetIncidentActionsAttachmentById(ActionId, LoginUserId, ModuleId, MenuId);

        //        if (result.Status == Status.Failure)
        //        {
        //            return StatusCode(500, result);
        //        }

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = ex.Message });
        //    }
        //}

        #region Detail

        [HttpPost("PrintIncidentActionById/{HeaderFacilityId}/{ActionId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> PrintIncidentActionById(long HeaderFacilityId, long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
               
                var result = await _IncidentActionService.PrintIncidentActionsById(HeaderFacilityId, ActionId,LoginUserId,ModuleId,MenuId, "PDF");

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }
 
                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PrintingIncidentActions", ex.Message, ex.StackTrace, LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentActionsAttachmentById/{ActionId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentActionsAttachmentById(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                var result = await _IncidentActionService.GetIncidentActionsAttachmentById(ActionId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentActionsRejectionHistoryById/{ActionId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentActionsRejectionHistoryById(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _IncidentActionService.GetIncidentActionsRejectionHistoryById(ActionId, LoginUserId, ModuleId, MenuId);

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
