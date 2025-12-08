using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using System.Linq;
using WebAPI.Models.MainMaster;

namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MailCredentialsController : ControllerBase
    {
        private readonly IMailCredentialsService _mailCredentialsService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public MailCredentialsController(AppDbContext context, IMailCredentialsService mailCredentialsService, IErrorLogService errorLogService)
        {
            _mailCredentialsService = mailCredentialsService;
            _errorLogService = errorLogService;
            _context = context;

        }

        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _mailCredentialsService.PageLoadData(MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpPost]
        public async Task<IActionResult> SubmitMailCredentials([FromBody] MM_MailCredentials mailCredentials)
        {
            if (mailCredentials == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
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
                var result = await _mailCredentialsService.SubmitMailCredentials(mailCredentials);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(SubmitMailCredentials), new { MailCredentialId = ((MM_MailCredentials)result.Data).MailCredentialId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mailCredentials.MCModuleId, mailCredentials.MenuId, "SubmitMailCredentials - Controller", ex.Message, ex.StackTrace, mailCredentials.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }



    }
}
