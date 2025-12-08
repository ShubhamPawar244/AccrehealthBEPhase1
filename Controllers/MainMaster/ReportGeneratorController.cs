using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using System.Linq;

namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportGeneratorController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IReportGeneratorService _reportGeneratorService;
        private readonly IEventLogService _eventLogService;
        protected IErrorLogService _errorLogService;


        public ReportGeneratorController(AppDbContext context, IReportGeneratorService reportGeneratorService, IEventLogService eventLogService, IErrorLogService errorLogService)
        {

            _context = context;
            _reportGeneratorService = reportGeneratorService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        [HttpPost("GetAllReportGenerators")]
        public async Task<IActionResult> GetAllReportGenerators([FromBody] ReportGeneratorListParams reportGeneratorListParams)
        {
            try
            {
                var result = await _reportGeneratorService.GetAllReportGenerators(reportGeneratorListParams);
                await _eventLogService.LogEventAsync(reportGeneratorListParams.HeaderFacilityId, "",reportGeneratorListParams.ModuleId, reportGeneratorListParams.MenuId, "SearchAllReportGenerators", $"Searched for All Report Generator", reportGeneratorListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportGeneratorListParams.ModuleId, reportGeneratorListParams.MenuId, "GetAllReportGenerators", ex.Message, ex.StackTrace, reportGeneratorListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateReportGenerator([FromBody] ReportGenerator reportGenerator)
        {
            if (reportGenerator == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Report Generator data",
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
                var result = await _reportGeneratorService.CreateReportGenerator(reportGenerator);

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

        [HttpPut]
        public async Task<IActionResult> UpdateReportGenerator([FromBody] ReportGenerator reportGenerator)
        {
            if (reportGenerator == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Report Generator data",
                    Data = null
                });
            }

            try
            {
                var result = await _reportGeneratorService.UpdateReportGenerator(reportGenerator);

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

        [HttpDelete("{ReportGeneratorId}/{LoginUserId}/{PageModuleId}/{PageMenuId}")]
        public async Task<IActionResult> DeleteReportGenerator(int ReportGeneratorId, long LoginUserId, int PageModuleId,int PageMenuId)
        {
            try
            {
                var result = await _reportGeneratorService.DeleteReportGenerator(ReportGeneratorId, LoginUserId, PageModuleId, PageMenuId);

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
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetReportGeneratorById/{LoginUserId}/{PageModuleId}/{PageMenuId}")]
        public async Task<IActionResult> GetReportGeneratorById(int ReportGeneratorId, long LoginUserId, int PageModuleId,int PageMenuId)
        {
            try
            {
                var result = await _reportGeneratorService.GetReportGeneratorById(ReportGeneratorId, LoginUserId, PageModuleId, PageMenuId);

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
