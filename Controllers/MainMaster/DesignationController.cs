using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IDesignationService _designationService;
        private readonly IEventLogService _eventLogService;
        protected IErrorLogService _errorLogService;


        public DesignationController(AppDbContext context, IDesignationService designationService, IEventLogService eventLogService, IErrorLogService errorLogService)
        {

            _context = context;
            _designationService = designationService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        [HttpGet("PageLoadDesignationData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadDesignationData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _designationService.PageLoadDesignationData(MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpPost("GetAllDesignations")]
        public async Task<IActionResult> GetAllDesignations([FromBody] DesignationListParams designationListParams)
        {
            try
            {
                var result = await _designationService.GetAllDesignations(designationListParams);
                await _eventLogService.LogEventAsync(designationListParams.HeaderFacilityId, "",designationListParams.ModuleId, designationListParams.MenuId, "SearchAllDesignations", $"Searched for All Designation", designationListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(designationListParams.ModuleId, designationListParams.MenuId, "GetAllDesignations", ex.Message, ex.StackTrace, designationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateDesignation([FromBody] DesignationMaster designation)
        {
            if (designation == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Designation data",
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
                var result = await _designationService.CreateDesignation(designation);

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
        public async Task<IActionResult> UpdateDesignation([FromBody] DesignationMaster designation)
        {
            if (designation == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Designation data",
                    Data = null
                });
            }

            try
            {
                var result = await _designationService.UpdateDesignation(designation);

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

        [HttpDelete("{DesignationId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteDesignation(int DesignationId,  long LoginUserId, long HeaderFacilityId, int MenuId)
        {
            try
            {
                var result = await _designationService.DeleteDesignation(DesignationId, LoginUserId, HeaderFacilityId, MenuId);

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

        [HttpGet("GetDesignationById/{DesignationId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetDesignationById(int DesignationId,  long LoginUserId, long HeaderFacilityId, int MenuId)
        {
            try
            {
                var result = await _designationService.GetDesignationById(DesignationId, LoginUserId, HeaderFacilityId, MenuId);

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

        [HttpPost("DownloadData/{DownloadType}")]
        public async Task<IActionResult> DownloadData([FromBody] DesignationListParams designationListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _designationService.DownloadData(designationListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                //string fileName = await _context.Menu.Where(x => x.MenuId == designationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                string fileName = $"Designation.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(designationListParams.ModuleId, designationListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, designationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("import")]
        public async Task<IActionResult> ImportExcelData(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(Message.NoExcelAttachment);
            }

            if (!file.FileName.EndsWith(".xlsx"))
            {
                return BadRequest(Message.ExcelFormat);
            }

            try
            {
                // Process the Excel file using the service
                var (success, users, errorMessage) = await _designationService.ImportExcel(file);

                if (!success)
                {
                    // If validation failed, return the errors
                    return BadRequest(new { Message = Message.ValidationFailed, Errors = errorMessage });
                }

                if (users == null || users.Count == 0)
                {
                    return BadRequest(Message.NoData);
                }

                // If the import is successful, return the inserted users
                return Ok(new { Message = Message.ImportSuccess, Data = users });
            }
            catch (Exception ex)
            {
                // Log the exception
                //await _errorLogService.LogErrorAsync(ex.Message);
                return StatusCode(500, Message.ProcessingError);
            }
        }

    }
}
