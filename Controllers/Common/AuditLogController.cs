using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using WebAPI.Models.MainMaster;
using System.Linq;
using WebAPI.Helpers.Common;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace WebAPI.Controllers.Common
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public AuditLogController(AppDbContext context, IAuditLogService auditLogService, IErrorLogService errorLogService)
        {
            _auditLogService = auditLogService;
            _errorLogService = errorLogService;
            _context = context;

        }

        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _auditLogService.PageLoadData(MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpPost("GetAllAuditLog")]
        public async Task<IActionResult> GetAllEventLog([FromBody] EventLogListParams eventLogListParams)
        {
            try
            {
                var result = await _auditLogService.GetAllEventLog(eventLogListParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(eventLogListParams.ModuleId, eventLogListParams.MenuId, "GetAllEventLog - Controller", ex.Message, ex.StackTrace, eventLogListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetAuditLogById/{EventId}/{LoginUserId}")]
        public async Task<IActionResult> GetAuditLogById(long EventId, long LoginUserId)
        {
            try
            {

                var result = await _auditLogService.GetAuditLogById(EventId, LoginUserId);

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


        [HttpPost("DownloadData/{DownloadType}")]
        public async Task<IActionResult> DownloadData([FromBody] EventLogListParams eventLogListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _auditLogService.DownloadData(eventLogListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == eventLogListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(eventLogListParams.ModuleId, eventLogListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, eventLogListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("GetUserSessionLog")]
        public async Task<IActionResult> GetUserSessionLog([FromBody] UserSessionLogListParams userSessionLogListParams)
        {
            try
            {
                var result = await _auditLogService.GetUserSessionLog(userSessionLogListParams);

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
