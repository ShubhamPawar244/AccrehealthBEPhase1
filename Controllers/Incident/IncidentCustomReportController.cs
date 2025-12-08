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
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Implementation.Incident;
namespace WebAPI.Controllers.Incident
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentCustomReportController : Controller
    {
        private readonly IIncidentCustomReportService _incidentCustomReportService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public IncidentCustomReportController(AppDbContext context, IIncidentCustomReportService incidentCustomReportService, IErrorLogService errorLogService)
        {
            _incidentCustomReportService = incidentCustomReportService;
            _errorLogService = errorLogService;
            _context = context;
        }

        [HttpGet("PageLoadData/{ModuleId}/{MenuId}/{LoginUserId}/{FacilityId}")]
        public async Task<IActionResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int FacilityId)
        {
            try
            {
                var result = await _incidentCustomReportService.PageLoadData(ModuleId, MenuId, LoginUserId, FacilityId);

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

        [HttpPost("CreateReportName")]
        public async Task<IActionResult> CreateReportName([FromBody] CustomReportBuilder customReportBuilder)
        {
            if (customReportBuilder == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid JSON data",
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
                var result = await _incidentCustomReportService.CreateReportName(customReportBuilder);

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

        [HttpPost("GetReportDetails")]
        public async Task<IActionResult> GetReportDetails([FromBody] CustomReportBuilderParams customReportBuilderParams)
        {
            if (customReportBuilderParams == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid JSON data",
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
                var result = await _incidentCustomReportService.GetReportDetails(customReportBuilderParams);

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

        [HttpPost("SubmitReportFields")]
        public async Task<IActionResult> SubmitReportFields([FromBody] CustomReportBuilderDetailSubmit customReportBuilderDetailSubmit)
        {
            if (customReportBuilderDetailSubmit == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid JSON data",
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
                var result = await _incidentCustomReportService.SubmitReportFields(customReportBuilderDetailSubmit);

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

        [HttpPost("GenerateExcelReport")]
        public async Task<IActionResult> GenerateExcelReport([FromBody] CustomReportGenerateParams customReportGenerateParams)
        {
            try
            {
                var result = await _incidentCustomReportService.GenerateExcelReport(customReportGenerateParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == customReportGenerateParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(customReportGenerateParams.ModuleId, customReportGenerateParams.MenuId, "DownloadDataAllIncident", ex.Message, ex.StackTrace, customReportGenerateParams.LoginUserId);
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
