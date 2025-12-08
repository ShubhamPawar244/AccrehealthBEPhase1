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
    public class SearchIncidentController : Controller
    {
        private readonly ISearchIncidentService _SearchIncidentService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public SearchIncidentController(AppDbContext context, ISearchIncidentService SearchIncidentService, IErrorLogService errorLogService)
        {
            _SearchIncidentService = SearchIncidentService;
            _errorLogService = errorLogService;
            _context = context;
        }
        [HttpGet("PageLoadData/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _SearchIncidentService.PageLoadData(ModuleId, MenuId, LoginUserId, FacilityId);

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

        [HttpGet("AllIncidentTabAccessRights/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> AllIncidentTabAccessRights(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _SearchIncidentService.AllIncidentTabAccessRights(ModuleId, MenuId, LoginUserId, FacilityId);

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


        [HttpPost("GetIncidentSubmitted")]
        public async Task<IActionResult> GetIncidentSubmitted([FromBody] SubmittedByMeListParams submittedByMeListParams)
        {
            try
            {
                var result = await _SearchIncidentService.GetIncidentSubmitted(submittedByMeListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(submittedByMeListParams.ModuleId, submittedByMeListParams.MenuId, "Get Search Incident - Submitted By Me", ex.Message, ex.StackTrace, submittedByMeListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetAllIncident")]
        public async Task<IActionResult> GetAllIncident([FromBody] AllIncidentListParams allIncidentListParams)
        {
            try
            {
                var result = await _SearchIncidentService.GetAllIncident(allIncidentListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(allIncidentListParams.ModuleId, allIncidentListParams.MenuId, "Get Search Incident - All Incident", ex.Message, ex.StackTrace, allIncidentListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        
        [HttpPost("GetDeletedIncident")]
        public async Task<IActionResult> GetDeletedIncident([FromBody] DeletedIncidentListParams deletedIncidentListParams)
        {
            try
            {
                var result = await _SearchIncidentService.GetDeletedIncident(deletedIncidentListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(deletedIncidentListParams.ModuleId, deletedIncidentListParams.MenuId, "Get Search Incident - Deleted Incident", ex.Message, ex.StackTrace, deletedIncidentListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentNotificationHistory/{ModuleId}/{MenuId}/{LoginUserId}/{IncidentId}")]
        public async Task<IActionResult> GetIncidentNotificationHistory(int ModuleId, int MenuId, long LoginUserId, long IncidentId)
        {
            try
            {
                var result = await _SearchIncidentService.GetIncidentNotificationHistory(ModuleId, MenuId, LoginUserId, IncidentId);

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

        [HttpPut("DeleteIncident")]
        public async Task<IActionResult> DeleteIncident([FromBody] DeletedIncidentParams deletedIncidentParams)
        {
            try
            {
                var result = await _SearchIncidentService.DeleteIncident(deletedIncidentParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(deletedIncidentParams.ModuleId, deletedIncidentParams.MenuId, "Get Search Incident - Delete Incident", ex.Message, ex.StackTrace, deletedIncidentParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentSubmitted/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentSubmitted([FromBody] SubmittedByMeListParams submittedByMeListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _SearchIncidentService.DownloadDataIncidentSubmitted(submittedByMeListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == submittedByMeListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"Submitted_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(submittedByMeListParams.ModuleId, submittedByMeListParams.MenuId, "DownloadDataIncidentSubmitted", ex.Message, ex.StackTrace, submittedByMeListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataAllIncident/{DownloadType}")]
        public async Task<IActionResult> DownloadDataAllIncident([FromBody] AllIncidentListParams allIncidentListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _SearchIncidentService.DownloadDataAllIncident(allIncidentListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == allIncidentListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"AllIncidents_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(allIncidentListParams.ModuleId, allIncidentListParams.MenuId, "DownloadDataAllIncident", ex.Message, ex.StackTrace, allIncidentListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataDeletedIncident/{DownloadType}")]
        public async Task<IActionResult> DownloadDataDeletedIncident([FromBody] DeletedIncidentListParams deletedIncidentListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _SearchIncidentService.DownloadDataDeletedIncident(deletedIncidentListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == deletedIncidentListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"Deleted_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(deletedIncidentListParams.ModuleId, deletedIncidentListParams.MenuId, "DownloadDataDeletedIncident", ex.Message, ex.StackTrace, deletedIncidentListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetDeletedIncidentLogById")]
        public async Task<IActionResult> GetDeletedIncidentLogById([FromBody] DeletedIncidentLogViewParams deletedIncidentLogViewParams)
        {
            try
            {
                var result = await _SearchIncidentService.GetDeletedIncidentLogById(deletedIncidentLogViewParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(deletedIncidentLogViewParams.ModuleId, deletedIncidentLogViewParams.MenuId, "GetDeletedIncidentLogById", ex.Message, ex.StackTrace, deletedIncidentLogViewParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }


        [HttpPost("SendReminderMail")]
        public async Task<IActionResult> SendReminderMail([FromBody] SendReminderMailParams sendReminderMailParams)
        {
            try
            {
                var result = await _SearchIncidentService.SendReminderMail(sendReminderMailParams);
                return StatusCode(200, new Result
                {
                    Status = Status.Success,
                    Message = "Reminder Submitted",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(sendReminderMailParams.ModuleId, sendReminderMailParams.MenuId, "SendReminderMail", ex.Message, ex.StackTrace, sendReminderMailParams.LoginUserId);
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
