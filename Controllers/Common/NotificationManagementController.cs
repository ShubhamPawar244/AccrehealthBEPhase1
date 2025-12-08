using Microsoft.AspNetCore.Mvc;
using WebAPI.Models.Common;
using WebAPI.Services.Implementation.Common;
using Microsoft.AspNetCore.Http;
using Azure;
using WebAPI.Services.Contracts.Common;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Authorization;
using WebAPI.Models.MainMaster;

namespace WebAPI.Controllers.Common
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationManagementController : Controller
    {
        protected IErrorLogService _errorLogService;
        private readonly INotificationService _notificationService;
        public NotificationManagementController (IErrorLogService errorLogService, INotificationService notificationService)
        {
            _errorLogService = errorLogService;
            _notificationService = notificationService;
        }
        
        [HttpGet("PageLoadData/{MenuId}/{ModuleId}/{LoginUserId}")]
        public async Task<IActionResult> PageLoadData(int MenuId, int ModuleId, long LoginUserId)
        {
            try
            {
                var result = await _notificationService.PageLoadData(MenuId, ModuleId, LoginUserId);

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

        [HttpGet("GetTemplateByTask/{MenuId}/{ModuleId}/{LoginUserId}/{MailTaskId}")]
        public async Task<IActionResult> GetTemplateByTask(int MenuId, int ModuleId, long LoginUserId, int MailTaskId)
        {
            try
            {
                var result = await _notificationService.GetTemplateByTask(MenuId, ModuleId, LoginUserId, MailTaskId);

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

        [HttpPost("GetAllTemplates")]
        public async Task<IActionResult> GetAllTemplates([FromBody] NotificationListParams notificationListParams)
        {
            try
            {
                var result = await _notificationService.GetAllTemplates(notificationListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(notificationListParams.ModuleId, notificationListParams.MenuId, "GetAllTemplates", ex.Message, ex.StackTrace, notificationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }


        [HttpPut]
        public async Task<IActionResult> UpdateNotification([FromBody] NotificationTemplate notificationTemplate)
        {
            if (notificationTemplate == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid data",
                    Data = null
                });
            }

            try
            {
                var result = await _notificationService.UpdateNotification(notificationTemplate);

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
    }
}
