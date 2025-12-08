using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using System.Linq;
using WebAPI.Helpers.Common;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MailLogController : ControllerBase
    {
        private readonly IMailLogService _mailLogService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public MailLogController(AppDbContext context, IMailLogService mailLogService, IErrorLogService errorLogService)
        {
            _mailLogService = mailLogService;
            _errorLogService = errorLogService;
            _context = context;

        }

        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _mailLogService.PageLoadData(MenuId, LoginUserId, HeaderFacilityId);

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


        [HttpPost("GetAllMailLog")]
        public async Task<IActionResult> GetAllMailLog([FromBody] MailLogListParams mailLogListParams)
        {
            try
            {
                var result = await _mailLogService.GetAllMailLog(mailLogListParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mailLogListParams.ModuleId, mailLogListParams.MenuId, "GetAllMailLog - Controller", ex.Message, ex.StackTrace, mailLogListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadData/{DownloadType}")]
        public async Task<IActionResult> DownloadData([FromBody] MailLogListParams mailLogListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _mailLogService.DownloadData(mailLogListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileBytes = (byte[])result.Data;
                var mimeType = ExcelDownload.ExcelMimeType;
                string fileName = await _context.Menu.Where(x => x.MenuId == mailLogListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + ".xlsx";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mailLogListParams.ModuleId, mailLogListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, mailLogListParams.LoginUserId);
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
