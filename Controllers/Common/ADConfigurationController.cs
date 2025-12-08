using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Controllers.Common
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ADConfigurationController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IADConfigurationService _adConfigurationService;
        private readonly IEventLogService _eventLogService;
        protected IErrorLogService _errorLogService;


        public ADConfigurationController(AppDbContext context, IADConfigurationService adConfigurationService, IEventLogService eventLogService, IErrorLogService errorLogService)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _adConfigurationService = adConfigurationService;
        }

        [HttpPost("GetADConfiguration")]
        public async Task<IActionResult> GetADConfiguration([FromBody] ADConfigurationParams adConfigurationParams)
        {
            try
            {
                var result = await _adConfigurationService.GetADConfiguration(adConfigurationParams);
                await _eventLogService.LogEventAsync(adConfigurationParams.HeaderFacilityId, "",adConfigurationParams.ModuleId, adConfigurationParams.MenuId, "GetADConfiguration", "Get AD Configuration", adConfigurationParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(adConfigurationParams.ModuleId, adConfigurationParams.MenuId, "GetADConfiguration", ex.Message, ex.StackTrace, adConfigurationParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("CreateADConfigruation")]
        public async Task<IActionResult> CreateADConfigruation([FromBody] ADConfiguration adConfiguration)
        {
            if (adConfiguration == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid AD Configuration data",
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Model validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _adConfigurationService.CreateADConfiguration(adConfiguration);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("UpdateADConfiguration")]
        public async Task<IActionResult> UpdateADConfiguration([FromBody] ADConfiguration adConfiguration)
        {
            if (adConfiguration == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid AD Configuration data",
                    Data = null
                });
            }

            try
            {
                var result = await _adConfigurationService.UpdateADConfiguration(adConfiguration);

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
